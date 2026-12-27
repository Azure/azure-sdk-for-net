Write-Warning "eng/common/scripts/Helpers/Service-Level-Readme-Automation-Helpers.ps1 has moved to eng/common/scripts/docs/Service-Level-Readme-Automation-Helpers.ps1. Update callers to use the new path."
. (Join-Path $PSScriptRoot .. docs Service-Level-Readme-Automation-Helpers.ps1)
