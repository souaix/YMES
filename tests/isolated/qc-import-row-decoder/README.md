# QC import row decoder: isolated candidate

Run from the repository root:

```powershell
dotnet restore tests/isolated/qc-import-row-decoder/QcImportRowDecoder.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/qc-import-row-decoder/QcImportRowDecoder.csproj --no-restore
```

`DecodeCanonical` accepts an existing bounded in-memory `QcImportSnapshot`,
validates each row's profile, lengths, strict UTF-8, sorted/unique names, scalar
tags and complete raw JSON number token, then re-encodes and compares each row
and recomputes the in-memory batch hash. It returns read-only lists of immutable
field/scalar values. The synthetic suite covers truncation at every byte,
invalid lengths/tags/numbers/UTF-8, aliases, order, and value types.

This verifies **internal canonical consistency only**: the incoming snapshot
computes its own hash. It does not compare an independently trusted durable
manifest, authenticate an actor/environment, prevent custom construction of
internal typed values, persist data, protect a transaction, or call a real
execution adapter. Consequently it is not a duplicate-write defense. A future
integration must bind authenticated execution to an independently verified
durable manifest, preserve a compatible executor version, and test transaction
and concurrency semantics before any import endpoint is reopened.
