-- Revoke only the SELECT grants introduced by WP601 migration 0135.
-- Keep both source tables and all stored configuration unchanged.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0135', 0));

DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0135 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF NOT has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','DELETE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','DELETE') THEN
        RAISE EXCEPTION '0135 rollback expects SELECT-only access on both source tables';
    END IF;
END
$guard$;

REVOKE SELECT ON TABLE
    "YMES".tblwipmolinepackconfig,
    "YMES".tblwipmolinepacklabelprinter
FROM ymes_app;

DO $verify$
BEGIN
    IF has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','SELECT') THEN
        RAISE EXCEPTION '0135 rollback did not remove SELECT access';
    END IF;
END
$verify$;

COMMIT;
