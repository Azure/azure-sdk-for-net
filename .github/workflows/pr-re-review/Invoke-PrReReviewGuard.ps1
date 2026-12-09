#Requires -Version 7.5

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1')

if (!$env:AGENT_OUTPUT) {
    throw 'Missing AGENT_OUTPUT.'
}
foreach ($name in 'GITHUB_REPOSITORY', 'PR_NUMBER', 'PR_HEAD_SHA', 'PR_UPDATED_AT', 'GH_TOKEN') {
    if (![Environment]::GetEnvironmentVariable($name)) {
        throw "Missing $name."
    }
}
$output = ConvertFrom-PrReReviewJson ([IO.File]::ReadAllText($env:AGENT_OUTPUT))
$graphQLUrl = if ($env:GITHUB_GRAPHQL_URL) { $env:GITHUB_GRAPHQL_URL } else { 'https://api.github.com/graphql' }
$expected = Get-PrReReviewTotals -Repository $env:GITHUB_REPOSITORY -Number $env:PR_NUMBER -AnalyzedHeadSha $env:PR_HEAD_SHA -Since $env:PR_UPDATED_AT -Token $env:GH_TOKEN -GraphQLUrl $graphQLUrl
if (!$env:REVIEW_INPUT_MARKERS -or !(Test-Path -LiteralPath $env:REVIEW_INPUT_MARKERS)) { throw 'Missing trusted export markers.' }
$markers = ConvertFrom-PrReReviewJson ([IO.File]::ReadAllText($env:REVIEW_INPUT_MARKERS))
if ($markers.headSha -cne $env:PR_HEAD_SHA -or $markers.files -isnot [array]) { throw 'Invalid export markers.' }
if ($markers.scopeBaseline) {
    if (!$env:PR_BASE_SHA) { throw 'Missing PR base for scoped review.' }
    Import-Module (Join-Path $PSScriptRoot 'PrReReviewInput.psm1')
    Assert-PrReReviewBaseTip -Repository $env:GITHUB_REPOSITORY -BaseRef $env:PR_BASE_REF -ExpectedTip $markers.scopeBaseTip
    $scope = Get-PrReReviewScopedInput -Repository $env:GITHUB_REPOSITORY -Number ([int]$env:PR_NUMBER) -HeadSha $env:PR_HEAD_SHA -BaseSha $env:PR_BASE_SHA -Baseline $markers.scopeBaseline
    $paths = @($scope.Files | ForEach-Object { $_.filename } | Sort-Object -CaseSensitive)
    $exportedPaths = @($markers.files | ForEach-Object { $_.path } | Sort-Object -CaseSensitive)
    if ($paths.Count -ne $exportedPaths.Count -or ($paths.Count -gt 0 -and (Compare-Object $paths $exportedPaths -CaseSensitive))) { throw 'The exported scope does not match the baseline comparison.' }
    Assert-PrReReviewBaseTip -Repository $env:GITHUB_REPOSITORY -BaseRef $env:PR_BASE_REF -ExpectedTip $markers.scopeBaseTip
    $expected.ChangedFiles = $paths.Count
}
Write-Host (Assert-PrReReviewOutput -AgentOutput $output -Expected $expected)
# With no owners file, for example from an exporter that predates it, a second re-raise needs no mentions.
$sdkOwners = @(if ($env:REVIEW_SDK_OWNERS -and [IO.File]::Exists($env:REVIEW_SDK_OWNERS)) { ConvertFrom-Json ([IO.File]::ReadAllText($env:REVIEW_SDK_OWNERS)) })
Write-Host (Assert-PrReReviewReRaises -AgentOutput $output -ThreadComments $expected.ThreadComments -Repository $env:GITHUB_REPOSITORY -Number $env:PR_NUMBER -SdkOwners $sdkOwners)
