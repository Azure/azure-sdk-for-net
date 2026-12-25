# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.
#Requires -Version 7.2

BeforeAll {
    . (Join-Path $PSScriptRoot 'shared/SampleCiHelpers.ps1')
}

Describe 'Standard Foundry pipeline bindings' {
    It 'uses checked-in provisioning, with no external fetch or integration secrets' {
        $pipeline = Get-Content -LiteralPath (Join-Path $PSScriptRoot '../../../tests.yml') -Raw
        $pipeline | Should -Match 'group: Foundry SDK Env Vars and Secrets'
        $pipeline | Should -Match 'Invoke-BundleProvisioning\.ps1'
        $pipeline | Should -Not -Match 'Get-SharedSampleResources|FOUNDRY_SDK_TEST_RESOURCES_URL|MCP_GITHUB_PAT|PROJ_CONN_OPEN_API_KEY'
        $pipeline | Should -Match '(?m)^      MODEL_PUBLISHER: OpenAI\r?$'
        $pipeline | Should -Match 'condition: always\(\)'
        $pipeline | Should -Match 'Remove-SampleResources\.ps1'
    }

    It 'accepts only the six Standard Foundry environment bindings' {
        $expected = 'AZURE_RESOURCE_GROUP', 'AZURE_SUBSCRIPTION_ID', 'AZURE_TENANT_ID',
            'FOUNDRY_AGENT_NAME', 'FOUNDRY_MODEL_NAME', 'FOUNDRY_PROJECT_ENDPOINT'
        $names = @(Get-SampleEnvironmentNames)
        ($names -join ',') | Should -BeExactly ($expected -join ',')
        $environment = @{}
        foreach ($name in $expected) { $environment[$name] = 'test-value' }
        Assert-SampleEnvironment -Environment $environment -Names $names
        $environment.Remove('FOUNDRY_MODEL_NAME')
        { Assert-SampleEnvironment -Environment $environment -Names $names } |
            Should -Throw -ExpectedMessage '*non-secret environment*'
        $environment.FOUNDRY_MODEL_NAME = 'gpt-4.1'
        $environment.ACCESS_TOKEN = 'unit-test-placeholder'
        { Assert-SampleEnvironment -Environment $environment -Names $names } |
            Should -Throw -ExpectedMessage '*non-secret environment*'
    }
}

Describe 'Standard Foundry worker orchestration' {
    BeforeEach {
        $script:outputDirectory = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
        $script:arguments = @{
            OutputDirectory = $script:outputDirectory; IdentityResourceGroup = 'shared-identities'; QueueName = 'q1'
            ModelName = 'gpt-4.1'; ModelVersion = '2025-04-14'; ModelSku = 'GlobalStandard'; ModelCapacity = 40
        }
    }

    It 'requires confirmation before state creation or Azure access' {
        & {
            function az { throw 'Unconfirmed provisioning must not contact Azure.' }
            { & (Join-Path $PSScriptRoot 'Invoke-BundleProvisioning.ps1') @script:arguments } |
                Should -Throw -ExpectedMessage '*-ConfirmProvisioning*'
        }
        Test-Path -LiteralPath $script:outputDirectory | Should -Be $false
    }

    It 'rejects existing output before adopting a previous attempt' {
        $null = New-Item -ItemType Directory -Path $script:outputDirectory
        $path = Join-Path $script:outputDirectory 'deployment-state.json'
        Set-Content -LiteralPath $path -Value 'previous-attempt'
        { & (Join-Path $PSScriptRoot 'Invoke-BundleProvisioning.ps1') @script:arguments -ConfirmProvisioning } |
            Should -Throw -ExpectedMessage '*earlier attempt*'
        (Get-Content -LiteralPath $path -Raw).Trim() | Should -BeExactly 'previous-attempt'
    }

    It 'resolves a plan before deployment and publishes only a ready environment: <Status>' -TestCases @(
        @{ Status = 'Ready' }, @{ Status = 'Failed' }
    ) {
        param($Status)
        $fixture = Join-Path $TestDrive "wrapper-$Status"
        $shared = Join-Path $fixture 'shared'
        $null = New-Item -ItemType Directory -Path $shared -Force
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Invoke-BundleProvisioning.ps1') -Destination $fixture
        @'
function Set-SampleSubscriptionContext { param($Plan) @{ tenantId = 'tenant' } }
function Resolve-SampleIdentitySelection { param($Plan) $Plan.identityResolution = 'Resolved'; $Plan }
function Get-SampleEnvironmentNames { @('FOUNDRY_PROJECT_ENDPOINT') }
function Assert-SampleEnvironment { param($Environment, $Names)
    if ($Environment.Count -ne 1 -or -not $Environment.Contains('FOUNDRY_PROJECT_ENDPOINT')) { throw 'Unexpected environment.' }
}
'@ | Set-Content -LiteralPath (Join-Path $shared 'SampleCiHelpers.ps1')
        @'
param($OutputDirectory, $IdentityResourceGroup, $QueueName, $ModelName, $ModelVersion, $ModelSku, $ModelCapacity)
$null = New-Item -ItemType Directory -Path $OutputDirectory
@{ identityResolution = 'Pending' } | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $OutputDirectory 'deployment-plan.json')
'@ | Set-Content -LiteralPath (Join-Path $shared 'New-ResourceDeploymentPlan.ps1')
        @'
param($PlanPath, $StatePath, $QueueName, [switch] $ConfirmProvisioning)
$plan = Get-Content -LiteralPath $PlanPath -Raw | ConvertFrom-Json -AsHashtable
if (-not $ConfirmProvisioning -or $plan.identityResolution -cne 'Resolved') { throw 'Unresolved or unconfirmed deployment.' }
@{ status = '__STATUS__'; environment = @{ FOUNDRY_PROJECT_ENDPOINT = "https://example.invalid/100%`nvalue" } } |
    ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $StatePath
'@.Replace('__STATUS__', $Status) | Set-Content -LiteralPath (Join-Path $shared 'Invoke-ResourceProvisioning.ps1')
        Mock Write-Host {}
        if ($Status -ceq 'Ready') {
            & (Join-Path $fixture 'Invoke-BundleProvisioning.ps1') @script:arguments -ConfirmProvisioning
            Assert-MockCalled Write-Host -Times 1 -Exactly -Scope It -ParameterFilter {
                $Object -match '^##vso\[task.setvariable variable=FOUNDRY_PROJECT_ENDPOINT\]https://example.invalid/100%AZP25%0Avalue$'
            }
        } else {
            { & (Join-Path $fixture 'Invoke-BundleProvisioning.ps1') @script:arguments -ConfirmProvisioning } |
                Should -Throw -ExpectedMessage '*not ready*'
            Assert-MockCalled Write-Host -Times 0 -Exactly -Scope It -ParameterFilter {
                $Object -match '^##vso\[task.setvariable'
            }
        }
    }
}
