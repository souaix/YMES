-- PD102/OPB01: only TBLPRDACCESSORY and TBLOPGROUPATTRIB from company source DDL.
-- OPGROUPATTRIB Oracle trigger metadata is not supplied; trigger parity is unknown.
-- Oracle VARCHAR2 BYTE/CHAR semantics and source charset are not confirmed;
-- PostgreSQL varchar lengths do not establish byte-equivalent enforcement.
-- No application grants, data, or other objects are changed.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:PD102-OPB01:0155',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR to_regnamespace('"YMES"') IS NULL OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0155 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblprdaccessory','pktblprdaccessory','tblopgroupattrib','pktblopgroupattrib'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblprdaccessory','pktblprdaccessory','tblopgroupattrib','pktblopgroupattrib')) THEN
  RAISE EXCEPTION '0155 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblprdaccessory (
 productno varchar(50) NOT NULL, accessorytype varchar(50) NOT NULL,
 accessoryno varchar(50) NOT NULL, productversion varchar(5) NOT NULL,
 opno varchar(20) DEFAULT '*' NOT NULL, opname varchar(200),
 CONSTRAINT pk_tblprdaccessory PRIMARY KEY (productno,productversion,opno,accessorytype,accessoryno)
);
CREATE TABLE "YMES".tblopgroupattrib (
 customerno varchar(20) NOT NULL, opgroupno varchar(20) NOT NULL,
 elementno varchar(20) NOT NULL, elementname varchar(50) NOT NULL,
 datatype numeric(1,0) NOT NULL, allownull numeric(1,0) NOT NULL,
 defaultvalue varchar(255), sequence numeric(2,0) NOT NULL, reviser varchar(10),
 revisedate timestamp without time zone, creator varchar(10) NOT NULL,
 createdate timestamp without time zone NOT NULL, bysecondclass numeric(1,0) DEFAULT 0,
 datastamp numeric(11,0) DEFAULT 0,
 CONSTRAINT pk_tblopgroupattrib PRIMARY KEY (customerno,opgroupno,elementno)
);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblprdaccessory'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0155 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['productno','accessorytype','accessoryno','productversion','opno','opname']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(50)','character varying(50)','character varying(50)','character varying(5)','character varying(20)','character varying(200)']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,true,true,true,false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>1
    OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname='opno') IS DISTINCT FROM '''*''::character varying'
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (productno, productversion, opno, accessorytype, accessoryno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0155 table structure, ownership or privileges differ';
 END IF;
END $verify$;
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblopgroupattrib'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0155 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['customerno','opgroupno','elementno','elementname','datatype','allownull','defaultvalue','sequence','reviser','revisedate','creator','createdate','bysecondclass','datastamp']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(20)','character varying(20)','character varying(20)','character varying(50)','numeric(1,0)','numeric(1,0)','character varying(255)','numeric(2,0)','character varying(10)','timestamp without time zone','character varying(10)','timestamp without time zone','numeric(1,0)','numeric(11,0)']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,true,true,true,true,false,true,false,false,true,true,false,false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>2
    OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname='bysecondclass') IS DISTINCT FROM '0'
    OR (SELECT pg_get_expr(d.adbin,d.adrelid) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname='datastamp') IS DISTINCT FROM '0'
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (customerno, opgroupno, elementno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0155 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
