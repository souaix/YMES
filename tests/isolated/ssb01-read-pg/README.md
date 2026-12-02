# SSB01 read: isolated PostgreSQL/Npgsql test

This project source-links `TestRecipeBasisRead.cs` and runs its actual read-only PostgreSQL source against synthetic fixtures with a fake permission gate. It does not register a route, verify real Function/data permissions, read production data, or exercise HTTP. The on-disk source hash check does not independently bind compiled DLL bytes to that source.

Run from the repository root. A separately provisioned disposable PG14 cluster must have endpoint `127.0.0.1:15555`, database `ssb01_read_qa`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ssb01-read-qa/data`, and one-time `cluster-id.txt` and `pgpass.txt` in its parent. Before creating fixtures the program verifies live system identifier, address, port, database, and data directory and rejects the known production system identifier. Never use production credentials or remove these guards. Schema and role must be absent; if a fixture step fails, it can leave synthetic objects in the disposable cluster. No setup, stop, or deletion scripts are included. Independently verify the live identity and paths before cleanup. The synthetic reader uses the PostgreSQL connection role option and is not the production application role.

```powershell
dotnet restore tests/isolated/ssb01-read-pg/Ssb01ReadPg.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet build tests/isolated/ssb01-read-pg/Ssb01ReadPg.csproj --no-restore
dotnet tests/isolated/ssb01-read-pg/bin/Debug/net9.0/Ssb01ReadPg.dll
```

On 2026-12-03 this repository test passed 16 synthetic PG14/Npgsql assertions, with on-disk source SHA-256 `57e6aaf3399997d41888db3e87a9de324b4d8ce6bf8f3f56b05540157644ab38`. Scope: 17-field mapping and nullable values, numeric/time, state -1/0/1/2, both-key C ordering, literal punctuation/SQL-shaped search, ASCII case, C-locale é/É, 500/501, and revoked SELECT returning 503. C-locale non-ASCII behavior and untested Chinese search do not establish production collation. This does not verify production auth or ACL, reverse proxy, deployment, actual business data, or full application HTTP. The disposable cluster, synthetic data and one-time credentials were removed after verifying live identity, data directory, port, database and path/reparse checks.
