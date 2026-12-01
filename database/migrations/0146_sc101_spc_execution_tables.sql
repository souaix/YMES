-- SC101 source-derived missing SPC tables. No business data or application grants.
-- Sources: mestest_qc205_variable_dependencies_source_ddl.sql,
-- mestest_qc210_variable_measurement_log_delete_create.sql,
-- mestest_qc_item_attributes_source_ddl.sql. See SPC module handoff for semantic limitations.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:SC101:0146',0));
DO $guard$
BEGIN
 IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
    OR current_setting('port') <> '5432'
    OR current_setting('data_directory') <> '/var/lib/postgresql/14/main'
    OR (SELECT system_identifier FROM pg_control_system()) <> 7483802566828922547
    OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
    OR current_setting('server_encoding') <> 'UTF8'
    OR current_setting('transaction_read_only') <> 'off'
    OR to_regnamespace('"YMES"') IS NULL
    OR NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='ymes_app') THEN
   RAISE EXCEPTION '0146 wrong database, cluster, user, encoding, version, or schema';
 END IF;
END $guard$;
DO $objects$
BEGIN
 IF EXISTS (SELECT 1 FROM pg_class WHERE lower(relname) IN ('tblspcvarstatisticlog','tblspcvarlimitcontent','tblspcvardetailonline','tblspcvarfactoronline','tblspcattdetaillog')) THEN
   RAISE EXCEPTION '0146 same-name relation exists; refusing all changes';
 END IF;
END $objects$;

CREATE TABLE "YMES".tblspcvarstatisticlog (
    "spcserial" varchar(1500) NOT NULL,
    "factorserial" varchar(50),
    "qcitemno" varchar(25),
    "samplesize" numeric(5,0),
    "meanvalue" numeric(38,20),
    "maxvalue" numeric(38,20),
    "minvalue" numeric(38,20),
    "sdvalue" numeric(38,20),
    "sumvalue" numeric(38,20),
    "rangevalue" numeric(38,20),
    "createdate" timestamp without time zone,
    "lotno" varchar(50),
    "lotserial" varchar(50),
    "cp" varchar(30),
    "cpk" varchar(30),
    "loggroupserial" varchar(50),
    "ca" varchar(50),
    "squaresumvalue" varchar(30),
    CONSTRAINT pk_tblspcvarstatisticlog PRIMARY KEY (spcserial)
);

CREATE TABLE "YMES".tblspcvarlimitcontent (
    "spcserial" varchar(1500) NOT NULL,
    "spcid" numeric(2,0) NOT NULL,
    "us" varchar(15),
    "ls" varchar(15),
    "ucl" varchar(15),
    "lcl" varchar(15),
    "cl" varchar(15),
    "target" varchar(10),
    "cpkgoal" varchar(10),
    "cs" varchar(15),
    CONSTRAINT pk_tblspcvarlimitcontent PRIMARY KEY (spcserial, spcid)
);

CREATE TABLE "YMES".tblspcvardetailonline (
    "spcserial" varchar(1500) NOT NULL,
    "factorserial" varchar(50),
    "qcitemno" varchar(25) NOT NULL,
    "serialno" numeric(5,0) NOT NULL,
    "testvalue" numeric(38,20) NOT NULL,
    "createdate" timestamp without time zone NOT NULL,
    "lotserial" varchar(55),
    "memo" varchar(255),
    "componentno" varchar(50),
    "loggroupserial" varchar(50),
    "x" varchar(10),
    "y" varchar(10),
    CONSTRAINT pk_tblspcvardetailonline PRIMARY KEY (spcserial, serialno)
);

CREATE TABLE "YMES".tblspcvarfactoronline (
    "spcserial" varchar(1500) NOT NULL,
    "factorserial" varchar(50),
    "qcitemno" varchar(25) NOT NULL,
    "lotno" varchar(50),
    "lotserial" varchar(55),
    "retestlotno" varchar(55),
    "creator" varchar(10),
    "createdate" timestamp without time zone,
    "result" numeric(1,0) DEFAULT 0,
    "erfno" varchar(20),
    "excluded" numeric(1,0) DEFAULT 0,
    "groupno" varchar(25),
    "gspcserial" varchar(50),
    "loggroupserial" varchar(50),
    "shortrunserial" varchar(50),
    "memo" varchar(300),
    "memocolor" numeric(2,0) DEFAULT 0,
    "mo" varchar(61) DEFAULT '*',
    "product" varchar(61) DEFAULT '*',
    "equipment" varchar(61) DEFAULT '*',
    "br" varchar(61) DEFAULT '*',
    "customer" varchar(61) DEFAULT '*',
    "op" varchar(61) DEFAULT '*',
    "preopno" varchar(61) DEFAULT '*',
    "process" varchar(61) DEFAULT '*',
    "mtlvendor" varchar(61) DEFAULT '*',
    "eqptype" varchar(61) DEFAULT '*',
    "employee" varchar(61) DEFAULT '*',
    "material" varchar(61) DEFAULT '*',
    "line" varchar(61) DEFAULT '*',
    "version" varchar(61) DEFAULT '*',
    "mono" varchar(61) DEFAULT '*',
    "posion" varchar(61) DEFAULT '*',
    "thinkness" varchar(61) DEFAULT '*',
    "thickness" varchar(61) DEFAULT '*',
    "al_spec" varchar(61) DEFAULT '*',
    "condition" varchar(61) DEFAULT '*',
    "f_1_force" varchar(61) DEFAULT '*',
    "f_1_power" varchar(61) DEFAULT '*',
    "f_1st_time" varchar(61) DEFAULT '*',
    "f_2_force" varchar(61) DEFAULT '*',
    "f_2_power" varchar(61) DEFAULT '*',
    "f_2st_time" varchar(61) DEFAULT '*',
    "loop_height" varchar(61) DEFAULT '*',
    "wire_diameter" varchar(61) DEFAULT '*',
    "device" varchar(61) DEFAULT '*',
    "shift" varchar(61) DEFAULT '*',
    "bath_location" varchar(61) DEFAULT '*',
    "device_a" varchar(61) DEFAULT '*',
    "device_b" varchar(61) DEFAULT '*',
    "fm" varchar(61) DEFAULT '*',
    "measure_operator" varchar(61) DEFAULT '*',
    "measuring_machine" varchar(61) DEFAULT '*',
    "operator" varchar(61) DEFAULT '*',
    "position" varchar(61) DEFAULT '*',
    "substrate_material" varchar(61) DEFAULT '*',
    "state" varchar(61) DEFAULT '*',
    CONSTRAINT pk_tblspcvarfactoronline PRIMARY KEY (spcserial)
);

CREATE TABLE "YMES".tblspcattdetaillog (
    spcserial varchar(1500) NOT NULL,
    qcattspserial varchar(50),
    qcitemno varchar(25) NOT NULL,
    errorno varchar(20) NOT NULL,
    errorqty numeric(12,4) NOT NULL,
    createdate timestamp without time zone NOT NULL,
    lotserial varchar(55),
    areatype numeric(2,0) DEFAULT 2 NOT NULL,
    loggroupserial varchar(50),
    rank1 numeric(12,4) DEFAULT 0,
    rank2 numeric(12,4) DEFAULT 0,
    rank3 numeric(12,4) DEFAULT 0,
    rank4 numeric(12,4) DEFAULT 0,
    CONSTRAINT n_tblspcattdetaillog_07 CHECK (rank1 IS NOT NULL),
    CONSTRAINT n_tblspcattdetaillog_08 CHECK (rank2 IS NOT NULL),
    CONSTRAINT n_tblspcattdetaillog_09 CHECK (rank3 IS NOT NULL),
    CONSTRAINT n_tblspcattdetaillog_10 CHECK (rank4 IS NOT NULL),
    CONSTRAINT pk_tblspcattdetaillog PRIMARY KEY (spcserial,errorno,areatype)
);

CREATE INDEX i_tblspcvarstatisticlog_01 ON "YMES".tblspcvarstatisticlog (lotserial);

CREATE INDEX i_tblspcvardetailonline_01 ON "YMES".tblspcvardetailonline (lotserial);

CREATE INDEX i_tblspcvardetailonline_02 ON "YMES".tblspcvardetailonline (factorserial);

CREATE INDEX i_tblspcvardetailonline_03 ON "YMES".tblspcvardetailonline (qcitemno);

CREATE INDEX i_tblspcvarfactoronline_01 ON "YMES".tblspcvarfactoronline (factorserial);

CREATE INDEX i_tblspcvarfactoronline_02 ON "YMES".tblspcvarfactoronline (qcitemno);

CREATE INDEX i_tblspcvarfactoronline_03 ON "YMES".tblspcvarfactoronline (lotserial);

CREATE INDEX i_tblspcattdetaillog_01 ON "YMES".tblspcattdetaillog (lotserial);
DO $verify$
DECLARE r oid; name text; n int; expected_indexes int; has_rows boolean;
BEGIN
 FOR name,expected_indexes IN SELECT * FROM (VALUES
   ('tblspcvarstatisticlog',2),('tblspcvarlimitcontent',1),
   ('tblspcvardetailonline',4),('tblspcvarfactoronline',4),('tblspcattdetaillog',2)
 ) AS x(name,expected_indexes) LOOP
   r := to_regclass(format('%I.%I','YMES',name));
   IF r IS NULL OR (SELECT relkind <> 'r' OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
      OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> expected_indexes
      OR (SELECT count(*) FROM pg_index WHERE indrelid=r AND indisprimary AND indisvalid AND indisready) <> 1
      OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
      OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
      OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
      OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
      RAISE EXCEPTION '0146 unexpected structure, ownership or privileges for %', name;
   END IF;
   EXECUTE format('SELECT EXISTS (SELECT 1 FROM %s LIMIT 1)',r::regclass) INTO has_rows;
   IF has_rows THEN RAISE EXCEPTION '0146 unexpected data in %',name; END IF;
 END LOOP;
END $verify$;
COMMIT;
