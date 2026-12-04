$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$expected = @{
    'src/YMes.Api/Quality/Qc302Controller.cs' = '5af79697bda2ef6f78d893bc14a8c780a0ff49910cde7bf0ac033b7d95bb206e'
    'src/YMes.Api/Quality/Qc302Models.cs' = '45478307b51ffd24a3b3080559acad864705da98310ac1a1f237d088bc64bbe6'
}
foreach ($file in $expected.Keys) {
    if ((Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $root $file)).Hash -ne $expected[$file]) { throw "Source SHA mismatch: $file" }
}
$project = Join-Path $PSScriptRoot 'Qc302ImportPaused.csproj'
dotnet restore $project --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) { throw 'Restore failed' }
dotnet run --project $project --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Test failed' }
