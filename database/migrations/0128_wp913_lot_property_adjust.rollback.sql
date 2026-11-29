-- WP913 rollback: allowed only before the new component-property definition
-- catalog has been populated. Source property rows are never deleted here.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP913:0128', 0));

DO $guard$
DECLARE
    target_oid oid := to_regclass('"YMES".tblsyscomponentproperty');
    definition_count bigint;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION 'WP913 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF target_oid IS NULL
       OR obj_description(target_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLSYSCOMPONENTPROPERTY'
       OR pg_get_userbyid((SELECT relowner FROM pg_catalog.pg_class WHERE oid=target_oid)) <> 'postgres'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute
           WHERE attrelid=target_oid AND attnum>0 AND NOT attisdropped) <> 15 THEN
        RAISE EXCEPTION 'WP913 rollback target differs from the migration-created source table';
    END IF;
    EXECUTE 'SELECT count(*) FROM "YMES".tblsyscomponentproperty' INTO definition_count;
    IF definition_count <> 0 THEN
        RAISE EXCEPTION 'WP913 rollback refused: component-property definitions are present';
    END IF;
    IF NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentstate','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblsyslotpropertybasis','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblsyscomponentproperty','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','INSERT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','UPDATE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwiplotproperty','DELETE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','INSERT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','UPDATE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcomponentproperty','DELETE') THEN
        RAISE EXCEPTION 'WP913 rollback privilege state differs from the migration';
    END IF;
END
$guard$;

REVOKE SELECT ON TABLE "YMES".tblwipcomponentstate,
    "YMES".tblsyslotpropertybasis,
    "YMES".tblsyscomponentproperty FROM ymes_app;
REVOKE SELECT, INSERT, UPDATE, DELETE ON TABLE "YMES".tblwiplotproperty,
    "YMES".tblwipcomponentproperty FROM ymes_app;
DROP TABLE "YMES".tblsyscomponentproperty;
COMMIT;
