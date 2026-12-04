# Material import outcome synthetic HTTP reproduction

From repository root:

```powershell
dotnet restore tests/isolated/material-import-outcome-http/MaterialDeleteStampHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/material-import-outcome-http/MaterialDeleteStampHttp.csproj --no-restore
```

The real `MaterialFeaturesController` and shared contracts are source-linked into a loopback ASP.NET MVC host. Synthetic authentication and a memory-only repository simulate a commit followed by either a `MasterDataRuleException` or another exception; no PostgreSQL, real login, production service, or business data is accessed. Seven checks establish that the controller reports a simulated committed first row as failed then continues, that an unhandled error on the second simulated committed row returns HTTP 500 and loses prior row results, and that the normal synthetic batch returns successes.

The test does not establish that a real database transaction committed or rolled back, which PostgreSQL errors occur after commit, or the existence of an actual incident. Candidate work to read a result within the same transaction needs a separately verified exact key and mapped DTO, plus isolated PostgreSQL tests for triggers, isolation, rollback and commit uncertainty. Actual commit result loss and retries require a durable per-request/row idempotency and reconciliation design; a 503 or moving the read alone is not sufficient.

For browser-only observation, the optional `--serve` argument exposes three synthetic test buttons on loopback port 55371; ensure the port is free first and stop the process afterward. The 2026-12-04 app-browser run observed the three cases described above and the listener was stopped afterward. It used the same in-memory spy and no DB.

Static review also notes that the parent INSERT currently uses `RequiredCode` (trim plus invariant uppercase) but child property/QC INSERT arguments use only `.Trim()`; actual schema/data, trigger behavior and impact are unverified. No product code was changed for this reproduction.
