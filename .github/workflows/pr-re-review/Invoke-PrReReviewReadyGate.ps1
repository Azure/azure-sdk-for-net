#Requires -Version 7.5

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'PrReReviewInput.psm1')

$missing = @('GITHUB_REPOSITORY', 'GITHUB_OUTPUT', 'PR_NUMBER', 'PR_HEAD_SHA' | Where-Object { ![Environment]::GetEnvironmentVariable($_) })
if ($missing.Count -gt 0) {
    throw "Missing $($missing -join ', ')."
}

$gate = Get-PrReReviewReadyGate -Repository $env:GITHUB_REPOSITORY -Number ([int]$env:PR_NUMBER) -HeadSha $env:PR_HEAD_SHA
Add-Content -LiteralPath $env:GITHUB_OUTPUT -Value "review=$("$($gate.Review)".ToLowerInvariant())"
if ($gate.Review) {
    Write-Host $gate.Reason
} else {
    $message = "Skipping the re-review: $($gate.Reason)"
    Write-Host "::notice::$message"
    if ($env:GITHUB_STEP_SUMMARY) {
        Add-Content -LiteralPath $env:GITHUB_STEP_SUMMARY -Value $message
    }
}
