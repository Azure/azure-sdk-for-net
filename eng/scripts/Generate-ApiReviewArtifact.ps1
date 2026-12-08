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
$PSNativeCommandUseErrorActionPreference = $false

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
$requiredFiles = 'api.cs', 'metadata.md', 'version.md', 'api.metadata.yml'
$missing = @($requiredFiles | Where-Object { !(Test-Path -LiteralPath (Join-Path $apiDirectory $_) -PathType Leaf) })
if (!$missing.Count) {
    if ($PSCmdlet.ShouldProcess($output, "Copy checked-in $PackageName API review bundle")) {
        New-Item -ItemType Directory -Force -Path $output | Out-Null
        foreach ($item in (Get-ChildItem -LiteralPath $apiDirectory -Force)) {
            Copy-Item -LiteralPath $item.FullName -Destination $output -Recurse -Force
        }
    }
    return
}
if ($Kind -eq 'target') {
    throw "Checked-in API review bundle for '$PackageName' is missing: $($missing -join ', '). Run Export-API.ps1 and commit the files."
}

$listingPattern = '^.+?\.(net(?:standard|coreapp)?\d+(?:\.\d+)?(?:-[A-Za-z0-9.]+)?)\.cs$'
$listings = @{}
foreach ($file in (Get-ChildItem -LiteralPath $apiDirectory -File)) {
    if ($file.Name -cmatch $listingPattern) {
        $framework = $Matches[1]
        if ($listings.ContainsKey($framework)) {
            throw "Multiple API listings found for '$PackageName' ($framework)."
        }
        $listings[$framework] = $file.FullName
    }
}
$canonicalListing = Join-Path $apiDirectory 'api.cs'
if (!$listings.Count -and !(Test-Path -LiteralPath $canonicalListing -PathType Leaf)) {
    throw "No checked-in API listing found for '$PackageName'."
}
$project = Join-Path $packagePath 'src' "$PackageName.csproj"
if (!(Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "SDK project not found: $project"
}

if (!$PSCmdlet.ShouldProcess($output, "Prepare legacy $PackageName baseline API review bundle")) {
    return
}

Push-Location -LiteralPath $root
try {
    if ($listings.Count) {
        $frameworks = $listings.Keys -join ';'
    } else {
        $frameworksJson = & dotnet msbuild $project -nologo '-getProperty:TargetFrameworks,TargetFramework'
        if ($LASTEXITCODE -ne 0) {
            throw "Could not evaluate target frameworks for '$PackageName'."
        }
        $frameworkProperties = ($frameworksJson | ConvertFrom-Json -AsHashtable).Properties
        $frameworks = $frameworkProperties.TargetFrameworks ? $frameworkProperties.TargetFrameworks : $frameworkProperties.TargetFramework
    }
    $framework = & (Join-Path $PSScriptRoot 'Select-ApiTargetFramework.ps1') -TargetFrameworks $frameworks
    $propertiesJson = & dotnet msbuild $project -nologo "-p:TargetFramework=$framework" '-p:SkipDevBuildNumber=true' '-getProperty:ProjectAssetsFile,Version'
    if ($LASTEXITCODE -ne 0) {
        throw "Could not evaluate project properties for '$PackageName' ($framework)."
    }
    $properties = ($propertiesJson | ConvertFrom-Json -AsHashtable).Properties
    & dotnet restore $project '-p:SkipDevBuildNumber=true' --verbosity quiet
    if ($LASTEXITCODE -ne 0) {
        throw "Dependency restore failed for '$PackageName' ($framework)."
    }
}
finally {
    Pop-Location
}

New-Item -ItemType Directory -Force -Path $output | Out-Null
$listing = if (Test-Path -LiteralPath $canonicalListing -PathType Leaf) { $canonicalListing } else { $listings[$framework] }
Copy-Item -LiteralPath $listing -Destination (Join-Path $output 'api.cs') -Force
& (Join-Path $PSScriptRoot 'Write-ApiReviewMetadata.ps1') -RepositoryRoot $root -PackagePath $packagePath `
    -PackageName $PackageName -PackageVersion $properties.Version -TargetFramework $framework `
    -AssetsFile $properties.ProjectAssetsFile -OutputDirectory $output
