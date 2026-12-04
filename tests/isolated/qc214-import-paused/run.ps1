$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$expected = @{
    'src/YMes.Api/Quality/Qc214Controller.cs' = '571704c3da4e4cc2571047c0804d1424788a3b8d745a411d8395495b77664c45'
    'src/YMes.Api/Quality/Qc214Models.cs' = '6fa39fd40ba6c87c5b7cff234d90de03a7dad10f6686641e052984321bdcdc77'
}
foreach ($file in $expected.Keys) {
    if ((Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $root $file)).Hash -ne $expected[$file]) { throw "Source SHA mismatch: $file" }
}
$project = Join-Path $PSScriptRoot 'Qc214ImportPaused.csproj'
dotnet restore $project --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) { throw 'Restore failed' }
dotnet run --project $project --no-restore
if ($LASTEXITCODE -ne 0) { throw 'Test failed' }
