-- Intentionally fail closed. A production rollback requires a fresh separate review.
DO $reject$ BEGIN
 RAISE EXCEPTION 'QC218 rollback is intentionally disabled; independently review current data and dependencies';
END $reject$;
