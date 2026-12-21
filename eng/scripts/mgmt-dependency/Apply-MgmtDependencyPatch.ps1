#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $RepoRoot,
    [Parameter(Mandatory)] [string] $PatchPath,
    [Parameter(Mandatory)] [string] $BaseCommit,
    [Parameter(Mandatory)] [string] $Version,
    [string] $UnbrandedVersion,
    [switch] $CheckPins
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
if ($BaseCommit -cnotmatch '^[0-9a-f]{40}$') { throw 'Invalid update base commit.' }
try { [void][System.Management.Automation.SemanticVersion]::Parse($Version) } catch { throw 'Invalid approved emitter version.' }
$patch = Get-Item -LiteralPath $PatchPath -Force
if ($patch.PSIsContainer -or $patch.LinkType -or $patch.Length -gt 100MB) { throw 'Invalid update patch file.' }

Push-Location $RepoRoot
try {
    # The publisher's checkout contains trusted scripts. Change only HEAD and the
    # index; never check out or execute any file from the untrusted patch.
    # Include recent main history so an unrelated merge during generation does
    # not make the ancestry check fail merely because the checkout was shallow.
    git fetch --no-tags --depth=100 origin +refs/heads/main:refs/remotes/origin/main
    if ($LASTEXITCODE -ne 0) { throw 'Failed to fetch current main.' }
    git fetch --no-tags origin $BaseCommit
    if ($LASTEXITCODE -ne 0) { throw 'Failed to fetch update base.' }
    git merge-base --is-ancestor $BaseCommit origin/main
    if ($LASTEXITCODE -ne 0) { throw 'The update base is not an ancestor of main.' }
    foreach ($commit in @($BaseCommit, 'origin/main')) {
        $descriptor = git show "${commit}:eng/azure-typespec-http-client-csharp-emitter-package.json"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read approved descriptor.' }
        $pin = ($descriptor -join "`n" | ConvertFrom-Json -AsHashtable).dependencies['@azure-typespec/http-client-csharp']
        if ($pin -cne $Version) { throw 'The approved emitter pin changed; refusing the update.' }
    }
    git config --local core.hooksPath /dev/null
    git config --local commit.gpgsign false
    git reset --soft $BaseCommit
    if ($LASTEXITCODE -ne 0) { throw 'Failed to select update base.' }
    git read-tree $BaseCommit
    if ($LASTEXITCODE -ne 0) { throw 'Failed to reset the update index.' }
    if ($patch.Length -gt 0) {
        # Do not echo attacker-controlled patch paths or Git diagnostics into
        # the agent log, where they could be interpreted as logging commands.
        git -c core.attributesFile=/dev/null apply --cached --check -- $PatchPath 2>&1 | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'The update patch cannot be applied.' }
        git -c core.attributesFile=/dev/null apply --cached -- $PatchPath 2>&1 | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Failed to apply the update patch.' }
    }

    $rawPath = Join-Path ([System.IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
    try {
        git -c core.quotePath=false diff --cached --raw --no-renames -z "--output=$rawPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to inspect the staged update.' }
        $raw = [System.Text.UTF8Encoding]::new($false, $true).GetString([System.IO.File]::ReadAllBytes($rawPath))
        $parts = $raw.Split([char]0, [System.StringSplitOptions]::RemoveEmptyEntries)
        if ($parts.Count % 2 -ne 0) { throw 'Invalid staged update metadata.' }
        $propsChanged = $false
        $manifestChanged = $false
        for ($i = 0; $i -lt $parts.Count; $i += 2) {
            $header = $parts[$i]
            $path = $parts[$i + 1]
            if ($header -cnotmatch '^:(000000|100644) (000000|100644) [0-9a-f]+ [0-9a-f]+ [AMD]$') { throw 'Invalid update file mode or change.' }
            if ($path -cnotmatch '^[A-Za-z0-9._/-]+$' -or $path -match '(^|/)\.{1,2}(/|$)' -or $path -match '(^|/)\.git') { throw 'Invalid update path.' }
            $allowed = $path -cin @(
                'eng/centralpackagemanagement/Directory.Generation.Packages.props',
                'eng/packages/http-client-csharp-mgmt/package.json',
                'eng/packages/http-client-csharp-mgmt/package-lock.json',
                'eng/packages/http-client-csharp-mgmt/generator/Azure.Generator.Management/src/Properties/launchSettings.json'
            ) -or $path -cmatch '^eng/packages/http-client-csharp-mgmt/docs/[A-Za-z0-9._/-]+\.mdx?$' `
              -or $path -cmatch '^eng/packages/http-client-csharp-mgmt/generator/TestProjects/(Local|Spector)/[A-Za-z0-9._/-]+\.(cs|csproj|json|md|props|xml|slnx)$'
            if (-not $allowed) { throw 'Unexpected update path.' }
            if ($path -ceq 'eng/centralpackagemanagement/Directory.Generation.Packages.props') { $propsChanged = $true }
            if ($path -ceq 'eng/packages/http-client-csharp-mgmt/package.json') { $manifestChanged = $true }
        }
    } finally { Remove-Item -LiteralPath $rawPath -Force -ErrorAction SilentlyContinue }
    if ($propsChanged) {
        $propsPath = 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        $baseProps = git show "${BaseCommit}:$propsPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the base generation props.' }
        $stagedProps = git show ":$propsPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged generation props.' }
        $baseText = $baseProps -join "`n"
        $stagedText = $stagedProps -join "`n"
        $versions = [regex]::Matches($baseText, '<AzureGeneratorVersion>([^<]+)</AzureGeneratorVersion>')
        if ($versions.Count -ne 1) { throw 'Invalid base generator version.' }
        $value = $versions[0].Groups[1]
        $expected = $baseText.Substring(0, $value.Index) + $Version + $baseText.Substring($value.Index + $value.Length)
        if ($stagedText -cne $baseText -and $stagedText -cne $expected) { throw 'Unexpected changes to generation props.' }
    }
    if ($manifestChanged) {
        $manifestPath = 'eng/packages/http-client-csharp-mgmt/package.json'
        $baseManifest = git show "${BaseCommit}:$manifestPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the base management manifest.' }
        $stagedManifest = git show ":$manifestPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged management manifest.' }
        $baseData = $baseManifest -join "`n" | ConvertFrom-Json -AsHashtable
        $stagedData = $stagedManifest -join "`n" | ConvertFrom-Json -AsHashtable
        foreach ($name in @('@azure-typespec/http-client-csharp', '@typespec/http-client-csharp')) {
            if (-not $baseData.dependencies.ContainsKey($name) -or -not $stagedData.dependencies.ContainsKey($name)) { throw 'Unexpected changes to management manifest.' }
            $stagedData.dependencies[$name] = $baseData.dependencies[$name]
        }
        if (($baseData | ConvertTo-Json -Depth 100 -Compress) -cne ($stagedData | ConvertTo-Json -Depth 100 -Compress)) { throw 'Unexpected changes to management manifest.' }
    }
    if ($CheckPins) {
        $manifest = git show ':eng/packages/http-client-csharp-mgmt/package.json'
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged management manifest.' }
        $pin = ($manifest -join "`n" | ConvertFrom-Json -AsHashtable).dependencies['@azure-typespec/http-client-csharp']
        $props = git show ':eng/centralpackagemanagement/Directory.Generation.Packages.props'
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged generator version.' }
        $matches = [regex]::Matches(($props -join "`n"), '<AzureGeneratorVersion>([^<]+)</AzureGeneratorVersion>')
        if ($pin -cne $Version -or $matches.Count -ne 1 -or $matches[0].Groups[1].Value -cne $Version) { throw 'The staged generator versions do not match the approved pin.' }
        try { [void][System.Management.Automation.SemanticVersion]::Parse($UnbrandedVersion) } catch { throw 'Invalid approved unbranded version.' }
        $manifestData = $manifest -join "`n" | ConvertFrom-Json -AsHashtable
        if ($manifestData.dependencies['@typespec/http-client-csharp'] -cne $UnbrandedVersion) { throw 'The staged unbranded pin does not match approved metadata.' }
        $lockRaw = git show ':eng/packages/http-client-csharp-mgmt/package-lock.json'
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged management lockfile.' }
        $lock = $lockRaw -join "`n" | ConvertFrom-Json -AsHashtable
        $root = $lock.packages[''].dependencies
        $branded = $lock.packages['node_modules/@azure-typespec/http-client-csharp']
        $unbranded = $lock.packages['node_modules/@typespec/http-client-csharp']
        if ($root['@azure-typespec/http-client-csharp'] -cne $Version -or $root['@typespec/http-client-csharp'] -cne $UnbrandedVersion -or
            $branded.version -cne $Version -or $branded.dependencies['@typespec/http-client-csharp'] -cne $UnbrandedVersion -or $unbranded.version -cne $UnbrandedVersion) {
            throw 'The staged lockfile does not match approved branded and unbranded pins.'
        }
    }
} finally { Pop-Location }
