-- Deliberately non-destructive: review live dependencies, data, grants and
-- tested backups before choosing a separate recovery action. Never auto-drop.
BEGIN;
DO $blocked$
BEGIN
 RAISE EXCEPTION '0149 rollback intentionally unavailable; inspect live state and recovery plan';
END $blocked$;
ROLLBACK;
