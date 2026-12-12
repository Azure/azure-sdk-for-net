$repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..')

function Invoke($command, $executePath=$repoRoot)
{
    Write-Host "> $command"
    Push-Location $executePath
    try {
        if ($IsLinux -or $IsMacOs)
        {
            sh -c "$command 2>&1"
        }
        else
        {
            cmd /c "$command 2>&1"
        }
    }
    finally {
        Pop-Location
    }
    if($LastExitCode -ne 0) {
        Write-Error "Command failed to execute: $command"
    }
}

function Get-TspCommand {
    param (
        [string]$specFile,
        [string]$generationDir,
        [bool]$generateStub = $false,
        [string]$apiVersion = $null,
        [string]$libraryNameOverride = $null
    )
    $command = "npx tsp compile $specFile"
    $command += " --trace @azure-typespec/http-client-csharp"
    $command += " --emit $repoRoot/.."
    $configFile = Join-Path $generationDir "tspconfig.yaml"
    if ((Test-Path $configFile) -and (Split-Path $specFile) -ne $generationDir) {
        $command += " --config=$configFile"
    }
    $clientFile = Join-Path $generationDir "client.tsp"
    if (Test-Path $clientFile) {
        $command += " --import $clientFile"
    }
    $command += " --option @azure-typespec/http-client-csharp.emitter-output-dir=$generationDir"
    $command += " --option @azure-typespec/http-client-csharp.save-inputs=true"
    if ($generateStub) {
        $command += " --option @azure-typespec/http-client-csharp.generator-name=AzureStubGenerator"
    }

    if ($apiVersion) {
        $command += " --option @azure-typespec/http-client-csharp.api-version=$apiVersion"
    }

    if ($libraryNameOverride) {
        $command += " --option @azure-typespec/http-client-csharp.package-name=$libraryNameOverride"
    }

    $command += " --option @azure-typespec/http-client-csharp.new-project=true"

    return $command
}

function Get-Mgmt-TspCommand {
    param (
        [string]$specFile,
        [string]$generationDir,
        [bool]$generateStub = $false,
        [string]$apiVersion = $null,
        [bool]$forceNewProject = $false
    )
    $command = "npx tsp compile $specFile"
    $command += " --trace @azure-typespec/http-client-csharp-mgmt"
    $command += " --emit $repoRoot/../../http-client-csharp-mgmt"

    $configFile = Join-Path $generationDir "tspconfig.yaml"
    if (Test-Path $configFile) {
        $command += " --config=$configFile"
    }
    $command += " --option @azure-typespec/http-client-csharp-mgmt.emitter-output-dir=$generationDir"
    $command += " --option @azure-typespec/http-client-csharp-mgmt.save-inputs=true"
    if ($generateStub) {
        $command += " --option @azure-typespec/http-client-csharp-mgmt.plugin-name=AzureStubPlugin"
    }

    if ($apiVersion) {
        $command += " --option @azure-typespec/http-client-csharp-mgmt.api-version=$apiVersion"
    }

    if ($forceNewProject) {
        $command += " --option @azure-typespec/http-client-csharp-mgmt.new-project=true"
    }

    return $command
}

function Refresh-Build {
    Write-Host "Building emitter and generator" -ForegroundColor Cyan
    Invoke "npm run build:emitter"
    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    # we don't want to build the entire solution because the test projects might not build until after regeneration
    Invoke "dotnet build $repoRoot/../generator/Azure.Generator/src"
    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    Invoke "dotnet build $repoRoot/../generator/Azure.Generator.StubLibrary/src"
    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

function Refresh-Mgmt-Build {
    Write-Host "Building emitter and generator" -ForegroundColor Cyan
    Invoke "npm run build:emitter" "$repoRoot/../../http-client-csharp-mgmt"
    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }

    # we don't want to build the entire solution because the test projects might not build until after regeneration
    Invoke "dotnet build $repoRoot/../../http-client-csharp-mgmt/generator/Azure.Generator.Management/src"
    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

function Compare-Paths {
    param (
        [string]$path1,
        [string]$path2
    )

    # Normalize the directory separators
    $normalizedPath1 = $path1 -replace '/', '\'
    $normalizedPath2 = $path2 -replace '/', '\'

    # Strip off http from the beginning of path2 if it exists
    if ($normalizedPath2.StartsWith("http\")) {
        $normalizedPath2 = $normalizedPath2.Substring(5)
    }

    # Compare the normalized paths
    return $normalizedPath1.Contains($normalizedPath2)
}

function Get-SrvDrivenCommands {
    param (
      [string]$specFilePath,
      [string]$outputDir,
      [bool]$generateStub = $false,
      [bool]$createOutputDirIfNotExist = $true
    )

    $v1Dir = $(Join-Path $outputDir "v1")
    if ($createOutputDirIfNotExist -and -not (Test-Path $v1Dir)) {
        New-Item -ItemType Directory -Path $v1Dir | Out-Null
    }

    $v2Dir = $(Join-Path $outputDir "v2")
    if ($createOutputDirIfNotExist -and -not (Test-Path $v2Dir)) {
        New-Item -ItemType Directory -Path $v2Dir | Out-Null
    }

    ## get the last two directories of the output directory and add V1/V2 to disambiguate the namespaces
    $namespaceRoot = $(($outputDir.Split([System.IO.Path]::DirectorySeparatorChar)[-2..-1] | `
        ForEach-Object { $_.Substring(0,1).ToUpper() + $_.Substring(1) }) -replace '-(\p{L})', { $_.Groups[1].Value.ToUpper() } -replace '\W', '' -join ".")
    $v1SpecFilePath = $(Join-Path $specFilePath "old.tsp")
    $v2SpecFilePath = $(Join-Path $specFilePath "main.tsp")

    return @(
        (Get-TspCommand $v1SpecFilePath $v1Dir -generateStub $generateStub)
        (Get-TspCommand $v2SpecFilePath $v2Dir -generateStub $generateStub)
    )
}

function Generate-Srv-Driven {
    param (
      [string]$specFilePath,
      [string]$outputDir,
      [bool]$generateStub = $false,
      [bool]$createOutputDirIfNotExist = $true
    )

    foreach ($command in Get-SrvDrivenCommands $specFilePath $outputDir -generateStub $generateStub -createOutputDirIfNotExist $createOutputDirIfNotExist) {
        Invoke $command
    }

    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

function Get-VersioningCommands {
    param (
      [string]$specFilePath,
      [string]$outputDir,
      [bool]$generateStub = $false,
      [bool]$createOutputDirIfNotExist = $true
    )

    $v1Dir = $(Join-Path $outputDir "v1")
    if ($createOutputDirIfNotExist -and -not (Test-Path $v1Dir)) {
        New-Item -ItemType Directory -Path $v1Dir | Out-Null
    }

    $v2Dir = $(Join-Path $outputDir "v2")
    if ($createOutputDirIfNotExist -and -not (Test-Path $v2Dir)) {
        New-Item -ItemType Directory -Path $v2Dir | Out-Null
    }
    $outputFolders = $outputDir.Split([System.IO.Path]::DirectorySeparatorChar)
    ## get the last two directories of the output directory and add V1/V2 to disambiguate the namespaces
    $namespaceRoot = $(($outputFolders[-2..-1] | `
                           ForEach-Object { $_.Substring(0,1).ToUpper() + $_.Substring(1) }) -join ".")
    $v1LibraryNameOverride = $namespaceRoot + ".V1"
    $v2LibraryNameOverride = $namespaceRoot + ".V2"

    $commands = @(
        (Get-TspCommand $specFilePath $v1Dir -generateStub $generateStub -apiVersion "v1" -libraryNameOverride $v1LibraryNameOverride)
        (Get-TspCommand $specFilePath $v2Dir -generateStub $generateStub -apiVersion "v2" -libraryNameOverride $v2LibraryNameOverride)
    )

    if ($outputFolders.Contains("removed")) {
        $v2PreviewDir = $(Join-Path $outputDir "v2Preview")
        if ($createOutputDirIfNotExist -and -not (Test-Path $v2PreviewDir)) {
            New-Item -ItemType Directory -Path $v2PreviewDir | Out-Null
        }
        $v2PreviewLibraryNameOverride = $namespaceRoot + ".V2Preview"
        $commands += Get-TspCommand $specFilePath $v2PreviewDir -generateStub $generateStub -apiVersion "v2preview" -libraryNameOverride $v2PreviewLibraryNameOverride
    }

    return $commands
}

function Generate-Versioning {
    param (
      [string]$specFilePath,
      [string]$outputDir,
      [bool]$generateStub = $false,
      [bool]$createOutputDirIfNotExist = $true
    )

    foreach ($command in Get-VersioningCommands $specFilePath $outputDir -generateStub $generateStub -createOutputDirIfNotExist $createOutputDirIfNotExist) {
        Invoke $command
    }

    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

function Get-SpecGenerationCommands {
    param (
      [string]$specFile,
      [string]$subPath,
      [string]$outputDir,
      [bool]$generateStub = $false,
      [bool]$createOutputDirIfNotExist = $true
    )

    $folders = $subPath.Split([System.IO.Path]::DirectorySeparatorChar)

    if ($folders.Contains("versioning")) {
        return Get-VersioningCommands (Split-Path $specFile) $outputDir -generateStub $generateStub -createOutputDirIfNotExist $createOutputDirIfNotExist
    }

    # srv-driven contains two separate specs, for two separate clients. We need to generate both.
    if ($folders.Contains("srv-driven")) {
        return Get-SrvDrivenCommands (Split-Path $specFile) $outputDir -generateStub $generateStub -createOutputDirIfNotExist $createOutputDirIfNotExist
    }

    return @(Get-TspCommand $specFile $outputDir $generateStub)
}

# Runs generation jobs concurrently. Each job is a hashtable with a Name, an OutputDir and an ordered list of Commands;
# commands within a job run sequentially, jobs run in parallel. Output is only printed for failed jobs.
function Invoke-ParallelGeneration {
    param (
      [Parameter(Mandatory = $true)]
      [object[]]$Jobs,
      [int]$ThrottleLimit = 0
    )

    if ($ThrottleLimit -le 0) {
        $ThrottleLimit = $env:CSHARP_GENERATION_PARALLELISM ? [int]$env:CSHARP_GENERATION_PARALLELISM : [Environment]::ProcessorCount
    }
    $ThrottleLimit = [Math]::Max(1, $ThrottleLimit)

    # Generation deletes every project file under its output directory, so a job whose output directory is
    # nested inside another job's output directory is merged into that job and runs after it.
    $mergedJobs = [System.Collections.Generic.List[hashtable]]::new()
    foreach ($job in $Jobs | Sort-Object { $_.OutputDir ? ([System.IO.Path]::GetFullPath($_.OutputDir)).Length : 0 }) {
        $root = $job.OutputDir ? [System.IO.Path]::GetFullPath($job.OutputDir).TrimEnd('\', '/') + [System.IO.Path]::DirectorySeparatorChar : $null
        $parent = $root ? ($mergedJobs | Where-Object { $_.Root -and $root.StartsWith($_.Root, [System.StringComparison]::OrdinalIgnoreCase) } | Select-Object -First 1) : $null
        if ($parent) {
            $parent.Name = "$($parent.Name), $($job.Name)"
            $parent.Commands = @($parent.Commands) + @($job.Commands)
        }
        else {
            $mergedJobs.Add(@{ Name = $job.Name; Root = $root; Commands = @($job.Commands) })
        }
    }
    $Jobs = $mergedJobs.ToArray()

    Write-Host "Running $($Jobs.Count) generation job(s) with parallelism $ThrottleLimit" -ForegroundColor Cyan
    $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
    $workingDirectory = $repoRoot
    $useShell = $IsLinux -or $IsMacOS

    $results = $Jobs | ForEach-Object -ThrottleLimit $ThrottleLimit -Parallel {
        $job = $_
        $jobStopwatch = [System.Diagnostics.Stopwatch]::StartNew()
        $output = [System.Text.StringBuilder]::new()
        $exitCode = 0

        Set-Location $using:workingDirectory
        foreach ($command in $job.Commands) {
            [void]$output.AppendLine("> $command")
            $lines = if ($using:useShell) { sh -c "$command 2>&1" } else { cmd /c "$command 2>&1" }
            foreach ($line in $lines) {
                [void]$output.AppendLine("$line")
            }
            if ($LASTEXITCODE -ne 0) {
                $exitCode = $LASTEXITCODE
                break
            }
        }

        @{
            Name     = $job.Name
            ExitCode = $exitCode
            Output   = $output.ToString()
            Elapsed  = $jobStopwatch.Elapsed
        }
    }

    $failed = @()
    foreach ($result in $results | Sort-Object { $_.Name }) {
        if ($result.ExitCode -ne 0) {
            Write-Host "Failed to generate $($result.Name) (exit code $($result.ExitCode))" -ForegroundColor Red
            Write-Host $result.Output
            $failed += $result
        }
        else {
            Write-Host "Generated $($result.Name) in $($result.Elapsed.ToString('mm\:ss\.ff'))"
        }
    }

    Write-Host "Generation completed in $($stopwatch.Elapsed.ToString('hh\:mm\:ss\.ff'))" -ForegroundColor Cyan

    if ($failed.Count -gt 0) {
        $global:LASTEXITCODE = 1
        throw "Generation failed for: $(($failed | ForEach-Object { $_.Name }) -join ', ')"
    }

    $global:LASTEXITCODE = 0
}


Export-ModuleMember -Function "Invoke"
Export-ModuleMember -Function "Get-TspCommand"
Export-ModuleMember -Function "Get-Mgmt-TspCommand"
Export-ModuleMember -Function "Refresh-Build"
Export-ModuleMember -Function "Refresh-Mgmt-Build"
Export-ModuleMember -Function "Compare-Paths"
Export-ModuleMember -Function "Generate-Srv-Driven"
Export-ModuleMember -Function "Generate-Versioning"
Export-ModuleMember -Function "Get-SrvDrivenCommands"
Export-ModuleMember -Function "Get-VersioningCommands"
Export-ModuleMember -Function "Get-SpecGenerationCommands"
Export-ModuleMember -Function "Invoke-ParallelGeneration"
