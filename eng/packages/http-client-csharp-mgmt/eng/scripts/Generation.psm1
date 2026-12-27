$repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..')

function Invoke($command, $executePath=$repoRoot)
{
    Write-Host "> $command"
    Push-Location $executePath
    if ($IsLinux -or $IsMacOs)
    {
        sh -c "$command 2>&1"
    }
    else
    {
        cmd /c "$command 2>&1"
    }
    Pop-Location

    if($LastExitCode -ne 0)
    {
        Write-Error "Command failed to execute: $command"
    }
}

function Get-Mgmt-TspCommand {
    param (
        [string]$specFile,
        [string]$generationDir,
        [bool]$generateStub = $false,
        [string]$apiVersion = $null,
        [bool]$debug = $false
    )
    $command = "npx tsp compile $specFile"
    $command += " --trace @azure-typespec/http-client-csharp-mgmt"
    $command += " --emit $repoRoot/.."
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

    $command += " --option @azure-typespec/http-client-csharp-mgmt.new-project=true"

    if ($debug) {
        $command += " --option @azure-typespec/http-client-csharp-mgmt.debug=true"
    }

    return $command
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

function Generate-Srv-Driven {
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

    Invoke (Get-TspCommand $v1SpecFilePath $v1Dir -generateStub $generateStub)
    Invoke (Get-TspCommand $v2SpecFilePath $v2Dir -generateStub $generateStub)

    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

function Generate-Versioning {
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

    Invoke (Get-TspCommand $specFilePath $v1Dir -generateStub $generateStub -apiVersion "v1")
    Invoke (Get-TspCommand $specFilePath $v2Dir -generateStub $generateStub -apiVersion "v2")

    if ($outputFolders.Contains("removed")) {
        $v2PreviewDir = $(Join-Path $outputDir "v2Preview")
        if ($createOutputDirIfNotExist -and -not (Test-Path $v2PreviewDir)) {
            New-Item -ItemType Directory -Path $v2PreviewDir | Out-Null
        }
        Invoke (Get-TspCommand $specFilePath $v2PreviewDir -generateStub $generateStub -apiVersion "v2preview")
    }

    # exit if the generation failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}


# Debugger attachment must happen one process at a time, with output streamed immediately.
function Invoke-DebugGeneration {
    [CmdletBinding()]
    param ([Parameter(Mandatory = $true)][object[]]$Jobs)

    foreach ($job in $Jobs) {
        foreach ($command in $job.Commands) {
            Invoke $command
            if ($LASTEXITCODE -ne 0) {
                throw "Generation failed for: $($job.Name)"
            }
        }
    }
}

# Runs generation jobs concurrently. Each job is a hashtable with a Name, an OutputDir and an ordered list of Commands;
# commands within a job run sequentially, jobs run in parallel. Output is grouped by job.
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

    $results = @($Jobs | ForEach-Object -ThrottleLimit $ThrottleLimit -Parallel {
        $job = $_
        $jobStopwatch = [System.Diagnostics.Stopwatch]::StartNew()
        $output = [System.Collections.Generic.List[string]]::new()
        $executedCommands = [System.Collections.Generic.List[string]]::new()
        $exitCode = 0

        try {
            $ErrorActionPreference = 'Stop'
            Set-Location $using:workingDirectory
            foreach ($command in $job.Commands) {
                $executedCommands.Add($command)
                $lines = if ($using:useShell) { sh -c "$command 2>&1" } else { cmd /c "$command 2>&1" }
                foreach ($line in $lines) {
                    $output.Add("$line")
                }
                if ($LASTEXITCODE -ne 0) {
                    $exitCode = $LASTEXITCODE
                    break
                }
            }
        }
        catch {
            $output.Add($_.ToString())
            $exitCode = 1
        }

        @{
            Name     = $job.Name
            ExitCode = $exitCode
            Commands = $executedCommands.ToArray()
            Output   = $output.ToArray()
            Elapsed  = $jobStopwatch.Elapsed
        }
    })

    $failed = @()
    if ($results.Count -ne $Jobs.Count) {
        $failed += @{ Name = 'missing worker result' }
    }
    foreach ($result in $results | Sort-Object { $_.Name }) {
        foreach ($command in $result.Commands) {
            Write-Host "> $command"
        }
        Write-Output $result.Output
        if ($result.ExitCode -ne 0) {
            Write-Host "Failed to generate $($result.Name) (exit code $($result.ExitCode))" -ForegroundColor Red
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
Export-ModuleMember -Function "Get-Mgmt-TspCommand"
Export-ModuleMember -Function "Refresh-Mgmt-Build"
Export-ModuleMember -Function "Compare-Paths"
Export-ModuleMember -Function "Generate-Srv-Driven"
Export-ModuleMember -Function "Generate-Versioning"
Export-ModuleMember -Function "Invoke-ParallelGeneration"
Export-ModuleMember -Function "Invoke-DebugGeneration"
