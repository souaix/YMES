-- SS304: only the two value tables in mestest_oe_work_order_source_ddl.sql
-- and mestest_oe_work_order_create.sql. No grants, data, or basis changes.
-- Oracle BYTE/CHAR, charset, empty-string, DATE and comparison semantics are
-- not fully established; PostgreSQL varchar counts characters. Verify before use.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:SS304:0150',0));
DO $guard$
BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0150 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tbloemoproperty','tbloemopropertyrecive'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tbloemoproperty','tbloemopropertyrecive')) THEN
  RAISE EXCEPTION '0150 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tbloemoproperty (
 mono varchar(50) NOT NULL,
 propertyno varchar(20) NOT NULL,
 propertyvalue varchar(255),
 lotserial varchar(55),
 CONSTRAINT pk_tbloemoproperty PRIMARY KEY (mono,propertyno)
);
CREATE TABLE "YMES".tbloemoproperty_recive (
 mono varchar(50) NOT NULL,
 propertyno varchar(20) NOT NULL,
 propertyvalue varchar(255),
 creator varchar(10),
 createdate timestamp,
 reviser varchar(10),
 revisedate timestamp,
 datastamp numeric(11,0) DEFAULT 0,
 CONSTRAINT pk_tbloemoproperty_recive PRIMARY KEY (mono,propertyno)
);
DO $verify$
DECLARE r oid; names text[]; types text[]; required boolean[];
BEGIN
 FOREACH r IN ARRAY ARRAY[to_regclass('"YMES".tbloemoproperty')::oid,to_regclass('"YMES".tbloemoproperty_recive')::oid] LOOP
  IF r IS NULL THEN RAISE EXCEPTION '0150 table missing'; END IF;
  SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
  INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
  IF (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
     OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
     OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
     OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (mono, propertyno)'
     OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
     OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
     OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
     OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
     OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
     OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
   RAISE EXCEPTION '0150 table kind, ownership, constraints, indexes or ACL differ';
  END IF;
  IF r=to_regclass('"YMES".tbloemoproperty') THEN
   IF names IS DISTINCT FROM ARRAY['mono','propertyno','propertyvalue','lotserial']::text[]
      OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(20)','character varying(255)','character varying(55)']::text[]
      OR required IS DISTINCT FROM ARRAY[true,true,false,false]::boolean[]
      OR EXISTS (SELECT FROM pg_attrdef WHERE adrelid=r) THEN RAISE EXCEPTION '0150 property shape differs'; END IF;
  ELSE
   IF names IS DISTINCT FROM ARRAY['mono','propertyno','propertyvalue','creator','createdate','reviser','revisedate','datastamp']::text[]
      OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(20)','character varying(255)','character varying(10)','timestamp without time zone','character varying(10)','timestamp without time zone','numeric(11,0)']::text[]
      OR required IS DISTINCT FROM ARRAY[true,true,false,false,false,false,false,false]::boolean[]
      OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>1
      OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname='datastamp') IS DISTINCT FROM '0' THEN RAISE EXCEPTION '0150 receive shape differs'; END IF;
  END IF;
 END LOOP;
END $verify$;
COMMIT;
