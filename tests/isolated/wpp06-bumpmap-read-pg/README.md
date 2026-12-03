# WPP06 disposable PostgreSQL synthetic checks

On 2026-12-03, a fresh PostgreSQL 14.25 local cluster with C locale and synthetic fixtures ran 13 assertions against the linked candidate command and `PostgresBumpSource`: state key order and numeric mapping, projected fields and timestamp kind, literal `%_`, ASCII case distinction and Unicode prefix, SQL-like input, inclusive timestamp endpoints and fractional-second exclusion, history ordering, two pages, fake permission denial, already-cancelled request propagation, revoked SELECT failing closed and the other table remaining readable. Nullable `bumpcode` was present in fixtures but is not projected. The original 46 fake handler/command assertions also passed after adding the adapter.

The schema was hand-transcribed from the two table definitions in migration 0145 for synthetic testing; the guarded migration itself was not run. SELECT was granted only to a temporary test role using a connection role option. The gate is fake, with no real HTTP, login, Function/data ACL, production DB or deployed route. Tests did not cover timeout, backslash, all collation variants, multibyte BYTE boundaries, SQL cancellation after execution began, cross-page concurrency or performance. Timestamp/locale and candidate scope limits remain in the companion README. Source-linked code was compiled during the run but the harness does not independently byte-bind the DLL to the checked source hash.

The test **creates and changes schema, tables, a role and data**. Run only against a newly created disposable local cluster. It requires `127.0.0.1:15575`, database `ymes`, data directory `D:/YMes/.tools/pg14-local-qa-20261202/wpp06-read-qa/data`, and one-time `cluster-id.txt`/`pgpass.txt` in the parent run directory. It checks live database, IP, port, data directory, identifier and excludes the known production identifier before issuing DDL. These checks do not make any existing database safe. Cluster preparation and identity-verified cleanup are manual and are not included in this repo.

From the repository root, with .NET 9 and Npgsql 9.0.3 already in the local package cache:

```powershell
dotnet restore tests/isolated/wpp06-bumpmap-read-pg/Wpp06BumpMapReadPg.csproj --source D:\YMes\.tools\empty-nuget -p:NuGetAudit=false
dotnet run --project tests/isolated/wpp06-bumpmap-read-pg/Wpp06BumpMapReadPg.csproj --no-restore
```

The test cluster used system ID `7714859351597149320`. After verifying live ID, path, database, address, port and non-reparse ancestors, it was stopped; data and one-time credentials were removed and port 15575 confirmed free.
