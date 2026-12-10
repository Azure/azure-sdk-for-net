param(
  [Parameter(Mandatory = $true)]
  [string] $DocRepoLocation
)

Write-Warning "eng/common/scripts/Update-DocsMsPackageMonikers.ps1 has moved to eng/common/scripts/docs/Update-DocsMsPackageMonikers.ps1. Update callers to use the new path."
$global:LASTEXITCODE = 0
& (Join-Path $PSScriptRoot docs Update-DocsMsPackageMonikers.ps1) @PSBoundParameters @args
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
