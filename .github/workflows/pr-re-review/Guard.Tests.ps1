#Requires -Version 7.5
#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '5.3.3' }

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    $script:GuardDirectory = $PSScriptRoot
    $script:RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..' '..' '..')).Path
    $script:Complete = 'Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed'
    $script:HeadSha = 'a' * 40
    $script:BaseSha = 'b' * 40
    $script:TrustedHelpersRef = '${{ github.event_name == ''pull_request_target'' && github.sha || github.event.pull_request.base.ref }}'
    $script:GuardEnvironment = @{
        GITHUB_REPOSITORY = 'Azure/azure-sdk-for-net'
        PR_NUMBER = '63126'
        PR_HEAD_SHA = $script:HeadSha
        PR_BASE_SHA = $script:BaseSha
        PR_UPDATED_AT = '2026-11-03T00:35:00Z'
        GH_TOKEN = 'token'
        GITHUB_GRAPHQL_URL = 'https://api.github.com/graphql'
    }

    # Terminal output of run 40400877253: it read one 50-thread page of 64, skipped Steps 2 and 3,
    # and its review still published while every job passed.
    $script:Run40400877253 = @'
{"items":[{"type":"submit_pull_request_review","body":"Re-review of head ba3cac1. I fetched only the first 50 of 64 review threads and did not check the other 14. Of those 50, 14 are unresolved and none are outdated. I did not verify those 14 against current file content, so I left them open and took no reply, resolve or reopen action on any thread. I also did not do a fresh full pass over the 32 changed files, so this review reports no new findings only because none were looked for.","event":"COMMENT"}],"errors":[]}
'@

    # Terminal output of run 41426389667 (PR #64312 at e2a7df7): its coverage line claims all 110 changed
    # files, but it read only file names, and it missed the empty CHANGELOG.md a human reviewer flagged.
    $script:Run41426389667 = @'
{"items":[{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKIo"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKHU"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKH-"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKIV"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKI-"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKIx"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKJY"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKJq"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKJ_"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKKO"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKKc"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKK7"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6xbKKs"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6x0m3j"},{"type":"resolve_pull_request_review_thread","thread_id":"PRRT_kwDOACyxMM6x0nPs"},{"type":"submit_pull_request_review","body":"Re-review of head e2a7df7.\n\nPrior threads: 15 resolved because they are addressed, 1 left open, 0 reopened.\n- Addressed:\n  - Tests were added (`tests/RecommendVmSkuTests.cs`).\n  - The naming findings were fixed. Public types now carry the `RecommendVmSku*` prefix, `ShouldInclude*` is used for the booleans, and `WeightPrecision.Int8`/`Int4` are exposed.\n  - `sdk/aiinfraoptimization/cspell.yaml` now exists.\n  - The Custom/ rename thread is resolved on the basis that the renames now come from the regenerated output; I did not re-verify the TypeSpec side.\n- Still open: the async `HttpMessage` disposal thread. It is a shared management-generator issue the author already acknowledged, and it needs a generator fix rather than a change in this PR.\n\nNew findings from the fresh pass: none.\n\nCoverage: 16/16 threads fetched, 16/16 unresolved threads verified, 110/110 changed files reviewed","event":"COMMENT"}],"errors":[]}
'@
    $script:Run41426389667Paths = @('sdk/aiinfraoptimization/Azure.ResourceManager.AIInfraOptimization/CHANGELOG.md') +
        @(1..109 | ForEach-Object { "sdk/aiinfraoptimization/Azure.ResourceManager.AIInfraOptimization/src/Generated/File$_.cs" })

    function New-ReviewInputMarkers {
        param([string[]]$Paths)

        $files = @(foreach ($path in $Paths) {
            $marker = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(8)).ToLowerInvariant()
            [ordered]@{ path = $path; marker = $marker; chunks = @(@{ content = "+changed line`n# End of review input [$marker]" }) }
        })
        $path = Join-Path $TestDrive "markers-$([guid]::NewGuid()).json"
        [IO.File]::WriteAllText($path, (ConvertTo-Json -InputObject ([ordered]@{ headSha = 'abc1234'; files = $files }) -Depth 10))
        return [pscustomobject]@{ Path = $path; Files = $files }
    }

    function New-SessionLog {
        param([object[]]$Events)

        $path = Join-Path $TestDrive "agent-session-$([guid]::NewGuid()).jsonl"
        [IO.File]::WriteAllLines($path, [string[]]@($Events | ForEach-Object { ConvertTo-Json -InputObject $_ -Depth 10 -Compress }))
        return $path
    }

    function New-ToolResult {
        param([string]$Content)

        return [ordered]@{ type = 'tool.execution_complete'; data = [ordered]@{ toolName = 'bash'; success = $true; result = [ordered]@{ content = $Content; detailedContent = $Content } } }
    }

    function New-PatchRead {
        param($File)

        return "+changed line`n# End of review input [$($File.marker)]"
    }

    # The tool log of a run that read nothing but file names, like run 41426389667.
    function New-NamesOnlySessionLog {
        return New-SessionLog @(
            (New-ToolResult "100`nsdk/aiinfraoptimization/Azure.ResourceManager.AIInfraOptimization/CHANGELOG.md added")
            (New-ToolResult 'Output too large to read at once (65.5 KB). Saved to: /tmp/1793614351891-copilot-tool-output-bf0e12.txt')
        )
    }

    function New-Review {
        param([AllowNull()]$Body)

        return @{ type = 'submit_pull_request_review'; body = $Body; event = 'COMMENT' }
    }

    function New-AgentOutput {
        param([object[]]$Items)

        return @{ items = $Items; errors = @() }
    }

    function New-ThreadsPage {
        param([object[]]$Opened, [int]$TotalCount, [string]$EndCursor, [int]$ChangedFiles = 32, [string]$HeadSha = ('a' * 40))

        $nodes = @(foreach ($entry in $Opened) {
            $comment = if ($entry -is [System.Collections.IDictionary]) { $entry } else { @{ createdAt = $entry; publishedAt = $entry; pullRequestReview = @{ submittedAt = $entry } } }
            @{ comments = @{ nodes = @($comment) } }
        })
        $threads = @{ totalCount = $TotalCount; pageInfo = @{ hasNextPage = [bool]$EndCursor; endCursor = $EndCursor }; nodes = $nodes }
        $data = @{ repository = @{ pullRequest = @{ headRefOid = $HeadSha; changedFiles = $ChangedFiles; reviewThreads = $threads } } }
        return [pscustomobject]@{ Content = ConvertTo-Json -Depth 20 -Compress -InputObject @{ data = $data } }
    }

    function Get-YamlBlock {
        param([string[]]$Lines, [string]$Header, [int]$Indent)

        $start = [array]::IndexOf($Lines, (' ' * $Indent) + $Header)
        if ($start -lt 0) { throw "Missing '$Header' at indent $Indent." }
        $end = $start + 1
        while ($end -lt $Lines.Count -and ([string]::IsNullOrWhiteSpace($Lines[$end]) -or $Lines[$end] -cmatch "^ {$($Indent + 1)}")) { $end++ }
        if ($end -eq $start + 1) { return ,[string[]]@() }
        return ,[string[]]$Lines[($start + 1)..($end - 1)]
    }

    function Get-CompiledJob {
        param([string]$Name = 'safe_outputs')

        $lock = [IO.File]::ReadAllLines((Join-Path $script:GuardDirectory '..' 'pr-re-review.lock.yml'))
        return ,(Get-YamlBlock (Get-YamlBlock $lock 'jobs:' 0) "${Name}:" 2)
    }

    function Get-CompiledSteps {
        param([string]$Job = 'safe_outputs')

        $steps = [System.Collections.Generic.List[object]]::new()
        foreach ($line in (Get-YamlBlock (Get-CompiledJob $Job) 'steps:' 4)) {
            if ($line.StartsWith('      - ', [StringComparison]::Ordinal)) {
                $steps.Add([pscustomobject]@{ Name = ''; Lines = [System.Collections.Generic.List[string]]::new() })
                $line = '        ' + $line.Substring(8)
            }
            if ($steps.Count -gt 0) {
                $step = $steps[$steps.Count - 1]
                # The compiler sorts a custom step's keys, so `name:` is not always its first line.
                if (!$step.Name -and $line -cmatch '^        name: (.+)$') { $step.Name = $Matches[1] }
                $step.Lines.Add($line)
            }
        }
        return ,$steps.ToArray()
    }

    function Get-StepProperty {
        param($Step, [string]$Key)

        foreach ($line in $Step.Lines) {
            $match = [regex]::Match($line, "^        $([regex]::Escape($Key)):(?: (?<value>.*))?$")
            if ($match.Success) { return $match.Groups['value'].Value }
        }
        return $null
    }

    function Get-StepMapping {
        param($Step, [string]$Key)

        $mapping = [ordered]@{}
        foreach ($line in (Get-YamlBlock $Step.Lines.ToArray() "${Key}:" 8)) {
            if ($line -cmatch '^          ([A-Za-z0-9_-]+): (.*)$') { $mapping[$Matches[1]] = $Matches[2] }
        }
        return $mapping
    }
}

Describe 'Assert-PrReReviewOutput' {
    BeforeAll {
        Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1') -Force
    }

    It 'rejects run 40400877253, which reviewed 50 of 64 threads and skipped Steps 2 and 3' {
        { Assert-PrReReviewOutput (ConvertFrom-PrReReviewJson $script:Run40400877253) } |
            Should -Throw -ExpectedMessage '*exactly one Coverage line*'
    }

    It 'rejects run 40400877253 even when it states its real coverage' {
        $line = 'Coverage: 50/64 threads fetched, 0/14 unresolved threads verified, 0/32 changed files reviewed'
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review "Re-review of head ba3cac1.`n`n$line")) } |
            Should -Throw -ExpectedMessage '*incomplete*'
    }

    It 'accepts a complete coverage line written as <Label>' -ForEach @(
        @{ Label = 'plain text'; Line = 'Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed' }
        @{ Label = 'a bold label'; Line = '**Coverage:** 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed' }
        @{ Label = 'inline code'; Line = '`Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed`' }
        @{ Label = 'a blockquote'; Line = '> Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed' }
        @{ Label = 'a list item'; Line = '- Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed' }
        @{ Label = 'a lowercase sentence'; Line = 'coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed.' }
        @{ Label = 'a first re-review with no threads'; Line = 'Coverage: 0/0 threads fetched, 0/0 unresolved threads verified, 5/5 changed files reviewed' }
    ) {
        $output = New-AgentOutput @(New-Review "Re-review of head abc1234.`r`n`r`n$Line`r`n`r`nNo new findings.")
        { Assert-PrReReviewOutput $output } | Should -Not -Throw
    }

    It 'rejects a review whose coverage line <Label>' -ForEach @(
        @{ Label = 'leaves threads unfetched'; Line = 'Coverage: 63/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed'; Message = '*incomplete*' }
        @{ Label = 'leaves unresolved threads unverified'; Line = 'Coverage: 64/64 threads fetched, 13/14 unresolved threads verified, 32/32 changed files reviewed'; Message = '*incomplete*' }
        @{ Label = 'leaves changed files unreviewed'; Line = 'Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 31/32 changed files reviewed'; Message = '*incomplete*' }
        @{ Label = 'claims more unresolved threads than threads'; Line = 'Coverage: 3/3 threads fetched, 4/4 unresolved threads verified, 1/1 changed files reviewed'; Message = '*more unresolved threads*' }
        @{ Label = 'is missing a count'; Line = 'Coverage: 64/64 threads fetched, 14/14 unresolved threads verified'; Message = '*does not match*' }
        @{ Label = 'is prose'; Line = 'Coverage: all threads fetched and verified, full diff reviewed'; Message = '*does not match*' }
        @{ Label = 'keeps a placeholder'; Line = 'Coverage: <fetched>/<total> threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed'; Message = '*does not match*' }
        @{ Label = 'is buried mid-sentence'; Line = 'Re-review complete. Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed'; Message = '*exactly one Coverage line*' }
    ) {
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review "Re-review of head abc1234.`n`n$Line")) } |
            Should -Throw -ExpectedMessage $Message
    }

    It 'rejects a review with two coverage lines' {
        $body = "Re-review of head abc1234.`n`n$script:Complete`n$script:Complete"
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review $body)) } | Should -Throw -ExpectedMessage '*exactly one Coverage line*'
    }

    It 'rejects a review whose body is <Label>' -ForEach @(
        @{ Label = 'missing'; Body = $null }
        @{ Label = 'not text'; Body = 42 }
    ) {
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review $Body)) } | Should -Throw -ExpectedMessage '*body*'
    }

    It 'rejects a complete-looking review submitted alongside <Type>' -ForEach @(
        @{ Type = 'report_incomplete' }
        @{ Type = 'missing_tool' }
        @{ Type = 'missing_data' }
        @{ Type = 'report_missing_tool' }
        @{ Type = 'report_missing_data' }
    ) {
        $output = New-AgentOutput @((New-Review "Done.`n$script:Complete"), @{ type = $Type; reason = 'Thread page 2 failed.' })
        { Assert-PrReReviewOutput $output } | Should -Throw -ExpectedMessage '*reported incomplete work*'
    }

    It 'rejects inline review comments recorded alongside <Type>' -ForEach @(
        @{ Type = 'report_incomplete' }
        @{ Type = 'missing_tool' }
        @{ Type = 'missing_data' }
        @{ Type = 'report_missing_tool' }
        @{ Type = 'report_missing_data' }
    ) {
        $output = New-AgentOutput @(
            @{ type = 'create_pull_request_review_comment'; path = 'src/Client.cs'; line = 10; body = 'Finding.' }
            @{ type = $Type; reason = 'Ran out of time after 20 of 32 files.' }
        )
        { Assert-PrReReviewOutput $output } | Should -Throw -ExpectedMessage '*reported incomplete work*'
    }

    It 'lets <Type> without a review through so terminal validation fails the run' -ForEach @(
        @{ Type = 'report_incomplete' }
        @{ Type = 'missing_tool' }
        @{ Type = 'missing_data' }
        @{ Type = 'report_missing_tool' }
        @{ Type = 'report_missing_data' }
    ) {
        $output = New-AgentOutput @(
            @{ type = 'reply_to_pull_request_review_comment'; comment_id = 1; body = 'Fixed in abc1234.' }
            @{ type = $Type; reason = 'Ran out of time after 40 of 64 threads.' }
        )
        { Assert-PrReReviewOutput $output } | Should -Not -Throw
    }

    It 'rejects output with <Label>' -ForEach @(
        @{ Label = 'only a noop'; Types = @('noop') }
        @{ Label = 'only replies'; Types = @('reply_to_pull_request_review_comment') }
        @{ Label = 'only inline review comments'; Types = @('create_pull_request_review_comment') }
        @{ Label = 'no items'; Types = @() }
        @{ Label = 'two reviews'; Types = @('submit_pull_request_review', 'submit_pull_request_review') }
    ) {
        $items = @(foreach ($type in $Types) { if ($type -ceq 'submit_pull_request_review') { New-Review "Done.`n$script:Complete" } else { @{ type = $type } } })
        { Assert-PrReReviewOutput (New-AgentOutput $items) } | Should -Throw -ExpectedMessage '*exactly one submit_pull_request_review*'
    }

    It 'accepts a complete review alongside inline comments and thread replies' {
        $output = New-AgentOutput @(
            @{ type = 'create_pull_request_review_comment'; path = 'src/Client.cs'; line = 10; body = 'Finding.' }
            @{ type = 'reply_to_pull_request_review_comment'; comment_id = 1; body = 'Fixed in abc1234.' }
            (New-Review "Re-review of head abc1234.`n`n$script:Complete")
        )
        { Assert-PrReReviewOutput $output } | Should -Not -Throw
    }

    It 'rejects <Label>' -ForEach @(
        @{ Label = 'output that is not an object'; Json = '[]'; Message = '*malformed*' }
        @{ Label = 'null output'; Json = 'null'; Message = '*malformed*' }
        @{ Label = 'output without items'; Json = '{"errors":[]}'; Message = '*malformed*' }
        @{ Label = 'output with ingestion errors'; Json = '{"items":[{"type":"submit_pull_request_review","body":"Done.\nCoverage: 1/1 threads fetched, 1/1 unresolved threads verified, 1/1 changed files reviewed","event":"COMMENT"}],"errors":["reply_to_pull_request_review_comment: missing body"]}'; Message = '*ingestion*' }
        @{ Label = 'output without an errors array'; Json = '{"items":[{"type":"submit_pull_request_review","body":"Done.\nCoverage: 1/1 threads fetched, 1/1 unresolved threads verified, 1/1 changed files reviewed","event":"COMMENT"}]}'; Message = '*ingestion*' }
        @{ Label = 'an item without a type'; Json = '{"items":[{"body":"Done."}],"errors":[]}'; Message = '*invalid item*' }
        @{ Label = 'a null item'; Json = '{"items":[null],"errors":[]}'; Message = '*invalid item*' }
    ) {
        { Assert-PrReReviewOutput (ConvertFrom-PrReReviewJson $Json) } | Should -Throw -ExpectedMessage $Message
    }

    It 'accepts totals that match GitHub, including a thread opened during the run' {
        $expected = @{ AnalyzedHeadSha = $script:HeadSha; HeadSha = $script:HeadSha; ChangedFiles = 32; ThreadsBefore = 63; ThreadsNow = 65 }
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review "Done.`n$script:Complete")) -Expected $expected } | Should -Not -Throw
    }

    It 'rejects a review that reports <Label>' -ForEach @(
        @{ Label = 'only the 50 threads it fetched when 64 existed before the run'; Line = 'Coverage: 50/50 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed'; Totals = @{ ChangedFiles = 32; ThreadsBefore = 64; ThreadsNow = 64 }; Message = '*review threads*' }
        @{ Label = 'more threads than exist'; Line = 'Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 32/32 changed files reviewed'; Totals = @{ ChangedFiles = 32; ThreadsBefore = 60; ThreadsNow = 63 }; Message = '*review threads*' }
        @{ Label = 'a changed-file total that differs from the reviewed head'; Line = 'Coverage: 64/64 threads fetched, 14/14 unresolved threads verified, 31/31 changed files reviewed'; Totals = @{ ChangedFiles = 32; ThreadsBefore = 64; ThreadsNow = 64 }; Message = '*changed files*' }
    ) {
        $expected = $Totals + @{ AnalyzedHeadSha = $script:HeadSha; HeadSha = $script:HeadSha }
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review "Done.`n$Line")) -Expected $expected } | Should -Throw -ExpectedMessage $Message
    }

    It 'refuses to publish a review of a head that moved during the run' {
        $expected = @{ AnalyzedHeadSha = $script:HeadSha; HeadSha = 'b' * 40; ChangedFiles = 40; ThreadsBefore = 64; ThreadsNow = 64 }
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review "Done.`n$script:Complete")) -Expected $expected } | Should -Throw -ExpectedMessage '*head moved*stale publication*'
    }
}

Describe 'Get-PrReReviewTotals' {
    BeforeAll {
        Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1') -Force
        $script:TotalsArguments = @{ Repository = 'Azure/azure-sdk-for-net'; Number = 63126; AnalyzedHeadSha = $script:HeadSha; Since = '2026-11-03T00:35:00Z'; Token = 'token' }
    }

    It 'counts every thread and the threads opened before the run across pages' {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest -ParameterFilter { $Body -notmatch '"cursor":"page2"' } {
            New-ThreadsPage -Opened '2026-11-02T10:00:00Z', '2026-11-03T00:40:00Z' -TotalCount 3 -EndCursor 'page2'
        }
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest -ParameterFilter { $Body -match '"cursor":"page2"' } {
            New-ThreadsPage -Opened '2026-10-28T05:27:31Z' -TotalCount 3
        }

        $totals = Get-PrReReviewTotals @script:TotalsArguments

        $totals.ThreadsBefore | Should -Be 2
        $totals.ThreadsNow | Should -Be 3
        $totals.ChangedFiles | Should -Be 32
        $totals.HeadSha | Should -BeExactly $script:HeadSha
        Should -Invoke -ModuleName PrReReviewGuard Invoke-WebRequest -Times 2 -Exactly
    }

    It 'does not let a thread drafted before the run but submitted after it raise the floor' {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest {
            New-ThreadsPage -TotalCount 3 -Opened @(
                '2026-11-02T10:00:00Z'
                @{ createdAt = '2026-11-02T09:00:00Z'; publishedAt = '2026-11-03T00:50:00Z'; pullRequestReview = @{ submittedAt = '2026-11-03T00:50:00Z' } }
                @{ createdAt = '2026-11-02T09:00:00Z'; publishedAt = '2026-11-02T09:00:00Z'; pullRequestReview = @{ submittedAt = '2026-11-03T00:50:00Z' } }
            )
        }

        $totals = Get-PrReReviewTotals @script:TotalsArguments

        $totals.ThreadsBefore | Should -Be 1
        $totals.ThreadsNow | Should -Be 3
    }

    It 'returns each thread''s first comment for the re-raise checks' {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest {
            New-ThreadsPage -TotalCount 2 -Opened @(
                @{ databaseId = 101; body = '🟡 Check the response for null.'; publishedAt = '2026-11-02T10:00:00Z'; pullRequestReview = @{ submittedAt = '2026-11-02T10:00:00Z' } }
                @{ databaseId = 201; body = 'Re-raising a concern'; publishedAt = '2026-11-02T11:00:00Z'; pullRequestReview = @{ submittedAt = '2026-11-02T11:00:00Z' } }
            )
        }

        $totals = Get-PrReReviewTotals @script:TotalsArguments

        ($totals.ThreadComments | ForEach-Object { "$($_.Id)=$($_.Body)" }) -join '|' | Should -BeExactly '101=🟡 Check the response for null.|201=Re-raising a concern'
        Should -Invoke -ModuleName PrReReviewGuard Invoke-WebRequest -Times 1 -Exactly -ParameterFilter { $Body -match '\bdatabaseId\b' -and $Body -match '\bbody\b' }
    }

    It 'fails when GitHub returns <Label>' -ForEach @(
        @{ Label = 'GraphQL errors'; Content = '{"errors":[{"message":"Bad credentials"}]}'; Message = '*GraphQL returned errors*' }
        @{ Label = 'no pull request'; Content = '{"data":{"repository":{"pullRequest":null}}}'; Message = '*not found*' }
    ) {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest { [pscustomobject]@{ Content = $Content } }
        { Get-PrReReviewTotals @script:TotalsArguments } | Should -Throw -ExpectedMessage $Message
    }
}

Describe 'Assert-PrReReviewReRaises' {
    BeforeAll {
        Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1') -Force
        $script:Discussion = 'https://github.com/Azure/azure-sdk-for-net/pull/63126#discussion_r'
        $script:Original = @{ Id = 101; Body = '🟡 Check the response for null before reading Value.' }
        $script:FirstReRaise = @{ Id = 201; Body = "Re-raising $($script:Discussion)101`n🟡 The null check is still missing." }
        $script:OwnersAsked = @{ Id = 301; Body = "Re-raising $($script:Discussion)201`n🟡 Still missing. @JonathanGiles @ArthurMa1978, could you weigh in?" }

        function Test-ReRaises {
            param([object[]]$Threads, [string[]]$Bodies, [AllowEmptyCollection()][string[]]$SdkOwners = @('JonathanGiles', 'ArthurMa1978'))

            $items = @(foreach ($body in $Bodies) { @{ type = 'create_pull_request_review_comment'; path = 'src/Client.cs'; line = 10; body = $body } })
            $output = New-AgentOutput ($items + @(New-Review "Re-review.`n$script:Complete"))
            return Assert-PrReReviewReRaises -AgentOutput $output -ThreadComments $Threads -Repository 'Azure/azure-sdk-for-net' -Number 63126 -SdkOwners $SdkOwners
        }
    }

    It 'accepts a first re-raise of a resolved thread' {
        Test-ReRaises -Threads $script:Original -Bodies "Re-raising $($script:Discussion)101`n🟡 The null check is still missing." | Should -Match '1 re-raise'
    }

    It 'rejects re-raising a thread that another thread already re-raises' {
        { Test-ReRaises -Threads $script:Original, $script:FirstReRaise -Bodies "Re-raising $($script:Discussion)101`n🟡 Still missing." } | Should -Throw -ExpectedMessage '*already re-raised*'
    }

    It 'rejects re-raising the same thread twice in one review' {
        $body = "Re-raising $($script:Discussion)101`n🟡 Still missing."
        { Test-ReRaises -Threads $script:Original -Bodies $body, $body } | Should -Throw -ExpectedMessage '*already re-raised*'
    }

    It 'requires a re-raise of a re-raise to ask every .NET SDK owner' {
        { Test-ReRaises -Threads $script:Original, $script:FirstReRaise -Bodies "Re-raising $($script:Discussion)201`n🟡 Still missing. @JonathanGiles, could you weigh in?" } |
            Should -Throw -ExpectedMessage '*@ArthurMa1978*'
        Test-ReRaises -Threads $script:Original, $script:FirstReRaise -Bodies "Re-raising $($script:Discussion)201`n🟡 Still missing. @JonathanGiles @ArthurMa1978, could you weigh in?" |
            Should -Match '1 re-raise'
    }

    It 'accepts a re-raise of a re-raise without mentions when no .NET SDK owners are known' {
        Test-ReRaises -Threads $script:Original, $script:FirstReRaise -Bodies "Re-raising $($script:Discussion)201`n🟡 Still missing." -SdkOwners @() |
            Should -Match '1 re-raise'
    }

    It 'treats the resolution after the owners were asked as final' {
        { Test-ReRaises -Threads $script:Original, $script:FirstReRaise, $script:OwnersAsked -Bodies "Re-raising $($script:Discussion)301`n🟡 Still missing. @JonathanGiles @ArthurMa1978" } |
            Should -Throw -ExpectedMessage '*final*'
    }

    It 'rejects a re-raise that links <Label>' -ForEach @(
        @{ Label = 'another pull request'; Link = 'https://github.com/Azure/azure-sdk-for-net/pull/1#discussion_r101' }
        @{ Label = 'a comment that does not start a thread'; Link = 'https://github.com/Azure/azure-sdk-for-net/pull/63126#discussion_r999' }
    ) {
        { Test-ReRaises -Threads $script:Original -Bodies "Re-raising $Link`n🟡 Still missing." } | Should -Throw -ExpectedMessage '*not a review thread on #63126*'
    }

    It 'rejects a re-raise whose first line has <Label>' -ForEach @(
        @{ Label = 'a severity marker and more than the link'; Before = '🟡 Re-raising '; After = ': the null check is still missing.' }
        @{ Label = 'bold formatting'; Before = '**Re-raising** '; After = '' }
    ) {
        { Test-ReRaises -Threads $script:Original -Bodies "$Before$($script:Discussion)101$After`n🟡 Still missing." } | Should -Throw -ExpectedMessage '*exactly*'
    }

    It 'accepts an ordinary finding that <Label>' -ForEach @(
        @{ Label = 'discusses re-raising'; Body = "🔴 Avoid re-raising unresolved threads from the review body.`nPost them inline instead." }
        @{ Label = 'starts with re-raising but links no thread'; Body = "🟡 Re-raising the exception with throw ex resets its stack trace.`nUse a bare throw instead." }
    ) {
        Test-ReRaises -Threads $script:Original -Bodies $Body | Should -Match '0 re-raises'
    }

    It 'lets through a follow-up on a concern raised in <Label>, even one that starts with Re-raising' -ForEach @(
        @{ Label = 'a conversation comment'; Link = 'https://github.com/Azure/azure-sdk-for-net/pull/63126#issuecomment-123' }
        @{ Label = 'a review body'; Link = 'https://github.com/Azure/azure-sdk-for-net/pull/63126#pullrequestreview-456' }
    ) {
        Test-ReRaises -Threads $script:Original -Bodies "Re-raising $Link`n🟡 The changelog entry is still missing." | Should -Match '0 re-raises'
    }
}

Describe 'Assert-PrReReviewReadCoverage' {
    BeforeAll {
        Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1') -Force
        $script:Paths = @('sdk/widgets/Azure.Widgets/CHANGELOG.md', 'sdk/widgets/Azure.Widgets/src/WidgetClient.cs', 'sdk/widgets/Azure.Widgets/api/Azure.Widgets.net8.0.cs')
        $script:CompleteOutput = New-AgentOutput @(New-Review "Re-review of head abc1234.`n`n$script:Complete")
    }

    It 'rejects run 41426389667, whose tool log shows none of the patches its coverage line claims' {
        $markers = New-ReviewInputMarkers $script:Run41426389667Paths
        { Assert-PrReReviewReadCoverage (ConvertFrom-PrReReviewJson $script:Run41426389667) -MarkersPath $markers.Path -SessionLogPath (New-NamesOnlySessionLog) } |
            Should -Throw -ExpectedMessage '*0 of 110*CHANGELOG.md*'
    }

    It 'accepts a review once every exported patch reached the agent in a tool result' {
        $markers = New-ReviewInputMarkers $script:Paths
        $log = New-SessionLog @(
            (New-ToolResult "$(New-PatchRead $markers.Files[0])`n$(New-PatchRead $markers.Files[1])")
            (New-ToolResult (New-PatchRead $markers.Files[2]))
        )
        { Assert-PrReReviewReadCoverage $script:CompleteOutput -MarkersPath $markers.Path -SessionLogPath $log } | Should -Not -Throw
    }

    It 'counts a patch as unread when <Label>' -ForEach @(
        @{ Label = 'its read was cut off as too large'; Event = { param($Marker) New-ToolResult 'Output too large to read at once (41.2 KB). Saved to: /tmp/1-copilot-tool-output-a.txt' } }
        @{ Label = 'only its start was read'; Event = { param($Marker) New-ToolResult "# Review input 3/3: sdk/widgets/Azure.Widgets/api/Azure.Widgets.net8.0.cs`n+public partial class WidgetClient" } }
        @{ Label = 'only the agent''s own message mentions it'; Event = { param($Marker) [ordered]@{ type = 'assistant.message'; data = [ordered]@{ content = "Reviewed every patch [$Marker]." } } } }
    ) {
        $markers = New-ReviewInputMarkers $script:Paths
        $log = New-SessionLog @(
            (New-ToolResult "$(New-PatchRead $markers.Files[0])`n$(New-PatchRead $markers.Files[1])")
            (& $Event $markers.Files[2].marker)
        )
        { Assert-PrReReviewReadCoverage $script:CompleteOutput -MarkersPath $markers.Path -SessionLogPath $log } |
            Should -Throw -ExpectedMessage '*2 of 3*Azure.Widgets.net8.0.cs*'
    }

    It 'rejects an end-marker-only tool result even when the file is listed as reviewed' {
        $markers = New-ReviewInputMarkers $script:Paths
        $log = New-SessionLog @(
            (New-ToolResult "$(New-PatchRead $markers.Files[0])`n$(New-PatchRead $markers.Files[1])")
            (New-ToolResult "# End of review input [$($markers.Files[2].marker)]")
        )
        { Assert-PrReReviewReadCoverage $script:CompleteOutput -MarkersPath $markers.Path -SessionLogPath $log } |
            Should -Throw -ExpectedMessage '*2 of 3*Azure.Widgets.net8.0.cs*'
    }

    It 'does not count the text of a failed tool call as a read' {
        $markers = New-ReviewInputMarkers $script:Paths
        $failed = New-ToolResult (New-PatchRead $markers.Files[2])
        $failed.data.success = $false
        $log = New-SessionLog @(
            (New-ToolResult (New-PatchRead $markers.Files[0]))
            (New-ToolResult (New-PatchRead $markers.Files[1]))
            $failed
        )
        { Assert-PrReReviewReadCoverage $script:CompleteOutput -MarkersPath $markers.Path -SessionLogPath $log } |
            Should -Throw -ExpectedMessage '*2 of 3*Azure.Widgets.net8.0.cs*'
    }

    It 'requires every part of a large patch, even when its first and last parts were read' {
        $markers = New-ReviewInputMarkers $script:Paths
        $markers.Files[2].chunks = @(
            @{ content = 'part-one: unique start' }
            @{ content = 'part-two: omitted middle' }
            @{ content = 'part-three: unique end' }
        )
        [IO.File]::WriteAllText($markers.Path, (ConvertTo-Json -InputObject @{ headSha = 'abc1234'; files = $markers.Files } -Depth 10))
        $log = New-SessionLog @(
            (New-ToolResult (New-PatchRead $markers.Files[0]))
            (New-ToolResult (New-PatchRead $markers.Files[1]))
            (New-ToolResult 'part-one: unique start')
            (New-ToolResult 'part-three: unique end')
        )
        { Assert-PrReReviewReadCoverage $script:CompleteOutput -MarkersPath $markers.Path -SessionLogPath $log } |
            Should -Throw -ExpectedMessage '*2 of 3*Azure.Widgets.net8.0.cs*'
        $completeLog = New-SessionLog @(
            (New-ToolResult (New-PatchRead $markers.Files[0]))
            (New-ToolResult (New-PatchRead $markers.Files[1]))
            (New-ToolResult 'part-one: unique start')
            (New-ToolResult 'part-two: omitted middle')
            (New-ToolResult 'part-three: unique end')
        )
        { Assert-PrReReviewReadCoverage $script:CompleteOutput -MarkersPath $markers.Path -SessionLogPath $completeLog } | Should -Not -Throw
    }

    It 'leaves a run that submitted no review to terminal validation' {
        $markers = New-ReviewInputMarkers $script:Paths
        $output = New-AgentOutput @(@{ type = 'report_incomplete'; reason = 'Time limit close after 1 of 3 files.' })
        { Assert-PrReReviewReadCoverage $output -MarkersPath $markers.Path -SessionLogPath (New-NamesOnlySessionLog) } | Should -Not -Throw
    }

    It 'rejects a review when the <Label> is missing' -ForEach @(
        @{ Label = 'tool log'; Missing = 'log' }
        @{ Label = 'exported-patch markers'; Missing = 'markers' }
    ) {
        $markers = New-ReviewInputMarkers $script:Paths
        $markersPath = if ($Missing -eq 'markers') { Join-Path $TestDrive 'absent.json' } else { $markers.Path }
        $logPath = if ($Missing -eq 'log') { Join-Path $TestDrive 'absent.jsonl' } else { New-NamesOnlySessionLog }
        { Assert-PrReReviewReadCoverage $script:CompleteOutput -MarkersPath $markersPath -SessionLogPath $logPath } |
            Should -Throw -ExpectedMessage '*cannot verify*'
    }
}

Describe 'Invoke-PrReReviewGuard.ps1' {
    BeforeEach {
        $script:SavedEnvironment = @{}
        foreach ($name in @($script:GuardEnvironment.Keys) + 'AGENT_OUTPUT') {
            $script:SavedEnvironment[$name] = [Environment]::GetEnvironmentVariable($name)
        }
    }

    AfterEach {
        foreach ($entry in $script:SavedEnvironment.GetEnumerator()) {
            [Environment]::SetEnvironmentVariable($entry.Key, $entry.Value)
        }
    }

    It 'fails when the agent output path is missing' {
        $env:AGENT_OUTPUT = $null
        { & (Join-Path $script:GuardDirectory 'Invoke-PrReReviewGuard.ps1') } | Should -Throw -ExpectedMessage 'Missing AGENT_OUTPUT.'
    }

    It 'fails instead of skipping the totals check when <Name> is missing' -ForEach @(
        @{ Name = 'GITHUB_REPOSITORY' }
        @{ Name = 'PR_NUMBER' }
        @{ Name = 'PR_HEAD_SHA' }
        @{ Name = 'PR_UPDATED_AT' }
        @{ Name = 'GH_TOKEN' }
    ) {
        $env:AGENT_OUTPUT = Join-Path $TestDrive 'agent_output.json'
        foreach ($entry in $script:GuardEnvironment.GetEnumerator()) {
            [Environment]::SetEnvironmentVariable($entry.Key, $entry.Value)
        }
        [Environment]::SetEnvironmentVariable($Name, $null)
        { & (Join-Path $script:GuardDirectory 'Invoke-PrReReviewGuard.ps1') } | Should -Throw -ExpectedMessage "Missing $Name."
    }
}

Describe 'Invoke-PrReReviewCoverageGuard.ps1' {
    BeforeEach {
        $script:SavedEnvironment = @{}
        foreach ($name in 'AGENT_OUTPUT', 'AGENT_SESSION_LOG', 'REVIEW_INPUT_MARKERS') {
            $script:SavedEnvironment[$name] = [Environment]::GetEnvironmentVariable($name)
        }
    }

    AfterEach {
        foreach ($entry in $script:SavedEnvironment.GetEnumerator()) {
            [Environment]::SetEnvironmentVariable($entry.Key, $entry.Value)
        }
    }

    It 'fails when the agent output path is missing' {
        $env:AGENT_OUTPUT = $null
        { & (Join-Path $script:GuardDirectory 'Invoke-PrReReviewCoverageGuard.ps1') } | Should -Throw -ExpectedMessage 'Missing AGENT_OUTPUT.'
    }

    It 'rejects run 41426389667, whose coverage line claims 110 patches its tool log never shows' {
        $env:AGENT_OUTPUT = Join-Path $TestDrive 'agent_output.json'
        [IO.File]::WriteAllText($env:AGENT_OUTPUT, $script:Run41426389667)
        $env:AGENT_SESSION_LOG = New-NamesOnlySessionLog
        $env:REVIEW_INPUT_MARKERS = (New-ReviewInputMarkers $script:Run41426389667Paths).Path
        { & (Join-Path $script:GuardDirectory 'Invoke-PrReReviewCoverageGuard.ps1') } | Should -Throw -ExpectedMessage '*0 of 110*'
    }
}

Describe 'Compiled re-review publication guard' {
    BeforeAll {
        Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1') -Force
        $script:Steps = Get-CompiledSteps
        $script:StepNames = [string[]]@($script:Steps | ForEach-Object Name)

        function Get-Step {
            param([string]$Name)

            $matching = @($script:Steps | Where-Object Name -ceq $Name)
            if ($matching.Count -ne 1) { throw "Expected one '$Name' step in safe_outputs; found $($matching.Count)." }
            return $matching[0]
        }

        function Invoke-CompiledGuard {
            param([string]$AgentOutputPath, [string]$SessionLogPath, [string]$MarkersPath, [string]$SdkOwnersPath = (Join-Path $TestDrive 'no-sdk-owners.json'))

            $guard = Get-Step 'Require complete re-review coverage before publishing'
            Get-StepProperty $guard 'shell' | Should -BeExactly 'pwsh'
            Get-StepProperty $guard 'run' | Should -BeExactly '|'
            $run = @((Get-YamlBlock $guard.Lines.ToArray() 'run: |' 8) | ForEach-Object Trim | Where-Object { $_ })
            $run | Should -Be @('./.github/workflows/pr-re-review/Invoke-PrReReviewGuard.ps1', './.github/workflows/pr-re-review/Invoke-PrReReviewCoverageGuard.ps1')
            $environment = Get-StepMapping $guard 'env'
            @($environment.Keys | Sort-Object) | Should -Be @('AGENT_OUTPUT', 'AGENT_SESSION_LOG', 'GH_TOKEN', 'PR_BASE_SHA', 'PR_HEAD_SHA', 'PR_NUMBER', 'PR_UPDATED_AT', 'REVIEW_INPUT_MARKERS', 'REVIEW_SDK_OWNERS')
            $environment['AGENT_OUTPUT'] | Should -BeExactly '${{ steps.setup-agent-output-env.outputs.GH_AW_AGENT_OUTPUT }}'
            $environment['AGENT_SESSION_LOG'] | Should -BeExactly '/tmp/gh-aw/agent-session.jsonl'
            $environment['REVIEW_INPUT_MARKERS'] | Should -BeExactly '${{ runner.temp }}/pr-re-review-input/markers.json'
            $environment['REVIEW_SDK_OWNERS'] | Should -BeExactly '${{ runner.temp }}/pr-re-review-input/sdk-owners.json'
            $environment['GH_TOKEN'] | Should -BeExactly '${{ github.token }}'
            $environment['PR_NUMBER'] | Should -BeExactly '${{ github.event.pull_request.number }}'
            $environment['PR_HEAD_SHA'] | Should -BeExactly '${{ github.event.pull_request.head.sha }}'
            $environment['PR_BASE_SHA'] | Should -BeExactly '${{ github.event.pull_request.base.sha }}'
            $environment['PR_UPDATED_AT'] | Should -BeExactly '${{ github.event.pull_request.updated_at }}'
            $values = $script:GuardEnvironment + @{ AGENT_OUTPUT = $AgentOutputPath; AGENT_SESSION_LOG = $SessionLogPath; REVIEW_INPUT_MARKERS = $MarkersPath; REVIEW_SDK_OWNERS = $SdkOwnersPath }
            $previous = @{}
            foreach ($entry in $values.GetEnumerator()) {
                $previous[$entry.Key] = [Environment]::GetEnvironmentVariable($entry.Key)
                [Environment]::SetEnvironmentVariable($entry.Key, $entry.Value)
            }
            Push-Location $script:RepoRoot
            try {
                & ([scriptblock]::Create($run -join "`n"))
            } finally {
                Pop-Location
                foreach ($entry in $previous.GetEnumerator()) {
                    [Environment]::SetEnvironmentVariable($entry.Key, $entry.Value)
                }
            }
        }
    }

    BeforeEach {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest { New-ThreadsPage -Opened (@('2026-11-01T00:00:00Z') * 64) -TotalCount 64 }
        Import-Module (Join-Path $script:GuardDirectory 'PrReReviewInput.psm1')
        Mock -ModuleName PrReReviewInput Invoke-PrReReviewGhApi { "{""head"":{""sha"":""$('a' * 40)""},""base"":{""sha"":""$('b' * 40)""}}" }
    }

    It 'checks out the publication guard from the export''s trusted ref, not a ref read from the artifact' {
        $checkout = Get-Step 'Checkout trusted re-review publication guard'
        (Get-StepMapping $checkout 'with')['ref'] | Should -BeExactly $script:TrustedHelpersRef
    }

    It 'checks out the guard without persisting credentials' {
        $checkout = Get-Step 'Checkout trusted re-review publication guard'
        Get-StepProperty $checkout 'uses' | Should -BeExactly 'actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1 # v7.0.1'
        $with = Get-StepMapping $checkout 'with'
        $with['ref'] | Should -BeExactly $script:TrustedHelpersRef
        $with['persist-credentials'] | Should -BeExactly 'false'
        $with['sparse-checkout'] | Should -BeExactly '.github/workflows/pr-re-review'
    }

    It 'publishes only when the guard''s helpers match the exported tree when <Label>' -ForEach @(
        @{ Label = 'they match'; Recorded = 'head'; Valid = $true }
        @{ Label = 'the helpers changed'; Recorded = 'b' * 40; Valid = $false }
        @{ Label = 'the recorded tree is malformed'; Recorded = 'main'; Valid = $false }
    ) {
        $verify = Get-Step 'Verify re-review helpers match the export'
        Get-StepProperty $verify 'shell' | Should -BeExactly 'pwsh'
        $script = [scriptblock]::Create(((Get-YamlBlock $verify.Lines.ToArray() 'run: |' 8) | ForEach-Object { $_.TrimStart() }) -join "`n")
        $previous = $env:RUNNER_TEMP
        Push-Location $script:RepoRoot
        try {
            $env:RUNNER_TEMP = Join-Path $TestDrive ([guid]::NewGuid())
            [void][IO.Directory]::CreateDirectory((Join-Path $env:RUNNER_TEMP 'pr-re-review-input'))
            $tree = if ($Recorded -eq 'head') { git rev-parse HEAD:.github/workflows/pr-re-review } else { $Recorded }
            [IO.File]::WriteAllText((Join-Path $env:RUNNER_TEMP 'pr-re-review-input' 'helpers-tree'), $tree)
            if ($Valid) {
                { & $script } | Should -Not -Throw
            } else {
                { & $script } | Should -Throw -ExpectedMessage '*helpers*'
            }
        } finally {
            Pop-Location
            $env:RUNNER_TEMP = $previous
        }
    }

    It 'downloads the exported-patch markers the agent job uploaded' {
        $download = Get-Step 'Download exported-patch markers'
        Get-StepProperty $download 'uses' | Should -BeExactly 'actions/download-artifact@9000827ccba6bdab643e8b6fd33ac0654aef8333 # v8.0.2'
        $with = Get-StepMapping $download 'with'
        $with['name'] | Should -BeExactly 'pr-re-review-input'
        $with['path'] | Should -BeExactly '${{ runner.temp }}/pr-re-review-input'
    }

    It 'reads the session log where gh-aw downloads the agent artifact' {
        $sessionLog = (Get-StepMapping (Get-Step 'Require complete re-review coverage before publishing') 'env')['AGENT_SESSION_LOG']
        $directory = $sessionLog.Substring(0, $sessionLog.LastIndexOf('/') + 1)
        $agentSteps = Get-CompiledSteps 'agent'
        $upload = @($agentSteps | Where-Object Name -ceq 'Upload agent artifacts')
        $upload.Count | Should -Be 1
        $uploadWith = Get-YamlBlock $upload[0].Lines.ToArray() 'with:' 8
        $uploadWith | Should -Contain '          name: agent'
        $paths = @((Get-YamlBlock $uploadWith 'path: |' 10) | ForEach-Object Trim | Where-Object { $_ })
        $paths | Should -Contain $sessionLog
        $logPaths = @($paths | Where-Object { $_ -cne '${{ env.GH_AW_OTEL_METRICS == ''true'' && ''/tmp/gh-aw/otel-metrics.jsonl'' || '''' }}' })
        @($logPaths | Where-Object { !$_.StartsWith($directory, [StringComparison]::Ordinal) }) | Should -BeNullOrEmpty
        $download = Get-StepMapping (Get-Step 'Download agent output artifact') 'with'
        $download['pattern'].Trim('"') -split '[{},]' | Should -Contain 'agent'
        $download['path'] | Should -BeExactly $directory
    }

    It 'grants the publishing job read access for that checkout' {
        $permissions = (Get-YamlBlock (Get-CompiledJob) 'permissions:' 4) -replace '\s+#.*$', ''
        $permissions | Should -Contain '      contents: read'
        $permissions | Should -Contain '      pull-requests: write'
    }

    It 'runs after the agent output and markers are in place and before anything is published' {
        $located = [array]::IndexOf($script:StepNames, 'Setup agent output environment variable')
        $markers = [array]::IndexOf($script:StepNames, 'Download exported-patch markers')
        $checkout = [array]::IndexOf($script:StepNames, 'Checkout trusted re-review publication guard')
        $verify = [array]::IndexOf($script:StepNames, 'Verify re-review helpers match the export')
        $guard = [array]::IndexOf($script:StepNames, 'Require complete re-review coverage before publishing')
        $publish = [array]::IndexOf($script:StepNames, 'Process Safe Outputs')
        $located | Should -BeGreaterOrEqual 0
        $markers | Should -BeGreaterThan $located
        $checkout | Should -BeGreaterThan $markers
        $verify | Should -BeGreaterThan $checkout
        $guard | Should -BeGreaterThan $verify
        $publish | Should -BeGreaterThan $guard
    }

    It '<Name> has no condition or continue-on-error that could bypass a failed guard' -ForEach @(
        @{ Name = 'Download exported-patch markers' }
        @{ Name = 'Checkout trusted re-review publication guard' }
        @{ Name = 'Verify re-review helpers match the export' }
        @{ Name = 'Process Safe Outputs' }
    ) {
        $step = Get-Step $Name
        Get-StepProperty $step 'if' | Should -BeNullOrEmpty
        Get-StepProperty $step 'continue-on-error' | Should -BeNullOrEmpty
    }

    It 'skips the live guard only for a replay, whose safe outputs are staged so nothing is published' {
        $guard = Get-Step 'Require complete re-review coverage before publishing'
        Get-StepProperty $guard 'if' | Should -BeExactly "github.event_name != 'workflow_dispatch'"
        Get-StepProperty $guard 'continue-on-error' | Should -BeNullOrEmpty
        (Get-StepMapping (Get-Step 'Process Safe Outputs') 'env')['GH_AW_SAFE_OUTPUTS_STAGED'] | Should -BeExactly "`${{ github.event_name == 'workflow_dispatch' }}"
        Test-PrReReviewReplayStaged (Join-Path $script:RepoRoot '.github' 'workflows' 'pr-re-review.lock.yml') | Should -BeTrue
    }

    It 'keeps threat detection and its publication gate without detection-tracking issue writes' {
        $conclusion = (Get-CompiledJob 'conclusion') -join "`n"
        $conclusion | Should -Not -Match 'handle_detection_runs\.cjs|id: detection_runs'
        (Get-CompiledJob 'detection') -join "`n" | Should -Match 'detection_conclusion:'
        (Get-CompiledJob) -join "`n" | Should -Match "needs\.detection\.result == 'success'"
    }

    It 'lets Process Safe Outputs mention the .NET SDK owners, whom gh-aw would otherwise escape' {
        Import-Module (Join-Path $PSScriptRoot 'PrReReviewInput.psm1') -Force
        $config = ConvertFrom-Json (ConvertFrom-Json (Get-StepMapping (Get-Step 'Process Safe Outputs') 'env')['GH_AW_SAFE_OUTPUTS_HANDLER_CONFIG'])
        @($config.mentions.allowed) | Should -Be @(Get-PrReReviewSdkOwners)
    }

    It 'evaluates a replay only on workflow_dispatch, before the live guard and anything is published' {
        $replay = Get-Step 'Evaluate the replayed re-review'
        Get-StepProperty $replay 'if' | Should -BeExactly "github.event_name == 'workflow_dispatch'"
        Get-StepProperty $replay 'continue-on-error' | Should -BeNullOrEmpty
        Get-StepProperty $replay 'shell' | Should -BeExactly 'pwsh'
        Get-StepProperty $replay 'run' | Should -BeExactly './.github/workflows/pr-re-review/Invoke-PrReReviewReplayGuard.ps1'
        $environment = Get-StepMapping $replay 'env'
        $environment['REVIEW_REPLAY'] | Should -BeExactly '${{ runner.temp }}/pr-re-review-input/replay.json'
        $environment['REVIEW_WORKFLOW_LOCK'] | Should -BeExactly '${{ github.workspace }}/.github/workflows/pr-re-review.lock.yml'
        $upload = Get-Step 'Upload replay result'
        Get-StepProperty $upload 'if' | Should -BeExactly '${{ !cancelled() && github.event_name == ''workflow_dispatch'' }}'
        (Get-StepMapping $upload 'with')['path'] | Should -BeExactly ($environment['REVIEW_REPLAY_RESULT'] -replace '/[^/]+$')
        $order = @('Verify re-review helpers match the export', 'Evaluate the replayed re-review', 'Upload replay result', 'Require complete re-review coverage before publishing', 'Process Safe Outputs') |
            ForEach-Object { [array]::IndexOf($script:StepNames, $_) }
        for ($i = 1; $i -lt $order.Count; $i++) { $order[$i] | Should -BeGreaterThan $order[$i - 1] }
    }

    It 'blocks run 40400877253 when the compiled step runs the guard' {
        $path = Join-Path $TestDrive 'agent_output.json'
        [IO.File]::WriteAllText($path, $script:Run40400877253)
        $markers = New-ReviewInputMarkers @('src/Client.cs')
        { Invoke-CompiledGuard $path (New-NamesOnlySessionLog) $markers.Path } | Should -Throw -ExpectedMessage '*exactly one Coverage line*'
    }

    It 'blocks run 41426389667 when the compiled step runs the guard' {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest { New-ThreadsPage -Opened (@('2026-11-01T00:00:00Z') * 16) -TotalCount 16 -ChangedFiles 110 }
        $path = Join-Path $TestDrive 'agent_output.json'
        [IO.File]::WriteAllText($path, $script:Run41426389667)
        $markers = New-ReviewInputMarkers $script:Run41426389667Paths
        { Invoke-CompiledGuard $path (New-NamesOnlySessionLog) $markers.Path } | Should -Throw -ExpectedMessage '*0 of 110*'
    }

    It 'blocks a stale head when the compiled step runs the guard' {
        Mock -ModuleName PrReReviewInput Invoke-PrReReviewGhApi { "{""head"":{""sha"":""$('c' * 40)""},""base"":{""sha"":""$('b' * 40)""}}" }
        $path = Join-Path $TestDrive 'stale-agent-output.json'
        $output = New-AgentOutput @(New-Review "Re-review of head abc1234.`n`n$script:Complete`n`nNo new findings.")
        [IO.File]::WriteAllText($path, (ConvertTo-Json -InputObject $output -Depth 10 -Compress))
        $markers = New-ReviewInputMarkers @('src/Client.cs')
        $log = New-SessionLog @((New-ToolResult (New-PatchRead $markers.Files[0])))
        { Invoke-CompiledGuard $path $log $markers.Path } | Should -Throw -ExpectedMessage '*head*base*'
        Assert-MockCalled Invoke-PrReReviewGhApi -ModuleName PrReReviewInput -Times 1 -Exactly -ParameterFilter { $Arguments -contains 'repos/Azure/azure-sdk-for-net/pulls/63126' }
    }

    It 'passes a complete re-review when the compiled step runs the guard' {
        $path = Join-Path $TestDrive 'agent_output.json'
        $output = New-AgentOutput @(New-Review "Re-review of head abc1234.`n`n$script:Complete`n`nNo new findings.")
        [IO.File]::WriteAllText($path, (ConvertTo-Json -InputObject $output -Depth 10 -Compress))
        $markers = New-ReviewInputMarkers @('src/Client.cs', 'CHANGELOG.md')
        $log = New-SessionLog @((New-ToolResult "$(New-PatchRead $markers.Files[0])`n$(New-PatchRead $markers.Files[1])"))
        { Invoke-CompiledGuard $path $log $markers.Path } | Should -Not -Throw
        Assert-MockCalled Invoke-PrReReviewGhApi -ModuleName PrReReviewInput -Times 1 -Exactly -ParameterFilter { $Arguments -contains 'repos/Azure/azure-sdk-for-net/pulls/63126' }
    }

    It 'blocks a review whose changed-file total does not match GitHub when the compiled step runs the guard' {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest { New-ThreadsPage -Opened (@('2026-11-01T00:00:00Z') * 64) -TotalCount 64 -ChangedFiles 33 }
        $path = Join-Path $TestDrive 'agent_output.json'
        $output = New-AgentOutput @(New-Review "Re-review of head abc1234.`n`n$script:Complete`n`nNo new findings.")
        [IO.File]::WriteAllText($path, (ConvertTo-Json -InputObject $output -Depth 10 -Compress))
        { Invoke-CompiledGuard $path } | Should -Throw -ExpectedMessage '*changed files*'
    }

    It 'blocks a re-raise of a re-raise that leaves out a .NET SDK owner when the compiled step runs the guard' {
        Mock -ModuleName PrReReviewGuard Invoke-WebRequest {
            New-ThreadsPage -TotalCount 2 -ChangedFiles 1 -Opened @(
                @{ databaseId = 101; body = '🟡 Check the response for null.'; publishedAt = '2026-11-01T00:00:00Z'; pullRequestReview = @{ submittedAt = '2026-11-01T00:00:00Z' } }
                @{ databaseId = 201; body = "Re-raising https://github.com/Azure/azure-sdk-for-net/pull/63126#discussion_r101`n🟡 Still missing."; publishedAt = '2026-11-02T00:00:00Z'; pullRequestReview = @{ submittedAt = '2026-11-02T00:00:00Z' } }
            )
        }
        $path = Join-Path $TestDrive 'reraise-agent-output.json'
        $output = New-AgentOutput @(
            @{ type = 'create_pull_request_review_comment'; path = 'src/Client.cs'; line = 10; body = "Re-raising https://github.com/Azure/azure-sdk-for-net/pull/63126#discussion_r201`n🟡 Still missing. @JonathanGiles, could you weigh in?" }
            (New-Review "Re-review of head abc1234.`n`nCoverage: 2/2 threads fetched, 0/0 unresolved threads verified, 1/1 changed files reviewed")
        )
        [IO.File]::WriteAllText($path, (ConvertTo-Json -InputObject $output -Depth 10 -Compress))
        $markers = New-ReviewInputMarkers @('src/Client.cs')
        $log = New-SessionLog @((New-ToolResult (New-PatchRead $markers.Files[0])))
        $sdkOwners = Join-Path $TestDrive 'sdk-owners.json'
        [IO.File]::WriteAllText($sdkOwners, '["JonathanGiles","ArthurMa1978"]')
        { Invoke-CompiledGuard $path $log $markers.Path $sdkOwners } | Should -Throw -ExpectedMessage '*@ArthurMa1978*'
    }
}

Describe 'Compiled re-review input export' {
    BeforeAll {
        $script:AgentSteps = Get-CompiledSteps 'agent'
        $script:AgentStepNames = [string[]]@($script:AgentSteps | ForEach-Object Name)

        function Get-AgentStep {
            param([string]$Name)

            $matching = @($script:AgentSteps | Where-Object Name -ceq $Name)
            if ($matching.Count -ne 1) { throw "Expected one '$Name' step in agent; found $($matching.Count)." }
            return $matching[0]
        }
    }

    It 'exports with the trusted helpers, then hides the markers before the agent starts' {
        $order = @(
            'Restore agent config folders from base branch'
            'Checkout trusted re-review helpers'
            'Export changed-file patches for the re-review'
            'Upload exported-patch markers'
            'Remove exported-patch markers from the runner'
            'Start MCP Gateway'
            'Execute GitHub Copilot CLI'
        ) | ForEach-Object { [array]::IndexOf($script:AgentStepNames, $_) }
        $order[0] | Should -BeGreaterOrEqual 0
        for ($i = 1; $i -lt $order.Count; $i++) { $order[$i] | Should -BeGreaterThan $order[$i - 1] }
    }

    It 'checks out the helpers from a ref the pull request cannot change, not the stale base.sha snapshot' {
        $checkout = Get-AgentStep 'Checkout trusted re-review helpers'
        Get-StepProperty $checkout 'uses' | Should -BeExactly 'actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1 # v7.0.1'
        $with = Get-StepMapping $checkout 'with'
        $with['ref'] | Should -BeExactly $script:TrustedHelpersRef
        $with['path'] | Should -BeExactly '.pr-re-review-helpers'
        $with['persist-credentials'] | Should -BeExactly 'false'
        $with['sparse-checkout'] | Should -BeExactly '.github/workflows/pr-re-review'
    }

    It 'writes the patches where the agent reads them and the markers where the guard downloads them' {
        $export = Get-AgentStep 'Export changed-file patches for the re-review'
        Get-StepProperty $export 'shell' | Should -BeExactly 'pwsh'
        Get-StepProperty $export 'run' | Should -BeExactly '|'
        $run = $export.Lines -join "`n"
        $run | Should -Match 'base branch does not contain the re-review exporter'
        $run | Should -Match '\./\.pr-re-review-helpers/\.github/workflows/pr-re-review/Invoke-PrReReviewInputExport\.ps1'
        $run | Should -Not -Match '(?m)^\s+\./\.github/workflows/pr-re-review/Invoke-PrReReviewInputExport\.ps1$'
        $run | Should -Match 'rev-parse HEAD:\.github/workflows/pr-re-review'
        $run | Should -Match 'pr-re-review-input/helpers-tree'
        $environment = Get-StepMapping $export 'env'
        $environment['GH_TOKEN'] | Should -BeExactly '${{ github.token }}'
        $environment['PR_NUMBER'] | Should -BeExactly '${{ github.event.pull_request.number }}'
        $environment['PR_HEAD_SHA'] | Should -BeExactly '${{ github.event.pull_request.head.sha }}'
        $environment['PR_BASE_SHA'] | Should -BeExactly '${{ github.event.pull_request.base.sha }}'
        $environment['REVIEW_INPUT_DIR'] | Should -BeExactly '/tmp/gh-aw/pr-review-input'
        $environment['REVIEW_INPUT_MARKERS'] | Should -BeExactly '${{ runner.temp }}/pr-re-review-input/markers.json'

        $upload = Get-AgentStep 'Upload exported-patch markers'
        Get-StepProperty $upload 'uses' | Should -BeExactly 'actions/upload-artifact@cf430e030ddbb5b0abf93d22962f4752f3646cd9 # v7.0.2'
        $with = Get-StepMapping $upload 'with'
        $with['name'] | Should -BeExactly 'pr-re-review-input'
        $with['path'] | Should -BeExactly '${{ runner.temp }}/pr-re-review-input'
        $with['if-no-files-found'] | Should -BeExactly 'error'

        Get-StepProperty (Get-AgentStep 'Remove exported-patch markers from the runner') 'run' | Should -BeExactly 'rm -rf "${RUNNER_TEMP}/pr-re-review-input"'
    }

    It 'exports the patches inside the agent sandbox mounts and keeps the markers outside them' {
        $execute = (Get-AgentStep 'Execute GitHub Copilot CLI').Lines -join "`n"
        $mounts = @([regex]::Matches($execute, '--mount "?([^":\s]+):([^":\s]+):r[ow]') | ForEach-Object { $_.Groups[2].Value.TrimEnd('/') + '/' })
        $mounts | Should -Contain '/tmp/gh-aw/'
        $environment = Get-StepMapping (Get-AgentStep 'Export changed-file patches for the re-review') 'env'
        $inputDirectory = $environment['REVIEW_INPUT_DIR'].Replace('${{ runner.temp }}', '${RUNNER_TEMP}') + '/'
        $markers = $environment['REVIEW_INPUT_MARKERS'].Replace('${{ runner.temp }}', '${RUNNER_TEMP}')
        $markersDirectory = $markers.Substring(0, $markers.LastIndexOf('/') + 1)
        @($mounts | Where-Object { $inputDirectory.StartsWith($_, [StringComparison]::Ordinal) }).Count | Should -BeGreaterThan 0
        @($mounts | Where-Object { $markersDirectory.StartsWith($_, [StringComparison]::Ordinal) }).Count | Should -Be 0
    }

    It 'stages the read-coverage check and the markers outside the sandbox before removing the markers' {
        $stage = [array]::IndexOf($script:AgentStepNames, 'Stage the read-coverage check outside the agent sandbox')
        $stage | Should -BeGreaterThan ([array]::IndexOf($script:AgentStepNames, 'Upload exported-patch markers'))
        $stage | Should -BeLessThan ([array]::IndexOf($script:AgentStepNames, 'Remove exported-patch markers from the runner'))
        $run = (Get-AgentStep 'Stage the read-coverage check outside the agent sandbox').Lines -join "`n"
        $run | Should -Match '\./\.pr-re-review-helpers/\.github/workflows/pr-re-review'
        $run | Should -Match 'Invoke-PrReReviewReadCheck\.ps1'
        $run | Should -Match 'PrReReviewGuard\.psm1'
        $run | Should -Match '\$env:RUNNER_TEMP/pr-re-review-input/markers\.json'
        $run | Should -Match '\$env:RUNNER_TEMP/pr-re-review-read-check'
        $execute = (Get-AgentStep 'Execute GitHub Copilot CLI').Lines -join "`n"
        $mounts = @([regex]::Matches($execute, '--mount "?([^":\s]+):([^":\s]+):r[ow]') | ForEach-Object { $_.Groups[2].Value.TrimEnd('/') + '/' })
        @($mounts | Where-Object { '${RUNNER_TEMP}/pr-re-review-read-check/'.StartsWith($_, [StringComparison]::Ordinal) }).Count | Should -Be 0
    }

    # The tool runs on the runner, outside the sandbox, so it must not run anything the agent can edit in the workspace.
    It 'runs check_read_coverage from the staged copy, against the sandbox''s session state' {
        $frontmatter = ([IO.File]::ReadAllText((Join-Path $script:GuardDirectory '..' 'pr-re-review.md')) -split '(?m)^---\s*$', 3)[1]
        $tool = [regex]::Match($frontmatter, '(?ms)^mcp-scripts:\s*\n  check_read_coverage:\s*\n((?:    .*\n|\s*\n)+)').Groups[1].Value
        $tool | Should -Match '\$RUNNER_TEMP/pr-re-review-read-check/Invoke-PrReReviewReadCheck\.ps1'
        $tool | Should -Match 'pwsh -NoProfile -NonInteractive -File'
        $tool | Should -Not -Match 'pr-re-review-helpers|GITHUB_WORKSPACE'
        $execute = (Get-AgentStep 'Execute GitHub Copilot CLI').Lines -join "`n"
        $sessionState = [regex]::Match($execute, '--session-state-dir (\S+)').Groups[1].Value
        $sessionState | Should -Not -BeNullOrEmpty
        [regex]::Match($tool, '(?m)^\s+AGENT_SESSION_STATE: (\S+)\s*$').Groups[1].Value | Should -BeExactly $sessionState
    }

    It '<Name> has no condition or continue-on-error that would start the agent without it' -ForEach @(
        @{ Name = 'Checkout trusted re-review helpers' }
        @{ Name = 'Export changed-file patches for the re-review' }
        @{ Name = 'Upload exported-patch markers' }
        @{ Name = 'Remove exported-patch markers from the runner' }
    ) {
        $step = Get-AgentStep $Name
        Get-StepProperty $step 'if' | Should -BeNullOrEmpty
        Get-StepProperty $step 'continue-on-error' | Should -BeNullOrEmpty
    }
}

Describe 'Compiled re-review size gate' {
    BeforeAll {
        $script:GateSteps = Get-CompiledSteps 'size_gate'

        function Get-GateStep {
            param([string]$Name)

            $matching = @($script:GateSteps | Where-Object Name -ceq $Name)
            if ($matching.Count -ne 1) { throw "Expected one '$Name' step in size_gate; found $($matching.Count)." }
            return $matching[0]
        }
    }

    It 'holds the agent job until the size gate has measured the read set' {
        $needs = Get-YamlBlock (Get-CompiledJob 'agent') 'needs:' 4
        $needs | Should -Contain '      - size_gate'
    }

    It 'gives the agent job time to set up and upload beyond the agentic step''s limit' {
        $jobMinutes = [regex]::Match((Get-CompiledJob 'agent') -join "`n", '(?m)^    timeout-minutes: (\d+)$').Groups[1].Value
        $steps = Get-CompiledSteps 'agent'
        $step = @($steps | Where-Object Name -ceq 'Execute GitHub Copilot CLI')
        $step.Count | Should -Be 1
        $stepMinutes = Get-StepProperty $step[0] 'timeout-minutes'
        $jobMinutes | Should -Not -BeNullOrEmpty
        $stepMinutes | Should -Not -BeNullOrEmpty
        # Setup before the agentic step takes about 2 minutes, and the uploads after it under 1.
        [int]$jobMinutes | Should -BeGreaterOrEqual ([int]$stepMinutes + 5)
    }

    It 'measures the pull request the agent job exports, with the trusted helpers and read-only access' {
        $checkout = Get-GateStep 'Checkout trusted re-review helpers'
        Get-StepProperty $checkout 'uses' | Should -BeExactly 'actions/checkout@3d3c42e5aac5ba805825da76410c181273ba90b1 # v7.0.1'
        $with = Get-StepMapping $checkout 'with'
        $with['ref'] | Should -BeExactly $script:TrustedHelpersRef
        $with['path'] | Should -BeExactly '.pr-re-review-helpers'
        $with['persist-credentials'] | Should -BeExactly 'false'
        $with['sparse-checkout'] | Should -BeExactly '.github/workflows/pr-re-review'

        $measure = Get-GateStep 'Measure the re-review read set'
        Get-StepProperty $measure 'id' | Should -BeExactly 'measure'
        Get-StepProperty $measure 'shell' | Should -BeExactly 'pwsh'
        ($measure.Lines -join "`n") | Should -Match '\./\.pr-re-review-helpers/\.github/workflows/pr-re-review/Invoke-PrReReviewSizeGate\.ps1'
        $environment = Get-StepMapping $measure 'env'
        $agentSteps = Get-CompiledSteps 'agent'
        $export = Get-StepMapping (@($agentSteps | Where-Object Name -ceq 'Export changed-file patches for the re-review')[0]) 'env'
        foreach ($name in 'GH_TOKEN', 'PR_NUMBER', 'PR_HEAD_SHA', 'PR_BASE_SHA', 'REPLAY_PULL_REQUEST', 'REPLAY_HEAD_SHA', 'REPLAY_BASE_SHA', 'REPLAY_HISTORY_CUTOFF') {
            $environment[$name] | Should -BeExactly $export[$name] -Because "the gate must measure what the agent job exports ($name)"
        }

        $permissions = (Get-YamlBlock (Get-CompiledJob 'size_gate') 'permissions:' 4) -replace '\s+#.*$', ''
        foreach ($scope in 'contents', 'issues', 'pull-requests') { $permissions | Should -Contain "      ${scope}: read" }
        @($permissions | Where-Object { $_ -match ': write$' }) | Should -BeNullOrEmpty
    }

    It 'lets the re-review run without a limit when the base branch predates the size gate' {
        $run = (Get-YamlBlock (Get-GateStep 'Measure the re-review read set').Lines.ToArray() 'run: |' 8) -join "`n"
        $previous = $env:GITHUB_OUTPUT
        $env:GITHUB_OUTPUT = Join-Path $TestDrive "output-$([guid]::NewGuid())"
        Push-Location $TestDrive
        try {
            & ([scriptblock]::Create($run))
            Get-Content $env:GITHUB_OUTPUT | Should -Be @('within_cap=true')
        } finally {
            Pop-Location
            $env:GITHUB_OUTPUT = $previous
        }
    }

    It 'asks the trusted helpers'' ready gate, and skips a pull request marked ready when they predate it (<Label>)' -ForEach @(
        @{ Label = 'gate deployed'; Deployed = $true; Output = 'review=true' }
        @{ Label = 'gate missing'; Deployed = $false; Output = 'review=false' }
    ) {
        $run = (Get-YamlBlock (Get-GateStep 'Check whether a pull request marked ready needs a re-review').Lines.ToArray() 'run: |' 8) -join "`n"
        $root = Join-Path $TestDrive ([guid]::NewGuid())
        $gate = Join-Path $root '.pr-re-review-helpers' '.github' 'workflows' 'pr-re-review' 'Invoke-PrReReviewReadyGate.ps1'
        [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($gate))
        if ($Deployed) {
            [IO.File]::WriteAllText($gate, 'Add-Content -LiteralPath $env:GITHUB_OUTPUT -Value ''review=true''')
        }
        $previous = $env:GITHUB_OUTPUT
        $env:GITHUB_OUTPUT = Join-Path $TestDrive "output-$([guid]::NewGuid())"
        Push-Location $root
        try {
            & ([scriptblock]::Create($run))
            Get-Content $env:GITHUB_OUTPUT | Should -Be @($Output)
        } finally {
            Pop-Location
            $env:GITHUB_OUTPUT = $previous
        }
    }
}

Describe 'Re-review prompt' {
    BeforeAll {
        Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1') -Force
        $script:Frontmatter, $script:PromptBody = ([IO.File]::ReadAllText((Join-Path $script:GuardDirectory '..' 'pr-re-review.md')) -split '(?m)^---\s*$', 3)[1, 2]
        $script:Step4 = [regex]::Match($script:PromptBody, '(?ms)^## Step 4\b.*?(?=^## |\z)').Value
    }

    It 'asks for the exact coverage line the guard enforces' {
        $prompt = [IO.File]::ReadAllText((Join-Path $script:GuardDirectory '..' 'pr-re-review.md'))
        $prompt.Contains((Get-PrReReviewCoverageTemplate), [StringComparison]::Ordinal) | Should -BeTrue
    }

    # gh-aw v0.92.0 evaluates a {{#if}} condition before it substitutes the condition's value, so the block is always kept.
    It 'uses no {{#if}} blocks' {
        $script:PromptBody | Should -Not -Match '\{\{#if\b'
    }

    It 'accepts that coverage line once every placeholder is a matching count' {
        $line = (Get-PrReReviewCoverageTemplate) -replace '<fetched>|<total>', '7' -replace '<verified>|<unresolved>', '3' -replace '<reviewed>|<changed>', '12'
        { Assert-PrReReviewOutput (New-AgentOutput @(New-Review "Done.`n`n$line")) } | Should -Not -Throw
    }

    It 'reads GitHub through the MCP tools, not the unauthenticated gh CLI' {
        $script:PromptBody | Should -Not -Match '\bgh\s+(?:pr\s+(?:diff|view)|api\s+graphql)\b'
        $script:PromptBody | Should -Match '\bpull_request_read\b'
    }

    It 'uses offline pinned source for context and omitted listings, never a gateway ref or current main' {
        $step1 = [regex]::Match($script:PromptBody, '(?ms)^## Step 1\b.*?(?=^## |\z)').Value
        $step1 | Should -Match 'source\.json'
        $step1 | Should -Match 'source\.git show ''refs/review/head:'
        $step1 | Should -Match 'refs/review/base'
        $step1 | Should -Match 'every target framework''s API listing'
        $step1 | Should -Match 'Do not use `get_file_contents`, raw URLs, or network Git commands'
        $step1 | Should -Match 'required context cannot be read, call `report_incomplete`'
        [regex]::Matches($script:PromptBody, '\bget_file_contents\b').Count | Should -Be 1
        $script:PromptBody | Should -Match 'Read source only from the exported head and base trees'
    }

    It 'discloses filtered conversation comments and reviews even when their requests succeed' {
        $step1 = [regex]::Match($script:PromptBody, '(?ms)^## Step 1\b.*?(?=^## |\z)').Value
        $step1 | Should -Match 'Inspect every `get_comments` and `get_reviews` response.*including successful responses'
        $step1 | Should -Match 'record every item identifier named by each notice'
        $step1 | Should -Match "Record every withheld comment's identifier and link"
        $step1 | Should -Match 'not missing review-thread history from `get_review_comments`, other tool errors, or unread changed files'
        $script:Step4 | Should -Match 'except integrity-filtered `get_comments` and `get_reviews` items disclosed'
        $script:Step4 | Should -Match 'Every item identifier named by `\[Filtered\] \.\.\. removed` notices'
        $script:Step4 | Should -Match 'Every withheld comment identifier and link from `conversation-comments\.json`'
        $script:Step4 | Should -Match 'unread items'' concerns were not verified'
        $script:Step4 | Should -Match 'Step 3 read every changed file''s `readFiles` in full and reviewed it'
    }

    It 'continues filtered pagination without single-comment retries or treating withheld items as the end' {
        $step1 = [regex]::Match($script:PromptBody, '(?ms)^## Step 1\b.*?(?=^## |\z)').Value
        $step1 | Should -Match 'Do not retry one comment per page, bypass the filter, or trust additional authors'
        $step1 | Should -Match 'Keep paging both methods with the same `perPage`'
        $step1 | Should -Match 'continue until a successful empty page with no filtering notice'
        $step1 | Should -Match 'integrity-policy error.*\n.*continue to the next page|integrity-policy error.*continue to the next page'
        $step1 | Should -Not -Match 'originalPerPage|perPage: 1`'
        $script:Step4 | Should -Match 'integrity-blocked requests without identifiers'
    }

    It 'gives the agent no tool to resolve review threads, because its token cannot resolve them' {
        $script:Frontmatter | Should -Not -Match '(?m)^\s*resolve-pull-request-review-thread:'
        $script:PromptBody | Should -Not -Match 'resolve_pull_request_review_thread'
        [IO.File]::ReadAllText((Join-Path $script:GuardDirectory '..' 'pr-re-review.lock.yml')) | Should -Not -Match 'resolve_pull_request_review_thread'
    }

    It 'asks the author to resolve a thread it confirms is fixed, without repeating itself' {
        $step2 = [regex]::Match($script:PromptBody, '(?ms)^## Step 2\b.*?(?=^## |\z)').Value
        $step2 | Should -Match "(?i)\bask the pull request's author to resolve the thread\b"
        $step2 | Should -Match "(?i)\byou can't resolve threads\b"
        $step2 | Should -Match "(?i)\balready confirmed it\b.*\bdon't reply again\b"
    }

    It 'points the agent at the patches the export step writes instead of get_files' {
        $steps = Get-CompiledSteps 'agent'
        $export = @($steps | Where-Object Name -ceq 'Export changed-file patches for the re-review')
        $export.Count | Should -Be 1
        $directory = (Get-StepMapping $export[0] 'env')['REVIEW_INPUT_DIR']
        $script:PromptBody.Contains("$directory/", [StringComparison]::Ordinal) | Should -BeTrue
        $script:PromptBody | Should -Not -Match '\bget_files\b'
    }

    # issue_read get_comments is blocked whenever the integrity filter rejects one comment's author, so the export step reads them.
    It 'reads the conversation comments the export step writes, with issue_read only as a fallback without them' {
        $step1 = [regex]::Match($script:PromptBody, '(?ms)^## Step 1\b.*?(?=^## |\z)').Value
        $step1 | Should -Match '`conversation-comments\.json`'
        $step1 | Should -Match '(?i)\bif (?:it|the file|`conversation-comments\.json`) is missing\b[^\n]*\bissue_read\b'
        $script:PromptBody | Should -Not -Match 'issue-comments\.json'
        $script:Step4 | Should -Not -Match '(?i)page of conversation comments'
    }

    It 'instructs the agent to recover spilled parts in a single successful tool result' {
        $script:PromptBody | Should -Match '(?i)reread each affected part individually'
        $script:PromptBody | Should -Match '(?i)single successful tool result'
        $script:PromptBody | Should -Match '(?i)cannot.*single successful tool result.*report_incomplete'
    }

    It 'tells the agent to read parts whole in small batches, never through a filter' {
        $step3 = [regex]::Match($script:PromptBody, '(?ms)^## Step 3\b.*?(?=^## |\z)').Value
        $step3 | Should -Match '(?i)plain `cat`, at most four parts per command'
        $step3 | Should -Match '(?i)never pipe them through `grep`, `cut`, `tail`, or any other filter'
        $step3 | Should -Match '(?i)generated files such as compiled `\*\.lock\.yml`'
    }

    It 'requires recovery from clipped long lines and reconciles actual reads before claiming coverage' {
        $step3 = [regex]::Match($script:PromptBody, '(?ms)^## Step 3\b.*?(?=^## |\z)').Value
        $step3 | Should -Match 'cut -c1-3000.*even when the command succeeds and the end marker remains visible'
        $step3 | Should -Match 'reread that entire part with plain `cat`, one part per command'
        $script:Step4 | Should -Match 'reconcile every `readFiles` entry in `files.json` with a successful, complete, unfiltered tool result'
        $script:Step4 | Should -Match 'submit only after it reports that every part appears complete'
    }

    It 'routes <Area> to the changelog rule even when the changelog is unchanged' -ForEach @(
        @{ Area = '`api/*.cs`, new or changed `public`/`protected` API' }
        @{ Area = 'Client or model implementation under `src/**`' }
    ) {
        $skill = [IO.File]::ReadAllLines((Join-Path $script:RepoRoot '.github/skills/code-review/SKILL.md'))
        $row = @($skill | Where-Object { $_.StartsWith("| $Area |", [StringComparison]::Ordinal) })
        $row.Count | Should -Be 1
        $row[0] | Should -Match 'Packaging, Versioning, Dependencies'
    }

    It 'pages review threads with the get_review_comments cursor' {
        $script:PromptBody | Should -Match '\bget_review_comments\b'
        $script:PromptBody | Should -Match '`after`'
    }

    It 'states the same time limit as timeout-minutes' {
        $minutes = [regex]::Match($script:Frontmatter, '(?m)^timeout-minutes:\s*(\d+)\s*$').Groups[1].Value
        $minutes | Should -Not -BeNullOrEmpty
        $stated = @([regex]::Matches($script:PromptBody, '\b(\d+)[- ]minutes?\b') | ForEach-Object { $_.Groups[1].Value })
        $stated | Should -Not -BeNullOrEmpty
        $stated | Select-Object -Unique | Should -Be $minutes
    }

    It 'has the agent run check_read_coverage before submitting and reread what it lists' {
        $script:Step4 | Should -Match 'Before submitting, call `check_read_coverage`'
        $script:Step4 | Should -Match '(?i)\bcall it again\b'
        $script:Step4 | Should -Match '(?i)\bunavailable\b'
    }

    It 'reserves report_incomplete for failures that happen, not a size estimate' {
        $script:Step4 | Should -Match '\breport_incomplete\b'
        $script:Step4 | Should -Match '(?i)\bestimate\b'
        $script:Step4 | Should -Match '(?i)\blist the files you reviewed\b'
    }
}
