# Material master DELETE expected query parameters

From the repository root:

```powershell
dotnet restore tests/isolated/material-delete-expected-http/MaterialMasterActorHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/material-delete-expected-http/MaterialMasterActorHttp.csproj --no-restore
```

Real ASP.NET MVC and loopback HTTP use the source-linked master controller and contracts, synthetic authentication, and a memory-only DispatchProxy repository. Before the guard, absent and duplicate issueState/dataStamp values reached the spy (66 passed, 6 failed). The candidate passes 72 checks: missing, empty, invalid and duplicate (including case aliases) produce 400 without repository calls, explicit -1/0/1 and actor pass to the spy, and the existing material PUT/identity/GET checks remain passing. The existing Web UI explicitly supplies the two query parameters.

Forwarding values to the spy does not prove the actual repository accepts them. No production service, real login or database was used. The guard does not resolve DB NULL/0 equivalence, case-insensitive key aliases, multirow writes, transactions, imports, or uncertain outcomes; the candidate has not been deployed.
