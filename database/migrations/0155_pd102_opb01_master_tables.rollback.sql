-- Fail closed: inspect dependencies, data, rights and backups before any recovery.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0155 rollback unavailable; inspect live state, dependencies and backups';
END $blocked$;
ROLLBACK;
