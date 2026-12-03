# SS308 real MVC and synthetic PostgreSQL test

The test source-links the actual Bin read controller, fixed query and Npgsql source into a test-only ASP.NET Core host. Its header authentication and permission gate are synthetic; they do not implement production cookie authentication, FunctionKey SS308 entitlement, or row/field scope. Neither permission gate nor source is registered in the production app. No production DB, grant, deployment, Bin mutation or dynamic column DDL is used.

This harness requires a **new disposable** PostgreSQL cluster on `127.0.0.1:15581`, database `ymes`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ss308-http-pg-qa/data`, with `cluster-id.txt` and one-time `pgpass.txt` under its parent. Before any test DDL/DML it verifies the live ID against that file, rejects a known production ID, and checks database, address, port and data directory. Never target an existing or production cluster. It creates a hand-transcribed synthetic table and SELECT-only test role and later revokes its SELECT; it is not a production migration. Provision the fresh cluster and clean it up separately after verifying its live identity and filesystem paths.

From the repository root, after provisioning that dedicated cluster and temporary credentials:

```powershell
dotnet restore tests/isolated/ss308-read-http-pg/Ss308ReadHttpPg.csproj --source D:\YMes\.tools\empty-nuget -p:NuGetAudit=false
dotnet build tests/isolated/ss308-read-http-pg/Ss308ReadHttpPg.csproj --no-restore
dotnet run --project tests/isolated/ss308-read-http-pg/Ss308ReadHttpPg.csproj --no-build --no-restore
```

On 2026-12-03, one disposable PG14 cluster passed 22 checks using true MVC and synthetic data: missing identity/gate/source, denial before read and server actor, gate exception, paging/search validation, seven fields and timestamp, BinOrder tie and NULL placement, no-store, literal `%` and Unicode, two-page tie order, no POST, DataStamp NaN fails closed, missing SELECT sanitized, and pre-cancellation. The cluster ID, DB, loopback port, data directory and path ancestors were checked before cleanup; the cluster and temporary credentials were removed and port 15581 was no longer listening. Source-linking does not independently bind compiled DLL bytes to source hashes.

The controller is discoverable by the existing `MapControllers` if deployed. Its candidate route is `GET /api/sys/bins`; repo search found no existing matching main Bin controller, while other modules independently query the same table. With gate/source absent, authenticated requests return 503. Before deploying or registering dependencies, verify all consumers, the exact API contract, real identity and entitlement, and row/field scope. A boolean gate cannot enforce restricted rows; establish full-scope authorization or change the source to apply trusted scope.

The candidate orders by BinOrder ascending NULLS LAST and BinNo using C as a deterministic tie-break, with literal case-insensitive BinNo substring search, bounded offset pages, and no total count. This does not establish Oracle tie/null/collation parity, UTF-16 search length versus Oracle BYTE equivalence, other locales, cross-request page consistency, SQL-in-flight cancellation, performance or exact timestamp/JSON contract. Only DataStamp NaN is exercised in this run. Actual cookie / Function / data authorization, production data, UI, writes, usage checks and dynamic Bin columns remain unverified.
