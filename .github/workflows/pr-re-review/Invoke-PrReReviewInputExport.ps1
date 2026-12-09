#Requires -Version 7.5

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

[CmdletBinding()]
param(
    # The size gate measures only the read set, which includes neither the dependency report nor the .NET SDK owners.
    [switch]$ReadSetOnly
)

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'PrReReviewInput.psm1')

# workflow_dispatch only replays an earlier re-review; see README.md.
$replay = $env:GITHUB_EVENT_NAME -ceq 'workflow_dispatch'
$required = if ($replay) {
    'GITHUB_REPOSITORY', 'REPLAY_PULL_REQUEST', 'REPLAY_HEAD_SHA', 'REPLAY_BASE_SHA', 'REPLAY_HISTORY_CUTOFF', 'REVIEW_INPUT_DIR', 'REVIEW_INPUT_MARKERS'
} else {
    'GITHUB_REPOSITORY', 'PR_NUMBER', 'PR_HEAD_SHA', 'PR_BASE_SHA', 'REVIEW_INPUT_DIR', 'REVIEW_INPUT_MARKERS'
}
$missing = @($required | Where-Object { ![Environment]::GetEnvironmentVariable($_) })
if ($missing.Count -gt 0) {
    throw "Missing $($missing -join ', ')."
}

$scopeBaseline = ''
if ($replay) {
    $invalid = [System.Collections.Generic.List[string]]::new()
    if ($env:REPLAY_PULL_REQUEST -cnotmatch '^[1-9][0-9]{0,9}$') {
        $invalid.Add("REPLAY_PULL_REQUEST '$env:REPLAY_PULL_REQUEST' is not a pull request number.")
    }
    foreach ($name in 'REPLAY_HEAD_SHA', 'REPLAY_BASE_SHA') {
        if ([Environment]::GetEnvironmentVariable($name) -cnotmatch '^[0-9a-f]{40}$') {
            $invalid.Add("$name must be a full 40-character commit SHA.")
        }
    }
    try {
        $cutoff = ConvertTo-PrReReviewReplayCutoff $env:REPLAY_HISTORY_CUTOFF
    } catch {
        $invalid.Add($_.Exception.Message)
    }
    if ($invalid.Count -gt 0) {
        throw ($invalid -join ' ')
    }
    $pullRequest = Get-PrReReviewReplayInput -Repository $env:GITHUB_REPOSITORY -HeadSha $env:REPLAY_HEAD_SHA -BaseSha $env:REPLAY_BASE_SHA
} else {
    if ($env:REVIEW_BASELINE) {
        try {
            Assert-PrReReviewBaseTip -Repository $env:GITHUB_REPOSITORY -BaseRef $env:PR_BASE_REF -ExpectedTip $env:REVIEW_BASELINE_TIP
            $pullRequest = Get-PrReReviewScopedInput -Repository $env:GITHUB_REPOSITORY -Number ([int]$env:PR_NUMBER) -HeadSha $env:PR_HEAD_SHA -BaseSha $env:PR_BASE_SHA -Baseline $env:REVIEW_BASELINE
            Assert-PrReReviewBaseTip -Repository $env:GITHUB_REPOSITORY -BaseRef $env:PR_BASE_REF -ExpectedTip $env:REVIEW_BASELINE_TIP
            $scopeBaseline = $env:REVIEW_BASELINE
        } catch {
            Write-Warning "Could not export the verified README scope; exporting the full PR instead: $_"
        }
    }
    if (!$scopeBaseline) {
        $pullRequest = Get-PrReReviewPullRequestInput -Repository $env:GITHUB_REPOSITORY -Number ([int]$env:PR_NUMBER) -ExpectedHeadSha $env:PR_HEAD_SHA -ExpectedBaseSha $env:PR_BASE_SHA
    }
}
$recoveredPatches = Export-PrReReviewInput -Files $pullRequest.Files -Repository $env:GITHUB_REPOSITORY -HeadSha $pullRequest.HeadSha -MergeBaseSha "$($pullRequest.MergeBaseSha)" -ScopeBaseline $scopeBaseline -ScopeBaseTip $(if ($scopeBaseline) { $env:REVIEW_BASELINE_TIP } else { '' }) -InputDirectory $env:REVIEW_INPUT_DIR -MarkersPath $env:REVIEW_INPUT_MARKERS
Write-Host "Exported $($pullRequest.Files.Count) changed files at $($pullRequest.HeadSha) to $env:REVIEW_INPUT_DIR."

$owners = @()
if (!$ReadSetOnly) {
    $baseSha = if ($replay) { $env:REPLAY_BASE_SHA } else { $env:PR_BASE_SHA }
    try {
        $reported = Export-PrReReviewDependencyReport -Files $pullRequest.Files -RecoveredPatches $recoveredPatches -Repository $env:GITHUB_REPOSITORY -HeadSha $pullRequest.HeadSha -BaseSha $baseSha -InputDirectory $env:REVIEW_INPUT_DIR
        if ($reported) { Write-Host "Reported $reported changed package pins in dependency-report.md." }
    } catch {
        # The report is supporting evidence, so a review without it is still worth running.
        Write-Host "::warning::Could not write the dependency report: $($_.Exception.Message)"
    }
    $number = if ($replay) { [int]$env:REPLAY_PULL_REQUEST } else { [int]$env:PR_NUMBER }
    # Unlike the report and owners, the review is incomplete without the conversation, so a failure stops it before the agent starts.
    $conversationCutoff = if ($replay) { @{ Cutoff = $cutoff } } else { @{} }
    $conversation = Export-PrReReviewConversation -Repository $env:GITHUB_REPOSITORY -Number $number -InputDirectory $env:REVIEW_INPUT_DIR @conversationCutoff
    Write-Host "Exported $($conversation.Comments) conversation comments, and withheld the text of $($conversation.Withheld) whose authors the integrity policy doesn't trust."
    try {
        $owners = @(Export-PrReReviewSdkOwners -Repository $env:GITHUB_REPOSITORY -Number $number -InputDirectory $env:REVIEW_INPUT_DIR -MarkersPath $env:REVIEW_INPUT_MARKERS)
        Write-Host ".NET SDK owners to ask about a concern dismissed twice: $(if ($owners.Count) { $owners -join ', ' } else { 'none' })."
    } catch {
        # Without the file, a second re-raise asks no one.
        Write-Host "::warning::Could not export the .NET SDK owners: $($_.Exception.Message)"
    }
}

if ($replay) {
    $threadComments = @(Export-PrReReviewHistory -Repository $env:GITHUB_REPOSITORY -Number ([int]$env:REPLAY_PULL_REQUEST) -HeadSha $env:REPLAY_HEAD_SHA -BaseSha $env:REPLAY_BASE_SHA -Files $pullRequest.Files -Cutoff $cutoff -InputDirectory $env:REVIEW_INPUT_DIR)
    # Stored beside the markers, outside the agent's view, for the replay guard.
    $summary = [ordered]@{
        repository = $env:GITHUB_REPOSITORY
        pullRequest = [int]$env:REPLAY_PULL_REQUEST
        headSha = $env:REPLAY_HEAD_SHA
        baseSha = $env:REPLAY_BASE_SHA
        mergeBaseSha = $pullRequest.MergeBaseSha
        historyCutoff = $env:REPLAY_HISTORY_CUTOFF
        changedFiles = $pullRequest.Files.Count
        threads = $threadComments.Count
        threadComments = $threadComments
        sdkOwners = $owners
    }
    [IO.File]::WriteAllText((Join-Path ([IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($env:REVIEW_INPUT_MARKERS))) 'replay.json'), (ConvertTo-Json -InputObject $summary -Depth 5))
    Write-Host "Exported the review history of #$env:REPLAY_PULL_REQUEST as of $env:REPLAY_HISTORY_CUTOFF ($($threadComments.Count) review threads) for a replay."
}
