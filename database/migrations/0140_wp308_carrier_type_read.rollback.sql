-- Revoke only 0140 SELECT after checking the expected privilege state.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP308:0140', 0));
DO $guard$
DECLARE r oid := to_regclass('"YMES".tbleqpcarriertype');
BEGIN
  IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
     OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
     OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
     OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
     OR current_setting('transaction_read_only')<>'off' OR r IS NULL
     OR NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='ymes_app')
     OR NOT has_schema_privilege('ymes_app','YMES','USAGE') OR has_schema_privilege('ymes_app','YMES','CREATE')
     OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped)<>13
     OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (carriertype)'
     OR NOT EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attname='carriertype' AND attnotnull AND format_type(atttypid,atttypmod)='character varying(50)')
     OR NOT has_table_privilege('ymes_app',r,'SELECT')
     OR has_table_privilege('ymes_app',r,'INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
    RAISE EXCEPTION '0140 rollback wrong target, table shape, or privilege state';
  END IF;
END $guard$;
REVOKE SELECT ON TABLE "YMES".tbleqpcarriertype FROM ymes_app;
DO $verify$
DECLARE r oid := '"YMES".tbleqpcarriertype'::regclass;
BEGIN
  IF has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
    RAISE EXCEPTION '0140 rollback did not restore privilege baseline';
  END IF;
END $verify$;
COMMIT;
