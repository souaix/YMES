-- WP112 0148 rollback deliberately fails closed; decide any recovery manually
-- after checking current objects, dependencies, data, grants and backups.
BEGIN;
DO $blocked$
BEGIN
  RAISE EXCEPTION '0148 rollback is intentionally unavailable; inspect live state and recovery plan';
END $blocked$;
ROLLBACK;
