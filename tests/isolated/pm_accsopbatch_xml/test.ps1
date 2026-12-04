# Offline synthetic XML formatter and Service-selection reproduction; no DB or Service execution.
param([string]$SourceRoot = 'D:\iMES\CSiMES')
if ($PSVersionTable.PSEdition -ne 'Desktop' -or $PSVersionTable.PSVersion.Major -ne 5 -or [IntPtr]::Size -ne 4) {
    throw 'Run with 32-bit Windows PowerShell 5.1 / .NET Framework.'
}
$ErrorActionPreference = 'Stop'
$passed = 0
function Assert-True([bool]$condition, [string]$name) {
    if (-not $condition) { throw "Failed: $name" }
    $script:passed++
}
$files = @{
    'Customer\Production\MESWin\PM\PM_ACCTypeSOPBatchCopy_THEIL_BU1\frmACCTypeSOPBatchCopy.vb' = '6E6F7F41B504FDA381683F0CF76250B7CB2E522555944E0A38A4DA6E45C3897B'
    'Customer\Production\wsTHEIL\wsPM\wsPM.cs' = '2C9250102CE08FD99C7E3D4612DEB51AF42953FAA84FECC21AAD30C5C28F3833'
    'Customer\Production\MEStc_THEIL\tcPM\clsPMBasis.cs' = '199AA31AF77D2C80C745D59B1AE627C14D0479DAB1ED37F283C7BC3A900D6104'
    'STD\MESWin\COM\COM_Kit\clsKit.vb' = '30F89E5A6BA957E371DAE09CABFAE4F1251724D0133A9CAAAA8BC8E9D0DFB094'
    'STD\MESWin\COM\COM_Kit\obj\x86\Debug\COM_Kit.dll' = '80B73B066D1CE7E80B93DA76D5E0F05E4D547CC73B31D427AC08B48A17BBFFEC'
}
foreach ($relative in $files.Keys) {
    $path = Join-Path $SourceRoot $relative
    Assert-True ((Get-FileHash -Algorithm SHA256 -LiteralPath $path).Hash -eq $files[$relative]) "fingerprint $relative"
}
$kitPath = Join-Path $SourceRoot 'STD\MESWin\COM\COM_Kit\obj\x86\Debug\COM_Kit.dll'
$kit = [Reflection.Assembly]::LoadFrom($kitPath)
Assert-True ($kit.GetName().Version.ToString() -eq '6.0.0.0') 'debug assembly version'
$type = $kit.GetType('COM_Kit.clsKit', $true)
$refString = [string].MakeByRefType()
$valueMethod = $type.GetMethod('CombineXMLValue', [type[]]@($refString,$refString))
$valueTagMethod = $type.GetMethod('CombineXMLValueTag', [type[]]@($refString))
$multiMethod = $type.GetMethod('CombineXMLParameterMultiValue', [type[]]@($refString,$refString,$refString,$refString,$refString))
function New-Value([string]$element, [string]$text) {
    $inner = $valueMethod.Invoke($null, [object[]]@($element,$text))
    return $valueTagMethod.Invoke($null, [object[]]@($inner))
}
function New-Wrapper([string]$wrapper, [string]$values) {
    return $multiMethod.Invoke($null, [object[]]@($wrapper,'SOP','String',$values,''))
}
function Simulate-ServiceSelection([string]$payload) {
    $xml = New-Object System.Xml.XmlDocument
    $xml.LoadXml('<request><parameter>'+$payload+'</parameter></request>')
    $outer = $xml.DocumentElement.GetElementsByTagName('accsop')
    $rows = New-Object 'System.Collections.Generic.List[string]'
    if ($outer.Count -gt 0) {
        $values = $outer.Item(0).SelectNodes('value')
        foreach ($value in $values) {
            $nodes = $value.SelectNodes('PMEQPSOPNo')
            if ($nodes.Count -eq 0) { return [pscustomobject]@{ Error = '0000-200001'; Rows = @() } }
            $rows.Add($nodes.Item(0).InnerText)
        }
    }
    return [pscustomobject]@{ Error = ''; Rows = @($rows.ToArray()) }
}
$lower = New-Value 'pmeqpsopno' 'SYNTHETIC-01'
$upper = New-Value 'PMEQPSOPNo' 'SYNTHETIC-01'
$original = New-Wrapper 'eqpsop' $lower
Assert-True ($original.Contains('<eqpsop>') -and $original.Contains('<pmeqpsopno>')) 'formatter preserves child and produces original wrapper'
$result = Simulate-ServiceSelection $original
Assert-True ($result.Error -eq '' -and $result.Rows.Count -eq 0) 'original wrapper is not selected'
$wrapperOnly = New-Wrapper 'accsop' $lower
$result = Simulate-ServiceSelection $wrapperOnly
Assert-True ($result.Error -eq '0000-200001' -and $result.Rows.Count -eq 0) 'wrapper correction alone leaves case-sensitive child missing'
$fixed = New-Wrapper 'ACCSOP' $upper
$result = Simulate-ServiceSelection $fixed
Assert-True ($fixed.Contains('<accsop>') -and $result.Error -eq '' -and $result.Rows.Count -eq 1 -and $result.Rows[0] -eq 'SYNTHETIC-01') 'both names select one item'
$two = New-Wrapper 'accsop' ($upper + (New-Value 'PMEQPSOPNo' 'SYNTHETIC-02'))
$result = Simulate-ServiceSelection $two
Assert-True ($result.Rows.Count -eq 2 -and $result.Rows[1] -eq 'SYNTHETIC-02') 'two value nodes preserve order'
$result = Simulate-ServiceSelection (New-Wrapper 'accsop' '')
Assert-True ($result.Error -eq '' -and $result.Rows.Count -eq 0) 'wrapper without value nodes is accepted as empty selection by parser'
$result = Simulate-ServiceSelection (New-Wrapper 'accsop' (New-Value 'PMEQPSOPNo' ''))
Assert-True ($result.Error -eq '' -and $result.Rows.Count -eq 1 -and $result.Rows[0] -eq '') 'present empty child passes the node-existence check'
$result = Simulate-ServiceSelection (New-Wrapper 'accsop' ($upper+$upper))
Assert-True ($result.Rows.Count -eq 2 -and $result.Rows[0] -eq $result.Rows[1]) 'parser does not deduplicate'
$result = Simulate-ServiceSelection ((New-Wrapper 'accsop' $upper) + (New-Wrapper 'accsop' (New-Value 'PMEQPSOPNo' 'SYNTHETIC-02')))
Assert-True ($result.Rows.Count -eq 1 -and $result.Rows[0] -eq 'SYNTHETIC-01') 'only first wrapper is selected'
$nested = '<accsop><value><nested><PMEQPSOPNo>SYNTHETIC-01</PMEQPSOPNo></nested></value></accsop>'
$result = Simulate-ServiceSelection $nested
Assert-True ($result.Error -eq '0000-200001') 'child lookup is direct, not descendant'
Write-Output ("Offline synthetic checks passed: " + $passed)
