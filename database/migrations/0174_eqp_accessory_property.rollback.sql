-- Manual recovery requires independent review; automatic DROP is unavailable.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0174 rollback unavailable; inspect live state, dependencies, data and backups';
END $blocked$;
ROLLBACK;
