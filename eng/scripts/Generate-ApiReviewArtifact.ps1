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
$listingPattern = '^{0}\.(net(?:(standard))?(\d+\.\d+))\.cs$' -f [regex]::Escape($PackageName)
$listings = @(Get-ChildItem -LiteralPath (Join-Path $packagePath 'api') -File | ForEach-Object {
    if ($_.Name -cmatch $listingPattern) {
        [pscustomobject]@{
            Path = $_.FullName
            Framework = $Matches[1]
            Modern = -not $Matches[2]
            Version = [version]$Matches[3]
        }
    }
})
if (!$listings.Count) {
    throw "No modern .NET or .NET Standard API listing found for '$PackageName'."
}
$listing = $listings | Sort-Object -Property Modern, Version -Descending | Select-Object -First 1
$framework = $listing.Framework
$project = Join-Path $packagePath 'src' "$PackageName.csproj"
if (!(Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "SDK project not found: $project"
}

if (!$PSCmdlet.ShouldProcess($output, "Generate $PackageName API review bundle for $framework")) {
    return
}

Push-Location -LiteralPath $root
try {
    $propertiesJson = & dotnet msbuild $project -nologo "-p:TargetFramework=$framework" '-p:SkipDevBuildNumber=true' '-getProperty:ProjectAssetsFile,Version'
    if ($LASTEXITCODE -ne 0) {
        throw "Could not evaluate project properties for '$PackageName' ($framework)."
    }
    $properties = ($propertiesJson | ConvertFrom-Json -AsHashtable).Properties
    $version = $properties.Version
    if ($version -notmatch '^\d+(?:\.\d+){2,3}(?:-[A-Za-z0-9.-]+)?(?:\+[A-Za-z0-9.-]+)?$') {
        throw "Could not determine package version for '$PackageName': '$version'."
    }

    & dotnet restore $project --verbosity quiet
    if ($LASTEXITCODE -ne 0) {
        throw "Dependency restore failed for '$PackageName' ($framework)."
    }
    $assets = Get-Content -LiteralPath $properties.ProjectAssetsFile -Raw | ConvertFrom-Json -AsHashtable
    $target = $assets.targets[$framework]
    if ($null -eq $target) {
        throw "Resolved dependencies not found for '$PackageName' ($framework)."
    }
}
finally {
    Pop-Location
}

# Keep the dependency scope aligned with the C# APIView parser's allowlist.
$dependencyNames = 'Azure.Core', 'System.ClientModel', 'System.Memory.Data'
$dependencies = @(foreach ($name in $dependencyNames) {
    foreach ($key in $target.Keys) {
        $id, $resolvedVersion = $key.Split('/', 2)
        if ($id -eq $name -and $target[$key].type -eq 'package') {
            "- $name-$resolvedVersion"
        }
    }
})

New-Item -ItemType Directory -Force -Path $output | Out-Null
# The shared pipeline requires api.md to exist for this native C# prototype.
[IO.File]::WriteAllText((Join-Path $output 'api.md'), '')
$apiPath = Join-Path $output 'api.cs'
$dependenciesPath = Join-Path $output 'api.dependencies.md'
Copy-Item -LiteralPath $listing.Path -Destination $apiPath -Force
[IO.File]::WriteAllText($dependenciesPath, ((@('Dependencies:', '') + $dependencies) -join "`n") + "`n")

# Hash a fixed-order manifest so the two file boundaries and their names are unambiguous.
$manifest = foreach ($file in $apiPath, $dependenciesPath) {
    $fileHash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash.ToLowerInvariant()
    "$(Split-Path -Leaf $file): $fileHash"
}
$manifestBytes = [Text.Encoding]::UTF8.GetBytes(($manifest -join "`n") + "`n")
$stream = [IO.MemoryStream]::new($manifestBytes)
try {
    $hash = (Get-FileHash -InputStream $stream -Algorithm SHA256).Hash.ToLowerInvariant()
}
finally {
    $stream.Dispose()
}

$relativePath = [IO.Path]::GetRelativePath($root, $packagePath).Replace('\', '/').Replace("'", "''")
[IO.File]::WriteAllText((Join-Path $output 'api.metadata.yml'), @"
apiHash: $hash
packageVersion: '$version'
packageRelativePath: '$relativePath'
"@ + "`n")
Write-Information "Generated C# API review bundle for $PackageName $version ($framework)." -InformationAction Continue
