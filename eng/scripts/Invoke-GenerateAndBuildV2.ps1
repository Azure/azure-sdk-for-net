#Requires -Version 7.0
<#
.SYNOPSIS
script for azure-sdk-for-net CI check in Unified Pipeline

.DESCRIPTION
Automatically generate and verify the SDK for both management-plane and data-plane.
Unified pipeline will run this script.
The optional typespecEmitter input selects an emitter registered in eng/tsp-client-config.yaml.
Missing or empty values preserve the default emitter selection.
The unbranded C# emitter requires the repository's client plugin to be built before generation.

.PARAMETER inputJsonFile
Path to the input json file to contain all the input paramters.

.PARAMETER outputJsonFile
Path to the script output json file.

.EXAMPLE
Run script with default parameters.

Invoke-GenerateAndBuildV2.ps1 -inputJsonFile <inputJsonFile> -outputJsonFile <outputJsonFile>

please refer to eng/scripts/automation/unified-pipeline-test.md for more test scenaros and the sample inputJson and outputJson.

#>
param (
  [string]$inputJsonFile,
  [string]$outputJsonFile
)

. (Join-Path $PSScriptRoot ".." "common" "scripts" "Helpers" PSModule-Helpers.ps1)
. (Join-Path $PSScriptRoot automation GenerateAndBuildLib.ps1)

$inputJson = Get-Content $inputJsonFile | Out-String | ConvertFrom-Json
$swaggerDir = $inputJson.specFolder
if($swaggerDir) {
    $swaggerDir = Resolve-Path $swaggerDir
}
$swaggerDir = $swaggerDir -replace "\\", "/"
[string[]] $inputFilePaths = $inputJson.changedFiles;
$readmeFiles = $inputJson.relatedReadmeMdFiles
$commitid = $inputJson.headSha
$repoHttpsUrl = $inputJson.repoHttpsUrl
$downloadUrlPrefix = $inputJson.installInstructionInput.downloadUrlPrefix
$autorestConfig = $inputJson.autorestConfig
$relatedTypeSpecProjectFolder = $inputJson.relatedTypeSpecProjectFolder
$typespecEmitter = $inputJson.typespecEmitter
$apiVersion = $inputJson.apiVersion
$sdkReleaseType = $inputJson.sdkReleaseType

function Test-MgmtSdkUsingNewGenerator {
    param(
        [string]$serviceType,
        [string]$tspConfigFile,
        [string]$sdkProjectFolder
    )

    if ($serviceType -ne 'resource-manager') {
        return $false
    }

    $tspLocationFile = Join-Path $sdkProjectFolder "tsp-location.yaml"

    if (-not (Test-Path $tspConfigFile) -or -not (Test-Path $tspLocationFile)) {
        return $false
    }

    # Skip if tsp-location.yaml is untracked (i.e. newly created by tsp-client init
    # during this CI run, not yet committed). This avoids marking SDK validation as
    # required for migration PRs where the SDK hasn't been fully migrated yet.
    $untrackedFiles = git -C $sdkProjectFolder ls-files --others --exclude-standard "tsp-location.yaml"
    if ($untrackedFiles) {
        return $false
    }

    $tspConfigContent = Get-Content $tspConfigFile -Raw
    $isNewMgmtEmitter = $tspConfigContent -match '@azure-typespec/http-client-csharp-mgmt'
    $tspLocationContent = Get-Content $tspLocationFile -Raw
    $hasNewEmitterPackageJson = $tspLocationContent -match 'emitterPackageJsonPath:\s*eng/azure-typespec-http-client-csharp-mgmt-emitter-package.json'
    return ($isNewMgmtEmitter -and $hasNewEmitterPackageJson)
}

function Test-DpgSdkUsingNewGenerator {
    param(
        [string]$serviceType,
        [string]$tspConfigFile,
        [string]$sdkProjectFolder
    )

    if ($serviceType -ne 'data-plane') {
        return $false
    }

    $tspLocationFile = Join-Path $sdkProjectFolder "tsp-location.yaml"

    if (-not (Test-Path $tspConfigFile) -or -not (Test-Path $tspLocationFile)) {
        return $false
    }

    $tspConfigContent = Get-Content $tspConfigFile -Raw
    $tspLocationContent = Get-Content $tspLocationFile -Raw

    # Check for @azure-typespec/http-client-csharp (Azure-branded emitter)
    $isAzureDpgEmitter = $tspConfigContent -match '@azure-typespec/http-client-csharp'
    $hasAzureEmitterPackageJson = $tspLocationContent -match 'emitterPackageJsonPath:\s*"?eng/azure-typespec-http-client-csharp-emitter-package\.json"?'

    # Check for @typespec/http-client-csharp (unbranded/core emitter)
    $isCoreDpgEmitter = $tspConfigContent -match '@typespec/http-client-csharp'
    $hasCoreEmitterPackageJson = $tspLocationContent -match 'emitterPackageJsonPath:\s*"?eng/http-client-csharp-emitter-package\.json"?'

    return (($isAzureDpgEmitter -and $hasAzureEmitterPackageJson) -or ($isCoreDpgEmitter -and $hasCoreEmitterPackageJson))
}

function Test-NeedsClientPlugin {
    param(
        [string]$sdkRepoRoot,
        [string]$sdkProjectFolder,
        [string]$tspConfigFile,
        [string]$emitterPackageJsonPath
    )

    if (!$emitterPackageJsonPath) {
        Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module
        $location = Join-Path $sdkProjectFolder "tsp-location.yaml"
        if (Test-Path $location -PathType Leaf) {
            # init --update-if-exists preserves the existing descriptor, even when the field is absent.
            $emitterPackageJsonPath = (ConvertFrom-Yaml (Get-Content $location -Raw -ErrorAction Stop)).emitterPackageJsonPath
        } else {
            # For new packages tsp-client uses the first registered emitter with matching options.
            $config = ConvertFrom-Yaml (Get-Content (Join-Path $sdkRepoRoot "eng/tsp-client-config.yaml") -Raw -ErrorAction Stop)
            $options = (ConvertFrom-Yaml (Get-Content $tspConfigFile -Raw -ErrorAction Stop)).options
            foreach ($emitter in $config.supportedEmitters) {
                if ($options.Keys -ccontains $emitter.name) {
                    $emitterPackageJsonPath = $emitter.path
                    break
                }
            }
        }
    }

    return $emitterPackageJsonPath -and
        [System.IO.Path]::GetFullPath($emitterPackageJsonPath, $sdkRepoRoot) -eq
        [System.IO.Path]::GetFullPath("eng/http-client-csharp-emitter-package.json", $sdkRepoRoot)
}

function Update-PackageVersionSuffix {
    param(
        [string]$csprojPath,
        [string]$sdkReleaseType
    )
    
    if (-not $sdkReleaseType) {
        Write-Host "No sdkReleaseType provided, skipping version suffix update"
        return
    }
    
    if (-not (Test-Path $csprojPath)) {
        Write-Warning "csproj file not found at $csprojPath"
        return
    }
    
    Write-Host "Updating package version suffix based on sdkReleaseType: $sdkReleaseType"
    
    # Load the csproj file as XML
    [xml]$csproj = Get-Content $csprojPath
    
    # Find the PropertyGroup that contains the Version element
    $versionElement = $null
    foreach ($propertyGroup in $csproj.Project.PropertyGroup) {
        if ($propertyGroup.Version) {
            $versionElement = $propertyGroup.SelectSingleNode("Version")
            break
        }
    }
    
    if (-not $versionElement) {
        Write-Warning "No Version element found in $csprojPath"
        return
    }
    
    $currentVersion = $versionElement.InnerText
    Write-Host "Current version: $currentVersion"
    
    $newVersion = $currentVersion
    $versionChanged = $false
    
    if ($sdkReleaseType -eq "beta") {
        # If release type is beta, ensure version has beta suffix
        if ($currentVersion -notmatch '-beta\.\d+$') {
            # Version doesn't have beta suffix, add it
            $newVersion = "$currentVersion-beta.1"
            Write-Host "Adding beta suffix. New version: $newVersion"
            $versionChanged = $true
        } else {
            Write-Host "Version already has beta suffix, no change needed"
        }
    } elseif ($sdkReleaseType -eq "stable") {
        # If release type is stable, remove beta suffix if present
        if ($currentVersion -match '^(.+)-beta\.\d+$') {
            $newVersion = $matches[1]
            Write-Host "Removing beta suffix. New version: $newVersion"
            $versionChanged = $true
        } else {
            Write-Host "Version is already stable (no beta suffix), no change needed"
        }
    } else {
        Write-Warning "Unknown sdkReleaseType: $sdkReleaseType. Expected 'beta' or 'stable'"
        return
    }
    
    # Update and save if version changed
    if ($versionChanged) {
        $versionElement.InnerText = $newVersion
        $csproj.Save($csprojPath)
        Write-Host "Successfully updated version to $newVersion in $csprojPath"
    }
}

function Update-MgmtPackageChangelog {
    param(
        [object]$generatedPackage
    )

    if ([string]::IsNullOrWhiteSpace($generatedPackage.packageName) -or
        [string]::IsNullOrWhiteSpace($generatedPackage.packageFolder) -or
        -not $generatedPackage.packageName.StartsWith("Azure.ResourceManager.")) {
        return
    }

    Write-Host "Start to update changelog for package: $($generatedPackage.packageName)"
    pwsh -File (Join-Path $PSScriptRoot "Automation-Sdk-UpdateChangelog.ps1") `
        -PackagePath $generatedPackage.packageFolder `
        -SdkRepoPath $sdkPath

    if ($LASTEXITCODE -ne 0) {
        Write-Warning "Failed to generate changelog for package '$($generatedPackage.packageName)'. Continuing without changelog updates."
    }
}

$autorestConfigYaml = ""
if ($autorestConfig) {
    $autorestConfig | Set-Content "config.md"
    $autorestConfigYaml = Get-Content -Path ./config.md
    $range = ($autorestConfigYaml | Select-String -Pattern '```').LineNumber
    if ( $range.count -gt 1) {
        $startNum = $range[0];
        $lines = $range[1] - $range[0] - 1
        $autorestConfigYaml = ($autorestConfigYaml | Select -Skip $startNum | Select -First $lines) |Out-String
    }

    Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module
    $yml = ConvertFrom-YAML $autorestConfigYaml
    $requires = $yml["require"]
    if ($requires.Count -gt 0) {
        $readmeFiles = $requires
    }
}

$generatedSDKPackages = New-Object 'Collections.Generic.List[System.Object]'

$sdkPath =  (Join-Path $PSScriptRoot .. ..)
$sdkPath = Resolve-Path $sdkPath
$sdkPath = $sdkPath -replace "\\", "/"
for ($i = 0; $i -le $readmeFiles.Count - 1; $i++) {
    $readmeFile = $readmeFiles[$i] -replace "\\", "/"
    $readme = ""
    if ( $swaggerDir) {
        $readme = (Join-Path $swaggerDir $readmeFile)
    } elseif ( $commitid) {
        if ($repoHttpsUrl) {
            $readme = "$repoHttpsUrl/blob/$commitid/$readmeFile"
        } else {
            $readme = "https://github.com/$org/azure-rest-api-specs/blob/$commitid/$readmeFile"
        }
    } else {
        throw "[ERROR] Neither 'specFolder' nor 'headSha' is provided for `$readmeFile`. Please report this issue through https://aka.ms/azsdk/support/specreview-channel and include this pull request."
    }

    if ($autorestConfigYaml) {
        $readmeFiles[$i] = $readme
        $autorestConfigYaml = ConvertTo-YAML $yml
    }
    Invoke-GenerateAndBuildSDK -readmeAbsolutePath $readme -sdkRootPath $sdkPath -autorestConfigYaml "$autorestConfigYaml" -downloadUrlPrefix "$downloadUrlPrefix" -generatedSDKPackages $generatedSDKPackages
    $generatedSDKPackages[$generatedSDKPackages.Count - 1]['readmeMd'] = @($readmeFile)
}

#update services without readme.md
$serviceWithReadme = @()
foreach( $readme in $readmeFiles) {
    $service, $serviceType = Get-ResourceProviderFromReadme $readme
    $serviceWithReadme += @($service)
}
$inputFileToGen = @()
foreach( $file in $inputFilePaths) {
    if ( $file -match "specification/(?<specName>.*)/data-plane|resource-manager" ) {
        if (!$serviceWithReadme.Contains($matches["specName"])) {
            $inputFileToGen += @($file)
        }
    }

}

if ($inputFileToGen) {
    UpdateExistingSDKByInputFiles -inputFilePaths $inputFileToGen -sdkRootPath $sdkPath -headSha $commitid -repoHttpsUrl $repoHttpsUrl -downloadUrlPrefix "$downloadUrlPrefix" -generatedSDKPackages $generatedSDKPackages
}

$exitCode = 0
# generate sdk from typespec file
if ($relatedTypeSpecProjectFolder) {
    $emitterPackageJsonPath = Get-TypeSpecEmitterPackageJsonPath -typespecEmitter $typespecEmitter -sdkRepoRoot $sdkPath
    foreach ($typespecRelativeFolder in $relatedTypeSpecProjectFolder) {
        $typespecFolder = Resolve-Path (Join-Path $swaggerDir $typespecRelativeFolder)
        $tspConfigFile = Resolve-Path (Join-Path $typespecFolder "tspconfig.yaml")
        $sdkProjectFolder = GetSDKProjectFolder -typespecConfigurationFile $tspConfigFile -sdkRepoRoot $sdkPath -typespecEmitter $typespecEmitter
        $sdkAutorestConfigFile = Join-path $sdkProjectFolder "src" "autorest.md"
        if (Test-Path -Path $sdkAutorestConfigFile) {
            Write-Host "remove $sdkAutorestConfigFile for sdk from typespec."
            Remove-Item -Path $sdkAutorestConfigFile
        }
        $serviceType = "data-plane"
        $packageName = Split-Path $sdkProjectFolder -Leaf
        $isNewMgmtPackage = $false
        if ($packageName.StartsWith("Azure.ResourceManager.")) {
            $serviceType = "resource-manager"
            # Detect whether this is a brand new package (folder doesn't exist yet)
            if (!(Test-Path -Path $sdkProjectFolder)) {
                $isNewMgmtPackage = $true
                Write-Host "Detected new management SDK package: $packageName"
            }
        }
        $repo = $repoHttpsUrl -replace "https://github.com/", ""
        Write-Host "Start to call tsp-client to generate package: $packageName, serviceType: $serviceType, sdkProjectFolder: $sdkProjectFolder"
        
        # Install tsp-client dependencies from eng/common/tsp-client
        $tspClientDir = Resolve-Path (Join-Path $PSScriptRoot "../common/tsp-client")
        Push-Location $tspClientDir
        try {
            Write-Host "Installing tsp-client dependencies from $tspClientDir"
            npm ci
            if ($LASTEXITCODE) {
                Write-Error "Failed to install tsp-client dependencies"
                exit $LASTEXITCODE
            }
        }
        finally {
            Pop-Location
        }
        
        # Use tsp-client from pinned version by passing --prefix to use tsp-client from that directory
        $tspclientArguments = @("exec", "--prefix", "$tspClientDir", "--no", "--", "tsp-client", "init", "--update-if-exists", "--tsp-config", "$tspConfigFile", "--repo", $repo, "--commit", $commitid)
        if ($emitterPackageJsonPath) {
            $tspclientArguments += @("--emitter-package-json-path", $emitterPackageJsonPath)
        }
        if ($swaggerDir) {
            $tspclientArguments += @("--local-spec-repo", "$typespecFolder")
        }
        if ($apiVersion) {
            Write-Warning "apiVersion '$apiVersion' is not supported for .NET SDK generation. The api-version from tspconfig.yaml will be used instead."
        }
        # Unlike the GenerateCode MSBuild target, tsp-client init does not build the local plugin.
        if (Test-NeedsClientPlugin -sdkRepoRoot $sdkPath -sdkProjectFolder $sdkProjectFolder -tspConfigFile $tspConfigFile -emitterPackageJsonPath $emitterPackageJsonPath) {
            Write-Host "Building Client.Plugin for $packageName"
            dotnet build (Join-Path $sdkPath "eng/packages/plugins/client/Client.Plugin/src/Client.Plugin.csproj")
        }
        if (!$LASTEXITCODE) {
            Write-Host "npm $($tspclientArguments -join ' ')"
            & npm @tspclientArguments
        }
        
        if ($LASTEXITCODE) {
          # If Process script call fails, then return with failure to CI and don't need to call GeneratePackage
          Write-Host "[ERROR] Failed to generate typespec project:$typespecFolder. Exit code: $LASTEXITCODE. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
          $generatedSDKPackages.Add(@{
            result = "failed";
            path=@("");
          })
          $exitCode = $LASTEXITCODE
        } else {
            # For new management SDK packages, create scaffolding files
            # that the emitter doesn't generate (README, CHANGELOG, ci.mgmt.yml, etc.)
            if ($isNewMgmtPackage) {
                New-MgmtPackageScaffolding `
                    -sdkProjectFolder $sdkProjectFolder `
                    -packageName $packageName `
                    -sdkRootPath $sdkPath
            }

            # Update package version suffix based on sdkReleaseType
            if ($sdkReleaseType) {
                $csprojPath = Join-Path $sdkProjectFolder "src" "$packageName.csproj"
                Update-PackageVersionSuffix -csprojPath $csprojPath -sdkReleaseType $sdkReleaseType
            }
            
            $relativeSdkPath = Resolve-Path $sdkProjectFolder -Relative
            GeneratePackage `
            -projectFolder $sdkProjectFolder `
            -sdkRootPath $sdkPath `
            -path $relativeSdkPath `
            -downloadUrlPrefix $downloadUrlPrefix `
            -serviceType $serviceType `
            -skipGenerate `
            -generatedSDKPackages $generatedSDKPackages `
            -specRepoRoot $swaggerDir
        }

        $usesNewMgmtEmitter = Test-MgmtSdkUsingNewGenerator -serviceType $serviceType -tspConfigFile $tspConfigFile -sdkProjectFolder $sdkProjectFolder
        $usesNewDpgEmitter = Test-DpgSdkUsingNewGenerator -serviceType $serviceType -tspConfigFile $tspConfigFile -sdkProjectFolder $sdkProjectFolder

        if ($usesNewMgmtEmitter -or $usesNewDpgEmitter) {
            $generatedSDKPackages[$generatedSDKPackages.Count - 1]['typespecProject'] = @($typespecRelativeFolder)
        }
    }
}

foreach ($generatedPackage in $generatedSDKPackages) {
    Update-MgmtPackageChangelog -generatedPackage $generatedPackage
}

$outputJson = [PSCustomObject]@{
    packages = $generatedSDKPackages
}
$outputJson | ConvertTo-Json -depth 100 | Out-File $outputJsonFile
exit $exitCode
