-- WP112: create only the source-backed local MESTEST order/operation lookup table.
-- Reference: mestest_wip_wp112_xx_tbloemo_os_bu1_{source_ddl,metadata}.sql/txt.
-- These ten Oracle VARCHAR2 columns explicitly use CHAR semantics.
-- This does not create, represent, or connect to external THSAP tables.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP112:0148', 0));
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
    RAISE EXCEPTION '0148 wrong database, cluster, user, encoding, version, or schema';
  END IF;
  IF EXISTS (SELECT 1 FROM pg_class WHERE lower(relname) IN ('xx_tbloemo_os_bu1','xxtbloemo_os_bu1')) THEN
    RAISE EXCEPTION '0148 existing same-name or alias relation; refusing create';
  END IF;
END $guard$;

CREATE TABLE "YMES".xx_tbloemo_os_bu1 (
  mandt varchar(3) NOT NULL,
  werks varchar(4) NOT NULL,
  aufnr varchar(12) NOT NULL,
  vornr varchar(4) NOT NULL,
  opno varchar(20),
  ltxa1 varchar(40),
  steus varchar(4),
  banfn varchar(10),
  bnfpo varchar(5),
  meinh varchar(3),
  CONSTRAINT xx_tbloemo_os_bu1_pk PRIMARY KEY (mandt, werks, aufnr, vornr)
);
COMMENT ON TABLE "YMES".xx_tbloemo_os_bu1 IS 'MES Oracle source: MESTEST.XX_TBLOEMO_OS_BU1 (WP112, migration 0148)';

DO $verify$
DECLARE r oid := to_regclass('"YMES".xx_tbloemo_os_bu1');
        actual_names text[]; actual_types text[]; actual_required boolean[];
BEGIN
 IF r IS NULL THEN RAISE EXCEPTION '0148 source table missing'; END IF;
 SELECT array_agg(a.attname::text ORDER BY a.attnum),
        array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),
        array_agg(a.attnotnull ORDER BY a.attnum)
 INTO actual_names,actual_types,actual_required
 FROM pg_attribute a WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
 IF actual_names IS DISTINCT FROM ARRAY['mandt','werks','aufnr','vornr','opno','ltxa1','steus','banfn','bnfpo','meinh']::text[]
    OR actual_types IS DISTINCT FROM ARRAY['character varying(3)','character varying(4)','character varying(12)','character varying(4)','character varying(20)','character varying(40)','character varying(4)','character varying(10)','character varying(5)','character varying(3)']::text[]
    OR actual_required IS DISTINCT FROM ARRAY[true,true,true,true,false,false,false,false,false,false]::boolean[]
    OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r)
    OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.XX_TBLOEMO_OS_BU1 (WP112, migration 0148)'
    OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
    OR (SELECT relowner FROM pg_class WHERE oid=r) <> (SELECT oid FROM pg_roles WHERE rolname='postgres')
    OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 1
    OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (mandt, werks, aufnr, vornr)'
    OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
    OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
    OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
    OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
    OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
    OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
    OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
   RAISE EXCEPTION '0148 table structure, ownership or privileges differ';
 END IF;
END $verify$;
COMMIT;
