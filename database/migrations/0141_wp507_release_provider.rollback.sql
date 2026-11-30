-- Roll back only the unchanged and unused 0141 provider. Never delete persisted receipts.
-- Before running, stop the WP507 provider and drain in-flight release transactions.
-- This rollback is not an online/no-downtime operation.
BEGIN;
SET LOCAL lock_timeout='5s';
SET LOCAL statement_timeout='60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP507:0141',0));
DO $pre$
DECLARE r oid:=to_regclass('"YMES".ym_wp507_release_request'); w oid:=to_regclass('"YMES".tblwipfuturewait'); e oid:=to_regclass('"YMES".tblsyseventlog');
BEGIN
 IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
    OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('transaction_read_only')<>'off' OR r IS NULL OR w IS NULL OR e IS NULL
    OR (SELECT relkind FROM pg_class WHERE oid=r)<>'r' OR (SELECT relkind FROM pg_class WHERE oid=w)<>'r' OR (SELECT relkind FROM pg_class WHERE oid=e)<>'r' THEN
   RAISE EXCEPTION '0141 rollback wrong target or missing/invalid tables';
 END IF;
END $pre$;
LOCK TABLE "YMES".ym_wp507_release_request IN ACCESS EXCLUSIVE MODE;
LOCK TABLE "YMES".tblwipfuturewait, "YMES".tblsyseventlog IN SHARE ROW EXCLUSIVE MODE;
DO $guard$
DECLARE
 r oid:=to_regclass('"YMES".ym_wp507_release_request'); w oid:=to_regclass('"YMES".tblwipfuturewait');
 f oid:=to_regprocedure('"YMES".ym_wp507_release(uuid,text,text,text,integer,text,text)');
 q oid:=to_regprocedure('"YMES".ym_wp507_receipt_status(uuid,text,text,text,integer,text)');
 owner_oid oid:=(SELECT oid FROM pg_roles WHERE rolname='postgres'); app_oid oid:=(SELECT oid FROM pg_roles WHERE rolname='ymes_app'); bad integer;
BEGIN
 IF r IS NULL OR w IS NULL OR f IS NULL OR q IS NULL OR owner_oid IS NULL OR app_oid IS NULL
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'YMES WP507 release idempotency receipts; migration 0141'
    OR (SELECT relkind<>'r' OR relowner<>owner_oid OR relpersistence<>'p' OR relrowsecurity OR relforcerowsecurity FROM pg_class WHERE oid=r)
    OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped)<>7
    OR EXISTS(SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS(SELECT 1 FROM pg_attrdef WHERE adrelid=r)
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r)<>3
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND conname='pk_ym_wp507_release_request' AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (requestid)'
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND conname='ck_ym_wp507_waittime' AND contype='c') IS DISTINCT FROM 'CHECK ((waittime = ANY (ARRAY[(0)::numeric, (1)::numeric])))'
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND conname='ck_ym_wp507_version' AND contype='c') IS DISTINCT FROM 'CHECK (((length(rowversion) >= 1) AND (length(rowversion) <= 2048)))'
    OR EXISTS(SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r)<>1
    OR NOT EXISTS(SELECT 1 FROM pg_index i JOIN pg_class x ON x.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND x.relname='pk_ym_wp507_release_request')
    OR EXISTS(SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS(SELECT 1 FROM pg_rewrite WHERE ev_class=r AND rulename<>'_RETURN')
    OR EXISTS(SELECT 1 FROM "YMES".ym_wp507_release_request LIMIT 1)
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER')
    OR EXISTS(SELECT 1 FROM pg_class c CROSS JOIN LATERAL aclexplode(coalesce(c.relacl,acldefault('r',c.relowner))) a WHERE c.oid=r AND a.grantee<>owner_oid)
    OR NOT has_table_privilege('ymes_app',w,'SELECT') OR has_table_privilege('ymes_app',w,'INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
   RAISE EXCEPTION '0141 receipt table changed, has data, or privileges differ; refusing rollback';
 END IF;
 SELECT count(*) INTO bad FROM (VALUES
  ('requestid','uuid'),('actor','character varying(10)'),('lotno','character varying(50)'),('opno','character varying(20)'),
  ('waittime','numeric(1,0)'),('rowversion','text'),('releasedat','timestamp(0) without time zone')
 ) v(col,typ) LEFT JOIN pg_attribute a ON a.attrelid=r AND a.attname=v.col AND a.attnum>0 AND NOT a.attisdropped
 WHERE a.attname IS NULL OR NOT a.attnotnull OR a.attgenerated<>'' OR format_type(a.atttypid,a.atttypmod)<>v.typ;
 IF bad<>0 THEN RAISE EXCEPTION '0141 receipt column definitions changed'; END IF;
 IF obj_description(f,'pg_proc') IS DISTINCT FROM 'YMES WP507 single-key release and audit; migration 0141'
    OR obj_description(q,'pg_proc') IS DISTINCT FROM 'YMES WP507 receipt comparison only; migration 0141'
    OR (SELECT md5(replace(prosrc,chr(13),'')) FROM pg_proc WHERE oid=f) IS DISTINCT FROM 'b980c83708c04216be42be4b36620d64'
    OR (SELECT md5(replace(prosrc,chr(13),'')) FROM pg_proc WHERE oid=q) IS DISTINCT FROM '7e8baefb0d6fbfdbf810b2210662c2f4'
    OR (SELECT count(*) FROM pg_proc WHERE oid IN(f,q) AND prokind='f' AND prosecdef AND proowner=owner_oid
        AND proconfig=ARRAY['search_path=pg_catalog, pg_temp'] AND provolatile='v' AND proparallel='u' AND NOT proleakproof AND NOT proisstrict AND NOT proretset AND pronargdefaults=0 AND prorettype='int4'::regtype)<>2
    OR NOT has_function_privilege('ymes_app',f,'EXECUTE') OR NOT has_function_privilege('ymes_app',q,'EXECUTE')
    OR EXISTS(SELECT 1 FROM pg_proc p CROSS JOIN LATERAL aclexplode(coalesce(p.proacl,acldefault('f',p.proowner))) a WHERE p.oid IN(f,q) AND a.grantee NOT IN(owner_oid,app_oid)) THEN
   RAISE EXCEPTION '0141 function body, owner, options, or privileges changed; refusing rollback';
 END IF;
END $guard$;
DROP FUNCTION "YMES".ym_wp507_release(uuid,text,text,text,integer,text,text) RESTRICT;
DROP FUNCTION "YMES".ym_wp507_receipt_status(uuid,text,text,text,integer,text) RESTRICT;
DROP TABLE "YMES".ym_wp507_release_request RESTRICT;
COMMIT;
