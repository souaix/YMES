-- Fail closed: inspect live data, dependencies, rights and backups before recovery.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0164 rollback unavailable; inspect live state, dependencies and backups';
END $blocked$;
ROLLBACK;
