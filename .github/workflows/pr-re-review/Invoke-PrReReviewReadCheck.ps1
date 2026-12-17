#Requires -Version 7.5

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

# Backs the agent's check_read_coverage tool, which runs on the runner, outside the agent's sandbox. The workflow stages
# this script with the guard module and the exported-patch markers in a folder the sandbox doesn't mount.
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'PrReReviewGuard.psm1')

$state = $env:AGENT_SESSION_STATE
$logs = @(if ($state -and [IO.Directory]::Exists($state)) { [IO.Directory]::GetFiles($state, 'events.jsonl', [IO.SearchOption]::AllDirectories) })
if ($logs.Count -eq 0) {
    return 'check_read_coverage could not find this run''s tool log, so it cannot tell which parts are unread. Reconcile every readFiles entry yourself, as Step 4 describes.'
}

$coverage = Get-PrReReviewUnreadParts -MarkersPath (Join-Path $PSScriptRoot 'markers.json') -SessionLogPaths $logs
$parts = @(foreach ($entry in $coverage.Unread) { $entry.Parts })
if ($parts.Count -eq 0) {
    return "Every exported part of the $($coverage.Total) changed files appears complete in a successful tool result."
}

# gh-aw hands the agent a file path instead of the text when a tool's output exceeds 500 characters, so list as many
# parts as fit; the agent calls again for the rest.
$files = @($coverage.Unread).Count
$text = "$($parts.Count) exported part$(if ($parts.Count -ne 1) { 's' }) of $files changed file$(if ($files -ne 1) { 's' }) never appeared complete in one successful tool result. Read each with plain cat, then call check_read_coverage again:"
$budget = 499 - " (and $($parts.Count) more)".Length
$listed = 0
while ($listed -lt $parts.Count -and $text.Length + 1 + $parts[$listed].Length -le $budget) {
    $text += " $($parts[$listed])"
    $listed++
}
if ($listed -lt $parts.Count) { $text += " (and $($parts.Count - $listed) more)" }
return $text
