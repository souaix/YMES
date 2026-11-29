-- Grant SELECT-only access required by the WP601 package list/content API.
-- Source tables are the 12 WP601 master/detail tables created by 0129.
-- The existing Relation SELECT grant is retained; no business data is changed.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0133', 0));

DO $guard$
DECLARE
    object_name text;
    relation_oid oid;
    expected_columns integer;
    expected_pk text;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0133 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;

    FOR object_name, expected_columns, expected_pk IN
        SELECT * FROM (VALUES
            ('tblwipmolinepackl1', 8, 'PRIMARY KEY (l1_packingno)'),
            ('tblwipmolinepackl2', 8, 'PRIMARY KEY (l2_packingno)'),
            ('tblwipmolinepackl3', 8, 'PRIMARY KEY (l3_packingno)'),
            ('tblwipmolinepackl4', 8, 'PRIMARY KEY (l4_packingno)'),
            ('tblwipmolinepackl5', 8, 'PRIMARY KEY (l5_packingno)'),
            ('tblwipmolinepackl6', 8, 'PRIMARY KEY (l6_packingno)'),
            ('tblwipmolinepackl1detail', 5, 'PRIMARY KEY (l1_packingno, lotno)'),
            ('tblwipmolinepackl2detail', 4, 'PRIMARY KEY (l2_packingno, from_packingno)'),
            ('tblwipmolinepackl3detail', 4, 'PRIMARY KEY (l3_packingno, from_packingno)'),
            ('tblwipmolinepackl4detail', 4, 'PRIMARY KEY (l4_packingno, from_packingno)'),
            ('tblwipmolinepackl5detail', 4, 'PRIMARY KEY (l5_packingno, from_packingno)'),
            ('tblwipmolinepackl6detail', 4, 'PRIMARY KEY (l6_packingno, from_packingno)')
        ) AS expected(name, column_count, primary_key)
    LOOP
        relation_oid := to_regclass(format('%I.%I','YMES',object_name));
        IF relation_oid IS NULL
           OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM
              format('MES Oracle source: MESTEST.%s (WP601)', upper(object_name)) THEN
            RAISE EXCEPTION 'YMES.% is missing or has a different source marker', object_name;
        END IF;
        IF (SELECT count(*) FROM pg_catalog.pg_attribute
            WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> expected_columns
           OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint
               WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM expected_pk THEN
            RAISE EXCEPTION 'YMES.% column count or source primary key differs', object_name;
        END IF;
        IF has_table_privilege('ymes_app',relation_oid,'SELECT')
           OR has_table_privilege('ymes_app',relation_oid,'INSERT')
           OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
           OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
            RAISE EXCEPTION 'YMES.% ymes_app ACL changed after the WP601 access audit', object_name;
        END IF;
    END LOOP;

    IF NOT has_table_privilege('ymes_app','"YMES".tblwipmolinepackrelation','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackrelation','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackrelation','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackrelation','DELETE') THEN
        RAISE EXCEPTION 'Existing Relation SELECT-only grant differs from the audited baseline';
    END IF;
END
$guard$;

GRANT SELECT ON TABLE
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
TO ymes_app;

DO $verify$
DECLARE
    object_name text;
    relation_oid oid;
BEGIN
    FOREACH object_name IN ARRAY ARRAY[
        'tblwipmolinepackl1','tblwipmolinepackl2','tblwipmolinepackl3',
        'tblwipmolinepackl4','tblwipmolinepackl5','tblwipmolinepackl6',
        'tblwipmolinepackl1detail','tblwipmolinepackl2detail','tblwipmolinepackl3detail',
        'tblwipmolinepackl4detail','tblwipmolinepackl5detail','tblwipmolinepackl6detail'
    ] LOOP
        relation_oid := to_regclass(format('%I.%I','YMES',object_name));
        IF NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
           OR has_table_privilege('ymes_app',relation_oid,'INSERT')
           OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
           OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
            RAISE EXCEPTION '0133 did not establish SELECT-only access on YMES.%',object_name;
        END IF;
    END LOOP;
END
$verify$;

COMMIT;
