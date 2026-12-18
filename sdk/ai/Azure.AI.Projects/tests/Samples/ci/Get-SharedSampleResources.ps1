# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.
#Requires -Version 7.2

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$commit = '83c9c9881d7f72dfd0b6b167c4d05fbb69e4abdf'
$url = $null
if (-not [uri]::TryCreate($env:FOUNDRY_SDK_TEST_RESOURCES_URL, [UriKind]::Absolute, [ref] $url) -or
    $url.Scheme -cne 'https' -or -not $url.IsDefaultPort -or $url.UserInfo -or $url.Query -or $url.Fragment -or
    $url.Host -notmatch '^(dev\.azure\.com|[a-z0-9][a-z0-9-]*\.visualstudio\.com)$' -or
    $url.AbsolutePath -notmatch '/_git/[^/]+/?$') {
    throw 'Set FOUNDRY_SDK_TEST_RESOURCES_URL to a credential-free HTTPS Azure Repos Git URL.'
}

$destination = Join-Path $PSScriptRoot 'shared'
if (Test-Path -LiteralPath $destination) {
    throw 'ci/shared already exists. Use a clean workspace or remove the previous local download before fetching.'
}

$checkout = New-Item -ItemType Directory -Path (Join-Path ([IO.Path]::GetTempPath()) "foundry-ci-$([guid]::NewGuid())")
try {
    & git --no-pager -C $checkout.FullName init --quiet
    if ($LASTEXITCODE -ne 0) { throw 'Could not initialize the temporary Git checkout.' }

    $token = & az account get-access-token --resource '499b84ac-1321-427f-aa17-267ca6975798' `
        --query accessToken --output tsv --only-show-errors
    if ($LASTEXITCODE -ne 0 -or -not $token) {
        throw 'Could not obtain an Azure DevOps access token from the authenticated Azure CLI context.'
    }

    $previousHeader = $env:FOUNDRY_CI_GIT_HEADER
    $previousPrompt = $env:GIT_TERMINAL_PROMPT
    try {
        $env:FOUNDRY_CI_GIT_HEADER = "Authorization: Bearer $token"
        $env:GIT_TERMINAL_PROMPT = '0'
        # Git uses the header for this process only. Do not follow redirects or fall back to another identity.
        $fetchOutput = & git --no-pager -C $checkout.FullName -c http.followRedirects=false -c credential.helper= -c core.askPass= `
            -c http.extraHeader= --config-env=http.extraHeader=FOUNDRY_CI_GIT_HEADER `
            fetch --no-tags --depth=1 -- $url.AbsoluteUri $commit 2>&1
        $fetchExitCode = $LASTEXITCODE
        if ($fetchExitCode -ne 0) {
            # Report only recognized diagnostics; Git output may include URLs or headers.
            $diagnostic = $fetchOutput -join "`n"
            $reason = switch -Regex ($diagnostic) {
                '\bTF401019\b' { 'Azure Repos returned TF401019: the repository does not exist or the service connection identity cannot read it.'; break }
                '\bTF401027\b' { 'Azure Repos returned TF401027: the service connection identity lacks a required Git permission.'; break }
                '\bTF400813\b' { 'Azure DevOps returned TF400813: the identity is not authorized to access the target organization or resource.'; break }
                'returned error:\s*401\b|Authentication failed|could not read Username' { 'Git authentication failed. Verify the service connection identity is recognized by the target Azure DevOps organization.'; break }
                'returned error:\s*403\b' { 'Git received HTTP 403 (Forbidden). Check repository access and agent egress policy.'; break }
                'returned error:\s*404\b|repository .+ not found' { 'Git could not find or access the repository. Check the URL and Azure Repos Read permission.'; break }
                'returned error:\s*407\b|CONNECT tunnel failed' { 'Git could not connect through the agent proxy.'; break }
                'returned error:\s*(301|302|303|307|308)\b|redirection|redirected to' { 'Git received a redirect, which this script does not follow. Check the configured URL and agent proxy.'; break }
                'could not resolve (host|proxy)' { 'DNS resolution failed for the repository host or agent proxy.'; break }
                'SSL|certificate verification|TLS' { 'Git reported a TLS or certificate error.'; break }
                'timed out|failed to connect|connection refused|network is unreachable' { 'Git could not connect to the repository from the agent.'; break }
                'not our ref|couldn.t find remote ref|unadvertised object' { 'The remote did not serve the pinned commit. Verify that it is still reachable in the configured repository.'; break }
                'returned error:\s*(?<status>[45][0-9]{2})\b' { "Git received HTTP $($Matches.status)."; break }
                default { 'Git did not return a recognized diagnostic.' }
            }
            throw "Could not fetch the pinned shared assets (Git exit code $fetchExitCode). $reason"
        }
    } finally {
        $env:FOUNDRY_CI_GIT_HEADER = $previousHeader
        $env:GIT_TERMINAL_PROMPT = $previousPrompt
        $token = $null
    }

    $actualCommit = & git --no-pager -C $checkout.FullName rev-parse --verify FETCH_HEAD
    if ($LASTEXITCODE -ne 0 -or $actualCommit -cne $commit) {
        throw 'The downloaded commit does not match the reviewed shared assets revision.'
    }
    $requiredFiles = @('SampleCiHelpers.ps1', 'Remove-SampleResources.ps1',
        'infra/resource-group.bicep', 'infra/standard-shared-identities.bicep')
    $paths = @($requiredFiles | ForEach-Object { "ci/shared/$_" })
    & git --no-pager -C $checkout.FullName checkout FETCH_HEAD -- @paths
    if ($LASTEXITCODE -ne 0) { throw 'The pinned commit does not provide the required Standard Foundry files.' }

    $shared = Join-Path $checkout.FullName 'ci/shared'
    foreach ($required in $requiredFiles) {
        if (-not (Test-Path -LiteralPath (Join-Path $shared $required) -PathType Leaf)) {
            throw "Downloaded ci/shared is missing $required."
        }
    }
    Move-Item -LiteralPath $shared -Destination $destination
    Write-Host "Fetched shared Foundry sample resources at commit $commit."
} finally {
    Remove-Item -LiteralPath $checkout.FullName -Recurse -Force
}
