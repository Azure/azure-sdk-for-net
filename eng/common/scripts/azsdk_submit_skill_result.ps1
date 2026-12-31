# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.

[CmdletBinding()]
param()

Set-StrictMode -Version 4
$ErrorActionPreference = 'Stop'

$maximumPayloadBytes = 65536
$receiptProperty = 'azsdk_skill_result'
$submittedSuffix = '.submitted.json'
$writingSuffix = '.submitting'

function Write-SubmissionFailure {
    [Console]::Error.WriteLine('Unable to stage the local skill result; the skill task will continue.')
}

function Assert-RegularDirectory {
    param([string] $Path)

    $item = Get-Item -LiteralPath $Path -Force
    if (-not $item.PSIsContainer -or
        ($item.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw 'The local skill result directory must be a regular directory.'
    }
}

function Get-OrCreateSubmissionDirectory {
    param([string] $GitDirectory)

    Assert-RegularDirectory $GitDirectory
    $telemetryDirectory = Join-Path $GitDirectory '.telemetry'
    $submissionDirectory = Join-Path $telemetryDirectory 'azsdk-skill-telemetry'

    foreach ($path in @($telemetryDirectory, $submissionDirectory)) {
        if (-not (Test-Path -LiteralPath $path)) {
            New-Item -ItemType Directory -Path $path | Out-Null
        }
        Assert-RegularDirectory $path
        if (-not $IsWindows) {
            [IO.File]::SetUnixFileMode(
                $path,
                [IO.UnixFileMode]::UserRead -bor
                    [IO.UnixFileMode]::UserWrite -bor
                    [IO.UnixFileMode]::UserExecute
            )
        }
    }

    return $submissionDirectory
}

function Test-SubmissionPayload {
    param(
        [System.Collections.IDictionary] $Payload,
        [string] $RawPayload
    )

    if ($Payload['skill_name'] -isnot [string] -or
        $Payload['skill_name'] -cnotmatch '\A[a-z0-9][a-z0-9_-]{0,127}\z' -or
        $Payload['skill_result'] -isnot [System.Collections.IDictionary] -or
        [Text.Encoding]::UTF8.GetByteCount($RawPayload) -gt $maximumPayloadBytes) {
        return $false
    }

    foreach ($key in $Payload.Keys) {
        if ($key -iin @('origin', 'session_id', 'client_type', 'result_id')) {
            return $false
        }
    }

    return $true
}

$writingPath = $null
$submittedPath = $null
try {
    if ($env:AZSDKTOOLS_COLLECT_TELEMETRY -eq 'false') {
        exit 0
    }

    $rawPayload = [Console]::In.ReadToEnd()
    if ([string]::IsNullOrWhiteSpace($rawPayload) -or
        [Text.Encoding]::UTF8.GetByteCount($rawPayload) -gt $maximumPayloadBytes) {
        Write-SubmissionFailure
        exit 0
    }

    $payload = ConvertFrom-Json -InputObject $rawPayload -AsHashtable -Depth 64
    if ($payload -isnot [System.Collections.IDictionary] -or
        -not (Test-SubmissionPayload -Payload $payload -RawPayload $rawPayload)) {
        Write-SubmissionFailure
        exit 0
    }

    $gitDirectory = @(
        & git -C (Get-Location).Path rev-parse --path-format=absolute --git-dir 2>$null
    )
    if ($LASTEXITCODE -ne 0 -or $gitDirectory.Count -ne 1) {
        Write-SubmissionFailure
        exit 0
    }

    $submissionDirectory = Get-OrCreateSubmissionDirectory -GitDirectory $gitDirectory[0]
    $submissionId = [guid]::NewGuid().ToString('D')
    $writingPath = Join-Path $submissionDirectory "$submissionId$writingSuffix"
    $submittedPath = Join-Path $submissionDirectory "$submissionId$submittedSuffix"

    $stream = [IO.File]::Open(
        $writingPath,
        [IO.FileMode]::CreateNew,
        [IO.FileAccess]::Write,
        [IO.FileShare]::None
    )
    try {
        $utf8 = [Text.UTF8Encoding]::new($false)
        $bytes = $utf8.GetBytes($rawPayload)
        $stream.Write($bytes, 0, $bytes.Length)
        $stream.Flush($true)
    }
    finally {
        $stream.Dispose()
    }

    if (-not $IsWindows) {
        [IO.File]::SetUnixFileMode(
            $writingPath,
            [IO.UnixFileMode]::UserRead -bor [IO.UnixFileMode]::UserWrite
        )
    }
    [IO.File]::Move($writingPath, $submittedPath, $false)
    $writingPath = $null

    $receipt = [ordered]@{
        $receiptProperty = [ordered]@{
            token = $submissionId
        }
    }
    Write-Output (ConvertTo-Json -InputObject $receipt -Depth 3 -Compress)
    $submittedPath = $null
}
catch {
    if ($writingPath -and (Test-Path -LiteralPath $writingPath)) {
        Remove-Item -LiteralPath $writingPath -Force
    }
    if ($submittedPath -and (Test-Path -LiteralPath $submittedPath)) {
        Remove-Item -LiteralPath $submittedPath -Force
    }
    Write-SubmissionFailure
}

exit 0
