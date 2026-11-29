-- Restore the source MESTEST unique index omitted when WP201 first created this
-- shared WP603 table in migration 0074. The live key group was verified empty.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP603:0132', 0));

LOCK TABLE "YMES".tblinvwipinventory_component IN SHARE MODE;

DO $guard$
DECLARE
    relation_oid oid;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0132 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    relation_oid := to_regclass('"YMES".tblinvwipinventory_component');
    IF relation_oid IS NULL THEN
        RAISE EXCEPTION 'YMES.tblinvwipinventory_component is missing; refusing 0132';
    END IF;
    IF NOT EXISTS (
        SELECT 1 FROM pg_catalog.pg_constraint
        WHERE conrelid=relation_oid AND contype='p'
          AND pg_get_constraintdef(oid)='PRIMARY KEY (inventoryno, lotno, componentno, locatorno)'
    ) THEN
        RAISE EXCEPTION 'YMES.tblinvwipinventory_component primary key differs from the audited source';
    END IF;
    IF EXISTS (
        SELECT 1 FROM pg_catalog.pg_class c
        JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
        WHERE c.relname='pk_tblwipinv_component' AND n.nspname='YMES'
    ) THEN
        RAISE EXCEPTION 'YMES.pk_tblwipinv_component already exists; compare it before applying 0132';
    END IF;
    IF EXISTS (
        SELECT 1 FROM "YMES".tblinvwipinventory_component
        GROUP BY inventoryno, lotno, componentno HAVING count(*) > 1
    ) THEN
        RAISE EXCEPTION 'YMES.tblinvwipinventory_component contains duplicate source-index keys';
    END IF;
END
$guard$;

CREATE UNIQUE INDEX pk_tblwipinv_component
    ON "YMES".tblinvwipinventory_component (inventoryno, lotno, componentno);
COMMENT ON INDEX "YMES".pk_tblwipinv_component IS 'MES Oracle source index: MESTEST.PK_TBLWIPINV_COMPONENT (WP603)';
COMMIT;
