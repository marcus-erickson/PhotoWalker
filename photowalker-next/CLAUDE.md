# PhotoWalker

A service that consolidates a person's scattered digital life (photos, videos, documents)
from local drives, thumb drives, and cloud exports into a single organized, deduplicated,
browsable cloud archive.

The primary user is someone dealing with an elderly or deceased relative's belongings:
several old computers, a shoebox of USB sticks, and a Google or Facebook account nobody
knows the password to. They are usually grieving, not technical, and terrified of losing
something irreplaceable.

That last sentence drives every engineering decision in this repo.

---

## Non-negotiable safety principles

These are not guidelines. Do not write code that violates them, and flag it if asked to.

1. **Originals are never modified or moved.** Every operation is a copy. The source device
   is opened read-only wherever the platform allows it.
2. **Nothing is ever deleted.** Deduplication marks variants and links them to a primary.
   It never removes bytes. There is no delete path in v1.
3. **Every copy is verified.** Hash the destination after writing and compare to the source
   hash before marking the file placed. An unverified copy is a failed copy.
4. **Every operation is resumable.** State lives in the catalog, not in memory. Killing the
   process at any point and restarting must converge without duplicating work.
5. **Every discovered file gets a terminal disposition.** At the end of a run, the count of
   files discovered must equal the sum of files placed, deduped, skipped, and failed. If it
   does not balance, that is a P0 bug, not a rounding error.
6. **The catalog is the source of truth.** Not the destination folder layout. The organized
   tree is a projection that can be regenerated.

Corollary: because nothing is destroyed, deduplication is a *presentation* decision rather
than a destructive operation. This means we can ship a conservative matcher now and rerun a
better one later against files we already have. Tune for precision. A missed duplicate is a
minor annoyance; a false merge that hides a unique photo is the thing users fear most.

---

## Stack

| Layer | Choice | Notes |
|---|---|---|
| Ingestion engine | C# / .NET 9 | Self-contained single-file publish for `win-x64`, `osx-arm64`, `osx-x64` |
| Local catalog | SQLite via `Microsoft.Data.Sqlite` | WAL mode. Not the legacy `System.Data.SQLite` used in v1 |
| Image metadata | `MetadataExtractor` | Reads EXIF headers without decoding pixels |
| Image decode | `SkiaSharp` | For perceptual hashing and thumbnails only |
| Video metadata | `ffprobe` (bundled binary) | Shell out, parse JSON |
| Exotic formats | `exiftool` (optional fallback) | Only when MetadataExtractor returns nothing |
| Local UI | React + TypeScript + Vite | Served by the agent over `localhost` |
| Cloud data | Supabase (Postgres + Auth + RLS) | Rent it; the backend is not the differentiator |
| Blob storage | Cloudflare R2 | Zero egress fees, which matters enormously here |
| Web viewer | Same React codebase | Deployed separately, talks to Supabase + R2 |

### Library constraints

- **Never use `System.Drawing` / `System.Drawing.Common`.** It is Windows-only from .NET 6
  onward and is the single biggest blocker in the v1 codebase.
- **Do not use SixLabors.ImageSharp.** Its split license requires a paid commercial license
  above a revenue threshold. SkiaSharp (MIT) or Magick.NET (Apache 2.0) are the safe picks.
- HEIC/HEIF decoding needs `libheif`. Verify SkiaSharp's HEIF support on both platforms
  early; fall back to Magick.NET for that format if needed. **HEIC is not optional.** Every
  iPhone since 2017 shoots it by default, so skipping it means skipping most of the last
  eight years of anyone's photos.

---

## Repo layout

```
CLAUDE.md
docs/
src/
  PhotoWalker.Core/        Domain model, catalog, pipeline stages. No I/O framework deps.
  PhotoWalker.Platform/    OS-specific: device enumeration, volume identity, mount detection
  PhotoWalker.Agent/       Console host + local HTTP API + job runner
  PhotoWalker.Cli/         Headless entry point for scripting and tests
  web/                     React app (local UI and cloud viewer share components)
tests/
  PhotoWalker.Core.Tests/
  PhotoWalker.Integration.Tests/   Runs against generated fixture trees
fixtures/                  Synthetic photo trees for tests; see tests README
legacy/                    v1 WinForms source. Reference only. Never built, never edited.
```

`PhotoWalker.Core` must not reference `PhotoWalker.Platform` directly. Device identity goes
through `IDeviceIdentityProvider` so the Windows WMI path and the macOS IOKit/`diskutil`
path are swappable and testable.

---

## Pipeline

Seven stages. Each is a queue backed by a `state` column on `files`, each is idempotent,
each can run with parallel workers, each can be resumed.

```
Enumerate → Inventory → Extract → Resolve → Match → Materialize → Reconcile
```

| Stage | Does | Reads file bytes? |
|---|---|---|
| Enumerate | Discover sources (drives, folders, export archives) | No |
| Inventory | Walk trees, record path/size/timestamps | No |
| Extract | Content hash, EXIF, ffprobe, perceptual hash, thumbnail | Yes |
| Resolve | Decide capture date and event label per file | No |
| Match | Group exact dupes, near dupes, bursts, Live Photos | No |
| Materialize | Copy to organized tree and/or upload to cloud, verify | Yes |
| Reconcile | Balance the books, emit the report | No |

Keeping Inventory separate from Extract matters: a full inventory of a 2TB drive takes
minutes and lets us show the user a real preview before committing to hours of hashing.

---

## Domain knowledge carried over from v1

The v1 WinForms app (in `legacy/`) worked. These pieces encode hard-won knowledge and
should be ported deliberately rather than reinvented. See `docs/SALVAGE.md`.

`legacy/` is reference material, not a build target. Read it freely, never edit it, and
never wire it into the solution.

- **Folder-name heuristics.** `100CANON` is camera noise; `Prom 2004` is signal. The DCF
  regex `^[0-9]{3}[a-zA-Z0-9._-]{5}$`, the generic-folder blacklist, and the date-shaped
  folder detection all came from real drives.
- **Minimum-timestamp heuristic.** Take the *minimum* of filesystem created, filesystem
  modified, and EXIF capture time. Filesystem timestamps only ever get pushed forward by
  copies, backups, and restores, so the floor is the best available guess at truth.
- **Device registry.** Track source devices by hardware serial with scan and copy history.
  This answers "did I already do Grandma's blue thumb drive?", which is the question that
  actually haunts users. Almost no consumer tool does this. It is a differentiator, not a
  detail.

---

## Conventions

- Async all the way down. No `Application.DoEvents()`, no sync-over-async.
- `Directory.EnumerateFiles`, never `GetFiles`. Do not materialize directory arrays.
- Iterative tree walking with an explicit stack, not recursion. Detect symlink and junction
  cycles by tracking resolved real paths. This bites harder on macOS.
- All timestamps stored UTC as epoch milliseconds, with a separate nullable offset column
  where local time is known. Never store naive local time.
- Hashing: BLAKE3 or XxHash128 for the content hash. It is a dedup key, not a security
  primitive, so cryptographic strength is not required. Do not use MD5 (v1 did).
- Errors are recorded on the file row and the run continues. A single unreadable file must
  never abort a scan of 400,000 files.
- Log structured, not free text. Every log line carries `run_id` and `file_id` where known.

---

## Testing

Integration tests generate synthetic source trees under `fixtures/` covering: files with no
EXIF, files with stripped EXIF but meaningful folder names, HEIC + MOV Live Photo pairs,
burst sequences, the same image at three resolutions, Google Takeout sidecar JSON layouts,
filenames with unicode and emoji, deeply nested trees, and symlink cycles.

A change to matching logic must come with a fixture case demonstrating it.

---

## What not to build yet

Face recognition, ML-based tagging, sharing and permissions beyond a single owner, mobile
apps, and anything that deletes. All out of scope until the ingest pipeline is trustworthy
and the reconciliation report balances on real user data.
