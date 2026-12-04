# Material property/vendor delete DataStamp

From the repository root:

```powershell
dotnet restore tests/isolated/material-delete-stamp-http/MaterialDeleteStampHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/material-delete-stamp-http/MaterialDeleteStampHttp.csproj --no-restore
```

The real `MaterialFeaturesController` runs under loopback MVC with synthetic
authentication and a memory spy replacing its concrete repository. No DB or
production API is contacted. Before the candidate, both DELETE routes accepted
an omitted `dataStamp` as zero and accepted duplicate query parameters, reaching
the spy. After the candidate, absent, blank, malformed or repeated values return
400 without a repository call; explicitly supplied 0, 1 and -1 are forwarded
unchanged. Existing anonymous/missing actor rejection and GET behavior are checked.
Negative values are not assigned new business meaning by this change.

This does not fix or test the known case-insensitive material/vendor key collision,
NULL-vs-zero storage semantics (the existing SQL `COALESCE` is unchanged), the
missing/default version fields on other write DTOs, or the existing
`MaterialFeatureActorRequired` identity limitations. Production authentication,
actual transactions and deployment are not validated.
