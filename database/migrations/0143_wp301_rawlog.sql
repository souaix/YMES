-- WP301: create missing RawLog source table only; no app grants or business rows.
-- Source: database/reference/mestest_wip_wp301_rawlog_{source_ddl,metadata,create}.sql/txt.
-- Oracle VARCHAR2 BYTE caps require UTF8 and eight octet_length checks.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP301:0143',0));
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
        RAISE EXCEPTION '0143 wrong database, cluster, user, encoding, version, or schema';
    END IF;
END $guard$;
DO $objects$
BEGIN
 IF EXISTS (SELECT 1 FROM pg_class WHERE lower(relname)='tblinvwipinventory_rawlog') THEN
   RAISE EXCEPTION '0143 found existing same-name relation; refusing create';
 END IF;
END $objects$;

CREATE TABLE "YMES".tblinvwipinventory_rawlog (
    inventoryno varchar(20) NOT NULL,
    materialno varchar(50) NOT NULL,
    materiallotno varchar(500) NOT NULL,
    unitno varchar(30) NOT NULL,
    qty numeric(16,8) NOT NULL,
    materialtype varchar(50) NOT NULL,
    eventtime timestamp without time zone NOT NULL,
    inputdate timestamp without time zone,
    expiredate timestamp without time zone,
    opendate timestamp without time zone,
    frommateriallotno varchar(50),
    acclimationdate timestamp without time zone,
    manufacturedate timestamp without time zone,
    gracedate timestamp without time zone,
    frozendate timestamp without time zone,
    executor varchar(10),
    gumtypestatus numeric(1,0),
    acctimes numeric(2,0),
    frozentimes numeric(2,0),
    vendorno varchar(50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_inventoryno_bytes CHECK (octet_length(inventoryno) <= 20),
    CONSTRAINT ck_tblinvwipinventory_rawlog_materialno_bytes CHECK (octet_length(materialno) <= 50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_materiallotno_bytes CHECK (octet_length(materiallotno) <= 500),
    CONSTRAINT ck_tblinvwipinventory_rawlog_unitno_bytes CHECK (octet_length(unitno) <= 30),
    CONSTRAINT ck_tblinvwipinventory_rawlog_materialtype_bytes CHECK (octet_length(materialtype) <= 50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_fromlotno_bytes CHECK (frommateriallotno IS NULL OR octet_length(frommateriallotno) <= 50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_executor_bytes CHECK (executor IS NULL OR octet_length(executor) <= 10),
    CONSTRAINT ck_tblinvwipinventory_rawlog_vendorno_bytes CHECK (vendorno IS NULL OR octet_length(vendorno) <= 50),
    CONSTRAINT pk_tblinvwipinventory_rawlog PRIMARY KEY (inventoryno, materialno, materiallotno, eventtime)
);
COMMENT ON TABLE "YMES".tblinvwipinventory_rawlog IS 'MES Oracle source: MESTEST.TBLINVWIPINVENTORY_RAWLOG (WP301, migration 0143)';

CREATE OR REPLACE FUNCTION pg_temp.verify_wp301_rawlog_0143(require_empty boolean) RETURNS void LANGUAGE plpgsql AS $verify$
DECLARE r oid := to_regclass('"YMES".tblinvwipinventory_rawlog'); actual_names text[]; actual_types text[]; actual_required boolean[]; has_rows boolean;
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0143 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum), array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum), array_agg(a.attnotnull ORDER BY a.attnum)
   INTO actual_names,actual_types,actual_required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF actual_names IS DISTINCT FROM ARRAY['inventoryno','materialno','materiallotno','unitno','qty','materialtype','eventtime','inputdate','expiredate','opendate','frommateriallotno','acclimationdate','manufacturedate','gracedate','frozendate','executor','gumtypestatus','acctimes','frozentimes','vendorno']::text[]
    OR actual_types IS DISTINCT FROM ARRAY['character varying(20)','character varying(50)','character varying(500)','character varying(30)','numeric(16,8)','character varying(50)','timestamp without time zone','timestamp without time zone','timestamp without time zone','timestamp without time zone','character varying(50)','timestamp without time zone','timestamp without time zone','timestamp without time zone','timestamp without time zone','character varying(10)','numeric(1,0)','numeric(2,0)','numeric(2,0)','character varying(50)']::text[]
    OR actual_required IS DISTINCT FROM ARRAY[true,true,true,true,true,true,true,false,false,false,false,false,false,false,false,false,false,false,false,false]::boolean[]
    OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLINVWIPINVENTORY_RAWLOG (WP301, migration 0143)'
    OR (SELECT relkind FROM pg_class WHERE oid=r) <> 'r'
    OR (SELECT relpersistence FROM pg_class WHERE oid=r) <> 'p'
    OR (SELECT relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r) <> (SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 9
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (inventoryno, materialno, materiallotno, eventtime)'
    OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_tblinvwipinventory_rawlog_executor_bytes','ck_tblinvwipinventory_rawlog_fromlotno_bytes','ck_tblinvwipinventory_rawlog_inventoryno_bytes','ck_tblinvwipinventory_rawlog_materiallotno_bytes','ck_tblinvwipinventory_rawlog_materialno_bytes','ck_tblinvwipinventory_rawlog_materialtype_bytes','ck_tblinvwipinventory_rawlog_unitno_bytes','ck_tblinvwipinventory_rawlog_vendorno_bytes']::text[]
    OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
    OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK (((executor IS NULL) OR (octet_length((executor)::text) <= 10)))','CHECK (((frommateriallotno IS NULL) OR (octet_length((frommateriallotno)::text) <= 50)))','CHECK ((octet_length((inventoryno)::text) <= 20))','CHECK ((octet_length((materiallotno)::text) <= 500))','CHECK ((octet_length((materialno)::text) <= 50))','CHECK ((octet_length((materialtype)::text) <= 50))','CHECK ((octet_length((unitno)::text) <= 30))','CHECK (((vendorno IS NULL) OR (octet_length((vendorno)::text) <= 50)))']::text[]
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
    OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tblinvwipinventory_rawlog')
    OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
    OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
    OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
    OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
   RAISE EXCEPTION '0143 table structure, ownership or privileges differ';
 END IF;
 IF require_empty THEN
    EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tblinvwipinventory_rawlog LIMIT 1)' INTO has_rows;
    IF has_rows THEN RAISE EXCEPTION '0143 table nonempty'; END IF;
 END IF;
END $verify$;
SELECT pg_temp.verify_wp301_rawlog_0143(true);
COMMIT;
