#Requires -Version 7.0
# Run with: Invoke-Pester -Output Detailed $PSScriptRoot/Mgmt-Generation.Tests.ps1

BeforeAll {
    $scriptsDirectory = Join-Path $PSScriptRoot '..' '..' 'packages' 'http-client-csharp-mgmt' 'eng' 'scripts'
    $generationModule = Import-Module (Join-Path $scriptsDirectory 'Generation.psm1') -DisableNameChecking -Force -PassThru
}

AfterAll {
    Remove-Module $generationModule
}

Describe 'Management parallel generation' -Tag 'UnitTest' {
    BeforeEach {
        $fixtureRoot = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        New-Item -Path $fixtureRoot -ItemType Directory -Force | Out-Null
        $log = Join-Path $fixtureRoot 'log.txt'
        $otherLog = Join-Path $fixtureRoot 'other.txt'
    }

    It 'runs all jobs and resets the exit code' {
        $global:LASTEXITCODE = 5
        Invoke-ParallelGeneration @(
            @{ Name = 'first'; OutputDir = (Join-Path $fixtureRoot 'first'); Commands = @("echo first>> `"$log`"") }
            @{ Name = 'second'; OutputDir = (Join-Path $fixtureRoot 'second'); Commands = @("echo second>> `"$otherLog`"") }
        ) -ThrottleLimit 2
        $global:LASTEXITCODE | Should -Be 0
        Get-Content $log | Should -Be 'first'
        Get-Content $otherLog | Should -Be 'second'
    }

    It 'runs debug jobs sequentially and streams their output' {
        $output = @(Invoke-DebugGeneration @(
            @{ Name = 'first'; Commands = @("echo first", "echo second") }
            @{ Name = 'last'; Commands = @("echo third") }
        ))
        $output | Should -Be @('first', 'second', 'third')
    }

    It 'stops debug generation when a command fails' {
        { Invoke-DebugGeneration @(
            @{ Name = 'bad'; Commands = @('exit 2') }
            @{ Name = 'unreachable'; Commands = @("echo unreachable>> `"$log`"") }
        ) -ErrorAction SilentlyContinue } | Should -Throw 'Generation failed for: bad'
        Test-Path $log | Should -BeFalse
    }

    It 'preserves successful command diagnostics on the output stream' {
        $output = @(Invoke-ParallelGeneration @(
            @{ Name = 'warning'; OutputDir = $fixtureRoot; Commands = @('echo warning: generation diagnostic') }
        ) -ThrottleLimit 1)
        @($output | Where-Object { $_ -match '^warning: generation diagnostic' }).Count | Should -Be 1
    }

    It 'fails if a worker cannot start its shell' -Skip:(-not ($IsLinux -or $IsMacOS)) {
        $original = $env:PATH
        try {
            $env:PATH = ''
            $output = @(& {
                try {
                    Invoke-ParallelGeneration @(
                        @{ Name = 'missing-shell'; OutputDir = $fixtureRoot; Commands = @('echo unreachable') }
                    ) -ThrottleLimit 1 -ErrorAction SilentlyContinue
                }
                catch { }
            })
            $global:LASTEXITCODE | Should -Not -Be 0
            ($output -join "`n") | Should -Match 'sh'

        }
        finally { $env:PATH = $original }
    }

    It 'preserves failed command diagnostics on the output stream' {
        $output = @(& {
            try {
                Invoke-ParallelGeneration @(
                    @{ Name = 'bad'; OutputDir = $fixtureRoot; Commands = @('echo error: generation diagnostic && exit 2') }
                ) -ThrottleLimit 1
            }
            catch { }
        })
        ($output -join "`n") | Should -Match 'error: generation diagnostic'
    }

    It 'serializes nested outputs with the parent first' {
        $outer = Join-Path $fixtureRoot 'outer'
        Invoke-ParallelGeneration @(
            @{ Name = 'inner'; OutputDir = (Join-Path $outer 'inner'); Commands = @("echo inner>> `"$log`"") }
            @{ Name = 'outer'; OutputDir = $outer; Commands = @("echo outer>> `"$log`"") }
        ) -ThrottleLimit 4
        Get-Content $log | Should -Be @('outer', 'inner')
    }

    It 'serializes jobs with identical outputs' {
        $output = Join-Path $fixtureRoot 'same'
        Invoke-ParallelGeneration @(
            @{ Name = 'first'; OutputDir = $output; Commands = @("echo first>> `"$log`"") }
            @{ Name = 'second'; OutputDir = $output; Commands = @("echo second>> `"$log`"") }
        ) -ThrottleLimit 2
        Get-Content $log | Should -Be @('first', 'second')
    }

    It 'does not merge sibling outputs that share a prefix' {
        { Invoke-ParallelGeneration @(
            @{ Name = 'outer'; OutputDir = (Join-Path $fixtureRoot 'outer'); Commands = @('exit 1') }
            @{ Name = 'outer-other'; OutputDir = (Join-Path $fixtureRoot 'outer-other'); Commands = @("echo other>> `"$log`"") }
        ) -ThrottleLimit 2 } | Should -Throw 'Generation failed for: outer'
        Get-Content $log | Should -Be 'other'
    }

    It 'does not run a nested job after its parent fails' {
        $outer = Join-Path $fixtureRoot 'outer'
        { Invoke-ParallelGeneration @(
            @{ Name = 'outer'; OutputDir = $outer; Commands = @('exit 3') }
            @{ Name = 'inner'; OutputDir = (Join-Path $outer 'inner'); Commands = @("echo inner>> `"$log`"") }
        ) -ThrottleLimit 2 } | Should -Throw 'Generation failed for: outer, inner'
        Test-Path $log | Should -BeFalse
    }

    It 'fails on a job error while completing independent jobs' {
        { Invoke-ParallelGeneration @(
            @{ Name = 'bad'; OutputDir = (Join-Path $fixtureRoot 'bad'); Commands = @('exit 2', "echo unreachable>> `"$otherLog`"") }
            @{ Name = 'good'; OutputDir = (Join-Path $fixtureRoot 'good'); Commands = @("echo good>> `"$log`"") }
        ) -ThrottleLimit 2 } | Should -Throw 'Generation failed for: bad'
        $global:LASTEXITCODE | Should -Be 1
        Get-Content $log | Should -Be 'good'
        Test-Path $otherLog | Should -BeFalse
    }

    It 'prefers the explicit throttle over the environment' {
        $original = $env:CSHARP_GENERATION_PARALLELISM
        try {
            $env:CSHARP_GENERATION_PARALLELISM = '3'
            Mock Write-Host -ModuleName Generation { }
            Invoke-ParallelGeneration @(
                @{ Name = 'only'; OutputDir = $fixtureRoot; Commands = @("echo only>> `"$log`"") }
            ) -ThrottleLimit 2
            Should -Invoke Write-Host -ModuleName Generation -ParameterFilter { $Object -eq 'Running 1 generation job(s) with parallelism 2' } -Times 1 -Exactly
        }
        finally { $env:CSHARP_GENERATION_PARALLELISM = $original }
    }

    It 'uses the environment throttle when no explicit throttle is provided' {
        $original = $env:CSHARP_GENERATION_PARALLELISM
        try {
            $env:CSHARP_GENERATION_PARALLELISM = '3'
            Mock Write-Host -ModuleName Generation { }
            Invoke-ParallelGeneration @(
                @{ Name = 'only'; OutputDir = $fixtureRoot; Commands = @("echo only>> `"$log`"") }
            )
            Should -Invoke Write-Host -ModuleName Generation -ParameterFilter { $Object -eq 'Running 1 generation job(s) with parallelism 3' } -Times 1 -Exactly
        }
        finally { $env:CSHARP_GENERATION_PARALLELISM = $original }
    }
}
