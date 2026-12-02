-- SS305: only the receive-value table in mestest_wip_wp101_{source_ddl,create}.sql.
-- Oracle BYTE/CHAR, character set, empty-string and collation semantics need
-- further verification; PG varchar counts characters. No grants or data changes.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:SS305:0151',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0151 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','')='tblwiplotpropertyrecive')
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','')='tblwiplotpropertyrecive') THEN
  RAISE EXCEPTION '0151 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblwiplotproperty_recive (
 baselotno varchar(50) NOT NULL,
 propertyno varchar(20) NOT NULL,
 propertyvalue varchar(255),
 CONSTRAINT pk_tblwiplotproperty_recive PRIMARY KEY (baselotno,propertyno)
);
COMMENT ON TABLE "YMES".tblwiplotproperty_recive IS 'MES Oracle source: MESTEST.TBLWIPLOTPROPERTY_RECIVE';
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblwiplotproperty_recive'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0151 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['baselotno','propertyno','propertyvalue']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(20)','character varying(255)']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,false]::boolean[]
    OR EXISTS (SELECT FROM pg_attrdef WHERE adrelid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLWIPLOTPROPERTY_RECIVE'
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (baselotno, propertyno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0151 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
