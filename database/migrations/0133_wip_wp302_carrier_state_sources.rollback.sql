-- Rollback for 0133. Refuses to remove either source table after data has been added.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP302:0133', 0));

DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0133 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regclass('"YMES".tbleqpcarriertype') IS NULL
       OR to_regclass('"YMES".tblinvstockerstate') IS NULL THEN
        RAISE EXCEPTION 'Both 0133 tables must exist; inspect the live schema before rollback';
    END IF;
    IF EXISTS (SELECT 1 FROM "YMES".tbleqpcarriertype LIMIT 1)
       OR EXISTS (SELECT 1 FROM "YMES".tblinvstockerstate LIMIT 1) THEN
        RAISE EXCEPTION 'WP302 source data exists; refusing destructive rollback';
    END IF;
END
$guard$;

REVOKE ALL PRIVILEGES ON "YMES".tbleqpcarriertype,"YMES".tblinvstockerstate FROM PUBLIC,ymes_app;
DROP TABLE "YMES".tblinvstockerstate;
DROP TABLE "YMES".tbleqpcarriertype;
COMMIT;
