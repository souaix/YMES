-- WP308 requires only SELECT on existing source CarrierType. No data or DML grants.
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
     OR (SELECT count(*) FROM pg_attribute WHERE attrelid=r AND attname IN ('carrierlayer','carriercapacity','startposition') AND format_type(atttypid,atttypmod)='numeric(3,0)' AND NOT attnotnull)<>3
     OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
    RAISE EXCEPTION '0140 wrong target, table shape, or prior privilege baseline';
  END IF;
END $guard$;
GRANT SELECT ON TABLE "YMES".tbleqpcarriertype TO ymes_app;
DO $verify$
DECLARE r oid := '"YMES".tbleqpcarriertype'::regclass;
BEGIN
  IF NOT has_table_privilege('ymes_app',r,'SELECT') OR has_table_privilege('ymes_app',r,'INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
    RAISE EXCEPTION '0140 did not establish SELECT-only privilege';
  END IF;
END $verify$;
COMMIT;
