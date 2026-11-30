-- Align five missing source defaults on existing serial rule tables, without updating rows or grants.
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
    RAISE EXCEPTION '0139 wrong target or missing tables';
  END IF;
END $guard$;
LOCK TABLE "YMES".tblsysserialrulebasis, "YMES".tblsysserialruledetail IN ACCESS EXCLUSIVE MODE;
DO $guard$
DECLARE bad integer;
BEGIN
  IF (SELECT count(*) FROM pg_attribute WHERE attrelid='"YMES".tblsysserialrulebasis'::regclass AND attnum>0 AND NOT attisdropped)<>9
     OR (SELECT count(*) FROM pg_attribute WHERE attrelid='"YMES".tblsysserialruledetail'::regclass AND attnum>0 AND NOT attisdropped)<>13
     OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid='"YMES".tblsysserialrulebasis'::regclass AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (serialtype, serialtypeno)'
     OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid='"YMES".tblsysserialruledetail'::regclass AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (serialtype, serialtypeno, itemno)' THEN
    RAISE EXCEPTION '0139 source table shape or primary key differs';
  END IF;
  SELECT count(*) INTO bad FROM (VALUES
    ('tblsysserialrulebasis','enable','numeric(1,0)',true),
    ('tblsysserialrulebasis','serialtypeno','character varying(50)',true),
    ('tblsysserialrulebasis','datastamp','numeric(11,0)',false),
    ('tblsysserialruledetail','serialtypeno','character varying(50)',true),
    ('tblsysserialruledetail','getdata','numeric(1,0)',false)
  ) AS v(tbl,col,typ,nn)
  LEFT JOIN pg_class c ON c.relname=v.tbl AND c.relnamespace='"YMES"'::regnamespace
  LEFT JOIN pg_attribute a ON a.attrelid=c.oid AND a.attname=v.col AND a.attnum>0 AND NOT a.attisdropped
  LEFT JOIN pg_attrdef d ON d.adrelid=c.oid AND d.adnum=a.attnum
  WHERE a.attname IS NULL OR format_type(a.atttypid,a.atttypmod)<>v.typ OR a.attnotnull<>v.nn OR a.attgenerated<>'' OR d.oid IS NOT NULL;
  IF bad<>0 THEN RAISE EXCEPTION '0139 required column type, nullability or missing-default baseline changed'; END IF;
END $guard$;
ALTER TABLE "YMES".tblsysserialrulebasis ALTER COLUMN enable SET DEFAULT 0, ALTER COLUMN serialtypeno SET DEFAULT 'DEFAULT', ALTER COLUMN datastamp SET DEFAULT 0;
ALTER TABLE "YMES".tblsysserialruledetail ALTER COLUMN serialtypeno SET DEFAULT 'DEFAULT', ALTER COLUMN getdata SET DEFAULT 0;
DO $verify$
DECLARE matched integer;
BEGIN
  SELECT count(*) INTO matched FROM (VALUES
    ('tblsysserialrulebasis','enable','0'),('tblsysserialrulebasis','serialtypeno','''DEFAULT''::character varying'),('tblsysserialrulebasis','datastamp','0'),
    ('tblsysserialruledetail','serialtypeno','''DEFAULT''::character varying'),('tblsysserialruledetail','getdata','0')
  ) AS v(tbl,col,expected)
  JOIN pg_class c ON c.relname=v.tbl AND c.relnamespace='"YMES"'::regnamespace
  JOIN pg_attribute a ON a.attrelid=c.oid AND a.attname=v.col AND a.attnum>0 AND NOT a.attisdropped
  JOIN pg_attrdef d ON d.adrelid=c.oid AND d.adnum=a.attnum AND pg_get_expr(d.adbin,d.adrelid)=v.expected;
  IF matched<>5 THEN RAISE EXCEPTION '0139 did not create the expected five defaults'; END IF;
END $verify$;
COMMIT;
