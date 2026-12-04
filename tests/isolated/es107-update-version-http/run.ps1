$ErrorActionPreference='Stop'
$root=(Resolve-Path (Join-Path $PSScriptRoot '../../..')).Path
$source=[IO.File]::ReadAllText((Join-Path $root 'src/YMes.Api/Ems/EquipmentCapabilityBasisRepository.cs'))
$start=$source.IndexOf('public sealed record EquipmentCapabilityBasisUpdateRequest',[StringComparison]::Ordinal)
$end=$source.IndexOf('public sealed record EquipmentCapabilityBasisDeleteRequest',[StringComparison]::Ordinal)
if($start -lt 0 -or $end -le $start -or $source.IndexOf('public sealed record EquipmentCapabilityBasisUpdateRequest',$start+1,[StringComparison]::Ordinal) -ge 0) {throw 'Unexpected DTO structure'}
New-Item -ItemType Directory -Force (Join-Path $PSScriptRoot 'obj') | Out-Null
[IO.File]::WriteAllText((Join-Path $PSScriptRoot 'obj/ExtractedUpdateRequest.cs'),"using System.Text.Json.Serialization;`nnamespace YMes.Api.Ems;`n"+$source.Substring($start,$end-$start),[Text.UTF8Encoding]::new($false))
$project=Join-Path $PSScriptRoot 'Es107UpdateVersionHttp.csproj'
dotnet restore $project --source "$env:USERPROFILE/.nuget/packages" -p:NuGetAudit=false
if($LASTEXITCODE -ne 0){throw 'Restore failed'}
dotnet run --project $project --no-restore
if($LASTEXITCODE -ne 0){throw 'Test failed'}
