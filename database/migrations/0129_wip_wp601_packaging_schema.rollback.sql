-- Drop only the WP601 source tables created by migration 0129.
-- Refuse rollback if any business data or dependent object has appeared.
BEGIN;

DO $guard$
DECLARE
    object_name text;
    has_rows boolean;
BEGIN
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
        IF to_regclass(format('%I.%I','YMES',object_name)) IS NULL THEN
            RAISE EXCEPTION 'YMES.% is missing; refusing WP601 rollback', object_name;
        END IF;
        EXECUTE format('SELECT EXISTS (SELECT 1 FROM %I.%I LIMIT 1)', 'YMES', object_name) INTO has_rows;
        IF has_rows THEN
            RAISE EXCEPTION 'YMES.% is not empty; refusing destructive WP601 rollback', object_name;
        END IF;
    END LOOP;
END
$guard$;
DROP TABLE "YMES".tblwipmolinepackl1;
DROP TABLE "YMES".tblwipmolinepackl2;
DROP TABLE "YMES".tblwipmolinepackl3;
DROP TABLE "YMES".tblwipmolinepackl4;
DROP TABLE "YMES".tblwipmolinepackl5;
DROP TABLE "YMES".tblwipmolinepackl6;
DROP TABLE "YMES".tblwipmolinepackl1detail;
DROP TABLE "YMES".tblwipmolinepackl2detail;
DROP TABLE "YMES".tblwipmolinepackl3detail;
DROP TABLE "YMES".tblwipmolinepackl4detail;
DROP TABLE "YMES".tblwipmolinepackl5detail;
DROP TABLE "YMES".tblwipmolinepackl6detail;
DROP TABLE "YMES".tblinvpackstate;
DROP TABLE "YMES".tblinvpacklog;
DROP TABLE "YMES".tblinvpackmergelog;
DROP TABLE "YMES".tblwipsmstate;
DROP TABLE "YMES".tblwipmolinepackconfig;
DROP TABLE "YMES".tblwipmolinepacklabelprinter;

COMMIT;
