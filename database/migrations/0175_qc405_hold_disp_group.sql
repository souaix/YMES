-- TBLQCHOLDDISPGROUPBASIS: mestest_qc_first_group_lookups_{source_ddl,create}.sql.
-- Source character semantics, charset, complete triggers and same-version metadata remain unverified.
-- Oracle DATE is second precision; PostgreSQL timestamp permits subsecond values.
-- No application grants, business rows, DROP, or unrelated objects.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:QC405-HOLD-DISP-GROUP:0175',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0175 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblqcholddispgroupbasis','pktblqcholddispgroupbasis'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblqcholddispgroupbasis','pktblqcholddispgroupbasis')) THEN
  RAISE EXCEPTION '0175 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblqcholddispgroupbasis (
 groupno varchar(20) NOT NULL, groupname varchar(50) NOT NULL,
 departmentno varchar(20), description varchar(255), creator varchar(10), createdate timestamp without time zone,
 issuestate numeric(1,0) NOT NULL DEFAULT 0, datastamp numeric(11,0) DEFAULT 0,
 reviser varchar(10), revisedate timestamp without time zone,
 CONSTRAINT pk_tblqcholddispgroupbasis PRIMARY KEY (groupno)
);
COMMENT ON TABLE "YMES".tblqcholddispgroupbasis IS 'YMES QC405 migration 0175 source MESTEST.TBLQCHOLDDISPGROUPBASIS';
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblqcholddispgroupbasis'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0175 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['groupno','groupname','departmentno','description','creator','createdate','issuestate','datastamp','reviser','revisedate']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(20)','character varying(50)','character varying(20)','character varying(255)','character varying(10)','timestamp without time zone','numeric(1,0)','numeric(11,0)','character varying(10)','timestamp without time zone']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,false,false,false,false,true,false,false,false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>2
    OR (SELECT count(*) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname=ANY(ARRAY['issuestate','datastamp']) AND pg_get_expr(d.adbin,d.adrelid)='0')<>2
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'YMES QC405 migration 0175 source MESTEST.TBLQCHOLDDISPGROUPBASIS'
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (groupno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0175 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
