# SS502 isolated PostgreSQL / Npgsql integration test

This project links `../ss502-filter-ast/Candidate.cs` directly and executes its generated Npgsql commands against **synthetic tables only** in a dedicated disposable PostgreSQL 14 cluster. It never connects to the YMES server or reads production data. It checks the on-disk `Candidate.cs` SHA-256 before connecting (this does not prove the DLL contains those bytes) and verifies `pg_control_system()` system identifier, database name, loopback address/port and exact test data directory before creating the fixture schema or rows. Any mismatch aborts.

Required isolated cluster: `127.0.0.1:15544`, database `ss502_ast_qa`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ss502-ast-qa/data`, `cluster-id.txt` containing the disposable cluster's system identifier, and an isolated-cluster libpq `pgpass.txt` in its parent directory. Use a newly initialized loopback-only cluster and a one-time password; never copy real credentials. The test fails if `"QA"` already exists; recreate the disposable cluster for another run. Do not relax target checks. Stop and remove only the positively identified disposable test cluster and its credentials after testing.

Run after cached-package restore from an empty local feed:

```powershell
dotnet restore tests/isolated/ss502-filter-ast-pg/Ss502FilterAstPg.csproj --source D:\YMes\.tools\ss502-empty-feed -p:NuGetAudit=false
dotnet build tests/isolated/ss502-filter-ast-pg/Ss502FilterAstPg.csproj --no-restore
dotnet tests/isolated/ss502-filter-ast-pg/bin/Debug/net9.0/Ss502FilterAstPg.dll
```

The tests cover typed literal injection-shaped values, quotes, `%`/`_`/backslash, Unicode, AND/OR, integer bounds, NULL-row behavior, intentionally broad empty contains, fake function mapping and 101-row SQL LIMIT. This is SQL integration only: it does not test real authorization or row scope, HTTP/request size, dates, NULL predicates, production schema/collation, pagination, 101-row handler overflow, updates or transactions.

2026-12-02: executed on the positively identified disposable PostgreSQL 14 loopback cluster; exit 0 and 13 synthetic PostgreSQL/Npgsql assertions passed. The on-disk Candidate.cs SHA was `e9ab5794a5892fc781406ef23396191c201813b57364c25521d542bce54e4e28`; the compiled DLL was not independently byte-bound to that file, so exact source provenance is not proven. The separate isolated handler tests passed 20 synthetic assertions. After verifying the local cluster identity, the test server was stopped, port 15544 refused connections, and its test data and one-time credentials were removed. Automated setup and cleanup scripts were removed after review identified gaps in failure cleanup and pre-stop live target validation. For reproduction, independently provision a disposable local cluster meeting the target requirements above; verify the actual data directory, loopback port, database, cluster identifier, and paths before starting, stopping or removing it. This repository does not automate cleanup. Build from the intended source immediately before running; the existing on-disk source check does not independently verify the compiled DLL.

2026-12-03: normalized Candidate.cs line endings without changing logic. Its current on-disk SHA-256 is `0cb617a1ff6613e22be360ea87c86572a4be91d5d359be9a1f522115e172ab7d`; the integration guard expects this value. The older SHA above records the file present during the 2026-12-02 run and is not evidence that the compiled DLL was byte-bound to it. The integration test has not been rerun against PostgreSQL after this line-ending-only change.
