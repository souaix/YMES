# QC107 actor guard: synthetic MVC checks

From the repository root with the .NET 9 SDK and Npgsql package:

```powershell
dotnet run --project tests/isolated/qc107-actor-http/Qc107ActorHttp.csproj
```

The project source-links the current checkout's actual `Qc107Controller.cs` and request models into a loopback-only ASP.NET Core MVC host. Authentication is a test handler and the repository is a separate in-memory sentinel, not the actual `Qc107Repository`. A synthetic Npgsql data source satisfies controller construction; the sentinel does not use it. No DB connection or real credentials are used.

The 32 checks cover anonymous, missing, blank and Name-only identities on all four writes; a valid `NameIdentifier` reaching each write as actor; and unchanged name-only authenticated and anonymous behavior on six GET routes. They do not verify real cookies, production authentication or ACL, the real PostgreSQL repository, issue workflow, concurrency, browser behavior, deployment, or existing data.

Before adding the guard, the same source-linked test with `--baseline` returned HTTP 200 for all four writes under a Name-only principal, incremented the synthetic write counter and recorded `QA-ALIAS` as actor. Baseline mode deliberately fails after the fix. The real repository rejects an empty or invalid actor; the demonstrated case is an otherwise valid Name with no NameIdentifier. Normal login supplies NameIdentifier; this test does not establish that a malformed principal occurred in production. Initial restore was run with NuGet vulnerability audit disabled, so no vulnerability audit is claimed.
