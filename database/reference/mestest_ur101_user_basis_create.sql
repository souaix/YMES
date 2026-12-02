-- Create-only handoff for UR101, derived from the repository's Oracle source DDL.
-- Compare with the live YMES schema and the deployed MESTEST version before use.
-- This is not a migration and must not be run from the company desktop.
CREATE TABLE ymes.tblusruserbasis (
    userno varchar(10) NOT NULL,
    username varchar(50) NOT NULL,
    userlevel numeric(1,0) NOT NULL,
    password varchar(50) NOT NULL,
    creator varchar(10),
    createdate timestamp without time zone,
    description varchar(255),
    issuestate numeric(1,0) DEFAULT 0 NOT NULL,
    usertype numeric(1,0) DEFAULT 0 NOT NULL,
    departmentno varchar(20),
    customerno varchar(20),
    emailaddress varchar(100),
    changedate timestamp without time zone DEFAULT LOCALTIMESTAMP(0) NOT NULL,
    shiftno varchar(20),
    mobileno varchar(50),
    resetpassword numeric(1,0) DEFAULT 0 NOT NULL,
    erpno varchar(50),
    lineid varchar(50),
    wechatid varchar(50),
    watchid varchar(50),
    xx_ext varchar(10),
    CONSTRAINT pk_tblusruserbasis PRIMARY KEY (userno)
);

COMMENT ON TABLE ymes.tblusruserbasis IS 'MES Oracle source: MESTEST.TBLUSRUSERBASIS';
