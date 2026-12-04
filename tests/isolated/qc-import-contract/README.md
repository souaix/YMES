# QC import contract: pure candidate

Run from the repository root:

```powershell
dotnet restore tests/isolated/qc-import-contract/QcImportContract.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/qc-import-contract/QcImportContract.csproj --no-restore
```

This source-links the unregistered candidate `QcImportContract.cs`. V1 hashes a
domain/version label, module, exact authenticated actor and the complete **ordered**
list of raw row byte arrays, using UTF-8 and big-endian length prefixes. A fixed
test vector protects the encoding. No JSON canonicalization is defined: identical
logical data encoded as different bytes intentionally conflicts. An eventual API
must specify and persist one bounded byte representation and the entire manifest
before any row write; it must not assume existing DTO serialization is stable.
Request ID is compared separately. Input/output arrays are copied to keep the
in-memory snapshot immutable. The state candidate advances sequentially, preserving
prior snapshots, and stops after Unknown. Rejected means a future adapter has
already established that rejection; this class cannot establish transaction outcomes.

Snapshot construction bounds QC214/215 to 1000 rows and 2 MiB combined row bytes,
and QC302 to 500 rows and 5 MiB combined row bytes. Each row is checked before it
is cloned and enumeration stops on the first violation. These raw row bytes exclude
JSON framing and HTTP headers; a future endpoint still needs its own pre-parse body
limit. Exact limits, one-over boundaries and lazy enumeration are source-link tested.

These are only pure-process checks. There is no endpoint, authorization, storage,
locking, concurrency, transaction, crash recovery, or PostgreSQL implementation;
they do **not** prevent duplicate production writes. Across process restarts the
contract requires durable storage and transaction-bound receipts; an absent receipt
while another transaction is in flight is not proof that no write occurred. Existing
QC214/QC215/QC302 import pause must remain in place until all required layers are
implemented and verified, including real isolated PostgreSQL and client recovery.
