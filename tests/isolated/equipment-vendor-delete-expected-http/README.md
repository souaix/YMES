# Equipment vendor DELETE expected query parameters

Run from the repository root:

```powershell
dotnet restore tests/isolated/equipment-vendor-delete-expected-http/EquipmentVendorDeleteExpectedHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/equipment-vendor-delete-expected-http/EquipmentVendorDeleteExpectedHttp.csproj --no-restore
```

The real vendor controller, equipment actor filter and contracts run in loopback
MVC with synthetic authentication and a memory repository spy. No PostgreSQL,
production API, real login or credentials are used. Before the change, omitted
or duplicated query tokens reached the spy. The candidate requires one parseable
`dataStamp` for both DELETE actions and one `issueState` for the vendor DELETE.
The checks cover missing/empty/malformed/repeated tokens, case-variant repeated
keys, explicit 0/1/-1, anonymous/missing actor and GET. Forwarding -1 to a spy
does not prove that the real repository accepts it.

The approval action remains unchanged: its missing version still reaches the
spy as 0, so this is a remaining issue, not an endorsed contract. Other PUT/POST
DTO version defaults, SQL `COALESCE(NULL,0)`, lower-cased keys potentially
matching multiple vendors/contactors, real authentication, DB transactions and
deployment are outside this change and need separate assessment.
