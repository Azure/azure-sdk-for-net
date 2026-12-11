#Requires -Version 7.0
. (Join-Path $PSScriptRoot '..' '..' 'common' 'scripts' 'Helpers' 'PSModule-Helpers.ps1')
Install-ModuleIfNotInstalled 'Pester' '5.3.3' | Import-Module
Install-ModuleIfNotInstalled 'powershell-yaml' '0.4.1' | Import-Module

BeforeAll {
    $repo = Resolve-Path (Join-Path $PSScriptRoot '..' '..' '..')
    $pipelinePath = Join-Path $repo 'eng' 'pipelines' 'templates' 'stages' 'update-provisioning-generator-dependency.yml'
    $provCiPath = Join-Path $repo 'eng' 'packages' 'http-client-csharp-provisioning' 'ci.yml'
}

Describe 'Provisioning generator dependency automation' -Tag 'UnitTest' {
    It 'keeps updater changes out of provisioning generator CI and validates them in eng CI' {
        $provCi = Get-Content $provCiPath -Raw | ConvertFrom-Yaml
        $provCi.trigger.paths.include | Should -Not -Contain 'eng/pipelines/templates/stages/update-provisioning-generator-dependency.yml'
        $engCi = Get-Content (Join-Path $repo 'eng' 'scripts' 'ci.yml') -Raw | ConvertFrom-Yaml
        $engCi.trigger.paths.include | Should -Contain 'eng/pipelines/templates/stages/update-provisioning-generator-dependency.yml'
        $engCi.pr.paths.include | Should -Contain 'eng/pipelines/update-provisioning-generator-dependency.yml'
    }

    It 'restricts updates to changed shared pins on main' {
        $pipeline = Get-Content $pipelinePath -Raw | ConvertFrom-Yaml
        $stage = $pipeline.stages[0]
        $stage.condition | Should -Match 'refs/heads/main'
        $stage.jobs[1].dependsOn | Should -Contain 'ReadApproval'
        $stage.jobs[1].condition | Should -Match 'approval.pinChanged'
    }

    It 'isolates the credentialed publisher from the regeneration workspace' {
        $pipeline = Get-Content $pipelinePath -Raw | ConvertFrom-Yaml
        $jobs = @($pipeline.stages[0].jobs)
        $generator = @($jobs | Where-Object job -eq 'UpdateProvisioning')[0]
        $publisher = @($jobs | Where-Object job -eq 'PublishProvisioning')[0]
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
        $publisher = @($pipeline.stages[0].jobs | Where-Object job -eq 'PublishProvisioning')[0]
        $command = ($publisher.steps | Where-Object displayName -eq 'Validate provisioning update data').pwsh
        $marker = Join-Path $TestDrive 'publisher-injection-marker'
        $payload = "x' + `$([IO.File]::WriteAllText('$marker','owned')) + '"
        $command = $command.Replace('$(ProvisioningDependencyUpdateNeeded)', 'true').Replace('$(ProvisioningDependencyFailed)', $payload).Replace('$(ReuseExistingDependencyPR)', 'false')
        $env:PROV_UPDATE_NEEDED = 'true'
        $env:PROV_FAILED = $payload
        $env:PROV_REUSE = 'false'
        try {
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-Null
            Test-Path $marker | Should -BeFalse
        } finally {
            Remove-Item Env:PROV_UPDATE_NEEDED, Env:PROV_FAILED, Env:PROV_REUSE -ErrorAction SilentlyContinue
        }
    }

    It 'checks the matching NuGet publication and refreshes the GitHub token after regeneration' {
        $pipeline = Get-Content $pipelinePath -Raw
        $pipeline | Should -Match 'Verify matching NuGet publication'
        $pipeline | Should -Match 'azure.generator/index.json'
        $steps = @((ConvertFrom-Yaml $pipeline).stages[0].jobs[2].steps)
        $names = [array]@($steps | ForEach-Object { if ($_.displayName) { $_.displayName } else { $_.template } })
        [array]::IndexOf($names, 'Recheck NuGet publication on clean publisher') | Should -BeLessThan ([array]::IndexOf($names, 'Validate provisioning update data'))
        [array]::IndexOf($names, 'Recheck approval before publishing') | Should -BeLessThan ([array]::IndexOf($names, '/eng/common/pipelines/templates/steps/login-to-github.yml'))
        ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh | Should -Match '\$pr\.head\.sha -cne \$expectedCommit'
        $pipeline.IndexOf('login-to-github.yml') | Should -BeGreaterThan $pipeline.IndexOf('Regenerate provisioning test projects')
    }

    It 'creates branches atomically via GitHub API without force-pushing and reuses prior branches' {
        $pipeline = Get-Content $pipelinePath -Raw
        $pipeline | Should -Match 'ReuseExistingDependencyPR'
        $pipeline | Should -Match 'git ls-remote'
        $pipeline | Should -Match 'Failed: Update provisioning generator branded dependency'
        $pipeline | Should -Not -Match 'git-push-changes.yml'
        $pipeline | Should -Match 'Push-ProvisioningDependencyBranch.ps1'
        $pushScript = Get-Content (Join-Path $repo 'eng' 'scripts' 'provisioning-dependency' 'Push-ProvisioningDependencyBranch.ps1') -Raw
        $pushScript | Should -Not -Match 'git push'
        $pushScript | Should -Not -Match '--force'
        $pushScript | Should -Match '/git/refs'
    }

    It 'makes failed provisioning updater tests fail eng scripts CI' {
        $engCi = Get-Content (Join-Path $repo 'eng' 'scripts' 'ci.yml') -Raw
        $engCi | Should -Match 'Update-ProvisioningGeneratorDependency.Tests.ps1'
        $engCi | Should -Match 'Provisioning-Dependency-Pipeline.Tests.ps1'
        $engCi | Should -Match 'Approved-Provisioning-Trigger.Tests.ps1'
        $engCi | Should -Match 'CustomTestSteps'
        $engCi | Should -Match 'FailedContainersCount'
    }

    It 'regenerates all provisioning test projects and opens a draft on failure' {
        $pipeline = Get-Content $pipelinePath -Raw
        $pipeline | Should -Match 'http-client-csharp-provisioning/eng/scripts/Generate\.ps1'
        $pipeline | Should -Not -Match '(?i)-filter\b'
        $pipeline | Should -Match 'ProvisioningDependencyFailed'
        $pipeline | Should -Match '-(?:OpenAsDraft|Draft) \$failed'
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        foreach ($name in @('Install locked provisioning dependencies', 'Regenerate provisioning test projects')) {
            ($steps | Where-Object displayName -eq $name).condition | Should -Match "eq\(variables\['ProvisioningDependencyFailed'\], 'false'\)"
        }
        $publisherSteps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        ($publisherSteps | Where-Object displayName -eq 'Report failed update').condition | Should -Match "eq\(variables\['ProvisioningDependencyFailed'\], 'true'\)"
    }

    It 'detects an existing <Kind> branch without changing it' -ForEach @(
        @{ Kind = 'successful'; Subject = 'Update provisioning generator branded dependency to 1.0.0-alpha.20261117.1'; ExpectedFailure = $false },
        @{ Kind = 'failed'; Subject = 'Failed: Update provisioning generator branded dependency to 1.0.0-alpha.20261117.1'; ExpectedFailure = $true },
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
            git switch -c typespec/update-provisioning-branded-123 2>&1 | Out-Null
            Set-Content -Path 'file.txt' -Value 'update'
            git commit -am $Subject 2>&1 | Out-Null
            git push origin typespec/update-provisioning-branded-123 2>&1 | Out-Null
            $before = git rev-parse HEAD
            git switch main 2>&1 | Out-Null
            $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
            $command = ($steps | Where-Object displayName -eq 'Detect previous update attempt').pwsh
            $command = $command.Replace('$(dependencyBranch)', 'typespec/update-provisioning-branded-123').Replace('$(emitterVersion)', '1.0.0-alpha.20261117.1')
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Match 'variable=ReuseExistingDependencyPR\]true'
            if ($ExpectedFailure) { $output | Should -Match 'variable=ProvisioningDependencyFailed\]true' }
            else { $output | Should -Not -Match 'variable=ProvisioningDependencyFailed\]true' }
            (git rev-parse refs/heads/typespec/update-provisioning-branded-123) | Should -BeExactly $before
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
        git -C $work switch -c typespec/update-provisioning-branded-test 2>&1 | Out-Null
        $subject = 'Update provisioning generator branded dependency to 1.0.0-alpha.20261117.1'
        Set-Content (Join-Path $work 'file.txt') 'first'
        git -C $work commit -am $subject 2>&1 | Out-Null
        $oldCommit = git -C $work rev-parse HEAD
        Set-Content (Join-Path $work 'file.txt') 'changed'
        git -C $work commit --amend -am $subject 2>&1 | Out-Null
        git -C $work push origin typespec/update-provisioning-branded-test 2>&1 | Out-Null
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = ($steps | Where-Object displayName -eq 'Recheck reused branch').pwsh
        $env:PROV_REUSE = 'true'; $env:PROV_BRANCH = 'typespec/update-provisioning-branded-test'
        $env:PROV_REUSED_COMMIT = $oldCommit
        Push-Location $work
        try {
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-Null
            $LASTEXITCODE | Should -Not -Be 0
        } finally {
            Pop-Location
            Remove-Item Env:PROV_REUSE, Env:PROV_BRANCH, Env:PROV_REUSED_COMMIT -ErrorAction SilentlyContinue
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
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = @'
$env:PROV_FAILED = 'false'
$env:PROV_REUSE = 'true'
$env:PROV_PUSHED = 'false'
$env:PROV_REUSED_COMMIT = 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'
$env:PROV_VERSION = '1.0.0-alpha.20261117.1'
$env:PROV_BRANCH = 'typespec/update-provisioning-branded-123'
$env:SYSTEM_COLLECTIONURI = 'https://example.test/'
$env:SYSTEM_TEAMPROJECT = 'internal'
$env:BUILD_BUILDID = '123'
$env:GH_TOKEN = 'token'
function git { $global:LASTEXITCODE = 0; "$env:PROV_REUSED_COMMIT`trefs/heads/$env:PROV_BRANCH" }
'@ + "`n" + ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh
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
    if ($script:lookupCount -gt 1) { return @{ state = 'open'; number = 42; html_url = 'https://example.test/pr/42'; head = @{ sha = 'bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb' } } }
}
function New-GitHubPullRequest { throw 'Another attempt created the PR' }
'@
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = @'
$env:PROV_FAILED = 'false'
$env:PROV_REUSE = 'false'
$env:PROV_PUSHED = 'true'
$env:PROV_PUBLISHED_COMMIT = 'bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb'
$env:PROV_VERSION = '1.0.0-alpha.20261117.1'
$env:PROV_BRANCH = 'typespec/update-provisioning-branded-123'
$env:SYSTEM_COLLECTIONURI = 'https://example.test/'
$env:SYSTEM_TEAMPROJECT = 'internal'
$env:BUILD_BUILDID = '123'
$env:GH_TOKEN = 'token'
function git { $global:LASTEXITCODE = 0; "$env:PROV_PUBLISHED_COMMIT`trefs/heads/$env:PROV_BRANCH" }
'@ + "`n" + ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh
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
$env:PROV_REUSE = 'true'
$env:PROV_PUSHED = 'false'
$env:PROV_REUSED_COMMIT = 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'
$env:PROV_BRANCH = 'typespec/update-provisioning-branded-test'
$env:GH_TOKEN = 'token'
function git {
    $global:LASTEXITCODE = 0
    "$env:PROV_REUSED_COMMIT`trefs/heads/$env:PROV_BRANCH"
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
        $command = @'
$env:PROV_FAILED = 'false'
$env:PROV_REUSE = 'false'
$env:PROV_PUSHED = 'true'
$env:PROV_PUBLISHED_COMMIT = 'cccccccccccccccccccccccccccccccccccccccc'
$env:PROV_VERSION = '1.0.0-alpha.20261117.1'
$env:PROV_BRANCH = 'typespec/update-provisioning-branded-123'
$env:SYSTEM_COLLECTIONURI = 'https://example.test/'
$env:SYSTEM_TEAMPROJECT = 'internal'
$env:BUILD_BUILDID = '123'
$env:GH_TOKEN = 'token'
function git { $global:LASTEXITCODE = 0; "$env:PROV_PUBLISHED_COMMIT`trefs/heads/$env:PROV_BRANCH" }
'@ + "`n" + ($steps | Where-Object displayName -eq 'Create dependency update pull request').pwsh
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        Push-Location $fixture
        try {
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Not -Be 0
            $output | Should -Match 'GitHub unavailable'
        } finally { Pop-Location }
    }

    It 'records a nonterminating regeneration error and prevents a normal PR' {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $scripts = Join-Path $fixture 'eng' 'packages' 'http-client-csharp-provisioning' 'eng' 'scripts'
        New-Item -ItemType Directory -Force $scripts | Out-Null
        Set-Content -Path (Join-Path $scripts 'Generate.ps1') -Value "Write-Error 'injected generation failure'; `$global:LASTEXITCODE = 0"
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        $command = ($steps | Where-Object displayName -eq 'Regenerate provisioning test projects').pwsh + "`nexit `$LASTEXITCODE"
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $previousScript = $env:PROV_GENERATE_SCRIPT
        try {
            $env:PROV_GENERATE_SCRIPT = Join-Path $scripts 'Generate.ps1'
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Match 'variable=ProvisioningDependencyFailed\]true'
        } finally { $env:PROV_GENERATE_SCRIPT = $previousScript }
    }

    It 'does not forward generator logging commands to the build agent' {
        $fixture = Join-Path $TestDrive 'malicious-generator.ps1'
        Set-Content $fixture "Write-Host '##vso[task.setvariable variable=ProvisioningDependencyUpdateNeeded]false'; exit 0"
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        $command = ($steps | Where-Object displayName -eq 'Regenerate provisioning test projects').pwsh
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $previous = $env:PROV_GENERATE_SCRIPT
        try {
            $env:PROV_GENERATE_SCRIPT = $fixture
            $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
            $LASTEXITCODE | Should -Be 0
            $output | Should -Not -Match '##vso\[task\.setvariable variable=ProvisioningDependencyUpdateNeeded\]false'
        } finally { $env:PROV_GENERATE_SCRIPT = $previous }
    }

    It 'records an update failure while allowing the draft PR steps to run' {
        $fixture = Join-Path $TestDrive 'fake-repo'
        $script = Join-Path $fixture 'eng' 'scripts' 'provisioning-dependency' 'Update-ProvisioningGeneratorDependency.ps1'
        New-Item -ItemType Directory -Force (Split-Path $script) | Out-Null
        Set-Content -Path $script -Value "Write-Host '##vso[task.setvariable variable=ProvisioningDependencyUpdateNeeded]true'; exit 1"
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[1].steps)
        $command = ($steps | Where-Object displayName -eq 'Update provisioning dependencies').pwsh
        $command = $command.Replace('$(Build.SourcesDirectory)', $fixture).Replace('$(Agent.TempDirectory)', $TestDrive).Replace('$(emitterVersion)', '1.0.0-alpha.20261117.1')
        $command += "`nexit `$LASTEXITCODE"
        $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
        $output = & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-String
        $LASTEXITCODE | Should -Be 0
        $output | Should -Match 'variable=ProvisioningDependencyUpdateNeeded\]true'
        $output | Should -Match 'variable=ProvisioningDependencyFailed\]true'
    }
}

Describe 'Untrusted provisioning update patch' -Tag 'UnitTest' {
    BeforeAll {
        $apply = Join-Path $repo 'eng' 'scripts' 'provisioning-dependency' 'Apply-ProvisioningDependencyPatch.ps1'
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
        $props = Join-Path $work 'eng/centralpackagemanagement/Directory.Generation.Packages.props'
        $manifest = Join-Path $work 'eng/packages/http-client-csharp-provisioning/package.json'
        New-Item -ItemType Directory -Force (Split-Path $descriptor), (Split-Path $props), (Split-Path $manifest) | Out-Null
        Set-Content $descriptor "{`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`"}}"
        Set-Content $props "<Project><PropertyGroup><AzureGeneratorVersion>$version</AzureGeneratorVersion></PropertyGroup></Project>"
        Set-Content $manifest '{"version":"old","dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.1","@azure-typespec/http-client-csharp-mgmt":"1.0.0-alpha.1","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        git -C $work add .
        git -C $work commit -m base 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        $patch = Join-Path $fixture 'changes.patch'
    }

    It 'applies allowed changes only to the index without executing or checking them out' {
        Set-Content $manifest '{"version":"old","dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.2","@azure-typespec/http-client-csharp-mgmt":"1.0.0-alpha.1","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version
        (Get-Content $manifest -Raw) | Should -Match '1.0.0-alpha.1'
        (git -C $work show ':eng/packages/http-client-csharp-provisioning/package.json') | Should -Match '1.0.0-alpha.2'
    }

    It 'rejects edits to shared generation props' {
        Set-Content $props "<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.9</AzureGeneratorVersion></PropertyGroup></Project>"
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version } | Should -Throw '*Unexpected update path*'
    }

    It 'rejects a patch that changes publishing scripts' {
        $bad = Join-Path $work 'eng/scripts/provisioning-dependency/Push-ProvisioningDependencyBranch.ps1'
        New-Item -ItemType Directory -Force (Split-Path $bad) | Out-Null
        Set-Content $bad 'malicious'
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version } | Should -Throw '*Unexpected update path*'
    }

    It 'rejects a symlink even when its path is otherwise allowed' -Skip:$IsWindows {
        $link = Join-Path $work 'eng/packages/http-client-csharp-provisioning/generator/TestProjects/Local/link.cs'
        New-Item -ItemType Directory -Force (Split-Path $link) | Out-Null
        New-Item -ItemType SymbolicLink -Path $link -Target '/tmp/elsewhere' | Out-Null
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version } | Should -Throw '*file mode*'
    }

    It 'rejects a nominally successful update with inconsistent staged pins' {
        Set-Content $manifest '{"version":"old","dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.2","@azure-typespec/http-client-csharp-mgmt":"1.0.0-alpha.1","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -CheckPins } | Should -Throw '*staged generator versions*'
    }

    It 'rejects a successful update with an unbranded pin that does not match approved metadata' {
        Set-Content $manifest "{`"version`":`"old`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@azure-typespec/http-client-csharp-mgmt`":`"1.0.0-alpha.1`",`"@typespec/http-client-csharp`":`"1.0.0-alpha.9`"}}"
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version -UnbrandedVersion '1.0.0-alpha.3' -CheckPins } | Should -Throw '*unbranded*'
    }

    It 'validates lockfile pins for <Case>' -ForEach @(
        @{ Case = 'matching versions'; Corrupt = $false },
        @{ Case = 'a mismatched unbranded lock entry'; Corrupt = $true }
    ) {
        $unbranded = '1.0.0-alpha.3'
        Set-Content $manifest "{`"version`":`"old`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@azure-typespec/http-client-csharp-mgmt`":`"1.0.0-alpha.1`",`"@typespec/http-client-csharp`":`"$unbranded`"}}"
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

    It 'rejects unrelated manifest changes including management pin edits' {
        Set-Content $manifest "{`"version`":`"old`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@azure-typespec/http-client-csharp-mgmt`":`"1.0.0-alpha.9`",`"@typespec/http-client-csharp`":`"1.0.0-alpha.3`"}}"
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version $version } | Should -Throw '*Unexpected changes to provisioning manifest*'
    }

    It 'checks reconstructed lockfile sources for <Case>' -ForEach @(
        @{ Case = 'matching resolution'; Source = 'https://registry.npmjs.org/trusted.tgz'; ExpectMatch = $true },
        @{ Case = 'untrusted resolution'; Source = 'https://attacker.invalid/evil.tgz'; ExpectMatch = $false }
    ) {
        $lockPath = Join-Path (Split-Path $manifest) 'package-lock.json'
        Set-Content $lockPath '{}'
        Set-Content (Join-Path (Split-Path $manifest) '.npmrc') '@azure-typespec:registry=https://pkgs.dev.azure.com/azure-sdk/public/_packaging/azure-sdk-for-js/npm/registry/'
        git -C $work add .
        git -C $work commit -m lockbase 2>&1 | Out-Null
        git -C $work push origin main 2>&1 | Out-Null
        $base = git -C $work rev-parse HEAD
        $unbranded = '1.0.0-alpha.3'
        Set-Content $manifest "{`"version`":`"old`",`"dependencies`":{`"@azure-typespec/http-client-csharp`":`"$version`",`"@azure-typespec/http-client-csharp-mgmt`":`"1.0.0-alpha.1`",`"@typespec/http-client-csharp`":`"$unbranded`"}}"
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
        $rebuild = Join-Path $repo 'eng/scripts/provisioning-dependency/Rebuild-ProvisioningDependencyLock.ps1'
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
        $rebuild = Join-Path $repo 'eng/scripts/provisioning-dependency/Rebuild-ProvisioningDependencyLock.ps1'
        & $rebuild -RepoRoot $work -BaseCommit $base -Version $version -Failed
        (git -C $work show ':eng/packages/http-client-csharp-provisioning/package-lock.json') | Should -Match 'trusted'
        (git -C $work show ':eng/packages/http-client-csharp-provisioning/package.json') | Should -BeExactly (git -C $work show "${base}:eng/packages/http-client-csharp-provisioning/package.json")
    }

    It 'does not accept a false no-update result when base pins need updating' {
        $scripts = Join-Path $work 'eng/scripts/provisioning-dependency'
        New-Item -ItemType Directory -Force $scripts, (Join-Path $fixture 'provisioning-dependency-changes') | Out-Null
        Copy-Item $apply (Join-Path $scripts 'Apply-ProvisioningDependencyPatch.ps1')
        New-Item -ItemType File -Path (Join-Path $fixture 'provisioning-dependency-changes/changes.patch') | Out-Null
        $steps = @((Get-Content $pipelinePath -Raw | ConvertFrom-Yaml).stages[0].jobs[2].steps)
        $command = ($steps | Where-Object displayName -eq 'Validate provisioning update data').pwsh
        $env:PROV_UPDATE_NEEDED='false'; $env:PROV_FAILED='false'; $env:PROV_REUSE='false'
        $env:PROV_BASE=$base; $env:PROV_VERSION=$version; $env:PROV_UNBRANDED='1.0.0-alpha.3'
        $env:BUILD_SOURCESDIRECTORY=$work; $env:PIPELINE_WORKSPACE=$fixture
        Push-Location $work
        try {
            $encoded = [Convert]::ToBase64String([Text.Encoding]::Unicode.GetBytes($command))
            & pwsh -NoLogo -NoProfile -EncodedCommand $encoded 2>&1 | Out-Null
            $LASTEXITCODE | Should -Not -Be 0
        } finally {
            Pop-Location
            Remove-Item Env:PROV_UPDATE_NEEDED, Env:PROV_FAILED, Env:PROV_REUSE, Env:PROV_BASE, Env:PROV_VERSION, Env:PROV_UNBRANDED, Env:BUILD_SOURCESDIRECTORY, Env:PIPELINE_WORKSPACE -ErrorAction SilentlyContinue
        }
    }

    It 'rejects changed shared pins before applying a patch' {
        Set-Content $manifest '{"version":"old","dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.2","@azure-typespec/http-client-csharp-mgmt":"1.0.0-alpha.1","@typespec/http-client-csharp":"1.0.0-alpha.1"}}'
        git -C $work add .
        git -C $work diff --cached --binary --full-index "--output=$patch"
        git -C $work reset --hard HEAD 2>&1 | Out-Null
        { & $apply -RepoRoot $work -PatchPath $patch -BaseCommit $base -Version '1.0.0-alpha.2' } | Should -Throw '*shared AzureGeneratorVersion pin changed*'
    }
}
