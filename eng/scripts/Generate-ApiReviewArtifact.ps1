# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.
#Requires -Version 7.0

[CmdletBinding(SupportsShouldProcess)]
param(
    [Parameter(Mandatory)][string]$RepositoryRoot,
    [Parameter(Mandatory)][ValidatePattern('^[A-Za-z0-9][A-Za-z0-9_.-]*$')][string]$PackageName,
    [Parameter(Mandatory)][string]$OutputDirectory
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
$items = @(Get-ChildItem -LiteralPath $apiDirectory -Force)
$legacyListing = $null
$framework = $null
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
if (!$PSCmdlet.ShouldProcess($output, "Prepare $PackageName API review bundle")) {
    return
}

if (Test-Path -LiteralPath $output) {
    if (!(Test-Path -LiteralPath $output -PathType Container) -or
        (Get-ChildItem -LiteralPath $output -Force | Select-Object -First 1)) {
        throw "API review output path '$output' must be an empty directory or not exist. Use a fresh output directory."
    }
} else {
    New-Item -ItemType Directory -Path $output | Out-Null
}
foreach ($item in $items) {
    if ($item.FullName -notin $listings.Values) {
        Copy-Item -LiteralPath $item.FullName -Destination $output -Recurse -Force
    }
}
if ($legacyListing) {
    Copy-Item -LiteralPath $legacyListing -Destination (Join-Path $output 'api.cs') -Force
}

$generateDependencies = !(Test-Path -LiteralPath (Join-Path $output 'metadata.md') -PathType Leaf)
if (!$legacyListing -and !$generateDependencies -and
    (Test-Path -LiteralPath (Join-Path $output 'version.md') -PathType Leaf) -and
    (Test-Path -LiteralPath (Join-Path $output 'api.metadata.yml') -PathType Leaf)) {
    return
}

$project = Join-Path $packagePath 'src' "$PackageName.csproj"
if (!(Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "SDK project not found: $project"
}

$assetsFile = $null
Push-Location -LiteralPath $root
try {
    if (!$framework -and $generateDependencies) {
        $json = & dotnet msbuild $project -nologo '-p:Configuration=Release' '-p:SkipDevBuildNumber=true' '-getProperty:TargetFrameworks,TargetFramework'
        if ($LASTEXITCODE -ne 0) {
            throw "Could not evaluate target frameworks for '$PackageName': $($json -join "`n")"
        }
        $properties = ($json | ConvertFrom-Json -AsHashtable).Properties
        $frameworks = $properties.TargetFrameworks ? $properties.TargetFrameworks : $properties.TargetFramework
        $framework = & (Join-Path $PSScriptRoot 'Select-ApiTargetFramework.ps1') -TargetFrameworks $frameworks
    }

    $frameworkArgument = @(if ($framework) { "-p:TargetFramework=$framework" })
    $json = & dotnet msbuild $project -nologo @frameworkArgument '-p:Configuration=Release' '-p:SkipDevBuildNumber=true' '-getProperty:Version,ProjectAssetsFile'
    if ($LASTEXITCODE -ne 0) {
        throw "Could not evaluate project properties for '$PackageName': $($json -join "`n")"
    }
    $properties = ($json | ConvertFrom-Json -AsHashtable).Properties
    if ($generateDependencies) {
        & dotnet restore $project '-p:Configuration=Release' '-p:SkipDevBuildNumber=true' --verbosity quiet
        if ($LASTEXITCODE -ne 0) {
            throw "Dependency restore failed for '$PackageName' ($framework)."
        }
        $assetsFile = $properties.ProjectAssetsFile
    }
}
finally {
    Pop-Location
}

& (Join-Path $PSScriptRoot 'Write-ApiReviewMetadata.ps1') -RepositoryRoot $root -PackagePath $packagePath `
    -PackageName $PackageName -PackageVersion $properties.Version -TargetFramework $framework `
    -AssetsFile $assetsFile -OutputDirectory $output -ApiListingCopied:([bool]$legacyListing)
