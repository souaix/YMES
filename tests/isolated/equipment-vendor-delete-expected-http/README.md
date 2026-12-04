# Equipment vendor write version checks

Run from the repository root:

```powershell
dotnet restore tests/isolated/equipment-vendor-delete-expected-http/EquipmentVendorDeleteExpectedHttp.csproj --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
dotnet run --project tests/isolated/equipment-vendor-delete-expected-http/EquipmentVendorDeleteExpectedHttp.csproj --no-restore
```

The real vendor controller, equipment actor filter and contracts run in loopback
MVC with synthetic authentication and a memory repository spy. No PostgreSQL,
production API, real login or credentials are used. Before the change, omitted
or duplicated query tokens reached the spy. The candidate requires one parseable
`dataStamp` for both DELETE actions and approve, and one `issueState` for the vendor DELETE.
The checks cover missing/empty/malformed/repeated tokens, case-variant repeated
keys, explicit 0/1/-1, anonymous/missing actor and GET. Forwarding -1 to a spy
does not prove that the real repository accepts it.

The approve cases independently reproduced omitted and duplicated stamps
reaching the spy before its guard. Its explicit stamp and actor are forwarded
after the change. Both PUT actions additionally require exactly one body
`dataStamp`: missing, null, invalid, overflow, duplicates, case and escaped
aliases or a forged counter are rejected. Explicit numbers, existing numeric
strings and POST without the field remain accepted in this MVC configuration.
Only forwarding to the spy is checked; SQL `COALESCE(NULL,0)`, lower-cased keys potentially
matching multiple vendors/contactors, real authentication, DB transactions and
deployment are outside this change and need separate assessment.
