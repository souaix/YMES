-- WPP06/WPP07: eight missing MAP source tables; no application grants or business data.
-- Source: database/reference/mestest_wip_wpp07_bump_map_{source_ddl,metadata,create}.
-- Oracle VARCHAR2 BYTE length is enforced in UTF8 via octet_length constraints.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SET LOCAL search_path = pg_catalog, pg_temp;
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WPP07:0145',0));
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
   RAISE EXCEPTION '0145 wrong database, cluster, user, encoding, version, or schema';
 END IF;
END $guard$;
DO $objects$ BEGIN
 IF EXISTS (SELECT 1 FROM pg_class WHERE lower(relname) = ANY(ARRAY['tbl_pwipgoldenmapfilestate','tbl_pwipbumpmapfilestate','tbl_pwipbumpmapmergestate','tbl_pwipbumpmapmergelog','tbl_bsysmaptemplatedetail','tbl_bsysmaptemplatedetailb','tbl_pwipbumpmapfilelog','tbl_bsysmaptemplatebasis']::text[])) THEN
  RAISE EXCEPTION '0145 found existing same-name relation; refusing create';
 END IF;
END $objects$;

CREATE TABLE "YMES".tbl_pwipgoldenmapfilestate (
    productno varchar(50) NOT NULL,
    productversion varchar(5) NOT NULL,
    orgfilename varchar(200) NOT NULL,
    filename varchar(200) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT ck_0145_01_01_bytes CHECK (octet_length(productno) <= 50),
    CONSTRAINT ck_0145_01_02_bytes CHECK (octet_length(productversion) <= 5),
    CONSTRAINT ck_0145_01_03_bytes CHECK (octet_length(orgfilename) <= 200),
    CONSTRAINT ck_0145_01_04_bytes CHECK (octet_length(filename) <= 200),
    CONSTRAINT ck_0145_01_06_bytes CHECK (octet_length(filepath) <= 500),
    CONSTRAINT ck_0145_01_07_bytes CHECK (octet_length(uploaduserno) <= 10),
    CONSTRAINT pk_tbl_pwipgoldenmapfilestate PRIMARY KEY (productno, productversion)
);
COMMENT ON TABLE "YMES".tbl_pwipgoldenmapfilestate IS 'MES Oracle source: MESTEST.TBL_PWIPGOLDENMAPFILESTATE (WPP06/WPP07, migration 0145)';

CREATE TABLE "YMES".tbl_pwipbumpmapfilestate (
    waferlot varchar(50) NOT NULL,
    waferid numeric(4,0) NOT NULL,
    orgfilename varchar(200) NOT NULL,
    bumpcode varchar(50),
    filename varchar(200) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT ck_0145_02_01_bytes CHECK (octet_length(waferlot) <= 50),
    CONSTRAINT ck_0145_02_03_bytes CHECK (octet_length(orgfilename) <= 200),
    CONSTRAINT ck_0145_02_04_bytes CHECK (octet_length(bumpcode) <= 50),
    CONSTRAINT ck_0145_02_05_bytes CHECK (octet_length(filename) <= 200),
    CONSTRAINT ck_0145_02_07_bytes CHECK (octet_length(filepath) <= 500),
    CONSTRAINT ck_0145_02_08_bytes CHECK (octet_length(uploaduserno) <= 10),
    CONSTRAINT pk_tbl_pwipbumpmapfilestate PRIMARY KEY (waferlot, waferid)
);
COMMENT ON TABLE "YMES".tbl_pwipbumpmapfilestate IS 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPFILESTATE (WPP06/WPP07, migration 0145)';

CREATE TABLE "YMES".tbl_pwipbumpmapmergestate (
    bumpmergeserial varchar(30) NOT NULL,
    mono varchar(50),
    lotno varchar(50),
    waferlot varchar(50) NOT NULL,
    waferid numeric(4,0) NOT NULL,
    bumpmapfilename varchar(200),
    goldenmapfilename varchar(200),
    ufmapfilename varchar(200),
    filepath varchar(500),
    mergemapmode numeric(1,0) DEFAULT 0,
    freezingstatus numeric(1,0) NOT NULL,
    mergemapuserno varchar(10),
    mergemapdate timestamp without time zone,
    unfrozenuserno varchar(10),
    unfrozendate timestamp without time zone,
    CONSTRAINT ck_0145_03_01_bytes CHECK (octet_length(bumpmergeserial) <= 30),
    CONSTRAINT ck_0145_03_02_bytes CHECK (octet_length(mono) <= 50),
    CONSTRAINT ck_0145_03_03_bytes CHECK (octet_length(lotno) <= 50),
    CONSTRAINT ck_0145_03_04_bytes CHECK (octet_length(waferlot) <= 50),
    CONSTRAINT ck_0145_03_06_bytes CHECK (octet_length(bumpmapfilename) <= 200),
    CONSTRAINT ck_0145_03_07_bytes CHECK (octet_length(goldenmapfilename) <= 200),
    CONSTRAINT ck_0145_03_08_bytes CHECK (octet_length(ufmapfilename) <= 200),
    CONSTRAINT ck_0145_03_09_bytes CHECK (octet_length(filepath) <= 500),
    CONSTRAINT ck_0145_03_12_bytes CHECK (octet_length(mergemapuserno) <= 10),
    CONSTRAINT ck_0145_03_14_bytes CHECK (octet_length(unfrozenuserno) <= 10),
    CONSTRAINT pk_tbl_pwipbumpmapmergestate PRIMARY KEY (waferlot, waferid)
);
COMMENT ON TABLE "YMES".tbl_pwipbumpmapmergestate IS 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPMERGESTATE (WPP06/WPP07, migration 0145)';

CREATE TABLE "YMES".tbl_pwipbumpmapmergelog (
    bumpmergeserial varchar(30) NOT NULL,
    mono varchar(50),
    lotno varchar(50),
    waferlot varchar(50) NOT NULL,
    waferid numeric(4,0) NOT NULL,
    bumpmapfilename varchar(200),
    goldenmapfilename varchar(200),
    ufmapfilename varchar(200),
    filepath varchar(500),
    mergemapmode numeric(1,0) DEFAULT 0,
    freezingstatus numeric(1,0) NOT NULL,
    mergemapuserno varchar(10),
    mergemapdate timestamp without time zone,
    unfrozenuserno varchar(10),
    unfrozendate timestamp without time zone,
    CONSTRAINT ck_0145_04_01_bytes CHECK (octet_length(bumpmergeserial) <= 30),
    CONSTRAINT ck_0145_04_02_bytes CHECK (octet_length(mono) <= 50),
    CONSTRAINT ck_0145_04_03_bytes CHECK (octet_length(lotno) <= 50),
    CONSTRAINT ck_0145_04_04_bytes CHECK (octet_length(waferlot) <= 50),
    CONSTRAINT ck_0145_04_06_bytes CHECK (octet_length(bumpmapfilename) <= 200),
    CONSTRAINT ck_0145_04_07_bytes CHECK (octet_length(goldenmapfilename) <= 200),
    CONSTRAINT ck_0145_04_08_bytes CHECK (octet_length(ufmapfilename) <= 200),
    CONSTRAINT ck_0145_04_09_bytes CHECK (octet_length(filepath) <= 500),
    CONSTRAINT ck_0145_04_12_bytes CHECK (octet_length(mergemapuserno) <= 10),
    CONSTRAINT ck_0145_04_14_bytes CHECK (octet_length(unfrozenuserno) <= 10),
    CONSTRAINT pk_tbl_pwipbumpmapmergelog PRIMARY KEY (bumpmergeserial, waferlot, waferid)
);
COMMENT ON TABLE "YMES".tbl_pwipbumpmapmergelog IS 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPMERGELOG (WPP06/WPP07, migration 0145)';

CREATE TABLE "YMES".tbl_bsysmaptemplatedetail (
    maptemplateno varchar(50) NOT NULL,
    headersplitsymbol varchar(10) NOT NULL,
    lotnocolname varchar(10) NOT NULL,
    waferidcolname varchar(10) NOT NULL,
    notchcolname varchar(10) NOT NULL,
    waferxcolnname varchar(50) NOT NULL,
    waferycolname varchar(50) NOT NULL,
    mapprefixtext varchar(10) NOT NULL,
    dietextlength numeric(1,0) NOT NULL,
    dummydiesymbol varchar(10) NOT NULL,
    markingdiesymbol varchar(10) NOT NULL,
    waferidtextcolname varchar(10),
    mtlvendorcolname varchar(50),
    substratesubcolname varchar(50),
    substrateqtycolname varchar(50),
    summaryidentitytext varchar(50),
    mapidentitytext varchar(50),
    gooddiesymbol varchar(100),
    scrapdiesymbol varchar(10),
    CONSTRAINT ck_0145_05_01_bytes CHECK (octet_length(maptemplateno) <= 50),
    CONSTRAINT ck_0145_05_02_bytes CHECK (octet_length(headersplitsymbol) <= 10),
    CONSTRAINT ck_0145_05_03_bytes CHECK (octet_length(lotnocolname) <= 10),
    CONSTRAINT ck_0145_05_04_bytes CHECK (octet_length(waferidcolname) <= 10),
    CONSTRAINT ck_0145_05_05_bytes CHECK (octet_length(notchcolname) <= 10),
    CONSTRAINT ck_0145_05_06_bytes CHECK (octet_length(waferxcolnname) <= 50),
    CONSTRAINT ck_0145_05_07_bytes CHECK (octet_length(waferycolname) <= 50),
    CONSTRAINT ck_0145_05_08_bytes CHECK (octet_length(mapprefixtext) <= 10),
    CONSTRAINT ck_0145_05_10_bytes CHECK (octet_length(dummydiesymbol) <= 10),
    CONSTRAINT ck_0145_05_11_bytes CHECK (octet_length(markingdiesymbol) <= 10),
    CONSTRAINT ck_0145_05_12_bytes CHECK (octet_length(waferidtextcolname) <= 10),
    CONSTRAINT ck_0145_05_13_bytes CHECK (octet_length(mtlvendorcolname) <= 50),
    CONSTRAINT ck_0145_05_14_bytes CHECK (octet_length(substratesubcolname) <= 50),
    CONSTRAINT ck_0145_05_15_bytes CHECK (octet_length(substrateqtycolname) <= 50),
    CONSTRAINT ck_0145_05_16_bytes CHECK (octet_length(summaryidentitytext) <= 50),
    CONSTRAINT ck_0145_05_17_bytes CHECK (octet_length(mapidentitytext) <= 50),
    CONSTRAINT ck_0145_05_18_bytes CHECK (octet_length(gooddiesymbol) <= 100),
    CONSTRAINT ck_0145_05_19_bytes CHECK (octet_length(scrapdiesymbol) <= 10),
    CONSTRAINT pk_tbl_bsysmaptemplatedetail PRIMARY KEY (maptemplateno)
);
COMMENT ON TABLE "YMES".tbl_bsysmaptemplatedetail IS 'MES Oracle source: MESTEST.TBL_BSYSMAPTEMPLATEDETAIL (WPP06/WPP07, migration 0145)';

CREATE TABLE "YMES".tbl_bsysmaptemplatedetailb (
    maptemplateno varchar(50) NOT NULL,
    binaryfileformat numeric(2,0) NOT NULL,
    lotnostartposition numeric(6,0) NOT NULL,
    lotnodatalength numeric(6,0) NOT NULL,
    lotnodatatype numeric(6,0) NOT NULL,
    waferidstartposition numeric(6,0) NOT NULL,
    waferiddatalength numeric(6,0) NOT NULL,
    waferiddatatype numeric(6,0) NOT NULL,
    slotnostartposition numeric(6,0) NOT NULL,
    slotnodatalength numeric(6,0) NOT NULL,
    slotnodatatype numeric(6,0) NOT NULL,
    testdicestartposition numeric(6,0),
    testdicedatalength numeric(6,0),
    testdicedatatype numeric(6,0),
    passdicestartposition numeric(6,0),
    passdicedatalength numeric(6,0),
    passdicedatatype numeric(6,0),
    faildicestartposition numeric(6,0),
    faildicedatalength numeric(6,0),
    faildicedatatype numeric(6,0),
    CONSTRAINT ck_0145_06_01_bytes CHECK (octet_length(maptemplateno) <= 50),
    CONSTRAINT pk_tbl_bsysmaptemplatedetailb PRIMARY KEY (maptemplateno)
);
COMMENT ON TABLE "YMES".tbl_bsysmaptemplatedetailb IS 'MES Oracle source: MESTEST.TBL_BSYSMAPTEMPLATEDETAILB (WPP06/WPP07, migration 0145)';

CREATE TABLE "YMES".tbl_pwipbumpmapfilelog (
    waferlot varchar(50) NOT NULL,
    waferid numeric(4,0) NOT NULL,
    orgfilename varchar(50) NOT NULL,
    bumpcode varchar(50),
    filename varchar(50) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT ck_0145_07_01_bytes CHECK (octet_length(waferlot) <= 50),
    CONSTRAINT ck_0145_07_03_bytes CHECK (octet_length(orgfilename) <= 50),
    CONSTRAINT ck_0145_07_04_bytes CHECK (octet_length(bumpcode) <= 50),
    CONSTRAINT ck_0145_07_05_bytes CHECK (octet_length(filename) <= 50),
    CONSTRAINT ck_0145_07_07_bytes CHECK (octet_length(filepath) <= 500),
    CONSTRAINT ck_0145_07_08_bytes CHECK (octet_length(uploaduserno) <= 10),
    CONSTRAINT pk_tbl_pwipbumpmapfilelog PRIMARY KEY (waferlot, waferid, uploaddate)
);
COMMENT ON TABLE "YMES".tbl_pwipbumpmapfilelog IS 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPFILELOG (WPP06/WPP07, migration 0145)';

CREATE TABLE "YMES".tbl_bsysmaptemplatebasis (
    maptemplateno varchar(50) NOT NULL,
    maptype numeric(2,0) NOT NULL,
    mapcontenttype numeric(2,0) NOT NULL,
    mapfileencoding numeric(3,0),
    creator varchar(10) NOT NULL,
    createdate timestamp without time zone NOT NULL,
    reviser varchar(10),
    revisedate timestamp without time zone,
    datastamp numeric(11,0) DEFAULT 0,
    CONSTRAINT ck_0145_08_01_bytes CHECK (octet_length(maptemplateno) <= 50),
    CONSTRAINT ck_0145_08_05_bytes CHECK (octet_length(creator) <= 10),
    CONSTRAINT ck_0145_08_07_bytes CHECK (octet_length(reviser) <= 10),
    CONSTRAINT pk_tbl_bsysmaptemplatebasis PRIMARY KEY (maptemplateno)
);
COMMENT ON TABLE "YMES".tbl_bsysmaptemplatebasis IS 'MES Oracle source: MESTEST.TBL_BSYSMAPTEMPLATEBASIS (WPP06/WPP07, migration 0145)';

DO $verify$
DECLARE r oid; has_rows boolean;
BEGIN
 r := to_regclass('"YMES".tbl_pwipgoldenmapfilestate');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['productno','productversion','orgfilename','filename','filelength','filepath','uploaduserno','uploaddate']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(50)','character varying(5)','character varying(200)','character varying(200)','numeric(10,0)','character varying(500)','character varying(10)','timestamp without time zone']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,true,true,true,true,true,true,true]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY[]::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_PWIPGOLDENMAPFILESTATE (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 7
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (productno, productversion)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_01_01_bytes','ck_0145_01_02_bytes','ck_0145_01_03_bytes','ck_0145_01_04_bytes','ck_0145_01_06_bytes','ck_0145_01_07_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((productno)::text) <= 50))','CHECK ((octet_length((productversion)::text) <= 5))','CHECK ((octet_length((orgfilename)::text) <= 200))','CHECK ((octet_length((filename)::text) <= 200))','CHECK ((octet_length((filepath)::text) <= 500))','CHECK ((octet_length((uploaduserno)::text) <= 10))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_pwipgoldenmapfilestate')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_pwipgoldenmapfilestate structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_pwipgoldenmapfilestate LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_pwipgoldenmapfilestate is not empty'; END IF;
 r := to_regclass('"YMES".tbl_pwipbumpmapfilestate');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['waferlot','waferid','orgfilename','bumpcode','filename','filelength','filepath','uploaduserno','uploaddate']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(50)','numeric(4,0)','character varying(200)','character varying(50)','character varying(200)','numeric(10,0)','character varying(500)','character varying(10)','timestamp without time zone']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,true,true,false,true,true,true,true,true]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY[]::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPFILESTATE (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 7
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (waferlot, waferid)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_02_01_bytes','ck_0145_02_03_bytes','ck_0145_02_04_bytes','ck_0145_02_05_bytes','ck_0145_02_07_bytes','ck_0145_02_08_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((waferlot)::text) <= 50))','CHECK ((octet_length((orgfilename)::text) <= 200))','CHECK ((octet_length((bumpcode)::text) <= 50))','CHECK ((octet_length((filename)::text) <= 200))','CHECK ((octet_length((filepath)::text) <= 500))','CHECK ((octet_length((uploaduserno)::text) <= 10))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_pwipbumpmapfilestate')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_pwipbumpmapfilestate structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_pwipbumpmapfilestate LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_pwipbumpmapfilestate is not empty'; END IF;
 r := to_regclass('"YMES".tbl_pwipbumpmapmergestate');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['bumpmergeserial','mono','lotno','waferlot','waferid','bumpmapfilename','goldenmapfilename','ufmapfilename','filepath','mergemapmode','freezingstatus','mergemapuserno','mergemapdate','unfrozenuserno','unfrozendate']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(30)','character varying(50)','character varying(50)','character varying(50)','numeric(4,0)','character varying(200)','character varying(200)','character varying(200)','character varying(500)','numeric(1,0)','numeric(1,0)','character varying(10)','timestamp without time zone','character varying(10)','timestamp without time zone']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,false,false,true,true,false,false,false,false,false,true,false,false,false,false]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY['mergemapmode']::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPMERGESTATE (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 11
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (waferlot, waferid)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_03_01_bytes','ck_0145_03_02_bytes','ck_0145_03_03_bytes','ck_0145_03_04_bytes','ck_0145_03_06_bytes','ck_0145_03_07_bytes','ck_0145_03_08_bytes','ck_0145_03_09_bytes','ck_0145_03_12_bytes','ck_0145_03_14_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((bumpmergeserial)::text) <= 30))','CHECK ((octet_length((mono)::text) <= 50))','CHECK ((octet_length((lotno)::text) <= 50))','CHECK ((octet_length((waferlot)::text) <= 50))','CHECK ((octet_length((bumpmapfilename)::text) <= 200))','CHECK ((octet_length((goldenmapfilename)::text) <= 200))','CHECK ((octet_length((ufmapfilename)::text) <= 200))','CHECK ((octet_length((filepath)::text) <= 500))','CHECK ((octet_length((mergemapuserno)::text) <= 10))','CHECK ((octet_length((unfrozenuserno)::text) <= 10))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_pwipbumpmapmergestate')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_pwipbumpmapmergestate structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_pwipbumpmapmergestate LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_pwipbumpmapmergestate is not empty'; END IF;
 r := to_regclass('"YMES".tbl_pwipbumpmapmergelog');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['bumpmergeserial','mono','lotno','waferlot','waferid','bumpmapfilename','goldenmapfilename','ufmapfilename','filepath','mergemapmode','freezingstatus','mergemapuserno','mergemapdate','unfrozenuserno','unfrozendate']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(30)','character varying(50)','character varying(50)','character varying(50)','numeric(4,0)','character varying(200)','character varying(200)','character varying(200)','character varying(500)','numeric(1,0)','numeric(1,0)','character varying(10)','timestamp without time zone','character varying(10)','timestamp without time zone']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,false,false,true,true,false,false,false,false,false,true,false,false,false,false]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY['mergemapmode']::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPMERGELOG (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 11
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (bumpmergeserial, waferlot, waferid)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_04_01_bytes','ck_0145_04_02_bytes','ck_0145_04_03_bytes','ck_0145_04_04_bytes','ck_0145_04_06_bytes','ck_0145_04_07_bytes','ck_0145_04_08_bytes','ck_0145_04_09_bytes','ck_0145_04_12_bytes','ck_0145_04_14_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((bumpmergeserial)::text) <= 30))','CHECK ((octet_length((mono)::text) <= 50))','CHECK ((octet_length((lotno)::text) <= 50))','CHECK ((octet_length((waferlot)::text) <= 50))','CHECK ((octet_length((bumpmapfilename)::text) <= 200))','CHECK ((octet_length((goldenmapfilename)::text) <= 200))','CHECK ((octet_length((ufmapfilename)::text) <= 200))','CHECK ((octet_length((filepath)::text) <= 500))','CHECK ((octet_length((mergemapuserno)::text) <= 10))','CHECK ((octet_length((unfrozenuserno)::text) <= 10))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_pwipbumpmapmergelog')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_pwipbumpmapmergelog structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_pwipbumpmapmergelog LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_pwipbumpmapmergelog is not empty'; END IF;
 r := to_regclass('"YMES".tbl_bsysmaptemplatedetail');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['maptemplateno','headersplitsymbol','lotnocolname','waferidcolname','notchcolname','waferxcolnname','waferycolname','mapprefixtext','dietextlength','dummydiesymbol','markingdiesymbol','waferidtextcolname','mtlvendorcolname','substratesubcolname','substrateqtycolname','summaryidentitytext','mapidentitytext','gooddiesymbol','scrapdiesymbol']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(50)','character varying(10)','character varying(10)','character varying(10)','character varying(10)','character varying(50)','character varying(50)','character varying(10)','numeric(1,0)','character varying(10)','character varying(10)','character varying(10)','character varying(50)','character varying(50)','character varying(50)','character varying(50)','character varying(50)','character varying(100)','character varying(10)']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,true,true,true,true,true,true,true,true,true,true,false,false,false,false,false,false,false,false]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY[]::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_BSYSMAPTEMPLATEDETAIL (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 19
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (maptemplateno)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_05_01_bytes','ck_0145_05_02_bytes','ck_0145_05_03_bytes','ck_0145_05_04_bytes','ck_0145_05_05_bytes','ck_0145_05_06_bytes','ck_0145_05_07_bytes','ck_0145_05_08_bytes','ck_0145_05_10_bytes','ck_0145_05_11_bytes','ck_0145_05_12_bytes','ck_0145_05_13_bytes','ck_0145_05_14_bytes','ck_0145_05_15_bytes','ck_0145_05_16_bytes','ck_0145_05_17_bytes','ck_0145_05_18_bytes','ck_0145_05_19_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((maptemplateno)::text) <= 50))','CHECK ((octet_length((headersplitsymbol)::text) <= 10))','CHECK ((octet_length((lotnocolname)::text) <= 10))','CHECK ((octet_length((waferidcolname)::text) <= 10))','CHECK ((octet_length((notchcolname)::text) <= 10))','CHECK ((octet_length((waferxcolnname)::text) <= 50))','CHECK ((octet_length((waferycolname)::text) <= 50))','CHECK ((octet_length((mapprefixtext)::text) <= 10))','CHECK ((octet_length((dummydiesymbol)::text) <= 10))','CHECK ((octet_length((markingdiesymbol)::text) <= 10))','CHECK ((octet_length((waferidtextcolname)::text) <= 10))','CHECK ((octet_length((mtlvendorcolname)::text) <= 50))','CHECK ((octet_length((substratesubcolname)::text) <= 50))','CHECK ((octet_length((substrateqtycolname)::text) <= 50))','CHECK ((octet_length((summaryidentitytext)::text) <= 50))','CHECK ((octet_length((mapidentitytext)::text) <= 50))','CHECK ((octet_length((gooddiesymbol)::text) <= 100))','CHECK ((octet_length((scrapdiesymbol)::text) <= 10))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_bsysmaptemplatedetail')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_bsysmaptemplatedetail structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_bsysmaptemplatedetail LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_bsysmaptemplatedetail is not empty'; END IF;
 r := to_regclass('"YMES".tbl_bsysmaptemplatedetailb');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['maptemplateno','binaryfileformat','lotnostartposition','lotnodatalength','lotnodatatype','waferidstartposition','waferiddatalength','waferiddatatype','slotnostartposition','slotnodatalength','slotnodatatype','testdicestartposition','testdicedatalength','testdicedatatype','passdicestartposition','passdicedatalength','passdicedatatype','faildicestartposition','faildicedatalength','faildicedatatype']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(50)','numeric(2,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)','numeric(6,0)']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,true,true,true,true,true,true,true,true,true,true,false,false,false,false,false,false,false,false,false]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY[]::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_BSYSMAPTEMPLATEDETAILB (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 2
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (maptemplateno)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_06_01_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((maptemplateno)::text) <= 50))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_bsysmaptemplatedetailb')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_bsysmaptemplatedetailb structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_bsysmaptemplatedetailb LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_bsysmaptemplatedetailb is not empty'; END IF;
 r := to_regclass('"YMES".tbl_pwipbumpmapfilelog');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['waferlot','waferid','orgfilename','bumpcode','filename','filelength','filepath','uploaduserno','uploaddate']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(50)','numeric(4,0)','character varying(50)','character varying(50)','character varying(50)','numeric(10,0)','character varying(500)','character varying(10)','timestamp without time zone']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,true,true,false,true,true,true,true,true]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY[]::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_PWIPBUMPMAPFILELOG (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 7
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (waferlot, waferid, uploaddate)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_07_01_bytes','ck_0145_07_03_bytes','ck_0145_07_04_bytes','ck_0145_07_05_bytes','ck_0145_07_07_bytes','ck_0145_07_08_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((waferlot)::text) <= 50))','CHECK ((octet_length((orgfilename)::text) <= 50))','CHECK ((octet_length((bumpcode)::text) <= 50))','CHECK ((octet_length((filename)::text) <= 50))','CHECK ((octet_length((filepath)::text) <= 500))','CHECK ((octet_length((uploaduserno)::text) <= 10))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_pwipbumpmapfilelog')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_pwipbumpmapfilelog structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_pwipbumpmapfilelog LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_pwipbumpmapfilelog is not empty'; END IF;
 r := to_regclass('"YMES".tbl_bsysmaptemplatebasis');
 IF r IS NULL OR (SELECT array_agg(attname::text ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['maptemplateno','maptype','mapcontenttype','mapfileencoding','creator','createdate','reviser','revisedate','datastamp']::text[]
 OR (SELECT array_agg(format_type(atttypid,atttypmod) ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY['character varying(50)','numeric(2,0)','numeric(2,0)','numeric(3,0)','character varying(10)','timestamp without time zone','character varying(10)','timestamp without time zone','numeric(11,0)']::text[]
 OR (SELECT array_agg(attnotnull ORDER BY attnum) FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped) IS DISTINCT FROM ARRAY[true,true,true,false,true,true,false,false,false]::boolean[]
 OR coalesce((SELECT array_agg(a.attname::text ORDER BY a.attname) FROM pg_attrdef d JOIN pg_attribute a ON a.attrelid=d.adrelid AND a.attnum=d.adnum WHERE d.adrelid=r),ARRAY[]::text[]) IS DISTINCT FROM ARRAY['datastamp']::text[]
 OR EXISTS (SELECT 1 FROM pg_attrdef WHERE adrelid=r AND pg_get_expr(adbin,adrelid) <> '0')
 OR obj_description(r,'pg_class') IS DISTINCT FROM 'MES Oracle source: MESTEST.TBL_BSYSMAPTEMPLATEBASIS (WPP06/WPP07, migration 0145)'
 OR (SELECT relkind <> 'r' OR relpersistence <> 'p' OR relrowsecurity OR relforcerowsecurity OR relispartition OR reltablespace <> 0 OR reloptions IS NOT NULL OR relam <> (SELECT oid FROM pg_am WHERE amname='heap') OR relowner <> (SELECT oid FROM pg_roles WHERE rolname='postgres') FROM pg_class WHERE oid=r)
 OR (SELECT count(*) FROM pg_constraint WHERE conrelid=r) <> 4
 OR (SELECT pg_get_constraintdef(oid) FROM pg_constraint WHERE conrelid=r AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (maptemplateno)'
 OR (SELECT array_agg(conname::text ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['ck_0145_08_01_bytes','ck_0145_08_05_bytes','ck_0145_08_07_bytes']::text[]
 OR (SELECT array_agg(pg_get_constraintdef(oid) ORDER BY conname) FROM pg_constraint WHERE conrelid=r AND contype='c') IS DISTINCT FROM ARRAY['CHECK ((octet_length((maptemplateno)::text) <= 50))','CHECK ((octet_length((creator)::text) <= 10))','CHECK ((octet_length((reviser)::text) <= 10))']::text[]
 OR EXISTS (SELECT 1 FROM pg_constraint WHERE conrelid=r AND NOT convalidated)
 OR (SELECT count(*) FROM pg_index WHERE indrelid=r) <> 1
 OR NOT EXISTS (SELECT 1 FROM pg_index i JOIN pg_class ix ON ix.oid=i.indexrelid WHERE i.indrelid=r AND i.indisprimary AND i.indisunique AND i.indisvalid AND i.indisready AND ix.relname='pk_tbl_bsysmaptemplatebasis')
 OR EXISTS (SELECT 1 FROM pg_trigger WHERE tgrelid=r AND NOT tgisinternal)
 OR EXISTS (SELECT 1 FROM pg_policy WHERE polrelid=r)
 OR EXISTS (SELECT 1 FROM pg_rewrite WHERE ev_class=r)
 OR EXISTS (SELECT 1 FROM pg_inherits WHERE inhrelid=r OR inhparent=r)
 OR EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid=r AND attnum>0 AND NOT attisdropped AND attacl IS NOT NULL)
 OR EXISTS (SELECT 1 FROM pg_attribute a JOIN pg_type ty ON ty.oid=a.atttypid WHERE a.attrelid=r AND a.attnum>0 AND NOT a.attisdropped AND (a.attidentity <> '' OR a.attgenerated <> '' OR a.attstattarget <> -1 OR a.attstorage <> ty.typstorage OR a.attcollation IS DISTINCT FROM ty.typcollation OR col_description(r,a.attnum) IS NOT NULL))
 OR EXISTS (SELECT 1 FROM aclexplode(coalesce((SELECT relacl FROM pg_class WHERE oid=r),acldefault('r',(SELECT relowner FROM pg_class WHERE oid=r)))) WHERE grantee<>(SELECT relowner FROM pg_class WHERE oid=r))
 OR has_table_privilege('ymes_app',r,'SELECT,INSERT,UPDATE,DELETE,TRUNCATE,REFERENCES,TRIGGER') THEN
  RAISE EXCEPTION '0145 table tbl_bsysmaptemplatebasis structure, ownership or privileges differ';
 END IF;
 EXECUTE 'SELECT EXISTS (SELECT 1 FROM "YMES".tbl_bsysmaptemplatebasis LIMIT 1)' INTO has_rows;
 IF has_rows THEN RAISE EXCEPTION '0145 table tbl_bsysmaptemplatebasis is not empty'; END IF;
END $verify$;
COMMIT;
