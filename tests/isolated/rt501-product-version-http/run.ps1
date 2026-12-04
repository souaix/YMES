$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$expected=@{
  'src/YMes.Api/Reports/ConfirmLotRepository.cs'='b0f1f411e160ac9e619c4cd02a3f6febc4042c4b13134f392a20bf1a2399158d'
  'src/YMes.Api/Reports/ConfirmLotController.cs'='ba312b3be41965a35b5f84f58a1c0a95a3d6071f8c95df98c7de76ca21815e1c'
  'src/YMes.Api/Reports/ConfirmLotModels.cs'='e285de9e78a3352721e55c506804d54ebc9032d9cc71b7ed554b22f437d0df06'
}
foreach($name in $expected.Keys) { if((Get-FileHash -Algorithm SHA256 -LiteralPath (Join-Path $root $name)).Hash -ne $expected[$name]) { throw "Source SHA mismatch: $name" } }
$src=[IO.File]::ReadAllText((Join-Path $root 'src/YMes.Api/Reports/ConfirmLotRepository.cs'))
$start=$src.IndexOf('        var offset = checked((page - 1) * pageSize);',[StringComparison]::Ordinal)
$end=$src.IndexOf('    private static string? Filter(',[StringComparison]::Ordinal)
if($start -lt 0 -or $end -le $start -or $src.IndexOf('        var offset = checked((page - 1) * pageSize);',$start+1,[StringComparison]::Ordinal) -ge 0) { throw 'Unexpected source structure' }
$stub="        return await Task.FromResult(SyntheticQuery.Run(productVersions, lotNos, page, pageSize));`n    }`n`n"
$out=Join-Path $PSScriptRoot 'obj/ConfirmLotRepository.synthetic.cs'
New-Item -ItemType Directory -Force -Path (Split-Path $out) | Out-Null
[IO.File]::WriteAllText($out,$src.Substring(0,$start)+$stub+$src.Substring($end),[Text.UTF8Encoding]::new($false))
$project=Join-Path $PSScriptRoot 'Rt501ProductVersionHttp.csproj'
dotnet restore $project --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if($LASTEXITCODE -ne 0) { throw 'Restore failed' }
dotnet run --project $project --no-restore
if($LASTEXITCODE -ne 0) { throw 'Test failed' }
