-- Restore only the five defaults introduced by 0139; existing rows are not changed.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP801:0139', 0));
DO $guard$
BEGIN
  IF current_database()<>'ymes' OR current_user<>'postgres' OR session_user<>'postgres'
     OR current_setting('port')<>'5432' OR current_setting('data_directory')<>'/var/lib/postgresql/14/main'
     OR (SELECT system_identifier FROM pg_control_system())<>7483802566828922547
     OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
     OR current_setting('transaction_read_only')<>'off'
     OR to_regclass('"YMES".tblsysserialrulebasis') IS NULL
     OR to_regclass('"YMES".tblsysserialruledetail') IS NULL THEN
    RAISE EXCEPTION '0139 rollback wrong target or missing tables';
  END IF;
END $guard$;
LOCK TABLE "YMES".tblsysserialrulebasis, "YMES".tblsysserialruledetail IN ACCESS EXCLUSIVE MODE;
DO $guard$
DECLARE matched integer;
BEGIN
  SELECT count(*) INTO matched FROM (VALUES
    ('tblsysserialrulebasis','enable','numeric(1,0)',true,'0'),('tblsysserialrulebasis','serialtypeno','character varying(50)',true,'''DEFAULT''::character varying'),('tblsysserialrulebasis','datastamp','numeric(11,0)',false,'0'),
    ('tblsysserialruledetail','serialtypeno','character varying(50)',true,'''DEFAULT''::character varying'),('tblsysserialruledetail','getdata','numeric(1,0)',false,'0')
  ) AS v(tbl,col,typ,nn,expected)
  JOIN pg_class c ON c.relname=v.tbl AND c.relnamespace='"YMES"'::regnamespace
  JOIN pg_attribute a ON a.attrelid=c.oid AND a.attname=v.col AND a.attnum>0 AND NOT a.attisdropped AND format_type(a.atttypid,a.atttypmod)=v.typ AND a.attnotnull=v.nn
  JOIN pg_attrdef d ON d.adrelid=c.oid AND d.adnum=a.attnum AND pg_get_expr(d.adbin,d.adrelid)=v.expected;
  IF matched<>5 THEN RAISE EXCEPTION '0139 defaults or target column types changed; refusing rollback'; END IF;
END $guard$;
ALTER TABLE "YMES".tblsysserialrulebasis ALTER COLUMN enable DROP DEFAULT, ALTER COLUMN serialtypeno DROP DEFAULT, ALTER COLUMN datastamp DROP DEFAULT;
ALTER TABLE "YMES".tblsysserialruledetail ALTER COLUMN serialtypeno DROP DEFAULT, ALTER COLUMN getdata DROP DEFAULT;
COMMIT;
