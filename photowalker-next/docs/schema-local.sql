-- PhotoWalker local catalog (SQLite)
--
-- This is the file that v1 was missing. v1 had a device registry but its `Files` table
-- was never populated and had no hash column, so deduplication could only ever compare a
-- source file against the single computed destination path. Everything good in this
-- product (global dedup, crash resume, reconciliation, rerunning a better matcher later)
-- depends on there being one durable row per physical file.
--
-- Conventions:
--   * All timestamps are epoch milliseconds UTC (INTEGER). Never naive local time.
--   * Local wall-clock offset, where known, is a separate nullable minutes column.
--   * Hashes are lowercase hex TEXT.
--   * Enum-ish columns are TEXT with a CHECK constraint, for readability during debugging.

PRAGMA journal_mode = WAL;
PRAGMA foreign_keys = ON;
PRAGMA synchronous = NORMAL;

-- ---------------------------------------------------------------------------
-- Schema versioning
-- ---------------------------------------------------------------------------

CREATE TABLE IF NOT EXISTS schema_version (
    version     INTEGER NOT NULL,
    applied_at  INTEGER NOT NULL
);

-- ---------------------------------------------------------------------------
-- Sources: a device, folder, or export archive that files came from.
-- Direct descendant of v1's StorageDevices table, which was its best idea.
-- ---------------------------------------------------------------------------

CREATE TABLE sources (
    id                  INTEGER PRIMARY KEY,

    -- Composed stable identity. Hash of serial + model + capacity + volume label.
    -- Composed rather than raw serial because cheap USB enclosures report missing or
    -- duplicated serials, and the same drive reports differently on Windows vs macOS.
    identity_hash       TEXT NOT NULL UNIQUE,

    kind                TEXT NOT NULL
                        CHECK (kind IN ('fixed_disk','removable','optical','network',
                                        'folder','takeout_archive','facebook_export',
                                        'instagram_export','icloud_export')),

    -- Raw identity components, kept so identity logic can be revised without rescanning
    serial_number       TEXT,
    model               TEXT,
    manufacturer        TEXT,
    interface_type      TEXT,
    volume_label        TEXT,
    capacity_bytes      INTEGER,

    friendly_name       TEXT,      -- user-supplied: "Mom's blue thumb drive"
    last_mount_path     TEXT,      -- where it was last seen; changes between sessions

    first_seen_at       INTEGER NOT NULL,
    last_seen_at        INTEGER,
    inventoried_at      INTEGER,
    extracted_at        INTEGER,
    materialized_at     INTEGER,

    hidden              INTEGER NOT NULL DEFAULT 0,
    notes               TEXT
);

CREATE INDEX idx_sources_kind ON sources(kind);

-- ---------------------------------------------------------------------------
-- Files: one row per physical file discovered. The heart of the catalog.
-- ---------------------------------------------------------------------------

CREATE TABLE files (
    id                  INTEGER PRIMARY KEY,
    source_id           INTEGER NOT NULL REFERENCES sources(id) ON DELETE CASCADE,

    relative_path       TEXT NOT NULL,   -- path within the source, forward-slash normalized
    filename            TEXT NOT NULL,
    extension           TEXT,            -- lowercase, with leading dot

    size_bytes          INTEGER NOT NULL,
    fs_created_utc      INTEGER,
    fs_modified_utc     INTEGER,

    media_kind          TEXT NOT NULL DEFAULT 'unknown'
                        CHECK (media_kind IN ('image','video','audio','document','archive',
                                              'sidecar','other','unknown')),

    -- Content hash. BLAKE3 or XxHash128 -- this is a dedup key, not a security primitive.
    content_hash        TEXT,
    hashed_at           INTEGER,

    state               TEXT NOT NULL DEFAULT 'inventoried'
                        CHECK (state IN ('inventoried','extracting','extracted','resolved',
                                         'matched','materializing','placed','skipped',
                                         'failed')),

    -- Terminal disposition. Every file must end with a non-null value here or the
    -- reconciliation report will not balance. See v_reconciliation below.
    disposition         TEXT
                        CHECK (disposition IN ('placed_primary','placed_variant',
                                               'deduped_not_placed','skipped_by_filter',
                                               'skipped_unsupported','failed_unreadable',
                                               'failed_copy_verify')),

    error_code          TEXT,
    error_message       TEXT,
    attempt_count       INTEGER NOT NULL DEFAULT 0,

    discovered_at       INTEGER NOT NULL,
    updated_at          INTEGER NOT NULL,

    UNIQUE (source_id, relative_path)
);

-- Stage queues are driven off this. Partial indexes keep them tight on large catalogs.
CREATE INDEX idx_files_state         ON files(state) WHERE state != 'placed';
CREATE INDEX idx_files_content_hash  ON files(content_hash) WHERE content_hash IS NOT NULL;
CREATE INDEX idx_files_source        ON files(source_id);
CREATE INDEX idx_files_media_kind    ON files(media_kind);
CREATE INDEX idx_files_disposition   ON files(disposition);

-- ---------------------------------------------------------------------------
-- Extracted metadata. 1:1 with files, but split out because it is nullable-heavy
-- and only exists after the Extract stage.
-- ---------------------------------------------------------------------------

CREATE TABLE file_metadata (
    file_id             INTEGER PRIMARY KEY REFERENCES files(id) ON DELETE CASCADE,

    -- Resolved capture time and where it came from. Provenance matters: an EXIF date is
    -- trustworthy, a filesystem date is a fallback, a folder-name guess is a last resort.
    capture_utc         INTEGER,
    capture_offset_min  INTEGER,         -- local offset if recorded; usually NULL
    capture_source      TEXT
                        CHECK (capture_source IN ('exif','quicktime','sidecar_json',
                                                  'filename_pattern','folder_name',
                                                  'fs_minimum','none')),
    capture_confidence  REAL,            -- 0.0 to 1.0

    camera_make         TEXT,
    camera_model        TEXT,
    lens_model          TEXT,

    width               INTEGER,
    height              INTEGER,
    orientation         INTEGER,
    duration_ms         INTEGER,         -- video/audio
    codec               TEXT,

    gps_lat             REAL,
    gps_lon             REAL,
    gps_altitude_m      REAL,

    -- Event label derived from parent folder heuristics. "Prom", "Christmas at Grandmas".
    -- Empty when the folder was generic (Pictures, DCIM, 100CANON, 2004-06-12).
    folder_event_label  TEXT,

    thumbnail_path      TEXT,            -- local cache path
    raw_metadata_json   TEXT,            -- full extractor output, for later reprocessing

    extracted_at        INTEGER NOT NULL
);

CREATE INDEX idx_metadata_capture ON file_metadata(capture_utc);

-- ---------------------------------------------------------------------------
-- Perceptual hashes. Separate table because a file may have several (different
-- algorithms, or a rerun with an improved one) and we never discard the old values.
-- ---------------------------------------------------------------------------

CREATE TABLE perceptual_hashes (
    file_id             INTEGER NOT NULL REFERENCES files(id) ON DELETE CASCADE,
    algorithm           TEXT NOT NULL CHECK (algorithm IN ('dhash64','phash64','ahash64')),
    algorithm_version   INTEGER NOT NULL DEFAULT 1,
    hash                INTEGER NOT NULL,   -- 64-bit, stored as signed INTEGER
    computed_at         INTEGER NOT NULL,
    PRIMARY KEY (file_id, algorithm, algorithm_version)
);

-- Bucketed prefix for candidate lookup. Full Hamming comparison happens in memory over
-- the candidate set; see DEDUP.md for why we bucket on 16-bit bands.
CREATE TABLE phash_bands (
    file_id             INTEGER NOT NULL REFERENCES files(id) ON DELETE CASCADE,
    algorithm           TEXT NOT NULL,
    band_index          INTEGER NOT NULL CHECK (band_index BETWEEN 0 AND 3),
    band_value          INTEGER NOT NULL,
    PRIMARY KEY (file_id, algorithm, band_index)
);

CREATE INDEX idx_phash_bands_lookup ON phash_bands(algorithm, band_index, band_value);

-- ---------------------------------------------------------------------------
-- Asset groups: a logical photo or moment. One primary, zero or more variants.
-- Grouping is non-destructive; every member file still exists and is still placed
-- unless the user opts out of variant materialization.
-- ---------------------------------------------------------------------------

CREATE TABLE asset_groups (
    id                  INTEGER PRIMARY KEY,
    primary_file_id     INTEGER NOT NULL REFERENCES files(id),
    kind                TEXT NOT NULL
                        CHECK (kind IN ('exact_duplicate','near_duplicate','burst',
                                        'live_photo','sidecar_pair')),
    -- Cached count, maintained by the matcher for cheap gallery queries. It is a cache and
    -- can drift; anything that must be correct counts group_members directly, as
    -- v_pending_review does. (v1 denormalized its scan statistics onto StorageDevices and
    -- they drifted; do not repeat that with anything load-bearing.)
    member_count        INTEGER NOT NULL DEFAULT 1,
    confidence          REAL NOT NULL DEFAULT 1.0,
    auto_merged         INTEGER NOT NULL DEFAULT 0,  -- 1 = no human review needed
    reviewed_at         INTEGER,
    review_result       TEXT CHECK (review_result IN ('confirmed','rejected','split')),
    created_at          INTEGER NOT NULL,
    matcher_version     INTEGER NOT NULL
);

CREATE INDEX idx_groups_kind    ON asset_groups(kind);
CREATE INDEX idx_groups_review  ON asset_groups(reviewed_at) WHERE reviewed_at IS NULL;

CREATE TABLE group_members (
    group_id            INTEGER NOT NULL REFERENCES asset_groups(id) ON DELETE CASCADE,
    file_id             INTEGER NOT NULL REFERENCES files(id) ON DELETE CASCADE,
    role                TEXT NOT NULL
                        CHECK (role IN ('primary','variant','motion_component',
                                        'sidecar','burst_frame')),
    match_tier          INTEGER,     -- 0 exact, 1 near+date, 2 near only
    hamming_distance    INTEGER,     -- NULL for exact matches
    PRIMARY KEY (group_id, file_id)
);

CREATE INDEX idx_group_members_file ON group_members(file_id);

-- ---------------------------------------------------------------------------
-- Placements: where a file was actually written. A file may have several
-- (local organized tree AND cloud), so this is 1:many.
-- ---------------------------------------------------------------------------

CREATE TABLE placements (
    id                  INTEGER PRIMARY KEY,
    file_id             INTEGER NOT NULL REFERENCES files(id) ON DELETE CASCADE,
    destination_kind    TEXT NOT NULL CHECK (destination_kind IN ('local','cloud')),

    destination_path    TEXT NOT NULL,   -- local absolute path, or cloud object key
    bytes_written       INTEGER,

    -- Copy verification. A placement is not valid until verified_hash matches
    -- files.content_hash. This is principle #3 in CLAUDE.md.
    verified_hash       TEXT,
    verify_ok           INTEGER NOT NULL DEFAULT 0,
    verified_at         INTEGER,

    written_at          INTEGER NOT NULL,
    UNIQUE (file_id, destination_kind, destination_path)
);

CREATE INDEX idx_placements_file    ON placements(file_id);
CREATE INDEX idx_placements_unverified
    ON placements(verify_ok) WHERE verify_ok = 0;

-- ---------------------------------------------------------------------------
-- Runs: a unit of work the user initiated. Every log line and error carries a run_id.
-- ---------------------------------------------------------------------------

CREATE TABLE runs (
    id                  INTEGER PRIMARY KEY,
    source_id           INTEGER REFERENCES sources(id),
    stage               TEXT NOT NULL
                        CHECK (stage IN ('enumerate','inventory','extract','resolve',
                                         'match','materialize','reconcile')),
    state               TEXT NOT NULL
                        CHECK (state IN ('running','completed','cancelled','failed')),
    started_at          INTEGER NOT NULL,
    finished_at         INTEGER,
    files_seen          INTEGER NOT NULL DEFAULT 0,
    files_ok            INTEGER NOT NULL DEFAULT 0,
    files_failed        INTEGER NOT NULL DEFAULT 0,
    bytes_processed     INTEGER NOT NULL DEFAULT 0,
    config_json         TEXT,        -- filters and options in effect, for reproducibility
    error_message       TEXT
);

CREATE INDEX idx_runs_source ON runs(source_id, stage);

-- ---------------------------------------------------------------------------
-- Reconciliation. Principle #5: discovered must equal the sum of dispositions.
-- If any row in v_reconciliation has unaccounted != 0, that is a P0 bug.
-- ---------------------------------------------------------------------------

-- Implementation note: use explicit CASE WHEN rather than SUM(bool_expr). In SQLite
-- `NULL = 'x'` evaluates to NULL, so SUM over a column of NULL dispositions returns NULL
-- rather than 0, and the report renders blanks instead of zeros. The `f.id IS NOT NULL`
-- guard is needed because the LEFT JOIN produces one all-NULL row for a source that has
-- no files yet, which would otherwise be counted as 1 unaccounted file.

CREATE VIEW v_reconciliation AS
SELECT
    s.id                                                          AS source_id,
    COALESCE(s.friendly_name, s.volume_label, s.model, 'unnamed') AS source_name,
    COUNT(f.id)                                                   AS discovered,
    SUM(CASE WHEN f.disposition = 'placed_primary'      THEN 1 ELSE 0 END) AS placed_primary,
    SUM(CASE WHEN f.disposition = 'placed_variant'      THEN 1 ELSE 0 END) AS placed_variant,
    SUM(CASE WHEN f.disposition = 'deduped_not_placed'  THEN 1 ELSE 0 END) AS deduped,
    SUM(CASE WHEN f.disposition IN ('skipped_by_filter','skipped_unsupported')
             THEN 1 ELSE 0 END)                                   AS skipped,
    SUM(CASE WHEN f.disposition IN ('failed_unreadable','failed_copy_verify')
             THEN 1 ELSE 0 END)                                   AS failed,
    SUM(CASE WHEN f.id IS NOT NULL AND f.disposition IS NULL
             THEN 1 ELSE 0 END)                                   AS unaccounted,
    COALESCE(SUM(f.size_bytes), 0)                                AS bytes_discovered
FROM sources s
LEFT JOIN files f ON f.source_id = s.id
GROUP BY s.id;

-- Convenience view for the duplicate review UI.
CREATE VIEW v_pending_review AS
SELECT
    g.id             AS group_id,
    g.kind,
    g.confidence,
    (SELECT COUNT(*) FROM group_members m WHERE m.group_id = g.id) AS member_count,
    pf.filename      AS primary_filename,
    pf.relative_path AS primary_path
FROM asset_groups g
JOIN files pf ON pf.id = g.primary_file_id
WHERE g.auto_merged = 0
  AND g.reviewed_at IS NULL
ORDER BY g.confidence DESC;
