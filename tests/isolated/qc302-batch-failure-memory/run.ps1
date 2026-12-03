$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$repoFile = Join-Path $repoRoot 'src/YMes.Api/Quality/Qc302Repository.cs'
$controllerFile = Join-Path $repoRoot 'src/YMes.Api/Quality/Qc302Controller.cs'
$expectedRepo = '720f1cc67f6d0f45ffa156327d3f68fa16cf9ba5bf1b53096702290680a16153'
$expectedController = 'aa3122581da01e65410cdd9fad758cf146fb4eaaaab9e86a646619669a66f2c3'
if ((Get-FileHash -Algorithm SHA256 -LiteralPath $repoFile).Hash -ne $expectedRepo -or (Get-FileHash -Algorithm SHA256 -LiteralPath $controllerFile).Hash -ne $expectedController) { throw 'Source byte SHA mismatch; no test generated.' }
$otherSources = @{
  'src/YMes.Api/Quality/Qc302Models.cs' = '45478307b51ffd24a3b3080559acad864705da98310ac1a1f237d088bc64bbe6'
  'src/YMes.Api/Quality/Qc201Models.cs' = 'b453a2b2db3d7fdb7ca6aa35be701010445738b6faff9d65ac893d0e1595c7cc'
  'src/YMes.Api/Quality/QcSamplingPlanReference.cs' = '8e075d8a78045c9bc3e5adfae6f65055e17fa354a344dbd248ffa1cae9d65631'
  'src/YMes.Api/Quality/QcItemIdentityGuard.cs' = '2bb1ed47a65ea0914184c9c61f9f215f109667830a6dcdc7799404d9463d4684'
}
foreach ($relative in $otherSources.Keys) {
  if ((Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $repoRoot $relative)).Hash -ne $otherSources[$relative]) { throw 'Dependency byte SHA mismatch; no test generated.' }
}
$text = [IO.File]::ReadAllText($repoFile)
$startMarker = '    private string ImportOne(Dictionary<string, string> row, string actor)'
$endMarker = '    private static List<string> FindChartSerials(NpgsqlConnection connection, NpgsqlTransaction transaction, string qcItemNo, string factorJson)'
$start = $text.IndexOf($startMarker, [StringComparison]::Ordinal)
$end = $text.IndexOf($endMarker, [StringComparison]::Ordinal)
if ($start -lt 0 -or $end -le $start -or $text.IndexOf($startMarker, $start + 1, [StringComparison]::Ordinal) -ge 0 -or $text.IndexOf($endMarker, $end + 1, [StringComparison]::Ordinal) -ge 0) { throw 'Unexpected source structure.' }
$stub = "    private string ImportOne(Dictionary<string, string> row, string actor) => SyntheticExecutor.Run(row, actor);`n`n"
$output = Join-Path $PSScriptRoot 'obj/Qc302Repository.synthetic.cs'
New-Item -ItemType Directory -Force -Path (Split-Path $output) | Out-Null
[IO.File]::WriteAllText($output, $text.Substring(0, $start) + $stub + $text.Substring($end), [Text.UTF8Encoding]::new($false))
dotnet restore (Join-Path $PSScriptRoot 'Qc302BatchFailureMemory.csproj') --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
dotnet build (Join-Path $PSScriptRoot 'Qc302BatchFailureMemory.csproj') --no-restore -t:Rebuild
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
dotnet (Join-Path $PSScriptRoot 'bin/Debug/net9.0/Qc302BatchFailureMemory.dll')
if ($LASTEXITCODE -ne 0) { throw 'Test failed.' }
