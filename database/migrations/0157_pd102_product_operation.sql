-- PD102: TBLPRDOP source reconstructed from Oracle dictionary; GET_DDL disconnected.
-- Oracle VARCHAR2 BYTE/CHAR semantics and source charset are not confirmed;
-- PostgreSQL varchar lengths do not establish byte-equivalent enforcement.
-- No application grants, data, or other objects are changed.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:PD102-PRDOP:0157',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0157 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblprdop','pktblprdop','itblprdop01'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblprdop','pktblprdop','itblprdop01')) THEN
  RAISE EXCEPTION '0157 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblprdop (
 serialno varchar(50) NOT NULL, productno varchar(50) NOT NULL,
 productversion varchar(5) NOT NULL, opno varchar(20) NOT NULL,
 nodeid varchar(50), opscript varchar(3000), psno varchar(50) NOT NULL,
 oporder numeric(6,0) NOT NULL, CONSTRAINT pk_tblprdop PRIMARY KEY (serialno)
);
CREATE INDEX i_tblprdop_01 ON "YMES".tblprdop (productno,productversion,opno);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblprdop'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0157 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['serialno','productno','productversion','opno','nodeid','opscript','psno','oporder']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(50)','character varying(5)','character varying(20)','character varying(50)','character varying(3000)','character varying(50)','numeric(6,0)']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,true,true,false,false,true,true]::boolean[]
    OR EXISTS (SELECT FROM pg_attrdef WHERE adrelid=r)
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (serialno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>2
    OR NOT EXISTS (SELECT FROM pg_index i JOIN pg_class x ON x.oid=i.indexrelid JOIN pg_namespace n ON n.oid=x.relnamespace
       JOIN pg_am am ON am.oid=x.relam WHERE i.indrelid=r AND n.nspname='YMES' AND x.relname='i_tblprdop_01'
       AND am.amname='btree' AND NOT i.indisunique AND i.indisvalid AND i.indisready AND i.indnkeyatts=3 AND i.indnatts=3
       AND i.indpred IS NULL AND i.indexprs IS NULL AND pg_get_indexdef(i.indexrelid,1,true)='productno'
       AND pg_get_indexdef(i.indexrelid,2,true)='productversion' AND pg_get_indexdef(i.indexrelid,3,true)='opno')
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0157 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
