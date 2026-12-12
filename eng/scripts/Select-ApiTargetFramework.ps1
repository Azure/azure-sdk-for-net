[CmdletBinding()]
param([Parameter(Mandatory)][string]$TargetFrameworks)

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'

$frameworks = foreach ($framework in $TargetFrameworks.Split(';', [StringSplitOptions]::TrimEntries)) {
    if ($framework -match '^net(\d+\.\d+)(?:-(.+))?$') {
        @{ Name = $framework; Family = 4; Version = [version]$Matches[1]; Platform = $Matches.ContainsKey(2) }
    } elseif ($framework -match '^netcoreapp(\d+\.\d+)$') {
        @{ Name = $framework; Family = 3; Version = [version]$Matches[1]; Platform = $false }
    } elseif ($framework -match '^netstandard(\d+\.\d+)$') {
        @{ Name = $framework; Family = 2; Version = [version]$Matches[1]; Platform = $false }
    } elseif ($framework -match '^net(\d)(\d)(\d?)$') {
        $patch = if ($Matches[3]) { $Matches[3] } else { '0' }
        @{ Name = $framework; Family = 1; Version = [version]"$($Matches[1]).$($Matches[2]).$patch"; Platform = $false }
    } elseif ($framework) {
        throw "Unsupported API listing target framework: $framework"
    }
}
$selected = $frameworks | Sort-Object { $_.Family }, { $_.Version }, { -not $_.Platform }, { $_.Name } -Descending | Select-Object -First 1
if (!$selected) {
    throw 'No target framework available for API listing.'
}
return $selected.Name
