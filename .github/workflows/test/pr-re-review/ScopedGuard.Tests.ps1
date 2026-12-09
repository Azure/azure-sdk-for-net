#Requires -Version 7.5
#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '5.3.3' }

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    Import-Module (Join-Path (Join-Path $PSScriptRoot '..' '..' 'pr-re-review') 'PrReReviewGuard.psm1') -Force
    Import-Module (Join-Path (Join-Path $PSScriptRoot '..' '..' 'pr-re-review') 'PrReReviewInput.psm1') -Force
    $script:guard = Join-Path (Join-Path $PSScriptRoot '..' '..' 'pr-re-review') 'Invoke-PrReReviewGuard.ps1'
    $script:saved = @{}
    foreach ($name in 'AGENT_OUTPUT', 'GITHUB_REPOSITORY', 'PR_NUMBER', 'PR_HEAD_SHA', 'PR_BASE_SHA', 'PR_BASE_REF', 'PR_UPDATED_AT', 'GH_TOKEN', 'REVIEW_INPUT_MARKERS', 'TEST_SCOPE_FILES') {
        $script:saved[$name] = [Environment]::GetEnvironmentVariable($name)
    }
}
AfterAll { foreach ($name in $script:saved.Keys) { [Environment]::SetEnvironmentVariable($name, $script:saved[$name]) } }

Describe 'Scoped publication guard' {
    BeforeEach {
        $env:GITHUB_REPOSITORY = 'Azure/azure-sdk-for-net'
        $env:PR_NUMBER = '42'
        $env:PR_HEAD_SHA = 'b' * 40
        $env:PR_BASE_SHA = 'c' * 40
        $env:PR_BASE_REF = 'main'
        $env:PR_UPDATED_AT = '2026-01-01T00:00:00Z'
        $env:GH_TOKEN = 'fixture'
        $env:AGENT_OUTPUT = Join-Path $TestDrive 'output.json'
        $env:REVIEW_INPUT_MARKERS = Join-Path $TestDrive 'markers.json'
        $script:markers = @{ headSha = $env:PR_HEAD_SHA; scopeBaseline = 'a' * 40; scopeBaseTip = 'd' * 40; files = @(@{ path = 'README.md' }) }
        $env:TEST_SCOPE_FILES = '[{"filename":"README.md"}]'
        Mock Get-PrReReviewTotals { @{ AnalyzedHeadSha = $env:PR_HEAD_SHA; HeadSha = $env:PR_HEAD_SHA; ChangedFiles = 3; ThreadsBefore = 1; ThreadsNow = 1; ThreadComments = @() } }
        Mock Assert-PrReReviewBaseTip { }
        Mock Get-PrReReviewScopedInput { @{ Files = @(ConvertFrom-Json -InputObject $env:TEST_SCOPE_FILES) } }
    }
    It 'accepts scoped file count but still requires thread coverage' {
        [IO.File]::WriteAllText($env:REVIEW_INPUT_MARKERS, (ConvertTo-Json -InputObject $script:markers -Depth 10))
        [IO.File]::WriteAllText($env:AGENT_OUTPUT, '{"items":[{"type":"submit_pull_request_review","body":"Coverage: 1/1 threads fetched, 1/1 unresolved threads verified, 1/1 changed files reviewed"}],"errors":[]}')
        { & $script:guard } | Should -Not -Throw
        [IO.File]::WriteAllText($env:AGENT_OUTPUT, '{"items":[{"type":"submit_pull_request_review","body":"Coverage: 1/1 threads fetched, 0/1 unresolved threads verified, 1/1 changed files reviewed"}],"errors":[]}')
        { & $script:guard } | Should -Throw
    }
    It 'rejects a scoped file list that differs from the verified comparison' {
        $script:markers.files = @(@{ path = 'different/README.md' })
        [IO.File]::WriteAllText($env:REVIEW_INPUT_MARKERS, (ConvertTo-Json -InputObject $script:markers -Depth 10))
        [IO.File]::WriteAllText($env:AGENT_OUTPUT, '{"items":[{"type":"submit_pull_request_review","body":"Coverage: 1/1 threads fetched, 1/1 unresolved threads verified, 1/1 changed files reviewed"}],"errors":[]}')
        { & $script:guard } | Should -Throw '*does not match*'
    }
    It 'allows zero changed files in a scoped run' {
        $script:markers.files = @()
        $env:TEST_SCOPE_FILES = '[]'
        [IO.File]::WriteAllText($env:REVIEW_INPUT_MARKERS, (ConvertTo-Json -InputObject $script:markers -Depth 10))
        [IO.File]::WriteAllText($env:AGENT_OUTPUT, '{"items":[{"type":"submit_pull_request_review","body":"Coverage: 1/1 threads fetched, 1/1 unresolved threads verified, 0/0 changed files reviewed"}],"errors":[]}')
        { & $script:guard } | Should -Not -Throw
    }
}
