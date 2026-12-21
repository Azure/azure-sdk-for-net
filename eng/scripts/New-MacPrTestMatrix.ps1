<#
.SYNOPSIS
Generates the macOS PR matrix from package groups with stable framework assignments.
.DESCRIPTION
Uses the common PR matrix generator for each group, then filters scoped jobs by the
assigned framework after matrix replacements. Unscoped jobs and jobs without a framework
are preserved. The manifest is outside PackageInfo so it is never read as package metadata.
#>
[CmdletBinding()]
param (
  [Parameter(Mandatory = $true)][string]$ManifestFile,
  [Parameter(Mandatory = $true)][string]$PRMatrixFile,
  [Parameter()][array]$Filters = @(),
  [Parameter()][array]$Replace = @(),
  [Parameter()][string]$DisplayNameFilter = '.*',
  [Parameter()][int]$PackagesPerPRJob = 10,
  [Parameter()][switch]$CI = ($null -ne $env:SYSTEM_TEAMPROJECTID)
)
Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'
if ($PackagesPerPRJob -le 0) { throw 'PackagesPerPRJob must be greater than zero.' }
$manifest = @(Get-Content $ManifestFile -Raw | ConvertFrom-Json -AsHashtable)
$generator = Join-Path $PSScriptRoot '..' 'common' 'scripts' 'job-matrix' 'Create-PrJobMatrix.ps1'
$result = [ordered]@{}
$unscoped = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
$groupIndex = 0
foreach ($group in $manifest) {
  $seenPackages = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
  $matrix = & $generator -PackagePropertiesFolder $group.Folder -PRMatrixFile $PRMatrixFile `
    -PRMatrixSetting ProjectNames -PRMatrixKey ArtifactName -DisplayNameFilter $DisplayNameFilter `
    -Filters $Filters -Replace $Replace -PackagesPerPRJob $PackagesPerPRJob -CI:$false | ConvertFrom-Json -AsHashtable
  foreach ($name in $matrix.Keys) {
    $parameters = $matrix[$name]
    $projectKey = @($parameters.Keys | Where-Object { $_ -ieq 'ProjectNames' } | Select-Object -First 1)
    $frameworkKey = @($parameters.Keys | Where-Object { $_ -ieq 'TestTargetFramework' } | Select-Object -First 1)
    # Non-batched matrix entries may explicitly contain ProjectNames; preserve their
    # provenance rather than treating that parameter alone as evidence of batching.
    $nonBatched = $name -in @($group.NonBatchedNames)
    $scoped = $projectKey.Count -gt 0 -and -not $nonBatched
    if ($scoped -and $group.Framework -and $frameworkKey.Count -gt 0 -and
        $parameters[$frameworkKey[0]] -and $parameters[$frameworkKey[0]] -ne $group.Framework) { continue }
    if ($scoped -and $group.Framework -and $frameworkKey.Count -gt 0 -and $parameters[$frameworkKey[0]] -eq $group.Framework) {
      foreach ($packageName in ($parameters[$projectKey[0]] -split ',')) { [void]$seenPackages.Add($packageName) }
    }
    if (-not $scoped) {
      $identity = "$name`n$(ConvertTo-Json -InputObject $parameters -Depth 100 -Compress)"
      if (-not $unscoped.Add($identity)) { continue }
    }
    $suffix = "_macg$groupIndex"
    $prefix = [string]$name
    if ($prefix.Length + $suffix.Length -gt 100) {
      $hash = [Convert]::ToHexString([System.Security.Cryptography.SHA256]::HashData([System.Text.Encoding]::UTF8.GetBytes($prefix))).Substring(0, 16)
      $suffix = "_h${hash}${suffix}"
      $prefix = $prefix.Substring(0, 100 - $suffix.Length)
    }
    $jobName = "$prefix$suffix"
    if ($result.Contains($jobName)) { throw "Duplicate macOS matrix job name: $jobName" }
    $result.Add($jobName, $parameters)
  }
  if ($group.Framework) {
    foreach ($file in (Get-ChildItem $group.Folder -Filter '*.json' -File -Recurse)) {
      $packageInfo = Get-Content $file.FullName -Raw | ConvertFrom-Json
      foreach ($packageName in ($packageInfo.ArtifactName -split ',')) {
        if (-not $seenPackages.Contains($packageName)) {
          throw "No macOS job survived for package $packageName on assigned framework $($group.Framework)."
        }
      }
    }
  }
  $groupIndex++
}
$pretty = ConvertTo-Json -InputObject $result -Depth 100
Write-Output $pretty
if ($CI) {
  $compressed = ConvertTo-Json -InputObject $result -Depth 100 -Compress
  Write-Output "##vso[task.setVariable variable=matrix;isOutput=true]$compressed"
}
