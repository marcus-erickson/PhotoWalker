# Architecture

## Why the work is split the way it is

The heavy lifting has to happen on the user's machine. You cannot upload 2TB of thumb
drives to the cloud before you know what is on them, how much of it is redundant, or
whether the user even wants it. So the system is a fat local agent and a thin cloud service,
not the other way around.

The cloud side is deliberately boring. It is auth, metadata rows, presigned upload URLs, and
a gallery endpoint. That is a commodity, and it is worth renting rather than building. The
differentiator is the ingestion engine.

```
┌────────────────────────────────────────────┐
│  User's machine                            │
│                                            │
│  ┌──────────────┐      ┌────────────────┐  │
│  │ Local UI     │◄────►│ Agent          │  │
│  │ React, in    │ HTTP │ .NET 9         │  │
│  │ the browser  │ :7317│                │  │
│  └──────────────┘      │  ┌───────────┐ │  │
│                        │  │ Catalog   │ │  │
│  ┌──────────────┐      │  │ SQLite    │ │  │
│  │ Sources      │─────►│  └───────────┘ │  │
│  │ drives, USB, │ read │                │  │
│  │ export zips  │ only │  ffprobe       │  │
│  └──────────────┘      │  exiftool      │  │
│                        └───────┬────────┘  │
└────────────────────────────────┼───────────┘
                                 │ presigned PUT (bytes)
                                 │ + REST (metadata)
                ┌────────────────▼─────────────────┐
                │  Cloud                           │
                │                                  │
                │  Cloudflare R2   Supabase        │
                │  (blobs)         (Postgres/Auth) │
                └────────────────┬─────────────────┘
                                 │
                        ┌────────▼────────┐
                        │ Web viewer      │
                        │ React, shared   │
                        │ components      │
                        └─────────────────┘
```

Bytes go direct from the agent to R2 via presigned URLs. They never transit our server. This
keeps the backend small and the bandwidth bill near zero.

---

## Components

### PhotoWalker.Core

Domain model and pipeline. No framework or OS dependencies, so it is fully unit-testable.

- `Catalog` — SQLite repository. All state transitions go through here.
- `Stages/` — one class per pipeline stage, each implementing `IStage`.
- `Matching/` — perceptual hashing, tier rules, grouping (see `DEDUP.md`).
- `Resolution/` — capture-date resolution and event-label heuristics.
- `Sources/` — `ISourceReader` implementations: `LocalTreeReader`, `TakeoutArchiveReader`,
  `FacebookExportReader`, `InstagramExportReader`.

### PhotoWalker.Platform

Everything OS-specific, behind interfaces defined in Core.

- `IDeviceIdentityProvider` — enumerate attached volumes and derive a stable hardware
  identity. Windows uses WMI `Win32_DiskDrive` + `Win32_LogicalDiskToPartition` (ported from
  v1). macOS uses IOKit or shells to `diskutil info -plist` and `system_profiler`.
- `IVolumeWatcher` — device attach/detach notifications. Windows `WM_DEVICECHANGE`, macOS
  `DiskArbitration` or polling `/Volumes`.
- Path semantics: case sensitivity, max path length, reserved characters, and resource forks
  differ enough between platforms to warrant a `PathPolicy` per OS.

**Stable device identity is harder than it looks.** Serial numbers are missing or duplicated
on cheap USB enclosures, and the same physical drive can report differently across the two
operating systems. Compose the identity from serial plus model plus volume label plus total
capacity, hash it, and let the user confirm or rename via friendly name. Store all the raw
components so identity logic can be revised later without rescanning.

### PhotoWalker.Agent

Console host. Runs the job scheduler and serves the local HTTP API and static React bundle
on `localhost:7317`. Binds to loopback only. Generates a per-session token that the served
HTML embeds, so other local processes cannot drive it.

Job runner: a bounded work queue per stage with configurable parallelism. Default degree of
parallelism is 1 for spinning disks and removable media (seek thrash makes concurrency
actively slower), and `Environment.ProcessorCount` for SSDs and for CPU-bound work like
perceptual hashing. Detect drive type where possible; expose an override.

### web/

Single React + TypeScript codebase, two build targets.

- `local` target: talks to the agent on localhost. Screens for source selection, scan
  preview, run progress, reconciliation report, and duplicate group review.
- `cloud` target: talks to Supabase. Gallery, timeline, search, download.

Shared: asset grid, timeline scrubber, group expander, thumbnail component. Keeping these
shared is the main reason the local UI is a browser app rather than a native window.

---

## Data flow through a run

1. **Enumerate.** Agent lists attached volumes and user-chosen folders. Matches each against
   the `sources` table by composed identity. New source, or previously scanned one?
2. **Inventory.** Walk the tree. Insert a `files` row per file with path, size, and
   filesystem timestamps. No content reads, so this is fast. Show the user counts by
   extension, size totals, and a year histogram derived from filesystem dates.
3. **User confirms** what to bring over: media kinds, date ranges, which sources.
4. **Extract.** Workers pull `state='inventoried'` rows. Compute content hash, read EXIF via
   MetadataExtractor, run ffprobe for video, decode-and-downsample for perceptual hash,
   write a thumbnail. Record everything in `file_metadata` and `perceptual_hashes`.
5. **Resolve.** Determine `capture_utc` and its provenance for each file, plus an event label
   from the parent folder heuristics.
6. **Match.** Build `asset_groups`. Exact duplicates auto-merge; near duplicates group with a
   confidence; bursts and Live Photo pairs group by their own rules.
7. **Materialize.** For each group primary and each unmatched file, compute the destination
   path, copy or upload, re-hash the destination, verify, write a `placements` row.
8. **Reconcile.** Query the disposition balance. Emit the report. If it does not balance,
   fail loudly.

Stages 4 through 7 can overlap; a file can be materializing while another is still being
extracted. Stage 8 requires all others to have drained.

---

## Destination layout

The organized tree is a projection, regenerable from the catalog.

```
<root>/
  2004/
    06-June/
      Prom/
        IMG_0142.JPG
      IMG_0203.JPG
    12-December/
      Christmas at Grandmas/
  _unknown-date/
    <source-friendly-name>/
      <original relative path>
  _variants/
    <content-hash prefix>/
```

Notes:

- Files whose capture date could not be resolved with any confidence go under
  `_unknown-date/` preserving their original relative path, never guessed into a wrong month.
- Variants (deduped copies) are still written, under `_variants/`, because nothing is
  deleted. Users who want a lean copy can opt into skipping variant materialization, but the
  catalog still records them.
- Event subfolder only appears when the parent-folder heuristic returned something
  meaningful. Otherwise files sit directly in the month folder.
- Filename collisions within a destination folder append ` - 2`, ` - 3`, and so on. Never
  overwrite.

---

## Cloud service

Supabase gives us Postgres, auth, and row-level security without writing an API layer.
Start there; a hand-written service can replace it later if the economics demand it.

Core cloud concept is a **collection**: one person's archive, e.g. "Dad's photos." A
collection has one owner and zero or more members with read access. This is the unit of
billing and the unit of sharing.

Upload path:

1. Agent authenticates to Supabase, gets a JWT.
2. Agent posts asset metadata rows, gets back object keys.
3. Agent requests presigned R2 PUT URLs (Supabase edge function holds the R2 credentials).
4. Agent uploads bytes direct to R2. Multipart for anything over 100MB, with per-part
   resume.
5. Agent posts a completion callback with the destination hash. Server marks the asset
   available only after hash match.

Object keys are `<collection_id>/<content_hash>` so identical bytes across sources
naturally collide into one object. This is where dedup pays for itself in storage cost.

Thumbnails are generated locally by the agent and uploaded alongside, avoiding any
server-side image processing.

---

## Cloud source ingestion

Not a v1 blocker, but design the source abstraction to accommodate it.

**Google Takeout** is the realistic path for Google Photos. Google restricted third-party
Photos Library API access for apps in 2025, so programmatic library reads are largely off
the table. Verify current API status before designing around it either way. Takeout's key
trap: the JPEGs it produces often have stripped or wrong EXIF, and the real capture time and
geodata live in sidecar `.json` files next to each image. Handling those sidecars correctly
is most of the value of Takeout ingestion. The sidecar naming is also inconsistent for long
filenames and for files with `(1)` collision suffixes, which needs its own matcher.

**Facebook and Instagram exports** are ZIP archives with JSON manifests. Similar shape:
media plus a sidecar structure holding timestamps and captions.

For deceased relatives, account access itself is often the real blocker. Google's Inactive
Account Manager, Apple's Legacy Contact, and Facebook memorialization each have their own
process. This is a product and support problem more than an engineering one, but the
onboarding flow should route people to it.

---

## Open decisions

Recorded here so they get revisited rather than defaulted into.

| Decision | Current lean | Revisit when |
|---|---|---|
| Supabase vs hand-rolled API | Supabase | Storage bill or RLS complexity becomes painful |
| SkiaSharp vs Magick.NET | SkiaSharp, MIT | HEIC support testing on macOS |
| BLAKE3 vs XxHash128 | BLAKE3 | Benchmark on real 2TB corpus |
| Bundling ffprobe vs requiring install | Bundle | Binary size or licensing review |
| Variant materialization by default | On | User research on storage cost sensitivity |
