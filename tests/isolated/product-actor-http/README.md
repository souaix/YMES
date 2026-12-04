# Product write actor: isolated MVC/HTTP checks

From the repository root:

```powershell
dotnet restore tests/isolated/product-actor-http/ProductActorHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/product-actor-http/ProductActorHttp.csproj --no-restore
```

This links the actual `MasterDataController`, DTOs and repository interface, with
synthetic authentication and an in-memory DispatchProxy repository on loopback.
No database, production API, real cookie or real user is used. Before the change,
11 product write actions could reach the repository with a missing or ambiguous
identifier, and an unauthenticated identity placed first could supply the actor.
Normal application login creates one authenticated identity containing a UserNo
NameIdentifier by static inspection of `CreatePrincipal`; the actual login cookie
is not exercised. The test does not establish that malformed claims occur in production.

The 114 checks cover create/update/approve/set-current/new-version/delete, product
process add/update/delete, and BOM add/delete; anonymous, missing, blank, empty,
name-only, repeated NameIdentifier and multiple authenticated identity are rejected
before the repository. Valid identity reaches it with the original UserNo even when
an unauthenticated identity comes first. Four product GET actions remain available
to an authenticated Name-only principal. Material (42 checks) and operation
(23 checks) existing isolated regressions also passed; this is not verification of
production database operations, Function/data ACL, real cookie, or deployment.
Independent PRD submodule controllers are outside this change and test.
