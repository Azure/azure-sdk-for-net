#Requires -Version 7.0

param(
    # Skip rebuilding the emitter and generator, e.g. when the caller has already built them.
    [switch] $SkipBuild,
    # Maximum number of concurrent generation jobs; 0 uses the default of Invoke-ParallelGeneration.
    [int] $GenerationParallelism = 0
)

Import-Module "$PSScriptRoot\Generation.psm1" -DisableNameChecking -Force;
Import-Module "$PSScriptRoot\Spector-Helper.psm1" -DisableNameChecking -Force;

$packageRoot = Resolve-Path (Join-Path $PSScriptRoot '..' '..')

if (-not $SkipBuild) {
    Refresh-Build
}

$spectorRoot = Join-Path $packageRoot 'generator' 'TestProjects' 'Spector'
$spectorCsproj = Join-Path $packageRoot 'generator' 'TestProjects' 'Spector.Tests' 'TestProjects.Spector.Tests.csproj'

$coverageDir = Join-Path $packageRoot 'generator' 'artifacts' 'coverage'

if (-not (Test-Path $coverageDir)) {
    New-Item -ItemType Directory -Path $coverageDir | Out-Null
}

$specs = Get-Sorted-Specs

# generate all
$generationJobs = @()
foreach ($specFile in $specs) {
    $subPath = Get-SubPath $specFile
    $outputDir = Join-Path $spectorRoot $subPath

    $generationJobs += @{
        Name = $subPath
        OutputDir = $outputDir
        Commands = @(Get-SpecGenerationCommands $specFile $subPath $outputDir -createOutputDirIfNotExist $false)
    }
}

Invoke-ParallelGeneration $generationJobs -ThrottleLimit $GenerationParallelism

# test all
Write-Host "Generating Spector coverage" -ForegroundColor Cyan
$command  = "dotnet test $spectorCsproj"
Invoke $command
# exit if the testing failed
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

# restore all
foreach ($specFile in $specs) {
    $subPath = Get-SubPath $specFile

    Write-Host "Restoring $subPath" -ForegroundColor Cyan

    $outputDir = Join-Path $spectorRoot $subPath
    $command = "git clean -xfd $outputDir"
    Invoke $command
    # exit if the restore failed
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
    # Only restore if git tracks files in this directory (new specs won't have tracked files)
    $trackedFiles = & git ls-files $outputDir
    if ($trackedFiles) {
        $command = "git restore $outputDir"
        Invoke $command
        # exit if the restore failed
        if ($LASTEXITCODE -ne 0) {
            exit $LASTEXITCODE
        }
    }
}
