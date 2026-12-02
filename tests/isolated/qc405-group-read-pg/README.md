# QC405 disposable PostgreSQL test

On 2026-12-03 this test compiled the linked `../qc405-group-read/Candidate.cs` and ran 11 assertions on a new local PostgreSQL 14 cluster, using synthetic data only. It tested four states, nullable fields and timestamps, decimal mapping, literal `%_` and SQL-like input, ASCII case matching, the C-locale accented case difference, fixture ordering, 500/501 results, and failure after revoking SELECT from the test role. The test role is selected via a connection role option; the permission gate is fake. No HTTP, real identity, production ACL, or production data was tested. C-locale observations do not establish other locale, Chinese search, Oracle parity, or performance. The linked source was compiled during the run; this harness does not bind the compiled DLL to an independently checked source hash.

The test creates and changes a schema, table, role and data. Run it **only** against a newly created disposable local cluster, never an existing or production cluster. It expects `127.0.0.1:15574`, database `ymes`, and the exact data directory `D:/YMes/.tools/pg14-local-qa-20261202/qc405-read-qa/data`. The directory must contain one-time `cluster-id.txt` and `pgpass.txt` for that cluster. The test compares the live identifier, IP, port, database and data directory before issuing DDL, and rejects the known production identifier; those checks do not make an existing database safe to use. Cluster creation and verified cleanup are manual and are not provided in this repository.

From the repository root after preparing that disposable cluster, with .NET 9 and Npgsql 9.0.3 in the local cache:

```powershell
dotnet restore tests/isolated/qc405-group-read-pg/Qc405GroupReadPg.csproj --source D:\YMes\.tools\empty-nuget
dotnet run --project tests/isolated/qc405-group-read-pg/Qc405GroupReadPg.csproj --no-restore
```

The tested cluster was stopped after its live identity was verified; its data and one-time credentials were deleted and port 15574 was confirmed free. See the companion README for the candidate's authorization, scope and contract limits.
