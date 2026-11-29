-- WP301 schema-only migration based on reviewed MESTEST PostgreSQL CREATE references.
-- Creates six audited missing tables and grants ymes_app SELECT only on them and the existing SMD map (no DML).
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP301:0130', 0));

DO $guard$
DECLARE
    object_name text;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0130 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;
    IF to_regclass('"YMES".tblsmdsmtareaeqpmap') IS NULL
       OR has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','DELETE') THEN
        RAISE EXCEPTION 'SMD equipment-area map or its audited ymes_app ACL changed';
    END IF;

    FOREACH object_name IN ARRAY ARRAY[
        'tblwipeqpmaterialstate',
        'tblwipeqpmtlstate_comp',
        'tbl_binklessmapstate',
        'tbl_bsubstratemapstate',
        'tbloemomateriallist',
        'tbloparea'
    ] LOOP
        IF to_regclass(format('%I.%I','YMES',object_name)) IS NOT NULL THEN
            RAISE EXCEPTION 'YMES.% already exists; compare it before applying 0130',object_name;
        END IF;
        IF EXISTS (
            SELECT 1 FROM pg_catalog.pg_class c
            JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
            WHERE lower(c.relname)=object_name AND n.nspname<>'YMES'
              AND c.relkind IN ('r','p','v','m','f','S')
        ) THEN
            RAISE EXCEPTION 'An object named % exists outside YMES; compare it before applying 0130',object_name;
        END IF;
    END LOOP;
END
$guard$;

CREATE TABLE "YMES".tblwipeqpmaterialstate (
    equipmentno varchar(50) NOT NULL,
    materialno varchar(50) NOT NULL,
    checklotno numeric(1,0) NOT NULL DEFAULT 0,
    mono varchar(50) NOT NULL,
    inputmaterialno varchar(50) NOT NULL DEFAULT 'N/A',
    materiallotno varchar(50) NOT NULL,
    seq numeric(6,0) NOT NULL,
    inputqty numeric(16,8) NOT NULL,
    qty numeric(16,8) NOT NULL,
    reviser varchar(20) NOT NULL,
    revisedate timestamp without time zone NOT NULL,
    opendate timestamp without time zone,
    expiredate timestamp without time zone,
    acclimationdate timestamp without time zone,
    putinplaceno varchar(50),
    putinplacetype numeric(1,0),
    materiallevel numeric(1,0),
    locatorno varchar(20) DEFAULT 'N/A',
    hascomponent numeric(1,0),
    deducttype numeric(1,0),
    CONSTRAINT pk_tblwipeqpmaterialstate PRIMARY KEY
        (equipmentno,materialno,inputmaterialno,materiallotno,mono)
);
COMMENT ON TABLE "YMES".tblwipeqpmaterialstate IS 'MES Oracle source: MESTEST.TBLWIPEQPMATERIALSTATE (WP301)';

CREATE TABLE "YMES".tblwipeqpmtlstate_comp (
    mono varchar(50) NOT NULL,
    equipmentno varchar(50) NOT NULL,
    materialno varchar(50) NOT NULL,
    inputmaterialno varchar(50) NOT NULL,
    materiallotno varchar(50) NOT NULL,
    componentno varchar(50) NOT NULL,
    goodqty numeric(12,4) NOT NULL,
    scrapqty numeric(12,4) NOT NULL,
    unitno varchar(30) NOT NULL,
    componentlotno varchar(50),
    s_lasermark varchar(50),
    b_cassetteno varchar(50),
    slotno varchar(3),
    CONSTRAINT pk_tblwipeqpmtlstate_comp PRIMARY KEY
        (mono,equipmentno,materialno,inputmaterialno,materiallotno,componentno)
);
COMMENT ON TABLE "YMES".tblwipeqpmtlstate_comp IS 'MES Oracle source: MESTEST.TBLWIPEQPMTLSTATE_COMP (WP301)';

CREATE TABLE "YMES".tbl_binklessmapstate (
    materiallotno varchar(50) NOT NULL,
    componentno varchar(50) NOT NULL,
    coordinatex numeric(6,0) NOT NULL,
    coordinatey numeric(6,0) NOT NULL,
    binno numeric(6,0),
    result numeric(1,0) NOT NULL,
    attachequipmentno varchar(50),
    attachlotno varchar(50),
    attachloggroupserial varchar(50),
    substratemateriallotno varchar(50),
    substratecomponentno varchar(50),
    substratecoordinatex numeric(6,0),
    substratecoordinatey numeric(6,0),
    substratesubindex numeric(6,0),
    attachuserno varchar(10),
    attacheventtime timestamp without time zone,
    reviser varchar(10),
    revisedate timestamp without time zone,
    CONSTRAINT pk_tbl_binklessmapstate PRIMARY KEY
        (materiallotno,componentno,coordinatex,coordinatey)
);
COMMENT ON TABLE "YMES".tbl_binklessmapstate IS 'MES Oracle source: MESTEST.TBL_BINKLESSMAPSTATE (WP301)';

CREATE TABLE "YMES".tbl_bsubstratemapstate (
    materiallotno varchar(50) NOT NULL,
    componentno varchar(50) NOT NULL,
    coordinatex numeric(6,0) NOT NULL,
    coordinatey numeric(6,0) NOT NULL,
    substratesubindex numeric(6,0) NOT NULL,
    result numeric(1,0) NOT NULL,
    attachequipmentno varchar(50),
    attachlotno varchar(50),
    attachloggroupserial varchar(50),
    fromwaferlot varchar(50),
    fromwaferid numeric(3,0),
    fromwaferidtext varchar(50),
    fromwaferbinno numeric(6,0),
    fromcoordinatex numeric(6,0),
    fromcoordinatey numeric(6,0),
    attachuserno varchar(10),
    attacheventtime timestamp without time zone,
    reviser varchar(10),
    revisedate timestamp without time zone,
    CONSTRAINT pk_tbl_bsubstratemapstate PRIMARY KEY
        (materiallotno,componentno,coordinatex,coordinatey,substratesubindex)
);
COMMENT ON TABLE "YMES".tbl_bsubstratemapstate IS 'MES Oracle source: MESTEST.TBL_BSUBSTRATEMAPSTATE (WP301)';

CREATE TABLE "YMES".tbloemomateriallist (
    mono varchar(50) NOT NULL,
    materialno varchar(50) NOT NULL,
    materiallevel numeric(1,0) NOT NULL,
    stdqty numeric(17,9) NOT NULL,
    unitno varchar(30) NOT NULL,
    decreaserate numeric(3,2) NOT NULL,
    opno varchar(20) NOT NULL,
    specified numeric(1,0) NOT NULL DEFAULT 0,
    putinplacetype numeric(1,0) NOT NULL,
    moflag numeric(1,0) NOT NULL DEFAULT 1,
    materialmono varchar(50) NOT NULL,
    materialtype varchar(50) NOT NULL,
    countway numeric(1,0) NOT NULL,
    checklotno numeric(1,0) NOT NULL,
    description varchar(255),
    orgmaterialno varchar(50),
    ex_mtllist1 varchar(20),
    ex_mtllist2 varchar(20),
    materialversion varchar(3),
    orgmaterialqty numeric(17,9) DEFAULT 0,
    substitutematerialno varchar(50) NOT NULL DEFAULT 'N/A',
    substitutemateriallevel numeric(1,0) DEFAULT 0,
    requireqty numeric(17,9) NOT NULL DEFAULT 0,
    substitutestdqty numeric(17,9) NOT NULL DEFAULT 0,
    qpamolecular numeric(20,6),
    qpadenominator numeric(20,6),
    substituteqpamolecular numeric(20,6),
    substituteqpadenominator numeric(20,6),
    materialinno varchar(50),
    user_defined01 varchar(255),
    user_defined02 varchar(255),
    user_defined03 varchar(255),
    user_defined04 varchar(255),
    user_defined05 varchar(255),
    user_defined06 varchar(255),
    user_defined07 varchar(255),
    user_defined08 varchar(255),
    user_defined09 varchar(255),
    user_defined10 varchar(255),
    user_defined11 numeric(23,8),
    user_defined12 numeric(23,8),
    user_defined13 numeric(23,8),
    user_defined14 numeric(23,8),
    user_defined15 numeric(23,8),
    user_defined16 numeric(23,8),
    user_defined17 numeric(23,8),
    user_defined18 numeric(23,8),
    user_defined19 numeric(23,8),
    user_defined20 numeric(23,8),
    user_defined21 timestamp without time zone,
    user_defined22 timestamp without time zone,
    user_defined23 timestamp without time zone,
    user_defined24 timestamp without time zone,
    user_defined25 timestamp without time zone,
    user_defined26 timestamp without time zone,
    user_defined27 timestamp without time zone,
    user_defined28 timestamp without time zone,
    user_defined29 timestamp without time zone,
    user_defined30 timestamp without time zone,
    user_defined31 varchar(255),
    user_defined32 varchar(255),
    user_defined33 numeric(23,8),
    user_defined34 numeric(23,8),
    fromerp numeric(1,0),
    creator varchar(10),
    createdate timestamp without time zone,
    reviser varchar(10),
    revisedate timestamp without time zone,
    datastamp numeric(11,0) DEFAULT 0,
    sap_isutyp varchar(1),
    CONSTRAINT pk_tbloemomateriallist PRIMARY KEY
        (mono,materialno,opno,substitutematerialno)
);
COMMENT ON TABLE "YMES".tbloemomateriallist IS 'MES Oracle source: MESTEST.TBLOEMOMATERIALLIST';

CREATE TABLE "YMES".tbloparea (
    opno varchar(20) NOT NULL,
    areano varchar(20) NOT NULL,
    defaultarea numeric(1,0) DEFAULT 0,
    description varchar(255),
    CONSTRAINT pk_tbloparea PRIMARY KEY (opno,areano)
);
COMMENT ON TABLE "YMES".tbloparea IS 'MES Oracle source: MESTEST.TBLOPAREA';

REVOKE ALL ON "YMES".tblwipeqpmaterialstate FROM PUBLIC,ymes_app;
REVOKE ALL ON "YMES".tblwipeqpmtlstate_comp FROM PUBLIC,ymes_app;
REVOKE ALL ON "YMES".tbl_binklessmapstate FROM PUBLIC,ymes_app;
REVOKE ALL ON "YMES".tbl_bsubstratemapstate FROM PUBLIC,ymes_app;
REVOKE ALL ON "YMES".tbloemomateriallist FROM PUBLIC,ymes_app;
REVOKE ALL ON "YMES".tbloparea FROM PUBLIC,ymes_app;
GRANT SELECT ON "YMES".tblwipeqpmaterialstate TO ymes_app;
GRANT SELECT ON "YMES".tblwipeqpmtlstate_comp TO ymes_app;
GRANT SELECT ON "YMES".tbl_binklessmapstate TO ymes_app;
GRANT SELECT ON "YMES".tbl_bsubstratemapstate TO ymes_app;
GRANT SELECT ON "YMES".tbloemomateriallist TO ymes_app;
GRANT SELECT ON "YMES".tbloparea TO ymes_app;
GRANT SELECT ON "YMES".tblsmdsmtareaeqpmap TO ymes_app;
COMMIT;
