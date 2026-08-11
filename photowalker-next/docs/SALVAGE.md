# Salvage map: PhotoWalker v1 → v2

The v1 source is in `legacy/`: a .NET Framework 4.7.2 WinForms app, about 7,000 lines. It
worked for a one-time job and encodes real domain knowledge in a few specific places.

`legacy/` is read-only reference. It is never built, never edited, and never referenced by
a project in `src/`. Paths below are relative to it, so `legacy/Classes/FileHelpers.cs`.

Rough split: **about 60% of the thinking survives, about 20% of the code.**

Read this before touching v1 source, so you know what to study and what to ignore.

---

## Port verbatim (or near enough)

### `legacy/Classes/FileHelpers.cs` → `Resolution/FolderEventLabeler.cs`

`GetParentFolder()` is the single most valuable function in v1. It decides whether a parent
folder name is meaningful (`Prom`, `Graduation`) or noise (`DCIM`, `Pictures`, `100CANON`,
`2004-06-12`). Port the logic exactly:

- The generic-folder blacklist (`Globals.baseImageFolders`, `baseVideoFolders`,
  `baseDocumentFolders`, `blacklistFolders`).
- The DCF regex `^[0-9]{3}[a-zA-Z0-9._-]{5}$`, which matches the camera file system
  standard for directories like `100CANON` and `101MSDCF`.
- The date-shaped folder patterns `^[0-9]{4}-[0-9]{2}-[0-9]{2}$` and
  `^[0-9]{2}-[0-9]{2}-[0-9]{4}$`.

Extend rather than replace: add `^[0-9]{4}$` (bare year), `^[0-9]{4}[-_][0-9]{2}$`
(year-month), `Camera Uploads`, `Saved Pictures`, `Screenshots`, `WhatsApp Images`,
`Camera Roll`, and `New Folder`. Make the lists data, not constants, so they can be tuned
without a rebuild.

### `legacy/Classes/FileHelpers.cs` → `Resolution/CaptureDateResolver.cs`

`GetMinimumImageTimeStamp()` takes the **minimum** of filesystem created, filesystem
modified, and EXIF capture time. This is a genuinely good heuristic: filesystem timestamps
only ever get pushed forward by copies, backups, and restores, so the floor is the best
available estimate of truth.

Port the idea, but change the signature. v1 returned a bare `DateTime`. v2 must return the
date **plus** `capture_source` and `capture_confidence`, because downstream matching needs
to know whether a date is trustworthy EXIF or a filesystem guess (see DEDUP.md tier 1).

Resolution order:

1. EXIF `DateTimeOriginal` (0x9003) → confidence 0.95
2. EXIF `DateTime` (0x0132) → confidence 0.85
3. QuickTime creation date for video → confidence 0.9
4. Takeout/XMP sidecar timestamp → confidence 0.9
5. Filename pattern → confidence 0.7
6. Minimum of filesystem timestamps → confidence 0.3
7. Nothing → confidence 0.0, routes the file to `_unknown-date/`

### `legacy/StorageDevice.cs` + `legacy/database/*.db` schema → `sources` table

The device registry concept transfers directly and is v1's best structural idea. The scan
and copy statistics (`totalFiles`, `imageFiles`, `filesCopiedWithErrors`, etc.) become
derived queries over `files` rather than denormalized columns, so they cannot drift out of
sync with reality the way they can in v1.

Keep the `friendlyName` and `hideDevice` concepts. Both are real UX needs.

---

## Port with significant changes

### `legacy/Classes/FileHelpers.cs` device enumeration → `PhotoWalker.Platform`

`GetDriveInformation()` and `GetDriveLetter()` use WMI `Win32_DiskDrive` and
`Win32_LogicalDiskToPartition`. The queries are correct and worth keeping as the Windows
implementation of `IDeviceIdentityProvider`. They are also Windows-only, so a macOS sibling
using `diskutil info -plist` and `system_profiler SPUSBDataType` has to exist alongside.

Change the identity composition. v1 built `identifier` as `model + " " + serialNumber`,
which breaks when a cheap enclosure reports an empty or duplicated serial. v2 composes
serial, model, capacity, and volume label, hashes them, and stores the raw components so
the composition can be revised later without rescanning.

### `legacy/FileCrawler.cs` and `legacy/FormCopy.CrawlFolder()` → `Sources/LocalTreeReader.cs`

The traversal shape is fine but needs four changes:

1. `Directory.GetFiles` → `Directory.EnumerateFiles`. v1 materializes the entire array
   before iterating, which is a memory problem on large folders.
2. Recursion → explicit stack. Deep or symlinked trees can blow the stack.
3. Add symlink and junction cycle detection by tracking resolved real paths. This bites
   harder on macOS than Windows.
4. Separate traversal from action. v1's `FormCopy.CrawlFolder` walks, decides, copies, and
   updates the UI in one method. In v2, Inventory walks and records; other stages act.

### `legacy/LocalDriveHelpers.FileFastCopy()` → `Materialize/VerifiedCopier.cs`

The buffered copy loop is fine. What is missing is verification: v1 writes bytes, sets
timestamps, and trusts it worked. v2 hashes while streaming and compares against the source
hash before writing the `placements` row. An unverified copy is a failed copy.

Keep the timestamp preservation behaviour.

### `legacy/Globals.cs` extension lists → configuration

The lists transfer but need expansion and fixes. See the bugs section below.

---

## Replace entirely

### All `System.Drawing` usage

`IsValidImage()`, `GetImageMetaData()`, `GetPictureTakenTime()`, `GetImageDateProperty()`,
and `IsDuplicateImageFull()` all construct a `System.Drawing.Bitmap`.

Two problems. `System.Drawing.Common` is Windows-only from .NET 6 onward, which is the
single biggest blocker to the Mac port. And it fully decodes every image just to read a
date, then `IsValidImage()` decodes each one a second time during file matching.

Replace with `MetadataExtractor`, which reads EXIF headers without touching pixel data.
Decode only when a perceptual hash or thumbnail is actually needed, and then via SkiaSharp.
Expect a large speedup as a side effect; measure it and record the number.

### `IsDuplicateImageQuick()` / `IsDuplicateImageFull()`

Discard. These compare a source file against **one computed destination path**, which is
collision handling rather than deduplication. See DEDUP.md for the replacement.

### `legacy/SQLHelper.cs`

Discard. It uses the legacy `System.Data.SQLite` provider, hardcodes
`C:\devel\PhotoWalker\database`, holds a single static connection, and swallows every
exception into an empty catch. Replace with `Microsoft.Data.Sqlite`, connection-per-unit-of-
work, WAL mode, and a proper migration runner.

`GetMd5Hash()` also goes. MD5 is not wrong for dedup (it is a lookup key, not a security
primitive), but BLAKE3 and XxHash128 are substantially faster on the multi-terabyte corpora
this tool is aimed at.

### All `legacy/Form*.cs` and `legacy/Form*.Designer.cs`

Discard. WinForms is Windows-only and the v1 forms mix presentation, traversal, business
logic, and progress reporting in the same methods. `FormCopy.cs` in particular has file
copying, destination-path calculation, duplicate handling, statistics, and
`Application.DoEvents()` UI pumping all inside one nested method.

The *screen flow*, though, is worth keeping as a UX reference: welcome → device list →
scan → review → copy → summary. That sequence is sound and Phase 4 should follow it.

### `legacy/Helpers.ApplySkin()` and the `Globals` colour block

Discard. CSS.

---

## Bugs in v1 not to carry forward

Found while reading. Each is real and each would silently degrade v2 if reproduced.

| Location | Bug | Impact |
|---|---|---|
| `Globals.WriteSettings()` | Assigns `Properties.Settings.Default.CopyImageFiles` four consecutive times instead of `CopyVideoFiles`, `CopyOfficeFiles`, `CopyAudioFiles` | Video, Office, and Audio preferences never persist across sessions |
| `FormCopy.CrawlFolder()` | Blacklist check compares the **full path** (`childFolder.ToUpper()`) against bare names like `"WINDOWS"` | The folder blacklist never matches in the copy path. It works in `GetParentFolder` only because that passes just the folder name |
| `Globals.imageExtensions` | No `.HEIC` or `.HEIF` | Skips most photos from any iPhone since 2017, which is the majority of the last eight years of most people's libraries. Also missing `.WEBP` and all raw formats |
| `Globals.officeExtensions` | `.XSLSX` typo for `.XLSX`; `.VSD` listed twice | Excel files are silently skipped |
| `Globals.audioExtensions` | `.WMV` appears in both video and audio lists | Ambiguous media-kind classification |
| `SQLHelper.DeleteRow()` | `String.Format` passed `rowIndex` as an unused second argument alongside a parameterized `@id` | Harmless, but signals the pattern was not understood; do not copy the shape |
| `FileCrawler.CrawlFolder()` | Returns `true` (cancel) on any file exception, aborting the entire crawl | A single unreadable file kills a 400,000-file scan |
| `Globals.GetImageFolder()` / `GetVideoFolder()` | Stubs that return `""` with only a comment body | Dead code; the real logic ended up in `FileHelpers.GetParentFolder` |
| `FormCopy.CrawlFolder()` | `foldersCopied` increments only when a folder's first matching file is copied | Folder counts in the summary are wrong whenever a folder's files are all duplicates |

---

## Data migration

`legacy/database/Garza_Devices.db` and `legacy/database/Erickson_Devices.db` contain 17 and several
`StorageDevices` rows respectively, with empty `Files` tables.

The device rows are worth migrating as a test fixture for the `sources` upsert, since they
are real hardware identity strings from real drives. Write a one-shot import that maps the
old `StorageDevices` columns onto `sources`, deriving `identity_hash` from the same raw
components. Do not attempt to migrate statistics; recompute them.

The empty `Files` tables are the clearest single statement of what v1 was missing.
