# QC214 PostgreSQL outcome: synthetic baseline

This is a **pre-fix regression demonstration**. Its passing assertions deliberately
confirm unsafe existing behavior; they do not mean the import is safe.

This evidence was run against the historical controller SHA pinned in `run.ps1`;
after the candidate controller changes, the hash check intentionally prevents
rerunning it against different source. With the matching historical checkout,
from the repository root run:

```powershell
powershell -NoProfile -File tests/isolated/qc214-postgres-outcome-memory/run.ps1
```

The script checks pinned source hashes, links the real controller and batch loop,
and substitutes an in-memory executor for `ProcessOne`. Its MVC server listens only
on loopback. The Npgsql data source uses a loopback sentinel and is never opened;
no PostgreSQL server, business data, or production API is used.

The 31 assertions include synthetic PostgreSQL exceptions both before and after an
in-memory effect, including unique violation. The existing loop returns a row failure
claiming rollback and proceeds to the next row in both cases. A synthetic rule
exception after an effect likewise shows that the batch loop cannot distinguish
the outcome. The substituted executor does **not** execute real PostgreSQL commits
or rollbacks; those transaction semantics are not established by this test.

The current local Vue candidate blocks resubmission after an uncertain outcome, but
the deployed client and behavior after reload are not established here. Returning
503 only after an ambiguous write does not prevent older clients from retrying.
A conservative candidate is to temporarily reject every import write before the
repository is invoked; retries against that disabled endpoint then cannot initiate
new writes. This also disables successful imports until persistent server-side
idempotency and identifiable row outcomes are available. Deployment must separately
account for requests already in flight, prior uncertain results, and other writers.
This test makes no deployment or database changes.
