-- Manual recovery requires independent review; automatic rollback intentionally unavailable.
BEGIN;
DO $blocked$ BEGIN
 RAISE EXCEPTION '0173 rollback unavailable; inspect live state, dependencies, data and backups';
END $blocked$;
ROLLBACK;
