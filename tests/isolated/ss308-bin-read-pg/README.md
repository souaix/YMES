# SS308 disposable PostgreSQL adapter test

On 2026-12-03 the source-linked `PostgresBinSource`, `BinCommand` and candidate handler passed 16 assertions on a new local PostgreSQL 14.25 cluster, C locale, with synthetic data: tie order, nullable/decimal/unspecified timestamp mappings, NULL BinOrder last, literal `%`, `_`, backslash, SQL-like input, Chinese/non-BMP and C-locale accented comparison, pagination, DataStamp numeric NaN returning 503 rather than zero, fake anonymous/denied gate, pre-cancellation and missing SELECT returning 503. The original 27 fake-source/command checks also passed. BinOrder NaN, cancellation during SQL execution, other collation variants, cross-page concurrency and performance were not tested. The seven-column schema was hand-transcribed from reference, not obtained by running a production migration. A temporary SELECT role was selected with a connection role option; authorization was fake.

The harness creates and changes a schema, table, role and rows. Use **only** a new disposable local cluster, never an existing or production instance. It requires `127.0.0.1:15578`, database `ymes`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ss308-adapter-qa/data`, and one-time `cluster-id.txt`/`pgpass.txt` under the parent run directory. Before DDL it checks live ID, database, address, port and directory and rejects the known production ID; this does not make an existing database safe. Cluster preparation and identity-verified cleanup are manual and not supplied in this repo.

```powershell
dotnet restore tests/isolated/ss308-bin-read-pg/Ss308BinReadPg.csproj --source D:\YMes\.tools\empty-nuget -p:NuGetAudit=false
dotnet run --project tests/isolated/ss308-bin-read-pg/Ss308BinReadPg.csproj --no-restore
```

Test cluster `7714867814932313108` was identity/path/port/database verified, stopped, and its synthetic data and one-time credentials removed; port 15578 was free. Source-link compilation does not independently byte-bind a DLL to the on-disk source hash. No real HTTP, identity, Function/data ACL, production DB or permission was tested. No dynamic Bin columns, Bin add/delete, production write or grant is implemented.
