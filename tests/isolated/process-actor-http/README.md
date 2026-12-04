# Process master write actor: isolated MVC/HTTP checks

From the repository root:

```powershell
dotnet restore tests/isolated/process-actor-http/ProcessActorHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/process-actor-http/ProcessActorHttp.csproj --no-restore
```

The test source-links the real `MasterDataController`, DTOs and repository
interface with synthetic authentication and an in-memory DispatchProxy on
loopback; it uses no database or real cookie. Before the candidate, missing or
ambiguous identity reached each of seven write actions, and a preceding
unauthenticated identity could supply the actor. This is synthetic evidence,
not proof that malformed claims occurred in production.

The 73 checks cover create, update, approve, new version, set current, graph
update and delete: anonymous, missing, blank, empty, name-only, duplicate claims
and multiple authenticated identities are rejected before the repository. Valid
identity reaches it as the original UserNo even when an unauthenticated identity
comes first. Three GET actions remain available to an authenticated Name-only
principal. Existing product 114, material 42 and operation 23 checks also passed.
Normal `CreatePrincipal` was inspected statically; real cookie/session, graph
serialization, database transactions and deployment are not verified here.
The separate `/api/process-basis` contract is outside this controller's scope.
