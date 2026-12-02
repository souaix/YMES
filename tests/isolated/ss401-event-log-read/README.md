# SS401 event log: isolated read candidate

This candidate is not registered as an endpoint and has no DB adapter, production connection, credentials, real session, Function ACL or data-scope implementation. The source and ACL used by its tests are synthetic. It performs no writes, deletion, grants or schema changes. Existing `"YMES".tblsyseventlog` is shared audit data; deployed `ymes_app` has INSERT but no SELECT, and this candidate does not alter privileges.

The fixed command projects the seven source columns; requires inclusive `timestamp without time zone` endpoints, explicitly uses .NET `DateTimeKind.Unspecified`, and limits the interval to 31 days as a **candidate policy**, not a legacy rule. Exact UserID, ServiceName and KeyField filters plus a literal KeyValue prefix use typed parameters. `%`, `_`, backslash and SQL-looking input are literal, deliberately differing from the old unescaped LIKE semantics. Casing, Unicode, source timezone, DST ambiguity and local-to-server timestamp conversion remain integration decisions; no UTC instant should be silently reinterpreted. Length checks use UTF-16 units and NUL/malformed surrogate rejection, not proven Oracle VARCHAR2 BYTE semantics.

The table has no verified unique key. There is **no pagination** or fabricated row identity; output is ordered by RecordDate only, and tie order is unspecified. A source must fetch at most 101 matching rows. More than 100 results returns 413 with no partial rows; the client must narrow the range or filters. The handler also rejects a result whose text fields exceed 128 KiB in aggregate UTF-8, without returning partial rows. This is not a serialized JSON size or database scan/memory bound: a future real adapter and HTTP layer must enforce payload/resource limits before loading large text, cancellation and timeouts.

2026-12-02: a separate disposable PostgreSQL 14.25 cluster and Npgsql 9.0.3 test-only adapter executed the exact command from Candidate.cs SHA-256 `75a28d12ae61f7d7d28bdcbf3e9e2b5bdaa873a458b8f3e917e57c8cd01a2ef7` against synthetic rows. All 14 checks passed: same-second duplicates, literal `%`, `_` and backslash, non-BMP prefix, SQL-like inputs, nullable fields, inclusive endpoints and excluded outside times, exactly 100 rows accepted, and 101 read then rejected with no partial response. The local cluster identity was verified before setup; its process, data and temporary credentials were removed. The harness lives outside the repo in `.tools/ss401-event-read-pgqa` and is not a production adapter.

The fake source approximates literal ordinal comparisons; the PostgreSQL checks use a limited synthetic dataset and `C` locale, and do not prove production collation or source behavior, cardinality under concurrent writes, HTTP status mapping, actual session/ACL, data scope, or retention policy. Real integration requires an approved audit-log read authorization and column/row scope, a reviewed server time policy, DB-side limits, a real adapter and measured SQL plans, verified semantic equivalence, and an independent stable pagination/snapshot design if larger sets are needed. No existing audit records were read.

Run using cached Npgsql 9.0.3 and an empty local feed:

```powershell
New-Item -ItemType Directory -Force D:\YMes\.tools\ss401-event-empty-feed | Out-Null
dotnet restore tests/isolated/ss401-event-log-read/Ss401EventLogRead.csproj --source D:\YMes\.tools\ss401-event-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/ss401-event-log-read/Ss401EventLogRead.csproj
```
