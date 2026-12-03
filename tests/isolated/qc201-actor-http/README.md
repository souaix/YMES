# QC201 actor gate: isolated MVC test

Run from the repository root:

```powershell
dotnet run --project tests/isolated/qc201-actor-http/Qc201ActorHttp.csproj
```

This source-links the actual MVC controller and DTOs, with a synthetic authentication scheme and an in-memory repository sentinel. Kestrel binds an ephemeral loopback port; the sentinel has no database connection. The test covers all ten mutating routes: anonymous, authenticated without an identifier, blank identifier with a display name, and name-only principals receive 401 without any sentinel call; valid `NameIdentifier` is passed exactly to each write. It also checks the existing authenticated GET, copy-preview and simulate routes and anonymous GET. A passing run produces 54 assertions.

This does not exercise the real repository, PostgreSQL, cookie authentication, function or row authorization, workflow, deployed routes or production data. The real login and local Demo currently issue `NameIdentifier`; this test does not establish which principals are possible in a deployed environment. Source-linking the controller avoids a test-only rewrite of the guard; the sentinel only verifies controller dispatch and actor propagation, not database audit fields.

The real CopyPreview does not modify business data but can open a transaction and acquire database locks; the sentinel does not exercise that behavior.

For an interactive browser page, append `-- --serve` to the command. The process prints an ephemeral loopback URL and stays running until stopped. The page sends synthetic requests through the same source-linked MVC controller and shows the sentinel read/write count changes and last actor. It has no production API or database connection.
