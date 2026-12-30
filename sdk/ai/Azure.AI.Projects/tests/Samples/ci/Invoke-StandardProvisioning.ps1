# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.
#Requires -Version 7.2

[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $OutputDirectory,
    [Parameter(Mandatory)] [string] $IdentityResourceGroup,
    [Parameter(Mandatory)] [ValidateSet('q1', 'q2', 'q3', 'q4')] [string] $QueueName,
    [Parameter(Mandatory)] [ValidatePattern('^[A-Za-z0-9._-]+$')] [string] $ModelName,
    [Parameter(Mandatory)] [ValidatePattern('^[A-Za-z0-9._-]+$')] [string] $ModelVersion,
    [Parameter(Mandatory)] [ValidateSet('GlobalStandard', 'Standard')] [string] $ModelSku,
    [Parameter(Mandatory)] [ValidateRange(1, 1000)] [int] $ModelCapacity,
    [switch] $ConfirmProvisioning
)

$ErrorActionPreference = 'Stop'
if (-not $ConfirmProvisioning) { throw 'Supply -ConfirmProvisioning to create billable Standard Foundry resources.' }
if (Test-Path -LiteralPath $OutputDirectory) { throw 'Provisioning output already exists; refusing to adopt an earlier attempt.' }
. (Join-Path $PSScriptRoot 'shared/SampleCiHelpers.ps1')

$ownerToken = [guid]::NewGuid().ToString('N')
$runId = '{0}-{1}-{2}-{3}' -f $env:SYSTEM_DEFINITIONID, $env:BUILD_BUILDID, $QueueName, $env:SYSTEM_JOBATTEMPT
$templatePath = Join-Path $PSScriptRoot 'infra/standard-with-model.bicep'
$bindingNames = @(Get-SampleBicepEnvironmentNames -BicepPath $templatePath) +
    @('AZURE_SUBSCRIPTION_ID', 'AZURE_TENANT_ID', 'AZURE_RESOURCE_GROUP')
$plan = @{
    schemaVersion = 1
    definitionId = $env:SYSTEM_DEFINITIONID
    buildId = $env:BUILD_BUILDID
    jobAttempt = $env:SYSTEM_JOBATTEMPT
    queueName = $QueueName
    ownerToken = $ownerToken
    subscriptionId = Get-SampleSubscriptionId
    tenantId = Get-SampleTenantId
    resourceGroup = "azsdk-samples-$runId-$($ownerToken.Substring(0, 8))"
    identityResourceGroup = Get-SampleIdentityResourceGroup -Name $IdentityResourceGroup
    identityResolution = 'Pending'
    sharedIdentities = @{}
    location = ''
    accountPrefix = 'sdk' + $ownerToken.Substring(0, 6)
    agentName = 'sample-' + $ownerToken.Substring(0, 12)
    deploymentTimestamp = [DateTime]::UtcNow.ToString('yyyyMMddHHmmss')
    expiresUtc = [DateTime]::UtcNow.AddDays(1).ToString('o')
    sampleModel = @{ name = $ModelName; version = $ModelVersion; sku = $ModelSku; capacity = $ModelCapacity }
    environmentBindings = $bindingNames
}
$planPath = Join-Path $OutputDirectory 'deployment-plan.json'
$statePath = Join-Path $OutputDirectory 'deployment-state.json'
Assert-SampleRunPlan -Plan $plan -QueueName $QueueName
$null = Set-SampleSubscriptionContext -Plan $plan
$plan = Resolve-SampleIdentitySelection -Plan $plan
$identities = Get-SampleSharedIdentities -Plan $plan
$null = New-Item -ItemType Directory -Path $OutputDirectory
$plan | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $planPath -Encoding utf8

$subscription = $plan.subscriptionId
if (Invoke-SampleAzure -Arguments @('group', 'exists', '--name', $plan.resourceGroup, '--subscription', $subscription)) {
    throw 'The generated resource group already exists; no resources were changed.'
}
Assert-SampleRegionAvailability -SubscriptionId $subscription -Location $plan.location
$catalog = @(Invoke-SampleAzure -Arguments @('cognitiveservices', 'model', 'list', '--location', $plan.location, '--subscription', $subscription))
$model = Resolve-SampleModel -Catalog $catalog -Name $ModelName -Version $ModelVersion -Sku $ModelSku -Capacity $ModelCapacity
$usages = @(Invoke-SampleAzure -Arguments @('cognitiveservices', 'usage', 'list', '--location', $plan.location, '--subscription', $subscription))
Assert-SampleAccountQuota -Usages $usages -Location $plan.location
$null = Get-SampleQuotaAvailable -Usages $usages -UsageName $model.usageName -RequiredCapacity $model.capacity -Description 'sample model quota'

$deploymentName = 'sample-ci-rg-' + $ownerToken
$groupArguments = @('--name', $deploymentName, '--location', $plan.location, '--subscription', $subscription,
    '--template-file', (Join-Path $PSScriptRoot 'shared/infra/resource-group.bicep'), '--parameters',
    "location=$($plan.location)", "resourceGroupName=$($plan.resourceGroup)", "runId=$runId",
    "queueName=$QueueName", "ownerToken=$ownerToken", "expiresUtc=$($plan.expiresUtc)")
$null = Invoke-SampleAzure -Arguments (@('deployment', 'sub', 'validate') + $groupArguments)
$state = @{
    schemaVersion = 1
    plan = $plan
    subscriptionId = $subscription
    tenantId = $plan.tenantId
    resourceGroupDeployment = $deploymentName
    status = 'Provisioning'
    provisioningStep = 'ResourceGroup'
}
# The cleanup step must be able to identify the group even if ARM fails partway through creation.
$state | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $statePath -Encoding utf8
try {
    $null = Invoke-SampleAzure -Arguments (@('deployment', 'sub', 'create') + $groupArguments)
    $group = Invoke-SampleAzure -Arguments @('group', 'show', '--name', $plan.resourceGroup, '--subscription', $subscription)
    Assert-SampleResourceGroupOwnership -Plan $plan -ResourceGroup $group -SubscriptionId $subscription
    $state.provisioningStep = 'StandardFoundry'
    $deployment = Invoke-SampleAzure -Arguments @('deployment', 'group', 'create', '--name', 'standard-foundry',
        '--resource-group', $plan.resourceGroup, '--subscription', $subscription, '--template-file', $templatePath,
        '--parameters', "location=$($plan.location)", "accountPrefix=$($plan.accountPrefix)",
        "deploymentTimestamp=$($plan.deploymentTimestamp)", "agentName=$($plan.agentName)",
        "modelName=$($model.name)", "modelVersion=$($model.version)", "modelSku=$($model.sku)", "modelCapacity=$($model.capacity)",
        "sharedProjectIdentityResourceId=$($identities.project.resourceId)",
        "sharedAccountIdentityResourceId=$($identities.account.resourceId)",
        "sharedSearchIdentityResourceId=$($identities.search.resourceId)",
        "sharedProjectPrincipalId=$($identities.project.principalId)")
    if ($deployment.properties.provisioningState -cne 'Succeeded') { throw 'Standard Foundry deployment did not succeed.' }
    $environment = $deployment.properties.outputs.environment.value
    $environment['AZURE_SUBSCRIPTION_ID'] = $subscription
    $environment['AZURE_TENANT_ID'] = $plan.tenantId
    $environment['AZURE_RESOURCE_GROUP'] = $plan.resourceGroup
    Assert-SampleEnvironment -Environment $environment -Names $bindingNames
    $state.environment = $environment
    $state.status = 'Ready'
    $state.provisioningStep = 'Complete'
} catch {
    $state.status = 'Failed'
    Write-Host "Standard Foundry provisioning failed during $($state.provisioningStep)."
    throw
} finally {
    $state | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $statePath -Encoding utf8
}
foreach ($name in $environment.Keys) {
    $value = $environment[$name].Replace('%', '%AZP25').Replace("`r", '%0D').Replace("`n", '%0A')
    Write-Host "##vso[task.setvariable variable=$name]$value"
}
Write-Host 'Standard Foundry and the sample model are ready.'
