-- Grant the RT310 API SELECT-only access to the audited packaging merge log.
-- The source table already exists; this migration changes privileges only.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:RT310:0137', 0));

DO $guard$
DECLARE
    source_oid oid;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0137 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;

    source_oid := to_regclass('"YMES".tblinvpackmergelog');
    IF source_oid IS NULL
       OR (SELECT relkind FROM pg_catalog.pg_class WHERE oid=source_oid) <> 'r'
       OR pg_catalog.pg_get_userbyid((SELECT relowner FROM pg_catalog.pg_class WHERE oid=source_oid)) <> 'postgres'
       OR pg_catalog.obj_description(source_oid,'pg_class') IS DISTINCT FROM
          'MES Oracle source: MESTEST.TBLINVPACKMERGELOG (WP601)'
       OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_catalog.pg_attribute WHERE attrelid=source_oid AND attnum>0 AND NOT attisdropped)
          IS DISTINCT FROM ARRAY['mono','frompacklevel','frompackno','frompackname','frompackopno','frompacktype','frompackqty','topacklevel','topackno','topackname','topackopno','topacktype','topackqty','action','creator','createdate']::text[]
       OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_catalog.pg_attribute WHERE attrelid=source_oid AND attnum>0 AND NOT attisdropped)
          IS DISTINCT FROM ARRAY['character varying(50)','numeric(1,0)','character varying(50)','character varying(50)','character varying(20)','numeric(1,0)','numeric(12,4)','numeric(1,0)','character varying(50)','character varying(50)','character varying(20)','numeric(1,0)','numeric(12,4)','numeric(1,0)','character varying(10)','timestamp without time zone']::text[]
       OR EXISTS (SELECT 1 FROM pg_catalog.pg_attribute WHERE attrelid=source_oid AND attnum>0 AND NOT attisdropped AND NOT attnotnull)
       OR EXISTS (SELECT 1 FROM pg_catalog.pg_constraint WHERE conrelid=source_oid)
       OR EXISTS (SELECT 1 FROM pg_catalog.pg_index WHERE indrelid=source_oid)
       OR has_table_privilege('ymes_app',source_oid,'SELECT')
       OR has_table_privilege('ymes_app',source_oid,'INSERT')
       OR has_table_privilege('ymes_app',source_oid,'UPDATE')
       OR has_table_privilege('ymes_app',source_oid,'DELETE')
       OR has_table_privilege('ymes_app',source_oid,'TRUNCATE') THEN
        RAISE EXCEPTION 'YMES.tblinvpackmergelog differs from the audited source or ACL baseline';
    END IF;
END
$guard$;

GRANT SELECT ON TABLE "YMES".tblinvpackmergelog TO ymes_app;

DO $verify$
BEGIN
    IF NOT has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','DELETE')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','TRUNCATE') THEN
        RAISE EXCEPTION '0137 failed to establish SELECT-only access';
    END IF;
END
$verify$;

COMMIT;
