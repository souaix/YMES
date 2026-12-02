# SSB03 read: isolated PostgreSQL/Npgsql test

This project source-links the local `MoChooseWaferRead.cs` and runs its real read-only PostgreSQL source with synthetic fixtures and a fake permission gate. It does not register a route, validate real Function/data ACL or credentials, or connect to a production database. The source hash is checked on disk, but that check does not independently bind the compiled DLL to those bytes.

Run from the repository root. A separately provisioned disposable PG14 cluster must use the fixed local endpoint `127.0.0.1:15553`, database `ssb03_read_qa`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/ssb03-read-qa/data`, with one-time `cluster-id.txt` and `pgpass.txt` in its parent. The program checks system identifier, address, port, database and data directory before creating any fixture, and refuses the known production system identifier. Never use production credentials or remove these checks. The test fails if its schema/role already exists. No setup, stop, or deletion scripts are included; independently verify live identity and paths before cleanup. A synthetic SELECT-only role is used through the PostgreSQL connection role option, not a production account.

```powershell
dotnet restore tests/isolated/ssb03-read-pg/Ssb03ReadPg.csproj --source D:\YMes\.tools\ss502-empty-feed -p:NuGetAudit=false
dotnet build tests/isolated/ssb03-read-pg/Ssb03ReadPg.csproj --no-restore
dotnet tests/isolated/ssb03-read-pg/bin/Debug/net9.0/Ssb03ReadPg.dll
```

2026-12-03: the repo version passed 12 assertions on a new local disposable PG14 cluster. It checks 15-column nullable/numeric/timestamp mapping, literal punctuation and SQL-like text, C ordering, ASCII case behavior, C-locale é/É behavior, 500/501 result cap, and missing SELECT returning 503. It does not establish Chinese search behavior, production collation, true permissions, HTTP, or deployment. The test cluster, synthetic rows and one-time credentials were removed after verifying its live ID, data directory, port, database and absence of reparse points. The checked source SHA-256 was `fcf22744175fa581aff49e0b9b4586bb1f36e331f7c1cfba85473e9f8c08dd84`.
