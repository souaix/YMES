-- WP507: single-key release plus audit/receipt in one restricted database function.
-- This function is not DB-level end-user authentication; see WP507 module documentation.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP507:0141',0));
DO $pre$
DECLARE w oid:=to_regclass('"YMES".tblwipfuturewait'); e oid:=to_regclass('"YMES".tblsyseventlog');
BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('transaction_read_only')<>'off' OR w IS NULL OR e IS NULL
    OR (SELECT relkind FROM pg_class WHERE oid=w)<>'r' OR (SELECT relkind FROM pg_class WHERE oid=e)<>'r'
    OR NOT EXISTS(SELECT 1 FROM pg_roles WHERE rolname='ymes_app' AND NOT rolsuper AND NOT rolcreaterole AND NOT rolbypassrls)
    OR EXISTS(SELECT 1 FROM pg_roles WHERE rolsuper AND pg_has_role('ymes_app',rolname,'MEMBER'))
    OR NOT has_schema_privilege('ymes_app','YMES','USAGE') OR has_schema_privilege('ymes_app','YMES','CREATE')
    OR EXISTS(SELECT 1 FROM pg_class WHERE lower(relname) IN ('ym_wp507_release_request','pk_ym_wp507_release_request'))
    OR EXISTS(SELECT 1 FROM pg_proc WHERE lower(proname) IN ('ym_wp507_release','ym_wp507_receipt_status')) THEN
   RAISE EXCEPTION '0141 wrong target, source tables, role, or name collision';
 END IF;
END $pre$;
LOCK TABLE "YMES".tblwipfuturewait, "YMES".tblsyseventlog IN SHARE ROW EXCLUSIVE MODE;
DO $guard$
DECLARE w oid:=to_regclass('"YMES".tblwipfuturewait'); e oid:=to_regclass('"YMES".tblsyseventlog'); bad integer;
BEGIN
 IF w IS NULL OR e IS NULL OR (SELECT relkind FROM pg_class WHERE oid=w)<>'r' OR (SELECT relkind FROM pg_class WHERE oid=e)<>'r'
    OR (SELECT relowner FROM pg_class WHERE oid=w)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT relowner FROM pg_class WHERE oid=e)<>(SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR EXISTS(SELECT 1 FROM pg_class WHERE oid IN(w,e) AND (relrowsecurity OR relforcerowsecurity))
    OR (SELECT count(*) FROM pg_attribute WHERE attrelid=w AND attnum>0 AND NOT attisdropped)<>7
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=w AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (lotno, opno, waittime)'
    OR (SELECT count(*) FROM pg_attribute WHERE attrelid=e AND attnum>0 AND NOT attisdropped)<>7
    OR EXISTS(SELECT 1 FROM pg_trigger WHERE tgrelid IN(w,e) AND NOT tgisinternal)
    OR EXISTS(SELECT 1 FROM pg_constraint WHERE contype='f' AND (conrelid IN(w,e) OR confrelid IN(w,e)))
    OR EXISTS(SELECT 1 FROM pg_rewrite WHERE ev_class IN(w,e) AND rulename<>'_RETURN')
    OR NOT has_table_privilege('ymes_app',w,'SELECT')
    OR has_table_privilege('ymes_app',w,'INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER')
    OR EXISTS(SELECT 1 FROM pg_attribute a WHERE a.attrelid=w AND a.attnum>0 AND NOT a.attisdropped AND has_column_privilege('ymes_app',w,a.attname,'INSERT,UPDATE,REFERENCES'))
    OR NOT has_table_privilege('ymes_app',e,'INSERT') THEN
   RAISE EXCEPTION '0141 source structure, effects, or access baseline differs';
 END IF;
 SELECT count(*) INTO bad FROM (VALUES
  ('tblwipfuturewait','lotno','character varying(50)',true),('tblwipfuturewait','opno','character varying(20)',true),('tblwipfuturewait','waittime','numeric(1,0)',true),
  ('tblwipfuturewait','description','character varying(3000)',false),('tblwipfuturewait','creator','character varying(10)',false),('tblwipfuturewait','createdate','timestamp without time zone',false),('tblwipfuturewait','lotserial','character varying(55)',false),
  ('tblsyseventlog','userid','character varying(10)',true),('tblsyseventlog','recorddate','timestamp(0) without time zone',true),('tblsyseventlog','servicename','character varying(30)',true),
  ('tblsyseventlog','description','text',false),('tblsyseventlog','keyfield','character varying(1000)',false),('tblsyseventlog','keyvalue','character varying(1000)',false),('tblsyseventlog','computername','character varying(50)',false)
 ) AS v(tbl,col,typ,nn)
 LEFT JOIN pg_class c ON c.relname=v.tbl AND c.relnamespace='"YMES"'::regnamespace
 LEFT JOIN pg_attribute a ON a.attrelid=c.oid AND a.attname=v.col AND a.attnum>0 AND NOT a.attisdropped
 WHERE a.attname IS NULL OR format_type(a.atttypid,a.atttypmod)<>v.typ OR a.attnotnull<>v.nn OR a.attgenerated<>'';
 IF bad<>0 THEN RAISE EXCEPTION '0141 source column types or nullability differ'; END IF;
END $guard$;
CREATE TABLE "YMES".ym_wp507_release_request (
 requestid uuid NOT NULL, actor varchar(10) NOT NULL, lotno varchar(50) NOT NULL, opno varchar(20) NOT NULL,
 waittime numeric(1,0) NOT NULL, rowversion text NOT NULL, releasedat timestamp(0) without time zone NOT NULL,
 CONSTRAINT pk_ym_wp507_release_request PRIMARY KEY(requestid),
 CONSTRAINT ck_ym_wp507_waittime CHECK(waittime IN(0,1)),
 CONSTRAINT ck_ym_wp507_version CHECK(length(rowversion) BETWEEN 1 AND 2048)
);
COMMENT ON TABLE "YMES".ym_wp507_release_request IS 'YMES WP507 release idempotency receipts; migration 0141';
CREATE FUNCTION "YMES".ym_wp507_receipt_status(p_id uuid,p_actor text,p_lot text,p_op text,p_wait integer,p_token text)
RETURNS integer LANGUAGE plpgsql SECURITY DEFINER SET search_path=pg_catalog,pg_temp AS $receipt$
DECLARE existing record;
BEGIN
 IF p_id IS NULL OR p_id='00000000-0000-0000-0000-000000000000'::uuid OR p_actor IS NULL OR length(btrim(p_actor))=0 OR length(p_actor)>10
    OR p_lot IS NULL OR length(p_lot)=0 OR length(p_lot)>50 OR p_op IS NULL OR length(p_op)=0 OR length(p_op)>20
    OR p_wait IS NULL OR p_wait NOT IN(0,1) OR p_token IS NULL OR length(p_token) NOT BETWEEN 1 AND 2048 THEN RETURN -2; END IF;
 PERFORM pg_advisory_xact_lock(hashtextextended(p_id::text,507));
 SELECT actor,lotno,opno,waittime,rowversion INTO existing FROM "YMES".ym_wp507_release_request WHERE requestid=p_id;
 IF NOT FOUND THEN RETURN 0; END IF;
 IF existing.actor COLLATE "C"=p_actor COLLATE "C" AND existing.lotno COLLATE "C"=p_lot COLLATE "C" AND existing.opno COLLATE "C"=p_op COLLATE "C" AND existing.waittime=p_wait AND existing.rowversion COLLATE "C"=p_token COLLATE "C" THEN RETURN 1; END IF;
 RETURN -1;
END $receipt$;
COMMENT ON FUNCTION "YMES".ym_wp507_receipt_status(uuid,text,text,text,integer,text) IS 'YMES WP507 receipt comparison only; migration 0141';
CREATE FUNCTION "YMES".ym_wp507_release(p_id uuid,p_actor text,p_lot text,p_op text,p_wait integer,p_token text,p_xmin text)
RETURNS integer LANGUAGE plpgsql SECURITY DEFINER SET search_path=pg_catalog,pg_temp AS $fn$
DECLARE existing record; affected integer;
BEGIN
 IF p_id IS NULL OR p_id='00000000-0000-0000-0000-000000000000'::uuid OR p_actor IS NULL OR length(btrim(p_actor))=0 OR length(p_actor)>10
    OR p_lot IS NULL OR length(p_lot)=0 OR length(p_lot)>50 OR p_op IS NULL OR length(p_op)=0 OR length(p_op)>20
    OR p_wait IS NULL OR p_wait NOT IN(0,1) OR p_token IS NULL OR length(p_token) NOT BETWEEN 1 AND 2048
    OR p_xmin IS NULL OR p_xmin !~ '^[0-9]{1,10}$' THEN RETURN 0; END IF;
 PERFORM pg_advisory_xact_lock(hashtextextended(p_id::text,507));
 SELECT actor,lotno,opno,waittime,rowversion INTO existing FROM "YMES".ym_wp507_release_request WHERE requestid=p_id;
 IF FOUND THEN
   IF existing.actor COLLATE "C"=p_actor COLLATE "C" AND existing.lotno COLLATE "C"=p_lot COLLATE "C" AND existing.opno COLLATE "C"=p_op COLLATE "C" AND existing.waittime=p_wait AND existing.rowversion COLLATE "C"=p_token COLLATE "C" THEN RETURN 2; END IF;
   RETURN -1;
 END IF;
 DELETE FROM "YMES".tblwipfuturewait WHERE lotno COLLATE "C"=p_lot COLLATE "C" AND opno COLLATE "C"=p_op COLLATE "C" AND waittime=p_wait AND xmin::text=p_xmin;
 GET DIAGNOSTICS affected=ROW_COUNT;
 IF affected>1 THEN RAISE EXCEPTION 'WP507 key returned multiple rows'; END IF;
 IF affected=0 THEN
   IF EXISTS(SELECT 1 FROM "YMES".tblwipfuturewait WHERE lotno COLLATE "C"=p_lot COLLATE "C" AND opno COLLATE "C"=p_op COLLATE "C" AND waittime=p_wait) THEN RETURN -3; END IF;
   RETURN -2;
 END IF;
 INSERT INTO "YMES".tblsyseventlog(userid,recorddate,servicename,description,keyfield,keyvalue,computername)
 VALUES(p_actor,timezone('Asia/Taipei',clock_timestamp()),'wsWIP','YMES WP507 FutureWait Release','LotNo,OPNo,WaitTime',json_build_object('lotNo',p_lot,'opNo',p_op,'waitTime',p_wait)::text,NULL);
 INSERT INTO "YMES".ym_wp507_release_request(requestid,actor,lotno,opno,waittime,rowversion,releasedat)
 VALUES(p_id,p_actor,p_lot,p_op,p_wait,p_token,timezone('Asia/Taipei',clock_timestamp()));
 RETURN 1;
END $fn$;
COMMENT ON FUNCTION "YMES".ym_wp507_release(uuid,text,text,text,integer,text,text) IS 'YMES WP507 single-key release and audit; migration 0141';
REVOKE ALL ON FUNCTION "YMES".ym_wp507_release(uuid,text,text,text,integer,text,text) FROM PUBLIC;
REVOKE ALL ON FUNCTION "YMES".ym_wp507_receipt_status(uuid,text,text,text,integer,text) FROM PUBLIC;
GRANT EXECUTE ON FUNCTION "YMES".ym_wp507_release(uuid,text,text,text,integer,text,text) TO ymes_app;
GRANT EXECUTE ON FUNCTION "YMES".ym_wp507_receipt_status(uuid,text,text,text,integer,text) TO ymes_app;
DO $verify$
DECLARE r oid:='"YMES".ym_wp507_release_request'::regclass; w oid:='"YMES".tblwipfuturewait'::regclass; f oid:='"YMES".ym_wp507_release(uuid,text,text,text,integer,text,text)'::regprocedure; q oid:='"YMES".ym_wp507_receipt_status(uuid,text,text,text,integer,text)'::regprocedure; owner_oid oid:=(SELECT oid FROM pg_roles WHERE rolname='postgres'); app_oid oid:=(SELECT oid FROM pg_roles WHERE rolname='ymes_app');
BEGIN
 IF has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER')
    OR NOT has_table_privilege('ymes_app',w,'SELECT') OR has_table_privilege('ymes_app',w,'INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER')
    OR EXISTS(SELECT 1 FROM pg_class c CROSS JOIN LATERAL aclexplode(coalesce(c.relacl,acldefault('r',c.relowner))) a WHERE c.oid=r AND a.grantee NOT IN(owner_oid,app_oid))
    OR (SELECT count(*) FROM pg_proc WHERE oid IN(f,q) AND prosecdef AND proowner=owner_oid AND proconfig=ARRAY['search_path=pg_catalog, pg_temp'])<>2
    OR NOT has_function_privilege('ymes_app',f,'EXECUTE')
    OR NOT has_function_privilege('ymes_app',q,'EXECUTE')
    OR EXISTS(SELECT 1 FROM pg_proc p CROSS JOIN LATERAL aclexplode(coalesce(p.proacl,acldefault('f',p.proowner))) a WHERE p.oid IN(f,q) AND a.grantee NOT IN(owner_oid,app_oid)) THEN
   RAISE EXCEPTION '0141 provider grants or function safety differ from intended access';
 END IF;
END $verify$;
COMMIT;
