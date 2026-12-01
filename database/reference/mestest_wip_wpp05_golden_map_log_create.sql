-- PostgreSQL CREATE-only structural reference; not a migration.
-- Source: MESTEST.TBL_PWIPGOLDENMAPFILELOG; Oracle DDL/dictionary metadata checked 2026-12-01.
-- Oracle VARCHAR2 columns use BYTE semantics in AL32UTF8. octet_length checks preserve source byte caps on a UTF8 PostgreSQL database.
-- Oracle DATE maps to timestamp without time zone. Compare PostgreSQL live schema/history before any migration.
CREATE TABLE IF NOT EXISTS ymes.tbl_pwipgoldenmapfilelog (
    productno varchar(50) NOT NULL,
    productversion varchar(5) NOT NULL,
    orgfilename varchar(200) NOT NULL,
    filename varchar(200) NOT NULL,
    filelength numeric(10,0) NOT NULL,
    filepath varchar(500) NOT NULL,
    uploaduserno varchar(10) NOT NULL,
    uploaddate timestamp without time zone NOT NULL,
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_productno_bytes CHECK (octet_length(productno) <= 50),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_productversion_bytes CHECK (octet_length(productversion) <= 5),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_orgfilename_bytes CHECK (octet_length(orgfilename) <= 200),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_filename_bytes CHECK (octet_length(filename) <= 200),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_filepath_bytes CHECK (octet_length(filepath) <= 500),
    CONSTRAINT ck_tbl_pwipgoldenmapfilelog_uploaduserno_bytes CHECK (octet_length(uploaduserno) <= 10),
    CONSTRAINT pk_tbl_pwipgoldenmapfilelog PRIMARY KEY (productno, productversion, uploaddate)
);
COMMENT ON TABLE ymes.tbl_pwipgoldenmapfilelog IS 'MES Oracle source: MESTEST.TBL_PWIPGOLDENMAPFILELOG';
