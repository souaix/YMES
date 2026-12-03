# UR201 real MVC and synthetic PostgreSQL test

This test source-links the actual read controller and Npgsql source into a test-only ASP.NET Core host. Its header authentication and permission gate are synthetic and do not implement production cookie authentication, FunctionKey UR201 entitlement, or row/field scope. Neither the permission gate nor source is registered in the production application, and the test does not connect to production, grant production privileges, or deploy anything.

The test requires a newly initialized disposable PostgreSQL cluster at `127.0.0.1:15580`, database `ymes`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ur201-http-pg-qa/data`, with `cluster-id.txt` and one-time `pgpass.txt` in its parent. Before any test-only DDL/DML, the harness compares the live system ID with the file, rejects a known production ID, and checks the database, address, port, and data directory. Never use an existing or production cluster. It creates a synthetic schema/table and SELECT-only test role, then revokes that role's SELECT to test failure. This fixture is hand-transcribed, not a migration. Provision and clean up the cluster separately after verifying live identity and filesystem paths; each run needs a fresh cluster.

From the repository root, after provisioning the dedicated cluster and temporary credentials:

```powershell
dotnet restore tests/isolated/ur201-read-http-pg/Ur201ReadHttpPg.csproj --source D:\YMes\.tools\empty-nuget -p:NuGetAudit=false
dotnet build tests/isolated/ur201-read-http-pg/Ur201ReadHttpPg.csproj --no-restore
dotnet run --project tests/isolated/ur201-read-http-pg/Ur201ReadHttpPg.csproj --no-build --no-restore
```

On 2026-12-03, one disposable PostgreSQL 14 cluster passed 23 checks using true MVC and synthetic data: missing identity/gate/source, denied access before read and server actor, gate exception, invalid paging/state/NUL/length, 14-column JSON and NULL, four states, lower-case stored key, no-store, literal `%_`, state filtering, two pages, no POST, sanitized missing-SELECT 503, and pre-cancellation. Before cleanup the cluster ID, database, loopback port, data directory and ancestor paths were checked; the cluster and temporary credentials were removed and 15580 was no longer listening. Source-linking does not independently bind the resulting DLL bytes to source hashes.

The controller is discoverable through the existing application's `MapControllers` if its assembly is deployed. The current candidate path is `GET /api/usr/departments`; no existing same-name controller was found by repository search. With the gate or source missing, authenticated requests return 503. No UI is wired to it. Before deployment or registration, verify the exact API contract, all consumers, real login and entitlement, and row/field scope. A boolean gate cannot restrict individual rows: prove full-scope access or redesign the query to apply a trusted scope.

The query uses literal case-insensitive DepartmentNo substring matching via PostgreSQL `upper`, optional state `-1/0/1/2`, C-ordered original keys, pages 1–100000 and page size 1–100. These are candidate choices, not established Oracle/UI equivalence. `upper` depends on PostgreSQL locale and Unicode; byte-versus-character lengths, date/time and JSON representations, cross-request pagination consistency, concurrency, cancellation during a running query, performance and other locales remain unverified. The response has no total count. No mutation, shift cascade, workflow, production authorization or complete UI is covered.
