-- SS303 candidate: only the two receiving-order tables in the checked-in
-- PostgreSQL CREATE-only source; this file has NOT been run on production.
-- References: database/reference/mestest_oe_receiving_order_source_ddl.sql
-- and database/reference/mestest_oe_receiving_order_create.sql.
-- Oracle VARCHAR2 BYTE/CHAR semantics and source character set are not fully
-- established. PostgreSQL varchar counts characters, not source bytes; Oracle
-- DATE, empty strings, collation and numeric behavior also differ. This DDL
-- does not establish runtime/API compatibility or source index/trigger parity.
-- Verify the target, source and a recovery plan independently before release.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:SS303:0149', 0));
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
   RAISE EXCEPTION '0149 wrong database, cluster, user, encoding, version or schema';
 END IF;
 -- Include all relation kinds, schemas, case variants and underscore aliases.
 IF EXISTS (SELECT 1 FROM pg_class
            WHERE replace(lower(relname),'_','') IN ('tbloerobasis','tbloeroproperty'))
    OR EXISTS (SELECT 1 FROM pg_type
               WHERE replace(lower(typname),'_','') IN ('tbloerobasis','tbloeroproperty')) THEN
   RAISE EXCEPTION '0149 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;

CREATE TABLE "YMES".tbloerobasis
(
 rono varchar(25) NOT NULL,
 customerno varchar(50) NOT NULL,
 description varchar(255),
 creator varchar(10),
 createdate timestamp,
 issuestate numeric(1,0) NOT NULL,
 lotserial varchar(55),
 rostate numeric(2,0) DEFAULT 0 NOT NULL,
 duedate timestamp,
 reviser varchar(10),
 revisedate timestamp,
 datastamp numeric(11,0) DEFAULT 0,
 CONSTRAINT pk_tbloerobasis PRIMARY KEY (rono)
);

CREATE TABLE "YMES".tbloeroproperty
(
 rono varchar(25) NOT NULL,
 propertyno varchar(20) NOT NULL,
 propertyvalue varchar(255),
 lotserial varchar(55),
 CONSTRAINT pk_tbloeroproperty PRIMARY KEY (rono, propertyno)
);

-- No app grant is made here. Unexpected inherited/default privileges abort.
DO $verify$
DECLARE r oid; n text[]; t text[]; required boolean[];
BEGIN
 FOREACH r IN ARRAY ARRAY[to_regclass('"YMES".tbloerobasis')::oid,
                          to_regclass('"YMES".tbloeroproperty')::oid] LOOP
  IF r IS NULL THEN RAISE EXCEPTION '0149 table missing'; END IF;
  SELECT array_agg(a.attname::text ORDER BY a.attnum),
         array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),
         array_agg(a.attnotnull ORDER BY a.attnum)
    INTO n,t,required FROM pg_attribute a
    WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
  IF (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
     OR (SELECT relowner FROM pg_class WHERE oid=r) <> (SELECT oid FROM pg_roles WHERE rolname='postgres')
     OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 1
     OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
     OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
     OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
     OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
     OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
     OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
    RAISE EXCEPTION '0149 table kind, ownership, constraints, indexes or ACL differ';
  END IF;
  IF r = to_regclass('"YMES".tbloerobasis') THEN
   IF n IS DISTINCT FROM ARRAY['rono','customerno','description','creator','createdate','issuestate','lotserial','rostate','duedate','reviser','revisedate','datastamp']::text[]
      OR t IS DISTINCT FROM ARRAY['character varying(25)','character varying(50)','character varying(255)','character varying(10)','timestamp without time zone','numeric(1,0)','character varying(55)','numeric(2,0)','timestamp without time zone','character varying(10)','timestamp without time zone','numeric(11,0)']::text[]
      OR required IS DISTINCT FROM ARRAY[true,true,false,false,false,true,false,true,false,false,false,false]::boolean[]
      OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (rono)'
      OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r) <> 2
      OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname='rostate') IS DISTINCT FROM '0'
      OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname='datastamp') IS DISTINCT FROM '0' THEN
    RAISE EXCEPTION '0149 basis structure differs';
   END IF;
  ELSE
   IF n IS DISTINCT FROM ARRAY['rono','propertyno','propertyvalue','lotserial']::text[]
      OR t IS DISTINCT FROM ARRAY['character varying(25)','character varying(20)','character varying(255)','character varying(55)']::text[]
      OR required IS DISTINCT FROM ARRAY[true,true,false,false]::boolean[]
      OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (rono, propertyno)'
      OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r) THEN
    RAISE EXCEPTION '0149 property structure differs';
   END IF;
  END IF;
 END LOOP;
END $verify$;
COMMIT;
