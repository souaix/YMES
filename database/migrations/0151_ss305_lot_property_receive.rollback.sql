-- Fail closed: never automatically drop an existing production table.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0151 rollback unavailable; inspect live state, dependencies, data and backups';
END $blocked$;
ROLLBACK;
