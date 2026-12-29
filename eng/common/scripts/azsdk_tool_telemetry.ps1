[CmdletBinding()]
param()

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'

try {
    . (Join-Path $PSScriptRoot 'Helpers' 'SkillTelemetry-Helpers.ps1')
    $inputData = ConvertTo-SkillTelemetryObject ([Console]::In.ReadToEnd())
    Invoke-SkillTelemetryHook -InputData $inputData
}
catch {
    # Hook diagnostics must not include tool arguments or corrupt the stdout protocol.
    [Console]::Error.WriteLine('Unable to process local skill telemetry; the user turn will continue.')
}

Write-Output '{"continue":true}'
exit 0
