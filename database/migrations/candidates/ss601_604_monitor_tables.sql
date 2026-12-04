-- SS601-604 CANDIDATE ONLY: fail-closed, do not execute against production.
-- Source: database/reference/mestest_officepc_20261204/oracle_MESTEST_TBLSYSMONITOR*_metadata.json
-- Source-version, empty-string semantics, authorization, deployment guard and isolated PG tests remain open.
-- No grants, business data, schema creation, or rollback are included.
BEGIN;
DO $draft$ BEGIN RAISE EXCEPTION 'SS601-604 candidate is not approved for execution'; END $draft$;
SET LOCAL search_path = pg_catalog, pg_temp;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
DO $encoding$ BEGIN IF current_setting('server_encoding') <> 'UTF8' THEN RAISE EXCEPTION 'SS601-604 requires UTF8'; END IF; END $encoding$;

-- TBLSYSMONITORBASIS: 14 columns, 4-column primary key.
CREATE TABLE "YMES"."tblsysmonitorbasis" (
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "monitorservicename" varchar(50) NOT NULL CHECK (octet_length("monitorservicename") <= 50) CHECK ("monitorservicename" <> ''),
    "monitorservicetype" numeric(1,0) NOT NULL CHECK ("monitorservicetype" <> 'NaN'::numeric),
    "servicestatus" numeric(1,0) DEFAULT 4 CHECK ("servicestatus" <> 'NaN'::numeric),
    "lastmonitortime" timestamp(0) without time zone CHECK (isfinite("lastmonitortime")),
    "exceptioninfo" text,
    "monitortype" numeric(1,0) NOT NULL CHECK ("monitortype" <> 'NaN'::numeric),
    "monitorenable" numeric(1,0) DEFAULT 1 NOT NULL CHECK ("monitorenable" <> 'NaN'::numeric),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    CONSTRAINT "pk_tblsysmonitorbasis" PRIMARY KEY ("nodeipaddress", "nodename", "monitorservicename", "monitorservicetype")
);

-- TBLSYSMONITORERRORBASIS: 15 columns, 5-column primary key.
CREATE TABLE "YMES"."tblsysmonitorerrorbasis" (
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "monitorservicename" varchar(50) NOT NULL CHECK (octet_length("monitorservicename") <= 50) CHECK ("monitorservicename" <> ''),
    "monitorservicetype" numeric(1,0) NOT NULL CHECK ("monitorservicetype" <> 'NaN'::numeric),
    "monitortablename" varchar(25) NOT NULL CHECK (octet_length("monitortablename") <= 25) CHECK ("monitortablename" <> ''),
    "errorresultcolumn" varchar(50) NOT NULL CHECK (octet_length("errorresultcolumn") <= 50) CHECK ("errorresultcolumn" <> ''),
    "errordescription" varchar(25) NOT NULL CHECK (octet_length("errordescription") <= 25) CHECK ("errordescription" <> ''),
    "errortimecolumn" varchar(50) NOT NULL CHECK (octet_length("errortimecolumn") <= 50) CHECK ("errortimecolumn" <> ''),
    "errorfunctioncolumn" varchar(50) CHECK (octet_length("errorfunctioncolumn") <= 50),
    "errordescriptioncolumn" varchar(50) CHECK (octet_length("errordescriptioncolumn") <= 50),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    CONSTRAINT "pk_tblsysmonitorerrorbasis" PRIMARY KEY ("nodeipaddress", "nodename", "monitorservicename", "monitorservicetype", "monitortablename")
);

-- TBLSYSMONITORFILE: 12 columns, 5-column primary key.
CREATE TABLE "YMES"."tblsysmonitorfile" (
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "monitorservicename" varchar(50) NOT NULL CHECK (octet_length("monitorservicename") <= 50) CHECK ("monitorservicename" <> ''),
    "monitorservicetype" numeric(1,0) NOT NULL CHECK ("monitorservicetype" <> 'NaN'::numeric),
    "fileaddress" varchar(200) NOT NULL CHECK (octet_length("fileaddress") <= 200) CHECK ("fileaddress" <> ''),
    "filetype" numeric(1,0) NOT NULL CHECK ("filetype" <> 'NaN'::numeric),
    "filename" varchar(50) NOT NULL CHECK (octet_length("filename") <= 50) CHECK ("filename" <> ''),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    CONSTRAINT "pk_tblsysmonitorfile" PRIMARY KEY ("nodeipaddress", "nodename", "monitorservicename", "monitorservicetype", "fileaddress")
);

-- TBLSYSMONITORINTERFACE: 13 columns, 5-column primary key.
CREATE TABLE "YMES"."tblsysmonitorinterface" (
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "monitorservicename" varchar(50) NOT NULL CHECK (octet_length("monitorservicename") <= 50) CHECK ("monitorservicename" <> ''),
    "monitorservicetype" numeric(1,0) NOT NULL CHECK ("monitorservicetype" <> 'NaN'::numeric),
    "interfaceaddress" varchar(200) NOT NULL CHECK (octet_length("interfaceaddress") <= 200) CHECK ("interfaceaddress" <> ''),
    "requestmethod" numeric(1,0) NOT NULL CHECK ("requestmethod" <> 'NaN'::numeric),
    "requestheaders" numeric(1,0) NOT NULL CHECK ("requestheaders" <> 'NaN'::numeric),
    "requestbody" text NOT NULL,
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    CONSTRAINT "pk_tblsysmonitorinterface" PRIMARY KEY ("nodeipaddress", "nodename", "monitorservicename", "monitorservicetype", "interfaceaddress")
);

-- TBLSYSMONITORLOG: 11 columns, 1-column primary key.
CREATE TABLE "YMES"."tblsysmonitorlog" (
    "serialno" varchar(50) NOT NULL CHECK (octet_length("serialno") <= 50) CHECK ("serialno" <> ''),
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "monitorservicename" varchar(50) NOT NULL CHECK (octet_length("monitorservicename") <= 50) CHECK ("monitorservicename" <> ''),
    "monitorservicetype" numeric(1,0) NOT NULL CHECK ("monitorservicetype" <> 'NaN'::numeric),
    "servicestatus" numeric(1,0) CHECK ("servicestatus" <> 'NaN'::numeric),
    "monitortime" timestamp(0) without time zone CHECK (isfinite("monitortime")),
    "exceptioninfo" text,
    "monitortype" numeric(1,0) NOT NULL CHECK ("monitortype" <> 'NaN'::numeric),
    "sendmail" numeric(1,0) NOT NULL CHECK ("sendmail" <> 'NaN'::numeric),
    "noticegroupno" varchar(200) CHECK (octet_length("noticegroupno") <= 200),
    CONSTRAINT "pk_tblsysmonitorlog" PRIMARY KEY ("serialno")
);

-- TBLSYSMONITORNODEBASIS: 13 columns, 2-column primary key.
CREATE TABLE "YMES"."tblsysmonitornodebasis" (
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "servername" varchar(50) NOT NULL CHECK (octet_length("servername") <= 50) CHECK ("servername" <> ''),
    "port" numeric(5,0) NOT NULL CHECK ("port" <> 'NaN'::numeric),
    "nodeenable" numeric(1,0) DEFAULT 0 NOT NULL CHECK ("nodeenable" <> 'NaN'::numeric),
    "monitorfrequence" numeric(2,0) NOT NULL CHECK ("monitorfrequence" <> 'NaN'::numeric),
    "sendmail" numeric(1,0) DEFAULT 1 NOT NULL CHECK ("sendmail" <> 'NaN'::numeric),
    "noticegroupno" varchar(200) CHECK (octet_length("noticegroupno") <= 200),
    "datastamp" numeric(11,0) DEFAULT 0 CHECK ("datastamp" <> 'NaN'::numeric),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    "reviser" varchar(10) CHECK (octet_length("reviser") <= 10),
    "revisedate" timestamp(0) without time zone CHECK (isfinite("revisedate")),
    CONSTRAINT "pk_tblsysmonitornodebasis" PRIMARY KEY ("nodeipaddress", "nodename")
);

-- TBLSYSMONITORNODEDETAIL: 6 columns, 4-column primary key.
CREATE TABLE "YMES"."tblsysmonitornodedetail" (
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "monitornodeipaddress" varchar(50) NOT NULL CHECK (octet_length("monitornodeipaddress") <= 50) CHECK ("monitornodeipaddress" <> ''),
    "monitornodename" varchar(50) NOT NULL CHECK (octet_length("monitornodename") <= 50) CHECK ("monitornodename" <> ''),
    "creator" varchar(10) CHECK (octet_length("creator") <= 10),
    "createdate" timestamp(0) without time zone CHECK (isfinite("createdate")),
    CONSTRAINT "pk_tblsysmonitornodedetail" PRIMARY KEY ("nodeipaddress", "nodename", "monitornodeipaddress", "monitornodename")
);

-- TBLSYSMONITORNODELOG: 8 columns, 1-column primary key.
CREATE TABLE "YMES"."tblsysmonitornodelog" (
    "serialno" varchar(50) NOT NULL CHECK (octet_length("serialno") <= 50) CHECK ("serialno" <> ''),
    "nodeipaddress" varchar(50) NOT NULL CHECK (octet_length("nodeipaddress") <= 50) CHECK ("nodeipaddress" <> ''),
    "nodename" varchar(50) NOT NULL CHECK (octet_length("nodename") <= 50) CHECK ("nodename" <> ''),
    "nodestatus" numeric(1,0) CHECK ("nodestatus" <> 'NaN'::numeric),
    "monitortime" timestamp(0) without time zone CHECK (isfinite("monitortime")),
    "exceptioninfo" text,
    "sendmail" numeric(1,0) NOT NULL CHECK ("sendmail" <> 'NaN'::numeric),
    "noticegroupno" varchar(200) CHECK (octet_length("noticegroupno") <= 200),
    CONSTRAINT "pk_tblsysmonitornodelog" PRIMARY KEY ("serialno")
);

-- Production privileges are intentionally not granted by this candidate.
-- A future runner must validate target identity, relation/type aliases, owners,
-- default/inherited privileges, pre/post checks and backup before any execution.
COMMIT;
