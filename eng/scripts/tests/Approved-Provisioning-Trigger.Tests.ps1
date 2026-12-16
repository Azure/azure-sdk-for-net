#Requires -Version 7.0
. (Join-Path $PSScriptRoot '..' '..' 'common' 'scripts' 'Helpers' 'PSModule-Helpers.ps1')
Install-ModuleIfNotInstalled 'Pester' '5.3.3' | Import-Module
Install-ModuleIfNotInstalled 'powershell-yaml' '0.4.1' | Import-Module

BeforeAll {
    $repo = Resolve-Path (Join-Path $PSScriptRoot '..' '..' '..')
    $comparisonScript = Join-Path $repo 'eng' 'scripts' 'provisioning-dependency' 'Get-ProvisioningGeneratorPinChange.ps1'
}

Describe 'Approved provisioning dependency trigger' -Tag 'UnitTest' {
    It 'runs independently on main shared generator pin changes, not provisioning release publishing' {
        $pipelinePath = Join-Path $repo 'eng' 'pipelines' 'update-provisioning-generator-dependency.yml'
        Test-Path $pipelinePath | Should -BeTrue
        $pipeline = Get-Content $pipelinePath -Raw | ConvertFrom-Yaml
        $pipeline.trigger.branches.include | Should -Be @('main')
        $pipeline.trigger.paths.include | Should -Be @('eng/centralpackagemanagement/Directory.Generation.Packages.props')
        $pipeline.pr | Should -Be 'none'
        $provCi = Get-Content (Join-Path $repo 'eng' 'packages' 'http-client-csharp-provisioning' 'ci.yml') -Raw | ConvertFrom-Yaml
        $provCi.trigger.paths.include | Should -Not -Contain 'eng/pipelines/templates/stages/update-provisioning-generator-dependency.yml'
        $template = Get-Content (Join-Path $repo 'eng' 'pipelines' 'templates' 'archetype-typespec-emitter.yml') -Raw
        $template | Should -Not -Match 'stages/update-provisioning-generator-dependency.yml'
    }

    It 'uses the authenticated mirror for scoped metadata even when a user config conflicts' {
        $stage = Get-Content (Join-Path $repo 'eng' 'pipelines' 'templates' 'stages' 'update-provisioning-generator-dependency.yml') -Raw | ConvertFrom-Yaml
        $steps = @($stage.stages[0].jobs[1].steps)
        $authIndex = [array]::FindIndex($steps, [Predicate[object]]{ param($s) $s.template -like '*create-authenticated-npmrc.yml' })
        $metadataIndex = [array]::FindIndex($steps, [Predicate[object]]{ param($s) $s.displayName -eq 'Retrieve exact approved npm package metadata' })
        $authIndex | Should -BeGreaterOrEqual 0
        $metadataIndex | Should -BeGreaterThan $authIndex
        $step = $steps[$metadataIndex]
        $mirror = 'https://pkgs.dev.azure.com/azure-sdk/public/_packaging/azure-sdk-for-js/npm/registry/'
        $step.pwsh | Should -Match ([regex]::Escape("--@azure-typespec:registry=$mirror"))
        $step.env.npm_config_userconfig | Should -Be '$(provNpmrcPath)'
        $config = Join-Path $TestDrive 'conflicting-npmrc'
        '@azure-typespec:registry=http://127.0.0.1:9/' | Set-Content $config
        $npmExe = (Get-Command npm -CommandType Application | Select-Object -First 1).Source
        $output = & $npmExe config get '@azure-typespec:registry' "--userconfig=$config" "--registry=$mirror" "--@azure-typespec:registry=$mirror"
        $LASTEXITCODE | Should -Be 0
        $output.TrimEnd('/') | Should -BeExactly $mirror.TrimEnd('/')
    }
}

Describe 'Shared Azure generator pin comparison for provisioning' -Tag 'UnitTest' {
    BeforeEach {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        New-Item -ItemType Directory -Force (Join-Path $fixture 'eng' 'centralpackagemanagement') | Out-Null
        git init -b main $fixture 2>&1 | Out-Null
        git -C $fixture config user.name test
        git -C $fixture config user.email test@example.com
        $props = Join-Path $fixture 'eng' 'centralpackagemanagement' 'Directory.Generation.Packages.props'
        $descriptor = Join-Path $fixture 'eng' 'azure-typespec-http-client-csharp-emitter-package.json'
        '<Project><PropertyGroup><UnbrandedGeneratorVersion>1.0.0-alpha.1</UnbrandedGeneratorVersion><AzureGeneratorVersion>1.0.0-alpha.1</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        '{"dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.2"}}' | Set-Content $descriptor
        git -C $fixture add .
        git -C $fixture commit -m initial 2>&1 | Out-Null
        $base = git -C $fixture rev-parse HEAD
    }

    It 'does nothing when only an unrelated generator property changes' {
        '<Project><PropertyGroup><UnbrandedGeneratorVersion>1.0.0-alpha.9</UnbrandedGeneratorVersion><AzureGeneratorVersion>1.0.0-alpha.1</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am unrelated 2>&1 | Out-Null
        $source = git -C $fixture rev-parse HEAD
        $output = & $comparisonScript -RepoRoot $fixture -SourceVersion $source -PreviousVersion $base 6>&1 | Out-String
        $output | Should -Match 'variable=pinChanged;isOutput=true\]False'
    }

    It 'detects a changed AzureGeneratorVersion pin even when a later commit changes another property' {
        '<Project><PropertyGroup><UnbrandedGeneratorVersion>1.0.0-alpha.1</UnbrandedGeneratorVersion><AzureGeneratorVersion>1.0.0-alpha.2</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am pin 2>&1 | Out-Null
        '<Project><PropertyGroup><UnbrandedGeneratorVersion>1.0.0-alpha.9</UnbrandedGeneratorVersion><AzureGeneratorVersion>1.0.0-alpha.2</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am unrelated 2>&1 | Out-Null
        $source = git -C $fixture rev-parse HEAD
        $output = & $comparisonScript -RepoRoot $fixture -SourceVersion $source -PreviousVersion $base 6>&1 | Out-String
        $output | Should -Match 'variable=pinChanged;isOutput=true\]True'
        $output | Should -Match 'variable=emitterVersion;isOutput=true\]1\.0\.0-alpha\.2'
    }

    It 'rejects a non-exact AzureGeneratorVersion pin' {
        '<Project><PropertyGroup><AzureGeneratorVersion>^1.0.0</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am invalid 2>&1 | Out-Null
        $source = git -C $fixture rev-parse HEAD
        { & $comparisonScript -RepoRoot $fixture -SourceVersion $source -PreviousVersion $base } | Should -Throw '*exact version*'
    }

    It 'rejects an AzureGeneratorVersion pin newer than the approved emitter descriptor' {
        '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.3</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am unapproved 2>&1 | Out-Null
        $source = git -C $fixture rev-parse HEAD
        { & $comparisonScript -RepoRoot $fixture -SourceVersion $source -PreviousVersion $base } | Should -Throw '*exceeds the approved*'
    }
}

Describe 'Provisioning pipeline approval baseline' -Tag 'UnitTest' {
    BeforeAll {
        $stage = Get-Content (Join-Path $repo 'eng' 'pipelines' 'templates' 'stages' 'update-provisioning-generator-dependency.yml') -Raw | ConvertFrom-Yaml
        $approvalStep = @($stage.stages[0].jobs[0].steps | Where-Object name -eq 'approval')[0]
        $approvalScript = [scriptblock]::Create($approvalStep.pwsh)
    }
    BeforeEach {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        New-Item -ItemType Directory -Force (Join-Path $fixture 'eng' 'centralpackagemanagement'), (Join-Path $fixture 'eng' 'scripts' 'provisioning-dependency') | Out-Null
        git init -b main $fixture 2>&1 | Out-Null
        git -C $fixture config user.name test
        git -C $fixture config user.email test@example.com
        $props = Join-Path $fixture 'eng' 'centralpackagemanagement' 'Directory.Generation.Packages.props'
        $descriptor = Join-Path $fixture 'eng' 'azure-typespec-http-client-csharp-emitter-package.json'
        '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.1</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        '{"dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.2"}}' | Set-Content $descriptor
        git -C $fixture add .
        git -C $fixture commit -m initial 2>&1 | Out-Null
        Copy-Item $comparisonScript (Join-Path $fixture 'eng' 'scripts' 'provisioning-dependency' 'Get-ProvisioningGeneratorPinChange.ps1')
        $source = git -C $fixture rev-parse HEAD
        $env:BUILD_SOURCEVERSION = $source
        $env:BUILD_SOURCESDIRECTORY = $fixture
        $env:BUILD_BUILDID = '10'
        $env:BUILD_REASON = 'Manual'
        $env:SYSTEM_TEAMPROJECT = 'test'
        $env:SYSTEM_COLLECTIONURI = 'https://example.test/'
        $env:SYSTEM_DEFINITIONID = '1'
        $env:SYSTEM_ACCESSTOKEN = 'test-token'
        $env:SEED_BASELINE = 'True'
        $env:RETRY_APPROVED_VERSION = 'False'
        Push-Location $fixture
        Mock Invoke-RestMethod { return @{ value = @() } }
    }
    AfterEach {
        Pop-Location
        foreach ($name in @('BUILD_SOURCEVERSION','BUILD_SOURCESDIRECTORY','BUILD_BUILDID','BUILD_REASON','SYSTEM_TEAMPROJECT','SYSTEM_COLLECTIONURI','SYSTEM_DEFINITIONID','SYSTEM_ACCESSTOKEN','SEED_BASELINE','RETRY_APPROVED_VERSION')) {
            [Environment]::SetEnvironmentVariable($name, $null)
        }
    }
    It 'seeds the initial main version without starting the updater' {
        $output = & $approvalScript 6>&1 | Out-String
        $output | Should -Match 'variable=pinChanged;isOutput=true\]False'
        $output | Should -Match 'variable=emitterVersion;isOutput=true\]1\.0\.0-alpha\.1'
    }
    It 'fails closed when no baseline has been seeded' {
        $env:SEED_BASELINE = 'False'
        $env:BUILD_REASON = 'IndividualCI'
        { & $approvalScript } | Should -Throw '*SeedBaseline=true*'
    }
    It 'refuses a combined seed and retry request' {
        $env:RETRY_APPROVED_VERSION = 'True'
        { & $approvalScript } | Should -Throw '*cannot seed and retry*'
    }
    It 'does not allow CI to seed a baseline' {
        $env:BUILD_REASON = 'IndividualCI'
        { & $approvalScript } | Should -Throw '*only be seeded by a manual run*'
    }
    It 'does not silently replace an existing baseline' {
        Mock Invoke-RestMethod { return @{ value = @(@{ id = 1; sourceVersion = 'seed' }) } }
        { & $approvalScript } | Should -Throw '*already been seeded*'
    }
    It 'allows a manual retry even if the previous CI run used the same pin' {
        $env:SEED_BASELINE = 'False'
        $env:RETRY_APPROVED_VERSION = 'True'
        $gitBinary = (Get-Command git -CommandType Application | Select-Object -First 1).Source
        Mock git { if ($args[0] -eq 'fetch') { $global:LASTEXITCODE = 0 } else { & $gitBinary @args } }
        Mock Invoke-RestMethod { return @{ value = @(@{ id = 1; sourceVersion = $source; reason = 'individualCI' }) } }
        $output = & $approvalScript 6>&1 | Out-String
        $output | Should -Match 'variable=pinChanged;isOutput=true\]True'
    }
    It 'refuses a forced retry on automatic CI' {
        $env:SEED_BASELINE = 'False'
        $env:RETRY_APPROVED_VERSION = 'True'
        $env:BUILD_REASON = 'IndividualCI'
        $gitBinary = (Get-Command git -CommandType Application | Select-Object -First 1).Source
        Mock git { if ($args[0] -eq 'fetch') { $global:LASTEXITCODE = 0 } else { & $gitBinary @args } }
        Mock Invoke-RestMethod { return @{ value = @(@{ id = 1; sourceVersion = $source; reason = 'individualCI' }) } }
        { & $approvalScript } | Should -Throw '*only be retried by a manual run*'
    }
    It 'retries a pin when the previous CI run is <Result>' -ForEach @(
        @{ Result = 'failed'; Status = 'completed' },
        @{ Result = 'canceled'; Status = 'completed' },
        @{ Result = $null; Status = 'inProgress' }
    ) {
        $baseline = $source
        '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.2</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am pin 2>&1 | Out-Null
        $attempt = git -C $fixture rev-parse HEAD
        '<Project><PropertyGroup><UnbrandedGeneratorVersion>1.0.0-alpha.9</UnbrandedGeneratorVersion><AzureGeneratorVersion>1.0.0-alpha.2</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am unrelated 2>&1 | Out-Null
        $env:BUILD_SOURCEVERSION = git -C $fixture rev-parse HEAD
        $env:BUILD_REASON = 'IndividualCI'
        $env:SEED_BASELINE = 'False'
        $gitBinary = (Get-Command git -CommandType Application | Select-Object -First 1).Source
        Mock git {
            if ($args[0] -eq 'fetch') { $global:LASTEXITCODE = 0 }
            else { & $gitBinary @args }
        }
        Mock Invoke-RestMethod {
            $success = @{ id = 1; reason = 'manual'; status = 'completed'; result = 'succeeded'; sourceVersion = $baseline }
            if ($Uri -match 'resultFilter=succeeded' -and $Uri -match 'statusFilter=completed') { return @{ value = @($success) } }
            return @{ value = @(@{ id = 9; reason = 'individualCI'; status = $Status; result = $Result; sourceVersion = $attempt }, $success) }
        }
        $output = & $approvalScript 6>&1 | Out-String
        $output | Should -Match 'variable=pinChanged;isOutput=true\]True'
    }

    It 'compares with the previous CI run across multiple commits' {
        $baseline = $source
        '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.2</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am pin 2>&1 | Out-Null
        '<Project><PropertyGroup><UnbrandedGeneratorVersion>1.0.0-alpha.9</UnbrandedGeneratorVersion><AzureGeneratorVersion>1.0.0-alpha.2</AzureGeneratorVersion></PropertyGroup></Project>' | Set-Content $props
        git -C $fixture commit -am unrelated 2>&1 | Out-Null
        $env:BUILD_SOURCEVERSION = git -C $fixture rev-parse HEAD
        $env:BUILD_REASON = 'IndividualCI'
        $env:SEED_BASELINE = 'False'
        $gitBinary = (Get-Command git -CommandType Application | Select-Object -First 1).Source
        Mock git {
            if ($args[0] -eq 'fetch') { $global:LASTEXITCODE = 0 }
            else { & $gitBinary @args }
        }
        Mock Invoke-RestMethod {
            if ($Uri -match 'resultFilter=succeeded') { return @{ value = @(@{ id = 1; sourceVersion = $baseline }) } }
            return @{ value = @(@{ id = 9; reason = 'individualCI'; sourceVersion = $baseline }) }
        }
        $output = & $approvalScript 6>&1 | Out-String
        $output | Should -Match 'variable=pinChanged;isOutput=true\]True'
        $output | Should -Match 'variable=emitterVersion;isOutput=true\]1\.0\.0-alpha\.2'
    }
}
