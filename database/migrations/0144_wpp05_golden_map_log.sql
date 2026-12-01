-- WPP05: create the missing Golden MAP Log source table only; no app grants or business rows.
-- Source: database/reference/mestest_wip_wpp05_golden_map_log_{source_ddl,metadata,create}.sql/txt.
-- Oracle VARCHAR2 BYTE caps require UTF8 and six octet_length checks.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WPP05:0144',0));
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
        RAISE EXCEPTION '0144 wrong database, cluster, user, encoding, version, or schema';
    END IF;
END $guard$;
DO $objects$
BEGIN
 IF EXISTS (SELECT 1 FROM pg_class WHERE lower(relname)='tbl_pwipgoldenmapfilelog') THEN
   RAISE EXCEPTION '0144 found existing same-name relation; refusing create';
 END IF;
END $objects$;

CREATE TABLE "YMES".tbl_pwipgoldenmapfilelog (
    productno varchar(50) NOT NULL,
    productversion varchar(5) NOT NULL,
    orgfilename varchar(200) NOT NULL,
    filename varchar(200) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_productno_bytes CHECK (octet_length(productno) <= 50),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_productversion_bytes CHECK (octet_length(productversion) <= 5),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_orgfilename_bytes CHECK (octet_length(orgfilename) <= 200),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_filename_bytes CHECK (octet_length(filename) <= 200),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_filepath_bytes CHECK (octet_length(filepath) <= 500),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_uploaduserno_bytes CHECK (octet_length(uploaduserno) <= 10),
    CONSTRAINT pk_tbl_pwipgoldenmapfilelog PRIMARY KEY (productno, productversion, uploaddate)
);
COMMENT ON TABLE "YMES".tbl_pwipgoldenmapfilelog IS 'MES Oracle source: MESTEST.TBL_PWIPGOLDENMAPFILELOG (WPP05, migration 0144)';

CREATE OR REPLACE FUNCTION pg_temp.verify_wpp05_log_0144(require_empty boolean) RETURNS void LANGUAGE plpgsql AS $verify$
DECLARE r oid := to_regclass('"YMES".tbl_pwipgoldenmapfilelog'); actual_names text[]; actual_types text[]; actual_required boolean[]; has_rows boolean;
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0144 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum), array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum), array_agg(a.attnotnull ORDER BY a.attnum)
   INTO actual_names,actual_types,actual_required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF actual_names IS DISTINCT FROM ARRAY['productno','productversion','orgfilename','filename','filelength','filepath','uploaduserno','uploaddate']::text[]
    OR actual_types IS DISTINCT FROM ARRAY['character varying(50)','character varying(5)','character varying(200)','character varying(200)','numeric(10,0)','character varying(500)','character varying(10)','timestamp without time zone']::text[]
    OR actual_required IS DISTINCT FROM ARRAY[true,true,true,true,true,true,true,true]::boolean[]
    OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_PWIPGOLDENMAPFILELOG (WPP05, migration 0144)'
    OR (SELECT relkind FROM pg_class WHERE oid=r) <> 'r'
    OR (SELECT relpersistence FROM pg_class WHERE oid=r) <> 'p'
    OR (SELECT relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r) <> (SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 7
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (productno, productversion, uploaddate)'
    OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_tbl_pwipgoldenmapfilelog_filename_bytes','ck_tbl_pwipgoldenmapfilelog_filepath_bytes','ck_tbl_pwipgoldenmapfilelog_orgfilename_bytes','ck_tbl_pwipgoldenmapfilelog_productno_bytes','ck_tbl_pwipgoldenmapfilelog_productversion_bytes','ck_tbl_pwipgoldenmapfilelog_uploaduserno_bytes']::text[]
    OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((filename)::text) <= 200))','CHECK ((octet_length((filepath)::text) <= 500))','CHECK ((octet_length((orgfilename)::text) <= 200))','CHECK ((octet_length((productno)::text) <= 50))','CHECK ((octet_length((productversion)::text) <= 5))','CHECK ((octet_length((uploaduserno)::text) <= 10))']::text[]
    OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
    OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_pwipgoldenmapfilelog')
    OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
    OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
    OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
    OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
   RAISE EXCEPTION '0144 table structure, ownership or privileges differ';
 END IF;
 IF require_empty THEN
    EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_pwipgoldenmapfilelog LIMIT 1)' INTO has_rows;
    IF has_rows THEN RAISE EXCEPTION '0144 table nonempty'; END IF;
 END IF;
END $verify$;
SELECT pg_temp.verify_wpp05_log_0144(true);
COMMIT;
