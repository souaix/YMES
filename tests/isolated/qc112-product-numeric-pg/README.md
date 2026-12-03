# QC112 product current-version numeric regression

Test-only executable source-links the real QC112 repository, DTOs and storage interface. It creates only synthetic schema/data after verifying the fixed loopback host, port, database, data directory and locally recorded cluster system identifier; it refuses the known formal system identifier. It requires a **new, disposable** PostgreSQL 14 cluster at `127.0.0.1:15586`, database `qc112_numeric_qa`, with credentials in the dedicated local-only `D:\YMes\.tools\pg14-local-qa-20261202\qc112-numeric-qa\pgpass.txt` and cluster identifier in `cluster-id.txt`. These files and data must never be committed. The fixed target/identity checks are safeguards against accidental targets, not protection from a malicious local actor. The test creates tables and inserts rows and must not be run on any pre-existing or non-disposable database.

From repository root, after independently creating and verifying that exclusive synthetic cluster:

```powershell
dotnet build tests/isolated/qc112-product-numeric-pg/Qc112ProductNumericPg.csproj -p:NuGetAudit=false
dotnet run --no-build --project tests/isolated/qc112-product-numeric-pg/Qc112ProductNumericPg.csproj
```

On 2026-12-03: PostgreSQL 14.25, isolated loopback cluster, build zero errors/warnings, 14 assertions passed. Before cleanup, cluster ID, data directory, DB and port were verified; the cluster was stopped and its data and temporary credentials removed. The test drives `FindApprovedCurrentProducts` and `AddFileAsync` using actual repository SQL, with fake in-memory attachment storage. It checks approved/current numeric 1 and DTO bool, numeric 0, 9, NULL, unapproved/missing product, literal `%_`, case search, input limits, approved reason and duplicate binding.

The fixture intentionally allows NULL and 9 to test fail-closed behavior; live catalog says `curversion numeric(1,0) NOT NULL DEFAULT 0`. 9 is type-representable but no claim is made about its actual business use. No real attachment filesystem, HTTP/controller, production credentials, deployment, formal data, row-level authorization, full schema/constraints, Unicode collation or concurrency is tested. Source-link verifies behavior compiled from the checked-out source, not a separately deployed DLL. The SQL filter selects only 1 and exposes `true` for returned rows; it does not provide an endpoint that returns false-valued versions.
