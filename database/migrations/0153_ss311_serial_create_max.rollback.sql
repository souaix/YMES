-- Fail closed: counters and dependent objects must never be dropped automatically.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0153 rollback unavailable; inspect live state, dependencies, counters and backups';
END $blocked$;
ROLLBACK;
