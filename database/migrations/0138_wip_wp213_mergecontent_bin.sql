-- WP213: create the missing empty source-structure table only. No app grants or data.
-- Source: database/reference/mestest_wip_wp213_source_ddl.sql and metadata.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP213:0138', 0));
DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('port') <> '5432'
       OR current_setting('data_directory') <> '/var/lib/postgresql/14/main'
       OR (SELECT system_identifier FROM pg_control_system()) <> 7483802566828922547
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off'
       OR to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='ymes_app') THEN
        RAISE EXCEPTION '0138 wrong database, cluster, user, version, or schema';
    END IF;
    IF EXISTS (SELECT 1 FROM pg_class WHERE lower(relname)='tblwipmergecontent_bin') THEN
        RAISE EXCEPTION 'An object named tblwipmergecontent_bin already exists; refusing create';
    END IF;
END $guard$;

CREATE TABLE "YMES".tblwipmergecontent_bin (
    fromlotserial varchar(55) NOT NULL,
    frombin1 numeric(6,0) NOT NULL DEFAULT 0,
    frombin2 numeric(6,0) NOT NULL DEFAULT 0,
    frombin3 numeric(6,0) NOT NULL DEFAULT 0,
    frombin4 numeric(6,0) NOT NULL DEFAULT 0,
    frombin5 numeric(6,0) NOT NULL DEFAULT 0,
    frombin6 numeric(6,0) NOT NULL DEFAULT 0,
    frombin7 numeric(6,0) NOT NULL DEFAULT 0,
    frombin8 numeric(6,0) NOT NULL DEFAULT 0,
    tobin1 numeric(6,0) NOT NULL DEFAULT 0,
    tobin2 numeric(6,0) NOT NULL DEFAULT 0,
    tobin3 numeric(6,0) NOT NULL DEFAULT 0,
    tobin4 numeric(6,0) NOT NULL DEFAULT 0,
    tobin5 numeric(6,0) NOT NULL DEFAULT 0,
    tobin6 numeric(6,0) NOT NULL DEFAULT 0,
    tobin7 numeric(6,0) NOT NULL DEFAULT 0,
    tobin8 numeric(6,0) NOT NULL DEFAULT 0,
    frompassqty numeric(6,0) NOT NULL DEFAULT 0,
    fromfailqty numeric(6,0) NOT NULL DEFAULT 0,
    topassqty numeric(6,0) NOT NULL DEFAULT 0,
    tofailqty numeric(6,0) NOT NULL DEFAULT 0,
    tolotserial varchar(55) NOT NULL DEFAULT 'N/A',
    CONSTRAINT pk_tblwipmergecontent_bin PRIMARY KEY (fromlotserial)
);
COMMENT ON TABLE "YMES".tblwipmergecontent_bin IS 'MES Oracle source: MESTEST.TBLWIPMERGECONTENT_BIN (WP213, migration 0138)';

DO $verify$
DECLARE r oid := to_regclass('"YMES".tblwipmergecontent_bin');
BEGIN
    IF r IS NULL
       OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) <> 22
       OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attnotnull) <> 22
       OR (SELECT count(*) FROM pg_attribute a JOIN pg_attrdef d ON d.adrelid=a.attrelid AND d.adnum=a.attnum WHERE a.attrelid=r AND a.attnum BETWEEN 2 AND 21 AND format_type(a.atttypid,a.atttypmod)='numeric(6,0)' AND pg_get_expr(d.adbin,d.adrelid)='0') <> 20
       OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (fromlotserial)'
       OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 1
       OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
       OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['fromlotserial','frombin1','frombin2','frombin3','frombin4','frombin5','frombin6','frombin7','frombin8','tobin1','tobin2','tobin3','tobin4','tobin5','tobin6','tobin7','tobin8','frompassqty','fromfailqty','topassqty','tofailqty','tolotserial']::text[]
       OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum IN (1,22) AND format_type(atttypid,atttypmod)='character varying(55)') <> 2
       OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d WHERE d.adrelid=r AND d.adnum=22) IS DISTINCT FROM '''N/A''::character varying'
       OR (SELECT relowner FROM pg_class WHERE oid=r) <> (SELECT oid FROM pg_roles WHERE rolname='postgres')
       OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
       OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
        RAISE EXCEPTION '0138 created unexpected schema or grants';
    END IF;
END $verify$;
COMMIT;
