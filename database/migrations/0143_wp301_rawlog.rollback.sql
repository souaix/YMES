-- Production rollback is fail-closed; reviewed rollback requires current live-state assessment.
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
    -- Review live data/dependencies and prepare a separately reviewed rollback.
    RAISE EXCEPTION '0143 automatic rollback disabled; manual review required';
END $guard$;

LOCK TABLE "YMES".tblinvwipinventory_rawlog IN ACCESS EXCLUSIVE MODE;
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
DROP TABLE "YMES".tblinvwipinventory_rawlog RESTRICT;
COMMIT;
