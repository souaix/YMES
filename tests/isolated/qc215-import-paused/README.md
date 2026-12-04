# QC215 import write pause: isolated MVC test

Run `powershell -NoProfile -File tests/isolated/qc215-import-paused/run.ps1` from the repository root. This pins the real controller and model SHA, starts real ASP.NET MVC on a loopback-only ephemeral port, and substitutes an in-memory repository spy. The sentinel Npgsql data source is never opened. No DB, production API, or production credentials are used.

The checks cover anonymous denial, two authenticated import attempts returning 503 before any repository call, the reconciliation message, and preserved check/preview/template controller routing. The repository is a spy, so this does not validate actual Excel parsing, PostgreSQL, production cookies, or deployment. A test pass means the paused candidate is safe against new writes through this action; it does not establish the outcome of earlier or concurrent writes or protect other write routes.

When deployed, users cannot complete imports until durable server-side idempotency, identifiable per-row outcomes and recovery, transactional correctness, and integration tests are ready. A 503 returned *after* an uncertain write alone is insufficient: older clients may retry. This candidate always rejects the import before invoking the repository. It remains local until separately deployed.
