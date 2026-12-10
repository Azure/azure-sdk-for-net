# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.
#Requires -Version 7.0

[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory)][string]$RepositoryRoot,
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9][A-Za-z0-9_.-]*$')][string]$PackageName,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][ValidateSet('base', 'target')][string]$Kind
)

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'

$root = (Resolve-Path -LiteralPath $RepositoryRoot).Path
$output = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputDirectory)
$sdkRoot = Join-Path $root 'sdk'
$packages = @(Get-ChildItem -LiteralPath $sdkRoot -Directory | ForEach-Object {
    $package = Join-Path $_.FullName $PackageName
    if (Test-Path -LiteralPath (Join-Path $package 'api') -PathType Container) {
        $package
    }
})
if ($packages.Count -ne 1) {
    throw "Expected one SDK package with API listings for '$PackageName'; found $($packages.Count)."
}

$packagePath = $packages[0]
$apiDirectory = Join-Path $packagePath 'api'
if ($Kind -eq 'target') {
    $requiredFiles = 'api.cs', 'metadata.md', 'version.md', 'api.metadata.yml'
    $missing = @($requiredFiles | Where-Object { !(Test-Path -LiteralPath (Join-Path $apiDirectory $_) -PathType Leaf) })
    if ($missing.Count) {
        throw "Checked-in API review bundle for '$PackageName' is missing: $($missing -join ', '). Run Export-API.ps1 and commit the files."
    }
}

$items = @(Get-ChildItem -LiteralPath $apiDirectory -Force)
$legacyListing = $null
$listings = @{}
if (!(Test-Path -LiteralPath (Join-Path $apiDirectory 'api.cs') -PathType Leaf)) {
    $listingPattern = '^.+?\.(net(?:standard|coreapp)?\d+(?:\.\d+)?(?:-[A-Za-z0-9.]+)?)\.cs$'
    foreach ($file in $items) {
        if (!$file.PSIsContainer -and $file.Name -cmatch $listingPattern) {
            $framework = $Matches[1]
            if ($listings.ContainsKey($framework)) {
                throw "Multiple API listings found for '$PackageName' ($framework)."
            }
            $listings[$framework] = $file.FullName
        }
    }
    if (!$listings.Count) {
        throw "No checked-in API listing found for '$PackageName'."
    }
    $framework = & (Join-Path $PSScriptRoot 'Select-ApiTargetFramework.ps1') -TargetFrameworks ($listings.Keys -join ';')
    $legacyListing = $listings[$framework]
}
if (!$PSCmdlet.ShouldProcess($output, "Copy checked-in $PackageName API review bundle")) {
    return
}

New-Item -ItemType Directory -Force -Path $output | Out-Null
foreach ($item in $items) {
    if ($item.FullName -notin $listings.Values) {
        Copy-Item -LiteralPath $item.FullName -Destination $output -Recurse -Force
    }
}
if ($legacyListing) {
    Copy-Item -LiteralPath $legacyListing -Destination (Join-Path $output 'api.cs') -Force
}
