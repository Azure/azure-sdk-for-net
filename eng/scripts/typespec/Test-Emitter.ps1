#Requires -Version 7.0

param(
    [switch] $UnitTests,
    [switch] $GenerationChecks,
    [string] $Filter = ".",
    [string] $OutputDirectory,
    [string] $EmitterPackagePath
)

$ErrorActionPreference = 'Stop'
Set-StrictMode -Version 3.0
. "$PSScriptRoot/../../common/scripts/common.ps1"
Set-ConsoleEncoding

# strip leading slash from emitterPackagePath if it exists
if ($EmitterPackagePath.StartsWith("/")) {
    $EmitterPackagePath = $EmitterPackagePath.Substring(1)
}

$packageRoot = Resolve-Path "$RepoRoot/$EmitterPackagePath"
$testResultsPath = $OutputDirectory ? $OutputDirectory : (Join-Path $packageRoot "artifacts" "test")
# Generation is dominated by process startup and I/O rather than CPU, so oversubscribe the CI agent's cores.
# 0 lets the generation scripts pick their default.
$generationParallelism = $env:TF_BUILD ? [Environment]::ProcessorCount * 2 : 0

function Build-Emitter {
    param (
        [string]$packageRoot,
        [string]$testResultsPath
    )

        # restore the package.json and package-lock.json files to their original state
        Write-Host "Restoring package.json and package-lock.json to their original state"
        Invoke-LoggedCommand "git restore package.json package-lock.json"

        if ($UnitTests) {
            # test the emitter
            Invoke-LoggedCommand "npm run prettier" -GroupOutput -ErrorAction Stop

            Invoke-LoggedCommand "npm run lint" -GroupOutput -ErrorAction Stop

            Invoke-LoggedCommand "npm install @types/node --save-dev" -GroupOutput
            Invoke-LoggedCommand "npm run build:emitter" -GroupOutput
            Invoke-LoggedCommand "npm run test:emitter" -GroupOutput -ErrorAction Stop

            Invoke-LoggedCommand "npm run build:generator" -GroupOutput
            # the generator was just built above, so skip rebuilding it before running its tests
            Invoke-LoggedCommand "npm run test:generator -- --no-build" -GroupOutput -ErrorAction Stop
        }
}

Push-Location $packageRoot
$originalGenerationParallelism = $env:CSHARP_GENERATION_PARALLELISM

try {
    Build-Emitter -packageRoot $packageRoot -testResultsPath $testResultsPath

    $spectorCoverageScript = "$packageRoot/eng/scripts/Get-Spector-Coverage.ps1"
    if ($UnitTests -and (Test-Path $spectorCoverageScript)) {
        $spectorCoverageCommand = $spectorCoverageScript
        $spectorCoverageParameters = (Get-Command $spectorCoverageScript).Parameters
        if ($spectorCoverageParameters.ContainsKey("SkipBuild")) {
            # the emitter and generator were already built by Build-Emitter
            $spectorCoverageCommand += " -SkipBuild"
        }
        if ($spectorCoverageParameters.ContainsKey("GenerationParallelism")) {
            $spectorCoverageCommand += " -GenerationParallelism $generationParallelism"
        }
        Invoke-LoggedCommand $spectorCoverageCommand -GroupOutput

        $testResultsFile = "$packageRoot/generator/artifacts/coverage/tsp-spector-coverage-azure.json"

        # copy test results to the artifacts directory
        if (Test-Path $testResultsFile) {
            New-Item -ItemType Directory -Force -Path $testResultsPath | Out-Null
            Copy-Item -Path $testResultsFile -Destination $testResultsPath -Force
        }
        else {
            LogWarning "No test results file found at $testResultsFile"
        }
    }

    if ($GenerationChecks) {
        if ($generationParallelism -gt 0 -and -not $env:CSHARP_GENERATION_PARALLELISM) {
            # read by generation scripts that run their generation jobs in parallel
            $env:CSHARP_GENERATION_PARALLELISM = $generationParallelism
        }
        Set-StrictMode -Version 1
        # run E2E Test for TypeSpec emitter
        & "$RepoRoot/eng/scripts/typespec/Check-CodeGeneration.ps1" -EmitterPackagePath $packageRoot -Filter $Filter -Reset
    }
}
finally {
    $env:CSHARP_GENERATION_PARALLELISM = $originalGenerationParallelism
    Pop-Location
}
