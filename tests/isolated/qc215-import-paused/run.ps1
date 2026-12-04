$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$expected = @{
    'src/YMes.Api/Quality/Qc215Controller.cs' = 'bebc4b5f2c7dcc9b83c3b05e7c74eb1a0c4835286280d9387c8eb245c52211f0'
    'src/YMes.Api/Quality/Qc215Models.cs' = '6b9c7eafbeaba6f67f308fc22315424ed88f40ba4363e793cfa06067d0bdf5cf'
}
foreach ($file in $expected.Keys) {
    if ((Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $root $file)).Hash -ne $expected[$file]) { throw "Source SHA mismatch: $file" }
}
$project = Join-Path $PSScriptRoot 'Qc215ImportPaused.csproj'
dotnet restore $project --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) { throw 'Restore failed' }
dotnet run --project $project --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Test failed' }
