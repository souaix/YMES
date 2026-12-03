# QC215 batch connection failure: synthetic MVC control-flow test

Run from the repository root with .NET 9 and the required packages already in the local NuGet cache:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tests/isolated/qc215-batch-failure-memory/run.ps1
```

The script byte-hashes the current checkout's QC215 repository and controller, rejects a mismatch, and generates a **test-only** repository copy in this test project's `obj` directory. It replaces only the `ProcessOne` method with the memory executor; the real `Process` loop, its catches, the controller, and models are otherwise used. It builds a real loopback MVC host with fake authentication. A datasource object is required for controller construction but the replacement never opens it; there is no database connection, real credential, or external network. The generated source is not a production fix. The build has a CS9113 warning because replacing `ProcessOne` makes the repository's datasource parameter unused in this synthetic build.

Fifteen checks passed on 2026-12-03: successful three-row processing, a caught rule error that returns results and continues, and two injected `NpgsqlException` cases at the second row. Both injected cases yield HTTP 500, omit first-row results, and stop before the third row. In one the second memory effect is absent; in the other it is present. The first effect is present in both. These effects model distinct possible outcomes, not PostgreSQL commits or real connection timing. The real repository executes each row in its own transaction, but no actual commit, rollback, network failure, production authentication, or browser behavior is tested here. In particular, an error during commit can have an unknown outcome; this test cannot establish which outcome a real server produced or justify automatic retry.

The byte guard is specific to the source files at test time and does not prove deployed binaries or production behavior. The harness executes freshly rebuilt output after generating the test copy; it does not modify the product source or shared documents. A different checkout or newline representation will be rejected until independently reviewed and the exact source byte hashes updated.
