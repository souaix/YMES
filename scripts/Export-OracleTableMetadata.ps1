# Export structure only, using an already-open Oracle.ManagedDataAccess connection.
# The caller owns and disposes the connection. Objects must contain Owner and Table.
# Review output for sensitive literals in defaults, checks and trigger bodies before sharing.
param(
    [Parameter(Mandatory = $true)][object]$Connection,
    [Parameter(Mandatory = $true)][object[]]$Objects,
    [Parameter(Mandatory = $true)][string]$OutputDirectory,
    [switch]$SkipTableDdl,
    [ValidateSet('Full', 'Columns', 'Defaults', 'Constraints', 'Indexes', 'Triggers')][string]$MetadataScope = 'Full',
    [string[]]$DdlNames = @()
)

Set-StrictMode -Version 2
$ErrorActionPreference = 'Stop'
if ($Connection.State.ToString() -ne 'Open') { throw 'An open Oracle connection is required.' }
if (-not (Test-Path -LiteralPath $OutputDirectory -PathType Container)) { throw 'Output directory must already exist.' }
if ($MetadataScope -in @('Full', 'Columns', 'Defaults', 'Constraints') -and $DdlNames.Count -gt 0) { throw 'DdlNames is only supported for Indexes or Triggers scope.' }
if ($MetadataScope -ne 'Full' -and $SkipTableDdl) { throw 'SkipTableDdl is only supported for Full scope; scoped exports never request table DDL.' }
$requestedDdlNames = @($DdlNames | ForEach-Object {
    $name = ([string]$_).ToUpperInvariant()
    if ($name -notmatch '^[A-Z][A-Z0-9_$#]{0,127}$') { throw 'DDL names must be unquoted Oracle identifiers.' }
    $name
} | Select-Object -Unique)

function Get-SafeErrorCode($Exception) {
    $current = $Exception
    while ($null -ne $current) {
        if ($current.GetType().FullName -eq 'Oracle.ManagedDataAccess.Client.OracleException') {
            return ('ORA-{0:D5}' -f [int]$current.Number)
        }
        $current = $current.InnerException
    }
    return 'ERROR'
}

function Invoke-ReadQuery([string]$Sql, [hashtable]$Parameters) {
    $cmd = $null
    $reader = $null
    try {
        $cmd = $Connection.CreateCommand()
        $cmd.BindByName = $true
        $cmd.InitialLONGFetchSize = -1
        $cmd.InitialLOBFetchSize = -1
        $cmd.CommandText = $Sql
        foreach ($name in $Parameters.Keys) {
            $p = $cmd.CreateParameter()
            $p.ParameterName = $name
            $p.Value = [string]$Parameters[$name]
            [void]$cmd.Parameters.Add($p)
        }
        $reader = $cmd.ExecuteReader()
        $rows = New-Object 'System.Collections.Generic.List[object]'
        while ($reader.Read()) {
            $row = [ordered]@{}
            for ($i = 0; $i -lt $reader.FieldCount; $i++) {
                $value = $null
                if (-not $reader.IsDBNull($i)) {
                    $v = $reader.GetValue($i)
                    if ($v.GetType().FullName -eq 'Oracle.ManagedDataAccess.Types.OracleClob') { $value = $v.Value }
                    elseif ($v -is [datetime]) { $value = $v.ToString('o', [Globalization.CultureInfo]::InvariantCulture) }
                    else { $value = [Convert]::ToString($v, [Globalization.CultureInfo]::InvariantCulture) }
                }
                $row[$reader.GetName($i)] = $value
            }
            $rows.Add([pscustomobject]$row)
        }
        return [pscustomobject]@{ status = 'OK'; rows = @($rows.ToArray()) }
    }
    catch {
        return [pscustomobject]@{ status = (Get-SafeErrorCode $_.Exception); rows = @() }
    }
    finally {
        if ($null -ne $reader) { $reader.Dispose() }
        if ($null -ne $cmd) { $cmd.Dispose() }
    }
}

function Get-ObjectDdl([string]$Type, [string]$Owner, [string]$Name) {
    return Invoke-ReadQuery 'SELECT DBMS_METADATA.GET_DDL(:object_type, :object_name, :object_owner) AS DDL FROM DUAL' @{
        object_type = $Type; object_name = $Name; object_owner = $Owner
    }
}

$nls = $null
if ($MetadataScope -in @('Full', 'Columns')) {
    $nls = Invoke-ReadQuery "SELECT PARAMETER, VALUE FROM NLS_DATABASE_PARAMETERS WHERE PARAMETER IN ('NLS_CHARACTERSET', 'NLS_NCHAR_CHARACTERSET', 'NLS_LENGTH_SEMANTICS') ORDER BY PARAMETER" @{}
}
$seen = @{}
foreach ($item in $Objects) {
    $owner = ([string]$item.Owner).ToUpperInvariant()
    $table = ([string]$item.Table).ToUpperInvariant()
    if ($owner -notmatch '^[A-Z][A-Z0-9_$#]{0,127}$' -or $table -notmatch '^[A-Z][A-Z0-9_$#]{0,127}$') {
        throw 'Owner and table must be unquoted Oracle identifiers.'
    }
    $key = "$owner.$table"
    if ($seen.ContainsKey($key)) { continue }
    $seen[$key] = $true
    $bind = @{ owner = $owner; table_name = $table }
    if ($MetadataScope -ne 'Full') {
        $path = Join-Path $OutputDirectory ("oracle_{0}_{1}_{2}_metadata.json" -f $owner, $table, $MetadataScope.ToLowerInvariant())
        if (Test-Path -LiteralPath $path) { throw 'Scoped output already exists; choose another output directory to preserve prior evidence.' }
        $meta = [ordered]@{
            owner = $owner; table = $table
            scope = "Oracle dictionary supplemental scope: $MetadataScope; no business rows"
            visibility_note = 'Zero ALL_* rows can mean absent or inaccessible; do not infer absence.'
        }
        $ddls = New-Object 'System.Collections.Generic.List[object]'
        $matchedNames = @{}
        if ($MetadataScope -eq 'Columns') {
            $meta.nls_database_parameters = $nls
            $meta.columns = Invoke-ReadQuery 'SELECT COLUMN_ID, COLUMN_NAME, DATA_TYPE, DATA_LENGTH, CHAR_USED, CHAR_LENGTH FROM ALL_TAB_COLS WHERE OWNER = :owner AND TABLE_NAME = :table_name ORDER BY COLUMN_ID, INTERNAL_COLUMN_ID' $bind
        }
        elseif ($MetadataScope -eq 'Defaults') {
            $meta.defaults = Invoke-ReadQuery 'SELECT COLUMN_NAME, DATA_DEFAULT FROM ALL_TAB_COLS WHERE OWNER = :owner AND TABLE_NAME = :table_name ORDER BY COLUMN_ID, INTERNAL_COLUMN_ID' $bind
        }
        elseif ($MetadataScope -eq 'Constraints') {
            $meta.constraints = Invoke-ReadQuery 'SELECT OWNER, CONSTRAINT_NAME, CONSTRAINT_TYPE, STATUS, VALIDATED, DEFERRABLE, DEFERRED, R_OWNER, R_CONSTRAINT_NAME, DELETE_RULE, INDEX_OWNER, INDEX_NAME, SEARCH_CONDITION FROM ALL_CONSTRAINTS WHERE OWNER = :owner AND TABLE_NAME = :table_name ORDER BY CONSTRAINT_NAME' $bind
            $meta.constraint_columns = Invoke-ReadQuery 'SELECT OWNER, CONSTRAINT_NAME, COLUMN_NAME, POSITION FROM ALL_CONS_COLUMNS WHERE OWNER = :owner AND TABLE_NAME = :table_name ORDER BY CONSTRAINT_NAME, POSITION' $bind
            $meta.foreign_key_references = Invoke-ReadQuery 'SELECT C.OWNER, C.CONSTRAINT_NAME, C.R_OWNER, C.R_CONSTRAINT_NAME, R.TABLE_NAME AS REFERENCED_TABLE, L.POSITION, L.COLUMN_NAME AS LOCAL_COLUMN, RC.COLUMN_NAME AS REFERENCED_COLUMN FROM ALL_CONSTRAINTS C LEFT JOIN ALL_CONSTRAINTS R ON R.OWNER = C.R_OWNER AND R.CONSTRAINT_NAME = C.R_CONSTRAINT_NAME LEFT JOIN ALL_CONS_COLUMNS L ON L.OWNER = C.OWNER AND L.CONSTRAINT_NAME = C.CONSTRAINT_NAME LEFT JOIN ALL_CONS_COLUMNS RC ON RC.OWNER = R.OWNER AND RC.CONSTRAINT_NAME = R.CONSTRAINT_NAME AND RC.POSITION = L.POSITION WHERE C.OWNER = :owner AND C.TABLE_NAME = :table_name AND C.CONSTRAINT_TYPE = ''R'' ORDER BY C.CONSTRAINT_NAME, L.POSITION' $bind
        }
        elseif ($MetadataScope -eq 'Indexes') {
            $meta.indexes = Invoke-ReadQuery 'SELECT OWNER, INDEX_NAME, TABLE_OWNER, TABLE_NAME, INDEX_TYPE, UNIQUENESS, STATUS, PARTITIONED, VISIBILITY FROM ALL_INDEXES WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY OWNER, INDEX_NAME' $bind
            $meta.index_columns = Invoke-ReadQuery 'SELECT INDEX_OWNER, INDEX_NAME, COLUMN_NAME, COLUMN_POSITION, COLUMN_LENGTH, DESCEND FROM ALL_IND_COLUMNS WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY INDEX_OWNER, INDEX_NAME, COLUMN_POSITION' $bind
            $meta.index_expressions = Invoke-ReadQuery 'SELECT INDEX_OWNER, INDEX_NAME, COLUMN_POSITION, COLUMN_EXPRESSION FROM ALL_IND_EXPRESSIONS WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY INDEX_OWNER, INDEX_NAME, COLUMN_POSITION' $bind
            foreach ($index in $meta.indexes.rows) {
                if ($requestedDdlNames -contains $index.INDEX_NAME) {
                    $matchedNames[$index.INDEX_NAME] = $true
                    $ddls.Add([pscustomobject]@{ type = 'INDEX'; owner = $index.OWNER; name = $index.INDEX_NAME; result = (Get-ObjectDdl 'INDEX' $index.OWNER $index.INDEX_NAME) })
                }
            }
        }
        elseif ($MetadataScope -eq 'Triggers') {
            $meta.triggers = Invoke-ReadQuery 'SELECT OWNER, TRIGGER_NAME, TRIGGER_TYPE, TRIGGERING_EVENT, TABLE_OWNER, TABLE_NAME, STATUS, WHEN_CLAUSE FROM ALL_TRIGGERS WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY OWNER, TRIGGER_NAME' $bind
            foreach ($trigger in $meta.triggers.rows) {
                if ($requestedDdlNames -contains $trigger.TRIGGER_NAME) {
                    $matchedNames[$trigger.TRIGGER_NAME] = $true
                    $ddls.Add([pscustomobject]@{ type = 'TRIGGER'; owner = $trigger.OWNER; name = $trigger.TRIGGER_NAME; result = (Get-ObjectDdl 'TRIGGER' $trigger.OWNER $trigger.TRIGGER_NAME) })
                }
            }
        }
        if ($MetadataScope -in @('Indexes', 'Triggers')) {
            $meta.requested_ddl_names = $requestedDdlNames
            $meta.unmatched_ddl_names = @($requestedDdlNames | Where-Object { -not $matchedNames.ContainsKey($_) })
            $meta.ddl = @($ddls.ToArray())
        }
        $meta | ConvertTo-Json -Depth 20 | Out-File -LiteralPath $path -Encoding utf8
        continue
    }
    $meta = [ordered]@{
        owner = $owner; table = $table
        scope = 'Oracle dictionary and DBMS_METADATA only; no business rows'
        visibility_note = 'Zero ALL_* rows can mean absent or inaccessible; do not infer absence.'
        nls_database_parameters = $nls
        table_visibility = (Invoke-ReadQuery 'SELECT OWNER, TABLE_NAME, TABLESPACE_NAME, STATUS FROM ALL_TABLES WHERE OWNER = :owner AND TABLE_NAME = :table_name' $bind)
        columns = (Invoke-ReadQuery 'SELECT COLUMN_ID, COLUMN_NAME, DATA_TYPE, DATA_TYPE_OWNER, DATA_LENGTH, CHAR_USED, CHAR_LENGTH, DATA_PRECISION, DATA_SCALE, NULLABLE, DATA_DEFAULT, HIDDEN_COLUMN, VIRTUAL_COLUMN FROM ALL_TAB_COLS WHERE OWNER = :owner AND TABLE_NAME = :table_name ORDER BY COLUMN_ID, INTERNAL_COLUMN_ID' $bind)
        constraints = (Invoke-ReadQuery 'SELECT OWNER, CONSTRAINT_NAME, CONSTRAINT_TYPE, STATUS, VALIDATED, DEFERRABLE, DEFERRED, R_OWNER, R_CONSTRAINT_NAME, DELETE_RULE, INDEX_OWNER, INDEX_NAME, SEARCH_CONDITION FROM ALL_CONSTRAINTS WHERE OWNER = :owner AND TABLE_NAME = :table_name ORDER BY CONSTRAINT_NAME' $bind)
        constraint_columns = (Invoke-ReadQuery 'SELECT OWNER, CONSTRAINT_NAME, COLUMN_NAME, POSITION FROM ALL_CONS_COLUMNS WHERE OWNER = :owner AND TABLE_NAME = :table_name ORDER BY CONSTRAINT_NAME, POSITION' $bind)
        foreign_key_references = (Invoke-ReadQuery 'SELECT C.OWNER, C.CONSTRAINT_NAME, C.R_OWNER, C.R_CONSTRAINT_NAME, R.TABLE_NAME AS REFERENCED_TABLE, L.POSITION, L.COLUMN_NAME AS LOCAL_COLUMN, RC.COLUMN_NAME AS REFERENCED_COLUMN FROM ALL_CONSTRAINTS C LEFT JOIN ALL_CONSTRAINTS R ON R.OWNER = C.R_OWNER AND R.CONSTRAINT_NAME = C.R_CONSTRAINT_NAME LEFT JOIN ALL_CONS_COLUMNS L ON L.OWNER = C.OWNER AND L.CONSTRAINT_NAME = C.CONSTRAINT_NAME LEFT JOIN ALL_CONS_COLUMNS RC ON RC.OWNER = R.OWNER AND RC.CONSTRAINT_NAME = R.CONSTRAINT_NAME AND RC.POSITION = L.POSITION WHERE C.OWNER = :owner AND C.TABLE_NAME = :table_name AND C.CONSTRAINT_TYPE = ''R'' ORDER BY C.CONSTRAINT_NAME, L.POSITION' $bind)
        indexes = (Invoke-ReadQuery 'SELECT OWNER, INDEX_NAME, TABLE_OWNER, TABLE_NAME, INDEX_TYPE, UNIQUENESS, STATUS, PARTITIONED, VISIBILITY FROM ALL_INDEXES WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY OWNER, INDEX_NAME' $bind)
        index_columns = (Invoke-ReadQuery 'SELECT INDEX_OWNER, INDEX_NAME, COLUMN_NAME, COLUMN_POSITION, COLUMN_LENGTH, DESCEND FROM ALL_IND_COLUMNS WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY INDEX_OWNER, INDEX_NAME, COLUMN_POSITION' $bind)
        index_expressions = (Invoke-ReadQuery 'SELECT INDEX_OWNER, INDEX_NAME, COLUMN_POSITION, COLUMN_EXPRESSION FROM ALL_IND_EXPRESSIONS WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY INDEX_OWNER, INDEX_NAME, COLUMN_POSITION' $bind)
        triggers = (Invoke-ReadQuery 'SELECT OWNER, TRIGGER_NAME, TRIGGER_TYPE, TRIGGERING_EVENT, TABLE_OWNER, TABLE_NAME, STATUS, WHEN_CLAUSE FROM ALL_TRIGGERS WHERE TABLE_OWNER = :owner AND TABLE_NAME = :table_name ORDER BY OWNER, TRIGGER_NAME' $bind)
    }
    $ddls = New-Object 'System.Collections.Generic.List[object]'
    if ($SkipTableDdl) {
        $ddls.Add([pscustomobject]@{ type = 'TABLE'; owner = $owner; name = $table; result = [pscustomobject]@{ status = 'SKIPPED'; rows = @() } })
    }
    else {
        $ddls.Add([pscustomobject]@{ type = 'TABLE'; owner = $owner; name = $table; result = (Get-ObjectDdl 'TABLE' $owner $table) })
    }
    foreach ($index in $meta.indexes.rows) {
        $ddls.Add([pscustomobject]@{ type = 'INDEX'; owner = $index.OWNER; name = $index.INDEX_NAME; result = (Get-ObjectDdl 'INDEX' $index.OWNER $index.INDEX_NAME) })
    }
    foreach ($trigger in $meta.triggers.rows) {
        $ddls.Add([pscustomobject]@{ type = 'TRIGGER'; owner = $trigger.OWNER; name = $trigger.TRIGGER_NAME; result = (Get-ObjectDdl 'TRIGGER' $trigger.OWNER $trigger.TRIGGER_NAME) })
    }
    $meta.ddl = @($ddls.ToArray())
    $path = Join-Path $OutputDirectory ("oracle_{0}_{1}_metadata.json" -f $owner, $table)
    $meta | ConvertTo-Json -Depth 20 | Out-File -LiteralPath $path -Encoding utf8
}
