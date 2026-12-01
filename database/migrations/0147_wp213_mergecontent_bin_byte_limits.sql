-- WP213: preserve Oracle VARCHAR2(55 BYTE) bounds for both LotSerial columns.
-- Oracle MESTEST AL32UTF8 source: database/reference/mestest_wip_wp213_metadata.txt.
-- No data changes or grants. Any target or existing-structure mismatch fails closed.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP213:0147', 0));
DO $guard$
BEGIN
 IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
    OR current_setting('port') <> '5432'
    OR current_setting('data_directory') <> '/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system()) <> 7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding') <> 'UTF8'
    OR current_setting('transaction_read_only') <> 'off'
    OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='ymes_app') THEN
   RAISE EXCEPTION '0147 wrong database, cluster, user, encoding, version, or schema';
 END IF;
 IF (SELECT count(*) FROM pg_class WHERE lower(relname)='tblwipmergecontent_bin') <> 1
    OR to_regclass('"YMES".tblwipmergecontent_bin') IS NULL THEN
   RAISE EXCEPTION '0147 expected exactly one target relation in YMES';
 END IF;
END $guard$;

-- Serialize validation and constraint installation with concurrent writers.
LOCK TABLE "YMES".tblwipmergecontent_bin IN ACCESS EXCLUSIVE MODE;
DO $baseline$
DECLARE r oid := to_regclass('"YMES".tblwipmergecontent_bin');
BEGIN
 IF r IS NULL
    OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relispartition OR relrowsecurity OR relforcerowsecurity OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
    OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['fromlotserial','frombin1','frombin2','frombin3','frombin4','frombin5','frombin6','frombin7','frombin8','tobin1','tobin2','tobin3','tobin4','tobin5','tobin6','tobin7','tobin8','frompassqty','fromfailqty','topassqty','tofailqty','tolotserial']::text[]
    OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attnotnull) <> 22
    OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum IN (1,22) AND format_type(atttypid,atttypmod)='character varying(55)') <> 2
    OR (SELECT count(*) FROM pg_attribute a JOIN pg_attrdef d ON d.adrelid=a.attrelid AND d.adnum=a.attnum WHERE a.attrelid=r AND a.attnum BETWEEN 2 AND 21 AND format_type(a.atttypid,a.atttypmod)='numeric(6,0)' AND pg_get_expr(d.adbin,d.adrelid)='0') <> 20
    OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d WHERE d.adrelid=r AND d.adnum=22) IS DISTINCT FROM '''N/A''::character varying'
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r) <> 21
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (fromlotserial)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
    OR NOT EXISTS (SELECT 1 FROM pg_index WHERE indrelid=r AND indisprimary AND indisvalid AND indisready)
    OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
    OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
   RAISE EXCEPTION '0147 unexpected table structure, ownership or privileges';
 END IF;
 IF EXISTS (SELECT 1 FROM "YMES".tblwipmergecontent_bin WHERE octet_length(fromlotserial)>55 OR octet_length(tolotserial)>55) THEN
   RAISE EXCEPTION '0147 existing rows exceed 55 bytes; no changes applied';
 END IF;
END $baseline$;

ALTER TABLE "YMES".tblwipmergecontent_bin
 ADD CONSTRAINT ck_wp213_fromlotserial_55_bytes CHECK (octet_length(fromlotserial) <= 55),
 ADD CONSTRAINT ck_wp213_tolotserial_55_bytes CHECK (octet_length(tolotserial) <= 55);

DO $verify$
DECLARE r oid := to_regclass('"YMES".tblwipmergecontent_bin');
BEGIN
 IF (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 3
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND conname='ck_wp213_fromlotserial_55_bytes' AND contype='c' AND convalidated) IS DISTINCT FROM 'CHECK ((octet_length((fromlotserial)::text) <= 55))'
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND conname='ck_wp213_tolotserial_55_bytes' AND contype='c' AND convalidated) IS DISTINCT FROM 'CHECK ((octet_length((tolotserial)::text) <= 55))' THEN
   RAISE EXCEPTION '0147 byte-limit verification failed';
 END IF;
END $verify$;
COMMIT;
