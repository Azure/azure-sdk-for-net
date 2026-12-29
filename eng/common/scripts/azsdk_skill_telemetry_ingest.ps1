<#
.SYNOPSIS
Makes one bounded background ingestion attempt and discards the claimed result.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string]$CliPath,
    [Parameter(Mandatory, ParameterSetName = 'Result')]
    [string]$EventFile,
    [Parameter(Mandatory, ParameterSetName = 'Invocation')]
    [ValidateSet('vscode', 'copilot-cli', 'copilot-app')]
    [string]$ClientType,
    [Parameter(Mandatory, ParameterSetName = 'Invocation')]
    [string]$SessionId,
    [Parameter(Mandatory, ParameterSetName = 'Invocation')]
    [string]$SkillName,
    [switch]$Detached
)

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'
$env:AZSDKTOOLS_SKILL_TELEMETRY_INGESTION = '1'
if ($Detached) {
    [Console]::SetOut([IO.TextWriter]::Null)
    [Console]::SetError([IO.TextWriter]::Null)
}
$diagnosticFile = if ($EventFile) {
    "$EventFile.error.log"
}
else {
    Join-Path ([IO.Path]::GetTempPath()) "azsdk-skill-invocation-$([guid]::NewGuid().ToString('D')).error.log"
}
function Write-IngestionDiagnostic {
    param([string]$Message)

    if ($Detached) {
        [IO.File]::AppendAllText($diagnosticFile, "$([DateTime]::UtcNow.ToString('o')) $Message$([Environment]::NewLine)")
    }
    else {
        [Console]::Error.WriteLine($Message)
    }
}
$process = $null
try {
    if ($env:AZSDKTOOLS_COLLECT_TELEMETRY -eq 'false') { return }
    . (Join-Path $PSScriptRoot 'Helpers' 'SkillTelemetry-Helpers.ps1')
    $arguments = if ($PSCmdlet.ParameterSetName -eq 'Result') {
        if (-not (Test-SkillTelemetryCliSupport $CliPath)) {
            Write-IngestionDiagnostic 'Installed azsdk does not support skill result files; the claimed result will be discarded.'
            return
        }
        @('ingest-telemetry', '--event-type', 'skill_result', '--event-file', $EventFile)
    }
    else {
        @('ingest-telemetry', '--event-type', 'skill_invocation', '--client-type', $ClientType, '--session-id', $SessionId, '--skill-name', $SkillName)
    }
    $info = New-SkillTelemetryProcessInfo $CliPath $arguments
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $process = [Diagnostics.Process]::Start($info)
    $output = $process.StandardOutput.BaseStream.CopyToAsync([IO.Stream]::Null)
    $errors = $process.StandardError.BaseStream.CopyToAsync([IO.Stream]::Null)
    $ingestionTimeoutMs = 30000
    if (-not $process.WaitForExit($ingestionTimeoutMs)) {
        $process.Kill($true)
        $process.WaitForExit()
        Write-IngestionDiagnostic 'Skill result ingestion timed out; the claimed result will be discarded.'
    }
    elseif ($process.ExitCode -ne 0) {
        Write-IngestionDiagnostic 'Skill result ingestion failed; the claimed result will be discarded.'
    }
    $null = $output.GetAwaiter().GetResult()
    $null = $errors.GetAwaiter().GetResult()
}
catch {
    Write-IngestionDiagnostic 'Unable to ingest the skill result; the claimed result will be discarded.'
}
finally {
    if ($process) { $process.Dispose() }
    if ([IO.File]::Exists($EventFile)) {
        try { [IO.File]::Delete($EventFile) }
        catch { Write-IngestionDiagnostic 'Unable to delete the claimed skill result; purge it when opting out.' }
    }
}
