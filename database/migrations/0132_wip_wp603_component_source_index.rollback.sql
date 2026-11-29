-- Remove only the exact 0132 source index, and only while its table is empty.
-- This avoids weakening the source uniqueness rule after the inventory is used.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP603:0132', 0));

LOCK TABLE "YMES".tblinvwipinventory_component IN SHARE MODE;

DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0132 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_catalog.pg_index i
        JOIN pg_catalog.pg_class ix ON ix.oid=i.indexrelid
        WHERE i.indrelid=to_regclass('"YMES".tblinvwipinventory_component')
          AND ix.relname='pk_tblwipinv_component' AND i.indisunique
          AND pg_get_indexdef(i.indexrelid) LIKE '%(inventoryno, lotno, componentno)'
    ) THEN
        RAISE EXCEPTION 'YMES.pk_tblwipinv_component is missing or differs from 0132; refusing rollback';
    END IF;
    IF EXISTS (SELECT 1 FROM "YMES".tblinvwipinventory_component LIMIT 1) THEN
        RAISE EXCEPTION 'YMES.tblinvwipinventory_component is not empty; refusing to remove source uniqueness';
    END IF;
END
$guard$;

DROP INDEX "YMES".pk_tblwipinv_component;
COMMIT;
