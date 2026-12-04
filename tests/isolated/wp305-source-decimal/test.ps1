# Synthetic reproduction of selected source operations, not a WinForms test.
if ($PSVersionTable.PSEdition -ne 'Desktop' -or $PSVersionTable.PSVersion.Major -ne 5) {
    throw 'Run with Windows PowerShell 5.1 / .NET Framework.'
}
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName Microsoft.VisualBasic
$previousCulture = [System.Threading.Thread]::CurrentThread.CurrentCulture
$passed = 0
function Assert-True([bool]$condition, [string]$name) {
    if (-not $condition) { throw "Failed: $name" }
    $script:passed++
}
function Converts-WithError([string]$value, [type]$exceptionType) {
    try { [void][Convert]::ToDecimal($value); return $false }
    catch {
        $e = $_.Exception
        while ($null -ne $e) {
            if ($exceptionType.IsInstanceOfType($e)) { return $true }
            $e = $e.InnerException
        }
        return $false
    }
}
try {
    [System.Threading.Thread]::CurrentThread.CurrentCulture = [Globalization.CultureInfo]::GetCultureInfo('zh-TW')
    $long = '1.00000000000000000000000000001'
    Assert-True ([Microsoft.VisualBasic.Information]::IsNumeric($long)) 'long numeric input passes IsNumeric'
    $d = [Convert]::ToDecimal($long)
    Assert-True ($d -eq [decimal]1) 'long fractional value rounds during Decimal conversion'
    $single = [Convert]::ToDecimal($d.ToString('0.####'))
    Assert-True ($single -eq 1 -and $single -le 1) 'single value equals standard and upper boundary'

    $d = [Convert]::ToDecimal('1.00004')
    $single = [Convert]::ToDecimal($d.ToString('0.####'))
    Assert-True ($single -eq 1 -and $d -ne 1) 'single and multi value comparison differ'
    Assert-True (([Convert]::ToDecimal('1.00005')).ToString('0.####') -eq '1.0001') 'positive formatting midpoint'
    Assert-True (([Convert]::ToDecimal('-1.00005')).ToString('0.####') -eq '-1.0001') 'negative formatting midpoint'
    Assert-True ([Microsoft.VisualBasic.Information]::IsNumeric('1e0')) 'scientific notation passes IsNumeric'
    Assert-True (Converts-WithError '1e0' ([FormatException])) 'scientific notation fails Decimal string conversion'
    Assert-True ([Microsoft.VisualBasic.Information]::IsNumeric('79228162514264337593543950336')) 'oversized number passes IsNumeric'
    Assert-True (Converts-WithError '79228162514264337593543950336' ([OverflowException])) 'oversized Decimal conversion fails'
    Assert-True (([Convert]::ToDecimal('+1') -eq 1) -and ([Convert]::ToDecimal('-1') -eq -1)) 'signed numbers'
    Assert-True (([Convert]::ToDecimal('1,234')) -eq 1234) 'zh-TW grouping'
    [System.Threading.Thread]::CurrentThread.CurrentCulture = [Globalization.CultureInfo]::GetCultureInfo('de-DE')
    Assert-True (([Convert]::ToDecimal('1,234')) -eq [decimal]::Parse('1.234', [Globalization.CultureInfo]::InvariantCulture)) 'de-DE decimal separator'
    Assert-True (([Convert]::ToDecimal('1.00001')) -eq 100001) 'de-DE grouping interpretation'
    Write-Output ("Synthetic checks passed: " + $passed)
}
finally {
    [System.Threading.Thread]::CurrentThread.CurrentCulture = $previousCulture
}
