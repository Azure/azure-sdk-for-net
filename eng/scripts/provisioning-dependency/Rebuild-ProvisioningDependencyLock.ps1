#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $RepoRoot,
    [Parameter(Mandatory)] [string] $BaseCommit,
    [Parameter(Mandatory)] [string] $Version,
    [string] $UnbrandedVersion,
    [switch] $Failed
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
if ($BaseCommit -cnotmatch '^[0-9a-f]{40}$') { throw 'Invalid update base commit.' }
$lockPath = 'eng/packages/http-client-csharp-provisioning/package-lock.json'
Push-Location $RepoRoot
try {
    if ($Failed) {
        # Keep the trusted dependency pair together when the attempted pins
        # and lockfile cannot be independently validated for a failed draft.
        git restore --source=$BaseCommit --staged -- eng/packages/http-client-csharp-provisioning/package.json $lockPath
        if ($LASTEXITCODE -ne 0) { throw 'Failed to restore the base provisioning manifest and lockfile.' }
        return
    }
    try {
        [void][System.Management.Automation.SemanticVersion]::Parse($Version)
        [void][System.Management.Automation.SemanticVersion]::Parse($UnbrandedVersion)
    } catch { throw 'Invalid approved package versions.' }
    $temp = Join-Path ([System.IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
    New-Item -ItemType Directory -Path $temp | Out-Null
    try {
        # Only the validated manifest and trusted base lock/config enter this
        # directory; no generated project files or lifecycle scripts are run.
        foreach ($entry in @(
            @{ Spec = ':eng/packages/http-client-csharp-provisioning/package.json'; File = 'package.json' },
            @{ Spec = "${BaseCommit}:$lockPath"; File = 'package-lock.json' },
            @{ Spec = "${BaseCommit}:eng/packages/http-client-csharp-provisioning/.npmrc"; File = '.npmrc' }
        )) {
            $content = git show $entry.Spec
            if ($LASTEXITCODE -ne 0) { throw 'Failed to read trusted lockfile inputs.' }
            [System.IO.File]::WriteAllText((Join-Path $temp $entry.File), (($content -join "`n") + "`n"), [System.Text.UTF8Encoding]::new($false))
        }
        Push-Location $temp
        try {
            npm install --package-lock-only --ignore-scripts --no-audit --no-fund *>&1 | ForEach-Object { Write-Host (([string]$_) -replace '(?i)##vso\[', '## vso[' -replace '##\[', '## [') }
            if ($LASTEXITCODE -ne 0) { throw 'Failed to reconstruct the provisioning lockfile.' }
        } finally { Pop-Location }
        $lock = Get-Content -LiteralPath (Join-Path $temp 'package-lock.json') -Raw | ConvertFrom-Json -AsHashtable
        $root = $lock.packages[''].dependencies
        $branded = $lock.packages['node_modules/@azure-typespec/http-client-csharp']
        $unbranded = $lock.packages['node_modules/@typespec/http-client-csharp']
        if ($root['@azure-typespec/http-client-csharp'] -cne $Version -or $root['@typespec/http-client-csharp'] -cne $UnbrandedVersion -or
            $branded.version -cne $Version -or $branded.dependencies['@typespec/http-client-csharp'] -cne $UnbrandedVersion -or $unbranded.version -cne $UnbrandedVersion) {
            throw 'The reconstructed lockfile does not match the approved pins.'
        }
        # A ready PR must ship the same lockfile that regeneration used, not
        # silently substitute a different resolution after validation.
        $expectedHash = git hash-object "--path=$lockPath" -- (Join-Path $temp 'package-lock.json')
        if ($LASTEXITCODE -ne 0 -or $expectedHash -cnotmatch '^[0-9a-f]{40}$') { throw 'Failed to identify the reconstructed lockfile.' }
        $stagedHash = git rev-parse ":$lockPath"
        if ($LASTEXITCODE -ne 0 -or $expectedHash -cne $stagedHash) { throw 'The generation lockfile differs from the trusted reconstruction.' }
    } finally { Remove-Item -LiteralPath $temp -Recurse -Force -ErrorAction SilentlyContinue }
} finally { Pop-Location }
