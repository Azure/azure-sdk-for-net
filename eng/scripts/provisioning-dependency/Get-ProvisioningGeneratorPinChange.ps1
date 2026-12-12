#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $RepoRoot,
    [Parameter(Mandatory)] [string] $SourceVersion,
    [Parameter(Mandatory)] [string] $PreviousVersion,
    [switch] $ForceUpdate
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 3.0
$propsPath = 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
$descriptorPath = 'eng/azure-typespec-http-client-csharp-emitter-package.json'

function Get-CentralPin([string] $commit) {
    if ($commit -notmatch '^[0-9a-f]{40}$') { throw 'Expected a full git commit ID.' }
    $raw = & git -C $RepoRoot show "${commit}:$propsPath"
    if ($LASTEXITCODE -ne 0) { throw "Could not read the central generator pins at $commit." }
    $matches = [regex]::Matches(($raw -join "`n"), '<AzureGeneratorVersion>([^<]+)</AzureGeneratorVersion>')
    if ($matches.Count -ne 1) { throw 'Expected exactly one AzureGeneratorVersion property.' }
    $version = $matches[0].Groups[1].Value
    try { [void][System.Management.Automation.SemanticVersion]::Parse($version) }
    catch { throw 'The central AzureGeneratorVersion pin must be an exact version.' }
    return $version
}

function Get-ApprovedPin([string] $commit) {
    if ($commit -notmatch '^[0-9a-f]{40}$') { throw 'Expected a full git commit ID.' }
    $raw = & git -C $RepoRoot show "${commit}:$descriptorPath"
    if ($LASTEXITCODE -ne 0) { throw "Could not read the approved emitter descriptor at $commit." }
    $manifest = ($raw -join "`n") | ConvertFrom-Json -AsHashtable
    $version = $manifest.dependencies['@azure-typespec/http-client-csharp']
    if (-not ($version -is [string])) { throw 'The approved branded emitter pin is missing.' }
    try { [void][System.Management.Automation.SemanticVersion]::Parse($version) }
    catch { throw 'The approved branded emitter pin must be an exact version.' }
    return $version
}

$current = Get-CentralPin $SourceVersion
$previous = Get-CentralPin $PreviousVersion
$approved = Get-ApprovedPin $SourceVersion
if ([System.Management.Automation.SemanticVersion]::Parse($current) -gt [System.Management.Automation.SemanticVersion]::Parse($approved)) {
    throw "The central AzureGeneratorVersion pin '$current' exceeds the approved branded emitter pin '$approved'."
}
Write-Host "Shared Azure generator pin: $previous -> $current (approved: $approved)"
Write-Host "##vso[task.setvariable variable=emitterVersion;isOutput=true]$current"
Write-Host "##vso[task.setvariable variable=pinChanged;isOutput=true]$($ForceUpdate -or $current -cne $previous)"
