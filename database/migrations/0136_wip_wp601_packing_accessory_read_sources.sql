-- WP601 read-only accessory catalog sources from the audited PD102/PD112 references.
-- Create the two missing source tables empty and grant ymes_app SELECT only.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0136', 0));

DO $guard$
DECLARE
    object_name text;
BEGIN
    IF (current_database() <> 'ymes' AND current_database() !~ '^ymes_[a-z0-9_]+_qa$')
       OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0136 requires a writable PostgreSQL 14 transaction on ymes or an isolated ymes_*_qa database as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;

    FOREACH object_name IN ARRAY ARRAY['tblprdpackingaccessory','tblprdpackingruleaccessory'] LOOP
        IF EXISTS (
            SELECT 1 FROM pg_catalog.pg_class c
            JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
            WHERE c.relname=object_name
              AND c.relkind IN ('r','p','v','m','f','S')
        ) THEN
            RAISE EXCEPTION 'Object % already exists in a schema; refusing WP601 migration', object_name;
        END IF;
    END LOOP;
END
$guard$;

CREATE TABLE "YMES".tblprdpackingaccessory (
    productno varchar(50) NOT NULL,
    productversion varchar(5) NOT NULL,
    accessorybarcode varchar(50) NOT NULL,
    description varchar(255),
    creator varchar(10) NOT NULL,
    createdate timestamp(0) without time zone NOT NULL,
    datastamp numeric(11,0) DEFAULT 0,
    reviser varchar(10),
    revisedate timestamp(0) without time zone,
    CONSTRAINT pk_tblprdpackingaccessory PRIMARY KEY (productno, productversion, accessorybarcode)
);
COMMENT ON TABLE "YMES".tblprdpackingaccessory IS 'MES Oracle source: MESTEST.TBLPRDPACKINGACCESSORY (PD102)';

CREATE TABLE "YMES".tblprdpackingruleaccessory (
    packingruleno varchar(50) NOT NULL,
    packingruleversion varchar(5) NOT NULL,
    accessorybarcode varchar(50) NOT NULL,
    description varchar(255),
    creator varchar(10) NOT NULL,
    createdate timestamp(0) without time zone NOT NULL,
    datastamp numeric(11,0) DEFAULT 0,
    reviser varchar(10),
    revisedate timestamp(0) without time zone,
    CONSTRAINT pk_prdpackingruleaccessory PRIMARY KEY (packingruleno, packingruleversion, accessorybarcode)
);
COMMENT ON TABLE "YMES".tblprdpackingruleaccessory IS 'MES Oracle source: MESTEST.TBLPRDPACKINGRULEACCESSORY (PD112)';

GRANT SELECT ON TABLE "YMES".tblprdpackingaccessory, "YMES".tblprdpackingruleaccessory TO ymes_app;

DO $verify$
DECLARE
    relation_oid oid;
BEGIN
    relation_oid := to_regclass('"YMES".tblprdpackingaccessory');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLPRDPACKINGACCESSORY (PD102)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 9
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (productno, productversion, accessorybarcode)'
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION '0136 did not establish audited product accessory schema and SELECT-only access';
    END IF;

    relation_oid := to_regclass('"YMES".tblprdpackingruleaccessory');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLPRDPACKINGRULEACCESSORY (PD112)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 9
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (packingruleno, packingruleversion, accessorybarcode)'
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION '0136 did not establish audited packing-rule accessory schema and SELECT-only access';
    END IF;
END
$verify$;

COMMIT;
