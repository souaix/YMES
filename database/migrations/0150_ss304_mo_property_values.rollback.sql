-- Deliberately fail closed: no automatic table drop or data deletion.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0150 rollback unavailable; inspect live state, dependencies, data and backups';
END $blocked$;
ROLLBACK;
