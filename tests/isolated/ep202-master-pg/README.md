# EP202 master read: isolated PostgreSQL tests

This test links the isolated `ep202-master-read/Candidate.cs` and exercises its `PostgresSource` against synthetic data only. It is not a production route, real identity/ACL test, or deployment. The fixture uses a test-only SELECT role and the candidate opens a READ ONLY transaction; the login used to create the fixture is a test-cluster superuser, so this is not an end-to-end least-privilege credential test.

Run from the repository root: the harness resolves `tests/isolated/ep202-master-read/Candidate.cs` from that working directory and checks its on-disk hash. It then connects only to the fixed home-PC target `127.0.0.1:15550`, database `ep202_master_qa`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ep202-master-qa/data`, and validates live system identifier, address, port, database and data directory before creating any fixture. The on-disk hash does not independently prove that the compiled DLL contains the same bytes. The code requires a disposable local cluster with one-time `pgpass.txt` and `cluster-id.txt` at that fixed path; never use production credentials or relax these guards. It intentionally fails if the test schema or role already exists. There is no automatic setup or cleanup here: independently verify live identity, port, data directory and paths before stopping or deleting any test cluster. The test role and data exist only in that cluster.

From this repository checkout, using a cached Npgsql package and an empty local feed:

```powershell
dotnet restore tests/isolated/ep202-master-pg/Ep202MasterPg.csproj --source D:\YMes\.tools\ss502-empty-feed -p:NuGetAudit=false
dotnet build tests/isolated/ep202-master-pg/Ep202MasterPg.csproj --no-restore
dotnet tests/isolated/ep202-master-pg/bin/Debug/net9.0/Ep202MasterPg.dll
```

2026-12-03: 14 assertions passed against disposable PostgreSQL 14.25 with C locale. They covered four IssueState values; nullable numeric/audit and timestamp mapping; category/`C` ordering; literal `%`/`_` and SQL-looking search text; ASCII uppercase search; C-locale non-ASCII case limitations; 500 results accepted and 501 rejected; and loss of SELECT producing a sanitized 503. An initial harness run used two backslashes in a fixture and failed an ordering assertion; the fixture was corrected and the synthetic schema was reset after target identity validation, then all 14 passed. The PG cluster, synthetic data and one-time credentials were removed after live identity/datadir/port/database and path reparse verification; 15550 refused connections. These results do not establish real Function entitlement, production database collation, API/HTTP behavior or performance.

The on-disk Candidate.cs SHA at the run was `14024e0462a35d2559e7635070bf6ca506dfb9580644e0c2819e5bd0c398660a`. The original temporary harness used a hard-coded checkout path; the current version instead resolves the source from the repository-root working directory and has been built, but has not been rerun against PostgreSQL after that path change. Build-time source provenance is not independently proven by the runtime file-hash check.
