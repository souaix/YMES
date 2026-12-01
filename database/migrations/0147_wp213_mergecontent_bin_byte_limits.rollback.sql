-- Fail closed. Removing constraints from a live table requires review of its
-- current data, writers, dependencies and source compatibility at that time.
BEGIN;
DO $guard$ BEGIN
 RAISE EXCEPTION '0147 automatic rollback disabled; live-state review required';
END $guard$;
ROLLBACK;
