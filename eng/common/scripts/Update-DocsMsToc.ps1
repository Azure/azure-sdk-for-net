param(
  [Parameter(Mandatory = $true)]
  [string] $DocRepoLocation,

  [Parameter(Mandatory = $true)]
  [string] $OutputLocation,

  [Parameter(Mandatory = $false)]
  [string] $ReadmeFolderRoot = 'docs-ref-services',

  [Parameter(Mandatory = $false)]
  [string] $PackageSourceOverride
)

Write-Warning "eng/common/scripts/Update-DocsMsToc.ps1 has moved to eng/common/scripts/docs/Update-DocsMsToc.ps1. Update callers to use the new path."
$global:LASTEXITCODE = 0
& (Join-Path $PSScriptRoot docs Update-DocsMsToc.ps1) @PSBoundParameters @args
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
