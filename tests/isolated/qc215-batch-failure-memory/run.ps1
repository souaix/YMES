$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$repoFile = Join-Path $repoRoot 'src/YMes.Api/Quality/Qc215Repository.cs'
$controllerFile = Join-Path $repoRoot 'src/YMes.Api/Quality/Qc215Controller.cs'
$expectedRepo = '997f00b14cd580091eddcf77ba061dd1b10c814441733ae34b171edf63ddea46'
$expectedController = '54eaa1d61b8e5b382292d5f8a2369d6795271f8a40fd1e1bdeB860807f281d17'
if ((Get-FileHash -Algorithm SHA256 -LiteralPath $repoFile).Hash -ne $expectedRepo -or (Get-FileHash -Algorithm SHA256 -LiteralPath $controllerFile).Hash -ne $expectedController) { throw 'Source byte SHA mismatch; no test generated.' }
$text = [IO.File]::ReadAllText($repoFile)
$startMarker = '    private void ProcessOne(Dictionary<string, string> row, string actor, bool save)'
$endMarker = '    private static ImportItem ParseAndValidateFields(Dictionary<string, string> row)'
$start = $text.IndexOf($startMarker, [StringComparison]::Ordinal)
$end = $text.IndexOf($endMarker, [StringComparison]::Ordinal)
if ($start -lt 0 -or $end -le $start -or $text.IndexOf($startMarker, $start + 1, [StringComparison]::Ordinal) -ge 0 -or $text.IndexOf($endMarker, $end + 1, [StringComparison]::Ordinal) -ge 0) { throw 'Unexpected source structure.' }
$stub = "    private void ProcessOne(Dictionary<string, string> row, string actor, bool save) => SyntheticExecutor.Run(row, actor, save);`n`n"
$output = Join-Path $PSScriptRoot 'obj/Qc215Repository.synthetic.cs'
New-Item -ItemType Directory -Force -Path (Split-Path $output) | Out-Null
[IO.File]::WriteAllText($output, $text.Substring(0, $start) + $stub + $text.Substring($end), [Text.UTF8Encoding]::new($false))
dotnet restore (Join-Path $PSScriptRoot 'Qc215BatchFailureMemory.csproj') --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
dotnet build (Join-Path $PSScriptRoot 'Qc215BatchFailureMemory.csproj') --no-restore -t:Rebuild
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
dotnet (Join-Path $PSScriptRoot 'bin/Debug/net9.0/Qc215BatchFailureMemory.dll')
if ($LASTEXITCODE -ne 0) { throw 'Test failed.' }
