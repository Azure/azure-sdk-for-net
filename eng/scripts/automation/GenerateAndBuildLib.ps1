#Requires -Version 7.0
$CI_YAML_FILE = "ci.yml"
$TSP_LOCATION_FILE = "tsp-location.yaml"

. (Join-Path $PSScriptRoot ".." ".." "common" "scripts" "Helpers" PSModule-Helpers.ps1)
. (Join-Path $PSScriptRoot ".." ".." "common" "scripts" "ChangeLog-Operations.ps1")

#mgmt: swagger directory name to sdk directory name map
$packageNameHash = [ordered]@{
    "azure-kusto" = "kusto";
    "cosmos-db" = "cosmosdb";
    "msi" = "managedserviceidentity";
    "recoveryservicesbackup" = "recoveryservices-backup";
    "recoveryservicessiterecovery" = "recoveryservices-siterecovery";
    "security" = "securitycenter";
    "sql" = "sqlmanagement";
    "vmware" = "avs";
    "web" = "websites";
}

function Get-SwaggerInfo()
{
    param(
        [string]$dir,
        [string]$AUTOREST_CONFIG_FILE = "autorest.md"
    )
    $swaggerInfoRegex = ".*github.*.com\/(?<org>.*)\/azure-rest-api-specs\/blob\/(?<commitID>[0-9a-f]{40})\/specification\/(?<specName>.*)\/resource-manager\/readme.md"
    $rawSwaggerInfoRegex = ".*github.*.com\/(?<org>.*)\/azure-rest-api-specs\/(?<commitID>[0-9a-f]{40})\/specification\/(?<specName>.*)\/resource-manager\/readme.md"
    $swaggerNoCommitRegex = ".*github.*.com\/(?<org>.*)\/azure-rest-api-specs\/(blob\/)?(?<branch>.*)\/specification\/(?<specName>.*)\/resource-manager\/readme.md"
    try
    {
        $autorestfile = (Join-Path $dir $AUTOREST_CONFIG_FILE)
        $content = Get-Content $autorestfile -Raw
        if ($content -match $swaggerInfoRegex)
        {
            return $matches["org"], $matches["specName"], $matches["commitID"]
        }
        if ($content -match $rawSwaggerInfoRegex)
        {
            return $matches["org"], $matches["specName"], $matches["commitID"]
        }
        if ($content -match $swaggerNoCommitRegex)
        {
            return $matches["org"], $matches["specName"], ""
        }
    }
    catch
    {
        Write-Host "[ERROR] Error parsing swagger info: $_"
    }
    Write-Host "Cannot find swagger info"
    exit 1
}

<#
.SYNOPSIS
create or update the autorest config file for sdk (autorest.md)

.DESCRIPTION
1. update input-file or require block according to the input parameter. If readme parameter is provided, autorest.md will
contain only require block, if input-file parameter is provided, autorest.md will contain only require block.
2. merge the autorestConfig to the autorest.md

.PARAMETER autorestFilePath
Path to the sdk autorest config file (autorest.md).

.PARAMETER namespace
The service namespace, it is equal to the SDK package folder name.

.PARAMETER inputfile
Paths to input-file.
e.g http://***/*.json for one input-file.
If more than one input-file path provided, please write as followin:
- http://****/*.json
- http://****/**.json

.PARAMETER readme
Path to readme file. If readme is provided, we will ignore inputfile parameter.

.EXAMPLE
Call function with default parameters.

CreateOrUpdateAutorestConfigFile -autorestFilePath <autorestFilePath> -namespace <namespace>

#>
function CreateOrUpdateAutorestConfigFile() {
    param (
        [string]$autorestFilePath,
        [string]$namespace,
        [string]$inputfile = "",
        [string]$readme = "",
        [string]$autorestConfigYaml = ""
    )

    $fileContent = ""
    if (Test-Path -Path $autorestFilePath) {
        $fileContent = Get-Content -Path $autorestFilePath -Raw
    }
    if (![String]::IsNullOrWhiteSpace($fileContent)) {
        if (($readme -ne "") -or ($inputfile -ne "")) {
            $configline = ""
            if ($readme) {
                Write-Host "Updating autorest.md file to config required readme file."
                $configline = "require:`n- ${readme}`n"
            } elseif ($inputfile) {
                Write-Host "Updating autorest.md file to update input-file."
                if ($inputfile.StartsWith('-')) {
                    $configline = "input-file:`n$inputfile`n"
                } else {
                    $configline = "input-file:"  + "$inputfile`n"
                }
            }

            $inputRegex = "(?:(?:input-file|require)\s*:\s*\r?\n(?:\s*-\s+.*\r?\n)+|(?:input-file|require):\s+.*)"
            $fileContent = $fileContent -replace $inputRegex, $configline
            $fileContent | Set-Content $autorestFilePath
        }

        # update autorest.md with configuration
        if ( $autorestConfigYaml) {
            Write-Host "Update autorest.md with configuration."
            $range = ($autorestConfigYaml | Select-String -Pattern '```').LineNumber
            if ( $range.count -gt 1) {
                $startNum = $range[0];
                $lines = $range[1] - $range[0] - 1
                $autorestConfigYaml = ($autorestConfigYaml | Select -Skip $startNum | Select -First $lines) |Out-String
            }

            Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module
            $yml = ConvertFrom-YAML $autorestConfigYaml

            $fileContent = Get-Content -Path $autorestFilePath
            foreach ( $key in $yml.keys) {
                if ( ($key -eq "output-folder") -or ($key -eq "require")) {
                    continue;
                }
                $match = ($fileContent | Select-String -Pattern $key).LineNumber
                if ($match.count -gt 0) {
                    $fileContent[$match[0] - 1] = $key + ": " + $yml[$key];
                } else {
                    $startNum = ($fileContent | Select-String -Pattern '```').LineNumber[0]
                    $fileContent[$startNum - 1] += ([Environment]::NewLine + $key + ": " + $yml[$key])
                }
            }

            $fileContent | Out-File $autorestFilePath
        }
    } else {
        Write-Host "autorest.md does not exist. start to create one."
        if ( $autorestConfigYaml ) {
            Write-Host "Create autorest.md with configuration."
            $autorestConfigYaml = "# $namespace`n"  + '``` yaml' + "`n$autorestConfigYaml" + '```' + "`n";
            $autorestConfigYaml | Out-File $autorestFilePath
        } else {
            Throw "[ERROR] autorest.md does not exist, and no autorest configuration to create one. Please provide the necessary autorest configuration."
        }
    }
}

function Update-CIYmlFile() {
    param (
        [string]$ciFilePath,
        [string]$artifact
    )
    if (Test-Path -Path $ciFilePath) {
        $packageRex = "name *: $artifact"
        if ((Get-Content $ciFilePath | Select-String -Pattern $packageRex).Matches.Success) {
            Write-Host "CI already enabled."
        } else {
            $safeName = $artifact.Replace('.', '')
            $artifactsBlockRex = "Artifacts *:"
            $startNum = (Get-Content $ciFilePath | Select-String -Pattern $artifactsBlockRex).LineNumber[0]
            $fileContent = Get-Content -Path $ciFilePath
            $fileContent[$startNum - 1] += ([Environment]::NewLine + "    - " + "name: $artifact" + [Environment]::NewLine + "      safeName: $safeName")
            $fileContent | Set-Content $ciFilePath
        }
    } else {
        Throw "ci.yml doesn't exist."
    }
}

function Test-MgmtTriggerPathCovered {
    param(
        [object]$pattern,
        [string]$packagePath
    )

    if ($pattern -isnot [string] -or [string]::IsNullOrWhiteSpace($pattern) -or
        $pattern -cne $pattern.Trim() -or $pattern.Contains('\') -or
        $pattern.Contains('//') -or $pattern.StartsWith('!')) {
        return $false
    }

    $normalized = $pattern.TrimStart('/')
    if ($normalized -cmatch '(^|/)\.\.?(/|$)') {
        return $false
    }
    if ($normalized.IndexOfAny([char[]]@('*', '?', '[')) -lt 0) {
        $clean = $normalized.TrimEnd('/')
        return $clean -ceq '' -or $clean -ceq $packagePath -or
            $packagePath.StartsWith("$clean/", [StringComparison]::Ordinal)
    }

    # Only trailing '*' / '**' wildcards can provably cover the entire package subtree.
    $stem = $normalized.TrimEnd('*')
    if ($stem.IndexOfAny([char[]]@('*', '?', '[')) -ge 0) {
        return $false
    }
    if ($stem -ceq '') {
        return $true
    }
    if ($stem.EndsWith('/')) {
        $dir = $stem.TrimEnd('/')
        return $dir -ceq '' -or $dir -ceq $packagePath -or
            $packagePath.StartsWith("$dir/", [StringComparison]::Ordinal)
    }

    return "$packagePath/".StartsWith($stem, [StringComparison]::Ordinal)
}

function Test-MgmtTriggerPathExcludeAffectsPackage {
    param(
        [object]$pattern,
        [string]$packagePath
    )

    if ($pattern -isnot [string] -or [string]::IsNullOrWhiteSpace($pattern) -or
        $pattern -cne $pattern.Trim() -or $pattern.Contains('\') -or
        $pattern.Contains('//') -or $pattern.StartsWith('!')) {
        return $true
    }

    $normalized = $pattern.TrimStart('/')
    if ($normalized -cmatch '(^|/)\.\.?(/|$)') {
        return $true
    }
    $wildcardIndex = $normalized.IndexOfAny([char[]]@('*', '?', '['))
    if ($wildcardIndex -lt 0) {
        $clean = $normalized.TrimEnd('/')
        if ($clean -ceq '') {
            return $true
        }
        return $clean -ceq $packagePath -or
            $packagePath.StartsWith("$clean/", [StringComparison]::Ordinal) -or
            $clean.StartsWith("$packagePath/", [StringComparison]::Ordinal)
    }

    $prefix = $normalized.Substring(0, $wildcardIndex)
    $packagePrefix = "$packagePath/"
    $compareLength = [Math]::Min($prefix.Length, $packagePrefix.Length)
    return $prefix.Substring(0, $compareLength) -ceq $packagePrefix.Substring(0, $compareLength)
}

function Update-MgmtCIYmlFile {
    param(
        [string]$ciFilePath,
        [string]$artifact,
        [string]$service
    )

    Import-Module powershell-yaml -MinimumVersion 0.4.1 -ErrorAction Stop
    if ($artifact -cnotmatch '^[A-Za-z0-9][A-Za-z0-9._-]*$' -or $service -cnotmatch '^[A-Za-z0-9][A-Za-z0-9._-]*$') {
        throw "Invalid package or service name for $ciFilePath."
    }

    $content = Get-Content -Path $ciFilePath -Raw -ErrorAction Stop
    $pipeline = ConvertFrom-Yaml $content -ErrorAction Stop
    $parameters = $pipeline.extends.parameters
    if (-not $parameters -or $parameters.ServiceDirectory -cne $service -or $parameters.Artifacts -isnot [System.Collections.IList]) {
        throw "Cannot update ${ciFilePath}: expected artifacts and ServiceDirectory '$service'."
    }

    $packagePath = "sdk/$service/$artifact"
    $newline = if ($content.Contains("`r`n")) { "`r`n" } else { "`n" }
    $trigger = $pipeline.trigger
    if ($trigger -is [string] -and $trigger -ceq 'none') {
        # Do not enable the previously disabled pipeline for existing packages.
        $disabled = [regex]::Match($content, '(?m)^trigger:[ \t]*none[ \t]*(?<comment>#[^\r\n]*)?(?=\r?$)')
        if (-not $disabled.Success) {
            throw "Cannot update the disabled trigger in $ciFilePath; update it manually."
        }
        $comment = if ($disabled.Groups['comment'].Success) { " $($disabled.Groups['comment'].Value)" } else { '' }
        $replacement = @(
            "trigger:$comment"
            '  branches:'
            '    include:'
            '    - main'
            '    - hotfix/*'
            '    - release/*'
            '  paths:'
            '    include:'
            "    - $packagePath"
        ) -join $newline
        $content = $content.Remove($disabled.Index, $disabled.Length).Insert($disabled.Index, $replacement)
    }
    elseif ($trigger -is [System.Collections.IDictionary]) {
        if ($trigger.batch -eq $true) {
            throw "Cannot enable auto-release for $artifact in ${ciFilePath}: the trigger is batched."
        }
        $branches = $trigger.branches
        if ($branches -and $branches -isnot [System.Collections.IDictionary]) {
            throw "Cannot inspect branch filters in $ciFilePath; update the trigger manually."
        }
        if (($branches -and $branches.Contains('include') -and
             -not @($branches.include | Where-Object { 'main' -like $_ }).Count) -or
            ($branches.exclude -and @($branches.exclude | Where-Object { 'main' -like $_ }).Count)) {
            throw "Cannot enable auto-release for $artifact in ${ciFilePath}: the trigger excludes main."
        }

        $paths = $trigger.paths
        if ($null -ne $paths) {
            if ($paths -isnot [System.Collections.IDictionary] -or
                @($paths.Keys | Where-Object { $_ -cnotin @('include', 'exclude') }).Count -gt 0) {
                throw "Cannot safely update path filters in $ciFilePath; update the trigger manually."
            }
            if ($paths.Contains('exclude') -and $null -ne $paths.exclude) {
                if ($paths.exclude -isnot [System.Collections.IList]) {
                    throw "Cannot safely update path filters in $ciFilePath; update the trigger manually."
                }
                foreach ($excludePattern in $paths.exclude) {
                    if (Test-MgmtTriggerPathExcludeAffectsPackage -pattern $excludePattern -packagePath $packagePath) {
                        throw "Cannot safely update path filters in $ciFilePath; update the trigger manually."
                    }
                }
            }
            if ($paths.Contains('include')) {
                if ($paths.include -isnot [System.Collections.IList] -or
                    @($paths.include | Where-Object { $_ -isnot [string] -or [string]::IsNullOrWhiteSpace($_) }).Count -gt 0) {
                    throw "Cannot safely update path includes in $ciFilePath; update the trigger manually."
                }
                $isCovered = [bool]@($paths.include | Where-Object { Test-MgmtTriggerPathCovered -pattern $_ -packagePath $packagePath }).Count
                if (-not $isCovered) {
                    # Preserve existing YAML comments and formatting rather than reserializing the pipeline.
                    $triggerBlock = [regex]::Match($content, '(?m)^trigger:[ \t]*(?:#[^\r\n]*)?\r?\n(?<body>(?:(?:[ \t]+[^\r\n]*|[ \t]*#[^\r\n]*|[ \t]*)\r?\n)*)')
                    $pathsBlock = [regex]::Match($triggerBlock.Groups['body'].Value, '(?m)^  paths:[ \t]*(?:#[^\r\n]*)?\r?\n(?<body>(?:(?: {4,}[^\r\n]*| {2,}#[^\r\n]*|[ \t]*)\r?\n)*)')
                    $include = [regex]::Match($pathsBlock.Groups['body'].Value, '(?m)^    include:[ \t]*(?:#[^\r\n]*)?(?=\r?$)')
                    if (-not $triggerBlock.Success -or -not $pathsBlock.Success -or -not $include.Success) {
                        throw "Cannot safely update path includes in $ciFilePath; update the trigger manually."
                    }
                    $following = $pathsBlock.Groups['body'].Value.Substring($include.Index + $include.Length)
                    $firstPath = [regex]::Match($following, '\A(?:\r?\n[ \t]*(?:#[^\r\n]*)?)*\r?\n(?<indent> {4,})-[ \t]+')
                    if (-not $firstPath.Success) {
                        throw "Cannot safely update path includes in $ciFilePath; update the trigger manually."
                    }
                    $indent = $firstPath.Groups['indent'].Value
                    $position = $triggerBlock.Groups['body'].Index + $pathsBlock.Groups['body'].Index + $include.Index + $include.Length
                    $content = $content.Insert($position, "$newline$indent- $packagePath")
                }
            }
        }
    }
    elseif ($trigger -is [System.Collections.IList]) {
        if (-not @($trigger | Where-Object { 'main' -like $_ }).Count) {
            throw "Cannot enable auto-release for $artifact in ${ciFilePath}: the trigger excludes main."
        }
    }
    elseif ($null -ne $trigger -or $pipeline.Contains('trigger')) {
        throw "Cannot inspect the trigger in $ciFilePath; update it manually."
    }

    $artifacts = @($parameters.Artifacts | ForEach-Object { $_.name })
    if ($artifact -cnotin $artifacts) {
        $artifactsLine = [regex]::Match($content, '(?m)^    Artifacts:[ \t]*(?:#[^\r\n]*)?(?=\r?$)')
        if (-not $artifactsLine.Success) {
            throw "Cannot safely update artifacts in $ciFilePath; update them manually."
        }
        $following = $content.Substring($artifactsLine.Index + $artifactsLine.Length)
        $firstArtifact = [regex]::Match($following, '\A(?:\r?\n[ \t]*(?:#[^\r\n]*)?)*\r?\n(?<indent> {4,})-[ \t]+name:')
        if (-not $firstArtifact.Success) {
            throw "Cannot safely update artifacts in $ciFilePath; update them manually."
        }
        $indent = $firstArtifact.Groups['indent'].Value
        $safeName = $artifact.Replace('.', '')
        $content = $content.Insert($artifactsLine.Index + $artifactsLine.Length, "$newline$indent- name: $artifact$newline$indent  safeName: $safeName")
    }

    $updated = ConvertFrom-Yaml $content -ErrorAction Stop
    if ($artifact -cnotin @($updated.extends.parameters.Artifacts | ForEach-Object { $_.name })) {
        throw "Failed to add $artifact to $ciFilePath."
    }
    if ($updated.trigger -is [System.Collections.IDictionary] -and
        $null -ne $updated.trigger.paths -and
        $updated.trigger.paths.Contains('include') -and
        -not @($updated.trigger.paths.include | Where-Object { Test-MgmtTriggerPathCovered -pattern $_ -packagePath $packagePath }).Count) {
        throw "Failed to add $packagePath to $ciFilePath."
    }
    Set-Content -Path $ciFilePath -Value $content -NoNewline -ErrorAction Stop
}
<#
.SYNOPSIS
Prepare the SDK pacakge for data-plane.
Update the autorest.md.

#>
function Update-DataPlanePackageFolder() {
  param(
      [string]$service,
      [string]$namespace,
      [string]$sdkPath = "",
      [string]$inputfiles = "", # input files, separated by semicolon if more than one
      [string]$readme = "",
      [string]$autorestConfigYaml = "",
      [string]$securityScope = "",
      [string]$securityHeaderName = "",
      [string]$AUTOREST_CONFIG_FILE = "autorest.md",
      [string]$outputJsonFile = "output.json"
  )

  $sdkPath = $sdkPath -replace "\\", "/"

  $inputfile = ""
  $fileArray = $inputfiles.Split(";")
  if (($inputfiles -ne "") -And ($fileArray.Length -gt 0)) {
    for ($i = 0; $i -lt $fileArray.Count ; $i++) {
        $inputfile = $inputfile + [Environment]::NewLine + "- " + $fileArray[$i]
    }
  }

  $serviceFolder = (Join-Path $sdkPath "sdk" $service)
  if (!(Test-Path -Path $serviceFolder)) {
    Write-Host "service folder does not exist! create the folder $serviceFolder"
    New-Item -Path $serviceFolder -ItemType Directory
  }
  $projectFolder=(Join-Path $sdkPath "sdk" $service $namespace)
  $ciymlFilePath =(Join-Path $sdkPath "sdk" $service $CI_YAML_FILE)
  $apifolder = (Join-Path $projectFolder "api")
  Write-Host "projectFolder:$projectFolder, apifolder:$apifolder"
  if ((Test-Path -Path $projectFolder) -And (Test-Path -Path $apifolder)) {
    Write-Host "Path exists!"
    # update the input-file url if needed.
    $file = (Join-Path $projectFolder "src" $AUTOREST_CONFIG_FILE)
    CreateOrUpdateAutorestConfigFile -autorestFilePath $file -namespace $namespace -inputfile "$inputfile" -readme "$readme" -autorestConfigYaml "$autorestConfigYaml"
    Update-CIYmlFile -ciFilePath $ciymlFilePath -artifact $namespace
  } else {
    Write-Host "[ERROR] Project directory doesn't exist. It is a new .NET SDK. We will not support onboard a new SDK from swagger. Please contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
    exit 1
  }

  Push-Location $sdkPath
  $relativeFolderPath = Resolve-Path $projectFolder -Relative
  Pop-Location

  $outputJson = [PSCustomObject]@{
    service = $service
    packageName = $namespace
    projectFolder = $projectFolder
    path = @($relativeFolderPath)
  }

  $outputJson | ConvertTo-Json -depth 100 | Out-File $outputJsonFile
  return $projectFolder
}

<#
.SYNOPSIS
Prepare the SDK pacakge for mangement-plane.
Update the autorest.md.

#>
function Update-MgmtPackageFolder() {
    param(
        [string]$service = "",
        [string]$packageName = "",
        [string]$sdkPath = "",
        [string]$readme = "",
        [string]$AUTOREST_CONFIG_FILE = "autorest.md",
        [string]$outputJsonFile = "newPacakgeOutput.json"
    )

    if ($packageName -eq "") {
        $packageName = $service
    }

    $projectFolder = (Join-Path $sdkPath "sdk" $packageName "Azure.ResourceManager.*")
    $mgmtPackageName = ""
    $projectFolder = $projectFolder -replace "\\", "/"
    $projectFolders = @(Get-ChildItem -Path $projectFolder -Directory -ErrorAction SilentlyContinue)
    if ($projectFolders.Count -gt 0) {
      Write-Host "Path exists!"
      if ($projectFolders.Count -eq 1) {
        $folderinfo = $projectFolders[0]
      } else {
        $autorestProjectFolders = @($projectFolders | Where-Object {
          Test-Path -Path (Join-Path $_.FullName "src" $AUTOREST_CONFIG_FILE)
        })
        if ($autorestProjectFolders.Count -eq 1) {
          $folderinfo = $autorestProjectFolders[0]
        } else {
          $projectFolderNames = $projectFolders.Name -join ", "
          Write-Host "[ERROR] Multiple management SDK packages match sdk/${packageName}: $projectFolderNames. Cannot infer which package to generate for readme '$readme'."
          exit 1
        }
      }
      $mgmtPackageName = $folderinfo.Name
      $projectFolder = $folderinfo.FullName -replace "\\", "/"
    } else {
      Write-Host "[ERROR] Project directory doesn't exist. It is a new .NET SDK. We will not support onboard a new service SDK from swagger. Please contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
      exit 1
    }

    # update the readme path.
    if ($readme) {
      Write-Host "Updating autorest.md file."
      $requirefile = "require: $readme"
      $rquirefileRex = "require *:.*.md"
      $file="$projectFolder/src/$AUTOREST_CONFIG_FILE"
      (Get-Content $file) -replace $rquirefileRex, "$requirefile" | Set-Content $file
    }

    Push-Location $sdkPath
    $relativeFolderPath = Resolve-Path $projectFolder -Relative
    Pop-Location

    $outputJson = [PSCustomObject]@{
      service = $service
      packageName = $mgmtPackageName
      projectFolder = $projectFolder
      path = @($relativeFolderPath)
    }
    $outputJson | ConvertTo-Json -depth 100 | Out-File $outputJsonFile

    return $projectFolder
}

function CreateOrUpdateTypeSpecConfigFile() {
    param (
        [string]$typespecConfigurationFile,
        [string]$directory,
        [string]$commit = "",
        [string]$repo = "",
        [string]$specRoot = "",
        [string]$additionalSubDirectories="" #additional directories needed, separated by semicolon if more than one

    )
    if (!(Test-Path -Path $typespecConfigurationFile)) {
        New-Item -Path $typespecConfigurationFile
    }

    Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module
    $configuration = Get-Content -Path $typespecConfigurationFile -Raw | ConvertFrom-Yaml
    if ( !$configuration) {
        $configuration = @{}
    }
    $configuration["directory"] = $directory
    if ($commit) {
        $configuration["commit"] = $commit
    } else {
        $configuration.Remove("commit")
    }
    if ($repo) {
        $configuration["repo"] = $repo
    } else {
        $configuration.Remove("repo")
    }

    if ($specRoot) {
        $configuration["spec-root-dir"] = $specRoot
    } else {
        $configuration.Remove("spec-root-dir")
    }

    if ($additionalSubDirectories) {
        $directoryArray = [string[]]$additionalSubDirectories.Split(";")
        $configuration["additionalDirectories"] = [Collections.Generic.List[string]]$directoryArray;
    } else {
        $configuration.Remove("additionalDirectories")
    }

    $configuration |ConvertTo-Yaml | Out-File $typespecConfigurationFile
}

function New-TypeSpecPackageFolder() {
    param(
        [string]$service,
        [string]$namespace,
        [string]$sdkPath = "",
        [string]$relatedTypeSpecProjectFolder,
        [string]$commit = "",
        [string]$repo = "",
        [string]$specRoot = "",
        [string]$additionalSubDirectories="", #additional directories needed, separated by semicolon if more than one
        [string]$outputJsonFile = "$PWD/output.json"
    )
    $serviceFolder = (Join-Path $sdkPath "sdk" $service)
    if (!(Test-Path -Path $serviceFolder)) {
        Write-Host "service folder does not exist! create the folder $serviceFolder"
        New-Item -Path $serviceFolder -ItemType Directory
    }
    $projectFolder=(Join-Path $sdkPath "sdk" $service $namespace)
    $ciymlFilePath =(Join-Path $sdkPath "sdk" $service $CI_YAML_FILE)
    $apifolder = (Join-Path $projectFolder "api")
    Write-Host "projectFolder:$projectFolder, apifolder:$apifolder"
    if ((Test-Path -Path $projectFolder) -And (Test-Path -Path $apifolder)) {
        Write-Host "Path exists!"
        if (Test-Path -Path $projectFolder/src/autorest.md) {
            Remove-Item -Path $projectFolder/src/autorest.md
        }

        CreateOrUpdateTypeSpecConfigFile `
            -typespecConfigurationFile $projectFolder/$TSP_LOCATION_FILE `
            -directory $relatedTypeSpecProjectFolder `
            -commit $commit `
            -repo $repo `
            -specRoot $specRoot `
            -additionalSubDirectories $additionalSubDirectories

        Update-CIYmlFile -ciFilePath $ciymlFilePath -artifact $namespace
    } else {
        Write-Host "Path doesn't exist. create template."
        dotnet new -i $sdkPath/sdk/template
        Write-Host "Create project folder $projectFolder"
        if (Test-Path -Path $projectFolder) {
            Remove-Item -Path $projectFolder -ItemType Directory
        }

        Push-Location $serviceFolder
        $namespaceArray = $namespace.Split(".")
        if ( $namespaceArray.Count -lt 3) {
            Throw "[ERROR] Invalid namespace name provided: $namespace. Please provide valid namespace."
        }

        $endIndex = $namespaceArray.Count - 2
        $clientName = $namespaceArray[-1]
        $groupName = $namespaceArray[1..$endIndex] -join "."
        $dotnetNewCmd = "dotnet new azsdkdpg --name $namespace --clientName $clientName --groupName $groupName --serviceDirectory $service --force"

        if (Test-Path -Path $ciymlFilePath) {
            Write-Host "ci.yml already exists. update it to include the new serviceDirectory."
            Update-CIYmlFile -ciFilePath $ciymlFilePath -artifact $namespace

            $dotnetNewCmd = $dotnetNewCmd + " --includeCI false"
        }
        # dotnet new azsdkdpg --name $namespace --clientName $clientName --groupName $groupName --serviceDirectory $service --swagger $inputfile --securityScopes $securityScope --securityHeaderName $securityHeaderName --includeCI true --force
        Write-Host "Invoke dotnet new command: $dotnetNewCmd"
        Invoke-Expression $dotnetNewCmd

        $projFile = (Join-Path $projectFolder "src" "$namespace.csproj")
        $fileContent = Get-Content -Path $projFile
        $fileContent = $fileContent -replace '<Version>[^<]+</Version>', '<Version>1.0.0-beta.1</Version>'
        $fileContent | Out-File $projFile
        Pop-Location
        # dotnet sln
        Push-Location $projectFolder
        if (Test-Path -Path $projectFolder/src/autorest.md) {
            Remove-Item -Path $projectFolder/src/autorest.md
        }

        CreateOrUpdateTypeSpecConfigFile `
            -typespecConfigurationFile $projectFolder/$TSP_LOCATION_FILE `
            -directory $relatedTypeSpecProjectFolder `
            -commit $commit `
            -repo $repo `
            -specRoot $specRoot `
            -additionalSubDirectories $additionalSubDirectories

        dotnet sln remove src/$namespace.csproj
        dotnet sln add src/$namespace.csproj
        dotnet sln remove tests/$namespace.Tests.csproj
        dotnet sln add tests/$namespace.Tests.csproj
        Pop-Location
  }

  Push-Location $sdkPath
  $relativeFolderPath = Resolve-Path $projectFolder -Relative
  Pop-Location

  $outputJson = [PSCustomObject]@{
    service = $service
    packageName = $namespace
    projectFolder = $projectFolder
    path = @($relativeFolderPath)
  }

  $outputJson | ConvertTo-Json -depth 100 | Out-File $outputJsonFile
  return $projectFolder
}

function Get-ResourceProviderFromReadme($readmeFile) {
    $readmeFile = $readmeFile -replace "\\", "/"
    $pathArray = $readmeFile.Split("/");

    if ( $pathArray.Count -lt 3) {
        Throw "[ERROR] Invalid readme file path: $readmeFile. A valid readme file path should contain specName and serviceType and be of the form <specName>/<serviceType>/readme.md, e.g. specification/deviceupdate/data-plane/readme.md"
    }

    $index = [array]::indexof($pathArray, "data-plane")
    if ($index -eq -1) {
        $index = [array]::indexof($pathArray, "resource-manager")
    }
    if ($index -ne -1) {
        $specName = $pathArray[$index-1]
        $serviceType = $pathArray[$index]
        Write-Host "specName: $specName, serviceType: $serviceType"

        return $specName, $serviceType
    }

    Throw "[ERROR] Fail to retrive the service name and type from $readmeFile. Please provide a valid readme file path, e.g. specification/deviceupdate/data-plane/readme.md"
}

<#
.SYNOPSIS
Generate and Build SDK via readme.md configuration file.

.DESCRIPTION
Generate and Build SDK for a service by readme.md file.

.PARAMETER readmeAbsolutePath
The absolute Path to the readme.md configuration file.

.PARAMETER sdkRootPath
Path to the root directory of azure-sdk-for-net repo.

.PARAMETER autorestConfigYaml
The autorest config string in yaml format

.PARAMETER downloadUrlPrefix
The download url prefix

.PARAMETER generatedSDKPackages
The out parameter which will store the genarated package information. It is an object array.

.EXAMPLE
Run script with default parameters.

Invoke-GenerateAndBuildSDK -readmeAbsolutePath <path-to-readme> -sdkRootPath <path-to-sdk-root-directory> -generatedSDKPackages <package-object-list>

#>

$DotNetSupportChannelLink = "https://aka.ms/azsdk/dotnet-teams-channel"
function Invoke-GenerateAndBuildSDK () {
    param(
        [string]$readmeAbsolutePath,
        [string]$sdkRootPath,
        [string]$autorestConfigYaml = "",
        [string]$downloadUrlPrefix = "",
        [object]$generatedSDKPackages
    )
    $readmeFile = $readmeAbsolutePath -replace "\\", "/"
    Write-Host "readmeFile:$readmeFile"
    $service, $serviceType = Get-ResourceProviderFromReadme $readmeFile
    Write-Host "service:$service, serviceType:$serviceType"

    if (!$readmeFile.StartsWith("http") -And !(Test-Path -Path $readmeFile)) {
        Write-Host "[ERROR] readme file '$readmeFile' does not exist. Please provide a valid readme file path."
        exit 1
    }

    $packagesToGen = @()
    $newPackageOutput = "newPackageOutput.json"
    if ( $serviceType -eq "resource-manager" ) {
        Write-Host "Generate resource-manager SDK client library."
        $package = $service
        if ($null -ne $packageNameHash[$service] -and $packageNameHash[$service] -ne "") {
            $package = $packageNameHash[$service]
            Write-Host "rename package name to $package"
        }
        $projectFolder = (Join-Path $sdkRootPath "sdk" $package "Azure.ResourceManager.*")
        if (Test-Path -Path $projectFolder) {
            Update-MgmtPackageFolder -service $service -packageName $package -sdkPath $sdkRootPath -commitid $commitid -readme $readmeFile -outputJsonFile $newpackageoutput
            if ( !$?) {
                Write-Host "[ERROR] Failed to create sdk project folder.service:$service,package:$package, sdkPath:$sdkRootPath,readme:$readmeFile.exit code: $?. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                exit 1
            }
            $newPackageOutputJson = Get-Content $newPackageOutput | Out-String | ConvertFrom-Json
            $packagesToGen = $packagesToGen + @($newPackageOutputJson)
            Remove-Item $newPackageOutput
        } else {
            Write-Host "Path doesn't exist. create template."
            Write-Host "[ERROR] The service $service is not onboarded yet. We will not support onboard a new service from swagger. Please contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
            exit 1
        }
    } else {
        Write-Host "Generate data-plane SDK client library."
        $namespace = ""
        if ( $autorestConfigYaml) {
            # support single package
            $range = ($autorestConfigYaml | Select-String -Pattern '```').LineNumber
            if ( $range.count -gt 1) {
                $startNum = $range[0];
                $lines = $range[1] - $range[0] - 1
                $autorestConfigYaml = ($autorestConfigYaml | Select -Skip $startNum | Select -First $lines) |Out-String
            }

            Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module
            $yml = ConvertFrom-YAML $autorestConfigYaml

            $outputFolder = $yml["output-folder"]
            if ($outputFolder) {
                $directories = $outputFolder.Split("/");
                $service = $directories[-2];
                $namespace = $directories[-1];
            }

            $projectFolder=(Join-Path $sdkRootPath "sdk" $service $namespace)
            if (Test-Path -Path $projectFolder) {
                Write-Host "Path exists!"
                Update-DataPlanePackageFolder -service $service -namespace $namespace -sdkPath $sdkRootPath -readme $readmeFile -autorestConfigYaml "$autorestConfigYaml" -outputJsonFile $newpackageoutput
                if ( !$? ) {
                    Write-Host "[ERROR] Failed to create sdk project folder.service:$service,namespace:$namespace, sdkPath:$sdkRootPath,readme:$readmeFile,autorestConfigYaml:$autorestConfigYaml.exit code: $?. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                    exit 1
                }
                $newPackageOutputJson = Get-Content $newPackageOutput | Out-String | ConvertFrom-Json
                $packagesToGen = $packagesToGen + @($newPackageOutputJson)
                Remove-Item $newPackageOutput
            } else {
                Write-Host "SDK project folder doesn't exist."
                Write-Host "[ERROR] The service $service is not onboarded yet. We will not support onboard a new service from swagger. Please contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                exit 1
            }
        } else {
            # handle scenaro: multiple SDK packages one md file.
            # npx autorest --version=3.8.4 --csharp $readmeFile --csharp-sdks-folder=$sdkRootPath --skip-csproj --clear-output-folder=true
            # handle the sdk package already exists. The service may be onboarded before.
            $serviceSDKDirectory = (Join-Path $sdkRootPath "sdk" $service)
            $folders = Get-ChildItem $serviceSDKDirectory -Directory -exclude *.*Management*,Azure.ResourceManager*
            $regexForMatch="$service"
            if ($readmeAbsolutePath -match ".*$service(?<spec>.*)[/|\\]readme.md" ) {
                $regexForMatch = $matches["spec"] -replace "/|\\", "[/|\\]"
                $regexForMatch = "$service$regexForMatch"
            }
            foreach ($item in $folders) {
                $folder=$item.Name
                # filter out the valid sdk package by the readme path to process.
                $autorestFilePath = (Join-Path $serviceSDKDirectory $folder "src" "autorest.md")
                if (Test-Path -Path $autorestFilePath) {
                    $fileContent = Get-Content $autorestFilePath -Raw
                    if ($fileContent -match $regexForMatch) {
                        $projectFolder=(Join-Path $sdkRootPath "sdk" $service $folder)
                        if (Test-Path -Path $projectFolder) {
                            Write-Host "Path exists!"
                            Update-DataPlanePackageFolder -service $service -namespace $folder -sdkPath $sdkRootPath -readme $readmeFile -outputJsonFile $newpackageoutput
                            if ( !$? ) {
                                Write-Host "[ERROR] Failed to create sdk project folder.service:$service,namespace:$folder, sdkPath:$sdkRootPath,readme:$readmeFile. exit code: $?. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                                exit 1
                            }
                            $newPackageOutputJson = Get-Content $newPackageOutput | Out-String | ConvertFrom-Json
                            $packagesToGen = $packagesToGen + @($newPackageOutputJson)
                            Remove-Item $newPackageOutput
                        } else {
                            Write-Host "SDK project folder doesn't exist."
                            Write-Host "[ERROR] The service $service is not onboarded yet. We will not support onboard a new service from swagger. Please contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                            exit 1
                        }
                    }
                }
            }
        }
    }

    foreach ( $package in $packagesToGen )
    {
        $projectFolder = $package.projectFolder
        $path = $package.path
        $service = $package.service
        # $packageName = $package.packageName
        Write-Host "projectFolder:$projectFolder"

        GeneratePackage -projectFolder $projectFolder -sdkRootPath $sdkRootPath -path $path -downloadUrlPrefix $downloadUrlPrefix -serviceType $serviceType -generatedSDKPackages $generatedSDKPackages
    }
}

function New-ChangeLogIfNotExists()
{
    param(
        [string]$projectFolder,
        [string]$version
    )

    $changeLogPath = Join-Path $projectFolder "CHANGELOG.md"
    
    if (!(Test-Path $changeLogPath)) {
        Write-Host "CHANGELOG.md does not exist at $changeLogPath. Creating a new one with version $version"
        
        try {
            # Create a new changelog entry using the helper function
            $newEntry = New-ChangeLogEntry -Version $version -Status "Unreleased" -InitialAtxHeader "#"
            
            if ($newEntry) {
                # Create the changelog content
                $changeLogContent = @()
                $changeLogContent += "# Release History"
                $changeLogContent += ""
                $changeLogContent += $newEntry.ReleaseTitle
                $changeLogContent += $newEntry.ReleaseContent
                
                # Write the changelog file
                Set-Content -Path $changeLogPath -Value $changeLogContent
                Write-Host "Successfully created CHANGELOG.md with initial entry for version $version"
            }
            else {
                Write-Warning "Failed to create changelog entry for version $version. The New-ChangeLogEntry function returned null, which may indicate an invalid version format."
            }
        }
        catch {
            Write-Warning "Failed to create CHANGELOG.md for version $version. Error: $_"
        }
    }
    else {
        Write-Host "CHANGELOG.md exists at $changeLogPath"
    }
}

# Creates scaffolding files for a new management-plane TypeSpec SDK package.
# This is a temporary bridge until the emitter itself creates all required files.
# Reads file content from eng/templates/Azure.ResourceManager.Template/ and applies
# the same placeholder substitutions that `dotnet new azuremgmt` would.
function New-MgmtPackageScaffolding()
{
    param(
        [string]$sdkProjectFolder,
        [string]$packageName,
        [string]$sdkRootPath
    )

    Write-Host "Creating management SDK scaffolding for $packageName in $sdkProjectFolder"

    # The service directory is the parent of the package folder (sdk/{service}/{package})
    $serviceDirectory = Split-Path $sdkProjectFolder -Parent

    # Derive naming components from the package name
    # e.g. Azure.ResourceManager.HorizonDb => providerShortName = HorizonDb, safeName = AzureResourceManagerHorizonDb
    $nameParts = $packageName.Split(".")
    $providerShortName = $nameParts[-1]
    $safeName = $packageName.Replace(".", "")

    # Infer the resource provider name (e.g. Microsoft.HorizonDb) from the package name
    # Azure.ResourceManager.Foo => Microsoft.Foo, Azure.ResourceManager.Compute.Bulkactions => Microsoft.Compute.Bulkactions
    if ($nameParts.Count -gt 3) {
        $providerSuffix = ($nameParts[2..($nameParts.Count - 1)] -join ".")
    } else {
        $providerSuffix = $providerShortName
    }
    $providerFullName = "Microsoft.$providerSuffix"
    # LowercaseProviderShortName in templates maps to the service directory name
    # (e.g. sdk/compute/Azure.ResourceManager.Compute.Bulkactions => "compute"),
    # not the package's last segment. Otherwise multi-segment packages would write
    # an incorrect ServiceDirectory into ci.mgmt.yml.
    $lowercaseProviderShortName = (Split-Path $serviceDirectory -Leaf).ToLower()

    # Locate the mgmt template directory
    $templateDir = Join-Path $sdkRootPath "eng" "templates" "Azure.ResourceManager.Template"
    if (!(Test-Path $templateDir)) {
        Write-Warning "Management template not found at $templateDir. Skipping scaffolding."
        return
    }

    # Helper: read a template file and apply placeholder substitutions matching dotnet new azuremgmt
    function Read-MgmtTemplate([string]$relativePath) {
        $templateFile = Join-Path $templateDir $relativePath
        if (!(Test-Path $templateFile)) {
            Write-Warning "Template file not found: $templateFile"
            return $null
        }
        $content = Get-Content -Path $templateFile -Raw
        # Apply substitutions in order: longer/more-specific tokens first to avoid
        # partial matches (e.g. ProviderShortName inside LowercaseProviderShortName)
        $content = $content.Replace("Azure.ResourceManager.Template", $packageName)
        $content = $content.Replace("AzureManagementTemplateSafeName", $safeName)
        $content = $content.Replace("LowercaseProviderShortName", $lowercaseProviderShortName)
        $content = $content.Replace("ProviderFullName", $providerFullName)
        $content = $content.Replace("ProviderShortName", $providerShortName)
        # Trim trailing whitespace to prevent Set-Content from adding extra newlines (SA1518)
        return $content.TrimEnd()
    }

    # --- ci.mgmt.yml (in service directory, not package directory) ---
    $ciMgmtPath = Join-Path $serviceDirectory "ci.mgmt.yml"
    if (!(Test-Path $ciMgmtPath)) {
        Write-Host "Creating ci.mgmt.yml at $ciMgmtPath"
        $ciContent = Read-MgmtTemplate "content/ci.mgmt.yml"
        if ($ciContent) {
            Set-Content -Path $ciMgmtPath -Value $ciContent
        }
    } else {
        Write-Host "ci.mgmt.yml already exists, updating to include $packageName"
        Update-MgmtCIYmlFile -ciFilePath $ciMgmtPath -artifact $packageName -service $lowercaseProviderShortName
    }

    # --- Directory.Build.props ---
    $dirBuildPropsPath = Join-Path $sdkProjectFolder "Directory.Build.props"
    if (!(Test-Path $dirBuildPropsPath)) {
        Write-Host "Creating Directory.Build.props"
        $propsContent = Read-MgmtTemplate "Directory.Build.props"
        if ($propsContent) {
            Set-Content -Path $dirBuildPropsPath -Value $propsContent
        }
    }

    # --- README.md ---
    $readmePath = Join-Path $sdkProjectFolder "README.md"
    if (!(Test-Path $readmePath)) {
        Write-Host "Creating README.md"
        $readmeContent = Read-MgmtTemplate "README.md"
        if ($readmeContent) {
            Set-Content -Path $readmePath -Value $readmeContent
        }
    }

    # --- CHANGELOG.md ---
    $changelogPath = Join-Path $sdkProjectFolder "CHANGELOG.md"
    if (!(Test-Path $changelogPath)) {
        # Try to read version from csproj, fall back to 1.0.0-beta.1
        $version = "1.0.0-beta.1"
        $csprojPath = Join-Path $sdkProjectFolder "src" "$packageName.csproj"
        if (Test-Path $csprojPath) {
            try {
                $csproj = New-Object xml
                $csproj.PreserveWhitespace = $true
                $csproj.Load($csprojPath)
                $versionNode = ($csproj | Select-Xml "Project/PropertyGroup/Version").Node
                if ($versionNode -and ![string]::IsNullOrWhiteSpace($versionNode.InnerText)) {
                    $version = $versionNode.InnerText
                }
            } catch {
                Write-Warning "Could not read version from csproj, using default: $version"
            }
        }
        New-ChangeLogIfNotExists -projectFolder $sdkProjectFolder -version $version
    }

    # --- src/Properties/AssemblyInfo.cs ---
    $propertiesDir = Join-Path $sdkProjectFolder "src" "Properties"
    $assemblyInfoPath = Join-Path $propertiesDir "AssemblyInfo.cs"
    if (!(Test-Path $assemblyInfoPath)) {
        Write-Host "Creating AssemblyInfo.cs"
        if (!(Test-Path $propertiesDir)) {
            New-Item -ItemType Directory -Path $propertiesDir -Force | Out-Null
        }
        $asmContent = Read-MgmtTemplate "src/Properties/AssemblyInfo.cs"
        if ($asmContent) {
            Set-Content -Path $assemblyInfoPath -Value $asmContent
        }
    }

    # --- tests/<Package>.Tests.csproj ---
    $testsDir = Join-Path $sdkProjectFolder "tests"
    $testCsprojPath = Join-Path $testsDir "$packageName.Tests.csproj"
    if (!(Test-Path $testCsprojPath)) {
        Write-Host "Creating test project"
        if (!(Test-Path $testsDir)) {
            New-Item -ItemType Directory -Path $testsDir -Force | Out-Null
        }
        $testCsprojContent = Read-MgmtTemplate "tests/Azure.ResourceManager.Template.Tests.csproj"
        if ($testCsprojContent) {
            Set-Content -Path $testCsprojPath -Value $testCsprojContent
        }
    }

    # --- tests/<ProviderShortName>ManagementTestBase.cs ---
    $testBasePath = Join-Path $testsDir "${providerShortName}ManagementTestBase.cs"
    if (!(Test-Path $testBasePath)) {
        Write-Host "Creating test base class"
        $testBaseContent = Read-MgmtTemplate "tests/ProviderShortNameManagementTestBase.cs"
        if ($testBaseContent) {
            Set-Content -Path $testBasePath -Value $testBaseContent
        }
    }

    # --- tests/<ProviderShortName>ManagementTestEnvironment.cs ---
    $testEnvPath = Join-Path $testsDir "${providerShortName}ManagementTestEnvironment.cs"
    if (!(Test-Path $testEnvPath)) {
        Write-Host "Creating test environment class"
        $testEnvContent = Read-MgmtTemplate "tests/ProviderShortNameManagementTestEnvironment.cs"
        if ($testEnvContent) {
            Set-Content -Path $testEnvPath -Value $testEnvContent
        }
    }

    # --- Fix .sln/.slnx to include test project ---
    $slnFile = Get-ChildItem -Path $sdkProjectFolder -Filter "$packageName.sln*" -File | Where-Object { $_.Extension -in '.sln', '.slnx' } | Select-Object -First 1
    if ($slnFile) {
        $slnContent = Get-Content $slnFile.FullName -Raw
        if ($slnContent -notmatch [regex]::Escape("$packageName.Tests")) {
            Write-Host "Adding test project to solution ($($slnFile.Name))"
            Push-Location $sdkProjectFolder
            try {
                dotnet sln $slnFile.Name add "tests/$packageName.Tests.csproj" 2>&1 | Out-Null
                if (!$?) {
                    Write-Warning "Failed to add test project to solution via dotnet sln. The test project may need to be added manually."
                }
            } finally {
                Pop-Location
            }
        }
    }

    Write-Host "Management SDK scaffolding complete for $packageName"
}

function Get-SDKValidationBuildArguments()
{
    param(
        [string]$sdkRootPath,
        [string]$service,
        [string]$packageName
    )

    return @(
        "build",
        "/p:Scope=$service",
        "/p:Project=$packageName",
        "/p:RunApiCompat=false",
        "/p:IncludeSamples=false",
        "/p:IncludePerf=false",
        "/p:IncludeStress=false",
        (Join-Path $sdkRootPath "eng" "service.proj")
    )
}

function Get-SDKPackageResult()
{
    param(
        [bool]$isGenerateSuccess,
        [bool]$hasValidationWarning
    )

    if (!$isGenerateSuccess) {
        return "failed"
    }
    if ($hasValidationWarning) {
        return "warning"
    }
    return "succeeded"
}

function GeneratePackage()
{
    param(
        [string]$projectFolder,
        [string]$sdkRootPath,
        [string]$path,
        [string]$downloadUrlPrefix="",
        [string]$serviceType="data-plane",
        [switch]$skipGenerate,
        [object]$generatedSDKPackages,
        [string]$specRepoRoot=""
    )

    $packageName = Split-Path $projectFolder -Leaf
    $projectFolder = $projectFolder -replace "\\", "/"
    $projectFolder -match "sdk/(?<service>.*)/"
    $service = $matches["service"]
    Write-Host "Generating code for " $packageName
    $artifacts = @()
    $apiViewArtifact = ""
    $hasBreakingChange = $false
    $breakingChangeItems = @()
    $content = ""
    $isGenerateSuccess = $true
    $hasValidationWarning = $false
    $version = ""

    # Generate Code
    $srcPath = Join-Path $projectFolder 'src'
    if (!$skipGenerate) {
        # verify the existence of tsp-location.yaml and autorest.md
        Write-Host "Start to generate sdk $projectFolder"
        if($specRepoRoot -eq "") {
            dotnet build /t:GenerateCode $srcPath
        } else {
            dotnet build /t:GenerateCode $srcPath /p:SpecRepoRoot=$specRepoRoot
        }
        if ( !$?) {
            Write-Host "[ERROR] Failed to generate sdk for package:$packageName. Exit code: $?. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
            $isGenerateSuccess = $false
        }
    }

    if ($isGenerateSuccess) {
        # Get the version from csproj before building
        $projectFile = Join-Path $srcPath "$packageName.csproj"
        $csproj = new-object xml
        $csproj.PreserveWhitespace = $true
        $csproj.Load($projectFile)
        $versionNode = ($csproj | Select-Xml "Project/PropertyGroup/Version").Node
        if ($versionNode) {
            $version = $versionNode.InnerText
        }
        
        # Create CHANGELOG.md if it doesn't exist
        if (![string]::IsNullOrWhiteSpace($version)) {
            New-ChangeLogIfNotExists -projectFolder $projectFolder -version $version
        }
        
        # Build project when successfully generated the code
        Write-Host "Start to build sdk project: $srcPath"
        dotnet build $srcPath /p:RunApiCompat=$false
        if ( !$?) {
            Write-Host "[WARNING] Failed to build the sdk project: $packageName for service: $service. Exit code: $?. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
            $hasValidationWarning = $true
        } else {
            Write-Host "Start to build sdk validation target: $projectFolder"
            $validationBuildArguments = Get-SDKValidationBuildArguments -sdkRootPath $sdkRootPath -service $service -packageName $packageName
            dotnet @validationBuildArguments
            if ( !$? ) {
                Write-Host "[WARNING] Failed to build sdk validation target: $packageName. Exit code: $LASTEXITCODE. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                $hasValidationWarning = $true
            }
            # pack
            Write-Host "Start to pack sdk"
            dotnet pack $srcPath /p:RunApiCompat=$false
            if ( !$? ) {
                Write-Host "[WARNING] Failed to pack the sdk package: $packageName for service: $service. Exit code: $?. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                $hasValidationWarning = $true
            } else {
                # artifacts
                Push-Location $sdkRootPath
                # check the artifact in Debug folder
                $artifactsPath = (Join-Path "artifacts" "packages" "Debug" $packageName)
                if (Test-Path $artifactsPath) {
                    $artifacts += Get-ChildItem $artifactsPath -Filter *.nupkg -exclude *.symbols.nupkg -Recurse | Select-Object -ExpandProperty FullName | Resolve-Path -Relative
                }
                if ($artifacts.count -eq 0) {
                    # check the artifact in Release folder
                    $artifactsPath = (Join-Path "artifacts" "packages" "Release" $packageName)
                    if (-not (Test-Path $artifactsPath)) {
                        Write-Host "[ERROR] Artifact folder not found for $artifactsPath. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                    }
                    else {
                        $artifacts += Get-ChildItem $artifactsPath -Filter *.nupkg -exclude *.symbols.nupkg -Recurse | Select-Object -ExpandProperty FullName | Resolve-Path -Relative
                    }
                }
                $apiViewArtifact = ""
                if ( $artifacts.count -eq 0) {
                    Write-Host "[ERROR] Failed to generate sdk artifact. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                } else {
                    $apiViewArtifact = $artifacts[0]
                }
                Pop-Location
                $full = $null
                if ($artifacts.count -gt 0) {
                    $fileName = Split-Path $artifacts[0] -Leaf
                    $full = "Download the $packageName package from [here]($downloadUrlPrefix/$fileName)"
                }
                $installInstructions = [PSCustomObject]@{
                    full = $full
                    lite = $full
                }
            }
            # Generate APIs
            Write-Host "Start to export api for $service"
            & $sdkRootPath/eng/scripts/Export-API.ps1 $service
            if ( !$? ) {
                Write-Host "[WARNING] Failed to export api for sdk. exit code: $?. Please review the detail errors for potential fixes. If the issue persists, contact the DotNet language support channel at $DotNetSupportChannelLink and include this spec pull request."
                $hasValidationWarning = $true
            }
            # breaking change validation
            Write-Host "Start to validate breaking change. srcPath:$srcPath"
            $logFilePath = Join-Path "$srcPath" 'log.txt'
            if (!(Test-Path $logFilePath)) {
                New-Item $logFilePath
            }
            dotnet build "$srcPath" /t:RunApiCompat /p:TargetFramework=netstandard2.0 /flp:v=m`;LogFile=$logFilePath
            if (!$LASTEXITCODE) {
                $hasBreakingChange = $false
            }
            else {
                Write-Host "Breaking changes detected in the build log."
                $logFile = Get-Content -Path $logFilePath | select-object -SkipLast 1
                $regex = "error( ?):( ?)(?<breakingChange>.*) .*\["
                foreach ($line in $logFile) {
                    if ($line -match $regex) {
                        $breakingChangeItems += $matches["breakingChange"]
                    }
                }
                $breakingChanges = $breakingChangeItems -join ",`n"
                $content = "Breaking Changes: $breakingChanges"
                $hasBreakingChange = $true
            }

            if (Test-Path $logFilePath) {
                Remove-Item $logFilePath
            }
        }
    }

    $changelog = [PSCustomObject]@{
        content           = $content
        hasBreakingChange = $hasBreakingChange
        breakingChangeItems = $breakingChangeItems
    }

    $ciFilePath = "sdk/$service/ci.yml"
    if ( $serviceType -eq "resource-manager" ) {
        $ciFilePath = "sdk/$service/ci.mgmt.yml"
    }

    $result = Get-SDKPackageResult -isGenerateSuccess $isGenerateSuccess -hasValidationWarning $hasValidationWarning

    $packageDetails = @{
        version=$version;
        packageName="$packageName";
        result=$result;
        path=@("$path", "$ciFilePath");
        packageFolder="$projectFolder";
        artifacts=$artifacts;
        apiViewArtifact=$apiViewArtifact;
        language=".Net";
        changelog=$changelog;
    }

    if ($null -ne $installInstructions) {
        $packageDetails['installInstructions'] = $installInstructions
    }
    $generatedSDKPackages.Add($packageDetails)
}
function UpdateExistingSDKByInputFiles()
{
    param(
        [string[]]$inputFilePaths,
        [string]$sdkRootPath,
        [string]$headSha = "",
        [string]$repoHttpsUrl,
        [string]$downloadUrlPrefix="",
        [object]$generatedSDKPackages
    )

    $autorestFilesPath = Get-ChildItem -Path "$sdkRootPath/sdk"  -Filter autorest.md -Recurse | Resolve-Path -Relative
    Write-Host "Updating autorest.md files for all the changed swaggers."

    $sdksInfo = @{}
    $regexToFindSha = "https:\/\/[^`"]*[\/][0-9a-f]{4,40}[\/]"
    foreach ($path in $autorestFilesPath) {
        $fileContent = Get-Content $path
        foreach ($inputFilePath in $inputFilePaths) {
            $escapedInputFilePath = [System.Text.RegularExpressions.Regex]::Escape($inputFilePath)
            $regexForMatchingShaAndPath = $regexToFindSha + $escapedInputFilePath

            foreach ($line in $fileContent) {
                if ($line -match $regexForMatchingShaAndPath) {
                    $fileContent -replace $regexToFindSha, "$repoHttpsUrl/blob/$headSha/" | Set-Content -Path $path

                    $sdkpath = (get-item $path).Directory.Parent.FullName | Resolve-Path -Relative
                    if (!$sdksInfo.ContainsKey($sdkpath)) {
                        $sdksInfo.Add($sdkpath, $inputFilePath)
                    }
                    break
                }
            }
        }
    }

    # generate SDK
    foreach ($sdkPath in $sdksInfo.Keys) {
        $path = , $sdkPath
        $inputFile = $sdksInfo["$sdkPath"]
        $inputFile -match "specification/(?<service>.*)/(?<serviceType>.*)"
        $serviceType = $matches["serviceType"]
        $projectFolder = Join-Path $sdkRootPath $sdkPath
        $projectFolder = Resolve-Path -Path $projectFolder
        GeneratePackage -projectFolder $projectFolder -sdkRootPath $sdkRootPath -path $path -downloadUrlPrefix "$downloadUrlPrefix" -serviceType $serviceType -generatedSDKPackages $generatedSDKPackages
    }

}

function Get-TypeSpecEmitterPackageJsonPath {
    param(
        [string]$typespecEmitter,
        [string]$sdkRepoRoot
    )

    if ([string]::IsNullOrWhiteSpace($typespecEmitter)) {
        return
    }

    Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module
    $configPath = Join-Path $sdkRepoRoot "eng" "tsp-client-config.yaml"
    $config = ConvertFrom-Yaml (Get-Content $configPath -Raw -ErrorAction Stop)
    $emitter = $config["supportedEmitters"] | Where-Object { $_["name"] -ceq $typespecEmitter } | Select-Object -First 1
    if (-not $emitter -or [string]::IsNullOrWhiteSpace($emitter["path"])) {
        throw "[ERROR] TypeSpec emitter '$typespecEmitter' is not supported. Configure it in '$configPath' with an emitter package JSON path."
    }

    $packageJsonPath = Join-Path $sdkRepoRoot $emitter["path"]
    if (-not (Test-Path $packageJsonPath -PathType Leaf)) {
        throw "[ERROR] Emitter package JSON for '$typespecEmitter' was not found at '$packageJsonPath'."
    }
    return $packageJsonPath
}

function GetSDKProjectFolder()
{
    param(
        [string]$typespecConfigurationFile,
        [string]$sdkRepoRoot,
        [string]$typespecEmitter
    )
    $tspConfigYaml = Get-Content -Path $typespecConfigurationFile -Raw

    Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module
    $yml = ConvertFrom-YAML $tspConfigYaml
    $service = $null
    $namespace = $null
    $packageDir = $null
    $packageName = $null
    $emitterOutputDir = $null

    if ($yml) {
        if ($yml["parameters"] -and $yml["parameters"]["service-dir"]) {
            $service = $yml["parameters"]["service-dir"]["default"]
        }

        $csharpOptionKeys = @(
            "@azure-tools/typespec-csharp",
            "@azure-typespec/http-client-csharp",
            "@azure-typespec/http-client-csharp-mgmt",
            "@typespec/http-client-csharp"
        )
        if (-not [string]::IsNullOrWhiteSpace($typespecEmitter)) {
            $csharpOptionKeys = @($typespecEmitter)
            if (-not $yml["options"] -or -not $yml["options"][$typespecEmitter]) {
                throw "[ERROR] Options for TypeSpec emitter '$typespecEmitter' were not found in '$typespecConfigurationFile'."
            }
        }

        $csharpOpts = $null
        if ($yml["options"]) {
            foreach ($key in $csharpOptionKeys) {
                if ($yml["options"]["$key"]) {
                    $csharpOpts = $yml["options"]["$key"]
                    break
                }
            }
        }

        if ($csharpOpts) {
            if ($csharpOpts["namespace"]) {
                $namespace = $csharpOpts["namespace"]
            }

            # TODO: This is should be removed once all package-dir usages are removed in spec repo
            if ($csharpOpts["package-dir"]) {
                $packageDir = $csharpOpts["package-dir"]
            }

            if ($csharpOpts["package-name"]) {
                $packageName = $csharpOpts["package-name"]
            }

            if ($csharpOpts["service-dir"]) {
                $service = $csharpOpts["service-dir"]
            }

            if ($csharpOpts["emitter-output-dir"]) {
                $emitterOutputDir = $csharpOpts["emitter-output-dir"]
            }

            # Interpolate {variable} references across emitter option values to mirror TypeSpec's
            # variable substitution behavior (e.g. namespace: "{package-name}" or package-name: "{namespace}").
            # Excludes deprecated package-dir.
            $optionVars = @{}
            if (-not [string]::IsNullOrWhiteSpace($packageName)) { $optionVars["package-name"] = $packageName }
            if (-not [string]::IsNullOrWhiteSpace($service)) { $optionVars["service-dir"] = $service }
            if (-not [string]::IsNullOrWhiteSpace($namespace)) { $optionVars["namespace"] = $namespace }
            foreach ($key in @($optionVars.Keys)) {
                $value = $optionVars[$key]
                if ([string]::IsNullOrWhiteSpace($value) -or $value -notmatch '\{.+\}') { continue }
                $newValue = $value
                foreach ($otherKey in @($optionVars.Keys)) {
                    if ($otherKey -ne $key -and -not [string]::IsNullOrWhiteSpace($optionVars[$otherKey])) {
                        $newValue = $newValue.Replace("{$otherKey}", $optionVars[$otherKey])
                    }
                }
                if ($newValue -ne $value) {
                    $optionVars[$key] = $newValue
                }
            }
            if ($optionVars.ContainsKey("namespace")) { $namespace = $optionVars["namespace"] }
            if ($optionVars.ContainsKey("package-name")) { $packageName = $optionVars["package-name"] }
            if ($optionVars.ContainsKey("service-dir")) { $service = $optionVars["service-dir"] }
        }
    }

    if (-not [string]::IsNullOrWhiteSpace($emitterOutputDir)) {
        $relativePath = $emitterOutputDir
        $prefix = "{output-dir}/"
        if ($relativePath.StartsWith($prefix)) {
            $relativePath = $relativePath.Substring($prefix.Length)
        }

        $resolvedSegments = @()
        $segments = $relativePath -split "/"
        foreach ($segment in $segments) {
            switch ($segment) {
                "{service-dir}" {
                    if ([string]::IsNullOrWhiteSpace($service)) {
                        throw "[ERROR] 'service-dir' must be provided when '{service-dir}' is used in 'emitter-output-dir'."
                    }
                    $normalizedService = ($service -replace "\\", "/") -split "/"
                    $resolvedSegments += ($normalizedService | Where-Object { $_ })
                    continue
                }
                "{namespace}" {
                    if ([string]::IsNullOrWhiteSpace($namespace)) {
                        throw "[ERROR] 'namespace' must be provided when '{namespace}' is used in 'emitter-output-dir'."
                    }
                    $normalizedNamespace = ($namespace -replace "\\", "/") -split "/"
                    $resolvedSegments += ($normalizedNamespace | Where-Object { $_ })
                    continue
                }
                "{package-name}" {
                    if ([string]::IsNullOrWhiteSpace($packageName)) {
                        throw "[ERROR] 'package-name' must be provided when '{package-name}' is used in 'emitter-output-dir'."
                    }
                    $normalizedPackageName = ($packageName -replace "\\", "/") -split "/"
                    $resolvedSegments += ($normalizedPackageName | Where-Object { $_ })
                    continue
                }
                default {
                    if (![string]::IsNullOrWhiteSpace($segment)) {
                        $resolvedSegments += $segment
                    }
                }
            }
        }

        if ($resolvedSegments.Count -eq 0) {
            throw "[ERROR] Unable to resolve SDK project path from 'emitter-output-dir'."
        }

        $projectFolder = $sdkRepoRoot
        foreach ($resolvedSegment in $resolvedSegments) {
            $projectFolder = Join-Path $projectFolder $resolvedSegment
        }

        return $projectFolder
    }

    if ([string]::IsNullOrWhiteSpace($packageDir)) {
        if (![string]::IsNullOrWhiteSpace($packageName)) {
            Write-Host "Package directory is reset by package name: $packageName"
            $packageDir = $packageName
        } else {
            Write-Host "Package directory is reset by namespace: $namespace"
            $packageDir = $namespace
        }
    }

    if ([string]::IsNullOrWhiteSpace($service) -or [string]::IsNullOrWhiteSpace($namespace)) {
        throw "[ERROR] 'service-dir' or 'namespace'/'package-dir' not provided. Please configure these settings in the 'tspconfig.yaml' file."
    }

    return (Join-Path $sdkRepoRoot $service $packageDir)
}
