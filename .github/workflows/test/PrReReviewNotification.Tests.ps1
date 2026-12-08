#Requires -Version 7.5
#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '5.3.3' }

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    $script:Source = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '..' 'pr-re-review.md'))
    $script:Lock = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '..' 'pr-re-review.lock.yml'))
    $script:Head = 'a' * 40
    $script:Base = 'b' * 40

    function Get-NotificationJob {
        param([string]$Name, [string]$Text = $script:Source)

        $match = [regex]::Match($Text, "(?ms)^  $([regex]::Escape($Name)):\r?\n(.*?)(?=^  [a-z_]+:|^[^ #\r\n]|\z)")
        if (!$match.Success) { throw "Missing $Name job." }
        return $match.Groups[1].Value
    }

    function Get-NotificationScript {
        param([string]$Name = 'notify_manual_review', [string]$Text = $script:Source)

        $match = [regex]::Match((Get-NotificationJob $Name $Text), '(?m)^ {10}script: \|\r?\n((?: {12}.*\r?\n|\r?\n)+)')
        if (!$match.Success) { throw "Missing $Name script." }
        return (($match.Groups[1].Value -split '\r?\n' | ForEach-Object { if ($_.StartsWith('            ')) { $_.Substring(12) } else { $_ } }) -join "`n").TrimEnd()
    }

    function Invoke-NotificationScript {
        param([hashtable]$Options = @{})

        $job = if ($Options.resolveTarget) { 'resolve_notification_target' } elseif ($Options.completed) { 'update_manual_review' } elseif ($Options.detectionFailure) { 'notify_detection_failure' } elseif ($Options.ContainsKey('oversized') -and $Options.oversized) { 'notify_oversized_review' } else { 'notify_manual_review' }
        $text = if ($Options.detectionFailure -or $Options.resolveTarget) { [IO.File]::ReadAllText((Join-Path $PSScriptRoot '..' 'pr-re-review-detection-notification.yml')) } else { $script:Source }
        $inputJson = ConvertTo-Json -Depth 30 -Compress -InputObject @{ script = (Get-NotificationScript $job $text); options = $Options }
        $runner = @'
const fs = require('fs');
const vm = require('vm');
const { script, options } = JSON.parse(fs.readFileSync(0, 'utf8'));
const head = 'a'.repeat(40), base = 'b'.repeat(40);
const { oversized = false, reviewBlocked = false, output = { items: [{ type: 'report_incomplete' }], errors: [] }, outputTypes = 'report_incomplete', artifactFails = false, pr = { state: 'open', draft: false, head: { sha: head, repo: { full_name: 'Azure/azure-sdk-for-net' }, ref: 'topic' }, base: { sha: base } }, previous = [], failComment = false, attemptJobs = [{ name: 'agent', run_attempt: 2, conclusion: 'success' }, { name: 'size_gate', run_attempt: 2, conclusion: 'success' }, { name: 'safe_outputs', run_attempt: 2, conclusion: 'success' }, { name: 'detection', run_attempt: 2, conclusion: 'failure' }], workflowRun = { id: 123, workflow_id: 321, run_attempt: 2, run_started_at: '2026-01-01T00:00:00Z', path: '.github/workflows/pr-re-review.lock.yml', event: 'pull_request', conclusion: 'success', display_title: `Re-review PR #42 at ${head}`, head_repository: { full_name: 'Azure/azure-sdk-for-net' }, head_branch: 'topic' }, newerRuns = [], newerJobs = [] } = options;
const comments = [], updates = [], infos = [];
const env = { REVIEW_OVERSIZED: String(oversized), REVIEW_BLOCKED: String(reviewBlocked), REVIEW_OUTPUT_TYPES: outputTypes, REVIEW_CHARACTERS: '700001', REVIEW_LIMIT: '700000', RUNNER_TEMP: '/tmp', GITHUB_SERVER_URL: 'https://github.com', GITHUB_REPOSITORY: 'Azure/azure-sdk-for-net', GITHUB_RUN_ID: '123', GITHUB_RUN_ATTEMPT: '2' };
const sandbox = {
  process: { env },
  require: name => name === 'fs' ? { readFileSync: () => { if (artifactFails) throw new Error('artifact unavailable'); return JSON.stringify(output); } } : require(name),
  context: { repo: { owner: 'Azure', repo: 'azure-sdk-for-net' }, payload: { workflow_run: workflowRun, pull_request: { number: 42, head: { sha: head }, base: { sha: base } } } },
  core: { info: message => infos.push(message), warning: message => infos.push(message) },
  github: {
    rest: {
      pulls: { get: async () => ({ data: pr }) },
      actions: { getWorkflowRunAttempt: async () => ({ data: { run_started_at: '2026-01-02T00:00:00Z' } }), listJobsForWorkflowRunAttempt: () => {}, listWorkflowRuns: () => {} },
      issues: { listComments: () => {}, createComment: async args => { if (failComment) throw new Error('comment API failed'); comments.push(args); }, updateComment: async args => updates.push(args) },
    },
    paginate: async (endpoint, args) => endpoint === sandbox.github.rest.actions.listJobsForWorkflowRunAttempt
      ? (args.run_id === workflowRun.id && args.attempt_number === workflowRun.run_attempt ? attemptJobs : newerJobs)
      : endpoint === sandbox.github.rest.actions.listWorkflowRuns ? newerRuns.filter(run => !args.status || run.status === args.status) : previous,
  },
};
vm.createContext(sandbox);
(async () => {
  let resolved;
  try { resolved = await vm.runInContext(`(async () => {\n${script}\n})()`, sandbox); }
  catch (error) { return { comments, updates, infos, error: error.message }; }
  return { comments, updates, infos, resolved };
})().then(result => process.stdout.write(JSON.stringify(result))).catch(error => { console.error(error); process.exitCode = 1; });
'@
        $result = $inputJson | & node -e $runner
        if ($LASTEXITCODE -ne 0) { throw "Notification script runner failed with exit code $LASTEXITCODE." }
        $parsed = ConvertFrom-Json -InputObject $result -AsHashtable
        if ($parsed.error -and !$Options.failComment -and !$Options.expectError) { throw $parsed.error }
        return $parsed
    }

    function Invoke-PublicationAssessment {
        param([hashtable]$Options = @{})
        $job = Get-NotificationJob 'assess_publication'
        $scripts = [regex]::Matches($job, '(?m)^ {10}script: \|\r?\n((?: {12}.*\r?\n|\r?\n)+)')
        if ($scripts.Count -ne 2) { throw 'Expected two publication assessment scripts.' }
        $extract = { param($match) (($match.Groups[1].Value -split '\r?\n' | ForEach-Object { if ($_.StartsWith('            ')) { $_.Substring(12) } else { $_ } }) -join "`n").TrimEnd() }
        $inputJson = ConvertTo-Json -Depth 30 -Compress -InputObject @{ select = (& $extract $scripts[0]); verdict = (& $extract $scripts[1]); options = $Options }
        $runner = @'
const fs = require('fs'), vm = require('vm');
const { select, verdict, options } = JSON.parse(fs.readFileSync(0, 'utf8'));
const receipt = { type: 'submit_pull_request_review', provider: 'github', repo: 'Azure/azure-sdk-for-net', number: 42, id: 123, metadata: { review_id: 123, review_state: 'COMMENTED' } };
const jobs = options.jobs ?? [{ name: 'agent', run_attempt: 2, conclusion: 'success', started_at: '2026-01-01T23:59:00Z', completed_at: '2026-01-01T23:59:30Z' }, { name: 'safe_outputs', run_attempt: 2, conclusion: 'success', started_at: '2026-01-02T00:00:00Z', completed_at: '2026-01-02T00:01:00Z' }];
const artifacts = options.artifacts ?? [{ name: 'agent-output-fallback', id: 34, expired: false, created_at: '2026-01-01T23:59:20Z' }, { name: 'safe-outputs-items', id: 33, expired: false, created_at: '2026-01-02T00:00:10Z' }];
const outputs = {}, env = { PUBLICATION_STATUS: options.status ?? 'completed_with_skips', GITHUB_RUN_ID: '123', GITHUB_RUN_ATTEMPT: '2', RUNNER_TEMP: '/tmp' };
const sandbox = { process: { env }, context: { repo: { owner: 'Azure', repo: 'azure-sdk-for-net' }, payload: { pull_request: { number: 42 } } }, core: { setOutput: (k,v) => { outputs[k] = v; }, warning: () => {} }, require: name => name === 'fs' ? { readFileSync: path => { if (options.readFails) throw new Error('missing'); return path.endsWith('agent_output.json') ? JSON.stringify(options.agentOutput ?? { items: [{ type: 'submit_pull_request_review' }], errors: [] }) : (options.content ?? JSON.stringify(receipt)); } } : require(name), github: { rest: { actions: { listJobsForWorkflowRunAttempt: () => {}, listWorkflowRunArtifacts: () => {} } }, paginate: async endpoint => endpoint === sandbox.github.rest.actions.listJobsForWorkflowRunAttempt ? jobs : artifacts } };
vm.createContext(sandbox);
(async () => {
  await vm.runInContext(`(async () => {\n${select}\n})()`, sandbox);
  env.COMPLETE = outputs.complete ?? '';
  env.DOWNLOADED = String(!!outputs.artifact_id && !!outputs.agent_artifact_id && !options.downloadFails);
  await vm.runInContext(`(async () => {\n${verdict}\n})()`, sandbox);
  process.stdout.write(JSON.stringify(outputs));
})().catch(error => { console.error(error); process.exitCode = 1; });
'@
        $result = $inputJson | & node -e $runner
        if ($LASTEXITCODE -ne 0) { throw 'Publication assessment failed.' }
        return ConvertFrom-Json -InputObject $result -AsHashtable
    }

    function New-TestPullRequest {
        param([string]$State = 'open', [bool]$Draft = $false, [string]$HeadSha = $script:Head, [string]$BaseSha = $script:Base)
        return @{ state = $State; draft = $Draft; head = @{ sha = $HeadSha; repo = @{ full_name = 'Azure/azure-sdk-for-net' }; ref = 'topic' }; base = @{ sha = $BaseSha } }
    }

    function New-TestComment {
        param([int]$Id, [string]$RunId, [string]$Body = 'Please request a manual review.', [string]$UpdatedAt = '2026-01-01T00:00:00Z', [string]$User = 'github-actions[bot]')
        return @{ id = $Id; body = "<!-- pr-re-review-manual-review:$RunId -->`n$Body"; updated_at = $UpdatedAt; user = @{ login = $User } }
    }
}

Describe 'PR re-review manual-review notifications' {
    It 'uses publication evidence rather than treating a published review with skipped thread resolutions as incomplete' {
        $assessment = Get-NotificationJob 'assess_publication'
        $assessment | Should -Match 'completed_with_skips'
        $assessment | Should -Match 'submit_pull_request_review'
        $notify = Get-NotificationJob 'notify_manual_review'
        $notify | Should -Match 'needs\.assess_publication\.outputs\.published'
        $update = Get-NotificationJob 'update_manual_review'
        $update | Should -Match 'needs\.assess_publication\.outputs\.published'
    }

    It 'notifies for <Type> without publishing a review' -ForEach @(
        @{ Type = 'report_incomplete' }
        @{ Type = 'missing_tool' }
        @{ Type = 'missing_data' }
    ) {
        $result = Invoke-NotificationScript @{ outputTypes = $Type; output = @{ items = @(@{ type = $Type }); errors = @() } }
        $result.comments.Count | Should -Be 1
        $result.comments[0].body | Should -Match 'manual review'
        $result.comments[0].body | Should -Match 'did not complete'
        $result.comments[0].body | Should -Match ([regex]::Escape('[View workflow run](https://github.com/Azure/azure-sdk-for-net/actions/runs/123)'))
        $result.comments[0].body | Should -Match '&#45; by copilot$'
    }

    It 'notifies for <Type> from the artifact when collected types are unavailable' -ForEach @(
        @{ Type = 'report_incomplete' }
        @{ Type = 'missing_tool' }
        @{ Type = 'missing_data' }
    ) {
        $result = Invoke-NotificationScript @{ outputTypes = ''; output = @{ items = @(@{ type = $Type }); errors = @() } }
        $result.comments.Count | Should -Be 1
        $result.comments[0].body | Should -Match 'did not complete'
        $result.comments[0].body | Should -Match 'manual review'
    }

    It 'notifies for size skips with measured size and limit' {
        $result = Invoke-NotificationScript @{ oversized = $true }
        $result.comments.Count | Should -Be 1
        $result.comments[0].body | Should -Match '700,001'
        $result.comments[0].body | Should -Match '700,000'
        $result.comments[0].body | Should -Match 'manual review'
    }

    It 'notifies after detection failed without reading agent artifacts or copying agent output' {
        $result = Invoke-NotificationScript @{ detectionFailure = $true; artifactFails = $true; outputTypes = 'untrusted agent text' }
        $result.comments.Count | Should -Be 1
        $result.comments[0].body | Should -Match 'threat detection did not succeed'
        $result.comments[0].body | Should -Match 'Please request a manual review'
        $result.comments[0].body | Should -Not -Match 'untrusted agent text'
    }

    It 'notifies for a tooling warning that leaves validation skipped' {
        $result = Invoke-NotificationScript @{ detectionFailure = $true; attemptJobs = @(@{ name = 'detection'; run_attempt = 2; conclusion = 'success' }, @{ name = 'validate_agent_output'; run_attempt = 2; conclusion = 'skipped' }) }
        $result.comments.Count | Should -Be 1
    }

    It 'does not resurrect a warning after a newer successful <Kind> reviewed the current head and base' -ForEach @(
        @{ Kind = 'run'; RunId = 124; Attempt = 1; PriorNotice = $true }
        @{ Kind = 'attempt'; RunId = 123; Attempt = 3; PriorNotice = $true }
        @{ Kind = 'run without an earlier notice'; RunId = 124; Attempt = 1; PriorNotice = $false }
    ) {
        $candidate = @{ id = $RunId; run_attempt = $Attempt; run_started_at = '2026-01-02T00:00:00Z'; path = '.github/workflows/pr-re-review.lock.yml'; event = 'pull_request'; status = 'completed'; conclusion = 'success'; display_title = "Re-review PR #42 at $script:Head against $script:Base" }
        $jobs = @('agent', 'detection', 'validate_agent_output', 'safe_outputs', 'assess_publication', 'update_manual_review') | ForEach-Object { @{ name = $_; run_attempt = $Attempt; conclusion = 'success' } }
        $completed = New-TestComment -Id 10 -RunId 'pr-42' -Body "The automated re-review of commit ``$script:Head`` completed in a later run or attempt."
        $previous = if ($PriorNotice) { @($completed) } else { @() }
        $result = Invoke-NotificationScript @{ detectionFailure = $true; newerRuns = @($candidate); newerJobs = $jobs; previous = $previous }
        $result.comments.Count | Should -Be 0
        $result.updates.Count | Should -Be 0
    }

    It 'keeps warning when newer evidence <Label>' -ForEach @(
        @{ Label = 'reviewed another head'; Head = 'c' * 40; Base = 'b' * 40; Started = '2026-01-02T00:00:00Z'; JobResult = 'success'; JobAttempt = 1 }
        @{ Label = 'reviewed another base'; Head = 'a' * 40; Base = 'c' * 40; Started = '2026-01-02T00:00:00Z'; JobResult = 'success'; JobAttempt = 1 }
        @{ Label = 'is older than the failed attempt'; Head = 'a' * 40; Base = 'b' * 40; Started = '2025-12-31T00:00:00Z'; JobResult = 'success'; JobAttempt = 1 }
        @{ Label = 'did not confirm publication'; Head = 'a' * 40; Base = 'b' * 40; Started = '2026-01-02T00:00:00Z'; JobResult = 'skipped'; JobAttempt = 1 }
        @{ Label = 'uses stale job results'; Head = 'a' * 40; Base = 'b' * 40; Started = '2026-01-02T00:00:00Z'; JobResult = 'success'; JobAttempt = 0 }
    ) {
        $candidate = @{ id = 124; run_attempt = 1; run_started_at = $Started; path = '.github/workflows/pr-re-review.lock.yml'; event = 'pull_request'; status = 'completed'; conclusion = 'success'; display_title = "Re-review PR #42 at $Head against $Base" }
        $jobs = @('agent', 'detection', 'validate_agent_output', 'safe_outputs', 'assess_publication', 'update_manual_review') | ForEach-Object { @{ name = $_; run_attempt = $JobAttempt; conclusion = $JobResult } }
        $result = Invoke-NotificationScript @{ detectionFailure = $true; newerRuns = @($candidate); newerJobs = $jobs }
        $result.comments.Count | Should -Be 1
    }

    It 'handles a delayed failure while a newer <Kind> is still concluding (updater: <UpdateConclusion>)' -ForEach @(
        @{ Kind = 'run'; RunId = 124; Attempt = 1; UpdateConclusion = 'success'; ExpectedWarnings = 0 }
        @{ Kind = 'attempt'; RunId = 123; Attempt = 3; UpdateConclusion = 'success'; ExpectedWarnings = 0 }
        @{ Kind = 'run'; RunId = 124; Attempt = 1; UpdateConclusion = $null; ExpectedWarnings = 1 }
    ) {
        $candidate = @{ id = $RunId; run_attempt = $Attempt; run_started_at = '2026-01-02T00:00:00Z'; path = '.github/workflows/pr-re-review.lock.yml'; event = 'pull_request'; status = 'in_progress'; conclusion = $null; display_title = "Re-review PR #42 at $script:Head against $script:Base" }
        $jobs = @('agent', 'detection', 'validate_agent_output', 'safe_outputs', 'assess_publication') | ForEach-Object { @{ name = $_; run_attempt = $Attempt; conclusion = 'success' } }
        $jobs += @{ name = 'update_manual_review'; run_attempt = $Attempt; conclusion = $UpdateConclusion }
        $jobs += @{ name = 'conclusion'; run_attempt = $Attempt; conclusion = $null }
        $completed = New-TestComment -Id 10 -RunId 'pr-42' -Body "The automated re-review of commit ``$script:Head`` completed in a later run or attempt."
        $result = Invoke-NotificationScript @{ detectionFailure = $true; newerRuns = @($candidate); newerJobs = $jobs; previous = @($completed) }
        $result.comments.Count | Should -Be $ExpectedWarnings
        $result.updates.Count | Should -Be 0
    }

    It 'clears a delayed failure notice based on its source attempt rather than its posting time' {
        $comment = New-TestComment -Id 10 -RunId 'pr-42' -UpdatedAt '2026-01-02T00:00:10Z' -Body "<!-- pr-re-review-detection-source:2026-01-01T00:00:00.000Z -->`nPlease request a manual review."
        $result = Invoke-NotificationScript @{ completed = $true; previous = @($comment) }
        $result.updates.Count | Should -Be 1
        $result.updates[0].body | Should -Match 'completed in a later run or attempt'
    }

    It 'does not clear a detection failure from an attempt newer than the successful review' {
        $comment = New-TestComment -Id 10 -RunId 'pr-42' -UpdatedAt '2026-01-02T00:00:10Z' -Body "<!-- pr-re-review-detection-source:2026-01-02T00:00:05.000Z -->`nPlease request a manual review."
        $result = Invoke-NotificationScript @{ completed = $true; previous = @($comment) }
        $result.updates.Count | Should -Be 0
    }

    It 'uses the resolved PR number for shared notification concurrency even without webhook PR metadata' {
        $text = [IO.File]::ReadAllText((Join-Path $PSScriptRoot '..' 'pr-re-review-detection-notification.yml'))
        $job = Get-NotificationJob 'notify_detection_failure' $text
        $job | Should -Match 'group: pr-re-review-notification-\$\{\{ needs\.resolve_notification_target\.outputs\.pull_request \}\}'
        $job | Should -Not -Match 'workflow_run\.pull_requests'
    }

    It 'resolves fork notification targets from <Kind> run names without a pull_requests array' -ForEach @(
        @{ Kind = 'historical'; Suffix = '' }
        @{ Kind = 'base-pinned'; Suffix = " against $('b' * 40)" }
    ) {
        $run = @{ path = '.github/workflows/pr-re-review.lock.yml'; event = 'pull_request_target'; display_title = "Re-review PR #42 at $script:Head$Suffix" }
        (Invoke-NotificationScript @{ resolveTarget = $true; workflowRun = $run }).resolved | Should -Be '42'
    }

    It 'does not treat an older run starting in the same second as newer success' {
        $candidate = @{ id = 122; run_attempt = 1; run_started_at = '2026-01-01T00:00:00Z'; path = '.github/workflows/pr-re-review.lock.yml'; event = 'pull_request'; status = 'completed'; conclusion = 'success'; display_title = "Re-review PR #42 at $script:Head against $script:Base" }
        $jobs = @('agent', 'detection', 'validate_agent_output', 'safe_outputs', 'assess_publication', 'update_manual_review') | ForEach-Object { @{ name = $_; run_attempt = 1; conclusion = 'success' } }
        $result = Invoke-NotificationScript @{ detectionFailure = $true; newerRuns = @($candidate); newerJobs = $jobs }
        $result.comments.Count | Should -Be 1
    }

    It 'does not notify for <Label>' -ForEach @(
        @{ Label = 'successful detection'; Jobs = @(@{ name = 'detection'; run_attempt = 2; conclusion = 'success' }, @{ name = 'validate_agent_output'; run_attempt = 2; conclusion = 'success' }) }
        @{ Label = 'skipped detection'; Jobs = @(@{ name = 'detection'; run_attempt = 2; conclusion = 'skipped' }) }
        @{ Label = 'prior-attempt detection'; Jobs = @(@{ name = 'detection'; run_attempt = 1; conclusion = 'failure' }) }
    ) {
        $result = Invoke-NotificationScript @{ detectionFailure = $true; attemptJobs = $Jobs }
        $result.comments.Count | Should -Be 0
    }

    It 'does not notify after detection failed for a stale head' {
        $result = Invoke-NotificationScript @{ detectionFailure = $true; pr = (New-TestPullRequest -HeadSha ('c' * 40)) }
        $result.comments.Count | Should -Be 0
    }

    It 'rejects a run name targeting an unrelated pull request' {
        $pr = New-TestPullRequest
        $pr.head.ref = 'different-topic'
        $result = Invoke-NotificationScript @{ detectionFailure = $true; pr = $pr; expectError = $true }
        $result.comments.Count | Should -Be 0
        $result.error | Should -Match 'does not match the re-review run source branch'
    }

    It 'ignores replays and cancelled re-reviews (<Event>, <Conclusion>)' -ForEach @(
        @{ Event = 'workflow_dispatch'; Conclusion = 'success' }
        @{ Event = 'pull_request'; Conclusion = 'cancelled' }
    ) {
        $run = @{ id = 123; run_attempt = 2; path = '.github/workflows/pr-re-review.lock.yml'; event = $Event; conclusion = $Conclusion; display_title = "Re-review PR #42 at $script:Head" }
        $result = Invoke-NotificationScript @{ detectionFailure = $true; workflowRun = $run }
        $result.comments.Count | Should -Be 0
    }

    It 'does not mislabel a complete or malformed agent output' {
        foreach ($output in @(@{ items = @(@{ type = 'submit_pull_request_review' }); errors = @() }, @{ items = @(); errors = @() })) {
            $result = Invoke-NotificationScript @{ outputTypes = ''; output = $output }
            $result.comments.Count | Should -Be 0
        }
    }

    It 'does not post for a closed, draft, or superseded pull request' {
        foreach ($pr in @((New-TestPullRequest -State 'closed'), (New-TestPullRequest -Draft $true), (New-TestPullRequest -HeadSha ('b' * 40)))) {
            $result = Invoke-NotificationScript @{ pr = $pr }
            $result.comments.Count | Should -Be 0
        }
    }

    It 'notifies against the current base when only the base advanced' -ForEach @(
        @{ Oversized = $false }
        @{ Oversized = $true }
    ) {
        $result = Invoke-NotificationScript @{ oversized = $Oversized; pr = (New-TestPullRequest -BaseSha ('c' * 40)) }
        $result.comments.Count | Should -Be 1
        $result.comments[0].body | Should -Match $script:Base
        $result.comments[0].body | Should -Match 'base has changed'
        $result.comments[0].body | Should -Match 'current base'
        $result.comments[0].body | Should -Match 'manual review'
    }

    It 'updates an open notification from an earlier oversized run' {
        $result = Invoke-NotificationScript @{ oversized = $true; previous = @((New-TestComment -Id 21 -RunId '122')) }
        $result.comments.Count | Should -Be 0
        $result.updates.Count | Should -Be 1
        $result.updates[0].comment_id | Should -Be 21
        $result.updates[0].body | Should -Match '700,001'
        $result.updates[0].body | Should -Match '/runs/123'
    }

    It 'reuses a PR-keyed open notification and ignores other users comments' {
        $previous = @(
            (New-TestComment -Id 20 -RunId 'pr-42' -User 'someone-else')
            (New-TestComment -Id 21 -RunId 'pr-42')
        )
        $result = Invoke-NotificationScript @{ previous = $previous }
        $result.comments.Count | Should -Be 0
        $result.updates.Count | Should -Be 1
        $result.updates[0].comment_id | Should -Be 21
        $result.updates[0].body | Should -Match 'pr-re-review-manual-review:pr-42'
    }

    It 'notifies for a publication failure even with complete agent output' {
        $result = Invoke-NotificationScript @{ reviewBlocked = $true; outputTypes = 'submit_pull_request_review'; artifactFails = $true }
        $result.comments.Count | Should -Be 1
        $result.comments[0].body | Should -Match 'manual review'
        $result.comments[0].body | Should -Match 'publish'
        $result.comments[0].body | Should -Not -Match 'coverage'
    }

    It 'notifies for a publication failure even if output validation also failed' {
        foreach ($text in @($script:Source, $script:Lock)) {
            $job = Get-NotificationJob 'notify_manual_review' $text
            $job | Should -Match "\|\|\s*needs\.safe_outputs\.result == 'failure'"
            $job | Should -Match "REVIEW_BLOCKED:[^\r\n]*needs\.safe_outputs\.result == 'failure'"
        }
        $result = Invoke-NotificationScript @{ reviewBlocked = $true; outputTypes = 'submit_pull_request_review' }
        $result.comments.Count | Should -Be 1
    }

    It 'notifies for skipped or incomplete publication even if validation also failed' {
        foreach ($text in @($script:Source, $script:Lock)) {
            $job = Get-NotificationJob 'notify_manual_review' $text
            $job | Should -Match "needs\.agent\.result != 'skipped' &&\s*\(\s*needs\.safe_outputs\.result == 'skipped'"
            $job | Should -Match "REVIEW_BLOCKED:[^\r\n]*needs\.agent\.result != 'skipped'"
        }
        $result = Invoke-NotificationScript @{ reviewBlocked = $true; outputTypes = 'submit_pull_request_review' }
        $result.comments.Count | Should -Be 1
    }

    It 'notifies when a successful publication job lacks proof of a review' {
        foreach ($text in @($script:Source, $script:Lock)) {
            $job = Get-NotificationJob 'notify_manual_review' $text
            $job | Should -Match "needs\.safe_outputs\.result == 'success' &&\s+needs\.assess_publication\.outputs\.published != 'true'"
            $job | Should -Match "REVIEW_BLOCKED:[^\r\n]*assess_publication\.outputs\.published"
        }
        $result = Invoke-NotificationScript @{ reviewBlocked = $true; outputTypes = 'submit_pull_request_review' }
        $result.comments.Count | Should -Be 1
        $result.comments[0].body | Should -Match 'did not finish publishing'
    }

    It 'accepts a published review with <Status>' -ForEach @(
        @{ Status = 'completed_with_skips' }
        @{ Status = 'completed_with_warnings' }
    ) {
        (Invoke-PublicationAssessment @{ status = $Status }).published | Should -Be 'true'
    }

    It 'preserves normal successful publication' {
        (Invoke-PublicationAssessment @{ status = 'success'; artifacts = @() }).published | Should -Be 'true'
    }

    It 'rejects incomplete or unrecognized publication statuses' -ForEach @(
        @{ Status = 'partial_success' }
        @{ Status = 'failure' }
        @{ Status = 'deferred' }
        @{ Status = 'cancelled' }
        @{ Status = '' }
    ) {
        (Invoke-PublicationAssessment @{ status = $Status }).published | Should -BeNullOrEmpty
    }

    It 'rejects missing, invalid, ambiguous, or wrong-target publication receipts' -ForEach @(
        @{ Content = '' }
        @{ Content = '{invalid' }
        @{ Content = '{"type":"resolve_pull_request_review_thread"}' }
        @{ Content = '{"type":"submit_pull_request_review","repo":"other/repo","number":42,"id":1,"provider":"github","metadata":{"review_id":1,"review_state":"COMMENTED"}}' }
        @{ Content = '{"type":"submit_pull_request_review","repo":"Azure/azure-sdk-for-net","number":43,"id":1,"provider":"github","metadata":{"review_id":1,"review_state":"COMMENTED"}}' }
        @{ Content = '{"type":"submit_pull_request_review","repo":"Azure/azure-sdk-for-net","number":42,"id":1,"provider":"github","metadata":{"review_id":1,"review_state":"PENDING"}}' }
    ) {
        (Invoke-PublicationAssessment @{ content = $Content }).published | Should -BeNullOrEmpty
    }

    It 'does not accept a published review with a missing inline finding or reply' {
        foreach ($item in @(
            @{ type = 'create_pull_request_review_comment'; path = 'CHANGELOG.md' }
            @{ type = 'reply_to_pull_request_review_comment'; comment_id = 1234 }
        )) {
            $output = @{ items = @(@{ type = 'submit_pull_request_review' }, $item); errors = @() }
            (Invoke-PublicationAssessment @{ agentOutput = $output }).published | Should -BeNullOrEmpty
        }
    }

    It 'accepts published findings and replies alongside skipped thread resolutions' {
        $output = @{ items = @(
            @{ type = 'submit_pull_request_review' }
            @{ type = 'create_pull_request_review_comment'; path = 'CHANGELOG.md' }
            @{ type = 'reply_to_pull_request_review_comment'; comment_id = 1234 }
            @{ type = 'resolve_pull_request_review_thread' }
        ); errors = @() }
        $content = @(
            '{"type":"submit_pull_request_review","provider":"github","repo":"Azure/azure-sdk-for-net","number":42,"id":123,"metadata":{"review_id":123,"review_state":"COMMENTED"}}'
            '{"type":"create_pull_request_review_comment","metadata":{"path":"CHANGELOG.md"}}'
            '{"type":"reply_to_pull_request_review_comment","id":1234}'
        ) -join "`n"
        (Invoke-PublicationAssessment @{ agentOutput = $output; content = $content }).published | Should -Be 'true'
    }

    It 'rejects stale, ambiguous, unavailable, or incomplete attempt evidence' {
        $artifact = @{ name = 'safe-outputs-items'; id = 33; expired = $false; created_at = '2026-01-02T00:00:10Z' }
        foreach ($options in @(
            @{ jobs = @() }
            @{ artifacts = @() }
            @{ artifacts = @(@{ name = 'safe-outputs-items'; id = 1; expired = $false; created_at = '2026-01-01T00:00:00Z' }) }
            @{ artifacts = @($artifact, $artifact) }
            @{ downloadFails = $true }
            @{ readFails = $true }
        )) { (Invoke-PublicationAssessment $options).published | Should -BeNullOrEmpty }
    }

    It 'notifies when publication is skipped after output validation' {
        foreach ($text in @($script:Source, $script:Lock)) {
            $job = Get-NotificationJob 'notify_manual_review' $text
            $job | Should -Match "needs\.safe_outputs\.result == 'skipped'"
            $job | Should -Match 'Fail incomplete publication[\s\S]*exit 1'
        }
        $result = Invoke-NotificationScript @{ reviewBlocked = $true; outputTypes = 'submit_pull_request_review' }
        $result.comments.Count | Should -Be 1
    }

    It 'does not duplicate a comment from this run' {
        $result = Invoke-NotificationScript @{ previous = @((New-TestComment -Id 22 -RunId '123')) }
        $result.comments.Count | Should -Be 0
    }

    It 'notifies from collected output types even when the artifact is unavailable' {
        $result = Invoke-NotificationScript @{ outputTypes = 'report_incomplete'; artifactFails = $true }
        $result.comments.Count | Should -Be 1
    }

    It 'updates this run notification after a successful rerun' {
        $result = Invoke-NotificationScript @{ completed = $true; previous = @((New-TestComment -Id 22 -RunId '123')) }
        $result.comments.Count | Should -Be 0
        $result.updates.Count | Should -Be 1
        $result.updates[0].comment_id | Should -Be 22
        $result.updates[0].body | Should -Match 'completed'
        $result.updates[0].body | Should -Match ([regex]::Escape('[View workflow run](https://github.com/Azure/azure-sdk-for-net/actions/runs/123)'))
        $result.updates[0].body | Should -Not -Match 'please request a manual review'
    }

    It 'clears older warnings but not newer or unrelated comments after a later successful run' {
        $previous = @(
            (New-TestComment -Id 21 -RunId '122')
            (New-TestComment -Id 22 -RunId '124' -UpdatedAt '2026-01-03T00:00:00Z')
            (New-TestComment -Id 23 -RunId '121' -User 'someone-else')
        )
        $result = Invoke-NotificationScript @{ completed = $true; previous = $previous }
        $result.updates.Count | Should -Be 1
        $result.updates[0].comment_id | Should -Be 21
        $result.updates[0].body | Should -Match 'completed'
    }

    It 'marks a PR-keyed warning complete after a later successful review' {
        $result = Invoke-NotificationScript @{ completed = $true; previous = @((New-TestComment -Id 22 -RunId 'pr-42')) }
        $result.updates.Count | Should -Be 1
        $result.updates[0].comment_id | Should -Be 22
        $result.updates[0].body | Should -Match 'completed'
    }

    It 'does not clear a newer warning when only the update job is rerun' {
        $result = Invoke-NotificationScript @{ completed = $true; attemptJobs = @(); previous = @((New-TestComment -Id 22 -RunId 'pr-42')) }
        $result.updates.Count | Should -Be 0
    }

    It 'fails rather than notify from a stale size measurement on a partial rerun' {
        $result = Invoke-NotificationScript @{ oversized = $true; attemptJobs = @(); expectError = $true }
        $result.comments.Count | Should -Be 0
        $result.error | Should -Match 'rerun all jobs'
    }

    It 'clears an older warning with an equal-second timestamp' {
        $result = Invoke-NotificationScript @{ completed = $true; previous = @((New-TestComment -Id 22 -RunId 'pr-42' -UpdatedAt '2026-01-02T00:00:00Z')) }
        $result.updates.Count | Should -Be 1
    }

    It 'creates a new notification after the earlier notification was completed' {
        $result = Invoke-NotificationScript @{ previous = @((New-TestComment -Id 22 -RunId '123' -Body 'The automated re-review completed.')) }
        $result.comments.Count | Should -Be 1
        $result.updates.Count | Should -Be 0
        $result.comments[0].body | Should -Match 'please request a manual review'
    }

    It 'does not hide comment API failures' {
        $result = Invoke-NotificationScript @{ failComment = $true }
        $result.error | Should -Be 'comment API failed'
    }

    It 'preserves the live-only notification and completion gates in the compiled workflow' {
        foreach ($text in @($script:Source, $script:Lock)) {
            $job = Get-NotificationJob 'notify_manual_review' $text
            $job | Should -Match "github\.event_name != 'workflow_dispatch'"
            $job | Should -Match 'always\(\)'
            $job | Should -Match '!cancelled\(\)'
            $job | Should -Match "needs\.validate_agent_output\.result == 'failure'"
            $job | Should -Match "\|\|\s*needs\.safe_outputs\.result == 'failure'"
            $job | Should -Match 'REVIEW_BLOCKED:'
            $job | Should -Match 'group: pr-re-review-notification-'
            $job | Should -Match 'queue: max'
            $job | Should -Not -Match 'issues: write'
            $job | Should -Match 'actions: read'
            $job | Should -Match 'pull-requests: write'
            $job | Should -Match 'Fail incomplete publication[\s\S]*always\(\)[\s\S]*exit 1'
            $job | Should -Match "Download terminal agent output[\s\S]*needs\.size_gate\.outputs\.within_cap != 'false'"

            $oversized = Get-NotificationJob 'notify_oversized_review' $text
            $oversized | Should -Match "github\.event_name != 'workflow_dispatch'.*needs\.size_gate\.outputs\.within_cap == 'false'"
            $oversized | Should -Match 'group: pr-re-review-notification-'
            $oversized | Should -Match 'Fail oversized re-review[\s\S]*always\(\)[\s\S]*exit 1'
            $oversized | Should -Not -Match 'needs\.detection'

            $update = Get-NotificationJob 'update_manual_review' $text
            $update | Should -Match 'group: pr-re-review-notification-'
            $update | Should -Match 'queue: max'
            $update | Should -Not -Match 'issues: write'
            $update | Should -Match 'pull-requests: write'
            $update | Should -Match "github\.event_name != 'workflow_dispatch'"
            $update | Should -Match "needs\.validate_agent_output\.result == 'success'"
            $update | Should -Match "!contains\(needs\.agent\.outputs\.output_types, 'unresolve_review_thread'\)"
            $update | Should -Match "needs\.unresolve_review_thread\.result == 'skipped'"
            $update | Should -Not -Match "needs\.unresolve_review_thread\.result == 'success'"
            $update | Should -Match "needs\.detection\.outputs\.detection_conclusion == 'success'"
            $update | Should -Match "needs\.safe_outputs\.result == 'success'"
            $update | Should -Match "needs\.assess_publication\.outputs\.published == 'true'"
        }
        (Get-NotificationScript 'notify_manual_review' $script:Lock) | Should -BeExactly (Get-NotificationScript 'notify_manual_review' $script:Source)
        (Get-NotificationScript 'notify_oversized_review' $script:Lock) | Should -BeExactly (Get-NotificationScript 'notify_oversized_review' $script:Source)
        (Get-NotificationScript 'update_manual_review' $script:Lock) | Should -BeExactly (Get-NotificationScript 'update_manual_review' $script:Source)
    }

    It 'does not expose a template URL as a literal Markdown link to the link checker' {
        foreach ($text in @($script:Source, $script:Lock)) {
            $text | Should -Not -Match ([regex]::Escape('[View workflow run](${url})'))
        }
    }

    It 'reports the same size limit the workflow passes to the helper' {
        foreach ($text in @($script:Source, $script:Lock)) {
            $gate = Get-NotificationJob 'size_gate' $text
            $gate | Should -Match 'MAX_CHARACTERS: [''"]?700000'
            $gate | Should -Match '& \$gate -MaxCharacters \(\[long\]\$env:MAX_CHARACTERS\)'
            $gate | Should -Match 'max_characters=\$env:MAX_CHARACTERS'
            $gate | Should -Match 'max_characters: \$\{\{ steps\.measure\.outputs\.max_characters \}\}'
        }
    }
}
