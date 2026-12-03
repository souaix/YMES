# SS202 MES parameter list — isolated candidate

This is a standalone, unregistered read candidate for the existing `YMES.tblsysmesparameter`. It does not register routes, create a production data source, grant permissions, connect to production, execute arbitrary SQL or invoke SQLCMD. It projects the 16 source columns using a fixed SELECT; TableName, FieldName, Condition and FunctionName are **data only**, never used as executable identifiers or expressions. Some may contain internal configuration, so production field visibility and audit must be separately authorized before any exposure.

Missing actor returns 401; missing gate/source or a gate/source failure returns 503; denial returns 403 before any source read. The injected Boolean gate is a fake abstraction: it establishes neither real login nor FunctionKey SS202, per-row or per-field authorization. Before registration, prove the actor may read the full projected scope or pass a trusted server-derived scope to the query and test it. Existing application permissions, including `parameterno` column UPDATE, are not changed.

Search is a typed literal substring on ParameterNo with PostgreSQL `upper`; optional status accepts -1/0/1/2; sorting is ParameterClass then ParameterNo using C collation. Page is 1–10000, page size 1–100 and the query fetches one extra to report `HasMore`; these bounds and matching/sorting behavior are candidate design choices, not confirmed Oracle parity or final HTTP/UI contract. Case folding depends on PostgreSQL collation, and changing data between offset pages may skip or repeat rows. A bounded output and 5-second command timeout do not prove bounded DB work or performance.

On 2026-12-03, 27 synthetic handler/command assertions passed, including missing dependencies, denial, error, four state filters, bounds, UTF-16 validation, literal injection-like input, cancellation and typed parameters. Source data and gate were fakes; no HTTP or database was used in that suite. The companion `ss202-parameter-read-pg` suite ran 12 real-query assertions against synthetic disposable PostgreSQL, not formal data or real ACL. SQLCMD/map tables, writes, state transition/approval, dynamic value preview and SQL execution remain out of scope.

Run from repository root with .NET 9 and cached Npgsql 9.0.3 using an empty local feed:

```powershell
dotnet restore tests/isolated/ss202-parameter-read/Ss202ParameterRead.csproj --source D:\YMes\.tools\empty-nuget -p:NuGetAudit=false
dotnet run --project tests/isolated/ss202-parameter-read/Ss202ParameterRead.csproj --no-restore
```
