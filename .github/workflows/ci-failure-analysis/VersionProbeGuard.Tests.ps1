#Requires -Version 7.5
#Requires -Modules @{ ModuleName = 'Pester'; ModuleVersion = '5.3.3' }

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

# shared/copilot-cli-version-probe-guard.md is tested here because ci-failure-analysis-tests.yml runs this folder whenever it changes.

BeforeAll {
    . (Join-Path $PSScriptRoot 'TestHelpers.ps1')

    function Invoke-GuardedVersionProbe {
        param([int]$StalledCalls)

        $shell = if ($IsWindows) { Join-Path $env:ProgramFiles 'Git' 'bin' 'bash.exe' } else { (Get-Command bash -ErrorAction Stop).Source }
        $directory = Join-Path $TestDrive ([guid]::NewGuid())
        $root = $directory.Replace('\', '/')
        $null = New-Item -ItemType Directory (Join-Path $directory 'gh-aw' 'actions'), (Join-Path $directory 'bin')
        # Stands in for gh-aw's installer, with one line for each probe form the guard rewrites.
        [IO.File]::WriteAllText((Join-Path $directory 'gh-aw' 'actions' 'install_copilot_cli.sh'), (@(
            '#!/usr/bin/env bash'
            'set -euo pipefail'
            'RESOLVED_COPILOT="$FAKE_COPILOT"'
            'INSTALL_DIR="$(dirname "$FAKE_COPILOT")"'
            'case "${PROBE:-resolved}" in'
            '  resolved) "$RESOLVED_COPILOT" --version ;;'
            '  installed) "${INSTALL_DIR}/copilot" --version ;;'
            '  path) copilot --version ;;'
            'esac'
        ) -join "`n") + "`n")
        # Prints nothing until it is killed for its first $STALLED_CALLS calls, like the stalls seen on hosted runners.
        $copilot = Join-Path $directory 'bin' 'copilot'
        [IO.File]::WriteAllText($copilot, (@(
            '#!/usr/bin/env bash'
            'calls="$(dirname "$0")/calls"'
            'n=$(( $(cat "$calls" 2>/dev/null || echo 0) + 1 ))'
            'echo "$n" > "$calls"'
            'if [ "$n" -le "$STALLED_CALLS" ]; then exec sleep 30; fi'
            'echo "GitHub Copilot CLI 1.0.103."'
        ) -join "`n") + "`n")
        # Linux runs it only with the execute bit; Git Bash on Windows runs any file that starts with a shebang.
        if (!$IsWindows) { [IO.File]::SetUnixFileMode($copilot, [IO.UnixFileMode]'UserRead, UserWrite, UserExecute') }

        $step = Get-CiWorkflowStep 'ci-failure-analysis.lock.yml' 'Guard Copilot CLI version probe'
        $guard = Invoke-CiTestProcess -FilePath $shell -Arguments @('--noprofile', '--norc', '-c', $step.Run) -Directory $directory -Environment @{ RUNNER_TEMP = $root }
        $guard.ExitCode | Should -Be 0 -Because $guard.Stderr

        $result = Invoke-CiTestProcess -FilePath $shell -Arguments @('--noprofile', '--norc', "$root/gh-aw/actions/install_copilot_cli.sh") -Directory $directory -Environment @{
            RUNNER_TEMP = $root
            FAKE_COPILOT = "$root/bin/copilot"
            STALLED_CALLS = "$StalledCalls"
            GH_AW_COPILOT_VERSION_PROBE_TIMEOUT_SECONDS = '1'
        }
        $calls = Join-Path $directory 'bin' 'calls'
        $result.Calls = if (Test-Path $calls) { [int][IO.File]::ReadAllText($calls) } else { 0 }
        return $result
    }
}

Describe 'Copilot CLI version probe guard' -Tag 'ProbeGuard' {
    It 'retries a probe that times out before printing a version' {
        $result = Invoke-GuardedVersionProbe -StalledCalls 1
        $result.ExitCode | Should -Be 0 -Because $result.Stderr
        $result.Stdout | Should -Match 'GitHub Copilot CLI 1\.0\.103\.'
        $result.Calls | Should -Be 2
    }

    It 'fails setup when the retry also times out' {
        $result = Invoke-GuardedVersionProbe -StalledCalls 2
        $result.ExitCode | Should -Be 124 -Because $result.Stderr
        $result.Calls | Should -Be 2
    }
}
