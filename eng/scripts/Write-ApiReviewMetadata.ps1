[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$RepositoryRoot,
    [Parameter(Mandatory)][string]$PackagePath,
    [Parameter(Mandatory)][string]$PackageName,
    [Parameter(Mandatory)][string]$PackageVersion,
    [string]$TargetFramework,
    [string]$AssetsFile,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [switch]$ApiListingCopied
)

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'

if ($PackageVersion -notmatch '^\d+(?:\.\d+){2,3}(-[A-Za-z0-9.-]+)?(?:\+[A-Za-z0-9.-]+)?$') {
    throw "Invalid package version for '$PackageName': '$PackageVersion'."
}
$preview = $Matches.ContainsKey(1)
$displayVersion = if ($preview) { 'beta' } else { $PackageVersion }

function Get-DirectDependencies {
    $assets = Get-Content -LiteralPath $AssetsFile -Raw | ConvertFrom-Json -AsHashtable
    $assetsFramework = $TargetFramework
    if (!$assets.targets.Contains($assetsFramework)) {
        $aliases = @($assets.project.frameworks.Keys | Where-Object { $assets.project.frameworks[$_]['targetAlias'] -eq $TargetFramework })
        if ($aliases.Count -ne 1 -or !$assets.targets.Contains($aliases[0])) {
            throw "Resolved dependencies not found for '$PackageName' ($TargetFramework)."
        }
        $assetsFramework = $aliases[0]
    }
    $target = $assets.targets[$assetsFramework]
    $directPackages = $assets.project.frameworks[$assetsFramework]['dependencies']
    $directProjects = $assets.project.restore.frameworks[$assetsFramework]['projectReferences']
    $dependencies = [System.Collections.Generic.SortedSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach ($key in $target.Keys) {
        $id = $key.Split('/', 2)[0]
        if ($target[$key].type -eq 'package' -and $directPackages -and $directPackages.Contains($id)) {
            $reference = $directPackages[$id]
            if ($reference['suppressParent'] -ne 'All' -and !$reference['autoReferenced']) {
                [void]$dependencies.Add($id)
            }
        } elseif ($target[$key].type -eq 'project' -and $directProjects) {
            $projectDirectory = Split-Path -Parent $assets.project.restore.projectPath
            $referencePath = [IO.Path]::GetFullPath($assets.libraries[$key].msbuildProject, $projectDirectory)
            if ($directProjects.Contains($referencePath) -and $directProjects[$referencePath]['privateAssets'] -ne 'all') {
                [void]$dependencies.Add($id)
            }
        }
    }
    return $dependencies
}

$apiPath = Join-Path $OutputDirectory 'api.cs'
$metadataPath = Join-Path $OutputDirectory 'metadata.md'
$versionPath = Join-Path $OutputDirectory 'version.md'
$yamlPath = Join-Path $OutputDirectory 'api.metadata.yml'
$generateDependencies = !(Test-Path -LiteralPath $metadataPath -PathType Leaf)
$generateVersion = !(Test-Path -LiteralPath $versionPath -PathType Leaf)
if ($generateDependencies) {
    $dependencies = @(Get-DirectDependencies)
    $lines = if ($dependencies.Count) {
        'dependencies:'
        $dependencies | ForEach-Object { "- $_" }
    } else {
        'dependencies: []'
    }
    [IO.File]::WriteAllText($metadataPath, ($lines -join "`n") + "`n")
}
if ($generateVersion) {
    [IO.File]::WriteAllText($versionPath, "name: `"$PackageName`"`nversion: `"$displayVersion`"`n")
}
if ((Test-Path -LiteralPath $yamlPath -PathType Leaf) -and !$generateVersion -and
    ($preview -or (!$ApiListingCopied -and !$generateDependencies))) {
    return
}

if ($preview) {
    $hash = (Get-FileHash -LiteralPath $versionPath -Algorithm SHA256).Hash.ToLowerInvariant()
} else {
    $manifest = foreach ($file in $apiPath, $metadataPath, $versionPath) {
        $digest = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash.ToLowerInvariant()
        "$(Split-Path -Leaf $file): $digest"
    }
    $bytes = [Text.Encoding]::UTF8.GetBytes(($manifest -join "`n") + "`n")
    $hash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
}

$relativePath = [IO.Path]::GetRelativePath($RepositoryRoot, $PackagePath).Replace('\', '/').Replace("'", "''")
[IO.File]::WriteAllText($yamlPath, "apiHash: $hash`npackageVersion: '$PackageVersion'`npackageRelativePath: '$relativePath'`n")
