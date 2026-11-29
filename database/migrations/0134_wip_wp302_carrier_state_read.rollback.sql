-- Revoke only the WP302 read grants. This does not modify any source data.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '30s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP302:0134', 0));

DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0134 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regclass('"YMES".tblwipcarrierstate') IS NULL
       OR to_regclass('"YMES".tblwipcarrierstatedetail') IS NULL
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','SELECT')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','SELECT') THEN
        RAISE EXCEPTION 'WP302 read grant baseline changed; compare before rollback';
    END IF;
    IF has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstate','DELETE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipcarrierstatedetail','DELETE') THEN
        RAISE EXCEPTION 'ymes_app write privileges exist; refusing to change ACL during rollback';
    END IF;
END
$guard$;

REVOKE SELECT ON "YMES".tblwipcarrierstate, "YMES".tblwipcarrierstatedetail FROM ymes_app;
COMMIT;
