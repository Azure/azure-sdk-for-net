[CmdletBinding()]
param (
  $DocLocation,
  $BlobAccountName = "https://azuresdkdocs.blob.core.windows.net",
  $ExitOnError=1,
  $UploadLatest=1,
  $PublicArtifactLocation = "",
  $RepoReplaceRegex = ""
)

Write-Warning "eng/common/scripts/copy-docs-to-blobstorage.ps1 has moved to eng/common/docgeneration/copy-docs-to-blobstorage.ps1. Update callers to use the new path."
$global:LASTEXITCODE = 0
& (Join-Path $PSScriptRoot .. docgeneration copy-docs-to-blobstorage.ps1) @PSBoundParameters @args
if ($LASTEXITCODE -ne 0) {
  exit $LASTEXITCODE
}
