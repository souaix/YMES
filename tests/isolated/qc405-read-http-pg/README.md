# QC405 real MVC and synthetic PostgreSQL test

This source-links the actual QC405 read controller and Npgsql source into a test-only ASP.NET Core host. The host uses a synthetic header authentication scheme and mutable fake permission gate; it is not the production host, cookie authentication, FunctionKey authorization or row/field scope. The gate/source are not registered in the production application. No production database, grants, route deployment or business data are used.

The harness requires a newly created disposable PostgreSQL cluster on loopback `127.0.0.1:15579`, database `ymes`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/qc405-http-pg-qa/data`, and `cluster-id.txt` and one-time `pgpass.txt` in its parent. Before executing its test-only DDL/DML, it verifies the live system identifier against that file, rejects a known production identifier, and checks the database, address, port and data directory. Never point it at an existing or production cluster. The harness creates a synthetic schema/table and test role, grants that role only the test SELECT, and later revokes it. The table is a hand-transcribed fixture, not a production migration. Provision and clean up the cluster separately after verifying its live identity and filesystem paths. It must be fresh for each run.

From the repository root, after creating that dedicated cluster and supplying its ephemeral credentials:

```powershell
dotnet restore tests/isolated/qc405-read-http-pg/Qc405ReadHttpPg.csproj --source D:\YMes\.tools\empty-nuget -p:NuGetAudit=false
dotnet build tests/isolated/qc405-read-http-pg/Qc405ReadHttpPg.csproj --no-restore
dotnet run --project tests/isolated/qc405-read-http-pg/Qc405ReadHttpPg.csproj --no-build --no-restore
```

On 2026-12-03 a dedicated PG14 cluster and synthetic data passed 19 checks: missing identity/gate/source, denial before reading and server actor, gate failure, query validation, ten-column JSON and nullable values, four states, no-store, literal `%_` search, no POST, 500 accepted / 501 rejected without partial results, missing SELECT returns a sanitized 503, and pre-cancellation. The cluster identity was verified before stopping; its directory and one-time credentials were removed and port 15579 was no longer listening. Source links do not independently prove the compiled DLL bytes.

The actual controller is discoverable by the application's existing `MapControllers` if deployed. With its gate/source absent, an authenticated request returns 503. In particular OP101 already calls this same lookup, so deployment would change that request from the previous missing-route 404 to 503. Before any registration or deployment, verify both consumers' contracts and authorization; a QC405 boolean gate alone does not establish OP101 access or data scope. Production app SELECT has not been granted.

The query returns all four states, treats GroupNo as a literal substring, uses fixed parameters and caps results at 500, returning 413 with no partial result on overflow. The cap, JSON/date/precision contract, Unicode/locale case folding, performance and behavior under concurrent changes need production-contract verification. A boolean permission cannot enforce a restricted row scope: prove full-scope access or redesign the source to apply a trusted scope in SQL. The user-options, members, mutation and workflow endpoints remain unimplemented; a complete UI is not established by this test. Test assertions do not establish real HTTP authentication, actual ACL, production data, Oracle collation or concurrency semantics.
