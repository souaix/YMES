-- Drop only the unchanged, empty source table created by 0138; never cascade.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP213:0138', 0));
DO $guard$
DECLARE r oid := to_regclass('"YMES".tblwipmergecontent_bin');
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('port') <> '5432'
       OR current_setting('data_directory') <> '/var/lib/postgresql/14/main'
       OR (SELECT system_identifier FROM pg_control_system()) <> 7483802566828922547
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' OR r IS NULL THEN
        RAISE EXCEPTION '0138 rollback wrong database, cluster, user, version, or missing table';
    END IF;
    LOCK TABLE "YMES".tblwipmergecontent_bin IN ACCESS EXCLUSIVE MODE;
    IF obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLWIPMERGECONTENT_BIN (WP213, migration 0138)'
       OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) <> 22
       OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attnotnull) <> 22
       OR (SELECT count(*) FROM pg_attribute a JOIN pg_attrdef d ON d.adrelid=a.attrelid AND d.adnum=a.attnum WHERE a.attrelid=r AND a.attnum BETWEEN 2 AND 21 AND format_type(a.atttypid,a.atttypmod)='numeric(6,0)' AND pg_get_expr(d.adbin,d.adrelid)='0') <> 20
       OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['fromlotserial','frombin1','frombin2','frombin3','frombin4','frombin5','frombin6','frombin7','frombin8','tobin1','tobin2','tobin3','tobin4','tobin5','tobin6','tobin7','tobin8','frompassqty','fromfailqty','topassqty','tofailqty','tolotserial']::text[]
       OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum IN (1,22) AND format_type(atttypid,atttypmod)='character varying(55)') <> 2
       OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d WHERE d.adrelid=r AND d.adnum=22) IS DISTINCT FROM '''N/A''::character varying'
       OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (fromlotserial)'
       OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 1
       OR EXISTS (SELECT 1 FROM "YMES".tblwipmergecontent_bin LIMIT 1)
       OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
       OR (SELECT relowner FROM pg_class WHERE oid=r) <> (SELECT oid FROM pg_roles WHERE rolname='postgres')
       OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
       OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
        RAISE EXCEPTION '0138 table is changed, nonempty, or granted; refusing rollback';
    END IF;
END $guard$;
DROP TABLE "YMES".tblwipmergecontent_bin RESTRICT;
DO $verify$
BEGIN
    IF to_regclass('"YMES".tblwipmergecontent_bin') IS NOT NULL THEN
        RAISE EXCEPTION '0138 rollback did not remove the table';
    END IF;
END $verify$;
COMMIT;
