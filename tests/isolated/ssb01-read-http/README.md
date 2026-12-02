# SSB01 test recipe basis: isolated read HTTP candidate

This project links the actual local controller and read source into loopback Kestrel. Only synthetic authentication, Function/data gate and rows are provided; it does not connect to any database, register a production dependency, grant access, deploy or mutate data. Source links do not prove compiled DLL byte provenance.

The endpoint requires an explicit IssueState (-1, 0, 1, 2) and optionally a literal Type/No search. It selects 17 fixed fields with typed parameters, returns 413 instead of partial results above 500, sets no-store and uses the authenticated server principal. The gate and source are both unregistered by default: missing either is 503; denied permission is 403; missing actor is 401. A true gate must authorize the complete result data scope, or the registered source must enforce a verified server-derived row scope; neither is implemented here. There are no write, runtime DDL or workflow actions.

On 2026-12-03, 19 synthetic HTTP/handler/command assertions passed: anonymous, required state, missing gate/source, denied/throwing gate, server actor versus forged query, invalid state/text, 17 fields including NULLs, no-store, 500/501, failing source, no mutation action, parameterization, unpaired surrogate and cancellation. No live cookie, Function/data ACL, actual PostgreSQL execution, reverse proxy, production DB role, runtime DDL, workflow or browser was tested. The existing UI does not consume this endpoint. `upper` search and C collation are candidate semantics and may differ from WinForms/Oracle; state/search behavior, data scope and the 500 cap need acceptance before integration.

```powershell
dotnet restore tests/isolated/ssb01-read-http/Ssb01ReadHttp.csproj --source D:/YMes/.tools/ss502-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/ssb01-read-http/Ssb01ReadHttp.csproj
```
