-- PD102: TBLPRDOPRULE and TBLPRDOPEQPRECIPE source reconstructed from Oracle dictionary; GET_DDL disconnected.
-- Source trigger inventories are unverified. No PK/unique on TBLPRDOPEQPRECIPE.
-- Oracle VARCHAR2 BYTE/CHAR semantics and source charset are not confirmed;
-- PostgreSQL varchar lengths do not establish byte-equivalent enforcement.
-- No application grants, data, or other objects are changed.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:PD102-RULE-RECIPE:0159',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0159 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblprdoprule','pktblprdoprule','tblprdopeqprecipe','itblprdopeqprecipe01'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblprdoprule','pktblprdoprule','tblprdopeqprecipe','itblprdopeqprecipe01')) THEN
  RAISE EXCEPTION '0159 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblprdoprule (
 serialno varchar(50) NOT NULL, ruletype numeric(1,0) NOT NULL, ruleno varchar(20) NOT NULL,
 rulesequence numeric(2,0), rulephase numeric(2,0), rulescript varchar(3000),
 ruleclass numeric(1,0) NOT NULL, rulemode numeric(1,0), rulemodeqty numeric(2,0),
 CONSTRAINT pk_tblprdoprule PRIMARY KEY (serialno,ruleno)
);
CREATE TABLE "YMES".tblprdopeqprecipe (
 serialno varchar(50) NOT NULL, equipmentno varchar(50) NOT NULL, recipegroup varchar(50)
);
CREATE INDEX i_tblprdopeqprecipe_01 ON "YMES".tblprdopeqprecipe(serialno,equipmentno,recipegroup);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblprdoprule'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0159 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['serialno','ruletype','ruleno','rulesequence','rulephase','rulescript','ruleclass','rulemode','rulemodeqty']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','numeric(1,0)','character varying(20)','numeric(2,0)','numeric(2,0)','character varying(3000)','numeric(1,0)','numeric(1,0)','numeric(2,0)']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,true,false,false,false,true,false,false]::boolean[]
    OR EXISTS (SELECT FROM pg_attrdef WHERE adrelid=r)
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (serialno, ruleno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0159 table structure, ownership or privileges differ';
 END IF;
END $verify$;
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblprdopeqprecipe'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0159 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['serialno','equipmentno','recipegroup']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(50)','character varying(50)']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,false]::boolean[]
    OR EXISTS (SELECT FROM pg_attrdef WHERE adrelid=r)
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>0
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR NOT EXISTS (SELECT FROM pg_index i JOIN pg_class x ON x.oid=i.indexrelid JOIN pg_namespace n ON n.oid=x.relnamespace
       JOIN pg_am am ON am.oid=x.relam WHERE i.indrelid=r AND n.nspname='YMES' AND x.relname='i_tblprdopeqprecipe_01'
       AND am.amname='btree' AND NOT i.indisunique AND i.indisvalid AND i.indisready AND i.indnkeyatts=3 AND i.indnatts=3
       AND i.indpred IS NULL AND i.indexprs IS NULL AND pg_get_indexdef(i.indexrelid,1,true)='serialno'
       AND pg_get_indexdef(i.indexrelid,2,true)='equipmentno' AND pg_get_indexdef(i.indexrelid,3,true)='recipegroup')
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0159 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
