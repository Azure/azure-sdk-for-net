# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.
#Requires -Version 7.2

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../SampleCiHelpers.ps1')
$infra = Join-Path $PSScriptRoot '../infra'

function Invoke-BicepCompilation {
    param([Parameter(Mandatory)] [string] $Path)

    # Compile only: no deployment, authentication, downloader, or service calls.
    # Capture BOTH streams; never print compiled templates, parameter JSON, or raw diagnostics.
    $PSNativeCommandUseErrorActionPreference = $false
    $arguments = @('bicep', 'build', '--file', $Path, '--stdout', '--only-show-errors')
    $captured = $null
    $text = $null
    try {
        try {
            $captured = @(& az @arguments 2>&1)
            $exitCode = $LASTEXITCODE
        } catch {
            throw 'Local Bicep compiler invocation failed; output suppressed.'
        }
        if ($exitCode -ne 0) { throw 'Local Bicep compilation failed; output suppressed.' }
        $text = $captured -join [Environment]::NewLine
        try {
            $parsed = $text | ConvertFrom-Json -AsHashtable -ErrorAction Stop
        } catch {
            throw 'Local Bicep compiler returned invalid protected JSON; output suppressed.'
        }
        if ($parsed -isnot [System.Collections.IDictionary]) {
            throw 'Local Bicep compiler did not return a JSON object; output suppressed.'
        }
        return $parsed
    } finally {
        $captured = $null
        $text = $null
    }
}

function Get-ArmResources {
    param([Parameter(Mandatory)] [System.Collections.IDictionary] $Template, [string] $ParentType = '')

    $resources = $Template['resources']
    if ($null -eq $resources) { return }
    # Support both ordinary ARM resource arrays and languageVersion 2.0 symbolic dictionaries.
    if ($resources -is [System.Collections.IDictionary]) {
        $entries = @($resources.Values)
    } elseif ($resources -is [System.Collections.IList]) {
        $entries = @($resources)
    } else {
        throw 'Cannot inspect the compiled ARM resource collection.'
    }
    foreach ($resource in $entries) {
        if ($resource -isnot [System.Collections.IDictionary] -or [string]::IsNullOrWhiteSpace($resource['type'])) {
            throw 'Cannot inspect a compiled ARM resource.'
        }
        $type = [string] $resource['type']
        if ($ParentType -and $type -notmatch '^[^/]+\.[^/]+/') { $type = $ParentType + '/' + $type }
        [pscustomobject]@{ Type = $type; Definition = $resource }
        if ($resource.Contains('resources')) { Get-ArmResources -Template $resource -ParentType $type }
        if ($type -ieq 'Microsoft.Resources/deployments') {
            if ($resource['properties']['template'] -isnot [System.Collections.IDictionary] -or
                $resource['properties'].Contains('templateLink')) {
                throw 'Worker templates must inline nested deployments so all IAM resources can be inspected.'
            }
            Get-ArmResources -Template $resource['properties']['template']
        }
    }
}

function Assert-NoArmRoleAssignments {
    param([Parameter(Mandatory)] [object[]] $Resources)

    if (@($Resources | Where-Object { $_.Type -imatch '(^|/)Microsoft\.Authorization/roleAssignments$' }).Count -ne 0) {
        throw 'Worker templates must contain zero Microsoft.Authorization/roleAssignments, including nested deployments.'
    }
}

function Assert-SharedIdentity {
    param([Parameter(Mandatory)] [System.Collections.IDictionary] $Resource,
        [Parameter(Mandatory)] [string] $ParameterName)

    $identity = $Resource['identity']
    if ($identity -isnot [System.Collections.IDictionary] -or $identity['type'] -cne 'UserAssigned' -or
        $identity['userAssignedIdentities'] -isnot [System.Collections.IDictionary]) {
        throw 'The Foundry account, project, and Search service must use only their existing shared UAMIs.'
    }
    $keys = @($identity['userAssignedIdentities'].Keys)
    $expectedKey = '[parameters(''{0}'')]' -f $ParameterName
    $interpolatedKey = "[format('{0}', parameters('$ParameterName'))]"
    if ($keys.Count -ne 1 -or $keys[0] -cnotin @($expectedKey, $interpolatedKey)) {
        throw 'Each service must attach exactly its designated shared identity resource-ID parameter.'
    }
}

$standard = Invoke-BicepCompilation -Path (Join-Path $infra 'standard-shared-identities.bicep')
$sample = Invoke-BicepCompilation -Path (Join-Path $infra 'sample-resources.bicep')
$group = Invoke-BicepCompilation -Path (Join-Path $infra 'resource-group.bicep')
$standardResources = @(Get-ArmResources -Template $standard)
$sampleResources = @(Get-ArmResources -Template $sample)
Assert-NoArmRoleAssignments -Resources $standardResources
Assert-NoArmRoleAssignments -Resources $sampleResources
Assert-NoArmRoleAssignments -Resources @(Get-ArmResources -Template $group)
if ($standard['parameters']['location'].Contains('defaultValue') -or $standard['parameters']['location'].Contains('allowedValues')) {
    throw 'The worker region must be supplied by the selected MI set, never a Bicep default or fixed region allowlist.'
}
$storageResources = @($standardResources | Where-Object { $_.Type -ieq 'Microsoft.Storage/storageAccounts' })
if ($storageResources.Count -ne 1 -or $storageResources[0].Definition['sku']['name'] -cne 'Standard_ZRS') {
    throw 'The deployed StorageV2 SKU must match the Standard_ZRS regional preflight contract.'
}
$uniqueSuffix = [string] $standard['variables']['uniqueSuffix']
if ($uniqueSuffix -cnotmatch '^\[uniqueString\(' -or $uniqueSuffix -match 'substring\(' -or
    $uniqueSuffix -notmatch 'resourceGroup\(\)\.id' -or $uniqueSuffix -notmatch 'deploymentTimestamp') {
    throw 'Globally unique resource names must retain the full run hash seeded by resource group and deployment timestamp.'
}

foreach ($binding in @(
    @{ Type = 'Microsoft.CognitiveServices/accounts'; Parameter = 'sharedAccountIdentityResourceId' },
    @{ Type = 'Microsoft.CognitiveServices/accounts/projects'; Parameter = 'sharedProjectIdentityResourceId' },
    @{ Type = 'Microsoft.Search/searchServices'; Parameter = 'sharedSearchIdentityResourceId' }
)) {
    $serviceResources = @($standardResources | Where-Object { $_.Type -ieq $binding.Type })
    if ($serviceResources.Count -ne 1) { throw 'The Standard template must create one account, one project, and one Search service.' }
    Assert-SharedIdentity -Resource $serviceResources[0].Definition -ParameterName $binding.Parameter
}
$accountResource = @($standardResources | Where-Object { $_.Type -ieq 'Microsoft.CognitiveServices/accounts' })
if ($accountResource.Count -ne 1 -or $accountResource[0].Definition['properties']['disableLocalAuth'] -ne $true) {
    throw 'The Foundry account must disable local authentication to comply with the Safe Secrets policy.'
}
if (@($standardResources | Where-Object { $_.Type -ieq 'Microsoft.ManagedIdentity/userAssignedIdentities' -or
        $_.Type -ieq 'Microsoft.CognitiveServices/accounts/deployments' -or
        $_.Type -ieq 'Microsoft.Insights/components' -or $_.Type -ieq 'Microsoft.OperationalInsights/workspaces' }).Count -ne 0) {
    throw 'The Standard module must not create identities, models, or Application Insights resources.'
}
$principalParameter = $standard['parameters']['sharedProjectPrincipalId']
if ($principalParameter['type'] -cne 'string' -or $principalParameter['minLength'] -ne 36 -or
    $principalParameter['maxLength'] -ne 36 -or $principalParameter.Contains('defaultValue')) {
    throw 'The shared project principal must be a required, GUID-length string parameter.'
}
$nativeGrants = @($standardResources | Where-Object { $_.Type -ieq 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments' })
if ($nativeGrants.Count -ne 1) { throw 'The Standard bundle must retain its per-account Cosmos native data grant.' }
$nativeGrant = $nativeGrants[0].Definition
$nativeRoleDefinition = [string] $nativeGrant['properties']['roleDefinitionId']
# The compiler may retain the shared role-definition expression as an ARM variable.
if ($nativeRoleDefinition -ceq '[variables(''cosmosDataContributorRoleDefinitionId'')]') {
    $nativeRoleDefinition = [string] $standard['variables']['cosmosDataContributorRoleDefinitionId']
}
if ($nativeRoleDefinition -notmatch '00000000-0000-0000-0000-000000000002' -or
    [string] $nativeGrant['properties']['scope'] -notmatch '/dbs/enterprise_memory' -or
    $nativeGrant['properties']['principalId'] -cne $standard['outputs']['projectPrincipalId']['value'] -or
    ($nativeGrant['dependsOn'] -join ' ') -notmatch 'projectCapabilityHost|Microsoft\.CognitiveServices/accounts/projects/capabilityHosts') {
    throw 'Cosmos SQL Data Contributor must target enterprise_memory for the shared project principal after its capability host.'
}
$connections = @($standardResources | Where-Object { $_.Type -ieq 'Microsoft.CognitiveServices/accounts/projects/connections' })
$accountHosts = @($standardResources | Where-Object { $_.Type -ieq 'Microsoft.CognitiveServices/accounts/capabilityHosts' })
$projectHosts = @($standardResources | Where-Object { $_.Type -ieq 'Microsoft.CognitiveServices/accounts/projects/capabilityHosts' })
if ($connections.Count -ne 3 -or @($connections | Where-Object { $_.Definition['properties']['authType'] -cne 'AAD' }).Count -ne 0 -or
    $accountHosts.Count -ne 1 -or $projectHosts.Count -ne 1) {
    throw 'The Standard bundle must retain three AAD connections and both capability hosts.'
}

# Planning reads these names from the Bicep text; they must match what the compiled template really outputs.
$compiledNames = @($sample['outputs']['environment']['value'].Keys | Sort-Object)
$planNames = @(Get-SampleBicepEnvironmentNames -BicepPath (Join-Path $infra 'sample-resources.bicep') | Sort-Object)
if (($compiledNames -join ',') -cne ($planNames -join ',')) {
    throw 'The environment output names read from the Bicep text differ from the compiled template.'
}
if (@($compiledNames | Where-Object { @($_.Split('_') | Where-Object { $_ -in @('PAT', 'SECRET', 'KEY', 'TOKEN', 'PASSWORD', 'CREDENTIAL', 'CREDENTIALS') }).Count -gt 0 }).Count -gt 0) {
    throw 'The environment output must not contain secret-looking names.'
}
$models = @($sampleResources | Where-Object { $_.Type -ieq 'Microsoft.CognitiveServices/accounts/deployments' })
if ($models.Count -ne 1 -or $models[0].Definition['properties']['model']['format'] -cne 'OpenAI') {
    throw 'Sample resources must contain exactly one OpenAI model deployment.'
}

$rootPath = Join-Path $infra 'main.bicep'
$root = Invoke-BicepCompilation -Path $rootPath
$resources = @(Get-ArmResources -Template $root)
Assert-NoArmRoleAssignments -Resources $resources
$deploymentTypes = @(
    'Microsoft.Resources/deployments', 'Microsoft.Resources/deployments',
    'Microsoft.Storage/storageAccounts', 'Microsoft.Search/searchServices',
    'Microsoft.DocumentDB/databaseAccounts', 'Microsoft.DocumentDB/databaseAccounts/sqlRoleAssignments',
    'Microsoft.CognitiveServices/accounts', 'Microsoft.CognitiveServices/accounts/projects',
    'Microsoft.CognitiveServices/accounts/projects/connections', 'Microsoft.CognitiveServices/accounts/projects/connections',
    'Microsoft.CognitiveServices/accounts/projects/connections', 'Microsoft.CognitiveServices/accounts/capabilityHosts',
    'Microsoft.CognitiveServices/accounts/projects/capabilityHosts', 'Microsoft.CognitiveServices/accounts/deployments'
)
# A symbolic ARM template may include existing resources needed to resolve references.
$deployed = @($resources | Where-Object { $_.Definition['existing'] -ne $true })
if ((@($deployed.Type | Sort-Object) -join ',') -cne (@($deploymentTypes | Sort-Object) -join ',')) {
    throw 'The root template must deploy only Standard Foundry, its required services, and one model.'
}
$connections = @($deployed | Where-Object Type -ceq 'Microsoft.CognitiveServices/accounts/projects/connections')
if (@($connections | Where-Object { $_.Definition['properties']['authType'] -cne 'AAD' }).Count -ne 0) {
    throw 'All three project connections must use Entra ID.'
}
$expected = 'FOUNDRY_AGENT_NAME,FOUNDRY_MODEL_NAME,FOUNDRY_PROJECT_ENDPOINT'
if ((@(Get-SampleBicepEnvironmentNames -BicepPath $rootPath | Sort-Object) -join ',') -cne $expected -or
    (@($root['outputs']['environment']['value'].Keys | Sort-Object) -join ',') -cne $expected -or
    @($root['parameters'].Values | Where-Object { $_['type'] -match '^secure' }).Count -ne 0) {
    throw 'The root template must declare only Standard Foundry environment outputs and no secret parameters.'
}
Write-Host 'Verified Standard Foundry resources, single model, shared identities, and non-secret outputs.'
