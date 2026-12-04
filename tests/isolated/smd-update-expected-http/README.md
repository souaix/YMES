# SMD update expected-query guard

Run from repository root (restore from the local package cache first if needed):

```powershell
dotnet restore tests/isolated/smd-update-expected-http/SmdExpectedQueryHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/smd-update-expected-http/SmdExpectedQueryHttp.csproj --no-restore
```

Real ASP.NET MVC and loopback HTTP use the source-linked SmdController, synthetic authentication and in-memory repository spies. Five PUT routes test missing, empty, invalid and duplicate expected query values, including case aliases, alongside explicit 0, 1 and -1, anonymous access and six GET routes. Against the prior controller this fixture recorded 61 pass / 24 fail: absent or duplicate values reached the spy. With the candidate it records 85 / 85 pass.

The spy checks only what reaches the repository: 0, 1 or -1 reaching it does not assert that the real repository accepts that value. No PostgreSQL, real cookie, production service or database was used. Other routes, database NULL versus 0, key aliasing, transactions and concurrent writes are outside the fix; the previous SMD delete guard has its own test. The candidate is not deployed.
