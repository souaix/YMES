$ErrorActionPreference = 'Stop'
$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$repoFile = Join-Path $repoRoot 'src/YMes.Api/Quality/Qc214Repository.cs'
$controllerFile = Join-Path $repoRoot 'src/YMes.Api/Quality/Qc214Controller.cs'
$expectedRepo = '753bfb186dbd0838d2082f8182849e68d445879714509ca7d3fa7cda55854d5f'
$expectedController = 'eb515b7e1159e35f1b9476f43941dfa54462db1ebaf4a601bce43203ad2c19c1'
if ((Get-FileHash -Algorithm SHA256 -LiteralPath $repoFile).Hash -ne $expectedRepo -or (Get-FileHash -Algorithm SHA256 -LiteralPath $controllerFile).Hash -ne $expectedController) { throw 'Source byte SHA mismatch; no test generated.' }
$otherSources = @{
  'src/YMes.Api/Quality/Qc214Models.cs' = '6fa39fd40ba6c87c5b7cff234d90de03a7dad10f6686641e052984321bdcdc77'
  'src/YMes.Api/Quality/Qc201Models.cs' = 'b453a2b2db3d7fdb7ca6aa35be701010445738b6faff9d65ac893d0e1595c7cc'
  'src/YMes.Api/Quality/QcSamplingPlanReference.cs' = '8e075d8a78045c9bc3e5adfae6f65055e17fa354a344dbd248ffa1cae9d65631'
  'src/YMes.Api/Quality/QcItemIdentityGuard.cs' = '2bb1ed47a65ea0914184c9c61f9f215f109667830a6dcdc7799404d9463d4684'
}
foreach ($relative in $otherSources.Keys) {
  if ((Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $repoRoot $relative)).Hash -ne $otherSources[$relative]) { throw 'Dependency byte SHA mismatch; no test generated.' }
}
$text = [IO.File]::ReadAllText($repoFile)
$startMarker = '    private void ProcessOne(Dictionary<string, string> row, string actor, bool save)'
$endMarker = '    private static ImportItem ParseAndValidateFields(Dictionary<string, string> row)'
$start = $text.IndexOf($startMarker, [StringComparison]::Ordinal)
$end = $text.IndexOf($endMarker, [StringComparison]::Ordinal)
if ($start -lt 0 -or $end -le $start -or $text.IndexOf($startMarker, $start + 1, [StringComparison]::Ordinal) -ge 0 -or $text.IndexOf($endMarker, $end + 1, [StringComparison]::Ordinal) -ge 0) { throw 'Unexpected source structure.' }
$stub = "    private void ProcessOne(Dictionary<string, string> row, string actor, bool save) => SyntheticExecutor.Run(row, actor, save);`n`n"
$output = Join-Path $PSScriptRoot 'obj/Qc214Repository.synthetic.cs'
New-Item -ItemType Directory -Force -Path (Split-Path $output) | Out-Null
[IO.File]::WriteAllText($output, $text.Substring(0, $start) + $stub + $text.Substring($end), [Text.UTF8Encoding]::new($false))
dotnet restore (Join-Path $PSScriptRoot 'Qc214BatchFailureMemory.csproj') --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if ($LASTEXITCODE -ne 0) { throw 'Restore failed.' }
dotnet build (Join-Path $PSScriptRoot 'Qc214BatchFailureMemory.csproj') --no-restore -t:Rebuild
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
dotnet (Join-Path $PSScriptRoot 'bin/Debug/net9.0/Qc214BatchFailureMemory.dll')
if ($LASTEXITCODE -ne 0) { throw 'Test failed.' }
