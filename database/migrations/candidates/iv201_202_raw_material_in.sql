-- IV201/IV202 CANDIDATE ONLY: fail-closed, do not execute against production.
-- Source: database/reference/mestest_officepc_20261204 Oracle metadata files.
-- Source-version, behavior, permissions, deployment guard and PG tests remain open.
-- No grants, business data, schema creation, or rollback are included.
BEGIN;
DO $draft$ BEGIN RAISE EXCEPTION 'IV201-202 candidate is not approved for execution'; END $draft$;
SET LOCAL search_path = pg_catalog, pg_temp;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
DO $encoding$ BEGIN IF current_setting('server_encoding') <> 'UTF8' THEN RAISE EXCEPTION 'IV201-202 requires UTF8'; END IF; END $encoding$;

-- TBLINVRAWINVENTORY: 6 columns, 2-column primary key.
CREATE TABLE "YMES"."tblinvrawinventory" (
    "inventoryno" varchar(20) NOT NULL CHECK (octet_length("inventoryno") <= 20) CHECK ("inventoryno" <> ''),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "safeqty" numeric(16,8) DEFAULT 0 NOT NULL CHECK ("safeqty" <> 'NaN'::numeric),
    "curqty" numeric(16,8) DEFAULT 0 NOT NULL CHECK ("curqty" <> 'NaN'::numeric),
    "unitno" varchar(30) NOT NULL CHECK (octet_length("unitno") <= 30) CHECK ("unitno" <> ''),
    "allocateqty" numeric(16,8) DEFAULT 0 NOT NULL CHECK ("allocateqty" <> 'NaN'::numeric),
    CONSTRAINT "pk_tblinvrawinventory" PRIMARY KEY ("inventoryno", "materialno")
);

-- TBLINVRAWINVENTORYLOC: 10 columns, 4-column primary key.
CREATE TABLE "YMES"."tblinvrawinventoryloc" (
    "inventoryno" varchar(20) NOT NULL CHECK (octet_length("inventoryno") <= 20) CHECK ("inventoryno" <> ''),
    "locatorno" varchar(20) NOT NULL CHECK (octet_length("locatorno") <= 20) CHECK ("locatorno" <> ''),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "materiallotno" varchar(50) NOT NULL CHECK (octet_length("materiallotno") <= 50) CHECK ("materiallotno" <> ''),
    "locqty" numeric(16,8) NOT NULL CHECK ("locqty" <> 'NaN'::numeric),
    "inputdate" timestamp(0) without time zone CHECK (isfinite("inputdate")),
    "vendorno" varchar(50) CHECK (octet_length("vendorno") <= 50),
    "expiredate" timestamp(0) without time zone CHECK (isfinite("expiredate")),
    "manufacturedate" timestamp(0) without time zone CHECK (isfinite("manufacturedate")),
    "gracedate" timestamp(0) without time zone CHECK (isfinite("gracedate")),
    CONSTRAINT "pk_tblinvrawinventoryloc" PRIMARY KEY ("inventoryno", "locatorno", "materialno", "materiallotno")
);

-- TBLINVRAWINVENTORYCOMPONENT: 14 columns, 4-column primary key.
CREATE TABLE "YMES"."tblinvrawinventorycomponent" (
    "inventoryno" varchar(20) NOT NULL CHECK (octet_length("inventoryno") <= 20) CHECK ("inventoryno" <> ''),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "materiallotno" varchar(50) NOT NULL CHECK (octet_length("materiallotno") <= 50) CHECK ("materiallotno" <> ''),
    "componentno" varchar(50) NOT NULL CHECK (octet_length("componentno") <= 50) CHECK ("componentno" <> ''),
    "slotno" varchar(3) CHECK (octet_length("slotno") <= 3),
    "bookingflag" numeric(1,0) DEFAULT 0 CHECK ("bookingflag" <> 'NaN'::numeric),
    "componentlotno" varchar(50) CHECK (octet_length("componentlotno") <= 50),
    "s_lasermark" varchar(50) CHECK (octet_length("s_lasermark") <= 50),
    "b_cassetteno" varchar(50) CHECK (octet_length("b_cassetteno") <= 50),
    "s_fixid" varchar(75) CHECK (octet_length("s_fixid") <= 75),
    "locatorno" varchar(20) DEFAULT 'N/A' CHECK (octet_length("locatorno") <= 20),
    "goodqty" numeric(12,4) DEFAULT 1 CHECK ("goodqty" <> 'NaN'::numeric),
    "scrapqty" numeric(12,4) DEFAULT 0 CHECK ("scrapqty" <> 'NaN'::numeric),
    "unitno" varchar(30) CHECK (octet_length("unitno") <= 30),
    CONSTRAINT "pk_tblinvrawinventorycomp" PRIMARY KEY ("inventoryno", "materialno", "materiallotno", "componentno")
);

-- TBLINVMATERIALINBASIS: 11 columns, 1-column primary key.
CREATE TABLE "YMES"."tblinvmaterialinbasis" (
    "materialinno" varchar(20) NOT NULL CHECK (octet_length("materialinno") <= 20) CHECK ("materialinno" <> ''),
    "state" numeric(1,0) DEFAULT 0 NOT NULL CHECK ("state" <> 'NaN'::numeric),
    "description" varchar(255) CHECK (octet_length("description") <= 255),
    "creator" varchar(10) NOT NULL CHECK (octet_length("creator") <= 10) CHECK ("creator" <> ''),
    "createdate" timestamp(0) without time zone NOT NULL CHECK (isfinite("createdate")),
    "inventoryno" varchar(20) NOT NULL CHECK (octet_length("inventoryno") <= 20) CHECK ("inventoryno" <> ''),
    "vendorno" varchar(20) CHECK (octet_length("vendorno") <= 20),
    "confirmdate" timestamp(0) without time zone CHECK (isfinite("confirmdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    CONSTRAINT "pk_tblinvmaterialinbasis" PRIMARY KEY ("materialinno")
);

-- TBLINVMATERIALINDETAIL: 16 columns, 4-column primary key.
CREATE TABLE "YMES"."tblinvmaterialindetail" (
    "materialinno" varchar(20) NOT NULL CHECK (octet_length("materialinno") <= 20) CHECK ("materialinno" <> ''),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "materiallotno" varchar(50) NOT NULL CHECK (octet_length("materiallotno") <= 50) CHECK ("materiallotno" <> ''),
    "unitno" varchar(30) NOT NULL CHECK (octet_length("unitno") <= 30) CHECK ("unitno" <> ''),
    "qty" numeric(16,8) NOT NULL CHECK ("qty" <> 'NaN'::numeric),
    "locatorno" varchar(20) NOT NULL CHECK (octet_length("locatorno") <= 20) CHECK ("locatorno" <> ''),
    "limittime" numeric(6,2) DEFAULT 0 NOT NULL CHECK ("limittime" <> 'NaN'::numeric),
    "qcformno" varchar(30) CHECK (octet_length("qcformno") <= 30),
    "expiredate" timestamp(0) without time zone CHECK (isfinite("expiredate")),
    "manufacturedate" timestamp(0) without time zone CHECK (isfinite("manufacturedate")),
    "gracedate" timestamp(0) without time zone CHECK (isfinite("gracedate")),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    CONSTRAINT "pk_tblinvmaterialindetail" PRIMARY KEY ("materialinno", "materialno", "materiallotno", "locatorno")
);

-- TBLSPCINCOMINGQCFORM: 24 columns, 1-column primary key.
CREATE TABLE "YMES"."tblspcincomingqcform" (
    "qcformno" varchar(30) NOT NULL CHECK (octet_length("qcformno") <= 30) CHECK ("qcformno" <> ''),
    "incomingno" varchar(30) CHECK (octet_length("incomingno") <= 30),
    "materialno" varchar(50) NOT NULL CHECK (octet_length("materialno") <= 50) CHECK ("materialno" <> ''),
    "materiallotno" varchar(50) CHECK (octet_length("materiallotno") <= 50),
    "qty" numeric(16,8) NOT NULL CHECK ("qty" <> 'NaN'::numeric),
    "status" numeric(1,0) DEFAULT 0 NOT NULL CHECK ("status" <> 'NaN'::numeric),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "vendorno" varchar(20) CHECK (octet_length("vendorno") <= 20),
    "finishtime" timestamp(0) without time zone CHECK (isfinite("finishtime")),
    "materialname" varchar(255) CHECK (octet_length("materialname") <= 255),
    "orivendor" varchar(50) CHECK (octet_length("orivendor") <= 50),
    "orivenlot" varchar(50) CHECK (octet_length("orivenlot") <= 50),
    "inspdoclink" varchar(500) CHECK (octet_length("inspdoclink") <= 500),
    "callbacktype" varchar(20) CHECK (octet_length("callbacktype") <= 20),
    "erpsourceno" varchar(50) CHECK (octet_length("erpsourceno") <= 50),
    "erpsourceseq" numeric(4,0) CHECK ("erpsourceseq" <> 'NaN'::numeric),
    "passqty" numeric(16,8) DEFAULT 0 CHECK ("passqty" <> 'NaN'::numeric),
    "returnqty" numeric(16,8) DEFAULT 0 CHECK ("returnqty" <> 'NaN'::numeric),
    "qcrejudgedate" timestamp(0) without time zone CHECK (isfinite("qcrejudgedate")),
    "qcprocessdate" timestamp(0) without time zone CHECK (isfinite("qcprocessdate")),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    CONSTRAINT "pk_tblspcincomingqcform" PRIMARY KEY ("qcformno")
);

-- No grants are included; deployment identity, aliases, defaults and role inheritance
-- require separately reviewed pre/post guards, backup and isolated PG verification.
COMMIT;
