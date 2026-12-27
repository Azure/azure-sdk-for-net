#Requires -Version 7.0
. (Join-Path $PSScriptRoot '..' '..' 'common' 'scripts' 'Helpers' 'PSModule-Helpers.ps1')
Install-ModuleIfNotInstalled 'Pester' '5.3.3' | Import-Module
Install-ModuleIfNotInstalled 'powershell-yaml' '0.4.1' | Import-Module

BeforeAll {
    $repo = Resolve-Path (Join-Path $PSScriptRoot '..' '..' '..')
    $pipelinePath = Join-Path $repo 'eng' 'pipelines' 'templates' 'stages' 'update-mgmt-generator-dependency.yml'
    $templatePath = Join-Path $repo 'eng' 'pipelines' 'templates' 'archetype-typespec-emitter.yml'
    $brandedPath = Join-Path $repo 'eng' 'packages' 'http-client-csharp' 'ci.yml'
}

Describe 'Branded release management dependency automation' -Tag 'UnitTest' {
    It 'keeps updater changes out of branded generator CI and validates them in eng CI' {
        $branded = Get-Content $brandedPath -Raw | ConvertFrom-Yaml
        $branded.trigger.paths.include | Should -Not -Contain 'eng/pipelines/templates/stages/update-mgmt-generator-dependency.yml'
        $engCi = Get-Content (Join-Path $repo 'eng' 'scripts' 'ci.yml') -Raw | ConvertFrom-Yaml
        $engCi.trigger.paths.include | Should -Contain 'eng/pipelines/templates/stages/update-mgmt-generator-dependency.yml'
        $engCi.pr.paths.include | Should -Contain 'eng/pipelines/update-mgmt-generator-dependency.yml'
    }

    It 'restricts updates to changed approved pins on main' {
        $pipeline = Get-Content $pipelinePath -Raw | ConvertFrom-Yaml
        $stage = $pipeline.stages[0]
        $stage.condition | Should -Match 'refs/heads/main'
        $stage.jobs[1].dependsOn | Should -Contain 'ReadApproval'
        $stage.jobs[1].condition | Should -Match 'approval.pinChanged'
    }

    It 'isolates the credentialed publisher from the regeneration workspace' {
        $pipeline = Get-Content $pipelinePath -Raw | ConvertFrom-Yaml
        $jobs = @($pipeline.stages[0].jobs)
        $generator = @($jobs | Where-Object job -eq 'UpdateManagement')[0]
        $publisher = @($jobs | Where-Object job -eq 'PublishManagement')[0]
        $publisher | Should -Not -BeNullOrEmpty
        $publisher.variables.baseCommit | Should -Match 'dependencies\.ReadApproval'
        $generator.variables.baseCommit | Should -Be $publisher.variables.baseCommit
        ($generator.steps | Where-Object { $_.template -like '*login-to-github.yml' }) | Should -BeNullOrEmpty
        ($publisher.steps | Where-Object { $_.template -like '*login-to-github.yml' }).parameters.TokenRequest.repositories | Should -Contain 'azure-sdk-for-net'
        ($publisher.steps | Where-Object { $_.template -like '*login-to-github.yml' }).parameters.TokenRequest.permissions.contents | Should -Be 'write'
        ($publisher.steps | Where-Object { $_.template -like '*login-to-github.yml' }).parameters.TokenRequest.permissions.pull_requests | Should -Be 'write'
    }

    It 'does not execute a malicious cross-job status value in the publisher' {
        $pipeline = Get-Content $pipelinePath -Raw | ConvertFrom-Yaml
        $publisher = @($pipeline.stages[0].jobs | Where-Object job -eq 'PublishManagement')[0]
        $command = ($publisher.steps | Where-Object displayName -eq 'Validate management update data').pwsh
        $marker = Join-Path $TestDrive 'publisher-injection-marker'
        $payload = "x' + `$([IO.File]::WriteAllText('$marker','owned')) + '"
        # Simulate ADO macro substitution and the corresponding step environment.
        $command = $command.Replace('$(MgmtDependencyUpdateNeeded)', 'true').Replace('$(MgmtDependencyFailed)', $payload).Replace('$(ReuseExistingDependencyPR)', 'false')
        $env:MGMT_UPDATE_NEEDED = 'true'
        $env:MGMT_FAILED = $payload
        $env:MGMT_REUSE = 'false'
        try {
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-Null
            Test-Path $marker | Should -BeFalse
        } finally {
            Remove-Item Env:MGMT_UPDATE_NEEDED, Env:MGMT_FAILED, Env:MGMT_REUSE -ErrorAction SilentlyContinue
        }
    }

    It 'checks the matching NuGet publication and refreshes the GitHub token after regeneration' {
        $pipeline = Get-Content $pipelinePath -Raw
        $pipeline | Should -Match 'Verify matching NuGet publication'
        $pipeline | Should -Match 'azure.generator/index.json'
        $steps = @((ConvertFrom-Yaml $pipeline).stages[0].jobs[2].steps)
        $names = [array]@($steps | ForEach-Object { if ($_.displayName) { $_.displayName } else { $_.template } })
        [array]::IndexOf($names, 'Recheck NuGet publication on clean publisher') | Should -BeLessThan ([array]::IndexOf($names, 'Validate management update data'))
        [array]::IndexOf($names, 'Recheck approval before publishing') | Should -BeLessThan ([array]::IndexOf($names, '/eng/common/pipelines/templates/steps/login-to-github.yml'))
        ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh | Should -Match '\$pr\.head\.sha -cne \$expectedCommit'
        $pipeline.IndexOf('login-to-github.yml') | Should -BeGreaterThan $pipeline.IndexOf('Regenerate management test projects')
    }

    It 'reuses a previously pushed branch rather than overwriting it on retry' {
        $pipeline = Get-Content $pipelinePath -Raw
        $pipeline | Should -Match 'ReuseExistingDependencyPR'
        $pipeline | Should -Match 'git ls-remote'
        $pipeline | Should -Match 'Failed: Update management generator branded dependency'
        $pipeline | Should -Not -Match 'git-push-changes.yml'
        $pipeline | Should -Match 'Push-MgmtDependencyBranch.ps1'
    }

    It 'makes failed updater tests fail eng scripts CI' {
        $engCi = Get-Content (Join-Path $repo 'eng' 'scripts' 'ci.yml') -Raw
        $engCi | Should -Match 'Update-MgmtGeneratorDependency.Tests.ps1'
        $engCi | Should -Match 'Mgmt-Dependency-Pipeline.Tests.ps1'
        $engCi | Should -Match 'Approved-Mgmt-Trigger.Tests.ps1'
        $engCi | Should -Match 'CustomTestSteps'
        $engCi | Should -Match 'FailedContainersCount'
    }

    It 'regenerates all management test projects and opens a draft on failure' {
        $pipeline = Get-Content $pipelinePath -Raw
        $pipeline | Should -Match 'http-client-csharp-mgmt/eng/scripts/Generate\.ps1'
        $pipeline | Should -Not -Match '(?i)-filter\b'
        $pipeline | Should -Match 'MgmtDependencyFailed'
        $pipeline | Should -Match '-(?:OpenAsDraft|Draft) \$failed'
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        foreach ($name in @('Install locked management dependencies', 'Regenerate management test projects')) {
            ($steps | Where-Object displayName -eq $name).condition | Should -Match "eq\(variables\['MgmtDependencyFailed'\], 'false'\)"
        }
        $publisherSteps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        ($publisherSteps | Where-Object displayName -eq 'Report failed update').condition | Should -Match "eq\(variables\['MgmtDependencyFailed'\], 'true'\)"
    }

    It 'detects an existing <Kind> branch without changing it' -ForEach @(
        @{ Kind = 'successful'; Subject = 'Update management generator branded dependency to 1.0.0-alpha.20261117.1'; ExpectedFailure = $false },
        @{ Kind = 'failed'; Subject = 'Failed: Update management generator branded dependency to 1.0.0-alpha.20261117.1'; ExpectedFailure = $true },
        @{ Kind = 'maintainer-repaired'; Subject = 'Repair generator update'; ExpectedFailure = $false }
    ) {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $remote = Join-Path $fixture 'remote.git'
        $work = Join-Path $fixture 'work'
        New-Item -ItemType Directory -Force $fixture | Out-Null
        git init --bare $remote 2>&1 | Out-Null
        git init -b main $work 2>&1 | Out-Null
        Push-Location $work
        try {
            git config user.name test
            git config user.email test@example.com
            Set-Content -Path 'file.txt' -Value 'base'
            git add file.txt
            git commit -m base 2>&1 | Out-Null
            git remote add origin $remote
            git push origin main 2>&1 | Out-Null
            git switch -c typespec/update-mgmt-branded-123 2>&1 | Out-Null
            Set-Content -Path 'file.txt' -Value 'update'
            git commit -am $Subject 2>&1 | Out-Null
            git push origin typespec/update-mgmt-branded-123 2>&1 | Out-Null
            $before = git rev-parse HEAD
            git switch main 2>&1 | Out-Null
            $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
            $command = ($steps | Where-Object displayName -eq 'Detect previous update attempt').pwsh
            $command = $command.Replace('$(dependencyBranch)', 'typespec/update-mgmt-branded-123').Replace('$(emitterVersion)', '1.0.0-alpha.20261117.1')
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Match 'variable=ReuseExistingDependencyPR\]true'
            if ($ExpectedFailure) { $output | Should -Match 'variable=MgmtDependencyFailed\]true' }
            else { $output | Should -Not -Match 'variable=MgmtDependencyFailed\]true' }
            (git rev-parse refs/heads/typespec/update-mgmt-branded-123) | Should -BeExactly $before
            (git status --porcelain) | Should -BeNullOrEmpty
        } finally { Pop-Location }
    }

    It 'rejects a reused branch replaced by a different commit with the same subject' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $remote = Join-Path $fixture 'remote.git'
        $work = Join-Path $fixture 'work'
        New-Item -ItemType Directory -Force $work | Out-Null
        git init --bare $remote 2>&1 | Out-Null
        git init -b main $work 2>&1 | Out-Null
        git -C $work config user.name test
        git -C $work config user.email test@example.com
        git -C $work remote add origin $remote
        Set-Content (Join-Path $work 'file.txt') 'base'
        git -C $work add .
        git -C $work commit -m base 2>&1 | Out-Null
        git -C $work switch -c typespec/update-mgmt-branded-test 2>&1 | Out-Null
        $subject = 'Update management generator branded dependency to 1.0.0-alpha.20261117.1'
        Set-Content (Join-Path $work 'file.txt') 'first'
        git -C $work commit -am $subject 2>&1 | Out-Null
        $oldCommit = git -C $work rev-parse HEAD
        Set-Content (Join-Path $work 'file.txt') 'changed'
        git -C $work commit --amend -am $subject 2>&1 | Out-Null
        git -C $work push origin typespec/update-mgmt-branded-test 2>&1 | Out-Null
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = ($steps | Where-Object displayName -eq 'Recheck reused branch').pwsh
        $env:MGMT_REUSE = 'true'; $env:MGMT_FAILED = 'false'; $env:MGMT_BRANCH = 'typespec/update-mgmt-branded-test'
        $env:MGMT_VERSION = '1.0.0-alpha.20261117.1'; $env:MGMT_REUSED_COMMIT = $oldCommit
        Push-Location $work
        try {
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-Null
            $LASTEXITCODE | Should -Not -Be 0
        } finally {
            Pop-Location
            Remove-Item Env:MGMT_REUSE, Env:MGMT_FAILED, Env:MGMT_BRANCH, Env:MGMT_VERSION, Env:MGMT_REUSED_COMMIT -ErrorAction SilentlyContinue
        }
    }

    It 'skips branch creation when a prior PR was closed and its branch is absent' {
        $fixture = Join-Path $TestDrive 'closed-pr-no-branch'
        $common = Join-Path $fixture 'eng/common/scripts'
        New-Item -ItemType Directory -Force $common | Out-Null
        Set-Content (Join-Path $common 'common.ps1') 'function Get-GitHubPullRequests { Write-Output -NoEnumerate @([pscustomobject]@{ state = "closed" }) }'
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $check = $steps | Where-Object displayName -eq 'Check for prior PR before pushing'
        $push = $steps | Where-Object displayName -eq 'Create update branch'
        [array]::IndexOf($steps, $check) | Should -BeLessThan ([array]::IndexOf($steps, $push))
        $push.condition | Should -Match "eq\(variables\['skipExistingPR'\], 'false'\)"
        Push-Location $fixture
        try {
            $output = & ([scriptblock]::Create($check.pwsh)) 6>&1 | Out-String
            $output | Should -Match 'variable=skipExistingPR\]true'
        } finally { Pop-Location }
    }

    It 'does not recreate a previously closed PR when retrying' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $common = Join-Path $fixture 'eng' 'common' 'scripts'
        New-Item -ItemType Directory -Force $common | Out-Null
        Set-Content -Path (Join-Path $common 'common.ps1') -Value 'function Get-GitHubPullRequests { param($RepoOwner,$RepoName,$State,$Head,$Base,$AuthToken) Write-Output -NoEnumerate @([pscustomobject]@{ state = "closed" }, [pscustomobject]@{ state = "closed" }) }'
        Set-Content -Path (Join-Path $common 'Submit-PullRequest.ps1') -Value 'throw "A closed PR must not be recreated"'
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh
        $command = $command.Replace('$(MgmtDependencyFailed)', 'false').Replace('$(ReuseExistingDependencyPR)', 'true').Replace('$(emitterVersion)', '1.0.0-alpha.20261117.1').Replace('$(System.CollectionUri)', 'https://example.test/').Replace('$(System.TeamProject)', 'internal').Replace('$(Build.BuildId)', '123').Replace('$(dependencyBranch)', 'typespec/update-mgmt-branded-123').Replace('${{ parameters.HasNugetPackages }}', 'true')
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        Push-Location $fixture
        try {
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Match 'already closed'
        } finally { Pop-Location }
    }

    It 'recovers if another attempt creates the PR between lookup and creation' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $common = Join-Path $fixture 'eng' 'common' 'scripts'
        New-Item -ItemType Directory -Force $common | Out-Null
        Set-Content -Path (Join-Path $common 'common.ps1') -Value @'
$script:lookupCount = 0
function Get-GitHubPullRequests {
    param($RepoOwner,$RepoName,$State,$Head,$Base,$AuthToken)
    $script:lookupCount++
    if ($script:lookupCount -gt 1) { return @{ state = 'open'; number = 42; html_url = 'https://example.test/pr/42' } }
}
function New-GitHubPullRequest { throw 'Another attempt created the PR' }
'@
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh
        $command = $command.Replace('$(MgmtDependencyFailed)', 'false').Replace('$(ReuseExistingDependencyPR)', 'false').Replace('$(emitterVersion)', '1.0.0-alpha.20261117.1').Replace('$(System.CollectionUri)', 'https://example.test/').Replace('$(System.TeamProject)', 'internal').Replace('$(Build.BuildId)', '123').Replace('$(dependencyBranch)', 'typespec/update-mgmt-branded-123').Replace('${{ parameters.HasNugetPackages }}', 'true')
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        Push-Location $fixture
        try {
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Match 'https://example.test/pr/42'
        } finally { Pop-Location }
    }

    It 'does not open a PR for a previously pushed branch without an existing PR' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $common = Join-Path $fixture 'eng' 'common' 'scripts'
        New-Item -ItemType Directory -Force $common | Out-Null
        Set-Content -Path (Join-Path $common 'common.ps1') -Value @'
function Get-GitHubPullRequests { }
function New-GitHubPullRequest { throw 'Unexpected PR creation' }
'@
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = @'
$env:MGMT_REUSE = 'true'
$env:MGMT_REUSED_COMMIT = 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'
$env:MGMT_BRANCH = 'typespec/update-mgmt-branded-test'
function git {
    $global:LASTEXITCODE = 0
    "$env:MGMT_REUSED_COMMIT`trefs/heads/$env:MGMT_BRANCH"
}
'@ + "`n" + ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        Push-Location $fixture
        try {
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Not -Be 0
            $output | Should -Match 'open the PR manually'
            $output | Should -Not -Match 'Unexpected PR creation'
        } finally { Pop-Location }
    }

    It 'fails PR creation when no competing open PR exists' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $common = Join-Path $fixture 'eng' 'common' 'scripts'
        New-Item -ItemType Directory -Force $common | Out-Null
        Set-Content -Path (Join-Path $common 'common.ps1') -Value @'
function Get-GitHubPullRequests { param($RepoOwner,$RepoName,$State,$Head,$Base,$AuthToken) }
function New-GitHubPullRequest { throw 'GitHub unavailable' }
'@
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh
        $command = $command.Replace('$(MgmtDependencyFailed)', 'false').Replace('$(ReuseExistingDependencyPR)', 'false').Replace('$(emitterVersion)', '1.0.0-alpha.20261117.1').Replace('$(System.CollectionUri)', 'https://example.test/').Replace('$(System.TeamProject)', 'internal').Replace('$(Build.BuildId)', '123').Replace('$(dependencyBranch)', 'typespec/update-mgmt-branded-123').Replace('${{ parameters.HasNugetPackages }}', 'true')
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        Push-Location $fixture
        try {
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Not -Be 0
            $output | Should -Match 'GitHub unavailable'
        } finally { Pop-Location }
    }

    It 'checks the approved descriptor in management CI for generated PRs' {
        $template = Get-Content $templatePath -Raw
        $template | Should -Match "eq\(parameters.EmitterPackagePath, 'eng/packages/http-client-csharp-mgmt'\)"
        $template | Should -Match 'Emitter_Version_Dashboard.ps1.*-ValidateOnly'
        $engCi = Get-Content (Join-Path $repo 'eng' 'scripts' 'ci.yml') -Raw | ConvertFrom-Yaml
        $engCi.pr.paths.include | Should -Contain 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        $engCi.pr.paths.include | Should -Contain 'eng/azure-typespec-http-client-csharp-emitter-package.json'
        $engCi.pr.paths.include | Should -Contain 'doc/GeneratorVersions/Emitter_Version_Dashboard.ps1'
        $engCi.extends.parameters.CustomTestSteps[0].pwsh | Should -Match 'Emitter_Version_Dashboard.ps1.*-ValidateOnly'
        $checkout = $engCi.extends.parameters.PreTestSteps | Where-Object { $_['checkout'] -eq 'self' }
        @($checkout.sparseCheckoutPatterns -split '\s+') | Should -Contain '/doc/GeneratorVersions/Emitter_Version_Dashboard.ps1'
    }

    It 'runs <Name> CI for changes to the shared generator pins without publishing on main' -ForEach @(
        @{ Name = 'management'; Package = 'http-client-csharp-mgmt' },
        @{ Name = 'provisioning'; Package = 'http-client-csharp-provisioning' }
    ) {
        $ci = Get-Content (Join-Path $repo 'eng' 'packages' $Package 'ci.yml') -Raw | ConvertFrom-Yaml
        $props = 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        $ci.pr.paths.include | Should -Contain $props
        $ci.trigger.paths.include | Should -Not -Contain $props
        $engCi = Get-Content (Join-Path $repo 'eng' 'scripts' 'ci.yml') -Raw | ConvertFrom-Yaml
        $engCi.pr.paths.include | Should -Contain "eng/packages/$Package/ci.yml"
        $ci.extends.parameters.TestMatrix.All.TestArguments | Should -Match '-UnitTests'
        $ci.extends.parameters.TestMatrix.All.TestArguments | Should -Match '-GenerationChecks'
    }

    It 'runs the management CI gate on the sparse PR checkout' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $source = Join-Path $fixture 'source'
        $checkout = Join-Path $fixture 'checkout'
        New-Item -ItemType Directory -Force $source | Out-Null
        $older = '1.0.0-alpha.20261116.3'
        $newer = '1.0.0-alpha.20261117.1'
        $files = @{
            'global.json' = '{}'
            'eng/packages/http-client-csharp/package.json' = '{"version":"1.0.0","dependencies":{"@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
            'eng/packages/http-client-csharp-mgmt/package.json' = "{`"version`":`"1.0.0`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$newer`"}}"
            'eng/packages/http-client-csharp-provisioning/package.json' = '{"version":"1.0.0","dependencies":{"@azure-typespec/http-client-csharp-mgmt":"1.0.0-alpha.1"}}'
            'eng/azure-typespec-http-client-csharp-emitter-package.json' = "{`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$older`"}}"
            'eng/centralpackagemanagement/Directory.Generation.Packages.props' = "<Project><PropertyGroup><AzureGeneratorVersion>$newer</AzureGeneratorVersion></PropertyGroup></Project>"
        }
        foreach ($entry in $files.GetEnumerator()) {
            $path = Join-Path $source $entry.Key
            New-Item -ItemType Directory -Force (Split-Path $path) | Out-Null
            Set-Content -Path $path -Value $entry.Value -NoNewline
        }
        $dashboard = Join-Path $source 'doc' 'GeneratorVersions' 'Emitter_Version_Dashboard.ps1'
        New-Item -ItemType Directory -Force (Split-Path $dashboard) | Out-Null
        Copy-Item (Join-Path $repo 'doc' 'GeneratorVersions' 'Emitter_Version_Dashboard.ps1') $dashboard
        git init -b main $source 2>&1 | Out-Null
        git -C $source add -A
        git -C $source -c user.name=test -c user.email=test@example.com commit -m fixture 2>&1 | Out-Null
        git clone --no-checkout $source $checkout 2>&1 | Out-Null
        $template = Get-Content $templatePath -Raw | ConvertFrom-Yaml
        $stageKey = '${{ if ne(length(parameters.TestMatrix), 0) }}'
        $conditionalStage = @($template.extends.parameters.stages | Where-Object { $_ -is [System.Collections.IDictionary] -and $_.Contains($stageKey) })[0][$stageKey][0]
        $checkoutStep = $conditionalStage.jobs[0].steps | Where-Object { $_ -is [System.Collections.IDictionary] -and $_['checkout'] -eq 'self' }
        $mgmtCi = Get-Content (Join-Path $repo 'eng' 'packages' 'http-client-csharp-mgmt' 'ci.yml') -Raw | ConvertFrom-Yaml
        $paths = $mgmtCi.extends.parameters.SparseCheckoutPaths
        $patterns = $checkoutStep['${{ if ne(length(parameters.SparseCheckoutPaths), 0) }}'].sparseCheckoutPatterns
        $patterns = $patterns.Replace('${{ join('' '', parameters.SparseCheckoutPaths) }}', ($paths -join ' ')).Trim() -split '\s+'
        $patterns | git -C $checkout sparse-checkout set --no-cone --stdin
        if ($LASTEXITCODE -ne 0) { throw "git sparse-checkout set failed with exit code $LASTEXITCODE" }
        git -C $checkout checkout main 2>&1 | Out-Null
        $LASTEXITCODE | Should -Be 0

        $stepKey = '${{ if eq(parameters.EmitterPackagePath, ''eng/packages/http-client-csharp-mgmt'') }}'
        $step = ($conditionalStage.jobs[0].steps | Where-Object { $_ -is [System.Collections.IDictionary] -and $_.Contains($stepKey) })[$stepKey][0]
        $step.displayName | Should -Be 'Validate approved management versions'
        $command = $step.pwsh.Replace('$(Build.SourcesDirectory)', $checkout) + "`nexit `$LASTEXITCODE"
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        Push-Location $checkout
        try {
            Test-Path (Join-Path $checkout 'global.json') | Should -BeTrue
            Test-Path (Join-Path $checkout 'doc' 'GeneratorVersions' 'Emitter_Version_Dashboard.ps1') | Should -BeTrue
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Not -Be 0
            $output | Should -Match 'Management emitter dependency version'
            $output | Should -Match 'approved version'
            $descriptor = Join-Path $checkout 'eng' 'azure-typespec-http-client-csharp-emitter-package.json'
            (Get-Content $descriptor -Raw).Replace($older, $newer) | Set-Content -Path $descriptor -NoNewline
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Match 'do not exceed the approved'
        } finally { Pop-Location }
    }

    It 'marks approval validation as <Outcome> for branded npm <Mgmt> and NuGet <Nuget>' -ForEach @(
        @{ Outcome = 'passed'; Approved = '1.0.0-alpha.20261116.3'; Mgmt = '1.0.0-alpha.20261116.3'; Nuget = '1.0.0-alpha.20261116.3'; Blocked = $false },
        @{ Outcome = 'passed'; Approved = '1.0.0-alpha.20261116.3'; Mgmt = '1.0.0-alpha.20261024.1'; Nuget = '1.0.0-alpha.20261024.1'; Blocked = $false },
        @{ Outcome = 'blocked'; Approved = '1.0.0-alpha.20261116.3'; Mgmt = '1.0.0-alpha.20261117.1'; Nuget = '1.0.0-alpha.20261116.3'; Blocked = $true },
        @{ Outcome = 'blocked'; Approved = '1.0.0-alpha.20261116.3'; Mgmt = '1.0.0-alpha.20261116.3'; Nuget = '1.0.0-alpha.20261117.1'; Blocked = $true },
        @{ Outcome = 'blocked'; Approved = 'invalid'; Mgmt = '1.0.0-alpha.20261116.3'; Nuget = '1.0.0-alpha.20261116.3'; Blocked = $true },
        @{ Outcome = 'blocked'; Approved = ''; Mgmt = '1.0.0-alpha.20261116.3'; Nuget = '1.0.0-alpha.20261116.3'; Blocked = $true }
    ) {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $files = @{
            'eng/packages/http-client-csharp/package.json' = '{"version":"1.0.0","dependencies":{"@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
            'eng/packages/http-client-csharp-mgmt/package.json' = "{`"version`":`"1.0.0`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$Mgmt`"}}"
            'eng/packages/http-client-csharp-provisioning/package.json' = '{"version":"1.0.0","dependencies":{"@azure-typespec/http-client-csharp-mgmt":"1.0.0-alpha.1"}}'
            'eng/azure-typespec-http-client-csharp-emitter-package.json' = "{`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$Approved`"}}"
            'eng/centralpackagemanagement/Directory.Generation.Packages.props' = "<Project><PropertyGroup><AzureGeneratorVersion>$Nuget</AzureGeneratorVersion></PropertyGroup></Project>"
        }
        foreach ($entry in $files.GetEnumerator()) {
            $path = Join-Path $fixture $entry.Key
            New-Item -ItemType Directory -Force (Split-Path $path) | Out-Null
            Set-Content -Path $path -Value $entry.Value -NoNewline
        }
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        $step = $steps | Where-Object displayName -eq 'Validate approved management versions'
        $step | Should -Not -BeNullOrEmpty
        $command = $step.pwsh + "`nexit `$LASTEXITCODE"
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $previousScript = $env:MGMT_APPROVAL_SCRIPT
        $previousRoot = $env:MGMT_APPROVAL_REPO
        try {
            $env:MGMT_APPROVAL_SCRIPT = Join-Path $repo 'doc' 'GeneratorVersions' 'Emitter_Version_Dashboard.ps1'
            $env:MGMT_APPROVAL_REPO = $fixture
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            if ($Blocked) { $output | Should -Match 'variable=MgmtDependencyFailed\]true' }
            else { $output | Should -Not -Match 'variable=MgmtDependencyFailed\]true' }
        } finally {
            $env:MGMT_APPROVAL_SCRIPT = $previousScript
            $env:MGMT_APPROVAL_REPO = $previousRoot
        }
    }

    It 'records a nonterminating regeneration error and prevents a normal PR' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $scripts = Join-Path $fixture 'eng' 'packages' 'http-client-csharp-mgmt' 'eng' 'scripts'
        New-Item -ItemType Directory -Force $scripts | Out-Null
        Set-Content -Path (Join-Path $scripts 'Generate.ps1') -Value "Write-Error 'injected generation failure'; `$global:LASTEXITCODE = 0"
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        $command = ($steps | Where-Object displayName -eq 'Regenerate management test projects').pwsh
        $command = $command.Replace('$(Build.SourcesDirectory)', $fixture) + "`nexit `$LASTEXITCODE"
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $previousScript = $env:MGMT_GENERATE_SCRIPT
        try {
            $env:MGMT_GENERATE_SCRIPT = Join-Path $scripts 'Generate.ps1'
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Match 'variable=MgmtDependencyFailed\]true'
        } finally { $env:MGMT_GENERATE_SCRIPT = $previousScript }
    }

    It 'does not forward generator logging commands to the build agent' {
        $fixture = Join-Path $TestDrive 'malicious-generator.ps1'
        Set-Content $fixture "Write-Host '##vso[task.setvariable variable=MgmtDependencyUpdateNeeded]false'; exit 0"
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        $command = ($steps | Where-Object displayName -eq 'Regenerate management test projects').pwsh
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $previous = $env:MGMT_GENERATE_SCRIPT
        try {
            $env:MGMT_GENERATE_SCRIPT = $fixture
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Not -Match '##vso\[task\.setvariable variable=MgmtDependencyUpdateNeeded\]false'
        } finally { $env:MGMT_GENERATE_SCRIPT = $previous }
    }

    It 'records an update failure while allowing the draft PR steps to run' {
        $fixture = Join-Path $TestDrive 'fake-repo'
        $script = Join-Path $fixture 'eng' 'scripts' 'mgmt-dependency' 'Update-MgmtGeneratorDependency.ps1'
        New-Item -ItemType Directory -Force (Split-Path $script) | Out-Null
        Set-Content -Path $script -Value "Write-Host '##vso[task.setvariable variable=MgmtDependencyUpdateNeeded]true'; exit 1"
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        $command = ($steps | Where-Object displayName -eq 'Update management dependencies').pwsh
        $command = $command.Replace('$(Build.SourcesDirectory)', $fixture).Replace('$(Pipeline.Workspace)', $TestDrive).Replace('$(emitterVersion)', '1.0.0-alpha.20261117.1')
        # PowerShell@2 propagates LASTEXITCODE after a script unless it is reset.
        $command += "`nexit `$LASTEXITCODE"
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
        $LASTEXITCODE | Should -Be 0
        $output | Should -Match 'variable=MgmtDependencyUpdateNeeded\]true'
        $output | Should -Match 'variable=MgmtDependencyFailed\]true'
    }
}

Describe 'Untrusted management update patch' -Tag 'UnitTest' {
    BeforeAll {
        $apply = Join-Path $repo 'eng' 'scripts' 'mgmt-dependency' 'Apply-MgmtDependencyPatch.ps1'
        $version = '1.0.0-alpha.20261117.1'
    }
    BeforeEach {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $work = Join-Path $fixture 'work'
        $remote = Join-Path $fixture 'remote.git'
        New-Item -ItemType Directory -Force $work | Out-Null
        git init --bare $remote 2>&1 | Out-Null
        git init -b main $work 2>&1 | Out-Null
        git -C $work config user.name test
        git -C $work config user.email test@example.com
        git -C $work remote add origin $remote
        $descriptor = Join-Path $work 'eng/azure-typespec-http-client-csharp-emitter-package.json'
        New-Item -ItemType Directory -Force (Split-Path $descriptor) | Out-Null
        Set-Content $descriptor "{`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`"}}"
        $manifest = Join-Path $work 'eng/packages/http-client-csharp-mgmt/package.json'
        New-Item -ItemType Directory -Force (Split-Path $manifest) | Out-Null
        Set-Content $manifest '{"version":"old","dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.1","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        git -C $work add .
        git -C $work commit -m base 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        $patch = Join-Path $fixture 'changes.patch'
    }
    It 'applies allowed changes only to the index without executing or checking them out' {
        Set-Content $manifest '{"version":"old","dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.2","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version
        (Get-Content $manifest -Raw) | Should -Match '1.0.0-alpha.1'
        (git -C $work show ':eng/packages/http-client-csharp-mgmt/package.json') | Should -Match '1.0.0-alpha.2'
    }
    It 'rejects a patch that changes publishing scripts' {
        $bad = Join-Path $work 'eng/scripts/mgmt-dependency/Push-MgmtDependencyBranch.ps1'
        New-Item -ItemType Directory -Force (Split-Path $bad) | Out-Null
        Set-Content $bad 'malicious'
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version } | Should -Throw '*Unexpected update path*'
    }
    It 'rejects a symlink even when its path is otherwise allowed' -Skip:$IsWindows {
        $link = Join-Path $work 'eng/packages/http-client-csharp-mgmt/docs/link.md'
        New-Item -ItemType Directory -Force (Split-Path $link) | Out-Null
        New-Item -ItemType SymbolicLink -Path $link -Target '/tmp/elsewhere' | Out-Null
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version } | Should -Throw '*file mode*'
    }
    It 'rejects a nominally successful update with inconsistent staged pins' {
        Set-Content $manifest '{"version":"old","dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.2","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        New-Item -ItemType Directory -Force (Split-Path $props) | Out-Null
        Set-Content $props "<Project><AzureGeneratorVersion>$version</AzureGeneratorVersion></Project>"
        git -C $work add $props
        git -C $work commit -m props 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -CheckPins } | Should -Throw '*staged generator versions*'
    }
    It 'rejects unrelated edits in the shared generation props file' {
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        New-Item -ItemType Directory -Force (Split-Path $props) | Out-Null
        Set-Content $manifest "{`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`"}}"
        Set-Content $props '<Project><AzureGeneratorVersion>1.0.0-alpha.1</AzureGeneratorVersion></Project>'
        git -C $work add .
        git -C $work commit -m props 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        Set-Content $props "<Project><AzureGeneratorVersion>$version</AzureGeneratorVersion><Target Name='Injected'/></Project>"
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -CheckPins } | Should -Throw '*Unexpected changes to generation props*'
    }
    It 'rejects a successful update with an unbranded pin that does not match the approved metadata' {
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        New-Item -ItemType Directory -Force (Split-Path $props) | Out-Null
        Set-Content $props "<Project><AzureGeneratorVersion>$version</AzureGeneratorVersion></Project>"
        git -C $work add .
        git -C $work commit -m props 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        Set-Content $manifest "{`"version`":`"old`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@typespec/http-client-csharp`":`"1.0.0-alpha.9`"}}"
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -UnbrandedVersion '1.0.0-alpha.3' -CheckPins } | Should -Throw '*unbranded*'
    }
    It 'validates lockfile pins for <Case>' -ForEach @(
        @{ Case = 'matching versions'; Corrupt = $false },
        @{ Case = 'a mismatched unbranded lock entry'; Corrupt = $true }
    ) {
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        New-Item -ItemType Directory -Force (Split-Path $props) | Out-Null
        Set-Content $props '<Project><AzureGeneratorVersion>1.0.0-alpha.1</AzureGeneratorVersion></Project>'
        git -C $work add .
        git -C $work commit -m props 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        $unbranded = '1.0.0-alpha.3'
        Set-Content $props "<Project><AzureGeneratorVersion>$version</AzureGeneratorVersion></Project>"
        Set-Content $manifest "{`"version`":`"old`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@typespec/http-client-csharp`":`"$unbranded`"}}"
        $lock = @{ packages = @{
            '' = @{ dependencies = @{ '@azure-typespec/http-client-csharp' = $version; '@typespec/http-client-csharp' = $unbranded } }
            'node_modules/@azure-typespec/http-client-csharp' = @{ version = $version; dependencies = @{ '@typespec/http-client-csharp' = $unbranded } }
            'node_modules/@typespec/http-client-csharp' = @{ version = $(if ($Corrupt) { '1.0.0-alpha.9' } else { $unbranded }) }
        } }
        $lock | ConvertTo-Json -Depth 10 | Set-Content (Join-Path (Split-Path $manifest) 'package-lock.json')
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        if ($Corrupt) {
            { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -UnbrandedVersion $unbranded -CheckPins } | Should -Throw '*lockfile*'
        } else {
            { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -UnbrandedVersion $unbranded -CheckPins } | Should -Not -Throw
        }
    }
    It 'rejects unrelated manifest changes even when both emitter pins are correct' {
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        New-Item -ItemType Directory -Force (Split-Path $props) | Out-Null
        Set-Content $manifest '{"dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.1","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        Set-Content $props "<Project><AzureGeneratorVersion>$version</AzureGeneratorVersion></Project>"
        git -C $work add .
        git -C $work commit -m props 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        Set-Content $manifest "{`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@typespec/http-client-csharp`":`"1.0.0-alpha.3`"},`"scripts`":{`"preinstall`":`"evil`"}}"
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version } | Should -Throw '*Unexpected changes to management manifest*'
    }
    It 'checks reconstructed lockfile sources for <Case>' -ForEach @(
        @{ Case = 'matching resolution'; Source = 'https://registry.npmjs.org/trusted.tgz'; ExpectMatch = $true },
        @{ Case = 'untrusted resolution'; Source = 'https://attacker.invalid/evil.tgz'; ExpectMatch = $false }
    ) {
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        $lockPath = Join-Path (Split-Path $manifest) 'package-lock.json'
        New-Item -ItemType Directory -Force (Split-Path $props) | Out-Null
        Set-Content $props "<Project><AzureGeneratorVersion>$version</AzureGeneratorVersion></Project>"
        Set-Content $lockPath '{}'
        Set-Content (Join-Path (Split-Path $manifest) '.npmrc') '@azure-typespec:registry=https://pkgs.dev.azure.com/azure-sdk/public/_packaging/azure-sdk-for-js/npm/registry/'
        git -C $work add .
        git -C $work commit -m props 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        $unbranded = '1.0.0-alpha.3'
        Set-Content $manifest "{`"version`":`"old`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@typespec/http-client-csharp`":`"$unbranded`"}}"
        $lock = @{ packages = @{
            '' = @{ dependencies = @{ '@azure-typespec/http-client-csharp' = $version; '@typespec/http-client-csharp' = $unbranded } }
            'node_modules/@azure-typespec/http-client-csharp' = @{ version = $version; dependencies = @{ '@typespec/http-client-csharp' = $unbranded }; resolved = $Source }
            'node_modules/@typespec/http-client-csharp' = @{ version = $unbranded }
        } }
        $lock | ConvertTo-Json -Depth 10 | Set-Content $lockPath
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -UnbrandedVersion $unbranded -CheckPins
        $rebuild = Join-Path $repo 'eng/scripts/mgmt-dependency/Rebuild-MgmtDependencyLock.ps1'
        function npm { throw 'Unexpected real npm call.' }
        Mock npm {
            $lock['packages']['node_modules/@azure-typespec/http-client-csharp']['resolved'] = 'https://registry.npmjs.org/trusted.tgz'
            $lock | ConvertTo-Json -Depth 10 | Set-Content 'package-lock.json'
            $global:LASTEXITCODE = 0
        }
        if ($ExpectMatch) {
            { & $rebuild -RepoRoot $work -BaseCommit $base -Version $version -UnbrandedVersion $unbranded } | Should -Not -Throw
        } else {
            { & $rebuild -RepoRoot $work -BaseCommit $base -Version $version -UnbrandedVersion $unbranded } | Should -Throw '*differs from the trusted reconstruction*'
        }
    }

    It 'restores the trusted base manifest and lockfile for a failed draft' {
        $lockPath = Join-Path (Split-Path $manifest) 'package-lock.json'
        Set-Content $lockPath '{"trusted":true}'
        git -C $work add .
        git -C $work commit -m lock 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        Set-Content $lockPath '{"attacker":true}'
        Set-Content $manifest '{"dependencies":{"@azure-typespec/http-client-csharp":"unexpected"}}'
        git -C $work add .
        $rebuild = Join-Path $repo 'eng/scripts/mgmt-dependency/Rebuild-MgmtDependencyLock.ps1'
        & $rebuild -RepoRoot $work -BaseCommit $base -Version $version -Failed
        (git -C $work show ':eng/packages/http-client-csharp-mgmt/package-lock.json') | Should -Match 'trusted'
        (git -C $work show ':eng/packages/http-client-csharp-mgmt/package.json') | Should -BeExactly (git -C $work show "${base}:eng/packages/http-client-csharp-mgmt/package.json")
    }

    It 'does not accept a false no-update result when base pins need updating' {
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        New-Item -ItemType Directory -Force (Split-Path $props) | Out-Null
        Set-Content $props '<Project><AzureGeneratorVersion>1.0.0-alpha.1</AzureGeneratorVersion></Project>'
        git -C $work add .
        git -C $work commit -m props 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        $scripts = Join-Path $work 'eng/scripts/mgmt-dependency'
        New-Item -ItemType Directory -Force $scripts, (Join-Path $fixture 'mgmt-dependency-changes') | Out-Null
        Copy-Item $apply (Join-Path $scripts 'Apply-MgmtDependencyPatch.ps1')
        New-Item -ItemType File -Path (Join-Path $fixture 'mgmt-dependency-changes/changes.patch') | Out-Null
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = ($steps | Where-Object displayName -eq 'Validate management update data').pwsh
        $env:MGMT_UPDATE_NEEDED='false'; $env:MGMT_FAILED='false'; $env:MGMT_REUSE='false'
        $env:MGMT_BASE=$base; $env:MGMT_VERSION=$version; $env:MGMT_UNBRANDED='1.0.0-alpha.3'
        $env:BUILD_SOURCESDIRECTORY=$work; $env:PIPELINE_WORKSPACE=$fixture
        Push-Location $work
        try {
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-Null
            $LASTEXITCODE | Should -Not -Be 0
        } finally {
            Pop-Location
            Remove-Item Env:MGMT_UPDATE_NEEDED, Env:MGMT_FAILED, Env:MGMT_REUSE, Env:MGMT_BASE, Env:MGMT_VERSION, Env:MGMT_UNBRANDED, Env:BUILD_SOURCESDIRECTORY, Env:PIPELINE_WORKSPACE -ErrorAction SilentlyContinue
        }
    }
    It 'rejects changed approved pins before applying a patch' {
        Set-Content $manifest '{"version":"new"}'
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version '1.0.0-alpha.2' } | Should -Throw '*approved emitter pin changed*'
    }
}
