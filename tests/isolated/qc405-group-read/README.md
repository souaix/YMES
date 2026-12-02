# QC405 group read: isolated candidate

This is an unregistered candidate, not an HTTP endpoint. It does not modify the production Program, open a production connection, or grant database privileges. It reads the ten source fields of `YMES.tblqcholddispgroupbasis`, including nullable `DataStamp` and timestamps, across all four fixture states. The group list alone cannot complete the existing UI: user options, members, all mutations and approval remain unimplemented.

The handler requires an actor, an injected permission check and a source. Missing dependencies fail closed; denied access and failures return 403 and 503 respectively. The injected Boolean gate is only a test abstraction: it does not establish login, FunctionKey QC405 authorization, or row-level scope. Before any real registration, prove that each authorized actor may read the entire result, or pass a trusted scope to the SQL and test it. No production gate or grant is supplied here.

Only `GroupNo` is accepted as a search field. The fixed typed SQL uses literal substring matching, C ordering and a 501-row read cap; more than 500 rows return 413 with no partial results. This cap and response require agreement with the real API/UI contract. Search case folding depends on PostgreSQL collation and Unicode; source Oracle matching and sorting have not been established. No pagination, stable multi-request snapshot, or performance test is claimed. Oracle DATE is second precision while PostgreSQL timestamp can contain fractions; DTO time zone, precision and final JSON contract remain unverified.

From the repository root, with .NET 9 and Npgsql 9.0.3 available in the local package cache:

```powershell
dotnet restore tests/isolated/qc405-group-read/Qc405GroupRead.csproj --source D:\YMes\.tools\empty-nuget
dotnet run --project tests/isolated/qc405-group-read/Qc405GroupRead.csproj --no-restore
```

On 2026-12-03, 21 synthetic assertions passed with fake gate/source: authorization failures, input/UTF-16, cancellation, parameterized literal SQL, nullable output, and 500/501 handling. Fake duplicate rows test only the cap, not a valid primary-key dataset. This suite does not exercise HTTP, real login, real ACL, or a database. The separate `qc405-group-read-pg` suite exercises the real query on disposable PostgreSQL with synthetic data.
