# OP104 actor guard: synthetic MVC test

Run from the repository root after restoring dependencies:

```powershell
dotnet run --project tests/isolated/op104-actor-http/Op104ActorHttp.csproj
```

The project source-links the real `MasterDataController`, repository interface and exception, and references the real contracts; it creates a synthetic authentication scheme and an in-memory `DispatchProxy` repository sentinel. Kestrel listens on an ephemeral loopback port. No production credentials or database connection are configured. The 23 checks cover all four OP104 writes for anonymous, authenticated missing, blank and display-name-only identifiers, verifying 401 and no repository calls; valid UserNo passes unchanged. Authenticated GETs are checked for existing behavior. The former material Name-only fallback check now expects 401 without a repository call, following the material-master guard change; the four material operations have their own separate test. Other actions are not individually exercised.

`-- --serve` also starts a local interactive QA page and synthetic counter endpoint after the checks. These endpoints are unauthenticated and use a shared in-memory sentinel; use only on a trusted local machine, avoid concurrent testing, and stop after use. The host is not a production API.

This test does not exercise a real repository, database audit fields, real cookies, production identities, Function/data ACL, deployment or actual UI. The current login issues NameIdentifier, so this demonstrates a guard against malformed or alternative authenticated principals rather than prevalence in production. Source-linking tests the checked-out controller but is not an independent compiled deployment provenance check.
