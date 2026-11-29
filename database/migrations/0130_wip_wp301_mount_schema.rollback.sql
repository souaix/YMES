-- Drop only the six empty WP301 dependency tables created by migration 0130.
-- Refuse rollback if rows or objects depending on these tables have appeared.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP301:0130', 0));

DO $guard$
DECLARE
    object_name text;
    has_rows boolean;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0130 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    FOREACH object_name IN ARRAY ARRAY[
        'tblwipeqpmaterialstate',
        'tblwipeqpmtlstate_comp',
        'tbl_binklessmapstate',
        'tbl_bsubstratemapstate',
        'tbloemomateriallist',
        'tbloparea'
    ] LOOP
        IF to_regclass(format('%I.%I','YMES',object_name)) IS NULL THEN
            RAISE EXCEPTION 'YMES.% is missing; refusing 0130 rollback',object_name;
        END IF;
        EXECUTE format('SELECT EXISTS (SELECT 1 FROM %I.%I LIMIT 1)','YMES',object_name)
          INTO has_rows;
        IF has_rows THEN
            RAISE EXCEPTION 'YMES.% is not empty; refusing destructive 0130 rollback',object_name;
        END IF;
        IF NOT has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'SELECT')
           OR has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'INSERT')
           OR has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'UPDATE')
           OR has_table_privilege('ymes_app',format('%I.%I','YMES',object_name),'DELETE') THEN
            RAISE EXCEPTION 'YMES.% ymes_app ACL differs from the 0130 read-only baseline',object_name;
        END IF;
        IF EXISTS (
            SELECT 1 FROM pg_catalog.pg_constraint k
            WHERE k.confrelid=to_regclass(format('%I.%I','YMES',object_name))
        ) THEN
            RAISE EXCEPTION 'YMES.% has a dependent foreign key; refusing 0130 rollback',object_name;
        END IF;
    END LOOP;
    IF NOT has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblsmdsmtareaeqpmap','DELETE') THEN
        RAISE EXCEPTION 'SMD equipment-area map ymes_app ACL differs from the 0130 baseline';
    END IF;
END
$guard$;

REVOKE SELECT ON "YMES".tblsmdsmtareaeqpmap FROM ymes_app;
DROP TABLE "YMES".tblwipeqpmaterialstate;
DROP TABLE "YMES".tblwipeqpmtlstate_comp;
DROP TABLE "YMES".tbl_binklessmapstate;
DROP TABLE "YMES".tbl_bsubstratemapstate;
DROP TABLE "YMES".tbloemomateriallist;
DROP TABLE "YMES".tbloparea;
COMMIT;
