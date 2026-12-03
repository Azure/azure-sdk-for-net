#Requires -Version 7.5
#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '5.3.3' }

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    $workflowPath = Join-Path $PSScriptRoot '..' '..' 'pr-re-review.md'
    $lockPath = Join-Path $PSScriptRoot '..' '..' 'pr-re-review.lock.yml'
    $workflow = [IO.File]::ReadAllText($workflowPath)
    # The custom safe-output job's script block is indented 12 spaces, with a 14-space body.
    $match = [regex]::Match($workflow, '(?ms)^ {12}script: \|\r?\n(?<body>.*?)(?=^ {0,13}\S|\z)')
    if (!$match.Success) { throw 'Could not find the unresolve-review-thread script.' }
    $script:UnresolveScript = [regex]::Replace($match.Groups['body'].Value, '(?m)^ {14}', '')
    $script:LockText = [IO.File]::ReadAllText($lockPath)

    # Execute the actual github-script body, not a PowerShell translation. The Node VM
    # supplies only the GitHub Actions interfaces needed by these fixtures; no network is used.
    $script:Runner = @'
const vm = require('vm');
let input = '';
process.stdin.setEncoding('utf8');
process.stdin.on('data', chunk => { input += chunk; });
process.stdin.on('end', async () => {
  try {
    const fixture = JSON.parse(input);
    const warnings = [], infos = [], reopened = [], continuations = [];
    let readFileCalled = false;
    const items = fixture.mode === 'multi'
      ? [{type: 'unresolve_review_thread', comment_id: '101', reason: 'still open'},
         {type: 'unresolve_review_thread', comment_id: '202', reason: 'still open'}]
      : fixture.mode === 'pagination'
        ? [{type: 'unresolve_review_thread', comment_id: '101', reason: 'still open'}]
        : [];
    const sandbox = {
      process: { env: {
        GH_AW_DETECTION_CONCLUSION: fixture.conclusion,
        GH_AW_DETECTION_REASON: fixture.reason,
        GH_AW_AGENT_OUTPUT: 'fixture.json',
      } },
      core: { warning: message => warnings.push(message), info: message => infos.push(message) },
      context: { repo: { owner: 'octo', repo: 'widgets' },
        payload: { pull_request: { number: 7, head: { sha: 'deadbeef' } } } },
      github: {
        rest: { pulls: { get: async () => {
          if (fixture.mode === 'guard') throw new Error('pulls.get should not be reached');
          return { data: { state: 'open', draft: false, head: { sha: 'deadbeef' } } };
        } } },
        graphql: async (query, vars) => {
          if (fixture.mode === 'guard') throw new Error('graphql should not be reached');
          if (query.includes('unresolveReviewThread')) {
            reopened.push(vars.threadId);
            return { unresolveReviewThread: { thread: { id: vars.threadId, isResolved: false } } };
          }
          if (query.includes('PullRequestReviewThread')) {
            continuations.push({ threadId: vars.threadId, cursor: vars.cursor });
            return { node: { comments: { pageInfo: { hasNextPage: false, endCursor: null },
              nodes: [{ databaseId: 101 }] } } };
          }
          const nodes = fixture.mode === 'multi'
            ? items.map((item, i) => ({ id: `thread-${i}`, isResolved: true,
                comments: { pageInfo: { hasNextPage: false, endCursor: null },
                  nodes: [{ databaseId: Number(item.comment_id) }] } }))
            : [{ id: 'thread-0', isResolved: true,
                comments: { pageInfo: { hasNextPage: true, endCursor: 'page1-end' },
                  nodes: Array.from({ length: 100 }, (_, i) => ({ databaseId: i + 1 })) } }];
          return { repository: { pullRequest: { reviewThreads: {
            pageInfo: { hasNextPage: false, endCursor: null }, nodes,
          } } } };
        },
      },
      require: name => {
        if (name !== 'fs') throw new Error(`Unexpected require: ${name}`);
        return { readFileSync: () => { readFileCalled = true; return JSON.stringify({ items, errors: [] }); } };
      },
    };
    vm.createContext(sandbox);
    await vm.runInContext(`(async () => {\n${fixture.script}\n})()`, sandbox);
    console.log(JSON.stringify({ warnings, infos, readFileCalled, reopened, continuations }));
  } catch (error) {
    console.error(error.stack || error);
    process.exitCode = 1;
  }
});
'@

    function Invoke-UnresolveScript {
        param([string]$Mode, [string]$Conclusion, [string]$Reason)
        $fixture = @{ script = $script:UnresolveScript; mode = $Mode; conclusion = $Conclusion; reason = $Reason }
        $output = ConvertTo-Json -InputObject $fixture -Compress | & node -e $script:Runner
        if ($LASTEXITCODE -ne 0) { throw 'The unresolve-review-thread JavaScript fixture failed.' }
        return ConvertFrom-Json -AsHashtable ($output -join "`n")
    }
}

Describe 'Unresolve review thread safe-output job' {
    It 'blocks reopening when threat detection does not conclude success (<Label>)' -ForEach @(
        @{ Conclusion = 'warning'; Reason = ''; Label = 'warning' }
        @{ Conclusion = 'failure'; Reason = 'agent_failure'; Label = 'agent failure' }
        @{ Conclusion = 'failure'; Reason = 'parse_error'; Label = 'parse error' }
        @{ Conclusion = 'failure'; Reason = ''; Label = 'failure' }
        @{ Conclusion = ''; Reason = ''; Label = 'missing conclusion' }
    ) {
        $result = Invoke-UnresolveScript -Mode 'guard' -Conclusion $Conclusion -Reason $Reason
        $result.readFileCalled | Should -BeFalse
        @($result.warnings | Where-Object { $_ -match 'did not conclude "success"' }).Count | Should -BeGreaterThan 0
    }

    It 'proceeds to the output check after successful threat detection' {
        $result = Invoke-UnresolveScript -Mode 'guard' -Conclusion 'success' -Reason ''
        $result.readFileCalled | Should -BeTrue
        @($result.warnings | Where-Object { $_ -match 'did not conclude "success"' }).Count | Should -Be 0
        @($result.warnings | Where-Object { $_ -match 'no terminal safe output' }).Count | Should -BeGreaterThan 0
    }

    It 'configures the compiled safe-output job to accept multiple reopenings' {
        # The YAML quoted scalar contains a JSON-encoded JSON object.
        $match = [regex]::Match($script:LockText, '(?m)^ +GH_AW_SAFE_OUTPUTS_CONFIG: (".*")\r?$')
        $match.Success | Should -BeTrue
        $json = ConvertFrom-Json -InputObject $match.Groups[1].Value
        $config = ConvertFrom-Json -InputObject $json -AsHashtable
        $job = $config['unresolve-review-thread']
        $job | Should -Not -BeNullOrEmpty
        ($job.max -is [int] -or $job.max -is [long] -or $job.max -is [double]) | Should -BeTrue
        $job.max | Should -BeGreaterOrEqual 2
    }

    It 'reopens every thread when multiple items survive ingestion' {
        $result = Invoke-UnresolveScript -Mode 'multi' -Conclusion 'success' -Reason ''
        @($result.reopened | Sort-Object) | Should -Be @('thread-0', 'thread-1')
    }

    It 'finds a comment beyond the first page of a thread' {
        $result = Invoke-UnresolveScript -Mode 'pagination' -Conclusion 'success' -Reason ''
        $result.continuations.Count | Should -Be 1
        $result.continuations[0].threadId | Should -BeExactly 'thread-0'
        $result.continuations[0].cursor | Should -BeExactly 'page1-end'
        @($result.reopened) | Should -Be @('thread-0')
    }
}
