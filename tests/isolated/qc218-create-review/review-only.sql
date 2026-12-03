-- REVIEW ONLY. No release runner or deployment authorization.
-- Oracle MESTEST.TBLQCITEMPRDREASONMAP source: mestest_qc218_tblqcitemprdreasonmap_source_ddl.sql.
-- Source BYTE/CHAR, charset, complete trigger inventory and deployed version remain unverified.
-- Only this table and its PK; no application grants or business rows.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:QC218-PRODUCT-REASON:REVIEW',0));
DO $guard$ BEGIN
 RAISE EXCEPTION 'QC218 REVIEW ONLY: unconditional rejection'; -- REVIEW_ONLY_REJECT
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app') THEN
  RAISE EXCEPTION 'QC218 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblqcitemprdreasonmap','pktblqcitemprdreasonmap'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblqcitemprdreasonmap','pktblqcitemprdreasonmap')) THEN
  RAISE EXCEPTION 'QC218 same-name or alias relation/type exists';
 END IF;
END $guard$;
CREATE TABLE "YMES".tblqcitemprdreasonmap (
 qcitemno varchar(25) NOT NULL, productno varchar(50) NOT NULL, reasonno varchar(20) NOT NULL,
 creator varchar(10), createdate timestamp without time zone, reviser varchar(10), revisedate timestamp without time zone,
 CONSTRAINT pk_tblqcitemprdreasonmap PRIMARY KEY (qcitemno,productno,reasonno)
);
DO $verify$
DECLARE r oid:=to_regclass('"YMES".tblqcitemprdreasonmap'); names text[]; types text[]; required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION 'QC218 missing table'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),array_agg(a.attnotnull ORDER BY a.attnum)
 INTO names,types,required FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF names IS DISTINCT FROM ARRAY['qcitemno','productno','reasonno','creator','createdate','reviser','revisedate']::text[]
 OR types IS DISTINCT FROM ARRAY['character varying(25)','character varying(50)','character varying(20)','character varying(10)','timestamp without time zone','character varying(10)','timestamp without time zone']::text[]
 OR required IS DISTINCT FROM ARRAY[true,true,true,false,false,false,false]::boolean[]
 OR (SELECT count(*) FROM pg_attrdef WHERE adrelid=r)<>0
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>1
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (qcitemno, productno, reasonno)'
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
 OR (SELECT relkind<>'r' OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
 OR (SELECT relowner FROM pg_class WHERE oid=r)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
 OR EXISTS (SELECT FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT oid FROM pg_roles WHERE rolname='postgres'))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION 'QC218 structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
