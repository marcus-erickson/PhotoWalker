# Deduplication and grouping

## The cost asymmetry that drives everything here

This is personal, irreplaceable data. The two failure modes are not equally bad.

- **False negative** (miss a duplicate, keep both copies): the user has a slightly messier
  library and pays for a little extra storage. Mildly annoying.
- **False positive** (declare two distinct photos identical, hide one behind the other):
  the user believes a unique photo of their late mother is gone. Catastrophic for trust.

So: **tune for precision, accept mediocre recall.** Every threshold in this document errs
toward "not a duplicate" when uncertain.

Because nothing is ever deleted (CLAUDE.md principle #2), grouping is a display decision.
A wrong grouping collapses two photos into one tile in the gallery; expanding the tile
still shows both, and both sets of bytes still exist. This is what makes a conservative
v1 matcher safe to ship, and it means we can rerun a better matcher later against files
we already have. That is why `asset_groups.matcher_version` exists.

---

## Why v1's approach caught only the easy half

v1 compared filename, size, minimum timestamp, and optionally image dimensions, but only
between the source file and the **single computed destination path**. That is collision
handling, not deduplication. The same photo arriving from a different drive, landing in a
different month folder, or carrying a different filename was never even compared.

Beyond the structural problem, each individual signal is weak on a real mixed corpus:

**Byte-identical hashing catches less than you would expect.** Facebook, Instagram,
WhatsApp, iMessage, and Google Photos all re-encode on upload. The same wedding photo
pulled from three sources has three different content hashes. On a corpus that includes
cloud exports, exact hashing typically catches around half the real duplicates.

**Filenames actively mislead.** `IMG_0001.JPG` collides across decades and devices. Google
Takeout renames collisions to `IMG_1234(1).jpg`. Scanner software emits `scan001.tif`
repeatedly. Filename agreement is weak evidence; filename disagreement is no evidence at all.

**Filesystem timestamps are unreliable.** Copying to a thumb drive or restoring from
backup rewrites them. Timezone is usually unrecorded, so the same moment appears at
different hours depending on which machine wrote the file.

**EXIF `DateTimeOriginal` is trustworthy when present** but is frequently stripped by
social platforms, absent on scans, and wrong on cameras whose clock was never set.

---

## Tiered matching

Three tiers. Tier 0 and 1 run automatically; tier 2 exists but is **disabled in v1**.

### Tier 0 — exact duplicate

Same `size_bytes` AND same `content_hash`.

- Auto-merge, no human review, confidence 1.0.
- Group kind `exact_duplicate`, `auto_merged = 1`.
- Cheap: size is a pre-filter, so only same-size candidates get hashed against each other.

There is no realistic false-positive risk here. A 128-bit hash collision on a corpus of a
few million files does not happen.

### Tier 1 — near duplicate

Perceptual hash Hamming distance **≤ 4** on a 64-bit dHash, **and** capture dates that
agree within 2 seconds when both files have a `capture_source` of `exif`, `quicktime`, or
`sidecar_json`.

- Auto-group with confidence derived from distance, `auto_merged = 1`.
- Group kind `near_duplicate`.
- If either file's capture date is low-confidence (`fs_minimum`, `folder_name`, `none`),
  require distance ≤ 2 instead. Weaker date evidence demands stronger visual evidence.

Distance 4 is deliberately tighter than the 8 to 10 commonly recommended. It catches
resizes and recompressions, which is the bulk of real-world near-duplicates, while
avoiding the class of false positive that distance 8+ introduces: visually similar but
distinct photos, especially low-detail images like sunsets, snow scenes, and dark
interiors, which produce clustered hashes.

### Tier 2 — loose visual match (disabled in v1)

Distance 5 to 10 with no date corroboration. This is where the review queue and the false
positives both live.

Build the code path, gate it behind a config flag, leave it off. Revisit only after real
user data shows tier 0 and 1 leaving too much on the table. This is the single largest
scope cut available and it costs almost nothing.

---

## Perceptual hashing

Use **dHash (difference hash), 64-bit**, as the primary algorithm.

1. Decode, convert to grayscale, resize to 9x8 using a box or bilinear filter.
2. For each row, compare each pixel to its right neighbour; emit 1 if brighter.
3. 8 rows x 8 comparisons = 64 bits.

dHash is chosen over pHash because it is faster, has no DCT dependency, and is measurably
more robust to the gamma and JPEG-quality shifts that social-platform re-encoding
introduces. pHash is more robust to rotation, which barely matters here.

**Normalize orientation before hashing.** Apply the EXIF orientation tag so a photo stored
rotated hashes the same as its already-rotated copy. Getting this wrong silently halves
your match rate.

Store the algorithm and version in `perceptual_hashes` so an improved implementation can
coexist with the old values rather than requiring a full recompute.

### Candidate lookup without an O(n²) scan

Comparing every hash against every other hash is 10¹² operations on a million files.

Split each 64-bit hash into four 16-bit bands and index them in `phash_bands`. Two hashes
within Hamming distance 4 must, by pigeonhole, agree exactly on at least one band. So:

1. For a query hash, look up all files sharing any of its four band values.
2. Compute exact Hamming distance in memory against that candidate set only.

This reduces the search to a few thousand comparisons per file. It is exact for distance
≤ 3 and very nearly exact at 4, which is fine given we are erring conservative anyway.

### Do not hash these

- **Videos.** Perceptual hashing of video is a different problem. For video, match on
  duration within 500ms + resolution + codec + a content hash of the first, middle, and
  last 8MB. Full-file hashing of a 4GB video is wasteful and rarely necessary.
- **Documents.** Content hash only. There is no perceptual equivalent worth building.
- **Images below 100x100 px.** Icons, sprites, and web cache junk produce meaningless
  hashes that cluster heavily. Content hash only.

---

## Grouping that is not deduplication

Three cases produce groups but are explicitly **not** duplicates. Getting these wrong is a
common way photo tools annoy people.

### Live Photos

An iPhone Live Photo is a `.HEIC` plus a `.MOV` with the same basename in the same folder,
usually sharing a `ContentIdentifier` in metadata. Group them as `live_photo` with the
image as primary and the video as `motion_component`.

Never split the pair, never treat the `.MOV` as a standalone video, and never let one half
be filtered out by a media-kind filter that keeps the other. Same handling for Android
motion photos, Samsung's variant, and Google's `MVIMG_` prefix.

### Bursts

Multiple frames captured within a short window by the same camera. Detect as: same
`camera_model`, capture times within 2 seconds of each other, three or more frames.

Group as `burst`, pick a primary, collapse in the gallery, but **do not call them
duplicates and do not label them as such in the UI**. Ten shots of the kids at the beach
are not redundancy, they are a moment. The user gets one tile that expands to ten.

### Sidecar pairs

`.XMP`, Google Takeout `.json`, and raw+JPEG pairs shot together. Group as `sidecar_pair`.
The sidecar is never shown as its own gallery item but its metadata is merged into the
primary and its bytes are still preserved.

---

## Choosing the primary

When a group forms, the primary is the member the gallery shows and the one that gets
`disposition = 'placed_primary'`. Rank by, in order:

1. **Largest pixel area** (`width * height`). Resolution is the thing users care about most.
2. **Highest capture-date confidence.** A copy that retained its EXIF is more useful than
   one that was stripped, even at equal resolution.
3. **Largest `size_bytes`.** Proxy for less aggressive compression at equal dimensions.
4. **Most complete metadata.** Count of non-null fields in `file_metadata`.
5. **Earliest `discovered_at`.** Deterministic tiebreak so reruns are stable.

Record the choice so it can be revisited. Users occasionally want to promote a different
member, and the UI should allow it without any file operations.

---

## Cross-source behaviour

Deduplication is global across the whole collection, not per-source. That is the entire
point: the same photo on the laptop, the thumb drive, and the Facebook export should
collapse to one gallery tile with three variants, each showing where it came from.

This means Match cannot run per-source in isolation. It runs across all files in the
catalog whose state is `resolved`, and reruns incrementally as new sources are added.
Adding a fourth drive must be able to attach new variants to existing groups without
reprocessing the first three.

---

## What we are explicitly not doing in v1

- **Crop detection.** dHash fails on crops. Detecting them properly needs keypoint matching
  (ORB/SIFT) or embeddings. Real, but expensive and false-positive-prone.
- **Semantic similarity via embeddings.** "These are both photos of the same birthday cake"
  is a different product feature than deduplication, and conflating them causes exactly the
  false merges we are trying to avoid.
- **Face-based grouping.** Out of scope entirely for now. See CLAUDE.md.

---

## Test fixtures required

Any change to matching logic ships with a fixture case. Minimum coverage:

| Case | Expected |
|---|---|
| Byte-identical file in two folders | Tier 0, auto-merged |
| Same image at 100%, 50%, 25% scale | Tier 1, one group of 3 |
| Same image re-encoded at JPEG q60 | Tier 1 |
| Same image, EXIF stripped | Tier 1 via tightened distance ≤ 2 |
| Same image rotated 90° with EXIF orientation set | Tier 1 after orientation normalization |
| Two different sunsets, same beach, same evening | **No group.** Classic false positive |
| Two different snow scenes | **No group** |
| 10-frame burst | One `burst` group, not `near_duplicate` |
| HEIC + MOV Live Photo pair | One `live_photo` group, MOV as motion_component |
| Takeout JPEG + its `.json` sidecar | `sidecar_pair`, json never shown standalone |
| Same video at two resolutions | Grouped via duration+resolution rule, not phash |
| 500 identical 16x16 icons | Tier 0 only, no perceptual hashing attempted |
