#Requires -Version 7.5
#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '5.3.3' }

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    Import-Module (Join-Path (Join-Path $PSScriptRoot '..' '..' 'pr-re-review') 'PrReReviewInput.psm1') -Force
    $script:baseline = 'a' * 40
    $script:head = 'b' * 40
    $script:base = 'c' * 40
}

Describe 'Trusted base tip' {
    It 'rejects a moved base' {
        Mock -ModuleName PrReReviewInput Invoke-PrReReviewGhApi { '{"sha":"dddddddddddddddddddddddddddddddddddddddd"}' }
        { Assert-PrReReviewBaseTip -Repository 'Azure/azure-sdk-for-net' -BaseRef 'main' -ExpectedTip $script:baseline } | Should -Throw '*moved*'
    }
}

Describe 'Verified README review scope' {
    BeforeEach {
        $script:comparison = @{ merge_base_commit = @{ sha = $script:baseline }; head_commit = @{ sha = $script:head }; status = 'ahead'; files = @() }
        Mock -ModuleName PrReReviewInput Assert-PrReReviewCurrentState { 'current' }
        Mock -ModuleName PrReReviewInput Invoke-PrReReviewGhApi { ConvertTo-Json -InputObject $script:comparison -Depth 10 -Compress }
    }

    It 'exports the incremental patch even for a path absent from the PR diff' {
        $script:comparison.files = @(@{ filename = 'sdk/example/README.md'; status = 'removed'; additions = 0; deletions = 1; patch = "@@ -1 +0,0 @@`n-old" })
        $scope = Get-PrReReviewScopedInput -Repository 'Azure/azure-sdk-for-net' -Number 1 -HeadSha $script:head -BaseSha $script:base -Baseline $script:baseline
        $scope.MergeBaseSha | Should -BeExactly $script:baseline
        $scope.Files.Count | Should -Be 1
        $root = Join-Path $TestDrive 'scope'
        Export-PrReReviewInput -Files $scope.Files -Repository 'Azure/azure-sdk-for-net' -HeadSha $script:head -MergeBaseSha $scope.MergeBaseSha -ScopeBaseline $script:baseline -InputDirectory $root -MarkersPath (Join-Path $TestDrive 'markers.json')
        $list = ConvertFrom-Json ([IO.File]::ReadAllText((Join-Path $root 'files.json')))
        $markers = ConvertFrom-Json ([IO.File]::ReadAllText((Join-Path $TestDrive 'markers.json')))
        $list.scopeBaseline | Should -BeExactly $script:baseline
        $markers.scopeBaseline | Should -BeExactly $script:baseline
        [IO.File]::ReadAllText((Join-Path $root $list.files[0].readFiles[0])) | Should -Match '(?m)^-old$'
        Assert-MockCalled Assert-PrReReviewCurrentState -ModuleName PrReReviewInput -Times 2 -Exactly
    }

    It 'permits an empty net diff while retaining scoped metadata' {
        $scope = Get-PrReReviewScopedInput -Repository 'Azure/azure-sdk-for-net' -Number 1 -HeadSha $script:head -BaseSha $script:base -Baseline $script:baseline
        $scope.Files.Count | Should -Be 0
        $root = Join-Path $TestDrive 'empty'
        Export-PrReReviewInput -Files $scope.Files -Repository 'Azure/azure-sdk-for-net' -HeadSha $script:head -MergeBaseSha $script:baseline -ScopeBaseline $script:baseline -InputDirectory $root -MarkersPath (Join-Path $TestDrive 'empty-markers.json')
        (ConvertFrom-Json ([IO.File]::ReadAllText((Join-Path $root 'files.json')))).readSet.changedFiles | Should -Be 0
    }

    It 'rejects incomplete or untrusted comparisons: <Case>' -ForEach @(
        @{ Case = 'missing-files' }, @{ Case = 'wrong-merge-base' }, @{ Case = 'diverged' },
        @{ Case = 'non-readme' }, @{ Case = 'too-many' }
    ) {
        switch ($Case) {
            'missing-files' { $script:comparison.Remove('files') }
            'wrong-merge-base' { $script:comparison.merge_base_commit.sha = 'd' * 40 }
            'diverged' { $script:comparison.status = 'diverged' }
            'non-readme' { $script:comparison.files = @(@{ filename = 'sdk/example/code.cs' }) }
            'too-many' { $script:comparison.files = @(1..300 | ForEach-Object { @{ filename = "sdk/$_/README.md" } }) }
        }
        { Get-PrReReviewScopedInput -Repository 'Azure/azure-sdk-for-net' -Number 1 -HeadSha $script:head -BaseSha $script:base -Baseline $script:baseline } | Should -Throw
    }
}
