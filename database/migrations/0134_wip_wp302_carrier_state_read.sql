-- WP302 needs SELECT only for its two visible grid sources. No log or write access is granted.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '30s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP302:0134', 0));

DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0134 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;
    IF to_regclass('"YMES".tblwipcarrierstate') IS NULL
       OR to_regclass('"YMES".tblwipcarrierstatedetail') IS NULL THEN
        RAISE EXCEPTION 'WP302 carrier source tables are missing';
    END IF;
    IF has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','SELECT') THEN
        RAISE EXCEPTION 'A WP302 read grant already exists; compare ACL before 0134';
    END IF;
    IF has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','DELETE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','DELETE') THEN
        RAISE EXCEPTION 'ymes_app write privileges already exist; review before 0134';
    END IF;
END
$guard$;

GRANT SELECT ON "YMES".tblwipcarrierstate, "YMES".tblwipcarrierstatedetail TO ymes_app;
COMMIT;
