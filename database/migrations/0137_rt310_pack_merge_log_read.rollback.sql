-- Revoke only the RT310 SELECT privilege introduced by migration 0137.
-- Keep the source table and all stored history unchanged.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:RT310:0137', 0));

DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0137 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF NOT has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','DELETE')
       OR has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','TRUNCATE') THEN
        RAISE EXCEPTION '0137 rollback expects SELECT-only access';
    END IF;
END
$guard$;

REVOKE SELECT ON TABLE "YMES".tblinvpackmergelog FROM ymes_app;

DO $verify$
BEGIN
    IF has_table_privilege('ymes_app','"YMES".tblinvpackmergelog','SELECT') THEN
        RAISE EXCEPTION '0137 rollback did not remove SELECT access';
    END IF;
END
$verify$;

COMMIT;
