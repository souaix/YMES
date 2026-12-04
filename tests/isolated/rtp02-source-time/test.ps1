# Synthetic CLR/PowerShell reproduction of selected source operations; not a UI or DB test.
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
function Form-Service-CoreBoundary([datetime]$value) {
    # Form formats Value to seconds, Service parses, Core formats to seconds.
    $xmlValue = [Microsoft.VisualBasic.Strings]::Format($value, 'yyyy/MM/dd HH:mm:ss')
    $serviceValue = [Convert]::ToDateTime($xmlValue)
    $sqlValue = [Microsoft.VisualBasic.Strings]::Format($serviceValue, 'yyyy/MM/dd H:mm:ss')
    return [Convert]::ToDateTime($sqlValue)
}
try {
    foreach ($culture in @('zh-TW', 'en-US')) {
        [System.Threading.Thread]::CurrentThread.CurrentCulture = [Globalization.CultureInfo]::GetCultureInfo($culture)
        $startOfMinute = [datetime]::new(2026, 12, 4, 12, 34, 0)
        $endOfMinute = [datetime]::new(2026, 12, 4, 12, 34, 59)
        $bound = Form-Service-CoreBoundary $startOfMinute
        Assert-True ($bound -eq $startOfMinute) "$culture second-zero boundary retained"
        Assert-True ($startOfMinute -le $bound) "$culture equality is included"
        Assert-True (-not ($startOfMinute.AddSeconds(1) -le $bound)) "$culture next second excluded"
        Assert-True (-not ($endOfMinute -le $bound)) "$culture minute end excluded from second-zero boundary"
        $bound = Form-Service-CoreBoundary $endOfMinute
        Assert-True ($bound -eq $endOfMinute) "$culture second-59 boundary retained"
        Assert-True ($endOfMinute -le $bound) "$culture second-59 equality included"
        Assert-True (-not ($endOfMinute.AddSeconds(1) -le $bound)) "$culture next minute excluded"
        $defaultEnd = [datetime]::new(2026, 12, 4, 23, 59, 59)
        Assert-True ((Form-Service-CoreBoundary $defaultEnd) -eq $defaultEnd) "$culture default end retained"
    }
    Write-Output ("Synthetic checks passed: " + $passed)
}
finally {
    [System.Threading.Thread]::CurrentThread.CurrentCulture = $previousCulture
}
