# Synthetic reproduction of the visible InitMONo MTC string branch only.
# It does not execute source Core, create serial numbers, or query a database.
if ($PSVersionTable.PSEdition -ne 'Desktop' -or $PSVersionTable.PSVersion.Major -ne 5) {
    throw 'Run with Windows PowerShell 5.1 / .NET Framework.'
}
$ErrorActionPreference = 'Stop'
$passed = 0
function Assert-True([bool]$condition, [string]$name) {
    if (-not $condition) { throw "Failed: $name" }
    $script:passed++
}
function Evaluate-Mtc([string]$code, [int]$getData, [int]$start, [int]$length, [int]$flag) {
    $value = ''
    $serial = 'PREFIX'
    if ($getData -eq 0 -or $getData -eq 2) {
        if (($code.Length - $start + 1) -lt $length) { throw '0000-220021' }
        if ($getData -eq 0) { $index = $start - 1 }
        else { $index = $code.Length - $start - $length + 1 }
        $value = $code.Substring($index, $length)
    }
    elseif ($getData -eq 1) { $value = $code }
    else { throw 'Test only models GetData 0, 1, 2.' }
    if ($flag -eq 1) { $serial += $value }
    return [pscustomobject]@{ Value = $value; Serial = $serial }
}
function Fails-With([scriptblock]$action, [type]$expected) {
    try { & $action | Out-Null; return $false }
    catch {
        $e = $_.Exception
        while ($null -ne $e) {
            if ($expected.IsInstanceOfType($e)) { return $true }
            $e = $e.InnerException
        }
        return $false
    }
}
$left = Evaluate-Mtc 'ABCDEF' 0 2 3 1
Assert-True ($left.Value -eq 'BCD' -and $left.Serial -eq 'PREFIXBCD') 'left offset is one-based'
$right = Evaluate-Mtc 'ABCDEF' 2 2 3 1
Assert-True ($right.Value -eq 'CDE' -and $right.Serial -eq 'PREFIXCDE') 'right offset is one-based'
Assert-True ((Evaluate-Mtc 'ABCDEF' 1 0 0 1).Value -eq 'ABCDEF') 'full code'
$unappended = Evaluate-Mtc 'ABCDEF' 0 2 3 0
Assert-True ($unappended.Value -eq 'BCD' -and $unappended.Serial -eq 'PREFIX') 'flag zero still fills Value'
Assert-True ((Evaluate-Mtc 'ABCDEF' 0 4 3 1).Value -eq 'DEF') 'last left segment'
Assert-True ((Evaluate-Mtc 'ABCDEF' 2 1 1 1).Value -eq 'F') 'last right character'
$insufficient = $false
try { Evaluate-Mtc 'ABCDEF' 0 5 3 1 | Out-Null } catch { $insufficient = $_.Exception.Message -eq '0000-220021' }
Assert-True $insufficient 'insufficient length takes source error branch'
Assert-True (Fails-With { Evaluate-Mtc 'ABCDEF' 0 0 2 1 } ([ArgumentOutOfRangeException])) 'invalid start reaches Substring error'
$dbNullCode = [DBNull]::Value.ToString()
Assert-True ($dbNullCode -eq '' -and (Evaluate-Mtc $dbNullCode 1 1 1 1).Value -eq '') 'DBNull ToString and full-code branch'
$emptyTooShort = $false
try { Evaluate-Mtc $dbNullCode 0 1 1 1 | Out-Null } catch { $emptyTooShort = $_.Exception.Message -eq '0000-220021' }
Assert-True $emptyTooShort 'empty code is too short for one character'
Assert-True ((Evaluate-Mtc 'ABCDEF' 0 7 0 1).Value -eq '') 'zero-length segment at end'
$supplementary = [char]::ConvertFromUtf32(0x1F600)
$half = (Evaluate-Mtc $supplementary 0 1 1 1).Value
Assert-True ($supplementary.Length -eq 2 -and [char]::IsHighSurrogate($half[0])) 'Substring counts UTF-16 code units'
Write-Output ("Synthetic checks passed: " + $passed)
