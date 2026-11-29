-- WP913: preserve Oracle property definitions and grant only the lot/component
-- property operations used by the authenticated API. The source tables are
-- retained; only the absent component-property definition table is created.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP913:0128', 0));

DO $guard$
DECLARE
    table_name text;
    expected_columns text[];
    required_columns text[];
    expected_pk text[];
    observed_pk text[];
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0128 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR to_regclass('"YMES".tblsyscomponentproperty') IS NOT NULL
       OR EXISTS (
           SELECT 1 FROM pg_catalog.pg_class c
           JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
           WHERE lower(c.relname)='tblsyscomponentproperty'
       ) THEN
        RAISE EXCEPTION 'YMES schema or component-property definition table state changed; inspect before 0128';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'ymes_app schema privileges differ from the audited setup';
    END IF;
    IF NOT has_table_privilege('ymes_app','"YMES".tblwiplotbasis','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblsyseventlog','INSERT') THEN
        RAISE EXCEPTION 'Existing WP913 lot or event-log baseline privilege is missing';
    END IF;

    FOREACH table_name IN ARRAY ARRAY[
        'tblwiplotproperty','tblwipcomponentstate','tblwipcomponentproperty',
        'tblsyslotpropertybasis'
    ] LOOP
        IF to_regclass(format('"YMES".%I',table_name)) IS NULL THEN
            RAISE EXCEPTION 'Required WP913 source table YMES.% is missing',table_name;
        END IF;
    END LOOP;

    FOR table_name, required_columns IN
        SELECT * FROM (VALUES
            ('tblwiplotbasis', ARRAY['baselotno','orglotno','lotstate','mono','productno','productversion','lotserial']::text[]),
            ('tblwiplotproperty', ARRAY['lotno','propertyno','propertyvalue','lotserial']::text[]),
            ('tblwipcomponentstate', ARRAY['lotno','componentno','goodqty','scrapqty','status','lotserial']::text[]),
            ('tblwipcomponentproperty', ARRAY['lotno','componentno','propertyno','propertyvalue','lotserial']::text[]),
            ('tblsyslotpropertybasis', ARRAY['propertyno','propertyname','datatype','transfertype','description','tabletype']::text[]),
            ('tblsyseventlog', ARRAY['userid','recorddate','servicename','description','keyfield','keyvalue','computername']::text[])
        ) AS expected(name,columns)
    LOOP
        IF EXISTS (
            SELECT 1 FROM unnest(required_columns) AS expected(column_name)
            WHERE NOT EXISTS (
                SELECT 1 FROM pg_catalog.pg_attribute a
                WHERE a.attrelid=to_regclass(format('"YMES".%I',table_name))
                  AND a.attname=expected.column_name AND a.attnum>0 AND NOT a.attisdropped
            )
        ) THEN
            RAISE EXCEPTION 'Required WP913 source columns changed or are missing on YMES.%',table_name;
        END IF;
    END LOOP;

    FOR table_name, expected_pk IN
        SELECT * FROM (VALUES
            ('tblwiplotbasis', ARRAY['baselotno']::text[]),
            ('tblwiplotproperty', ARRAY['lotno','propertyno']::text[]),
            ('tblwipcomponentstate', ARRAY['lotno','componentno']::text[]),
            ('tblwipcomponentproperty', ARRAY['lotno','componentno','propertyno']::text[]),
            ('tblsyslotpropertybasis', ARRAY['propertyno']::text[])
        ) AS expected(name,columns)
    LOOP
        SELECT array_agg(a.attname::text ORDER BY key_column.ordinality)
        INTO observed_pk
        FROM pg_catalog.pg_constraint k
        JOIN pg_catalog.pg_class c ON c.oid=k.conrelid
        JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
        CROSS JOIN LATERAL unnest(k.conkey) WITH ORDINALITY AS key_column(attnum,ordinality)
        JOIN pg_catalog.pg_attribute a ON a.attrelid=c.oid AND a.attnum=key_column.attnum
        WHERE n.nspname='YMES' AND lower(c.relname)=table_name AND k.contype='p';
        IF observed_pk IS DISTINCT FROM expected_pk THEN
            RAISE EXCEPTION 'WP913 source primary key changed on YMES.% (observed %)',table_name,observed_pk;
        END IF;
    END LOOP;

    IF has_table_privilege('ymes_app','"YMES".tblwiplotproperty','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwiplotproperty','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwiplotproperty','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwiplotproperty','DELETE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcomponentstate','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','DELETE')
       OR has_table_privilege('ymes_app','"YMES".tblsyslotpropertybasis','SELECT') THEN
        RAISE EXCEPTION 'ymes_app already has WP913 source privileges; reconcile grants before 0128';
    END IF;
END
$guard$;

CREATE TABLE "YMES".tblsyscomponentproperty (
    propertyno varchar(20) NOT NULL,
    propertyname varchar(50),
    datatype numeric(1,0) NOT NULL,
    transfertype numeric(1,0) DEFAULT 0 NOT NULL,
    tabletype numeric(1,0) NOT NULL,
    tablename varchar(50),
    fieldname varchar(50),
    description varchar(255),
    issuestate numeric(1,0) DEFAULT 0 NOT NULL,
    updatetype numeric(1,0) DEFAULT 0,
    datastamp numeric(11,0) DEFAULT 0,
    creator varchar(10),
    createdate timestamp without time zone,
    reviser varchar(10),
    revisedate timestamp without time zone,
    CONSTRAINT pk_tblsyscomponentproperty PRIMARY KEY (propertyno)
);
COMMENT ON TABLE "YMES".tblsyscomponentproperty IS 'MES Oracle source: MESTEST.TBLSYSCOMPONENTPROPERTY';

REVOKE ALL ON TABLE "YMES".tblsyscomponentproperty FROM PUBLIC, ymes_app;
GRANT SELECT ON TABLE "YMES".tblwipcomponentstate,
    "YMES".tblsyslotpropertybasis,
    "YMES".tblsyscomponentproperty TO ymes_app;
GRANT SELECT, INSERT, UPDATE, DELETE ON TABLE
    "YMES".tblwiplotproperty,
    "YMES".tblwipcomponentproperty TO ymes_app;

DO $verify$
DECLARE
    target_oid oid := to_regclass('"YMES".tblsyscomponentproperty');
BEGIN
    IF target_oid IS NULL
       OR obj_description(target_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLSYSCOMPONENTPROPERTY'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute
           WHERE attrelid=target_oid AND attnum>0 AND NOT attisdropped) <> 15
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentstate','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblsyslotpropertybasis','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblsyscomponentproperty','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','INSERT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','UPDATE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','DELETE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','INSERT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','UPDATE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','DELETE')
       OR has_table_privilege('ymes_app','"YMES".tblsyscomponentproperty','INSERT,UPDATE,DELETE') THEN
        RAISE EXCEPTION 'WP913 0128 post-migration verification failed';
    END IF;
END
$verify$;

COMMIT;
