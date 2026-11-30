-- Grant SELECT-only access for the audited WP601 workstation configuration sources.
-- No configuration rows or printer values are inserted or changed.
BEGIN;
SET LOCAL lock_timeout = '5s';
SET LOCAL statement_timeout = '60s';
SELECT pg_advisory_xact_lock(hashtextextended('YMES:Migration:WP601:0135', 0));

DO $guard$
DECLARE
    config_oid oid;
    printer_oid oid;
BEGIN
    IF current_database() <> 'ymes' OR current_user <> 'postgres' OR session_user <> 'postgres'
       OR current_setting('server_version_num')::integer NOT BETWEEN 140000 AND 149999
       OR current_setting('transaction_read_only') <> 'off' THEN
        RAISE EXCEPTION '0135 requires a writable PostgreSQL 14 transaction on ymes as postgres';
    END IF;
    IF to_regnamespace('"YMES"') IS NULL
       OR NOT EXISTS (SELECT 1 FROM pg_catalog.pg_roles WHERE rolname='ymes_app')
       OR NOT has_schema_privilege('ymes_app','YMES','USAGE')
       OR has_schema_privilege('ymes_app','YMES','CREATE') THEN
        RAISE EXCEPTION 'YMES schema or audited ymes_app privilege baseline changed';
    END IF;

    config_oid := to_regclass('"YMES".tblwipmolinepackconfig');
    IF config_oid IS NULL
       OR obj_description(config_oid,'pg_class') IS DISTINCT FROM
          'MES Oracle source: MESTEST.TBLWIPMOLINEPACKCONFIG (WP601)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=config_oid AND attnum>0 AND NOT attisdropped) <> 11
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=config_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (computername)'
       OR has_table_privilege('ymes_app',config_oid,'SELECT')
       OR has_table_privilege('ymes_app',config_oid,'INSERT')
       OR has_table_privilege('ymes_app',config_oid,'UPDATE')
       OR has_table_privilege('ymes_app',config_oid,'DELETE') THEN
        RAISE EXCEPTION 'YMES.tblwipmolinepackconfig differs from the audited source or ACL baseline';
    END IF;

    printer_oid := to_regclass('"YMES".tblwipmolinepacklabelprinter');
    IF printer_oid IS NULL
       OR obj_description(printer_oid,'pg_class') IS DISTINCT FROM
          'MES Oracle source: MESTEST.TBLWIPMOLINEPACKLABELPRINTER (WP601)'
       OR (SELECT count(*) FROM pg_catalog.pg_attribute WHERE attrelid=printer_oid AND attnum>0 AND NOT attisdropped) <> 4
       OR (SELECT pg_catalog.pg_get_constraintdef(oid) FROM pg_catalog.pg_constraint WHERE conrelid=printer_oid AND contype='p') IS DISTINCT FROM 'PRIMARY KEY (computername, labeltype)'
       OR has_table_privilege('ymes_app',printer_oid,'SELECT')
       OR has_table_privilege('ymes_app',printer_oid,'INSERT')
       OR has_table_privilege('ymes_app',printer_oid,'UPDATE')
       OR has_table_privilege('ymes_app',printer_oid,'DELETE') THEN
        RAISE EXCEPTION 'YMES.tblwipmolinepacklabelprinter differs from the audited source or ACL baseline';
    END IF;
END
$guard$;

GRANT SELECT ON TABLE
    "YMES".tblwipmolinepackconfig,
    "YMES".tblwipmolinepacklabelprinter
TO ymes_app;

DO $verify$
BEGIN
    IF NOT has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepackconfig','DELETE')
       OR NOT has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','SELECT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','INSERT')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','UPDATE')
       OR has_table_privilege('ymes_app','"YMES".tblwipmolinepacklabelprinter','DELETE') THEN
        RAISE EXCEPTION '0135 failed to establish SELECT-only access';
    END IF;
END
$verify$;

COMMIT;
