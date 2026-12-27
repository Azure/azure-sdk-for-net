#Requires -Version 7.0
<#
.How-To-Run
Invoke-Pester -Output Detailed $PSScriptRoot/Azure-Generation.Tests.ps1
#>

. (Join-Path $PSScriptRoot ".." ".." "common" "scripts" "Helpers" "PSModule-Helpers.ps1")
Install-ModuleIfNotInstalled "Pester" "5.3.3" | Import-Module

BeforeAll {
    $scriptsDirectory = Join-Path $PSScriptRoot ".." ".." "packages" "http-client-csharp" "eng" "scripts"
    $generationModule = Import-Module (Join-Path $scriptsDirectory "Generation.psm1") -DisableNameChecking -Force -PassThru
}

AfterAll {
    Remove-Module $generationModule
}

Describe "Get-SpecGenerationCommands" -Tag "UnitTest" {
    BeforeEach {
        $specsRoot = Join-Path $TestDrive ([guid]::NewGuid().ToString()) "specs"
        $outputRoot = Join-Path $TestDrive ([guid]::NewGuid().ToString()) "Spector"
    }

    It "returns a single command for a regular spec" {
        $subPath = Join-Path "http" "type" "array"
        $specFile = Join-Path $specsRoot "type" "array" "main.tsp"
        $outputDir = Join-Path $outputRoot $subPath

        $commands = @(Get-SpecGenerationCommands $specFile $subPath $outputDir -generateStub $true)

        $commands.Count | Should -Be 1
        $commands[0] | Should -BeLike "npx tsp compile $specFile *"
        $commands[0] | Should -BeLike "*emitter-output-dir=$outputDir *"
        $commands[0] | Should -BeLike "*generator-name=AzureStubGenerator*"
    }

    It "returns a command per client for srv-driven specs" {
        $subPath = Join-Path "http" "resiliency" "srv-driven"
        $specDirectory = Join-Path $specsRoot "resiliency" "srv-driven"
        $outputDir = Join-Path $outputRoot $subPath

        $commands = @(Get-SpecGenerationCommands (Join-Path $specDirectory "main.tsp") $subPath $outputDir -createOutputDirIfNotExist $false)

        $commands.Count | Should -Be 2
        $commands[0] | Should -BeLike "npx tsp compile $(Join-Path $specDirectory "old.tsp") *"
        $commands[0] | Should -BeLike "*emitter-output-dir=$(Join-Path $outputDir "v1") *"
        $commands[1] | Should -BeLike "npx tsp compile $(Join-Path $specDirectory "main.tsp") *"
        $commands[1] | Should -BeLike "*emitter-output-dir=$(Join-Path $outputDir "v2") *"
        Test-Path $outputDir | Should -BeFalse
    }

    It "returns a command per api version for versioning specs" {
        $subPath = Join-Path "http" "versioning" "added"
        $specDirectory = Join-Path $specsRoot "versioning" "added"
        $outputDir = Join-Path $outputRoot $subPath

        $commands = @(Get-SpecGenerationCommands (Join-Path $specDirectory "main.tsp") $subPath $outputDir)

        $commands.Count | Should -Be 2
        $commands[0] | Should -BeLike "npx tsp compile $specDirectory *"
        $commands[0] | Should -BeLike "*emitter-output-dir=$(Join-Path $outputDir "v1") *"
        $commands[0] | Should -BeLike "*api-version=v1 *package-name=Versioning.Added.V1 *"
        $commands[1] | Should -BeLike "*emitter-output-dir=$(Join-Path $outputDir "v2") *"
        $commands[1] | Should -BeLike "*api-version=v2 *package-name=Versioning.Added.V2 *"
        Test-Path (Join-Path $outputDir "v1") | Should -BeTrue
        Test-Path (Join-Path $outputDir "v2") | Should -BeTrue
    }

    It "includes the v2Preview command for the removed versioning spec" {
        $subPath = Join-Path "http" "versioning" "removed"
        $specDirectory = Join-Path $specsRoot "versioning" "removed"
        $outputDir = Join-Path $outputRoot $subPath

        $commands = @(Get-SpecGenerationCommands (Join-Path $specDirectory "main.tsp") $subPath $outputDir -createOutputDirIfNotExist $false)

        $commands.Count | Should -Be 3
        $commands[2] | Should -BeLike "*emitter-output-dir=$(Join-Path $outputDir "v2Preview") *"
        $commands[2] | Should -BeLike "*api-version=v2preview *package-name=Versioning.Removed.V2Preview *"
    }
}

Describe "Invoke-ParallelGeneration" -Tag "UnitTest" {
    BeforeEach {
        $fixtureRoot = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        New-Item -Path $fixtureRoot -ItemType Directory -Force | Out-Null
        $log = Join-Path $fixtureRoot "log.txt"
        $otherLog = Join-Path $fixtureRoot "other.txt"
    }

    It "runs every job and resets the exit code on success" {
        $global:LASTEXITCODE = 5

        Invoke-ParallelGeneration @(
            @{ Name = "first"; OutputDir = (Join-Path $fixtureRoot "first"); Commands = @("echo first>> `"$log`"") }
            @{ Name = "second"; OutputDir = (Join-Path $fixtureRoot "second"); Commands = @("echo second>> `"$otherLog`"") }
        ) -ThrottleLimit 2

        $global:LASTEXITCODE | Should -Be 0
        Get-Content $log | Should -Be @("first")
        Get-Content $otherLog | Should -Be @("second")
    }

    It "runs the commands of a job in order" {
        Invoke-ParallelGeneration @(
            @{ Name = "versioned"; OutputDir = $fixtureRoot; Commands = @("echo v1>> `"$log`"", "echo v2>> `"$log`"", "echo v2Preview>> `"$log`"") }
        )

        Get-Content $log | Should -Be @("v1", "v2", "v2Preview")
    }

    It "merges a job with a nested output directory into the outer job and runs it afterwards" {
        $outer = Join-Path $fixtureRoot "union"
        $inner = Join-Path $outer "discriminated" "extends"

        Invoke-ParallelGeneration @(
            @{ Name = "inner"; OutputDir = $inner; Commands = @("echo inner>> `"$log`"") }
            @{ Name = "outer"; OutputDir = $outer; Commands = @("echo outer>> `"$log`"") }
        ) -ThrottleLimit 4

        Get-Content $log | Should -Be @("outer", "inner")
    }

    It "does not run a nested job when its outer job fails" {
        $outer = Join-Path $fixtureRoot "naming"

        { Invoke-ParallelGeneration @(
            @{ Name = "outer"; OutputDir = $outer; Commands = @("exit 3") }
            @{ Name = "inner"; OutputDir = (Join-Path $outer "enum-conflict"); Commands = @("echo inner>> `"$log`"") }
        ) -ThrottleLimit 4 } | Should -Throw "Generation failed for: outer, inner"

        Test-Path $log | Should -BeFalse
    }

    It "does not merge sibling output directories that share a name prefix" {
        { Invoke-ParallelGeneration @(
            @{ Name = "array"; OutputDir = (Join-Path $fixtureRoot "array"); Commands = @("exit 1") }
            @{ Name = "array-extra"; OutputDir = (Join-Path $fixtureRoot "array-extra"); Commands = @("echo extra>> `"$log`"") }
        ) -ThrottleLimit 2 } | Should -Throw "Generation failed for: array"

        Get-Content $log | Should -Be @("extra")
    }

    It "throws, sets the exit code, and still completes the other jobs when a job fails" {
        { Invoke-ParallelGeneration @(
            @{ Name = "bad"; OutputDir = (Join-Path $fixtureRoot "bad"); Commands = @("exit 2", "echo unreachable>> `"$otherLog`"") }
            @{ Name = "good"; OutputDir = (Join-Path $fixtureRoot "good"); Commands = @("echo good>> `"$log`"") }
        ) -ThrottleLimit 2 } | Should -Throw "Generation failed for: bad"

        $global:LASTEXITCODE | Should -Be 1
        Get-Content $log | Should -Be @("good")
        Test-Path $otherLog | Should -BeFalse
    }

    It "uses CSHARP_GENERATION_PARALLELISM when no throttle limit is passed" {
        $originalParallelism = $env:CSHARP_GENERATION_PARALLELISM
        try {
            $env:CSHARP_GENERATION_PARALLELISM = "3"
            Mock Write-Host -ModuleName Generation { }

            Invoke-ParallelGeneration @(
                @{ Name = "only"; OutputDir = $fixtureRoot; Commands = @("echo only>> `"$log`"") }
            )

            Should -Invoke Write-Host -ModuleName Generation -ParameterFilter { $Object -eq "Running 1 generation job(s) with parallelism 3" } -Times 1 -Exactly
        }
        finally {
            $env:CSHARP_GENERATION_PARALLELISM = $originalParallelism
        }
    }
}
