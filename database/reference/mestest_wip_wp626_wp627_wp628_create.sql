-- PostgreSQL CREATE-only reference for WP626, WP627 and WP628.
-- Oracle source: database/reference/mestest_wip_wp626_wp627_wp628_source_ddl.sql
-- Oracle dictionary metadata: database/reference/mestest_wip_wp626_wp627_wp628_metadata.txt
-- Read-only MESTEST capture on 2026-12-01. No business rows were queried.
-- Translates Oracle VARCHAR2/NUMBER/DATE to PostgreSQL varchar/numeric/timestamp.
-- Oracle metadata found only primary-key indexes; no foreign keys or triggers.
-- Reference only: compare YMES PostgreSQL live schema and migration history first.
-- Do not execute in the company environment or use as a replacement migration.

CREATE TABLE IF NOT EXISTS ymes.tblinvfgdinbin (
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

CREATE TABLE IF NOT EXISTS ymes.tblwipgoodbinstate (
    lotno varchar(50) NOT NULL,
    lotserial varchar(55),
    bin1 numeric(6,0) DEFAULT 0,
    bin2 numeric(6,0) DEFAULT 0,
    bin3 numeric(6,0) DEFAULT 0,
    bin4 numeric(6,0) DEFAULT 0,
    bin5 numeric(6,0) DEFAULT 0,
    bin6 numeric(6,0) DEFAULT 0,
    bin7 numeric(6,0) DEFAULT 0,
    bin8 numeric(6,0) DEFAULT 0,
    CONSTRAINT pk_tblwipgoodbinstate PRIMARY KEY (lotno)
);

CREATE TABLE IF NOT EXISTS ymes.tblinvscrinventory (
    inventoryno varchar(20) NOT NULL,
    lotno varchar(50) NOT NULL,
    lotserial varchar(55) NOT NULL,
    opno varchar(20) NOT NULL,
    scrapqty numeric(12,4) DEFAULT 0,
    lossqty numeric(12,4) DEFAULT 0,
    unitno varchar(30) NOT NULL,
    inputdate timestamp without time zone,
    baselotno varchar(50) NOT NULL,
    xx_scrapstate varchar(50) DEFAULT ' ' NOT NULL,
    CONSTRAINT pk_tblinvscrinventory PRIMARY KEY (inventoryno, lotserial)
);

CREATE TABLE IF NOT EXISTS ymes.tblinvscrinventorycomponent (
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

CREATE TABLE IF NOT EXISTS ymes.tblinvscrinventoryfailbin (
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
