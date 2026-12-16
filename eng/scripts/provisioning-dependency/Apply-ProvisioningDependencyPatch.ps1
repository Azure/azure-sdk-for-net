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
try { $targetVersion = [System.Management.Automation.SemanticVersion]::Parse($Version) } catch { throw 'Invalid approved emitter version.' }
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
        $props = git show "${commit}:eng/centralpackagemanagement/Directory.Generation.Packages.props"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read shared generation props.' }
        $propsMatches = [regex]::Matches(($props -join "`n"), '<AzureGeneratorVersion>([^<]+)</AzureGeneratorVersion>')
        if ($propsMatches.Count -ne 1 -or $propsMatches[0].Groups[1].Value -cne $Version) {
            throw 'The shared AzureGeneratorVersion pin changed; refusing the update.'
        }
        $descriptor = git show "${commit}:eng/azure-typespec-http-client-csharp-emitter-package.json"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read approved descriptor.' }
        $approved = ($descriptor -join "`n" | ConvertFrom-Json -AsHashtable).dependencies['@azure-typespec/http-client-csharp']
        try { $approvedVersion = [System.Management.Automation.SemanticVersion]::Parse($approved) } catch { throw 'Invalid approved emitter pin.' }
        if ($targetVersion -gt $approvedVersion) { throw 'The shared AzureGeneratorVersion pin exceeds the approved emitter pin; refusing the update.' }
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
        $manifestChanged = $false
        for ($i = 0; $i -lt $parts.Count; $i += 2) {
            $header = $parts[$i]
            $path = $parts[$i + 1]
            if ($header -cnotmatch '^:(000000|100644) (000000|100644) [0-9a-f]+ [0-9a-f]+ [AMD]$') { throw 'Invalid update file mode or change.' }
            if ($path -cnotmatch '^[A-Za-z0-9._/-]+$' -or $path -match '(^|/)\.{1,2}(/|$)' -or $path -match '(^|/)\.git') { throw 'Invalid update path.' }
            $allowed = $path -cin @(
                'eng/packages/http-client-csharp-provisioning/package.json',
                'eng/packages/http-client-csharp-provisioning/package-lock.json',
                'eng/packages/http-client-csharp-provisioning/generator/Azure.Generator.Provisioning/src/Properties/launchSettings.json'
            ) -or $path -cmatch '^eng/packages/http-client-csharp-provisioning/generator/TestProjects/Local/[A-Za-z0-9._/-]+\.(cs|csproj|json|md|props|xml|slnx)$'
            if (-not $allowed) { throw 'Unexpected update path.' }
            if ($path -ceq 'eng/packages/http-client-csharp-provisioning/package.json') { $manifestChanged = $true }
        }
    } finally { Remove-Item -LiteralPath $rawPath -Force -ErrorAction SilentlyContinue }
    if ($manifestChanged) {
        $manifestPath = 'eng/packages/http-client-csharp-provisioning/package.json'
        $baseManifest = git show "${BaseCommit}:$manifestPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the base provisioning manifest.' }
        $stagedManifest = git show ":$manifestPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged provisioning manifest.' }
        $baseData = $baseManifest -join "`n" | ConvertFrom-Json -AsHashtable
        $stagedData = $stagedManifest -join "`n" | ConvertFrom-Json -AsHashtable
        foreach ($name in @('@azure-typespec/http-client-csharp', '@typespec/http-client-csharp')) {
            if (-not $baseData.dependencies.ContainsKey($name) -or -not $stagedData.dependencies.ContainsKey($name)) { throw 'Unexpected changes to provisioning manifest.' }
            $stagedData.dependencies[$name] = $baseData.dependencies[$name]
        }
        if (($baseData | ConvertTo-Json -Depth 100 -Compress) -cne ($stagedData | ConvertTo-Json -Depth 100 -Compress)) { throw 'Unexpected changes to provisioning manifest.' }
    }
    if ($CheckPins) {
        $manifest = git show ':eng/packages/http-client-csharp-provisioning/package.json'
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged provisioning manifest.' }
        $manifestData = $manifest -join "`n" | ConvertFrom-Json -AsHashtable
        if ($manifestData.dependencies['@azure-typespec/http-client-csharp'] -cne $Version) {
            throw 'The staged generator versions do not match the approved pin.'
        }
        try { [void][System.Management.Automation.SemanticVersion]::Parse($UnbrandedVersion) } catch { throw 'Invalid approved unbranded version.' }
        if ($manifestData.dependencies['@typespec/http-client-csharp'] -cne $UnbrandedVersion) {
            throw 'The staged unbranded pin does not match approved metadata.'
        }
        $lockRaw = git show ':eng/packages/http-client-csharp-provisioning/package-lock.json'
        if ($LASTEXITCODE -ne 0) { throw 'Failed to read the staged provisioning lockfile.' }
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
