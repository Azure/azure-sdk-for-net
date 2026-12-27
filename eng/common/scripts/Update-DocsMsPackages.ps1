param (
  [Parameter(Mandatory = $true)]
  [string] $DocRepoLocation,

  [Parameter(Mandatory = $false)]
  [string] $PackageSourceOverride,

  [switch] $SkipLegacyOnboarding
)

Write-Warning "eng/common/scripts/Update-DocsMsPackages.ps1 has moved to eng/common/scripts/docs/Update-DocsMsPackages.ps1. Update callers to use the new path."
$global:LASTEXITCODE = 0
& (Join-Path $PSScriptRoot docs Update-DocsMsPackages.ps1) @PSBoundParameters @args
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
