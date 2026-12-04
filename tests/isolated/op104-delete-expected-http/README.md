# OP104 DELETE expected query parameters

From the repository root:

```powershell
dotnet restore tests/isolated/op104-delete-expected-http/Op104ActorHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/op104-delete-expected-http/Op104ActorHttp.csproj --no-restore
```

The test uses the real MVC controller and repository interface, synthetic authentication and a memory-only DispatchProxy. Before this guard, absent or duplicate status/version reached the repository spy (32 pass / 6 fail). The candidate has 38 passing checks, including absent/empty/invalid/duplicate and case-variant values, explicit -1/0/1, actor and GET regression. Forwarded values do not establish that the true repository accepts them. No PostgreSQL, real login or production data is used.

This candidate only requires one explicit integer for each expected query parameter. It does not resolve database NULL/0 equivalence, exact-key or concurrent-write behavior, JSON body version omissions in other actions, direct alternate endpoints, or outcome uncertainty. It has not been deployed.
