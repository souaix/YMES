-- ES108 CANDIDATE ONLY: fail-closed, do not execute against production.
-- Source: database/reference/mestest_officepc_20261204_supplement Oracle metadata.
-- Source-version, permissions, deployment guard and PG tests remain open.
-- No grants, business data, schema creation, or rollback are included.
BEGIN;
DO $draft$ BEGIN RAISE EXCEPTION 'ES108 candidate is not approved for execution'; END $draft$;
SET LOCAL search_path = pg_catalog, pg_temp;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
DO $encoding$ BEGIN IF current_setting('server_encoding') <> 'UTF8' THEN RAISE EXCEPTION 'ES108 requires UTF8'; END IF; END $encoding$;

-- TBLEMSEQPCAPMAPPING: 10 columns, 4-column primary key.
CREATE TABLE "YMES"."tblemseqpcapmapping" (
    "equipmentno" varchar(50) NOT NULL CHECK (octet_length("equipmentno") <= 50) CHECK ("equipmentno" <> ''),
    "capitem" varchar(50) NOT NULL CHECK (octet_length("capitem") <= 50) CHECK ("capitem" <> ''),
    "condoperand" varchar(2) NOT NULL CHECK (octet_length("condoperand") <= 2) CHECK ("condoperand" <> ''),
    "capvalue" varchar(20) NOT NULL CHECK (octet_length("capvalue") <= 20) CHECK ("capvalue" <> ''),
    "openstatus" numeric(1,0) NOT NULL CHECK ("openstatus" <> 'NaN'::numeric),
    "creator" varchar(10) NOT NULL CHECK (octet_length("creator") <= 10) CHECK ("creator" <> ''),
    "createdate" timestamp(0) without time zone NOT NULL CHECK (isfinite("createdate")),
    "description" varchar(255) CHECK (octet_length("description") <= 255),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    CONSTRAINT "pk_tblemseqpcapmapping" PRIMARY KEY ("equipmentno", "capitem", "condoperand", "capvalue")
);

-- The draft sentinel above must remain until all prerequisites are resolved.
ROLLBACK;
