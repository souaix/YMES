# SS311 read-only PostgreSQL/Npgsql synthetic checks

This source-links `SerialMaxRead.cs` and runs `PostgresSerialMaxReadSource` with a fake authorization gate and synthetic data. No production route, credentials, table, ACL or writer is used. On-disk source SHA-256 `a297afcf42d398af9d5135f6bec4d97a04754b9bf02452a95ea074ac90dd8688` is checked, but this check does not independently prove the compiled DLL byte provenance.

Run from repository root with a separately provisioned disposable PostgreSQL 14 cluster at `127.0.0.1:15556`, database `ss311_read_qa`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ss311-real-read-qa/data`, with one-time `cluster-id.txt` and `pgpass.txt` in its parent. The program checks live cluster ID, address, port, DB and data directory before creating any fixtures, rejects the known production ID, and fails on existing fixture schema/role. Fixture failure can leave synthetic objects in the disposable cluster. No setup, stop or deletion scripts are provided; independently verify identity and paths before cleanup. A synthetic SELECT-only role is used through the connection role option.

```powershell
dotnet restore tests/isolated/ss311-read-pg/Ss311ReadPg.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet build tests/isolated/ss311-read-pg/Ss311ReadPg.csproj --no-restore
dotnet tests/isolated/ss311-read-pg/bin/Debug/net9.0/Ss311ReadPg.dll
```

On 2026-12-03, 14 synthetic PG14/Npgsql checks passed: four-key ordered pagination, positive/negative 19-digit extrema, JSON string precision, NULL versus zero, Chinese and emoji ordering examples, case-sensitive literal wildcard/SQL-like input, numeric NaN fails closed without rows, and revoked SELECT returns 503. The cluster, temporary credentials and synthetic data were removed after checking live identity and path/reparse safety. No HTTP, real actor/ACL, production collation or mutation was tested. No claim is made of Oracle LIKE wildcard parity or snapshot consistency across pages.
