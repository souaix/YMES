# SS202 disposable PostgreSQL test

On 2026-12-03 the linked SS202 candidate was compiled and tested with 12 assertions against fresh local PostgreSQL 14.25, C locale, and synthetic fixtures. Tests cover four states; class/key order; nullable fields, decimal, numeric and unspecified timestamp mapping; literal `%_` and SQL-like search; ASCII case and an accented C-locale distinction; status filtering; two pages; already-cancelled request; and missing SELECT returning 503. A SQL-like Condition value was returned as literal data and never executed. The test schema was hand-transcribed from the source/PG reference, not the result of running a production migration. A connection role option selected a temporary SELECT-only role; handler permission was fake.

The harness creates and modifies a schema, table, role and rows. Run **only** on a newly created disposable local cluster. It requires `127.0.0.1:15576`, database `ymes`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ss202-read-qa/data`, and one-time `cluster-id.txt` and `pgpass.txt` under the parent run directory. It checks database, server address, port, data directory and identifier, and rejects the known production identifier before DDL. These checks do not make an existing database safe. Preparing the cluster and identity-verified cleanup are manual and are not supplied in this repository.

```powershell
dotnet restore tests/isolated/ss202-parameter-read-pg/Ss202ParameterReadPg.csproj --source D:\YMes\.tools\empty-nuget -p:NuGetAudit=false
dotnet run --project tests/isolated/ss202-parameter-read-pg/Ss202ParameterReadPg.csproj --no-restore
```

This is not a test of real HTTP/login/Function ACL, row or field scope, production DB/permissions, SQLCMD or any write path. C-locale tests do not prove other locale or Oracle matching, and Chinese search, timeout, cancellation during execution, concurrent offset paging and performance remain untested. The compiled source link has no independent DLL byte binding. Test cluster ID `7714862251705808504` was checked against live data directory/database/address/port and non-reparse ancestors before stopping; its data and temporary credentials were removed and port 15576 was free.
