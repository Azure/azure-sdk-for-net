function Log($Message) {
    Write-Host ('{0} - {1}' -f [DateTime]::Now.ToLongTimeString(), $Message)
}

# vso commands are specially formatted log lines that are parsed by Azure Pipelines
# to perform additional actions, most commonly marking values as secrets.
# https://docs.microsoft.com/en-us/azure/devops/pipelines/scripts/logging-commands
function LogVsoCommand([string]$message) {
    if (!$CI -or $SuppressVsoCommands) {
        return
    }
    Write-Host $message
}

<#
.SYNOPSIS
Resolves the outcome of a deployment after New-AzResourceGroupDeployment threw or
returned a non-'Succeeded' state, without starting a redundant concurrent deployment.

.DESCRIPTION
A non-'Succeeded' result (or a thrown error) from New-AzResourceGroupDeployment doesn't
necessarily mean the deployment failed - it can also mean the deployment is still
genuinely running server-side (e.g. long-running templates like database server
provisioning that can take well past this cmdlet's own client-side wait). Starting a
second, concurrent deployment in that case - whether reusing the same name or a new one -
races the still-active original: same name fails fast with Code=DeploymentActive, but even
a different name can still cause resource-level conflicts if both deployments try to
manage the same underlying resource, and either way leaves an orphaned duplicate
deployment record behind.

This function asks ARM for the deployment's actual current state before deciding what to
do:
  - Not found at all: nothing is in flight server-side, so it's safe to submit a brand
    new deployment under a unique name.
  - Still running: poll it to completion (bounded by PollTimeoutMinutes) instead of
    submitting another deployment.
  - Already succeeded: treat it as a success.
  - Already failed/canceled: return it as-is so the caller's normal failure handling
    (HandleDeploymentFailure) reports the real error, instead of masking it with a retry.

.PARAMETER DeploymentName
The name of the deployment that was originally attempted (and may or may not still be
active server-side).

.PARAMETER ResourceGroupName
The resource group the deployment was made (or attempted) against.

.PARAMETER TemplateFile
Path to the ARM template file to deploy, used only if a brand new deployment needs to be
submitted (i.e. no existing deployment record is found).

.PARAMETER TemplateFileParameters
Template parameters to pass to New-AzResourceGroupDeployment, used only if a brand new
deployment needs to be submitted.

.PARAMETER Force
Passed through to New-AzResourceGroupDeployment if a brand new deployment needs to be
submitted.

.PARAMETER PollTimeoutMinutes
Maximum time to poll a still-active existing deployment before giving up and throwing.
Defaults to 60 minutes.

.OUTPUTS
A deployment object of the same type/shape returned by New-AzResourceGroupDeployment and
Get-AzResourceGroupDeployment (has a ProvisioningState property callers can check the same
way they already do for the initial deployment attempt), in one of these states:
  - 'Succeeded', 'Failed', or 'Canceled' - the pre-existing deployment reached that
    terminal state (either immediately, or after polling); or
  - whatever New-AzResourceGroupDeployment returns for a freshly submitted retry
    deployment (the "not found at all" case above).

Throws if the pre-existing deployment never reaches a terminal state within
PollTimeoutMinutes, or if the new retry deployment submission itself throws.
#>
function Resolve-DeploymentAfterFailure(
    [string] $DeploymentName,
    [string] $ResourceGroupName,
    [string] $TemplateFile,
    [hashtable] $TemplateFileParameters,
    [switch] $Force,
    [int] $PollTimeoutMinutes = 60
) {
    $terminalStates = @('Succeeded', 'Failed', 'Canceled')
    $existing = Get-AzResourceGroupDeployment -ResourceGroupName $ResourceGroupName -Name $DeploymentName -ErrorAction SilentlyContinue

    if ($existing) {
        if ($existing.ProvisioningState -in $terminalStates) {
            Write-Warning "Deployment '$DeploymentName' already reached terminal state '$($existing.ProvisioningState)' server-side."
            return $existing
        }

        Write-Warning "Deployment '$DeploymentName' is still active server-side (state '$($existing.ProvisioningState)'). Polling instead of starting a redundant concurrent deployment."
        $start = Get-Date
        $deadline = $start.AddMinutes($PollTimeoutMinutes)
        $lastLoggedState = $null
        $nextHeartbeat = $start

        while ((Get-Date) -lt $deadline) {
            $existing = Get-AzResourceGroupDeployment -ResourceGroupName $ResourceGroupName -Name $DeploymentName -ErrorAction SilentlyContinue
            if (!$existing) {
                # The deployment record disappeared between polls; fall through to submitting
                # a new deployment below.
                break
            }

            $now = Get-Date
            if ($existing.ProvisioningState -ne $lastLoggedState -or $now -ge $nextHeartbeat) {
                $elapsedMinutes = [int] ($now - $start).TotalMinutes
                Write-Host "  Deployment '$DeploymentName' provisioningState = $($existing.ProvisioningState) (elapsedMinutes = $elapsedMinutes)"
                $lastLoggedState = $existing.ProvisioningState
                $nextHeartbeat = $now.AddMinutes(1)
            }

            if ($existing.ProvisioningState -in $terminalStates) {
                return $existing
            }

            Start-Sleep -Seconds 15
        }

        if ($existing -and $existing.ProvisioningState -notin $terminalStates) {
            throw "Timed out after $PollTimeoutMinutes minute(s) waiting for deployment '$DeploymentName' to finish. Latest provisioningState: '$($existing.ProvisioningState)'."
        }
    }

    # No existing deployment record was found: nothing is actually in flight server-side (e.g.
    # the client call failed before ARM even registered the deployment), so it's safe to submit
    # a brand new deployment. ARM deployment names are limited to 64 characters; truncate only
    # the base portion (not the unique "-retry-<suffix>" we append) so the result always stays
    # within the limit, even when $DeploymentName is already close to 64 chars.
    Write-Warning "No deployment named '$DeploymentName' was found; submitting a new deployment under a unique name."
    $retrySuffix = "-retry-$([Guid]::NewGuid().ToString('N').Substring(0, 8))"
    $maxBaseLength = 64 - $retrySuffix.Length
    $truncatedBaseName = if ($DeploymentName.Length -gt $maxBaseLength) { $DeploymentName.Substring(0, $maxBaseLength) } else { $DeploymentName }
    $retryDeploymentName = "$truncatedBaseName$retrySuffix"
    Write-Host "Submitting new deployment as '$retryDeploymentName'"

    return New-AzResourceGroupDeployment `
        -Name $retryDeploymentName `
        -ResourceGroupName $ResourceGroupName `
        -TemplateFile $TemplateFile `
        -TemplateParameterObject $TemplateFileParameters `
        -Force:$Force
}

function Retry([scriptblock] $Action, [int] $Attempts = 5) {
    $attempt = 0
    $sleep = 5

    while ($attempt -lt $Attempts) {
        try {
            $attempt++
            return $Action.Invoke()
        }
        catch {
            if ($attempt -lt $Attempts) {
                $sleep *= 2

                Write-Warning "Attempt $attempt failed: $_. Trying again in $sleep seconds..."
                Start-Sleep -Seconds $sleep
            }
            else {
                throw
            }
        }
    }
}

# NewServicePrincipalWrapper creates an object from an AAD graph or Microsoft Graph service principal object type.
# This is necessary to work around breaking changes introduced in Az version 7.0.0:
# https://azure.microsoft.com/en-us/updates/update-your-apps-to-use-microsoft-graph-before-30-june-2022/
function NewServicePrincipalWrapper([string]$subscription, [string]$resourceGroup, [string]$displayName) {
    if ((Get-Module Az.Resources).Version -eq "5.3.0") {
        # https://github.com/Azure/azure-powershell/issues/17040
        # New-AzAdServicePrincipal calls will fail with:
        # "You cannot call a method on a null-valued expression."
        Write-Warning "Az.Resources version 5.3.0 is not supported. Please update to >= 5.3.1"
        Write-Warning "Update-Module Az.Resources -RequiredVersion 5.3.1"
        exit 1
    }

    try {
        $servicePrincipal = Retry {
            New-AzADServicePrincipal -Role "Owner" -Scope "/subscriptions/$SubscriptionId/resourceGroups/$ResourceGroupName" -DisplayName $displayName
        }
    }
    catch {
        # The underlying error "The directory object quota limit for the Principal has been exceeded" gets overwritten by the module trying
        # to call New-AzADApplication with a null object instead of stopping execution, which makes this case hard to diagnose because it prints the following:
        #      "Cannot bind argument to parameter 'ObjectId' because it is an empty string."
        # Provide a more helpful diagnostic prompt to the user if appropriate:
        $totalApps = (Get-AzADApplication -OwnedApplication).Length
        $msg = "App Registrations owned by you total $totalApps and may exceed the max quota (likely around 135)." + `
            "`nTry removing some at https://ms.portal.azure.com/#view/Microsoft_AAD_IAM/ActiveDirectoryMenuBlade/~/RegisteredApps" + `
            " or by running the following command to remove apps created by this script:" + `
            "`n    Get-AzADApplication -DisplayNameStartsWith '$baseName' | Remove-AzADApplication" + `
            "`nNOTE: You may need to wait for the quota number to be updated after removing unused applications."
        Write-Warning $msg
        throw
    }

    $spPassword = ""
    $appId = ""
    if (Get-Member -Name "Secret" -InputObject $servicePrincipal -MemberType property) {
        Write-Verbose "Using legacy PSADServicePrincipal object type from AAD graph API"
        # Secret property exists on PSADServicePrincipal type from AAD graph in Az # module versions < 7.0.0
        $spPassword = $servicePrincipal.Secret
        $appId = $servicePrincipal.ApplicationId
    }
    else {
        if ((Get-Module Az.Resources).Version -eq "5.1.0") {
            Write-Verbose "Creating password and credential for service principal via MS Graph API"
            Write-Warning "Please update Az.Resources to >= 5.2.0 by running 'Update-Module Az'"
            # Microsoft graph objects (Az.Resources version == 5.1.0) do not provision a secret on creation so it must be added separately.
            # Submitting a password credential object without specifying a password will result in one being generated on the server side.
            $password = New-Object -TypeName "Microsoft.Azure.PowerShell.Cmdlets.Resources.MSGraph.Models.ApiV10.MicrosoftGraphPasswordCredential"
            $password.DisplayName = "Password for $displayName"
            $credential = Retry { New-AzADSpCredential -PasswordCredentials $password -ServicePrincipalObject $servicePrincipal -ErrorAction 'Stop' }
            $spPassword = ConvertTo-SecureString $credential.SecretText -AsPlainText -Force
            $appId = $servicePrincipal.AppId
        }
        else {
            Write-Verbose "Creating service principal credential via MS Graph API"
            # In 5.2.0 the password credential issue was fixed (see https://github.com/Azure/azure-powershell/pull/16690) but the
            # parameter set was changed making the above call fail due to a missing ServicePrincipalId parameter.
            $credential = Retry { $servicePrincipal | New-AzADSpCredential -ErrorAction 'Stop' }
            $spPassword = ConvertTo-SecureString $credential.SecretText -AsPlainText -Force
            $appId = $servicePrincipal.AppId
        }
    }

    return @{
        AppId         = $appId
        ApplicationId = $appId
        # This is the ObjectId/OID but most return objects use .Id so keep it consistent to prevent confusion
        Id            = $servicePrincipal.Id
        DisplayName   = $servicePrincipal.DisplayName
        Secret        = $spPassword
    }
}

function LoadCloudConfig([string] $env) {
    $configPath = "$PSScriptRoot/clouds/$env.json"
    if (!(Test-Path $configPath)) {
        Write-Warning "Could not find cloud configuration for environment '$env'"
        return @{}
    }

    $config = Get-Content $configPath | ConvertFrom-Json -AsHashtable
    return $config
}

function MergeHashes([hashtable] $source, [psvariable] $dest, [switch] $HideValues) {
    foreach ($key in $source.PSBase.Keys) {
        if ($dest.Value.Contains($key) -and $dest.Value[$key] -ne $source[$key]) {
            if ($HideValues) {
                Write-Warning "Overwriting '$($dest.Name).$key'"
            } else {
                Write-Warning ("Overwriting '$($dest.Name).$($key)' with value '$($dest.Value[$key])' " +
                    "to new value '$($source[$key])'")
            }
        }
        $dest.Value[$key] = $source[$key]
    }
}

function IsBicepInstalled() {
    try {
        bicep --version | Out-Null
        return $LASTEXITCODE -eq 0
    }
    catch {
        return $false
    }
}

function IsAzCliBicepInstalled() {
    try {
        az bicep version | Out-Null
        return $LASTEXITCODE -eq 0
    }
    catch {
        return $false
    }
}

function BuildBicepFile([System.IO.FileSystemInfo] $file, [string] $templateFilePath) {
    $useBicepCli = IsBicepInstalled

    if (!$useBicepCli -and !(IsAzCliBicepInstalled)) {
        Write-Error "A bicep file was found at '$($file.FullName)' but the Azure Bicep CLI is not installed. See https://aka.ms/bicep-install"
        throw
    }

    # Az can deploy bicep files natively, but by compiling here it becomes easier to parse the
    # outputted json for mismatched parameter declarations.
    if ($useBicepCli) {
        bicep build $file.FullName --outfile $templateFilePath
    } else {
        az bicep build --file $file.FullName --outfile $templateFilePath
    }

    if ($LASTEXITCODE) {
        Write-Error "Failure building bicep file '$($file.FullName)'"
        throw
    }
}

function LintBicepFile([string] $path) {
    $useBicepCli = IsBicepInstalled

    if (!$useBicepCli -and !(IsAzCliBicepInstalled)) {
        Write-Error "A bicep file was found at '$path' but the Azure Bicep CLI is not installed. See https://aka.ms/bicep-install"
        throw
    }

    # Work around lack of config file override: https://github.com/Azure/bicep/issues/5013
    if ($useBicepCli) {
        $output = bicep lint $path 2>&1
    } else {
        $output = az bicep lint --file $path 2>&1
    }

    if ($LASTEXITCODE) {
        throw "Failed linting bicep file '$path'"
    }

    foreach ($line in $output) {
        # See https://learn.microsoft.com/azure/azure-resource-manager/bicep/bicep-config-linter for lints.
        if ($line.ToString().Contains('outputs-should-not-contain-secrets')) {
            # Report only the caller's warning when the template may expose secrets.
            return $false
        }
    }

    foreach ($line in $output) {
        Write-Warning $line.ToString()
    }
    return $true
}

function BuildDeploymentOutputs(
    [string]$serviceName,
    [object]$azContext,
    [object]$deployment,
    [hashtable]$environmentVariables,
    [switch]$HideValues
) {
    $serviceDirectoryPrefix = BuildServiceDirectoryPrefix $serviceName
    # Add default values
    $deploymentOutputs = [Ordered]@{
        "${serviceDirectoryPrefix}SUBSCRIPTION_ID"        = $azContext.Subscription.Id;
        "${serviceDirectoryPrefix}RESOURCE_GROUP"         = $resourceGroup.ResourceGroupName;
        "${serviceDirectoryPrefix}LOCATION"               = $resourceGroup.Location;
        "${serviceDirectoryPrefix}ENVIRONMENT"            = $azContext.Environment.Name;
        "${serviceDirectoryPrefix}AZURE_AUTHORITY_HOST"   = $azContext.Environment.ActiveDirectoryAuthority;
        "${serviceDirectoryPrefix}RESOURCE_MANAGER_URL"   = $azContext.Environment.ResourceManagerUrl;
        "${serviceDirectoryPrefix}SERVICE_MANAGEMENT_URL" = $azContext.Environment.ServiceManagementUrl;
        "AZURE_SERVICE_DIRECTORY"                         = $serviceName.ToUpperInvariant();
    }

    if ($ServicePrincipalAuth) {
        $deploymentOutputs["${serviceDirectoryPrefix}CLIENT_ID"] = $TestApplicationId;
        $deploymentOutputs["${serviceDirectoryPrefix}CLIENT_SECRET"] = $TestApplicationSecret;
        $deploymentOutputs["${serviceDirectoryPrefix}TENANT_ID"] = $azContext.Tenant.Id;
    }

    MergeHashes $environmentVariables $(Get-Variable deploymentOutputs) -HideValues:$HideValues

    foreach ($key in $deployment.Outputs.Keys) {
        $variable = $deployment.Outputs[$key]

        # Work around bug that makes the first few characters of environment variables be lowercase.
        $key = $key.ToUpperInvariant()

        if ($variable.Type -eq 'String' -or $variable.Type -eq 'SecureString') {
            $deploymentOutputs[$key] = $variable.Value
        }
    }

    # Force capitalization of all keys to avoid Azure Pipelines confusion with
    # variable auto-capitalization and OS env var capitalization differences
    $capitalized = @{}
    foreach ($item in $deploymentOutputs.GetEnumerator()) {
        $capitalized[$item.Name.ToUpperInvariant()] = $item.Value
    }

    return $capitalized
}

function SetDeploymentOutputs(
    [string]$serviceName,
    [object]$azContext,
    [object]$deployment,
    [object]$templateFile,
    [hashtable]$environmentVariables = @{}
) {
    $deploymentEnvironmentVariables = $environmentVariables.Clone()
    $isBicep = $templateFile.originalFilePath -and $templateFile.originalFilePath.EndsWith(".bicep")
    $writeEncryptedFile = $OutFile -and $IsWindows -and $Language -eq 'dotnet'
    $writePlaintextFile = $OutFile -and $isBicep -and !$writeEncryptedFile
    $deploymentOutputs = BuildDeploymentOutputs $serviceName $azContext $deployment $deploymentEnvironmentVariables -HideValues:$writePlaintextFile

    # Azure SDK for .NET on Windows uses DPAPI-encrypted, JSON-encoded environment variables.
    if ($writeEncryptedFile) {
            $outputFile = "$($templateFile.originalFilePath).env"

            $environmentText = $deploymentOutputs | ConvertTo-Json;
            $bytes = [System.Text.Encoding]::UTF8.GetBytes($environmentText)
            $protectedBytes = [Security.Cryptography.ProtectedData]::Protect($bytes, $null, [Security.Cryptography.DataProtectionScope]::CurrentUser)

            Set-Content $outputFile -Value $protectedBytes -AsByteStream -Force

            Write-Host "Test environment settings`n$environmentText`nstored into encrypted $outputFile"
    }
    # Any Bicep template in a repo that has opted into .env files.
    elseif ($writePlaintextFile) {
        $bicepTemplateFile = $templateFile.originalFilePath
        $outputFile = $bicepTemplateFile | Split-Path | Join-Path -ChildPath '.env'
        git check-ignore -- "$outputFile" > $null
        if ($LASTEXITCODE -eq 1) {
            throw "$outputFile is not ignored by .gitignore. No file written."
        }
        if ($LASTEXITCODE -ne 0) {
            throw "Could not check whether $outputFile is ignored by git. No file written."
        }

        # Bicep lint cannot validate credentials or caller-provided values added by this helper.
        $skipReason = if ($ServicePrincipalAuth -or $environmentVariables.PSBase.Count) {
            'Plaintext .env output cannot be used with -ServicePrincipalAuth or nonempty -EnvironmentVariables.'
        } elseif ($deployment.Outputs -and ($deployment.Outputs.GetEnumerator() | Where-Object { $_.Value.Type -eq 'SecureString' })) {
            'Plaintext .env output cannot contain secure deployment outputs.'
        } elseif (!(LintBicepFile $bicepTemplateFile)) {
            "$bicepTemplateFile may write secrets."
        }
        if ($skipReason) {
            Write-Warning "$skipReason No .env file written."
            if ($SelfContainedPostScript) {
                throw 'Cannot write a self-contained post-deployment script with unsafe plaintext deployment outputs.'
            }
            return @{}, $deploymentOutputs
        }

        $environmentText = foreach ($kv in $deploymentOutputs.GetEnumerator()) {
            "$($kv.Key)=`"$($kv.Value)`""
        }

        Set-Content $outputFile -Value $environmentText -Force
        Write-Host "Test environment settings`n$environmentText`nstored in $outputFile"
    }
    else {
        if (!$CI) {
            # Write an extra new line to isolate the environment variables for easy reading.
            Log "Persist the following environment variables based on your detected shell ($shell):`n"
        }

        # Write overwrite warnings first, since local execution prints a runnable command to export variables
        foreach ($key in $deploymentOutputs.Keys) {
            if ([Environment]::GetEnvironmentVariable($key)) {
                Write-Warning "Deployment outputs will overwrite pre-existing environment variable '$key'"
            }
        }

        # Marking values as secret by allowed keys below is not sufficient, as there may be outputs set in the ARM/bicep
        # file that re-mark those values as secret (since all user-provided deployment outputs are treated as secret by default).
        # This variable supports a second check on not marking previously allowed keys/values as secret.
        $notSecretValues = @()
        foreach ($key in $deploymentOutputs.Keys) {
            $value = $deploymentOutputs[$key]
            $deploymentEnvironmentVariables[$key] = $value

            if ($CI) {
                if (ShouldMarkValueAsSecret $serviceName $key $value $notSecretValues) {
                    # Treat all ARM template output variables as secrets since "SecureString" variables do not set values.
                    # In order to mask secrets but set environment variables for any given ARM template, we set variables twice as shown below.
                    LogVsoCommand "##vso[task.setvariable variable=_$key;issecret=true;]$value"
                    Write-Host "Setting variable as secret '$key'"
                }
                else {
                    Write-Host "Setting variable '$key': $value"
                    $notSecretValues += $value
                }
                LogVsoCommand "##vso[task.setvariable variable=$key;]$value"
            }
            else {
                Write-Host ($shellExportFormat -f $key, $value)
            }
        }

        if ($key) {
            # Isolate the environment variables for easy reading.
            Write-Host "`n"
            $key = $null
        }
    }

    return $deploymentEnvironmentVariables, $deploymentOutputs
}

<#
   Writes Resource Manager errors which often have nested exceptions.
   https://learn.microsoft.com/dotnet/api/microsoft.azure.commands.resourcemanager.cmdlets.sdkmodels.psresourcemanagererror
#>
function Write-PSResourceManagerError($resourceManagerError, [int]$level, [int]$maxLevel) {
    if (!$resourceManagerError -or !$resourceManagerError.Message) {
        return;
    }

    # Retrieve one or more messages then decode the strings for readability (remove quote escapes, fix link readability, etc.)
    $parsedMessage = ($resourceManagerError.Message -join "$([System.Environment]::NewLine)$([System.Environment]::NewLine)")
    $parsedMessage = [System.Net.WebUtility]::UrlDecode($parsedMessage)

    $prefix = " " * ($level * 2) + "-"
    Write-Host "$prefix $parsedMessage"

    # Limit the level of nested exceptions to prevent overwhelming users with details and infinite recursive calls.
    if ($level -ge $maxLevel) {
        if ($resourceManagerError.Details.Count -gt 0) {
            Write-Host "$prefix ... (additional nested errors not shown)"
        }

        return;
    }

    foreach ($detail in $resourceManagerError.Details) {
        Write-PSResourceManagerError $detail ($level + 1) $maxLevel
    }
}

function HandleTemplateDeploymentError($templateValidationResult) {
    Write-Warning "Deployment template validation failed"

    if (!$templateValidationResult.Details.Message) {
        Write-Warning "Could not parse template validation error"
        return
    }

    Write-Warning "#####################################################"
    Write-Warning "######### TEMPLATE VALIDATION ERROR DETAILS #########"
    Write-Warning "#####################################################"
    Write-PSResourceManagerError $templateValidationResult 0 5
    Write-Warning "#####################################################"
}

function HandleDeploymentFailure($deployment) {
    Write-Host "Deployment '$($deployment.DeploymentName)' has state '$($deployment.ProvisioningState)' with CorrelationId '$($deployment.CorrelationId)'. Exiting..."
    Write-Host @'
#####################################################
# For help debugging live test provisioning issues, #
# see http://aka.ms/azsdk/engsys/live-test-help     #
#####################################################
'@
    $queryTime = (Get-Date).AddMinutes(-10).ToString("o")
    Write-Host "To check the activity log with the below command after waiting 2 minutes for propagation:"
    Write-Host "(Get-AzActivityLog -CorrelationId '$($deployment.CorrelationId)' -StartTime '$queryTime').Properties.Content.statusMessage"
}
