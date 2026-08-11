# Port plan

Eight phases. Sequenced so that a working, cross-platform, trustworthy local tool exists by
the end of Phase 3, before any cloud work starts. That matters because the local tool is
testable against real drives and is what proves the concept.

Each phase has acceptance criteria. Do not start the next phase until they pass.

---

## Phase 0 — Scaffold

**Goal:** an empty solution that builds and publishes on both platforms.

- Create the solution structure from CLAUDE.md's repo layout.
- Target .NET 9. Enable nullable reference types and `TreatWarningsAsErrors`.
- Set up `dotnet publish` profiles for `win-x64`, `osx-arm64`, `osx-x64`, all
  self-contained single-file.
- GitHub Actions: build, test, and publish all three targets on push.
- Add `Microsoft.Data.Sqlite`, `MetadataExtractor`, `SkiaSharp`.
- Vendor `ffprobe` binaries for all three targets, with a licensing note in `THIRD-PARTY.md`.
- Bare `PhotoWalker.Cli` that prints version and platform.

**Acceptance:** CI produces three runnable binaries. Each prints its version on a real
Windows machine and a real Mac.

---

## Phase 1 — Catalog and Inventory

**Goal:** point it at a drive, get a complete, resumable, reconciled inventory. No content
reads at all.

- Apply `schema-local.sql`. Build a migration runner keyed on `schema_version`.
- `Catalog` repository with all state transitions.
- `IDeviceIdentityProvider`: Windows WMI implementation (port from v1's
  `FileHelpers.GetDriveInformation`), macOS `diskutil`/`system_profiler` implementation.
- Composed identity hashing plus the `sources` upsert.
- Iterative tree walker using `EnumerateFiles`, with symlink and junction cycle detection
  via resolved real-path tracking.
- `Inventory` stage: one `files` row per file, media kind classified by extension.
- `Reconcile` stage and the report, even though most dispositions will be null this early.
- `photowalker inventory --source <path>` CLI verb.

**Acceptance:**
- Inventory a 500GB drive with 200,000+ files without crashing or exhausting memory.
- Kill the process mid-run, restart, and it resumes without duplicate rows.
- Rerun a completed inventory: zero new rows, zero errors.
- A symlink loop does not hang the walker.
- Reconciliation report shows `discovered` matching the OS file count within a documented,
  explained delta (permission-denied entries, etc).

---

## Phase 2 — Extraction and Resolution

**Goal:** know what every file actually is and when it was actually taken.

- Content hashing (BLAKE3 or XxHash128), streamed, with a configurable buffer.
- EXIF via `MetadataExtractor`. **Never `System.Drawing`.**
- Video metadata via bundled `ffprobe`, JSON parsed.
- Port `GetParentFolder` heuristics verbatim into `Resolution/FolderEventLabeler`: the DCF
  regex, the generic-folder blacklist, the date-shaped folder detection.
- Port `GetMinimumImageTimeStamp` into `Resolution/CaptureDateResolver`, extended to record
  `capture_source` and `capture_confidence` rather than just returning a date.
- Filename-pattern date extraction as a fallback tier (`IMG_20140612_143022`,
  `2014-06-12 14.30.22`, `Screenshot_20140612`, WhatsApp's `IMG-20140612-WA0001`).
- Expand the extension lists. **HEIC/HEIF, WEBP, DNG, CR2, CR3, NEF, ARW, ORF, RW2** for
  images. **M4V, 3GP, MTS, M2TS, MKV, WEBM** for video. Fix v1's `.XSLSX` typo and the
  duplicated `.VSD` / `.WMV` entries.
- Thumbnail generation via SkiaSharp.
- Parallel worker pool with drive-type-aware concurrency.

**Acceptance:**
- Extract 100,000 mixed files including HEIC and raw formats with no unhandled exceptions.
- Corrupt/truncated files are recorded as `failed_unreadable` and the run continues.
- `capture_source` distribution on a real drive is reported and looks sane (most files
  `exif`, not most files `fs_minimum`).
- Benchmark against v1's `System.Drawing` path on the same corpus. Expect a large speedup;
  record the actual number.
- Runs on macOS with the same results as Windows on the same fixture tree.

---

## Phase 3 — Local materialization

**Goal:** feature parity with v1, cross-platform, plus verification and resume. This is the
first genuinely shippable artifact.

- `DestinationPathBuilder` implementing the layout in ARCHITECTURE.md, including
  `_unknown-date/` and collision suffixing.
- Copy with verification: stream, hash while writing, compare, write the `placements` row
  only on match. Fail as `failed_copy_verify` on mismatch.
- Preserve timestamps on the destination as v1 did.
- Free-space pre-check before starting; refuse rather than half-fill a disk.
- Full reconciliation: every file ends with a non-null `disposition`.
- CLI: `photowalker copy --source <id> --dest <path>`.

**Acceptance:**
- Copy a full drive. Reconciliation balances exactly, `unaccounted = 0`.
- Every placement has `verify_ok = 1`.
- Kill mid-copy, restart, no duplicate files and no re-copying of verified files.
- Point at the same destination twice: second run copies nothing new.
- Byte-for-byte comparison of a sample of 100 destination files against sources.
- Run on macOS against a drive previously processed on Windows; same file count.

---

## Phase 4 — Local UI

**Goal:** a non-technical person can drive it.

- Agent host: loopback-only HTTP on 7317, per-session token, serves the React bundle.
- Job scheduler with progress streaming (SSE or polling; SSE preferred).
- Screens: source picker, scan preview with year histogram and extension breakdown,
  run progress, reconciliation report.
- Vite build, `local` target.

**Acceptance:** someone who has not seen the codebase completes a full drive ingest without
touching a terminal. Watch them do it; do not ask them.

---

## Phase 5 — Deduplication

**Goal:** implement `DEDUP.md`.

- dHash with EXIF-orientation normalization.
- Band-indexed candidate lookup via `phash_bands`.
- Tier 0 and Tier 1 matchers. Tier 2 coded but config-gated off.
- Live Photo pairing, burst detection, sidecar pairing.
- Primary selection ranking.
- Incremental rematching when a new source is added.
- Group review UI (needed less than expected given auto-merge, but needed for split/promote).
- The full fixture suite from DEDUP.md.

**Acceptance:**
- Every fixture case in the DEDUP.md table passes.
- **Zero false merges** on the sunset and snow-scene fixtures. This is the gate.
- Adding a fourth source attaches variants to existing groups without reprocessing.
- Report dedup rate on a real corpus and eyeball a random sample of 50 groups by hand.

---

## Phase 6 — Cloud upload

**Goal:** bytes land in R2, metadata lands in Postgres, nothing is trusted until verified.

- Supabase project, `schema-cloud.sql` applied, RLS policies tested from an unprivileged
  client.
- Auth flow in the agent (device-code style; do not ask users to paste tokens).
- Edge function issuing presigned R2 PUT URLs.
- Upload worker: multipart above 100MB, per-part resume, backoff on 5xx.
- Destination hash verification before flipping `upload_state` to `available`.
- Thumbnail upload alongside originals.
- Bandwidth throttle setting; people are doing this on home connections.

**Acceptance:**
- Upload 50GB, kill the network mid-transfer, resume, complete with all hashes verified.
- RLS: an authenticated user who is not a member cannot read another collection's assets.
  Test this adversarially, not just by reading the policy.
- Close the laptop mid-upload, reopen, upload resumes.
- Cost model documented against real measured numbers for a 500GB collection.

---

## Phase 7 — Web viewer

**Goal:** the family can look at it.

- `cloud` Vite target sharing components with the local UI.
- Timeline gallery grouped by year and month, mirroring the folder projection.
- Group tiles expand to variants and burst frames.
- Event-label browsing, source-provenance display ("from Mom's blue thumb drive").
- Search by date range, media kind, camera, event label.
- Original-file download; bulk download as ZIP.
- Read-only member invitations.

**Acceptance:** a family member on a phone browser finds a specific photo by date without
instruction. Gallery of 50,000 assets scrolls smoothly.

---

## Phase 8 — Cloud source ingestion

**Goal:** Google Takeout, Facebook, Instagram.

- `TakeoutArchiveReader`: stream ZIPs without full extraction, pair sidecar `.json` files
  to media, prefer sidecar timestamps over the frequently-wrong embedded EXIF.
- Handle the sidecar naming edge cases: truncated long filenames, `(1)` collision suffixes,
  and the several inconsistent conventions Takeout has used over the years.
- `FacebookExportReader`, `InstagramExportReader`.
- Onboarding guidance for account access on behalf of a deceased relative: Google Inactive
  Account Manager, Apple Legacy Contact, Facebook memorialization.

**Acceptance:**
- A real multi-part Takeout archive ingests with capture dates sourced from sidecars, and
  `capture_source = 'sidecar_json'` dominates rather than `fs_minimum`.
- Photos present both on a local drive and in Takeout group correctly as variants.

---

## Sequencing notes

Phases 1 through 3 are the foundation and should not be shortcut. A tool that reliably
inventories, extracts, and verifiably copies is already useful and already differentiated,
even with no dedup and no cloud.

Phase 5 can be deferred or run in parallel with Phase 6 if cloud economics need proving
sooner. Dedup improves storage cost but is not a prerequisite for correctness, precisely
because nothing is deleted.

Do not build Phase 7 before Phase 6's verification is solid. A gallery showing assets whose
uploads were never hash-verified is worse than no gallery.
