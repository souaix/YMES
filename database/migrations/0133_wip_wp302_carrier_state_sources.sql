-- WP302: create only the two source-backed tables proven absent from every schema.
-- CarrierState, CarrierStateDetail and CarrierStateDetailLog already exist; this migration does not recreate them.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP302:0133', 0));

DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0133 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;
    IF to_regclass('"YMES".tblwipcarrierstate') IS NULL
       OR to_regclass('"YMES".tblwipcarrierstatedetail') IS NULL
       OR to_regclass('"YMES".tblwipcarrierstatedetaillog') IS NULL
       OR to_regclass('"YMES".tbleqpcarrierbasis') IS NULL
       OR to_regclass('"YMES".tblwiplotbasis') IS NULL
       OR to_regclass('"YMES".tblwiplotstate') IS NULL
       OR to_regclass('"YMES".tblwipcomponentstate') IS NULL THEN
        RAISE EXCEPTION 'An audited WP302 shared dependency is missing; stop and compare before 0133';
    END IF;
    IF has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetaillog','SELECT') THEN
        RAISE EXCEPTION 'An audited carrier-state ACL changed; review before 0133';
    END IF;
    IF to_regclass('"YMES".tbleqpcarriertype') IS NOT NULL
       OR to_regclass('"YMES".tblinvstockerstate') IS NOT NULL THEN
        RAISE EXCEPTION 'A target table already exists in YMES; compare its live structure before 0133';
    END IF;
    IF EXISTS (
        SELECT 1 FROM pg_catalog.pg_class c
        JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
        WHERE lower(c.relname)=ANY(ARRAY['tbleqpcarriertype','tblinvstockerstate'])
          AND n.nspname NOT IN ('pg_catalog','information_schema')
          AND c.relkind IN ('r','p','v','m','f','S')
    ) THEN
        RAISE EXCEPTION 'A WP302 target object exists outside YMES; inspect before 0133';
    END IF;
    IF EXISTS (
        SELECT 1 FROM pg_catalog.pg_class c
        WHERE c.relkind='i' AND lower(c.relname)=ANY(ARRAY['pk_tbleqpcarriertype','pk_tblinvstockerstate'])
    ) THEN
        RAISE EXCEPTION 'A WP302 source index name already exists; inspect before 0133';
    END IF;
END
$guard$;

-- Source: database/reference/mestest_carrier_type_create.sql (MESTEST.TBLEQPCARRIERTYPE).
CREATE TABLE "YMES".tbleqpcarriertype (
    carriertype varchar(50) NOT NULL,
    carriercategory varchar(50) NOT NULL,
    uselayer numeric(1,0) NOT NULL,
    carrierlayer numeric(3,0) DEFAULT 1,
    carriercapacity numeric(3,0) DEFAULT 1,
    description varchar(255),
    creator varchar(10),
    createdate timestamp without time zone,
    issuestate numeric(1,0) DEFAULT 0 NOT NULL,
    startposition numeric(3,0) DEFAULT 1,
    datastamp numeric(11,0) DEFAULT 0,
    reviser varchar(10),
    revisedate timestamp without time zone,
    CONSTRAINT pk_tbleqpcarriertype PRIMARY KEY (carriertype)
);
COMMENT ON TABLE "YMES".tbleqpcarriertype IS 'MES Oracle source: MESTEST.TBLEQPCARRIERTYPE';

-- Source: database/reference/mestest_wip_wp302_create.sql (MESTEST.TBLINVSTOCKERSTATE).
CREATE TABLE "YMES".tblinvstockerstate (
    stockerno varchar(20) NOT NULL,
    locatorno varchar(20) NOT NULL,
    contentno varchar(50) NOT NULL,
    areano varchar(20) NOT NULL,
    lotno varchar(20),
    carrierno varchar(20),
    creator varchar(10) NOT NULL,
    createdate timestamp without time zone NOT NULL,
    CONSTRAINT pk_tblinvstockerstate PRIMARY KEY (stockerno,locatorno,contentno)
);
COMMENT ON TABLE "YMES".tblinvstockerstate IS 'MES Oracle source: MESTEST.TBLINVSTOCKERSTATE';

REVOKE ALL PRIVILEGES ON "YMES".tbleqpcarriertype,"YMES".tblinvstockerstate FROM PUBLIC,ymes_app;
COMMIT;
