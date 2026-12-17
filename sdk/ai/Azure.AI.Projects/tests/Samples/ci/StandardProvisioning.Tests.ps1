# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.
#Requires -Version 7.2

Describe 'Standard Foundry worker' {
    BeforeEach {
        $script:arguments = @{
            OutputDirectory = Join-Path $TestDrive ([guid]::NewGuid().ToString('N'))
            IdentityResourceGroup = 'shared-identities'; QueueName = 'q1'
            ModelName = 'gpt-4.1'; ModelVersion = '2025-04-14'; ModelSku = 'GlobalStandard'; ModelCapacity = 40
        }
        $script:worker = Join-Path $PSScriptRoot 'Invoke-StandardProvisioning.ps1'
    }

    It 'requires confirmation before writing state or loading the shared provisioner' {
        { & $script:worker @script:arguments } | Should Throw '-ConfirmProvisioning'
        Test-Path -LiteralPath $script:arguments.OutputDirectory | Should Be $false
    }

    It 'refuses to adopt a previous worker attempt' {
        $null = New-Item -ItemType Directory -Path $script:arguments.OutputDirectory
        $path = Join-Path $script:arguments.OutputDirectory 'deployment-state.json'
        Set-Content -LiteralPath $path -Value 'previous-attempt'
        { & $script:worker @script:arguments -ConfirmProvisioning } | Should Throw 'earlier attempt'
        (Get-Content -LiteralPath $path -Raw).Trim() | Should BeExactly 'previous-attempt'
    }

    It 'runs only Standard provisioning and does not pass full-bundle secrets' {
        $pipeline = Get-Content -LiteralPath (Join-Path $PSScriptRoot '../../../tests.yml') -Raw
        $pipeline | Should Match 'Invoke-StandardProvisioning\.ps1'
        $pipeline | Should Match '(?m)^      MODEL_PUBLISHER: OpenAI\r?$'
        $pipeline | Should Not Match 'Invoke-BundleProvisioning|MCP_GITHUB_PAT|PROJ_CONN_OPEN_API_KEY'
        $pipeline | Should Match 'condition: always\(\)'
        $pipeline | Should Match 'Remove-SampleResources\.ps1'
        $fetch = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'Get-SharedSampleResources.ps1') -Raw
        $fetch | Should Match 'infra/standard-shared-identities\.bicep'
        $fetch | Should Not Match 'checkout FETCH_HEAD -- ci/shared|infra/main\.bicep|Invoke-ResourceProvisioning'
    }

    It 'records ownership before provisioning and only publishes valid outputs: <Status>' -TestCases @(
        @{ Status = 'Ready' }, @{ Status = 'Failed' }
    ) {
        param($Status)
        $fixture = Join-Path $TestDrive "worker-$Status"
        $shared = Join-Path $fixture 'shared'
        $null = New-Item -ItemType Directory -Path $shared -Force
        Copy-Item -LiteralPath $script:worker -Destination $fixture
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'infra') -Destination $fixture -Recurse
        @'
function Get-SampleSubscriptionId { 'subscription' }
function Get-SampleTenantId { 'tenant' }
function Get-SampleIdentityResourceGroup($Name) { $Name }
function Get-SampleBicepEnvironmentNames($BicepPath) {
    if ((Split-Path -Leaf $BicepPath) -cne 'standard-with-model.bicep') { throw 'Unexpected template' }
    'FOUNDRY_PROJECT_ENDPOINT', 'FOUNDRY_MODEL_NAME', 'FOUNDRY_AGENT_NAME'
}
function Assert-SampleRunPlan($Plan, $QueueName) {}
function Set-SampleSubscriptionContext($Plan) {}
function Resolve-SampleIdentitySelection($Plan) { $Plan.location = 'westus3'; $Plan }
function Get-SampleSharedIdentities($Plan) {
    @{ project = @{ resourceId = 'project'; principalId = 'principal' }; account = @{ resourceId = 'account' }; search = @{ resourceId = 'search' } }
}
function Assert-SampleRegionAvailability($SubscriptionId, $Location) {}
function Resolve-SampleModel($Catalog, $Name, $Version, $Sku, $Capacity) {
    @{ name = $Name; version = $Version; sku = $Sku; capacity = $Capacity; usageName = 'model' }
}
function Assert-SampleAccountQuota($Usages, $Location) {}
function Get-SampleQuotaAvailable($Usages, $UsageName, $RequiredCapacity, $Description) { 40 }
function Assert-SampleResourceGroupOwnership($Plan, $ResourceGroup, $SubscriptionId) {}
function Assert-SampleEnvironment($Environment, $Names) {
    if ($Environment.Count -ne $Names.Count -or @($Names | Where-Object { -not $Environment[$_] }).Count) {
        throw 'Invalid Standard Foundry environment'
    }
}
function Invoke-SampleAzure($Arguments) {
    switch ($Arguments[0..1] -join ' ') {
        'group exists' { $false }
        'group show' { @{} }
        'cognitiveservices model' { @{} }
        'cognitiveservices usage' { @{} }
        'deployment sub' {
            if ($Arguments[2] -eq 'create') {
                $current = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json
                if ($current.status -cne 'Provisioning' -or -not $current.plan.ownerToken) { throw 'Missing ownership state' }
            }
        }
        'deployment group' {
            if ($Arguments -cnotcontains 'standard-foundry' -or $Arguments -cnotcontains 'sharedSearchIdentityResourceId=search') {
                throw 'Expected the Standard Agent deployment'
            }
            $outputs = @{ FOUNDRY_PROJECT_ENDPOINT = 'https://example.invalid'; FOUNDRY_MODEL_NAME = 'gpt-4.1' }
            if ($Status -ceq 'Ready') { $outputs.FOUNDRY_AGENT_NAME = 'sample-agent' }
            @{ properties = @{ provisioningState = 'Succeeded'; outputs = @{ environment = @{ value = $outputs } } } }
        }
        default { throw "Unexpected Azure command: $Arguments" }
    }
}
'@ | Set-Content -LiteralPath (Join-Path $shared 'SampleCiHelpers.ps1')
        $output = @()
        try {
            & (Join-Path $fixture 'Invoke-StandardProvisioning.ps1') @script:arguments -ConfirmProvisioning 6>&1 |
                ForEach-Object { $output += [string] $_ }
        } catch {
            $_.Exception.Message | Should BeExactly 'Invalid Standard Foundry environment'
            $Status | Should BeExactly 'Failed'
        }
        $state = Get-Content -LiteralPath (Join-Path $script:arguments.OutputDirectory 'deployment-state.json') -Raw | ConvertFrom-Json
        $state.status | Should BeExactly $Status
        if ($Status -eq 'Ready') {
            @($output -match '##vso\[task\.setvariable').Count | Should Be 6
            $output -join "`n" | Should Match 'variable=FOUNDRY_MODEL_NAME\]gpt-4.1'
        } else {
            @($output -match '##vso\[task\.setvariable').Count | Should Be 0
        }
    }
}
