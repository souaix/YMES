-- Roll back only the two empty source tables created by migration 0134.
-- Refuses rollback after any source rows have been synchronized or inserted.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0134', 0));

DO $guard$
DECLARE
    relation_oid oid;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0134 rollback requires PostgreSQL 14 on ymes as postgres';
    END IF;

    relation_oid := to_regclass('"YMES".tblprdpackingrulemap');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLPRDPACKINGRULEMAP (PD113)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 9
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (productno, productversion)'
       OR EXISTS (SELECT 1 FROM "YMES".tblprdpackingrulemap LIMIT 1)
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION 'YMES.tblprdpackingrulemap is not the empty 0134 source table; refusing destructive rollback';
    END IF;

    relation_oid := to_regclass('"YMES".tbloemobasis');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLOEMOBASIS (OE201)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 118
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (mono)'
       OR EXISTS (SELECT 1 FROM "YMES".tbloemobasis LIMIT 1)
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE')
       OR to_regclass('"YMES".i_tbloemobasis_01') IS NULL THEN
        RAISE EXCEPTION 'YMES.tbloemobasis is not the empty 0134 source table; refusing destructive rollback';
    END IF;
END
$guard$;

REVOKE SELECT ON TABLE "YMES".tblprdpackingrulemap, "YMES".tbloemobasis FROM ymes_app;
DROP INDEX "YMES".i_tbloemobasis_01;
DROP TABLE "YMES".tblprdpackingrulemap;
DROP TABLE "YMES".tbloemobasis;

DO $verify$
BEGIN
    IF to_regclass('"YMES".tblprdpackingrulemap') IS NOT NULL
       OR to_regclass('"YMES".tbloemobasis') IS NOT NULL
       OR to_regclass('"YMES".i_tbloemobasis_01') IS NOT NULL THEN
        RAISE EXCEPTION '0134 rollback did not remove its empty source objects';
    END IF;
END
$verify$;

COMMIT;
