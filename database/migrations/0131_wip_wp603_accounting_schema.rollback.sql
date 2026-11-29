-- Remove only the six empty WP603 tables created by 0131.
-- The independent source-index correction in 0132 has its own rollback.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP603:0131', 0));

DO $guard$
DECLARE
    object_name text;
    relation_oid oid;
    has_rows boolean;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0131 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    FOREACH object_name IN ARRAY ARRAY[
        'tblinvwip_incoming','tblwipcont_error','tblinvscrinbasis',
        'tblinvscrindetail','tblinvscrincomponent','tblinvscrinfailbin'
    ] LOOP
        relation_oid := to_regclass(format('%I.%I','YMES',object_name));
        IF relation_oid IS NULL THEN
            RAISE EXCEPTION 'YMES.% is missing; refusing 0131 rollback',object_name;
        END IF;
        EXECUTE format('SELECT EXISTS (SELECT 1 FROM %I.%I LIMIT 1)','YMES',object_name)
          INTO has_rows;
        IF has_rows THEN
            RAISE EXCEPTION 'YMES.% is not empty; refusing destructive 0131 rollback',object_name;
        END IF;
        IF NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
           OR has_table_privilege('ymes_app',relation_oid,'INSERT')
           OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
           OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
            RAISE EXCEPTION 'YMES.% ymes_app ACL differs from the 0131 read-only baseline',object_name;
        END IF;
        IF EXISTS (SELECT 1 FROM pg_catalog.pg_constraint WHERE confrelid=relation_oid) THEN
            RAISE EXCEPTION 'YMES.% has a dependent foreign key; refusing 0131 rollback',object_name;
        END IF;
    END LOOP;
END
$guard$;

DROP TABLE "YMES".tblinvwip_incoming;
DROP TABLE "YMES".tblwipcont_error;
DROP TABLE "YMES".tblinvscrinbasis;
DROP TABLE "YMES".tblinvscrindetail;
DROP TABLE "YMES".tblinvscrincomponent;
DROP TABLE "YMES".tblinvscrinfailbin;
COMMIT;
