# Offline inspection of local Worker source, helper IL and an unconnected OracleCommand.
param([string]$SourceRoot = 'D:\iMES\CSiMES')
if ($PSVersionTable.PSEdition -ne 'Desktop' -or $PSVersionTable.PSVersion.Major -ne 5) {
    throw 'Run with Windows PowerShell 5.1 / .NET Framework.'
}
$ErrorActionPreference = 'Stop'
$passed = 0
function Assert-True([bool]$condition, [string]$name) {
    if (-not $condition) { throw "Failed: $name" }
    $script:passed++
}
function Get-Calls([Reflection.MethodInfo]$method) {
    $map = @{}
    [Reflection.Emit.OpCodes].GetFields() | ForEach-Object {
        $op = $_.GetValue($null)
        $map[([int]$op.Value -band 65535)] = $op
    }
    $bytes = $method.GetMethodBody().GetILAsByteArray()
    $calls = New-Object 'System.Collections.Generic.List[string]'
    $i = 0
    while ($i -lt $bytes.Length) {
        $key = [int]$bytes[$i]; $i++
        if ($key -eq 254) { $key = 65024 + [int]$bytes[$i]; $i++ }
        $op = $map[$key]
        if ($null -eq $op) { throw 'Unknown IL opcode' }
        $kind = $op.OperandType.ToString(); $size = 0
        switch ($kind) {
            'ShortInlineI' {$size=1} 'ShortInlineVar' {$size=1} 'ShortInlineBrTarget' {$size=1}
            'InlineVar' {$size=2}
            'InlineI' {$size=4} 'InlineBrTarget' {$size=4} 'InlineField' {$size=4}
            'InlineMethod' {$size=4} 'InlineSig' {$size=4} 'InlineString' {$size=4}
            'InlineTok' {$size=4} 'InlineType' {$size=4} 'ShortInlineR' {$size=4}
            'InlineI8' {$size=8} 'InlineR' {$size=8}
            'InlineSwitch' {$size=4+4*[BitConverter]::ToInt32($bytes,$i)}
        }
        if ($kind -eq 'InlineMethod') {
            try {
                $member = $method.Module.ResolveMethod([BitConverter]::ToInt32($bytes,$i))
                $calls.Add($member.DeclaringType.FullName + '::' + $member.Name)
            }
            catch { throw 'Unable to resolve an IL method token; review dependencies and assembly.' }
        }
        $i += $size
    }
    return @($calls.ToArray())
}

$worker = Join-Path $SourceRoot 'STD\MESAgent\MESIEW\IEWService\IEWService.cs'
$helperPath = Join-Path $SourceRoot 'STD\MES_S_DLL\data_access_service.dll'
$providerPath = Join-Path $SourceRoot 'STD\MES_S_DLL\Oracle.ManagedDataAccess.dll'
Assert-True ((Get-FileHash -Algorithm SHA256 -LiteralPath $worker).Hash -eq '5CD8FA4A5D3A1386DE343C374C1F497DACA433DE9593A63CF3212A0E10C1A616') 'source fingerprint'
Assert-True ((Get-FileHash -Algorithm SHA256 -LiteralPath $helperPath).Hash -eq 'AD32CEE2D9DF0ACC18240D4470044683DFDF52CEEEF8BD36BB915E5F31190563') 'helper fingerprint'
Assert-True ((Get-FileHash -Algorithm SHA256 -LiteralPath $providerPath).Hash -eq '0D8ACCC9074F931A431881964668B699F6548AF8B64A4ED311D4846B1CA04376') 'provider fingerprint'
$source = Get-Content -Raw -Encoding UTF8 -LiteralPath $worker
$start = $source.IndexOf('Insert into tblIEWAutoRunDetail', [StringComparison]::Ordinal)
if ($start -lt 0) { throw 'Worker insert not found' }
$end = $source.IndexOf('ExecuteSQLNoneQuery_Parameter', $start, [StringComparison]::Ordinal)
if ($end -lt 0) { throw 'Worker helper call not found' }
$excerpt = $source.Substring($start, $end - $start)
$tokens = @([regex]::Matches($excerpt, ':p\d+\b') | ForEach-Object { $_.Value.Substring(1) })
$parameters = @([regex]::Matches($excerpt, 'pars\.Add\(new clsDbParameter\("(p\d+)"') | ForEach-Object { $_.Groups[1].Value })
Assert-True (($tokens -join ',') -eq 'p1,p2,p3,p4,p5,p6,p7,p58,p9') 'source placeholder sequence'
Assert-True (($parameters -join ',') -eq 'p1,p2,p3,p4,p5,p6,p7,p8,p9') 'source parameter sequence'

$provider = [Reflection.Assembly]::LoadFrom($providerPath)
$assembly = [Reflection.Assembly]::LoadFrom($helperPath)
Assert-True ($provider.GetName().Version.ToString() -eq '4.122.1.0') 'provider assembly version'
Assert-True ($assembly.GetName().Version.ToString() -eq '6.0.0.0') 'helper assembly version'
$type = $assembly.GetType('iMESCore.DataBase.iMESSql', $true)
$helper = $type.GetMethod('ExecuteSQLNoneQuery_Parameter')
$factory = $type.GetMethod('CreateCommand')
$add = $type.GetMethod('AddCommandParameter', [Type[]]@([Data.IDbCommand], [string], [object]))
$helperCalls = @(Get-Calls $helper)
$factoryCalls = @(Get-Calls $factory)
$addCalls = @(Get-Calls $add)
Assert-True (($helperCalls -contains 'iMESCore.DataBase.iMESSql::CreateCommand') -and ($helperCalls -contains 'iMESCore.DataBase.iMESSql::AddCommandParameter') -and ($helperCalls -contains 'System.Data.IDbCommand::ExecuteNonQuery')) 'helper call path'
Assert-True ($factoryCalls -contains 'Oracle.ManagedDataAccess.Client.OracleCommand::.ctor') 'factory creates OracleCommand'
Assert-True (-not (($helperCalls + $factoryCalls + $addCalls) -match '::set_BindByName$')) 'no BindByName setter in inspected methods'
Assert-True ($addCalls -contains 'Oracle.ManagedDataAccess.Client.OracleParameterCollection::Add') 'Oracle parameters added to collection'

$connection = New-Object Oracle.ManagedDataAccess.Client.OracleConnection
try {
    # The inspected factory only constructs/configures the command; connection stays closed.
    $factoryCommand = $factory.Invoke($null, [object[]]@('', $connection.PSObject.BaseObject, 30))
    try {
        Assert-True ($connection.State -eq [Data.ConnectionState]::Closed -and -not $factoryCommand.BindByName) 'local helper factory preserves false on an unconnected command'
    }
    finally { $factoryCommand.Dispose() }
}
finally { $connection.Dispose() }

$command = New-Object Oracle.ManagedDataAccess.Client.OracleCommand
try {
    $command.CommandText = 'INSERT INTO DEV_TABLE VALUES (:p1,:p2,:p3,:p4,:p5,:p6,:p7,:p58,:p9)'
    foreach ($name in $parameters) {
        $p = $command.Parameters.Add($name, [Oracle.ManagedDataAccess.Client.OracleDbType]::Varchar2)
        $p.Value = 'SYNTHETIC'
    }
    Assert-True (-not $command.BindByName) 'new local provider command defaults to positional mode'
    Assert-True ($command.Parameters.Count -eq 9 -and $command.Parameters[7].ParameterName -eq 'p8' -and $tokens[7] -eq 'p58') 'eighth parameter and placeholder differ in name but share position'
}
finally { $command.Dispose() }

# SQLCommandTuning is string-only in the inspected IL; no connection is created here.
$sql = 'INSERT INTO DEV_TABLE VALUES (:p1,:p2,:p3,:p4,:p5,:p6,:p7,:p58,:p9)'
$tuning = $type.GetMethod('SQLCommandTuning')
foreach ($db in @('oracle','mssql')) {
    $argsForTuning = @($db, $sql)
    Assert-True ($tuning.Invoke($null, $argsForTuning) -eq $sql) "$db tuning preserves synthetic SQL"
}
$mssqlSql = $sql
foreach ($name in $parameters) { $mssqlSql = $mssqlSql.Replace((':'+$name), ('@'+$name)) }
$sqlNames = @([regex]::Matches($mssqlSql, '@p\d+\b') | ForEach-Object { $_.Value.Substring(1) })
Assert-True ($sqlNames[7] -eq 'p58' -and -not ($parameters -contains 'p58')) 'MSSQL synthetic replacement leaves unmatched p58'
Write-Output ("Offline synthetic checks passed: " + $passed)
