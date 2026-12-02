-- SS308: only TBLWIPTEMP_SAMPLEBIN; WP201 source CREATE and PG CREATE-only.
-- Source reports one nonunique index but does not identify name or columns;
-- this candidate deliberately creates no guessed index. BYTE/CHAR and source
-- charset still need verification. No app grant or changes to other tables.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:SS308:0152',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0152 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','')='tblwiptempsamplebin')
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','')='tblwiptempsamplebin') THEN
  RAISE EXCEPTION '0152 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblwiptemp_samplebin (
 lotno varchar(50),
 lotserial varchar(55),
 bin1 numeric(6,0) DEFAULT 0,
 bin2 numeric(6,0) DEFAULT 0,
 bin3 numeric(6,0) DEFAULT 0,
 bin4 numeric(6,0) DEFAULT 0,
 bin5 numeric(6,0) DEFAULT 0,
 bin6 numeric(6,0) DEFAULT 0,
 bin7 numeric(6,0) DEFAULT 0,
 bin8 numeric(6,0) DEFAULT 0,
 opno varchar(20),
 nodeid varchar(50),
 loggroupserial varchar(50)
);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblwiptemp_samplebin'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0152 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['lotno','lotserial','bin1','bin2','bin3','bin4','bin5','bin6','bin7','bin8','opno','nodeid','loggroupserial']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(55)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','character varying(20)','character varying(50)','character varying(50)']::text[]
    OR required IS DISTINCT FROM ARRAY[false,false,false,false,false,false,false,false,false,false,false,false,false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>8
    OR EXISTS (SELECT FROM pg_attribute a LEFT JOIN pg_attrdef d ON d.adrelid=a.attrelid AND d.adnum=a.attnum
               WHERE a.attrelid=r AND a.attname IN ('bin1','bin2','bin3','bin4','bin5','bin6','bin7','bin8') AND pg_get_expr(d.adbin,d.adrelid) IS DISTINCT FROM '0')
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR EXISTS (SELECT FROM pg_constraint WHERE conrelid=r)
    OR EXISTS (SELECT FROM pg_index WHERE indrelid=r)
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0152 table structure, defaults, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
