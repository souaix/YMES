# EP202 master read candidate

This directory contains an isolated candidate, not a registered endpoint. `Handler` checks an injected server-owned Function permission before invoking the source, rejects missing actor, denial, policy failure, invalid state or invalid text, and returns no partial data when the 501-row query exceeds 500. `CommandFactory` uses a fixed nine-column projection and typed parameters; `PostgresSource` uses a read-only transaction. No production credentials or grants are included. A production implementation needs a verified server-derived actor, real Function/data ACL and least-privilege DB role.

The isolated HTTP candidate in `../ep202-master-http` proposes adding `view=master&issueState={-1|0|1|2}` to the existing GET path. Requests without `view` retain the existing EP203 `issueState=2` two-field lookup response. The snapshot is a test candidate derived from, but not automatically byte-bound to, the current controller. Neither candidate is registered in the API; actual source integration, authorization and backwards compatibility must be reviewed before deployment.

`issueState` is explicit; an empty search means all records in that state. Search uses parameterized `upper` + literal `position`; `%`, `_` and backslash are not patterns. The result is bounded to 500, and is ordered by category then type in PostgreSQL C collation. UI currently performs client-side case-insensitive `includes`, which may not match PostgreSQL Unicode case handling or original WinForms collation. State/search/pagination contracts and the 500 limit need acceptance before connecting the UI. No pagination or data scope is implied. DataStamp is nullable and numeric; no default of zero is inferred.

Run, using the cached package feed:

```powershell
dotnet restore tests/isolated/ep202-master-read/Ep202MasterRead.csproj --source D:\YMes\.tools\ss502-empty-feed -p:NuGetAudit=false
dotnet run --project tests/isolated/ep202-master-read/Ep202MasterRead.csproj --no-restore
dotnet restore tests/isolated/ep202-master-http/Ep202MasterHttp.csproj --source D:\YMes\.tools\ss502-empty-feed -p:NuGetAudit=false
dotnet run --project tests/isolated/ep202-master-http/Ep202MasterHttp.csproj --no-restore
```

2026-12-03: handler/command 27 synthetic assertions and HTTP candidate 13 loopback assertions passed. HTTP uses fake login, permission and both sources. A separate disposable PG14 test exercised the real `PostgresSource` with 14 synthetic assertions: four states, nullable values, decimal and timestamp mapping, category/C ordering, literal wildcard and SQL-like input, ASCII case, C-locale accented-character non-folding, 500/501 limits, and missing SELECT becoming 503. It used a test role via SET ROLE, not a production account; candidate source SHA was `14024e0462a35d2559e7635070bf6ca506dfb9580644e0c2819e5bd0c398660a` but the DLL was not byte-bound. Cluster port 15550, test data and credentials were cleaned after identity/path verification. No real cookies, Function/data ACL, reverse proxy, shared main endpoint, real schema permissions, live business records or writes were tested. Category lookup, lifecycle, attributes, imports and all write operations remain separate work. Source Oracle trigger and BYTE/CHAR length behavior are not established here.
