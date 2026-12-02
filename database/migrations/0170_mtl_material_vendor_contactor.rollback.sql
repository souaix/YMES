-- No automatic rollback: restore and dependency assessment require a separate reviewed plan.
DO $$ BEGIN RAISE EXCEPTION '0170 automatic rollback forbidden'; END $$;
