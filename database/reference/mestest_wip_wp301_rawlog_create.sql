-- PostgreSQL CREATE-only structural reference; not a migration.
-- Source: MESTEST.TBLINVWIPINVENTORY_RAWLOG; Oracle DDL/dictionary metadata checked 2026-12-01.
-- Oracle VARCHAR2 columns use BYTE semantics in AL32UTF8. octet_length checks preserve source byte caps on a UTF8 PostgreSQL database.
-- Oracle DATE maps to timestamp without time zone. Compare PostgreSQL live schema/history before any migration.
CREATE TABLE IF NOT EXISTS ymes.tblinvwipinventory_rawlog (
    inventoryno varchar(20) NOT NULL,
    materialno varchar(50) NOT NULL,
    materiallotno varchar(500) NOT NULL,
    unitno varchar(30) NOT NULL,
    qty numeric(16,8) NOT NULL,
    materialtype varchar(50) NOT NULL,
    eventtime timestamp without time zone NOT NULL,
    inputdate timestamp without time zone,
    expiredate timestamp without time zone,
    opendate timestamp without time zone,
    frommateriallotno varchar(50),
    acclimationdate timestamp without time zone,
    manufacturedate timestamp without time zone,
    gracedate timestamp without time zone,
    frozendate timestamp without time zone,
    executor varchar(10),
    gumtypestatus numeric(1,0),
    acctimes numeric(2,0),
    frozentimes numeric(2,0),
    vendorno varchar(50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_inventoryno_bytes CHECK (octet_length(inventoryno) <= 20),
    CONSTRAINT ck_tblinvwipinventory_rawlog_materialno_bytes CHECK (octet_length(materialno) <= 50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_materiallotno_bytes CHECK (octet_length(materiallotno) <= 500),
    CONSTRAINT ck_tblinvwipinventory_rawlog_unitno_bytes CHECK (octet_length(unitno) <= 30),
    CONSTRAINT ck_tblinvwipinventory_rawlog_materialtype_bytes CHECK (octet_length(materialtype) <= 50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_fromlotno_bytes CHECK (frommateriallotno IS NULL OR octet_length(frommateriallotno) <= 50),
    CONSTRAINT ck_tblinvwipinventory_rawlog_executor_bytes CHECK (executor IS NULL OR octet_length(executor) <= 10),
    CONSTRAINT ck_tblinvwipinventory_rawlog_vendorno_bytes CHECK (vendorno IS NULL OR octet_length(vendorno) <= 50),
    CONSTRAINT pk_tblinvwipinventory_rawlog PRIMARY KEY (inventoryno, materialno, materiallotno, eventtime)
);
COMMENT ON TABLE ymes.tblinvwipinventory_rawlog IS 'MES Oracle source: MESTEST.TBLINVWIPINVENTORY_RAWLOG';
