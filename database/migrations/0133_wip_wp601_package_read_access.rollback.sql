-- Revoke only the WP601 package list/content SELECT grants; retain tables and data.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0133', 0));

DO $guard$
DECLARE
    object_name text;
    relation_oid oid;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0133 rollback requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    FOR object_name IN SELECT unnest(ARRAY[
        'tblwipmolinepackl1','tblwipmolinepackl2','tblwipmolinepackl3',
        'tblwipmolinepackl4','tblwipmolinepackl5','tblwipmolinepackl6',
        'tblwipmolinepackl1detail','tblwipmolinepackl2detail','tblwipmolinepackl3detail',
        'tblwipmolinepackl4detail','tblwipmolinepackl5detail','tblwipmolinepackl6detail'
    ]) LOOP
        relation_oid := to_regclass(format('%I.%I','YMES',object_name));
        IF relation_oid IS NULL
           OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
           OR has_table_privilege('ymes_app',relation_oid,'INSERT')
           OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
           OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
            RAISE EXCEPTION '0133 rollback expects SELECT-only access on YMES.%',object_name;
        END IF;
    END LOOP;
END
$guard$;

REVOKE SELECT ON TABLE
    "YMES".tblwipmolinepackl1,
    "YMES".tblwipmolinepackl2,
    "YMES".tblwipmolinepackl3,
    "YMES".tblwipmolinepackl4,
    "YMES".tblwipmolinepackl5,
    "YMES".tblwipmolinepackl6,
    "YMES".tblwipmolinepackl1detail,
    "YMES".tblwipmolinepackl2detail,
    "YMES".tblwipmolinepackl3detail,
    "YMES".tblwipmolinepackl4detail,
    "YMES".tblwipmolinepackl5detail,
    "YMES".tblwipmolinepackl6detail
FROM ymes_app;
COMMIT;
