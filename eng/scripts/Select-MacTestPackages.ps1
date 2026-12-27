<#
.SYNOPSIS
Assigns each eligible direct package a stable macOS framework for SDK PR tests.
.DESCRIPTION
Assignments depend on the package name and PR number, not runtime weights or other packages.
Packages with the same assignment and matrix configs are batched together. A sidecar manifest
records each group's assignment for macOS matrix generation. Non-batched and framework-less
matrix entries are retained. If a package's batched configs have no common framework, all
its applicable frameworks are retained rather than dropping a config.
#>
[CmdletBinding()]
param (
  [Parameter(Mandatory = $true)][string]$PackageInfoFolder,
  [Parameter(Mandatory = $true)][string]$OutputFolder,
  [Parameter(Mandatory = $true)][string]$WeightsFile,
  [Parameter()][string]$DefaultMatrixFile,
  [Parameter()][array]$MatrixFilters = @(),
  [Parameter()][array]$MatrixReplace = @(),
  [Parameter()][string]$DisplayNameFilter = '.*',
  [Parameter()][long]$SelectionSeed = 0,
  [Parameter()][int]$Target = 240
)

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'
if ($Target -le 0) { throw 'Target must be greater than zero.' }
if (Test-Path $OutputFolder) { throw "Output folder already exists: $OutputFolder" }
$manifestFile = "$OutputFolder.manifest"
if (Test-Path $manifestFile) { throw "Manifest already exists: $manifestFile" }
New-Item $OutputFolder -ItemType Directory -Force | Out-Null

$useWeights = $false
if (Test-Path $WeightsFile) {
  try {
    $weights = Get-Content $WeightsFile -Raw | ConvertFrom-Json -AsHashtable
    foreach ($value in $weights.Values) { [void][int]$value }
    $useWeights = $weights.Count -gt 0
  }
  catch { Write-Warning "Unable to read test weights; using count-based batching: $($_.Exception.Message)" }
}
$defaultConfigs = if ($DefaultMatrixFile) { @(Get-Content $DefaultMatrixFile -Raw | ConvertFrom-Json -AsHashtable) } else { @() }
$matrixCache = [System.Collections.Generic.Dictionary[string, object]]::new([StringComparer]::Ordinal)
function Get-ConfigValue($dictionary, [string]$name) {
  if ($null -eq $dictionary) { return $null }
  foreach ($key in $dictionary.Keys) {
    if ($key -ieq $name) { return $dictionary[$key] }
  }
  return $null
}
if ($DefaultMatrixFile) { . (Join-Path $PSScriptRoot '..' 'common' 'scripts' 'job-matrix' 'job-matrix-functions.ps1') }
$packages = @(
  Get-ChildItem $PackageInfoFolder -Filter '*.json' -File -Recurse | ForEach-Object {
    $json = Get-Content $_.FullName -Raw | ConvertFrom-Json -AsHashtable
    if ((Get-ConfigValue $json 'IncludedForValidation') -ne $false) { return }
    $name = [string](Get-ConfigValue $json 'ArtifactName')
    $configs = Get-ConfigValue (Get-ConfigValue $json 'CIParameters') 'CIMatrixConfigs'
    $effectiveConfigs = if ($configs) { $configs } else { $defaultConfigs }
    $commonFrameworks = $null
    $nonBatchedNames = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    $hasMacMatrix = -not $DefaultMatrixFile
    foreach ($config in $(if ($DefaultMatrixFile) { $effectiveConfigs } else { @() })) {
      $key = ConvertTo-Json -InputObject $config -Depth 100 -Compress
      if (-not $matrixCache.ContainsKey($key)) {
        $nonSparse = @(Get-ConfigValue $config 'NonSparseParameters') | Where-Object { $null -ne $_ }
        $matrixCache[$key] = GenerateMatrixForConfig -ConfigPath (Get-ConfigValue $config 'Path') -Selection (Get-ConfigValue $config 'Selection') `
          -DisplayNameFilter $DisplayNameFilter `
          -Filters ($MatrixFilters + @('container=^$', 'SupportedClouds=^$|public', 'Pool=.*MacPool$')) `
          -Replace $MatrixReplace -NonSparseParameters $nonSparse
      }
      $matrix = @($matrixCache[$key] | Where-Object { $null -ne $_ })
      if ($matrix.Count -eq 0) { continue }
      $hasMacMatrix = $true
      if ((Get-ConfigValue $config 'PRBatching') -eq $false) {
        foreach ($entry in $matrix) { [void]$nonBatchedNames.Add([string]$entry.name) }
        continue
      }
      # The common serializer drops later entries with duplicate matrix names. Only
      # choose frameworks that survive that same per-config deduplication.
      $seenNames = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
      $surviving = @($matrix | Where-Object { $seenNames.Add([string]$_.name) })
      $frameworks = @($surviving | Where-Object { $_.parameters.Contains('TestTargetFramework') -and $_.parameters.TestTargetFramework } |
        ForEach-Object { [string]$_.parameters.TestTargetFramework } | Select-Object -Unique)
      [Array]::Sort($frameworks, [StringComparer]::Ordinal)
      if ($frameworks.Count -eq 0) { continue }
      if ($null -eq $commonFrameworks) { $commonFrameworks = $frameworks }
      else { $commonFrameworks = @($commonFrameworks | Where-Object { $_ -in $frameworks }) }
    }
    if (-not $hasMacMatrix) { Write-Host "Skipping ${name}: no applicable macOS matrix."; return }
    $framework = ''
    if ($null -ne $commonFrameworks -and $commonFrameworks.Count -gt 0) {
      $hash = [System.Security.Cryptography.SHA256]::HashData([System.Text.Encoding]::UTF8.GetBytes($name))
      [long]$number = ([long]$hash[0] -shl 24) + ([long]$hash[1] -shl 16) + ([long]$hash[2] -shl 8) + $hash[3]
      $offset = (($SelectionSeed % $commonFrameworks.Count) + $commonFrameworks.Count) % $commonFrameworks.Count
      $framework = $commonFrameworks[($number + $offset) % $commonFrameworks.Count]
    }
    elseif ($null -ne $commonFrameworks) {
      Write-Warning "Package $name has incompatible macOS framework sets; retaining all applicable frameworks."
    }
    [PSCustomObject]@{
      File = $_
      Name = $name
      Framework = $framework
      NonBatchedNames = @($nonBatchedNames)
      ConfigKey = if ($configs) { ConvertTo-Json -InputObject $configs -Depth 100 -Compress } else { '' }
    }
  }
)
$groups = [System.Collections.Generic.Dictionary[string, object]]::new([StringComparer]::Ordinal)
foreach ($package in $packages) {
  $key = ConvertTo-Json -InputObject @($package.ConfigKey, $package.Framework) -Compress
  if (-not $groups.ContainsKey($key)) { $groups[$key] = [System.Collections.Generic.List[object]]::new() }
  $groups[$key].Add($package)
}
$manifest = @()
$i = 0
foreach ($group in $groups.Values) {
  $folder = Join-Path $OutputFolder "group-$i"
  New-Item $folder -ItemType Directory -Force | Out-Null
  $j = 0
  foreach ($package in $group) {
    Copy-Item $package.File.FullName -Destination (Join-Path $folder "$j.json")
    Write-Host "  $($package.Name): $(if ($package.Framework) { $package.Framework } else { 'all applicable frameworks' })"
    $j++
  }
  if ($useWeights) { & (Join-Path $PSScriptRoot 'Apply-WeightedBatching.ps1') -PackageInfoFolder $folder -WeightsFile $WeightsFile -Target $Target }
  $manifest += @{ Folder = $folder; Framework = $group[0].Framework; NonBatchedNames = @($group[0].NonBatchedNames) }
  $i++
}
ConvertTo-Json -InputObject @($manifest) -Depth 10 | Set-Content $manifestFile
Write-Host "Assigned $($packages.Count) macOS-eligible direct packages to $($groups.Count) groups."
