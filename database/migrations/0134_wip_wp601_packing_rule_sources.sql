-- WP601 rule lookup source dependencies from reviewed MESTEST PostgreSQL CREATE-only references.
-- Creates only the missing MO basis and product-to-rule map tables; grants SELECT only.
-- Does not create or grant access to printer/config, accessory, or label tables.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0134', 0));

DO $guard$
DECLARE
    relation_oid oid;
    object_name text;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0134 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;

    relation_oid := to_regclass('"YMES".tblprdpackingrulebasis');
    IF relation_oid IS NULL
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 41
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (packingruleno, packingruleversion)'
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION 'YMES.tblprdpackingrulebasis or its SELECT-only privilege differs from the audited source';
    END IF;

    FOREACH object_name IN ARRAY ARRAY['tbloemobasis','tblprdpackingrulemap'] LOOP
        IF EXISTS (
            SELECT 1 FROM pg_catalog.pg_class c
            JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
            WHERE c.relname=object_name AND c.relkind IN ('r','p','v','m','f','S')
        ) THEN
            RAISE EXCEPTION 'Object % already exists in a schema; refusing WP601 migration', object_name;
        END IF;
    END LOOP;
    IF EXISTS (
        SELECT 1 FROM pg_catalog.pg_class c
        JOIN pg_catalog.pg_namespace n ON n.oid=c.relnamespace
        WHERE c.relname='i_tbloemobasis_01' AND c.relkind='i'
    ) THEN
        RAISE EXCEPTION 'Index i_tbloemobasis_01 already exists in a schema; refusing WP601 migration';
    END IF;
END
$guard$;

CREATE TABLE "YMES".tblprdpackingrulemap (
    productno varchar(50) NOT NULL,
    productversion varchar(5) NOT NULL,
    packingruleno varchar(50) NOT NULL,
    packingruleversion varchar(5) NOT NULL,
    creator varchar(10) NOT NULL,
    createdate timestamp(0) without time zone NOT NULL,
    datastamp numeric(11,0) DEFAULT 0,
    reviser varchar(10),
    revisedate timestamp(0) without time zone,
    CONSTRAINT pk_tblprdpackingrulemap PRIMARY KEY (productno, productversion)
);
COMMENT ON TABLE "YMES".tblprdpackingrulemap IS 'MES Oracle source: MESTEST.TBLPRDPACKINGRULEMAP (PD113)';

CREATE TABLE "YMES".tbloemobasis

(
	mono varchar(50) NOT NULL,
	rono varchar(25) NOT NULL,
	itemno numeric(2,0) NOT NULL,
	mostate numeric(2,0) NOT NULL,
	moqty numeric(12,4) NOT NULL,
	productno varchar(50) NOT NULL,
	productversion varchar(5),
	priority numeric(2,0) DEFAULT 0 NOT NULL,
	planfinishdate timestamp,
	belongtomono varchar(50) NOT NULL,
	description varchar(1000),
	creator varchar(10),
	createdate timestamp,
	issuestate numeric(1,0) DEFAULT 0 NOT NULL,
	unreleaselotqty numeric(12,4) NOT NULL,
	mounitno varchar(30) NOT NULL,
	lotserial varchar(55),
	motypeno numeric(2,0) NOT NULL,
	mosource numeric(2,0),
	engno varchar(30) DEFAULT 'N/A' NOT NULL,
	engversion varchar(3) DEFAULT 'N/A' NOT NULL,
	customerno varchar(50),
	incomingkey varchar(55),
	customerlotno varchar(50),
	componentfrominv numeric(1,0) DEFAULT 0,
	factoryno varchar(20) DEFAULT 'N/A' NOT NULL,
	returnno varchar(20) DEFAULT 'N/A',
	orgmostate numeric(2,0),
	moclosedate timestamp,
	planstartdate timestamp,
	actualstartdate timestamp,
	actualfinishdate timestamp,
	erpmolineno varchar(50),
	moclass varchar(10),
	user_defined01 varchar(255),
	user_defined02 varchar(255),
	user_defined03 varchar(255),
	user_defined04 varchar(255),
	user_defined05 varchar(255),
	user_defined06 varchar(255),
	user_defined07 varchar(255),
	user_defined08 varchar(255),
	user_defined09 varchar(255),
	user_defined10 varchar(255),
	user_defined11 numeric(23,8),
	user_defined12 numeric(23,8),
	user_defined13 numeric(23,8),
	user_defined14 numeric(23,8),
	user_defined15 numeric(23,8),
	user_defined16 numeric(23,8),
	user_defined17 numeric(23,8),
	user_defined18 numeric(23,8),
	user_defined19 numeric(23,8),
	user_defined20 numeric(23,8),
	user_defined21 timestamp,
	user_defined22 timestamp,
	user_defined23 timestamp,
	user_defined24 timestamp,
	user_defined25 timestamp,
	user_defined26 timestamp,
	user_defined27 timestamp,
	user_defined28 timestamp,
	user_defined29 timestamp,
	user_defined30 timestamp,
	user_defined31 varchar(255),
	user_defined32 varchar(255),
	user_defined33 numeric(23,8),
	user_defined34 numeric(23,8),
	stockinlotno varchar(50),
	fromerp numeric(1,0),
	s_wafersource numeric(1,0) DEFAULT 0,
	mofinishqty numeric(12,4),
	mofinishunitno varchar(30),
	moprocesstype varchar(10),
	wafersoucetype numeric(1,0),
	reviser varchar(10),
	revisedate timestamp,
	datastamp numeric(11,0) DEFAULT 0,
	sap_werks varchar(4),
	sap_ktext varchar(40),
	sap_pcsqty numeric(13,3),
	sap_argqty numeric(5,0),
	sap_prdqty numeric(13,3),
	sap_closestatus varchar(1),
	sap_fiskn varchar(10),
	sap_fistxt varchar(30),
	sap_kdmat varchar(35),
	sap_zkdmat_ii varchar(100),
	sap_plnal varchar(2),
	sap_dispo varchar(4),
	sap_erdat varchar(8),
	sap_ftrmi varchar(8),
	sap_paenr varchar(12),
	sap_saenr varchar(12),
	sap_getdat timestamp,
	sap_crtusr varchar(12),
	sap_plnnr varchar(8),
	sap_auart varchar(4),
	sap_auarttxt varchar(40),
	sap_verid varchar(4),
	sap_vertxt varchar(40),
	sap_text_dis varchar(18),
	inlkessfileno varchar(50),
	sap_zzsource_device varchar(70),
	sap_zzwafer_id varchar(70),
	sap_zcustver varchar(30),
	sap_zzwo_no varchar(35),
	sap_zzwafer_qty numeric(5,0),
	sap_zzext_lot varchar(70),
	xx_assign_bin varchar(20),
	sap_assign_bin varchar(20),
	xx_device varchar(120),
	xx_cust_device varchar(120),
	xx_sync_status varchar(1),
	xx_sys_remark varchar(100),
	ris_customergroup varchar(10),
	xx_original_lot varchar(70),
	sap_zzcust_lot varchar(70),
	 CONSTRAINT pk_tbloemobasis PRIMARY KEY (mono)
);
CREATE INDEX i_tbloemobasis_01 ON "YMES".tbloemobasis (belongtomono);
COMMENT ON TABLE "YMES".tbloemobasis IS 'MES Oracle source: MESTEST.TBLOEMOBASIS (OE201)';

GRANT SELECT ON TABLE "YMES".tblprdpackingrulemap, "YMES".tbloemobasis TO ymes_app;

DO $verify$
DECLARE
    relation_oid oid;
BEGIN
    relation_oid := to_regclass('"YMES".tblprdpackingrulemap');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLPRDPACKINGRULEMAP (PD113)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 9
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (productno, productversion)'
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE') THEN
        RAISE EXCEPTION '0134 did not establish the audited map schema and SELECT-only grant';
    END IF;

    relation_oid := to_regclass('"YMES".tbloemobasis');
    IF relation_oid IS NULL
       OR obj_description(relation_oid,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBLOEMOBASIS (OE201)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=relation_oid AND attnum>0 AND NOT attisdropped) <> 118
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=relation_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (mono)'
       OR NOT has_table_privilege('ymes_app',relation_oid,'SELECT')
       OR has_table_privilege('ymes_app',relation_oid,'INSERT')
       OR has_table_privilege('ymes_app',relation_oid,'UPDATE')
       OR has_table_privilege('ymes_app',relation_oid,'DELETE')
       OR to_regclass('"YMES".i_tbloemobasis_01') IS NULL THEN
        RAISE EXCEPTION '0134 did not establish the audited MO basis schema, index, and SELECT-only grant';
    END IF;
END
$verify$;

COMMIT;
