-- IV205 CANDIDATE ONLY: fail-closed, do not execute against production.
-- Source: database/reference/mestest_officepc_20261204 Oracle metadata files.
-- Source-version, permissions, deployment guard and PG tests remain open.
-- No grants, business data, schema creation, or rollback are included.
BEGIN;
DO $draft$ BEGIN RAISE EXCEPTION 'IV205 candidate is not approved for execution'; END $draft$;
SET LOCAL search_path = pg_catalog, pg_temp;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
DO $encoding$ BEGIN IF current_setting('server_encoding') <> 'UTF8' THEN RAISE EXCEPTION 'IV205 requires UTF8'; END IF; END $encoding$;

-- TBLINVPREORDERBASIS: 10 columns, 1-column primary key.
CREATE TABLE "YMES"."tblinvpreorderbasis" (
    "preorderno" varchar(20) NOT NULL CHECK (octet_length("preorderno") <= 20) CHECK ("preorderno" <> ''),
    "state" numeric(1,0) DEFAULT 0 NOT NULL CHECK ("state" <> 'NaN'::numeric),
    "inventoryno" varchar(20) NOT NULL CHECK (octet_length("inventoryno") <= 20) CHECK ("inventoryno" <> ''),
    "description" varchar(255) CHECK (octet_length("description") <= 255),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "confirmdate" timestamp(0) without time zone CHECK (isfinite("confirmdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    CONSTRAINT "pk_tblinvpreorderbasis" PRIMARY KEY ("preorderno")
);

-- TBLINVPREORDERDETAIL: 9 columns, 2-column primary key.
CREATE TABLE "YMES"."tblinvpreorderdetail" (
    "preorderno" varchar(20) NOT NULL CHECK (octet_length("preorderno") <= 20) CHECK ("preorderno" <> ''),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "unitno" varchar(30) NOT NULL CHECK (octet_length("unitno") <= 30) CHECK ("unitno" <> ''),
    "qty" numeric(16,8) NOT NULL CHECK ("qty" <> 'NaN'::numeric),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    CONSTRAINT "pk_tblinvpreorderdetail" PRIMARY KEY ("preorderno", "materialno")
);

-- The draft sentinel above must remain until all prerequisites are resolved.
ROLLBACK;
