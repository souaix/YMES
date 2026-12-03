# QC101 actor guard: synthetic MVC checks

Run from the repository root with the .NET 9 SDK and cached Npgsql package:

```powershell
dotnet run --project tests/isolated/qc101-actor-http/Qc101ActorHttp.csproj
```

This source-links the current checkout's actual `Qc101Controller.cs` and request models into a loopback-only ASP.NET Core MVC host. Authentication is a test handler and the repository is a separate in-memory sentinel, not the actual `Qc101Repository`; no DB connections or credentials are used. A dummy Npgsql data source satisfies controller construction but the sentinel does not use it. The 22 checks cover anonymous, missing, blank and Name-only identities across all four writes, legitimate NameIdentifier propagation on each, and unchanged authenticated/anonymous GET handling. They do not test real cookies, production authentication or authorization, a real PostgreSQL repository, transactions, deployment, or existing records.

Before the guard was added, `dotnet run --project tests/isolated/qc101-actor-http/Qc101ActorHttp.csproj -- --baseline` produced four HTTP 200 responses, incremented the synthetic write count and recorded `QA-ALIAS` as actor for a Name-only principal. That baseline mode is deliberately expected to fail after the fix. The real repository's actor normalization rejects an empty or invalid actor; the reproduced issue concerns a valid-looking Name with a missing NameIdentifier. Normal login issues NameIdentifier, so these checks do not prove that a malformed principal occurs in production. The original baseline and regression run may print NU1900 if NuGet vulnerability metadata is unreachable; that warning is not a successful vulnerability audit.
