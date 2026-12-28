param(
  [Parameter(Mandatory = $true)]
  [array]$PackageInfoJsonLocations,

  [Parameter(Mandatory = $true)]
  [string]$DocRepoLocation,

  [Parameter(Mandatory = $false)]
  [string]$Language,

  [Parameter(Mandatory = $false)]
  [string]$RepoId,

  [Parameter(Mandatory = $false)]
  [string]$PackageSourceOverride
)

Write-Warning "eng/common/scripts/Update-DocsMsMetadata.ps1 has moved to eng/common/scripts/docs/Update-DocsMsMetadata.ps1. Update callers to use the new path."
$global:LASTEXITCODE = 0
& (Join-Path $PSScriptRoot docs Update-DocsMsMetadata.ps1) @PSBoundParameters @args
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
