# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    . "$PSScriptRoot/../SubConfig-Helpers.ps1"
    . "$PSScriptRoot/../TestResources-Helpers.ps1"
    function Log($Message) {}

    $script:deploymentAst = [System.Management.Automation.Language.Parser]::ParseFile(
        "$PSScriptRoot/../New-TestResources.ps1", [ref]$null, [ref]$null)
    $normalization = $deploymentAst.Find({
        param($node)
        $node -is [System.Management.Automation.Language.IfStatementAst] -and
        $node.Clauses[0].Item1.Extent.Text -eq '!$PSBoundParameters.ContainsKey(''ResourceGroupName'')'
    }, $true)
    $script:normalizeName = [scriptblock]::Create(@"
param([string] `$ResourceGroupName, [string] `$GeneratedName)
if (!`$ResourceGroupName) {
    `$ResourceGroupName = `$GeneratedName
}
$($normalization.Extent.Text)
return `$ResourceGroupName
"@)

    $assignments = $deploymentAst.FindAll({
        param($node)
        $node -is [System.Management.Automation.Language.AssignmentStatementAst] -and
        $node.Left.Extent.Text -in '$PSBoundParameters[''TenantId'']', '$PSBoundParameters[''Environment'']'
    }, $true)
    $script:hookParameters = [scriptblock]::Create(@"
param([string] `$TenantId = `$resolvedTenantId, [string] `$Environment = 'AzureCloud')
$(($assignments | ForEach-Object { $_.Extent.Text }) -join "`n")
return `$PSBoundParameters
"@)

    $scriptCleanup = $deploymentAst.Find({
        param($node)
        $node -is [System.Management.Automation.Language.TryStatementAst] -and $node.Finally
    }, $true)
    $deploymentCleanup = $scriptCleanup.Body.Find({
        param($node)
        $node -is [System.Management.Automation.Language.TryStatementAst] -and
        $node.Finally -and $node.Finally.Extent.Text.Contains('Remove-AzResourceGroupDeployment')
    }, $true)
    $script:runDeploymentOutputPhase = [scriptblock]::Create(@"
try {
    $($deploymentCleanup.Extent.Text)
    `$completed = `$true
} finally $($scriptCleanup.Finally.Extent.Text)
"@)

    function Remove-AzResourceGroupDeployment {
        [CmdletBinding()]
        param([Parameter(ValueFromPipeline)] $InputObject)
        process {}
    }
    function SetResourceNetworkAccessRules {}
    function bicep {}
}

Describe 'Test resource group names' {
    It 'Preserves explicit names including names longer than 90 characters' -ForEach @(
        @{ Name = 'rg-example' }
        @{ Name = ('rg-' + ('a' * 90)) }
    ) {
        $wellKnownTMETenants = @('70a036f6-8e4d-4615-bad6-149c02e7720d')
        $TenantId = $wellKnownTMETenants[0]
        $SubscriptionId = '4d042dc6-fe17-4698-a23f-ec6a8d1e98f4'

        $ResourceGroupName = & $normalizeName -ResourceGroupName $Name

        $ResourceGroupName | Should -BeExactly $Name
    }

    It 'Normalizes only generated names for the selected tenant or subscription' -ForEach @(
        @{ Tenant = '70a036f6-8e4d-4615-bad6-149c02e7720d'; Subscription = ''; Name = 'rg-example'; Expected = 'SSS3PT_rg-example' }
        @{ Tenant = ''; Subscription = '4d042dc6-fe17-4698-a23f-ec6a8d1e98f4'; Name = 'rg-example'; Expected = 'SSS3PT_rg-example' }
        @{ Tenant = ''; Subscription = ''; Name = 'rg-example'; Expected = 'rg-example' }
        @{ Tenant = '70a036f6-8e4d-4615-bad6-149c02e7720d'; Subscription = ''; Name = 'sss3pt_rg-example'; Expected = 'sss3pt_rg-example' }
        @{ Tenant = '70a036f6-8e4d-4615-bad6-149c02e7720d'; Subscription = ''; Name = ('rg-' + ('a' * 90)); Expected = ('SSS3PT_rg-' + ('a' * 80)) }
    ) {
        $wellKnownTMETenants = @('70a036f6-8e4d-4615-bad6-149c02e7720d')
        $TenantId = $Tenant
        $SubscriptionId = $Subscription

        $ResourceGroupName = & $normalizeName -GeneratedName $Name

        $ResourceGroupName | Should -BeExactly $Expected
    }

    It 'Preserves explicit names when resolving update and removal names' {
        $null, $group = GetBaseAndResourceGroupNames -resourceGroupNameDefault 'rg-example' -user 'tester' -CI $false

        $group | Should -BeExactly 'rg-example'
    }
}

Describe 'Deployment hook parameters' {
    It 'Passes resolved tenant and default or explicit environment values' -ForEach @(
        @{ Parameters = @{}; Cloud = 'AzureCloud' }
        @{ Parameters = @{ Environment = 'AzureUSGovernment' }; Cloud = 'AzureUSGovernment' }
    ) {
        $resolvedTenantId = '70a036f6-8e4d-4615-bad6-149c02e7720d'

        $boundParameters = & $hookParameters @Parameters

        $boundParameters['TenantId'] | Should -BeExactly $resolvedTenantId
        $boundParameters['Environment'] | Should -BeExactly $Cloud
    }

    Describe 'Plaintext deployment outputs' {
        BeforeEach {
            $OutFile = $true
            $Language = 'java'
            $ServicePrincipalAuth = $false
            $SelfContainedPostScript = $null
            $CI = $false
            $resourceGroup = @{ ResourceGroupName = 'rg-example'; Location = 'westus' }
            $context = @{
                Subscription = @{ Id = 'subscription-id' }
                Environment = @{ Name = 'AzureCloud' }
                Tenant = @{ Id = 'tenant-id' }
            }
            $repo = New-Item -ItemType Directory -Path (Join-Path $TestDrive (New-Guid))
            Push-Location $repo.FullName
            git init --quiet
            if ($LASTEXITCODE) {
                throw 'Could not initialize dotenv test repository.'
            }
            Set-Content -LiteralPath '.gitignore' -Value '.env'
            $templateFile = @{ originalFilePath = (Join-Path $repo.FullName 'test-resources.bicep') }
            $outputFile = Join-Path $repo.FullName '.env'
            $deployment = @{ Outputs = @{ EXAMPLE_ENDPOINT = @{ Type = 'String'; Value = 'https://example.test' } } }
            Mock IsBicepInstalled { $true }
            Mock bicep {}
        }

        AfterEach {
            Pop-Location
        }

        It 'does not create or replace a file with unvalidated outputs' -ForEach @(
            @{ InjectPrincipal = $true; ExtraVariables = @{}; OutputType = 'String'; Expected = '*-ServicePrincipalAuth*' }
            @{ InjectPrincipal = $false; ExtraVariables = @{ Count = 0; EXAMPLE_SUBSCRIPTION_ID = 'fake-secret' }; OutputType = 'String'; Expected = '*-EnvironmentVariables*' }
            @{ InjectPrincipal = $false; ExtraVariables = @{}; OutputType = 'SecureString'; Expected = '*secure deployment outputs*' }
        ) {
            $ServicePrincipalAuth = $InjectPrincipal
            $TestApplicationSecret = 'fake-secret'
            $deployment.Outputs.EXAMPLE_ENDPOINT.Type = $OutputType
            $deployment.Outputs.EXAMPLE_ENDPOINT.Value = 'fake-secret-output'
            Set-Content -LiteralPath $outputFile -Value 'previous contents'

            $records = @(SetDeploymentOutputs 'example' $context $deployment $templateFile $ExtraVariables *>&1)
            $warnings = $records | Where-Object { $_ -is [System.Management.Automation.WarningRecord] } | Out-String
            $warnings | Should -BeLike $Expected
            $records | Where-Object { $_ -isnot [hashtable] } | Out-String | Should -Not -Match 'fake-secret'
            $results = $records | Where-Object { $_ -is [hashtable] }
            $results[0].Count | Should -Be 0
            if ($ExtraVariables.PSBase.Count) {
                $results[1].EXAMPLE_SUBSCRIPTION_ID | Should -BeExactly 'fake-secret'
            }
            Get-Content -LiteralPath $outputFile | Should -BeExactly 'previous contents'
        }

        It 'writes lint-clean Bicep outputs and helper defaults' {
            $null = SetDeploymentOutputs 'example' $context $deployment $templateFile

            Get-Content -LiteralPath $outputFile | Should -Contain 'EXAMPLE_ENDPOINT="https://example.test"'
            Get-Content -LiteralPath $outputFile | Should -Contain 'EXAMPLE_SUBSCRIPTION_ID="subscription-id"'
            Should -Invoke bicep -Exactly 1
        }

        It 'stops when the Bicep lint command fails even when errors are configured to continue' {
            Mock bicep { $global:LASTEXITCODE = 1 }
            $ErrorActionPreference = 'Continue'

            { SetDeploymentOutputs 'example' $context $deployment $templateFile } | Should -Throw '*Failed linting bicep file*'
            $outputFile | Should -Not -Exist
        }

        It 'fails if the output file is not ignored, even when outputs are unsafe' -ForEach @(
            @{ InjectPrincipal = $false }
            @{ InjectPrincipal = $true }
        ) {
            Set-Content -LiteralPath '.gitignore' -Value '!.env'
            $ErrorActionPreference = 'Continue'
            $ServicePrincipalAuth = $InjectPrincipal

            { SetDeploymentOutputs 'example' $context $deployment $templateFile } | Should -Throw '*not ignored*'
            $outputFile | Should -Not -Exist
        }

        It 'skips plaintext for <OutputKey> without logging outputs and still runs the hook and cleanup' -ForEach @(
            @{ InjectPrincipal = $true; OutputKey = 'EXAMPLE_CLIENT_SECRET'; Warning = '*-ServicePrincipalAuth*'; LintCalls = 0 }
            @{ InjectPrincipal = $false; OutputKey = 'EXAMPLE_TOKEN'; Warning = '*may write secrets*'; LintCalls = 1 }
        ) {
            $secret = 'fake-secret-for-deployment-test'
            $ServicePrincipalAuth = $InjectPrincipal
            if ($InjectPrincipal) {
                $TestApplicationSecret = $secret
            } else {
                $deployment.Outputs[$OutputKey] = @{ Type = 'String'; Value = $secret }
                Mock bicep { "lint diagnostic with $secret"; 'Warning outputs-should-not-contain-secrets' }
            }
            $deployment.ProvisioningState = 'Succeeded'
            $templateFile.jsonFilePath = Join-Path $repo.FullName 'test-resources.compiled.json'
            Set-Content -LiteralPath $templateFile.jsonFilePath -Value '{}'
            Set-Content -LiteralPath (Join-Path $repo.FullName 'test-resources-post.ps1') -Value @'
param($ResourceGroupName, $DeploymentOutputs)
if ($DeploymentOutputs[$OutputKey] -cne $secret) {
    throw 'The post-deployment hook did not receive the expected output.'
}
Write-Host 'Post-deployment hook received its outputs.'
'@
            $serviceName = 'example'
            $ResourceType = 'test'
            $ResourceGroupName = $resourceGroup.ResourceGroupName
            $EnvironmentVariables = @{}
            $shellExportFormat = 'export {0}={1}'
            $compiledTemplatePaths = @($templateFile.jsonFilePath)
            $exitActions = @({})
            Mock Remove-AzResourceGroupDeployment {}

            $records = @(& $runDeploymentOutputPhase *>&1)

            ($records | Where-Object { $_ -is [System.Management.Automation.WarningRecord] }) | Should -BeLike $Warning
            $logs = $records | Out-String
            $logs | Should -Match 'Post-deployment hook received its outputs.'
            $logs | Should -Not -Match "$secret|export EXAMPLE_"
            $outputFile | Should -Not -Exist
            $templateFile.jsonFilePath | Should -Not -Exist
            Should -Invoke bicep -Exactly $LintCalls
            Should -Invoke Remove-AzResourceGroupDeployment -Exactly 1
        }

        It 'does not serialize rejected outputs to a self-contained hook' {
            $ServicePrincipalAuth = $true
            $SelfContainedPostScript = Join-Path $repo.FullName 'self-contained.ps1'

            { SetDeploymentOutputs 'example' $context $deployment $templateFile } | Should -Throw '*self-contained post-deployment script*'
            $outputFile | Should -Not -Exist
            $SelfContainedPostScript | Should -Not -Exist
        }
    }

    Describe 'Deployment output cleanup' {
        It 'attempts history removal, removes all compiled files, and preserves the output error' -ForEach @(
            @{ HistoryCleanupFails = $false }
            @{ HistoryCleanupFails = $true }
        ) {
            Mock SetDeploymentOutputs { throw 'Output rejected' }
            Mock Remove-AzResourceGroupDeployment {}
            if ($HistoryCleanupFails) {
                Mock Remove-AzResourceGroupDeployment { throw 'History removal failed' }
            }
            $deployment = @{ DeploymentName = 'example'; ProvisioningState = 'Succeeded' }
            $templateFile = @{ jsonFilePath = (Join-Path $TestDrive 'first.compiled.json') }
            $compiledTemplatePaths = @($templateFile.jsonFilePath, (Join-Path $TestDrive 'second.compiled.json'))
            foreach ($path in $compiledTemplatePaths) {
                Set-Content -LiteralPath $path -Value '{}'
            }
            $resourceGroup = @{ ResourceGroupName = 'rg-example' }
            $EnvironmentVariables = @{}
            $exitActions = @({ throw 'Context restoration failed' })

            { & $runDeploymentOutputPhase } | Should -Throw '*Output rejected*'
            Should -Invoke Remove-AzResourceGroupDeployment -Exactly 1
            foreach ($path in $compiledTemplatePaths) {
                $path | Should -Not -Exist
            }
        }
    }
}
