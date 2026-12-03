-- QC218 FORMAL CANDIDATE: single reviewed apply only; not yet deployed.
-- Oracle MESTEST.TBLQCITEMPRDREASONMAP source: mestest_qc218_tblqcitemprdreasonmap_source_ddl.sql.
-- Source BYTE/CHAR, charset, complete trigger inventory and deployed version remain unverified.
-- Only this table and PK; includes app DELETE and SELECT(qcitemno), no business rows.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SET LOCAL search_path=pg_catalog,pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:QC218-PRODUCT-REASON:REVIEW',0));
DO $guard$ BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding')<>'UTF8' OR current_setting('transaction_read_only')<>'off'
    OR pg_is_in_recovery() OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT FROM pg_roles WHERE rolname='ymes_app' AND NOT rolsuper)
    OR NOT EXISTS (SELECT FROM pg_namespace n JOIN pg_roles p ON p.oid=n.nspowner WHERE n.nspname='YMES' AND p.rolname='postgres')
    OR pg_has_role('ymes_app','postgres','MEMBER')
    OR NOT has_schema_privilege('ymes_app','YMES','USAGE') OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
  RAISE EXCEPTION 'QC218 wrong database, cluster, user, encoding, version or schema';
 END IF;
 IF EXISTS (SELECT FROM pg_class WHERE replace(lower(relname),'_','') IN ('tblqcitemprdreasonmap','pktblqcitemprdreasonmap'))
    OR EXISTS (SELECT FROM pg_type WHERE replace(lower(typname),'_','') IN ('tblqcitemprdreasonmap','pktblqcitemprdreasonmap')) THEN
  RAISE EXCEPTION 'QC218 same-name or alias relation/type exists';
 END IF;
END $guard$;
-- Reject any actual transitive pg_auth_members edge to or from ymes_app.
-- Superusers may pass pg_has_role without a membership edge; do not treat that as an edge.
DO $role_graph$
DECLARE app_oid oid; has_edges boolean;
BEGIN
 SELECT oid INTO app_oid FROM pg_roles WHERE rolname='ymes_app' AND rolcanlogin AND NOT rolsuper AND NOT rolinherit AND NOT rolbypassrls;
 IF app_oid IS NULL THEN RAISE EXCEPTION 'QC218 app role attributes changed'; END IF;
 WITH RECURSIVE members(role_oid) AS (
   SELECT m.member FROM pg_auth_members m WHERE m.roleid=app_oid
   UNION
   SELECT m.member FROM pg_auth_members m JOIN members p ON m.roleid=p.role_oid
 ), parents(role_oid) AS (
   SELECT m.roleid FROM pg_auth_members m WHERE m.member=app_oid
   UNION
   SELECT m.roleid FROM pg_auth_members m JOIN parents p ON m.member=p.role_oid
 )
 SELECT EXISTS(SELECT 1 FROM members UNION ALL SELECT 1 FROM parents) INTO has_edges;
 IF has_edges THEN RAISE EXCEPTION 'QC218 app role membership graph changed'; END IF;
END $role_graph$;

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
-- DRAFT ONLY: app role is shared; DELETE can affect every row, not only QC215.
GRANT DELETE ON TABLE "YMES".tblqcitemprdreasonmap TO ymes_app;
GRANT SELECT(qcitemno) ON TABLE "YMES".tblqcitemprdreasonmap TO ymes_app;
-- Reject any actual transitive pg_auth_members edge to or from ymes_app.
-- Superusers may pass pg_has_role without a membership edge; do not treat that as an edge.
DO $role_graph$
DECLARE app_oid oid; has_edges boolean;
BEGIN
 SELECT oid INTO app_oid FROM pg_roles WHERE rolname='ymes_app' AND rolcanlogin AND NOT rolsuper AND NOT rolinherit AND NOT rolbypassrls;
 IF app_oid IS NULL THEN RAISE EXCEPTION 'QC218 app role attributes changed'; END IF;
 WITH RECURSIVE members(role_oid) AS (
   SELECT m.member FROM pg_auth_members m WHERE m.roleid=app_oid
   UNION
   SELECT m.member FROM pg_auth_members m JOIN members p ON m.roleid=p.role_oid
 ), parents(role_oid) AS (
   SELECT m.roleid FROM pg_auth_members m WHERE m.member=app_oid
   UNION
   SELECT m.roleid FROM pg_auth_members m JOIN parents p ON m.member=p.role_oid
 )
 SELECT EXISTS(SELECT 1 FROM members UNION ALL SELECT 1 FROM parents) INTO has_edges;
 IF has_edges THEN RAISE EXCEPTION 'QC218 app role membership graph changed'; END IF;
END $role_graph$;
-- Embedded in the review-only forward and postcheck, not independently executable.
DO $acl$
DECLARE r oid := to_regclass('"YMES".tblqcitemprdreasonmap');
        app oid := (SELECT oid FROM pg_roles WHERE rolname='ymes_app');
        owner_id oid := (SELECT oid FROM pg_roles WHERE rolname='postgres');
BEGIN
 IF r IS NULL OR app IS NULL OR owner_id IS NULL THEN RAISE EXCEPTION 'QC218 ACL target missing'; END IF;
 IF NOT has_table_privilege('ymes_app',r,'DELETE')
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,TRUNCATE,REFERENCES,TRIGGER')
 OR has_table_privilege('ymes_app',r,'DELETE WITH GRANT OPTION')
 OR EXISTS (SELECT FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped
     AND (has_column_privilege('ymes_app',r,a.attnum,'SELECT') IS DISTINCT FROM (a.attname='qcitemno')
       OR has_column_privilege('ymes_app',r,a.attnum,'INSERT,UPDATE,REFERENCES')
       OR has_column_privilege('ymes_app',r,a.attnum,'SELECT WITH GRANT OPTION,INSERT WITH GRANT OPTION,UPDATE WITH GRANT OPTION,REFERENCES WITH GRANT OPTION')))
 OR EXISTS (SELECT FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',owner_id))) x
     WHERE x.grantee<>owner_id AND NOT (x.grantee=app AND x.grantor=owner_id AND x.privilege_type='DELETE' AND NOT x.is_grantable))
 OR EXISTS (SELECT FROM pg_attribute a CROSS JOIN LATERAL aclexplode(a.attacl) x
     WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND x.grantee<>owner_id
       AND NOT (a.attname='qcitemno' AND x.grantee=app AND x.grantor=owner_id AND x.privilege_type='SELECT' AND NOT x.is_grantable))
 THEN RAISE EXCEPTION 'QC218 effective or direct ACL differs from reviewed grant'; END IF;
END $acl$;

COMMIT;
