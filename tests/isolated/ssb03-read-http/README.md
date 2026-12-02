# SSB03 read: isolated HTTP and command tests

This project source-links the actual local SSB03 controller and read implementation into a loopback Kestrel test. It uses synthetic identity, permission and data source only. It does not register the QA authentication in the app, connect to any database, grant production access, or deploy. A source link does not independently byte-bind the compiled DLL.

2026-12-03: 17 assertions passed, including anonymous denial, absent gate/source, denied or failing fake ACL before reading, text limits/NUL/unpaired surrogate, fifteen-field nullable response, no-store, server-principal actor, 500/501 cap, source failure, no mutation endpoint, fixed typed search and cancellation. These tests do not establish real cookie, Function/data ACL, production DB role, PostgreSQL column mapping, Unicode collation, browser routing, or deployment. Search is a literal contains query with PostgreSQL `upper`; its locale behavior and exact WinForms parity need confirmation.

```powershell
dotnet restore tests/isolated/ssb03-read-http/Ssb03ReadHttp.csproj --source D:\YMes\.tools\ss502-empty-feed -p:NuGetAudit=false
dotnet run --project tests/isolated/ssb03-read-http/Ssb03ReadHttp.csproj --no-restore
```
