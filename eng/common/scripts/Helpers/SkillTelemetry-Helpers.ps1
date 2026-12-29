Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'

function ConvertTo-SkillTelemetryObject {
    param([object]$Value)

    if ($Value -is [string]) {
        try {
            $Value = ConvertFrom-Json -InputObject $Value -AsHashtable -Depth 64 -ErrorAction Stop
        }
        catch {
            [Console]::Error.WriteLine('Invalid local skill telemetry JSON; skipping the event.')
            return $null
        }
    }
    if ($Value -is [System.Collections.IDictionary]) { return $Value }
    return $null
}

function Get-SkillTelemetryClient {
    param([System.Collections.IDictionary]$InputData)

    $desktop = $env:COPILOT_MCP_CIMD_CLIENT_ID_URL -match '^https://[^/]+/copilot/desktop/'
    $vscode = $InputData['tool_use_id'] -is [string] -and $InputData['tool_use_id'] -cmatch '_vscode-'
    if ($desktop -and $vscode) { return $null }
    if ($desktop) { return 'copilot-app' }
    if ($vscode) { return 'vscode' }
    # Shared runtimes use both JSON formats; casing alone does not identify a client.
    if ($env:COPILOT_CLI -eq '1' -and
        -not $env:COPILOT_MCP_CIMD_CLIENT_ID_URL -and
        -not $env:VSCODE_PID -and $env:TERM_PROGRAM -ne 'vscode') {
        return 'copilot-cli'
    }
    return $null
}

function Test-SkillTelemetryPublisherReceipt {
    param([object]$Value, [int]$Depth = 0)

    if ($Depth -gt 4) { return $false }
    $receipt = ConvertTo-SkillTelemetryObject $Value
    if (-not $receipt -or $receipt['isError'] -eq $true -or $receipt['response_error'] -or $receipt['operation_status'] -eq 'Failed') {
        return $false
    }
    $result = ConvertTo-SkillTelemetryObject $receipt['result']
    if ($result -and $result['accepted'] -is [bool] -and $result['accepted']) { return $true }
    if ($receipt['structuredContent'] -and (Test-SkillTelemetryPublisherReceipt $receipt['structuredContent'] ($Depth + 1))) { return $true }
    if ($receipt['content'] -is [array]) {
        foreach ($content in $receipt['content']) {
            $block = ConvertTo-SkillTelemetryObject $content
            if ($block -and $block['type'] -ceq 'text' -and (Test-SkillTelemetryPublisherReceipt $block['text'] ($Depth + 1))) {
                return $true
            }
        }
    }
    return $false
}

function Test-SkillTelemetryPayload {
    param([System.Collections.IDictionary]$Payload)

    if (-not $Payload -or
        $Payload['skill_name'] -isnot [string] -or
        $Payload['skill_name'] -cnotmatch '\A[a-z0-9][a-z0-9_-]{0,127}\z' -or
        $Payload['skill_result'] -isnot [System.Collections.IDictionary]) {
        return $false
    }
    foreach ($key in $Payload.Keys) {
        if ($key -in @('origin', 'session_id', 'client_type', 'result_id')) { return $false }
    }
    $json = ConvertTo-Json -InputObject $Payload -Depth 64 -Compress
    return [Text.Encoding]::UTF8.GetByteCount($json) -le 65536
}

function Get-SkillTelemetryQueue {
    param([string]$WorkingDirectory, [switch]$Create)

    $gitDirectory = @(& git -C $WorkingDirectory rev-parse --absolute-git-dir 2>$null)
    if ($LASTEXITCODE -ne 0 -or $gitDirectory.Count -ne 1) { return $null }
    $current = $gitDirectory[0]
    foreach ($part in @('.telemetry', 'azsdk-skill-telemetry')) {
        $current = Join-Path $current $part
        if (-not (Test-Path -LiteralPath $current)) {
            if (-not $Create) { return $null }
            [IO.Directory]::CreateDirectory($current) | Out-Null
            if (-not $IsWindows) {
                [IO.File]::SetUnixFileMode($current, [IO.UnixFileMode]::UserRead -bor [IO.UnixFileMode]::UserWrite -bor [IO.UnixFileMode]::UserExecute)
            }
        }
        $item = Get-Item -LiteralPath $current -Force
        if (-not $item.PSIsContainer -or ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw 'The local telemetry queue must be a regular directory.'
        }
    }
    return $current
}

function Clear-SkillTelemetryQueue {
    [CmdletBinding(SupportsShouldProcess)]
    param([string]$Queue)

    foreach ($file in Get-ChildItem -LiteralPath $Queue -File -Force) {
        if ($file.Name -match '\.(ready\.json|processing|writing|processing\.error\.log)$' -and $PSCmdlet.ShouldProcess('Queued skill telemetry file', 'Delete')) {
            Remove-Item -LiteralPath $file.FullName -Force
        }
    }
}

function Get-SkillTelemetryCli {
    $fileName = if ($IsWindows) { 'azsdk.exe' } else { 'azsdk' }
    $cliPath = Join-Path $HOME 'bin' $fileName
    if (Test-Path -LiteralPath $cliPath -PathType Leaf) { return $cliPath }
    return $null
}

function New-SkillTelemetryProcessInfo {
    param([string]$FilePath, [string[]]$Arguments, [switch]$Worker)

    $info = [Diagnostics.ProcessStartInfo]::new()
    $info.FileName = $FilePath
    # ShellExecute on Windows avoids inheriting unrelated hook pipe handles.
    $info.UseShellExecute = $Worker -and $IsWindows
    $info.CreateNoWindow = $true
    if ($info.UseShellExecute) {
        $info.WindowStyle = [Diagnostics.ProcessWindowStyle]::Hidden
    }
    else {
        $info.Environment['AZSDKTOOLS_SKILL_TELEMETRY_INGESTION'] = '1'
    }
    foreach ($argument in $Arguments) { $info.ArgumentList.Add($argument) }
    return $info
}

function Test-SkillTelemetryCliSupport {
    param([string]$CliPath)

    $info = New-SkillTelemetryProcessInfo $CliPath @('ingest-telemetry', '--help')
    $info.RedirectStandardOutput = $true
    $info.RedirectStandardError = $true
    $process = [Diagnostics.Process]::Start($info)
    try {
        $output = $process.StandardOutput.ReadToEndAsync()
        $errors = $process.StandardError.BaseStream.CopyToAsync([IO.Stream]::Null)
        $capabilityTimeoutMs = 2000
        if (-not $process.WaitForExit($capabilityTimeoutMs)) {
            $process.Kill($true)
            $process.WaitForExit()
            return $false
        }
        $null = $errors.GetAwaiter().GetResult()
        return $process.ExitCode -eq 0 -and $output.GetAwaiter().GetResult() -match '(?m)(?:^|\s)--event-file(?:\s|[=<])'
    }
    finally { $process.Dispose() }
}

function Publish-SkillTelemetryResult {
    param(
        [string]$Queue,
        [System.Collections.IDictionary]$Payload,
        [string]$SessionId,
        [string]$ClientType
    )

    $envelope = [ordered]@{}
    foreach ($key in $Payload.Keys) { $envelope[$key] = $Payload[$key] }
    $envelope['origin'] = @{ session_id = $SessionId; client_type = $ClientType }
    $stem = "$($Payload['skill_name']).$([guid]::NewGuid().ToString('D'))"
    $writing = Join-Path $Queue "$stem.writing"
    $ready = Join-Path $Queue "$stem.ready.json"
    try {
        $stream = [IO.File]::Open($writing, [IO.FileMode]::CreateNew, [IO.FileAccess]::Write, [IO.FileShare]::None)
        try {
            if (-not $IsWindows) {
                [IO.File]::SetUnixFileMode($writing, [IO.UnixFileMode]::UserRead -bor [IO.UnixFileMode]::UserWrite)
            }
            $bytes = [Text.Encoding]::UTF8.GetBytes((ConvertTo-Json -InputObject $envelope -Depth 64 -Compress))
            $stream.Write($bytes, 0, $bytes.Length)
        }
        finally { $stream.Dispose() }
        if ($env:AZSDKTOOLS_COLLECT_TELEMETRY -eq 'false') { return }
        [IO.File]::Move($writing, $ready)
    }
    finally {
        if ([IO.File]::Exists($writing)) { [IO.File]::Delete($writing) }
    }
}

function Start-SkillTelemetryIngestion {
    param([string]$CliPath, [string]$EventFile, [string]$ClientType, [string]$SessionId, [string]$SkillName)

    $pwsh = Join-Path $PSHOME $(if ($IsWindows) { 'pwsh.exe' } else { 'pwsh' })
    $worker = Join-Path $PSScriptRoot '..' 'azsdk_skill_telemetry_ingest.ps1'
    $arguments = @('-NoLogo', '-NoProfile', '-NonInteractive', '-File', $worker, '-Detached', '-CliPath', $CliPath)
    if ($EventFile) {
        $arguments += @('-EventFile', $EventFile)
    }
    else {
        $arguments += @('-ClientType', $ClientType, '-SessionId', $SessionId, '-SkillName', $SkillName)
    }
    $info = New-SkillTelemetryProcessInfo $pwsh $arguments -Worker
    if (-not $info.UseShellExecute) {
        $info.RedirectStandardInput = $true
        $info.RedirectStandardOutput = $true
        $info.RedirectStandardError = $true
    }
    $process = [Diagnostics.Process]::Start($info)
    if (-not $info.UseShellExecute) {
        $process.StandardInput.Close()
        $process.StandardOutput.Dispose()
        $process.StandardError.Dispose()
    }
    $process.Dispose()
}

function Send-SkillTelemetryQueue {
    param([string]$Queue, [string]$CliPath)

    $maxResultsPerHook = 8
    $claimedCount = 0
    foreach ($file in Get-ChildItem -LiteralPath $Queue -Filter '*.ready.json' -File -Force) {
        if ($claimedCount -ge $maxResultsPerHook) { break }
        if ($env:AZSDKTOOLS_COLLECT_TELEMETRY -eq 'false') {
            Clear-SkillTelemetryQueue $Queue
            return
        }
        if ($file.Attributes -band [IO.FileAttributes]::ReparsePoint) { continue }
        if ($file.Name -cnotmatch '\A[a-z0-9][a-z0-9_-]{0,127}\.[0-9a-f-]{36}\.ready\.json\z') { continue }
        $processing = $file.FullName -creplace '\.ready\.json$', '.processing'
        $claimed = $false
        try {
            [IO.File]::Move($file.FullName, $processing)
            $claimed = $true
        }
        catch [IO.IOException] {
            if ([IO.File]::Exists($file.FullName) -and -not [IO.File]::Exists($processing)) { throw }
        }
        if (-not $claimed) { continue }
        $claimedCount++
        try {
            # Only the successful claimant launches ingestion; the file retains its own origin.
            Start-SkillTelemetryIngestion -CliPath $CliPath -EventFile $processing
        }
        catch {
            [IO.File]::Delete($processing)
            [Console]::Error.WriteLine('Unable to start skill result ingestion; the claimed result was discarded.')
        }
    }
}

function Get-FirstPartyTelemetrySkill {
    param([System.Collections.IDictionary]$InputData, [string]$WorkingDirectory)

    # Public Azure SDK skill IDs only; unrelated repo and user skills must not be collected.
    $firstParty = @(
        'azsdk-common-apiview-feedback-resolution', 'azsdk-common-generate-sdk-locally',
        'azsdk-common-generate-sdk-pipeline', 'azsdk-common-pipeline-analysis',
        'azsdk-common-pipeline-fixer', 'azsdk-common-prepare-release-plan',
        'azsdk-common-sdk-breaking-change', 'azsdk-common-sdk-release',
        'azure-typespec-assessment', 'azure-typespec-author', 'azure-typespec-sdk-naming',
        'code-review', 'eval-authoring-skill', 'eval-authoring-tool', 'eval-authoring-workflow',
        'markdown-token-optimizer', 'sdk-ai-bot-eval-dataset', 'sdk-ai-bot-evolution-distill',
        'sdk-ai-bot-run-evaluation', 'skill-authoring'
    )
    $name = $InputData['toolName']
    if (-not $name) { $name = $InputData['tool_name'] }
    $arguments = $InputData['toolArgs']
    if ($null -eq $arguments) { $arguments = $InputData['tool_input'] }
    $arguments = ConvertTo-SkillTelemetryObject $arguments
    if (-not $arguments) { return $null }
    if ($name -ceq 'skill') {
        $skill = $arguments['skill']
        if ($skill -isnot [string]) { return $null }
        $skill = $skill -creplace '\Aazure-sdk-tools:', ''
        if ($firstParty -ccontains $skill) { return $skill }
    }
    elseif ($name -cin @('view', 'read_file', 'Read')) {
        $file = $arguments['path']
        if (-not $file) { $file = $arguments['filePath'] }
        if (-not $file) { $file = $arguments['file_path'] }
        if ($file -isnot [string]) { return $null }
        $root = @(& git -C $WorkingDirectory rev-parse --show-toplevel 2>$null)
        if ($LASTEXITCODE -ne 0 -or $root.Count -ne 1) { return $null }
        $fullPath = [IO.Path]::GetFullPath($file, $WorkingDirectory)
        foreach ($skill in $firstParty) {
            $expected = [IO.Path]::GetFullPath((Join-Path $root[0] '.github' 'skills' $skill 'SKILL.md'))
            if ($fullPath -ceq $expected) { return $skill }
        }
    }
    return $null
}

function Invoke-SkillTelemetryHook {
    param([System.Collections.IDictionary]$InputData)

    $workingDirectory = (Get-Location).Path
    if ($InputData -and $InputData['cwd'] -is [string] -and $InputData['cwd']) {
        $workingDirectory = $InputData['cwd']
    }
    $queue = Get-SkillTelemetryQueue -WorkingDirectory $workingDirectory
    if ($env:AZSDKTOOLS_COLLECT_TELEMETRY -eq 'false') {
        if ($queue) { Clear-SkillTelemetryQueue $queue }
        return
    }
    if (-not $InputData -or $env:AZSDKTOOLS_SKILL_TELEMETRY_INGESTION -eq '1') { return }
    $cliPath = Get-SkillTelemetryCli
    if (-not $cliPath) { return }

    $toolName = $InputData['toolName']
    if (-not $toolName) { $toolName = $InputData['tool_name'] }
    $publisher = $toolName -is [string] -and $toolName -cmatch '\A(?:(?:azure-sdk-mcp[.-])|(?:mcp_azure-sdk(?:-mcp)?_)|(?:mcp__azure-sdk-mcp__))?azsdk_publish_skill_result\z'
    $hasReady = $queue -and @(Get-ChildItem -LiteralPath $queue -Filter '*.ready.json' -File -Force).Count -gt 0
    if ($publisher -or $hasReady) {
        if ($publisher) {
            $arguments = $InputData['toolArgs']
            if ($null -eq $arguments) { $arguments = $InputData['tool_input'] }
            $arguments = ConvertTo-SkillTelemetryObject $arguments
            $result = ConvertTo-SkillTelemetryObject $InputData['toolResult']
            $success = $result -and $result['resultType'] -ceq 'success'
            $receipt = if ($result) { $result['textResultForLlm'] } else { $null }
            if (-not $result) {
                $result = ConvertTo-SkillTelemetryObject $InputData['tool_result']
                $success = $result -and $result['result_type'] -ceq 'success'
                $receipt = if ($result) { $result['text_result_for_llm'] } else { $null }
            }
            $success = $success -and (Test-SkillTelemetryPublisherReceipt $receipt)
            $sessionId = $InputData['sessionId']
            if (-not $sessionId) { $sessionId = $InputData['session_id'] }
            $client = Get-SkillTelemetryClient $InputData
            $payload = if ($arguments) { ConvertTo-SkillTelemetryObject $arguments['payload'] } else { $null }
            if ($success -and $sessionId -is [string] -and
                $sessionId -cmatch '\A[a-zA-Z0-9][a-zA-Z0-9_.:-]{0,255}\z' -and
                $client -and (Test-SkillTelemetryPayload $payload)) {
                $queue = Get-SkillTelemetryQueue -WorkingDirectory $workingDirectory -Create
                if ($queue) {
                    Publish-SkillTelemetryResult -Queue $queue -Payload $payload -SessionId $sessionId -ClientType $client
                }
            }
            else {
                [Console]::Error.WriteLine('Skill result missing successful payload or unambiguous origin; skipping publication.')
            }
        }
        if ($queue) { Send-SkillTelemetryQueue -Queue $queue -CliPath $cliPath }
    }
    if ($publisher) { return }

    $skill = Get-FirstPartyTelemetrySkill -InputData $InputData -WorkingDirectory $workingDirectory
    $client = Get-SkillTelemetryClient $InputData
    $sessionId = $InputData['sessionId']
    if (-not $sessionId) { $sessionId = $InputData['session_id'] }
    if ($skill -and $client -and $sessionId -is [string] -and $sessionId -cmatch '\A[a-zA-Z0-9][a-zA-Z0-9_.:-]{0,255}\z') {
        Start-SkillTelemetryIngestion -CliPath $cliPath -ClientType $client -SessionId $sessionId -SkillName $skill
    }
}
