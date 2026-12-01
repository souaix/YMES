-- Fail closed: a later reviewed rollback must check current data and dependencies.
BEGIN;
DO $guard$ BEGIN
 RAISE EXCEPTION '0146 automatic rollback disabled; live-state review required';
END $guard$;
ROLLBACK;
