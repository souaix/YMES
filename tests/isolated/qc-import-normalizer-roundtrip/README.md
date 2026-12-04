# QC import normalizer source-link comparison

Run from the repository root:

```powershell
dotnet restore tests/isolated/qc-import-normalizer-roundtrip/QcImportNormalizerRoundtrip.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/qc-import-normalizer-roundtrip/QcImportNormalizerRoundtrip.csproj --no-restore
```

The test source-links all three real repository files and invokes only their
private static `NormalizeRequestRow` methods through reflection. One synthetic
DTO is compared before and after encoding/decoding with a **test-only** JSON
adapter. No PostgreSQL connection, controller or business transaction is run.
The checks illustrate module-specific boolean and Creator normalization; QC302's
normalizer retains `Creator` in its dictionary while QC214/215 skip it. This is
not evidence about which values any later database write uses. The comparison is
limited to this fixture and does not prove a production adapter or transaction
will execute exactly the hashed payload.
