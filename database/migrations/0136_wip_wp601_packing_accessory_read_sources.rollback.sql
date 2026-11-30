-- Roll back only the two empty source tables created by migration 0136.
-- Refuse to remove either table after source rows have been synchronized or inserted.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0136', 0));

DO $guard$
DECLARE
    relation_oid oid;
BEGIN
    IF (current_database() <> 'ymes' AND current_database() !~ '^ymes_[a-z0-9_]+_qa$')
       OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0136 rollback requires PostgreSQL 14 on ymes or an isolated ymes_*_qa database as postgres';
    END IF;

    relation_oid := to_regclass('"YMES".tblprdpackingaccessory');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLPRDPACKINGACCESSORY (PD102)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 9
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (productno, productversion, accessorybarcode)'
       OR EXISTS (SELECT 1 FROM "YMES".tblprdpackingaccessory LIMIT 1)
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION 'YMES.tblprdpackingaccessory is not the empty 0136 source table; refusing destructive rollback';
    END IF;

    relation_oid := to_regclass('"YMES".tblprdpackingruleaccessory');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLPRDPACKINGRULEACCESSORY (PD112)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 9
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (packingruleno, packingruleversion, accessorybarcode)'
       OR EXISTS (SELECT 1 FROM "YMES".tblprdpackingruleaccessory LIMIT 1)
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION 'YMES.tblprdpackingruleaccessory is not the empty 0136 source table; refusing destructive rollback';
    END IF;
END
$guard$;

REVOKE SELECT ON TABLE "YMES".tblprdpackingaccessory, "YMES".tblprdpackingruleaccessory FROM ymes_app;
DROP TABLE "YMES".tblprdpackingaccessory;
DROP TABLE "YMES".tblprdpackingruleaccessory;

DO $verify$
BEGIN
    IF to_regclass('"YMES".tblprdpackingaccessory') IS NOT NULL
       OR to_regclass('"YMES".tblprdpackingruleaccessory') IS NOT NULL THEN
        RAISE EXCEPTION '0136 rollback did not remove its empty source tables';
    END IF;
END
$verify$;

COMMIT;
