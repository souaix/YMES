-- SSB03: TBLSYSMOCHOOSEWAFERTABLE based on repo Oracle source DDL and PG reference.
-- Oracle trigger/full index inventory and deployed-version parity remain unverified.
-- Source VARCHAR2 BYTE and charset do not imply identical PostgreSQL character limits.
-- No application grants, seed rows, DROP, or unrelated objects.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:SSB03-CHOOSE-WAFER:0164',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0164 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblsysmochoosewafertable','pktblsysmochoosewafertable'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblsysmochoosewafertable','pktblsysmochoosewafertable')) THEN
  RAISE EXCEPTION '0164 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblsysmochoosewafertable (
 functionno varchar(50) NOT NULL, assinginventoryno varchar(4000) NOT NULL,
 assingvendorno varchar(4000), assingtablename varchar(4000), psno varchar(50) NOT NULL,
 mustchoosewafer numeric(1,0) NOT NULL, moclass varchar(20) NOT NULL, description varchar(255),
 creator varchar(10) NOT NULL, createdate timestamp(0) without time zone NOT NULL,
 mustsamecassette numeric(1,0), usedoubleunit varchar(1), datastamp numeric(11,0),
 reviser varchar(10), revisedate timestamp(0) without time zone,
 CONSTRAINT pk_tblsysmochoosewafertable PRIMARY KEY(functionno)
);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblsysmochoosewafertable'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0164 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['functionno','assinginventoryno','assingvendorno','assingtablename','psno','mustchoosewafer','moclass','description','creator','createdate','mustsamecassette','usedoubleunit','datastamp','reviser','revisedate']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(4000)','character varying(4000)','character varying(4000)','character varying(50)','numeric(1,0)','character varying(20)','character varying(255)','character varying(10)','timestamp(0) without time zone','numeric(1,0)','character varying(1)','numeric(11,0)','character varying(10)','timestamp(0) without time zone']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,false,false,true,true,true,false,true,true,false,false,false,false,false]::boolean[]
    OR EXISTS (SELECT FROM pg_attrdef WHERE adrelid=r)
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (functionno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0164 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
