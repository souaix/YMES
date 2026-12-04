# SMD expected query parameters: isolated MVC tests

Run from repository root:

```powershell
dotnet restore tests/isolated/smd-expected-query-http/SmdExpectedQueryHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/smd-expected-query-http/SmdExpectedQueryHttp.csproj --no-restore
```

The real SmdController and DTOs run on loopback with synthetic authentication
and five in-memory repository spies; no database, production API or credentials
are contacted. Before the candidate, omission and duplicate query parameters
reached the spies. The candidate guards five DELETE routes for a single valid
`dataStamp`, additionally requiring `issueState` on four of them; it guards the
area-basis PUT for `dataStamp`. The 103 checks cover missing/empty/invalid/repeated
parameters, case-insensitive duplicate query keys, explicit 0/1/-1, anonymous and
previously permitted Name-only identity, and five GET routes. The spies forward
values without enforcing actual repository business rules.

This is not DB or real cookie verification. It does not alter the existing
`COALESCE(datastamp,0)` semantics, check other SMD writers, add authorization,
or resolve case-sensitive key, concurrency or deployment risks. Passing negative
values to a spy does not prove a real repository accepts them.
