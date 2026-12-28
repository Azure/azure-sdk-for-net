param(
  [Parameter(Mandatory = $true)]
  [string] $DocRepoLocation,

  [Parameter(Mandatory = $false)]
  [string]$ReadmeFolderRoot = "docs-ref-services",

  [Parameter(Mandatory = $false)]
  [array]$Monikers = @('latest', 'preview', 'legacy')
)

Write-Warning "eng/common/scripts/Service-Level-Readme-Automation.ps1 has moved to eng/common/scripts/docs/Service-Level-Readme-Automation.ps1. Update callers to use the new path."
$global:LASTEXITCODE = 0
& (Join-Path $PSScriptRoot docs Service-Level-Readme-Automation.ps1) @PSBoundParameters @args
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
