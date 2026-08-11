-- PhotoWalker cloud schema (Postgres / Supabase)
--
-- Deliberately smaller than the local catalog. The cloud does not need the full ingest
-- state machine; it needs to know what assets exist, who may see them, and where the
-- bytes live in R2.
--
-- Row-level security is on for every table. The agent authenticates as the collection
-- owner and can only write into collections it owns.

-- ---------------------------------------------------------------------------
-- Collections: one person's archive. "Dad's photos." Unit of billing and sharing.
-- ---------------------------------------------------------------------------

CREATE TABLE collections (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    owner_id            UUID NOT NULL REFERENCES auth.users(id) ON DELETE RESTRICT,

    name                TEXT NOT NULL,
    subject_name        TEXT,           -- whose life this is; may differ from the owner
    description         TEXT,

    storage_bytes       BIGINT NOT NULL DEFAULT 0,
    asset_count         INTEGER NOT NULL DEFAULT 0,

    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- Family members granted access. Read-only in v1; no write sharing yet.
CREATE TABLE collection_members (
    collection_id       UUID NOT NULL REFERENCES collections(id) ON DELETE CASCADE,
    user_id             UUID NOT NULL REFERENCES auth.users(id) ON DELETE CASCADE,
    role                TEXT NOT NULL DEFAULT 'viewer'
                        CHECK (role IN ('owner','contributor','viewer')),
    invited_by          UUID REFERENCES auth.users(id),
    invited_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    accepted_at         TIMESTAMPTZ,
    PRIMARY KEY (collection_id, user_id)
);

-- ---------------------------------------------------------------------------
-- Sources, mirrored thinly from the local catalog so the viewer can say
-- "this came from Mom's blue thumb drive."
-- ---------------------------------------------------------------------------

CREATE TABLE cloud_sources (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    collection_id       UUID NOT NULL REFERENCES collections(id) ON DELETE CASCADE,
    identity_hash       TEXT NOT NULL,
    kind                TEXT NOT NULL,
    friendly_name       TEXT,
    model               TEXT,
    ingested_at         TIMESTAMPTZ NOT NULL DEFAULT now(),
    UNIQUE (collection_id, identity_hash)
);

-- ---------------------------------------------------------------------------
-- Assets. One row per logical item shown in the gallery, which is a group primary
-- from the local catalog. Variants hang off asset_variants.
-- ---------------------------------------------------------------------------

CREATE TABLE assets (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    collection_id       UUID NOT NULL REFERENCES collections(id) ON DELETE CASCADE,
    source_id           UUID REFERENCES cloud_sources(id) ON DELETE SET NULL,

    -- Object key in R2 is <collection_id>/<content_hash>, so identical bytes across
    -- sources collide into a single stored object. This is where dedup pays for itself.
    content_hash        TEXT NOT NULL,
    object_key          TEXT NOT NULL,
    thumbnail_key       TEXT,

    original_filename   TEXT NOT NULL,
    original_path       TEXT,           -- where it lived on the source, for provenance
    extension           TEXT,
    media_kind          TEXT NOT NULL
                        CHECK (media_kind IN ('image','video','audio','document','other')),
    size_bytes          BIGINT NOT NULL,

    capture_utc         TIMESTAMPTZ,
    capture_source      TEXT,
    capture_confidence  REAL,

    width               INTEGER,
    height              INTEGER,
    duration_ms         INTEGER,
    camera_make         TEXT,
    camera_model        TEXT,
    gps_lat             DOUBLE PRECISION,
    gps_lon             DOUBLE PRECISION,

    event_label         TEXT,           -- from the folder heuristic
    variant_count       INTEGER NOT NULL DEFAULT 0,

    -- Assets are not visible in the gallery until the destination hash was verified.
    upload_state        TEXT NOT NULL DEFAULT 'pending'
                        CHECK (upload_state IN ('pending','uploading','verifying',
                                                'available','failed')),

    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),

    UNIQUE (collection_id, content_hash)
);

CREATE INDEX idx_assets_collection_capture
    ON assets(collection_id, capture_utc DESC NULLS LAST);
CREATE INDEX idx_assets_media_kind ON assets(collection_id, media_kind);
CREATE INDEX idx_assets_event      ON assets(collection_id, event_label)
    WHERE event_label IS NOT NULL;
CREATE INDEX idx_assets_available  ON assets(collection_id)
    WHERE upload_state = 'available';

-- Variants: the deduped copies. Kept because nothing is ever deleted, and because
-- a user occasionally wants the higher-resolution copy that came off a different drive.
CREATE TABLE asset_variants (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    asset_id            UUID NOT NULL REFERENCES assets(id) ON DELETE CASCADE,
    source_id           UUID REFERENCES cloud_sources(id) ON DELETE SET NULL,
    content_hash        TEXT NOT NULL,
    object_key          TEXT,           -- NULL if the user opted out of storing variants
    original_filename   TEXT NOT NULL,
    original_path       TEXT,
    size_bytes          BIGINT NOT NULL,
    width               INTEGER,
    height              INTEGER,
    match_tier          SMALLINT,
    hamming_distance    SMALLINT,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_variants_asset ON asset_variants(asset_id);

-- ---------------------------------------------------------------------------
-- Upload sessions, so a 400GB ingest can survive a closed laptop.
-- ---------------------------------------------------------------------------

CREATE TABLE upload_sessions (
    id                  UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    collection_id       UUID NOT NULL REFERENCES collections(id) ON DELETE CASCADE,
    agent_instance_id   TEXT NOT NULL,
    state               TEXT NOT NULL DEFAULT 'active'
                        CHECK (state IN ('active','paused','completed','failed')),
    assets_total        INTEGER NOT NULL DEFAULT 0,
    assets_completed    INTEGER NOT NULL DEFAULT 0,
    bytes_total         BIGINT NOT NULL DEFAULT 0,
    bytes_completed     BIGINT NOT NULL DEFAULT 0,
    started_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    last_heartbeat_at   TIMESTAMPTZ,
    finished_at         TIMESTAMPTZ
);

-- Per-part state for multipart uploads of large video files.
CREATE TABLE upload_parts (
    session_id          UUID NOT NULL REFERENCES upload_sessions(id) ON DELETE CASCADE,
    asset_id            UUID NOT NULL REFERENCES assets(id) ON DELETE CASCADE,
    part_number         INTEGER NOT NULL,
    etag                TEXT,
    completed_at        TIMESTAMPTZ,
    PRIMARY KEY (session_id, asset_id, part_number)
);

-- ---------------------------------------------------------------------------
-- Row-level security
-- ---------------------------------------------------------------------------

ALTER TABLE collections        ENABLE ROW LEVEL SECURITY;
ALTER TABLE collection_members ENABLE ROW LEVEL SECURITY;
ALTER TABLE cloud_sources      ENABLE ROW LEVEL SECURITY;
ALTER TABLE assets             ENABLE ROW LEVEL SECURITY;
ALTER TABLE asset_variants     ENABLE ROW LEVEL SECURITY;
ALTER TABLE upload_sessions    ENABLE ROW LEVEL SECURITY;
ALTER TABLE upload_parts       ENABLE ROW LEVEL SECURITY;

CREATE OR REPLACE FUNCTION has_collection_access(cid UUID)
RETURNS BOOLEAN LANGUAGE SQL SECURITY DEFINER STABLE AS $$
    SELECT EXISTS (
        SELECT 1 FROM collections c
        WHERE c.id = cid AND c.owner_id = auth.uid()
    ) OR EXISTS (
        SELECT 1 FROM collection_members m
        WHERE m.collection_id = cid
          AND m.user_id = auth.uid()
          AND m.accepted_at IS NOT NULL
    );
$$;

CREATE OR REPLACE FUNCTION owns_collection(cid UUID)
RETURNS BOOLEAN LANGUAGE SQL SECURITY DEFINER STABLE AS $$
    SELECT EXISTS (
        SELECT 1 FROM collections c
        WHERE c.id = cid AND c.owner_id = auth.uid()
    );
$$;

CREATE POLICY collections_read ON collections
    FOR SELECT USING (has_collection_access(id));
CREATE POLICY collections_write ON collections
    FOR ALL USING (owner_id = auth.uid()) WITH CHECK (owner_id = auth.uid());

CREATE POLICY assets_read ON assets
    FOR SELECT USING (has_collection_access(collection_id));
CREATE POLICY assets_write ON assets
    FOR ALL USING (owns_collection(collection_id))
    WITH CHECK (owns_collection(collection_id));

CREATE POLICY variants_read ON asset_variants
    FOR SELECT USING (EXISTS (
        SELECT 1 FROM assets a
        WHERE a.id = asset_variants.asset_id
          AND has_collection_access(a.collection_id)));

CREATE POLICY sources_read ON cloud_sources
    FOR SELECT USING (has_collection_access(collection_id));

CREATE POLICY sessions_owner ON upload_sessions
    FOR ALL USING (owns_collection(collection_id))
    WITH CHECK (owns_collection(collection_id));

-- Note: there is intentionally no DELETE policy for assets in v1.
-- See principle #2 in CLAUDE.md.
