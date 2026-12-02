# EP301 isolated PostgreSQL/Npgsql repository test

This project compiles the local `CarrierCategoryReadStore.cs` via a source link. It only connects to a purpose-created, disposable PostgreSQL 14 cluster at `127.0.0.1:15545`, database `ep301_read_qa`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ep301-read-qa/data`; before creating synthetic schema it checks live server address, port, database, data directory and the separately generated local `cluster-id.txt`, refusing the known production cluster ID. Credentials are read only from an isolated one-time pgpass file; no password is stored here. To reproduce, separately provision an isolated cluster with these exact properties and verify it before starting, stopping or removing; no cluster setup or deletion script is supplied. Project source links do not independently prove byte identity of compiled DLLs.

2026-12-03: the repository test executed on this disposable PG14 cluster and passed 9 synthetic assertions: status, nullable fields, literal wildcard/SQL-looking strings and Unicode, case-insensitive search, empty results, missing SELECT denial and 501 result cap. After independently checking live target identity, data directory, loopback and path reparse status, the cluster was stopped and its synthetic data and one-time credentials removed; port 15545 refused connections. This does not test production data, real app session, Function/data scope, HTTP routing or write operations.

Run after cached Npgsql restore from an empty local feed:

```powershell
dotnet restore tests/isolated/ep301-read-pg/Ep301ReadPg.csproj --source D:\YMes\.tools\ep301-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/ep301-read-pg/Ep301ReadPg.csproj
```
