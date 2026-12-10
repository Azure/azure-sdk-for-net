Write-Warning "eng/common/scripts/Helpers/Metadata-Helpers.ps1 has moved to eng/common/scripts/docs/Metadata-Helpers.ps1. Update callers to use the new path."
. (Join-Path $PSScriptRoot .. docs Metadata-Helpers.ps1)
