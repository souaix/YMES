-- WP603 source tables missing from the live YMES schema, based on the reviewed
-- MESTEST PostgreSQL CREATE-only reference. Existing source tables are untouched.
-- ymes_app receives SELECT only until verified query/command APIs are delivered.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP603:0131', 0));

DO $guard$
DECLARE
    object_name text;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0131 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_catalog.pg_namespace WHERE nspname='YMES')
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;

    FOREACH object_name IN ARRAY ARRAY[
        'tblinvwip_incoming',
        'tblwipcont_error',
        'tblinvscrinbasis',
        'tblinvscrindetail',
        'tblinvscrincomponent',
        'tblinvscrinfailbin'
    ] LOOP
        IF to_regclass(format('%I.%I','YMES',object_name)) IS NOT NULL THEN
            RAISE EXCEPTION 'YMES.% already exists; compare it before applying 0131',object_name;
        END IF;
        IF EXISTS (
            SELECT 1 FROM pg_catalog.pg_class c
            JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
            WHERE lower(c.relname)=object_name AND n.nspname<>'YMES'
              AND c.relkind IN ('r','p','v','m','f','S')
        ) THEN
            RAISE EXCEPTION 'An object named % exists outside YMES; compare it before applying 0131',object_name;
        END IF;
    END LOOP;

    FOREACH object_name IN ARRAY ARRAY[
        'pk_tblinvwip_incoming',
        'i_tblwipcont_error_01',
        'i_tblwipcont_error_02',
        'pk_tblinvscrinbasis',
        'pk_tblinvscrindetail',
        'pk_tblinvscrincomponent',
        'pk_tblinvscrinfailbin'
    ] LOOP
        IF EXISTS (
            SELECT 1 FROM pg_catalog.pg_class c
            JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
            WHERE c.relname=object_name AND n.nspname='YMES'
        ) THEN
            RAISE EXCEPTION 'YMES object/index name % is already in use; compare it before applying 0131',object_name;
        END IF;
    END LOOP;
END
$guard$;

CREATE TABLE "YMES".tblinvwip_incoming (
    inventoryno varchar(20) NOT NULL,
    lotserial varchar(55) NOT NULL,
    lotno varchar(50) NOT NULL,
    opno varchar(20) NOT NULL,
    unitno varchar(30) NOT NULL,
    qty numeric(12,4) NOT NULL,
    baselotno varchar(50) NOT NULL,
    inputdate timestamp without time zone,
    frombuno varchar(50),
    productno varchar(50),
    productversion varchar(5),
    customerno varchar(50),
    priority numeric(2,0),
    motypeno numeric(2,0),
    releasestate numeric(1,0),
    CONSTRAINT pk_tblinvwip_incoming PRIMARY KEY (lotserial)
);
COMMENT ON TABLE "YMES".tblinvwip_incoming IS 'MES Oracle source: MESTEST.TBLINVWIP_INCOMING (WP603)';

CREATE TABLE "YMES".tblwipcont_error (
    lotserial varchar(55),
    opno varchar(20),
    errorno varchar(20),
    errorlevel numeric(1,0),
    errorqty numeric(12,4),
    componentno varchar(50),
    loggroupserial varchar(50),
    reasontype numeric(1,0) DEFAULT 0 NOT NULL,
    description varchar(255),
    reasonbase varchar(20),
    judgestate numeric(1,0)
);
COMMENT ON TABLE "YMES".tblwipcont_error IS 'MES Oracle source: MESTEST.TBLWIPCONT_ERROR (WP603); no primary key declared';
CREATE INDEX i_tblwipcont_error_01
    ON "YMES".tblwipcont_error (loggroupserial, errorno);
CREATE INDEX i_tblwipcont_error_02
    ON "YMES".tblwipcont_error (lotserial);

CREATE TABLE "YMES".tblinvscrinbasis (
    scrinno varchar(20) NOT NULL,
    state numeric(1,0) NOT NULL,
    description varchar(50),
    creator varchar(50),
    createdate timestamp without time zone,
    inventoryno varchar(20) NOT NULL,
    inputdate timestamp without time zone,
    source numeric(2,0) NOT NULL,
    frominventoryno varchar(20) NOT NULL,
    orgstate numeric(1,0),
    canceluser varchar(10),
    canceldate timestamp without time zone,
    erpno varchar(20),
    toerp numeric(1,0) DEFAULT 0,
    CONSTRAINT pk_tblinvscrinbasis PRIMARY KEY (scrinno)
);
COMMENT ON TABLE "YMES".tblinvscrinbasis IS 'MES Oracle source: MESTEST.TBLINVSCRINBASIS (WP603)';

CREATE TABLE "YMES".tblinvscrindetail (
    scrinno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    lotserial varchar(55) NOT NULL,
    opno varchar(20) NOT NULL,
    scrapqty numeric(12,4) DEFAULT 0,
    lossqty numeric(12,4) DEFAULT 0,
    unitno varchar(30) NOT NULL,
    baselotno varchar(50) NOT NULL,
    inputdate timestamp without time zone,
    source numeric(2,0) NOT NULL,
    frominventoryno varchar(20),
    CONSTRAINT pk_tblinvscrindetail PRIMARY KEY (scrinno, lotserial, source)
);
COMMENT ON TABLE "YMES".tblinvscrindetail IS 'MES Oracle source: MESTEST.TBLINVSCRINDETAIL (WP603)';

CREATE TABLE "YMES".tblinvscrincomponent (
    scrinno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    lotserial varchar(55) NOT NULL,
    componentno varchar(50) NOT NULL,
    scrapqty numeric(12,4) DEFAULT 0,
    goodqty numeric(12,4) DEFAULT 0,
    unitno varchar(30) NOT NULL,
    CONSTRAINT pk_tblinvscrincomponent PRIMARY KEY (scrinno, lotserial, componentno)
);
COMMENT ON TABLE "YMES".tblinvscrincomponent IS 'MES Oracle source: MESTEST.TBLINVSCRINCOMPONENT (WP603)';

CREATE TABLE "YMES".tblinvscrinfailbin (
    scrinno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    lotserial varchar(55) NOT NULL,
    bin1 numeric(6,0) DEFAULT 0,
    bin2 numeric(6,0) DEFAULT 0,
    bin3 numeric(6,0) DEFAULT 0,
    bin4 numeric(6,0) DEFAULT 0,
    bin5 numeric(6,0) DEFAULT 0,
    bin6 numeric(6,0) DEFAULT 0,
    bin7 numeric(6,0) DEFAULT 0,
    bin8 numeric(6,0) DEFAULT 0,
    CONSTRAINT pk_tblinvscrinfailbin PRIMARY KEY (scrinno, lotserial)
);
COMMENT ON TABLE "YMES".tblinvscrinfailbin IS 'MES Oracle source: MESTEST.TBLINVSCRINFAILBIN (WP603)';

GRANT SELECT ON "YMES".tblinvwip_incoming,
    "YMES".tblwipcont_error,
    "YMES".tblinvscrinbasis,
    "YMES".tblinvscrindetail,
    "YMES".tblinvscrincomponent,
    "YMES".tblinvscrinfailbin TO ymes_app;

DO $verify$
DECLARE
    object_name text;
BEGIN
    FOREACH object_name IN ARRAY ARRAY[
        'tblinvwip_incoming','tblwipcont_error','tblinvscrinbasis',
        'tblinvscrindetail','tblinvscrincomponent','tblinvscrinfailbin'
    ] LOOP
        IF NOT has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'SELECT')
           OR has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'INSERT')
           OR has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'UPDATE')
           OR has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'DELETE') THEN
            RAISE EXCEPTION 'YMES.% did not receive the intended SELECT-only ymes_app privilege',object_name;
        END IF;
    END LOOP;
END
$verify$;

COMMIT;
