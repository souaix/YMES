-- WP626-628: four source tables absent from YMES, structure only; no app grants or business rows.
-- Source: database/reference/mestest_wip_wp626_wp627_wp628_{source_ddl,metadata,create}.sql/txt.
-- Existing tblwipgoodbinstate from migration 0074 must remain untouched.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP-ERP:0142', 0));
DO $guard$
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('port') <> '5432'
       OR current_setting('data_directory') <> '/var/lib/postgresql/14/main'
       OR (SELECT system_identifier FROM pg_control_system()) <> 7483802566828922547
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off'
       OR to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_roles WHERE rolname='ymes_app') THEN
        RAISE EXCEPTION '0142 wrong database, cluster, user, version, or schema';
    END IF;
END $guard$;
DO $objects$
BEGIN
 IF EXISTS (SELECT 1 FROM pg_class WHERE lower(relname) IN ('tblinvfgdinbin','tblinvscrinventory','tblinvscrinventorycomponent','tblinvscrinventoryfailbin')) THEN
   RAISE EXCEPTION '0142 found existing same-name relation; refusing create';
 END IF;
END $objects$;

CREATE TABLE "YMES".tblinvfgdinbin (
    fgdinno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    bin1 numeric(22,0),
    bin2 numeric(22,0),
    bin3 numeric(22,0),
    bin4 numeric(22,0),
    bin5 numeric(22,0),
    bin6 numeric(22,0),
    bin7 numeric(22,0),
    bin8 numeric(22,0),
    CONSTRAINT pk_tblinvfgdinbin PRIMARY KEY (fgdinno, lotno)
);
COMMENT ON TABLE "YMES".tblinvfgdinbin IS 'MES Oracle source: MESTEST.TBLINVFGDINBIN (WP626-628, migration 0142)';

CREATE TABLE "YMES".tblinvscrinventory (
    inventoryno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    lotserial varchar(55) NOT NULL,
    opno varchar(20) NOT NULL,
    scrapqty numeric(12,4) DEFAULT 0,
    lossqty numeric(12,4) DEFAULT 0,
    unitno varchar(30) NOT NULL,
    inputdate timestamp without time zone,
    baselotno varchar(50) NOT NULL,
    xx_scrapstate varchar(50) NOT NULL DEFAULT ' ',
    CONSTRAINT pk_tblinvscrinventory PRIMARY KEY (inventoryno, lotserial)
);
COMMENT ON TABLE "YMES".tblinvscrinventory IS 'MES Oracle source: MESTEST.TBLINVSCRINVENTORY (WP626-628, migration 0142)';

CREATE TABLE "YMES".tblinvscrinventorycomponent (
    inventoryno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    lotserial varchar(55) NOT NULL,
    componentno varchar(50) NOT NULL,
    scrapqty numeric(12,4) DEFAULT 0,
    goodqty numeric(12,4) DEFAULT 0,
    unitno varchar(30) NOT NULL,
    bookingflag numeric(1,0) DEFAULT 0,
    CONSTRAINT pk_tblinvscrinventorycomponent PRIMARY KEY (inventoryno, lotserial, componentno)
);
COMMENT ON TABLE "YMES".tblinvscrinventorycomponent IS 'MES Oracle source: MESTEST.TBLINVSCRINVENTORYCOMPONENT (WP626-628, migration 0142)';

CREATE TABLE "YMES".tblinvscrinventoryfailbin (
    inventoryno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    lotserial varchar(55) NOT NULL,
    bin1 numeric(6,0) DEFAULT 0,
    bin2 numeric(6,0) DEFAULT 0,
    bin3 numeric(6,0) DEFAULT 0,
    bin4 numeric(6,0) DEFAULT 0,
    bin5 numeric(6,0) DEFAULT 0,
    bin6 numeric(6,0) DEFAULT 0,
    bin7 numeric(6,0) DEFAULT 0,
    bin8 numeric(6,0) DEFAULT 0,
    CONSTRAINT pk_tblinvscrinventoryfailbin PRIMARY KEY (inventoryno, lotserial)
);
COMMENT ON TABLE "YMES".tblinvscrinventoryfailbin IS 'MES Oracle source: MESTEST.TBLINVSCRINVENTORYFAILBIN (WP626-628, migration 0142)';

CREATE OR REPLACE FUNCTION pg_temp.verify_wp_erp_0142(require_empty boolean) RETURNS void LANGUAGE plpgsql AS $verify$
DECLARE spec record; r oid; actual_names text[]; actual_types text[]; actual_required boolean[]; actual_defaults text[]; has_rows boolean;
BEGIN
 FOR spec IN SELECT * FROM (VALUES
    ('tblinvfgdinbin', ARRAY['fgdinno','lotno','bin1','bin2','bin3','bin4','bin5','bin6','bin7','bin8']::text[], ARRAY['character varying(20)','character varying(50)','numeric(22,0)','numeric(22,0)','numeric(22,0)','numeric(22,0)','numeric(22,0)','numeric(22,0)','numeric(22,0)','numeric(22,0)']::text[], ARRAY[true,true,false,false,false,false,false,false,false,false]::boolean[], ARRAY[NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL,NULL]::text[], 'PRIMARY KEY (fgdinno, lotno)', 'MES Oracle source: MESTEST.TBLINVFGDINBIN (WP626-628, migration 0142)'),
    ('tblinvscrinventory', ARRAY['inventoryno','lotno','lotserial','opno','scrapqty','lossqty','unitno','inputdate','baselotno','xx_scrapstate']::text[], ARRAY['character varying(20)','character varying(50)','character varying(55)','character varying(20)','numeric(12,4)','numeric(12,4)','character varying(30)','timestamp without time zone','character varying(50)','character varying(50)']::text[], ARRAY[true,true,true,true,false,false,true,false,true,true]::boolean[], ARRAY[NULL,NULL,NULL,NULL,'0','0',NULL,NULL,NULL,''' ''::character varying']::text[], 'PRIMARY KEY (inventoryno, lotserial)', 'MES Oracle source: MESTEST.TBLINVSCRINVENTORY (WP626-628, migration 0142)'),
    ('tblinvscrinventorycomponent', ARRAY['inventoryno','lotno','lotserial','componentno','scrapqty','goodqty','unitno','bookingflag']::text[], ARRAY['character varying(20)','character varying(50)','character varying(55)','character varying(50)','numeric(12,4)','numeric(12,4)','character varying(30)','numeric(1,0)']::text[], ARRAY[true,true,true,true,false,false,true,false]::boolean[], ARRAY[NULL,NULL,NULL,NULL,'0','0',NULL,'0']::text[], 'PRIMARY KEY (inventoryno, lotserial, componentno)', 'MES Oracle source: MESTEST.TBLINVSCRINVENTORYCOMPONENT (WP626-628, migration 0142)'),
    ('tblinvscrinventoryfailbin', ARRAY['inventoryno','lotno','lotserial','bin1','bin2','bin3','bin4','bin5','bin6','bin7','bin8']::text[], ARRAY['character varying(20)','character varying(50)','character varying(55)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)']::text[], ARRAY[true,true,true,false,false,false,false,false,false,false,false]::boolean[], ARRAY[NULL,NULL,NULL,'0','0','0','0','0','0','0','0']::text[], 'PRIMARY KEY (inventoryno, lotserial)', 'MES Oracle source: MESTEST.TBLINVSCRINVENTORYFAILBIN (WP626-628, migration 0142)')
 ) AS s(name,names,types,required,defaults,pk,marker) LOOP
    r := to_regclass(format('%I.%I','YMES',spec.name));
    IF r IS NULL THEN RAISE EXCEPTION '0142 table missing: %',spec.name; END IF;
    SELECT array_agg(a.attname::text ORDER BY a.attnum),
           array_agg(format_type(a.atttypid,a.atttypmod) ORDER BY a.attnum),
           array_agg(a.attnotnull ORDER BY a.attnum),
           array_agg(pg_get_expr(d.adbin,d.adrelid) ORDER BY a.attnum)
      INTO actual_names,actual_types,actual_required,actual_defaults
      FROM pg_attribute a LEFT JOIN pg_attrdef d ON d.adrelid=a.attrelid AND d.adnum=a.attnum
     WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped;
    IF actual_names IS DISTINCT FROM spec.names OR actual_types IS DISTINCT FROM spec.types
       OR actual_required IS DISTINCT FROM spec.required OR actual_defaults IS DISTINCT FROM spec.defaults
       OR obj_description(r,'pg_class') IS DISTINCT FROM spec.marker
       OR (SELECT relkind FROM pg_class WHERE oid=r) <> 'r'
       OR (SELECT relpersistence FROM pg_class WHERE oid=r) <> 'p'
       OR (SELECT relrowsecurity OR relforcerowsecurity OR relispartition FROM pg_class WHERE oid=r)
       OR (SELECT reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') FROM pg_class WHERE oid=r)
       OR (SELECT relowner FROM pg_class WHERE oid=r) <> (SELECT oid FROM pg_roles WHERE rolname='postgres')
       OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 1
       OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM spec.pk
       OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
       OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid
                      WHERE i.indrelid=r AND i.indisprimary AND i.indisunique
                        AND i.indisvalid AND i.indisready AND ix.relname='pk_' || spec.name)
       OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
       OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
       OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
       OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
       OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
       OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid
                  WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped
                    AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1
                         OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation
                         OR col_description(r,a.attnum) IS NOT NULL))
       OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
       OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
      RAISE EXCEPTION '0142 table structure, ownership or privileges differ: %',spec.name;
    END IF;
    IF require_empty THEN
       EXECUTE format('SELECT EXISTS (SELECT 1 FROM %I.%I LIMIT 1)','YMES',spec.name) INTO has_rows;
       IF has_rows THEN RAISE EXCEPTION '0142 table nonempty: %',spec.name; END IF;
    END IF;
 END LOOP;
END $verify$;
SELECT pg_temp.verify_wp_erp_0142(true);
COMMIT;
