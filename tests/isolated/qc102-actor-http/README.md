# QC102 actor guard: synthetic MVC checks

From the repository root, using the .NET 9 SDK and Npgsql package:

```powershell
dotnet run --project tests/isolated/qc102-actor-http/Qc102ActorHttp.csproj
```

This source-links the current checkout's actual `Qc102Controller.cs` and request models into a loopback-only ASP.NET Core MVC host. Authentication is a test handler and the repository is a separate in-memory sentinel, not the actual `Qc102Repository`. A synthetic Npgsql data source satisfies controller construction, but the sentinel never uses it. No database connection or real credentials are used.

The 17 checks cover anonymous, missing, blank and Name-only identities on all three writes; a valid `NameIdentifier` reaching each write as actor; and unchanged authenticated and anonymous GET behavior. They do not verify real cookies, production authentication or ACL, the real PostgreSQL repository, transactions, browser behavior, deployment, or existing data.

Before adding the guard, the same source-linked test with `--baseline` returned HTTP 200 for all three writes under a Name-only principal, incremented the synthetic write counter and recorded `QA-ALIAS` as actor. Baseline mode deliberately fails after the fix. The real repository rejects an empty or invalid actor; the demonstrated case is an otherwise valid Name with no NameIdentifier. The application's normal login supplies NameIdentifier; this test does not establish that a malformed principal occurred in production.
