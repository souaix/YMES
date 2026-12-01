-- PostgreSQL CREATE-only reference translated from Oracle MESTEST metadata captured 2026-12-01.
-- Includes WPP05/WPP06 shared MAP state/history/template tables used by the handoffs.
-- Verify the YMES live schema and migration history before creating any table.
-- Oracle VARCHAR2 columns are BYTE-semantics; PostgreSQL varchar(n) uses character limits.
-- Oracle DATE is represented as timestamp without time zone; NUMBER(p,s) as numeric(p,s).
-- The Oracle source has only the listed primary-key indexes; no foreign keys or triggers were found.
CREATE SCHEMA IF NOT EXISTS ymes;

CREATE TABLE IF NOT EXISTS ymes.tbl_pwipgoldenmapfilestate (
    productno varchar(50) NOT NULL,
    productversion varchar(5) NOT NULL,
    orgfilename varchar(200) NOT NULL,
    filename varchar(200) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT pk_tbl_pwipgoldenmapfilestate PRIMARY KEY (productno, productversion)
);

CREATE TABLE IF NOT EXISTS ymes.tbl_pwipbumpmapfilestate (
    waferlot varchar(50) NOT NULL,
    waferid numeric(4,0) NOT NULL,
    orgfilename varchar(200) NOT NULL,
    bumpcode varchar(50),
    filename varchar(200) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT pk_tbl_pwipbumpmapfilestate PRIMARY KEY (waferlot, waferid)
);

CREATE TABLE IF NOT EXISTS ymes.tbl_pwipbumpmapmergestate (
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
    CONSTRAINT pk_tbl_pwipbumpmapmergestate PRIMARY KEY (waferlot, waferid)
);

CREATE TABLE IF NOT EXISTS ymes.tbl_pwipbumpmapmergelog (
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
    CONSTRAINT pk_tbl_pwipbumpmapmergelog PRIMARY KEY (bumpmergeserial, waferlot, waferid)
);

CREATE TABLE IF NOT EXISTS ymes.tbl_bsysmaptemplatedetail (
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
    CONSTRAINT pk_tbl_bsysmaptemplatedetail PRIMARY KEY (maptemplateno)
);

CREATE TABLE IF NOT EXISTS ymes.tbl_bsysmaptemplatedetailb (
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
    CONSTRAINT pk_tbl_bsysmaptemplatedetailb PRIMARY KEY (maptemplateno)
);

CREATE TABLE IF NOT EXISTS ymes.tbl_pwipbumpmapfilelog (
    waferlot varchar(50) NOT NULL,
    waferid numeric(4,0) NOT NULL,
    orgfilename varchar(50) NOT NULL,
    bumpcode varchar(50),
    filename varchar(50) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT pk_tbl_pwipbumpmapfilelog PRIMARY KEY (waferlot, waferid, uploaddate)
);

CREATE TABLE IF NOT EXISTS ymes.tbl_bsysmaptemplatebasis (
    maptemplateno varchar(50) NOT NULL,
    maptype numeric(2,0) NOT NULL,
    mapcontenttype numeric(2,0) NOT NULL,
    mapfileencoding numeric(3,0),
    creator varchar(10) NOT NULL,
    createdate timestamp without time zone NOT NULL,
    reviser varchar(10),
    revisedate timestamp without time zone,
    datastamp numeric(11,0) DEFAULT 0,
    CONSTRAINT pk_tbl_bsysmaptemplatebasis PRIMARY KEY (maptemplateno)
);
