-- WP601 source tables missing from the live YMES schema as audited on 2026-11-29.
-- Definitions are copied from the reviewed MESTEST PostgreSQL CREATE-only reference.
-- TBLWIPMOLINEPACKRELATION already exists and is deliberately left untouched.
-- No app DML access is granted; API permissions will be added only with the verified domain contract.
BEGIN;

DO $guard$
DECLARE
    object_name text;
    relation_oid oid;
    actual_columns text;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_catalog.pg_namespace WHERE nspname='YMES') THEN
        RAISE EXCEPTION 'YMES schema is missing; refusing WP601 migration';
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app') THEN
        RAISE EXCEPTION 'ymes_app role is missing; refusing WP601 migration';
    END IF;
    IF NOT has_schema_privilege('ymes_app','YMES','USAGE') THEN
        RAISE EXCEPTION 'ymes_app lacks YMES schema USAGE; refusing WP601 migration';
    END IF;

    SELECT c.oid INTO relation_oid
    FROM pg_catalog.pg_class c
    JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
    WHERE n.nspname='YMES' AND c.relname='tblwipmolinepackrelation' AND c.relkind='r';
    IF relation_oid IS NULL THEN
        RAISE EXCEPTION 'YMES.tblwipmolinepackrelation is missing; refusing WP601 migration';
    END IF;
    SELECT string_agg(
        format('%s:%s:%s:%s:%s:%s', column_name, data_type,
            coalesce(character_maximum_length::text,'-'),
            coalesce(numeric_precision::text,'-'),
            coalesce(numeric_scale::text,'-'), is_nullable),
        ',' ORDER BY ordinal_position)
    INTO actual_columns
    FROM information_schema.columns
    WHERE table_schema='YMES' AND table_name='tblwipmolinepackrelation';
    IF actual_columns IS DISTINCT FROM 'from_packingno:character varying:50:-:-:NO,from_packinglevel:numeric:-:1:0:NO,to_packingno:character varying:50:-:-:NO,to_packinglevel:numeric:-:1:0:NO,mono:character varying:50:-:-:YES' THEN
        RAISE EXCEPTION 'YMES.tblwipmolinepackrelation does not match the audited WP601 source columns';
    END IF;
    IF EXISTS (SELECT 1 FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype IN ('p','u','f')) THEN
        RAISE EXCEPTION 'YMES.tblwipmolinepackrelation has an unexpected PK, unique or foreign-key constraint';
    END IF;
    IF (SELECT count(*) FROM pg_catalog.pg_index WHERE indrelid=relation_oid) <> 2
       OR NOT EXISTS (
            SELECT 1 FROM pg_catalog.pg_index i
            JOIN pg_catalog.pg_class ix ON ix.oid=i.indexrelid
            WHERE i.indrelid=relation_oid AND ix.relname='i_tblwipmolinepackrelation_01'
              AND NOT i.indisunique AND pg_catalog.pg_get_indexdef(i.indexrelid) LIKE '%(to_packingno)')
       OR NOT EXISTS (
            SELECT 1 FROM pg_catalog.pg_index i
            JOIN pg_catalog.pg_class ix ON ix.oid=i.indexrelid
            WHERE i.indrelid=relation_oid AND ix.relname='i_tblwipmolinepackrelation_02'
              AND NOT i.indisunique AND pg_catalog.pg_get_indexdef(i.indexrelid) LIKE '%(from_packingno)') THEN
        RAISE EXCEPTION 'YMES.tblwipmolinepackrelation indexes differ from the audited WP601 source';
    END IF;
    IF NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION 'YMES.tblwipmolinepackrelation ACL differs from the audited read-only baseline';
    END IF;

    FOREACH object_name IN ARRAY ARRAY[
        'tblwipmolinepackl1',
        'tblwipmolinepackl2',
        'tblwipmolinepackl3',
        'tblwipmolinepackl4',
        'tblwipmolinepackl5',
        'tblwipmolinepackl6',
        'tblwipmolinepackl1detail',
        'tblwipmolinepackl2detail',
        'tblwipmolinepackl3detail',
        'tblwipmolinepackl4detail',
        'tblwipmolinepackl5detail',
        'tblwipmolinepackl6detail',
        'tblinvpackstate',
        'tblinvpacklog',
        'tblinvpackmergelog',
        'tblwipsmstate',
        'tblwipmolinepackconfig',
        'tblwipmolinepacklabelprinter'
    ] LOOP
        IF to_regclass(format('%I.%I','YMES',object_name)) IS NOT NULL THEN
            RAISE EXCEPTION 'YMES.% already exists; refusing WP601 migration', object_name;
        END IF;
        IF EXISTS (
            SELECT 1
            FROM pg_catalog.pg_class c
            JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
            WHERE lower(c.relname)=object_name
              AND n.nspname<>'YMES'
              AND c.relkind IN ('r','p','v','m','f','S')
        ) THEN
            RAISE EXCEPTION 'An object named % exists outside YMES; compare it before migrating', object_name;
        END IF;
    END LOOP;
END
$guard$;
CREATE TABLE "YMES".tblwipmolinepackl1 (
  l1_packingno varchar(50) NOT NULL,
  l1_packingname varchar(50) NOT NULL,
  pdlineno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  closeflag numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  labelprintid varchar(50),
  PRIMARY KEY (l1_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl1 IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL1 (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl2 (
  l2_packingno varchar(50) NOT NULL,
  l2_packingname varchar(50) NOT NULL,
  pdlineno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  closeflag numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  labelprintid varchar(50),
  PRIMARY KEY (l2_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl2 IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL2 (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl3 (
  l3_packingno varchar(50) NOT NULL,
  l3_packingname varchar(50) NOT NULL,
  pdlineno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  closeflag numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  labelprintid varchar(50),
  PRIMARY KEY (l3_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl3 IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL3 (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl4 (
  l4_packingno varchar(50) NOT NULL,
  l4_packingname varchar(50) NOT NULL,
  pdlineno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  closeflag numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  labelprintid varchar(50),
  PRIMARY KEY (l4_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl4 IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL4 (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl5 (
  l5_packingno varchar(50) NOT NULL,
  l5_packingname varchar(50) NOT NULL,
  pdlineno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  closeflag numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  labelprintid varchar(50),
  PRIMARY KEY (l5_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl5 IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL5 (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl6 (
  l6_packingno varchar(50) NOT NULL,
  l6_packingname varchar(50) NOT NULL,
  pdlineno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  closeflag numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  labelprintid varchar(50),
  PRIMARY KEY (l6_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl6 IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL6 (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl1detail (
  l1_packingno varchar(50) NOT NULL,
  lotno varchar(50) NOT NULL,
  packqty numeric(12,4) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (l1_packingno,lotno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl1detail IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL1DETAIL (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl2detail (
  l2_packingno varchar(50) NOT NULL,
  from_packingno varchar(50) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (l2_packingno,from_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl2detail IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL2DETAIL (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl3detail (
  l3_packingno varchar(50) NOT NULL,
  from_packingno varchar(50) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (l3_packingno,from_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl3detail IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL3DETAIL (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl4detail (
  l4_packingno varchar(50) NOT NULL,
  from_packingno varchar(50) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (l4_packingno,from_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl4detail IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL4DETAIL (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl5detail (
  l5_packingno varchar(50) NOT NULL,
  from_packingno varchar(50) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (l5_packingno,from_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl5detail IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL5DETAIL (WP601)';

CREATE TABLE "YMES".tblwipmolinepackl6detail (
  l6_packingno varchar(50) NOT NULL,
  from_packingno varchar(50) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (l6_packingno,from_packingno)
);

COMMENT ON TABLE "YMES".tblwipmolinepackl6detail IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKL6DETAIL (WP601)';

CREATE TABLE "YMES".tblinvpackstate (
  mono varchar(50) NOT NULL,
  lotno varchar(50) NOT NULL,
  l1_packingno varchar(50) NOT NULL,
  l1_name varchar(50),
  l2_packingno varchar(50),
  l2_name varchar(50),
  l3_packingno varchar(50),
  l3_name varchar(50),
  l4_packingno varchar(50),
  l4_name varchar(50),
  l5_packingno varchar(50),
  l5_name varchar(50),
  l6_packingno varchar(50),
  l6_name varchar(50),
  pkgqty numeric(12,4) NOT NULL,
  l1_opno varchar(20) NOT NULL,
  l1_nodeid varchar(50) NOT NULL,
  l1_pkgtype numeric(1,0) NOT NULL,
  l2_opno varchar(20),
  l2_nodeid varchar(50),
  l2_pkgtype numeric(1,0),
  l3_opno varchar(20),
  l3_nodeid varchar(50),
  l3_pkgtype numeric(1,0),
  l4_opno varchar(20),
  l4_nodeid varchar(50),
  l4_pkgtype numeric(1,0),
  l5_opno varchar(20),
  l5_nodeid varchar(50),
  l5_pkgtype numeric(1,0),
  l6_opno varchar(20),
  l6_nodeid varchar(50),
  l6_pkgtype numeric(1,0),
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  reviser varchar(10),
  revisedate timestamp without time zone,
  PRIMARY KEY (lotno)
);

COMMENT ON TABLE "YMES".tblinvpackstate IS 'MES Oracle source: MESTEST.TBLINVPACKSTATE (WP601)';

CREATE TABLE "YMES".tblinvpacklog (
  serialno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  lotno varchar(50) NOT NULL,
  l1_packingno varchar(50) NOT NULL,
  l1_name varchar(50),
  l2_packingno varchar(50),
  l2_name varchar(50),
  l3_packingno varchar(50),
  l3_name varchar(50),
  l4_packingno varchar(50),
  l4_name varchar(50),
  l5_packingno varchar(50),
  l5_name varchar(50),
  l6_packingno varchar(50),
  l6_name varchar(50),
  pkgqty numeric(12,4) NOT NULL,
  l1_opno varchar(20) NOT NULL,
  l1_nodeid varchar(50),
  l1_pkgtype numeric(1,0) NOT NULL,
  l2_opno varchar(20),
  l2_nodeid varchar(50),
  l2_pkgtype numeric(1,0),
  l3_opno varchar(20),
  l3_nodeid varchar(50),
  l3_pkgtype numeric(1,0),
  l4_opno varchar(20),
  l4_nodeid varchar(50),
  l4_pkgtype numeric(1,0),
  l5_opno varchar(20),
  l5_nodeid varchar(50),
  l5_pkgtype numeric(1,0),
  l6_opno varchar(20),
  l6_nodeid varchar(50),
  l6_pkgtype numeric(1,0),
  eventaction numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (serialno)
);

COMMENT ON TABLE "YMES".tblinvpacklog IS 'MES Oracle source: MESTEST.TBLINVPACKLOG (WP601)';

CREATE TABLE "YMES".tblinvpackmergelog (
  mono varchar(50) NOT NULL,
  frompacklevel numeric(1,0) NOT NULL,
  frompackno varchar(50) NOT NULL,
  frompackname varchar(50) NOT NULL,
  frompackopno varchar(20) NOT NULL,
  frompacktype numeric(1,0) NOT NULL,
  frompackqty numeric(12,4) NOT NULL,
  topacklevel numeric(1,0) NOT NULL,
  topackno varchar(50) NOT NULL,
  topackname varchar(50) NOT NULL,
  topackopno varchar(20) NOT NULL,
  topacktype numeric(1,0) NOT NULL,
  topackqty numeric(12,4) NOT NULL,
  action numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL
);

COMMENT ON TABLE "YMES".tblinvpackmergelog IS 'MES Oracle source: MESTEST.TBLINVPACKMERGELOG (WP601)';

CREATE TABLE "YMES".tblwipsmstate (
  lotno varchar(50) NOT NULL,
  fromlotno varchar(50) NOT NULL,
  frombaselotno varchar(50) NOT NULL,
  fromlotserial varchar(55) NOT NULL,
  fromlotqty numeric(12,4) NOT NULL,
  fromscrapqty numeric(12,4) NOT NULL,
  fromotherqty numeric(12,4) NOT NULL,
  tolotno varchar(50) NOT NULL,
  tobaselotno varchar(50) NOT NULL,
  tolotserial varchar(55) NOT NULL,
  tolotqty numeric(12,4) NOT NULL,
  toscrapqty numeric(12,4) NOT NULL,
  tootherqty numeric(12,4) NOT NULL,
  reflotno varchar(50) NOT NULL,
  majorlot numeric(1,0) NOT NULL,
  smtype numeric(2,0) NOT NULL,
  eventtime timestamp without time zone NOT NULL,
  erpflag numeric(1,0) NOT NULL,
  closeflag numeric(1,0) DEFAULT 0,
  PRIMARY KEY (lotno,fromlotno,tolotno,eventtime)
);

COMMENT ON TABLE "YMES".tblwipsmstate IS 'MES Oracle source: MESTEST.TBLWIPSMSTATE (WP601)';

CREATE TABLE "YMES".tblwipmolinepackconfig (
  computername varchar(50) NOT NULL,
  pdlineno varchar(50) NOT NULL,
  mono varchar(50) NOT NULL,
  l1_packflag numeric(1,0) NOT NULL,
  l2_packflag numeric(1,0) NOT NULL,
  l3_packflag numeric(1,0) NOT NULL,
  l4_packflag numeric(1,0) NOT NULL,
  l5_packflag numeric(1,0) NOT NULL,
  l6_packflag numeric(1,0) NOT NULL,
  creator varchar(10) NOT NULL,
  createdate timestamp without time zone NOT NULL,
  PRIMARY KEY (computername)
);

COMMENT ON TABLE "YMES".tblwipmolinepackconfig IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKCONFIG (WP601)';

CREATE TABLE "YMES".tblwipmolinepacklabelprinter (
  computername varchar(50) NOT NULL,
  packinglevel numeric(1,0) NOT NULL,
  labeltype varchar(5) NOT NULL,
  printername varchar(100) NOT NULL,
  PRIMARY KEY (computername,labeltype)
);

COMMENT ON TABLE "YMES".tblwipmolinepacklabelprinter IS 'MES Oracle source: MESTEST.TBLWIPMOLINEPACKLABELPRINTER (WP601)';

REVOKE ALL ON "YMES".tblwipmolinepackl1 FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl2 FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl3 FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl4 FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl5 FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl6 FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl1detail FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl2detail FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl3detail FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl4detail FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl5detail FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackl6detail FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblinvpackstate FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblinvpacklog FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblinvpackmergelog FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipsmstate FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepackconfig FROM PUBLIC, ymes_app;
REVOKE ALL ON "YMES".tblwipmolinepacklabelprinter FROM PUBLIC, ymes_app;

COMMIT;
