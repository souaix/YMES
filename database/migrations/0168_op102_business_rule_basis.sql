-- TBLOPBUSINESSRULEBASIS: source and PG reference: database/reference/mestest_op102_business_rule_basis_{source_ddl,create}.sql.
-- Source character semantics, charset, complete triggers and same-version metadata remain unverified.
-- Oracle DATE is second precision; PostgreSQL timestamp permits subsecond values.
-- No application grants, business rows, DROP, or unrelated objects.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:OP102-BUSINESS-RULE-BASIS:0168',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION '0168 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblopbusinessrulebasis','pktblopbusinessrulebasis'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblopbusinessrulebasis','pktblopbusinessrulebasis')) THEN
  RAISE EXCEPTION '0168 same-name or alias relation/type exists; refusing create';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblopbusinessrulebasis (

    brno varchar(20) NOT NULL,
    brname varchar(50) NOT NULL,
    interfacename varchar(50),
    functionname varchar(50),
    interfaceurl varchar(100),
    ruletype numeric(1, 0) DEFAULT 0,
    rulemethod numeric(1, 0) DEFAULT 0,
    issuestate numeric(1, 0) DEFAULT 0,
    creator varchar(10),
    createdate timestamp without time zone,
    description varchar(255),
    kernelmodule varchar(100),
    kernelfunctionname varchar(100),
    executionfile varchar(50),
    activemodule varchar(50),
    allowtimelimitcontrol numeric(1, 0) DEFAULT 0,
    brprodtype numeric(1, 0),
    semi_wafer numeric(1, 0) DEFAULT 0,
    ic_cp_pkg numeric(1, 0) DEFAULT 0,
    ic_ft_pkg numeric(1, 0) DEFAULT 0,
    discrete_pkg numeric(1, 0) DEFAULT 0,
    led_pkg numeric(1, 0) DEFAULT 0,
    ic_ingot numeric(1, 0) DEFAULT 0,
    epi_wafer numeric(1, 0) DEFAULT 0,
    ic_smt numeric(1, 0),
    datastamp numeric(11, 0) DEFAULT 0,
    reviser varchar(10),
    revisedate timestamp without time zone,
    CONSTRAINT pk_tblopbusinessrulebasis PRIMARY KEY (brno)
);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblopbusinessrulebasis'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0168 table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['brno', 'brname', 'interfacename', 'functionname', 'interfaceurl', 'ruletype', 'rulemethod', 'issuestate', 'creator', 'createdate', 'description', 'kernelmodule', 'kernelfunctionname', 'executionfile', 'activemodule', 'allowtimelimitcontrol', 'brprodtype', 'semi_wafer', 'ic_cp_pkg', 'ic_ft_pkg', 'discrete_pkg', 'led_pkg', 'ic_ingot', 'epi_wafer', 'ic_smt', 'datastamp', 'reviser', 'revisedate']::text[]
    OR types IS DISTINCT FROM ARRAY['character varying(20)', 'character varying(50)', 'character varying(50)', 'character varying(50)', 'character varying(100)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'character varying(10)', 'timestamp without time zone', 'character varying(255)', 'character varying(100)', 'character varying(100)', 'character varying(50)', 'character varying(50)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(1,0)', 'numeric(11,0)', 'character varying(10)', 'timestamp without time zone']::text[]
    OR required IS DISTINCT FROM ARRAY[true, true, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false, false]::boolean[]
    OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>12
    OR (SELECT count(*) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r AND a.attname=ANY(ARRAY['ruletype', 'rulemethod', 'issuestate', 'allowtimelimitcontrol', 'semi_wafer', 'ic_cp_pkg', 'ic_ft_pkg', 'discrete_pkg', 'led_pkg', 'ic_ingot', 'epi_wafer', 'datastamp']::text[]) AND pg_get_expr(d.adbin,d.adrelid)='0')<>12
    OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (brno)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0168 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
