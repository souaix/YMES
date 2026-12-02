-- TBLEMSEQPACCSTATE: Oracle source DDL and PostgreSQL CREATE-only reference in
-- database/reference/mestest_accessory_basis_{source_ddl,create}.sql.
-- Source varchar BYTE/CHAR and charset, full constraint/index/trigger inventory remain unverified.
-- Oracle DATE has second precision; PostgreSQL timestamp may retain subseconds.
-- No application grants, business rows, DROP, or unrelated objects.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:EMS-EQP-ACC-STATE:0167',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0167 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblemseqpaccstate','pktblemseqpaccstate','itblemseqpaccstate01'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblemseqpaccstate','pktblemseqpaccstate','itblemseqpaccstate01')) THEN
  RAISE EXCEPTION '0167 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblemseqpaccstate (
 equipmenttype varchar(50) NOT NULL, equipmentno varchar(50) NOT NULL,
 accessorytype varchar(50) NOT NULL, accessoryno varchar(50) NOT NULL,
 userno varchar(10), starttime timestamp without time zone,
 accessoryversion varchar(3) NOT NULL, accapplyserialno varchar(20),
 CONSTRAINT pk_tblemseqpaccstate PRIMARY KEY (accessoryno)
);
CREATE INDEX i_tblemseqpaccstate_01 ON "YMES".tblemseqpaccstate (equipmentno);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblemseqpaccstate'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0167 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['equipmenttype','equipmentno','accessorytype','accessoryno','userno','starttime','accessoryversion','accapplyserialno']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(50)','character varying(50)','character varying(50)','character varying(10)','timestamp without time zone','character varying(3)','character varying(20)']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,true,true,false,false,true,false]::boolean[]
    OR EXISTS (SELECT FROM pg_attrdef WHERE adrelid=r)
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (accessoryno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>2
    OR NOT EXISTS (SELECT FROM pg_index i JOIN pg_class x ON x.oid=i.indexrelid JOIN pg_namespace n ON n.oid=x.relnamespace JOIN pg_am am ON am.oid=x.relam
       WHERE i.indrelid=r AND n.nspname='YMES' AND x.relname='i_tblemseqpaccstate_01' AND am.amname='btree'
         AND NOT i.indisunique AND i.indisvalid AND i.indisready AND i.indnkeyatts=1 AND i.indnatts=1
         AND i.indpred IS NULL AND i.indexprs IS NULL AND pg_get_indexdef(i.indexrelid,1,true)='equipmentno')
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0167 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
