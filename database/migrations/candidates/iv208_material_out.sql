-- IV208 CANDIDATE ONLY: fail-closed, do not execute against production.
-- Source: database/reference/mestest_officepc_20261204 Oracle metadata files.
-- Source-version, permissions, deployment guard and PG tests remain open.
-- No grants, business data, schema creation, or rollback are included.
BEGIN;
DO $draft$ BEGIN RAISE EXCEPTION 'IV208 candidate is not approved for execution'; END $draft$;
SET LOCAL search_path = pg_catalog, pg_temp;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
DO $encoding$ BEGIN IF current_setting('server_encoding') <> 'UTF8' THEN RAISE EXCEPTION 'IV208 requires UTF8'; END IF; END $encoding$;

-- TBLINVMATERIALOUTBASIS: 12 columns, 1-column primary key.
CREATE TABLE "YMES"."tblinvmaterialoutbasis" (
    "materialoutno" varchar(20) NOT NULL CHECK (octet_length("materialoutno") <= 20) CHECK ("materialoutno" <> ''),
    "state" numeric(1,0) DEFAULT 0 NOT NULL CHECK ("state" <> 'NaN'::numeric),
    "preorderno" varchar(20) CHECK (octet_length("preorderno") <= 20),
    "description" varchar(255) CHECK (octet_length("description") <= 255),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "inventoryno" varchar(20) NOT NULL CHECK (octet_length("inventoryno") <= 20) CHECK ("inventoryno" <> ''),
    "confirmdate" timestamp(0) without time zone CHECK (isfinite("confirmdate")),
    "confirmuserno" varchar(10) CHECK (octet_length("confirmuserno") <= 10),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    CONSTRAINT "pk_tblinvmaterialoutbasis" PRIMARY KEY ("materialoutno")
);

-- TBLINVMATERIALOUTDETAIL: 17 columns, 6-column primary key.
CREATE TABLE "YMES"."tblinvmaterialoutdetail" (
    "materialoutno" varchar(20) NOT NULL CHECK (octet_length("materialoutno") <= 20) CHECK ("materialoutno" <> ''),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "materiallotno" varchar(50) NOT NULL CHECK (octet_length("materiallotno") <= 50) CHECK ("materiallotno" <> ''),
    "locatorno" varchar(20) NOT NULL CHECK (octet_length("locatorno") <= 20) CHECK ("locatorno" <> ''),
    "putinplacetype" numeric(1,0) NOT NULL CHECK ("putinplacetype" <> 'NaN'::numeric),
    "putinplaceno" varchar(50) NOT NULL CHECK (octet_length("putinplaceno") <= 50) CHECK ("putinplaceno" <> ''),
    "unitno" varchar(30) NOT NULL CHECK (octet_length("unitno") <= 30) CHECK ("unitno" <> ''),
    "qty" numeric(16,8) NOT NULL CHECK ("qty" <> 'NaN'::numeric),
    "substitutematerialno" varchar(50) CHECK (octet_length("substitutematerialno") <= 50),
    "substitutemateriallevel" numeric(1,0) CHECK ("substitutemateriallevel" <> 'NaN'::numeric),
    "substitutematerialqty" numeric(16,8) DEFAULT 0 CHECK ("substitutematerialqty" <> 'NaN'::numeric),
    "vendorno" varchar(50) CHECK (octet_length("vendorno") <= 50),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    CONSTRAINT "pk_tblinvmaterialoutdetail" PRIMARY KEY ("materialoutno", "materialno", "materiallotno", "locatorno", "putinplacetype", "putinplaceno")
);

-- TBLINVMATERIALOUTCOMPONENT: 11 columns, 4-column primary key.
CREATE TABLE "YMES"."tblinvmaterialoutcomponent" (
    "materialoutno" varchar(20) NOT NULL CHECK (octet_length("materialoutno") <= 20) CHECK ("materialoutno" <> ''),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "materiallotno" varchar(50) NOT NULL CHECK (octet_length("materiallotno") <= 50) CHECK ("materiallotno" <> ''),
    "cassetteno" varchar(50) CHECK (octet_length("cassetteno") <= 50),
    "componentno" varchar(50) NOT NULL CHECK (octet_length("componentno") <= 50) CHECK ("componentno" <> ''),
    "slotno" varchar(3) CHECK (octet_length("slotno") <= 3),
    "goodqty" numeric(12,4) DEFAULT 1 CHECK ("goodqty" <> 'NaN'::numeric),
    "scrapqty" numeric(12,4) DEFAULT 0 CHECK ("scrapqty" <> 'NaN'::numeric),
    "unitno" varchar(30) CHECK (octet_length("unitno") <= 30),
    "s_lasermark" varchar(50) CHECK (octet_length("s_lasermark") <= 50),
    "componentlotno" varchar(50) CHECK (octet_length("componentlotno") <= 50),
    CONSTRAINT "pk_tbl_invmaterialoutcomponent" PRIMARY KEY ("materialoutno", "materialno", "materiallotno", "componentno")
);

-- The draft sentinel above must remain until all prerequisites are resolved.
ROLLBACK;
