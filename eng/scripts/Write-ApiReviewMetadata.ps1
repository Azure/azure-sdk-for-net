[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$RepositoryRoot,
    [Parameter(Mandatory)][string]$PackagePath,
    [Parameter(Mandatory)][string]$PackageName,
    [Parameter(Mandatory)][string]$PackageVersion,
    [Parameter(Mandatory)][string]$TargetFramework,
    [Parameter(Mandatory)][string]$AssetsFile,
    [Parameter(Mandatory)][string]$OutputDirectory
)

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'

if ($PackageVersion -notmatch '^\d+(?:\.\d+){2,3}(-[A-Za-z0-9.-]+)?(?:\+[A-Za-z0-9.-]+)?$') {
    throw "Invalid package version for '$PackageName': '$PackageVersion'."
}
$preview = $Matches.ContainsKey(1)
$displayVersion = if ($preview) { 'beta' } else { $PackageVersion }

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
$dependencies = [System.Collections.Generic.SortedDictionary[string, string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($key in $target.Keys) {
    $id, $resolvedVersion = $key.Split('/', 2)
    if ($target[$key].type -eq 'package' -and $directPackages -and $directPackages.Contains($id)) {
        $reference = $directPackages[$id]
        if ($reference['suppressParent'] -ne 'All' -and !$reference['autoReferenced']) {
            $dependencies.Add($id, $resolvedVersion)
        }
    } elseif ($target[$key].type -eq 'project' -and $directProjects) {
        $projectDirectory = Split-Path -Parent $assets.project.restore.projectPath
        $referencePath = [IO.Path]::GetFullPath($assets.libraries[$key].msbuildProject, $projectDirectory)
        if ($directProjects.Contains($referencePath)) {
            $dependencies.Add($id, $resolvedVersion)
        }
    }
}

$apiPath = Join-Path $OutputDirectory 'api.cs'
$api = [IO.File]::ReadAllText($apiPath).Replace("`r`n", "`n").Replace("`r", "`n")
$api = ($api -split "`n" | Where-Object { $_ -notmatch '\[Microsoft\.Cci\.DummyTypeReference\]' }) -join "`n"
[IO.File]::WriteAllText($apiPath, $api)

$dependencyLines = foreach ($dependency in $dependencies.GetEnumerator()) {
    '- {0}: "{1}"' -f $dependency.Key, $dependency.Value
}
$metadataPath = Join-Path $OutputDirectory 'metadata.md'
$versionPath = Join-Path $OutputDirectory 'version.md'
$heading = if ($dependencies.Count) { 'dependencies:' } else { 'dependencies: []' }
[IO.File]::WriteAllText($metadataPath, ((@($heading) + @($dependencyLines | Where-Object { $_ })) -join "`n") + "`n")
[IO.File]::WriteAllText($versionPath, "name: `"$PackageName`"`nversion: `"$displayVersion`"`n")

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
[IO.File]::WriteAllText((Join-Path $OutputDirectory 'api.metadata.yml'), @"
apiHash: $hash
packageVersion: '$PackageVersion'
packageRelativePath: '$relativePath'
"@ + "`n")
