-- Fail closed: inspect current data, dependencies, rights and backups before any recovery.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0162 rollback unavailable; inspect live state, dependencies and backups';
END $blocked$;
ROLLBACK;
