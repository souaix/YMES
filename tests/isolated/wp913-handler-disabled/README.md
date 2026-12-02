# WP913 disabled-write handler: local isolated HTTP check

This project compiles `ControllerSnapshot.cs`, an explicitly **test-only, byte-for-byte snapshot** of the then-uncommitted working-tree `Wp913LotPropertyAdjustController.cs`, while replacing its concrete repository and DTOs with synthetic compile-time doubles. It is not linked into the production app or registered there. The project embeds that source and verifies its SHA-256 before starting; its local `.gitattributes` preserves snapshot bytes across Git checkouts. It does **not** compile or execute the production repository, open a database, use production credentials, or contact the remote server. Kestrel binds only `127.0.0.1` on a randomly allocated local port; the built-in authentication handler is synthetic and does not represent production login or authorization. The listener is stopped and disposed after the checks.

On 2026-12-02 the local test executable passed **14 real HTTP checks** against controller SHA-256 `28f007fcebc7098dd2e5e17bf382323fe7a5f2f053448d44a08c3efc1ece71f2`:

- Anonymous capability request returns 401 before the fake repository is invoked.
- Authenticated `GET /capabilities` returns version 3 and `exactSnapshotWrites=false`, with `Cache-Control: no-store` and no repository calls.
- Each valid JSON POST, PUT and DELETE to `/properties` returns the explicit disabled-write 503 problem with `no-store`; neither the fake read nor fake write methods are called.
- The query-string read route passes a synthetic key containing `/`, `?`, `%` exactly to the fake repository; paged fake read returns expected headers, while an invalid page returns 400 without a repository call.

In a separate disposable local project copy, prepending a synthetic comment to the snapshot caused the embedded SHA guard to terminate the program before starting the HTTP host (exit 1). That temporary copy was removed after the check; the reviewed snapshot was not changed.

This only verifies the selected HTTP routes and inputs against the **test-only snapshot** and an instrumented fake. It does not automatically track later production or working-tree changes: compare `ControllerSnapshot.cs` SHA-256 against the current controller before attributing these results to it. It does not prove behavior for every malformed body or every route, test the real repository or database, resolve the parent-row recreation race, verify real authentication, or establish that any controller change is deployed. Keep the production gateway protection until the actual fix is safely deployed and verified. The fake's mutation methods deliberately throw if invoked, and counters record any fake repository calls; the actual controller source is not modified by the test.

2026-12-03 expanded regression: **33 checks** passed against the same embedded snapshot, using synthetic authentication and no database. For each POST/PUT/DELETE, four malformed, empty, null or wrong-type JSON bodies returned 400 without invoking the fake writer. A set of 72 concurrently sent valid requests (24 per method) each returned 503 with no fake read or write calls; the fake write counter uses atomic increments. For each method, a test-only middleware barrier first observed the loopback request at Kestrel, then the client cancelled it and the server observed `RequestAborted` before MVC/authentication ran; no fake writer was invoked. Separately, each of the three action methods was directly invoked with an already-cancelled token and returned 503 without a fake writer call. The barrier test does **not** prove cancellation after action entry or model binding, and the direct method tests are not HTTP. Other malformed inputs, actual repository/DB, real authentication, parent races and deployment remain outside this result.

Hashes for the original 14-check rerun: `ControllerSnapshot.cs` `28f007fcebc7098dd2e5e17bf382323fe7a5f2f053448d44a08c3efc1ece71f2`; `Program.cs` `0970b987e9b5e5e4e765c6a83af375ef6102fd0915197fa54d602b7d779ded33`; `FakeRepository.cs` `47ae16d87ead80e0acc69fe44288f81ade0d8c70c51050546d80083b09d0ad3e`; project `c5a18419361802d22c84c1ca2f0a84d361ce38376fe5f410c7f26dba59a474a4`. The expanded 33-check run used the same snapshot and project, with `Program.cs` `125555e6027638106b95be934d879009b2a85c314817365a1a8c734f1383e415` and `FakeRepository.cs` `72fed9e87047381f7a339d460f2be8a8b01c3baec572ccff57b985d3836ce36a`. The snapshot was identical to the working-tree controller when created; later differences require a fresh review and test, not an inference that production is protected.

With .NET 9 and cached Npgsql 9.0.3, from the worktree root use an empty local NuGet feed to prevent network restore:

```powershell
New-Item -ItemType Directory -Force D:\YMes\.tools\wp913-handler-empty-feed | Out-Null
dotnet restore tests/isolated/wp913-handler-disabled/Wp913HandlerDisabled.csproj --source D:\YMes\.tools\wp913-handler-empty-feed -p:NuGetAudit=false
dotnet run --no-restore --project tests/isolated/wp913-handler-disabled/Wp913HandlerDisabled.csproj
```
