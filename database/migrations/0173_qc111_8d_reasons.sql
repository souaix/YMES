-- QC111: MESTEST 8D reason tables; source mestest_qc_8d_reason_{source_ddl,create}.sql.
-- BYTE/CHAR, charset, trigger and same deployment version unverified. Oracle DATE has second precision.
-- No grant, business row, unrelated table change, or automatic drop.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:QC111-8D-REASONS:0173',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0173 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblqcreasonbasis8d','pktblqcreasonbasis8d'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblqcreasonbasis8d','pktblqcreasonbasis8d')) THEN
  RAISE EXCEPTION '0173 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblqcreasonbasis_8d (
 reasonno varchar(55) NOT NULL, reasonname varchar(100) NOT NULL, reasontype varchar(50) NOT NULL, reasonsubtype varchar(50) NOT NULL, reasonlevel numeric(1,0) NOT NULL, description varchar(255), creator varchar(10), createdate timestamp without time zone, datastamp numeric(11,0) DEFAULT 0, reviser varchar(10), revisedate timestamp without time zone,
 CONSTRAINT pk_tblqcreasonbasis_8d PRIMARY KEY (reasonno)
);
COMMENT ON TABLE "YMES".tblqcreasonbasis_8d IS 'YMES QC111 migration 0173 source MESTEST.TBLQCREASONBASIS_8D';
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblqcreasonbasis_8d'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0173 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['reasonno','reasonname','reasontype','reasonsubtype','reasonlevel','description','creator','createdate','datastamp','reviser','revisedate']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(55)','character varying(100)','character varying(50)','character varying(50)','numeric(1,0)','character varying(255)','character varying(10)','timestamp without time zone','numeric(11,0)','character varying(10)','timestamp without time zone']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,true,true,true,false,false,false,false,false,false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>1
    OR (SELECT count(*) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname=ANY(ARRAY['datastamp']::text[]) AND pg_get_expr(d.adbin,d.adrelid)='0')<>1
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'YMES QC111 migration 0173 source MESTEST.TBLQCREASONBASIS_8D'
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (reasonno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0173 table structure, ownership or privileges differ';
 END IF;
END $verify$;
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0173 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblqcreasonsubtype8d','pktblqcreasonsubtype8d'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblqcreasonsubtype8d','pktblqcreasonsubtype8d')) THEN
  RAISE EXCEPTION '0173 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblqcreasonsubtype_8d (
 reasontype numeric(1,0) NOT NULL, reasonsubtype varchar(50) NOT NULL, reasonsubtypename varchar(100), description varchar(255), issuestate numeric(1,0) DEFAULT 0 NOT NULL, creator varchar(10), createdate timestamp without time zone, datastamp numeric(11,0) DEFAULT 0, reviser varchar(10), revisedate timestamp without time zone,
 CONSTRAINT pk_tblqcreasonsubtype_8d PRIMARY KEY (reasonsubtype)
);
COMMENT ON TABLE "YMES".tblqcreasonsubtype_8d IS 'YMES QC111 migration 0173 source MESTEST.TBLQCREASONSUBTYPE_8D';
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblqcreasonsubtype_8d'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0173 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['reasontype','reasonsubtype','reasonsubtypename','description','issuestate','creator','createdate','datastamp','reviser','revisedate']::text[]
    OR types IS DISTINCT FROM ARRAY['numeric(1,0)','character varying(50)','character varying(100)','character varying(255)','numeric(1,0)','character varying(10)','timestamp without time zone','numeric(11,0)','character varying(10)','timestamp without time zone']::text[]
    OR required IS DISTINCT FROM ARRAY[true,true,false,false,true,false,false,false,false,false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>2
    OR (SELECT count(*) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname=ANY(ARRAY['issuestate','datastamp']::text[]) AND pg_get_expr(d.adbin,d.adrelid)='0')<>2
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'YMES QC111 migration 0173 source MESTEST.TBLQCREASONSUBTYPE_8D'
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (reasonsubtype)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0173 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
