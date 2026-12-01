-- Fail closed: reviewed live data/dependencies require a separate rollback plan.
BEGIN;
DO $guard$ BEGIN
 RAISE EXCEPTION '0145 automatic rollback disabled; manual review required';
END $guard$;
ROLLBACK;
