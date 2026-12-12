#Requires -Version 7.0
[CmdletBinding()]
param(
    [Parameter(Mandatory)] [string] $RepoRoot,
    [Parameter(Mandatory)] [string] $Branch,
    [Parameter(Mandatory)] [string] $Version,
    [string] $RepoOwner = 'Azure',
    [string] $RepoName = 'azure-sdk-for-net',
    [Parameter(Mandatory)] [bool] $Failed,
    [Parameter(Mandatory)] [string] $AuthToken,
    [string] $ApiBaseUrl = 'https://api.github.com'
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
if ($Branch -cnotmatch '^[A-Za-z0-9._/-]+$' -or $Branch -match '(^|/)\.{1,2}(/|$)') { throw 'Invalid branch name.' }
if ($RepoOwner -cnotmatch '^[A-Za-z0-9_.-]+$' -or $RepoName -cnotmatch '^[A-Za-z0-9_.-]+$') { throw 'Invalid repository identifier.' }

$prefix = if ($Failed) { 'Failed: ' } else { '' }
$normalTitle = "Update provisioning generator branded dependency to $Version"
$title = "${prefix}${normalTitle}"
$failedTitle = "Failed: $normalTitle"
$repoApi = "$($ApiBaseUrl.TrimEnd('/'))/repos/$RepoOwner/$RepoName"
$headers = @{
    Authorization = "Bearer $AuthToken"
    Accept = 'application/vnd.github+json'
    'X-GitHub-Api-Version' = '2022-11-28'
}

function Get-StagedBlobBytes([string] $Repo, [string] $Path) {
    $psi = [System.Diagnostics.ProcessStartInfo]::new('git')
    $psi.WorkingDirectory = $Repo
    $psi.UseShellExecute = $false
    $psi.RedirectStandardOutput = $true
    $psi.RedirectStandardError = $true
    $psi.ArgumentList.Add('cat-file')
    $psi.ArgumentList.Add('blob')
    $psi.ArgumentList.Add(":$Path")
    $process = [System.Diagnostics.Process]::Start($psi)
    try {
        $stderrTask = $process.StandardError.ReadToEndAsync()
        $buffer = [System.IO.MemoryStream]::new()
        try {
            $process.StandardOutput.BaseStream.CopyTo($buffer)
            $process.WaitForExit()
            $null = $stderrTask.GetAwaiter().GetResult()
            if ($process.ExitCode -ne 0) { throw "Failed to read staged blob for $Path." }
            return ,$buffer.ToArray()
        } finally { $buffer.Dispose() }
    } finally { $process.Dispose() }
}

Push-Location $RepoRoot
try {
    git diff --cached --quiet --exit-code
    if ($LASTEXITCODE -eq 0) { Write-Host 'No staged update to push.'; return }
    if ($LASTEXITCODE -ne 1) { throw 'Failed to inspect staged changes.' }

    $base = git rev-parse HEAD
    if ($LASTEXITCODE -ne 0 -or $base -cnotmatch '^[0-9a-f]{40}$') { throw 'Failed to identify the update base.' }
    $baseTree = git rev-parse "${base}^{tree}"
    if ($LASTEXITCODE -ne 0 -or $baseTree -cnotmatch '^[0-9a-f]{40}$') { throw 'Failed to identify the base tree.' }
    $expectedTree = git write-tree
    if ($LASTEXITCODE -ne 0 -or $expectedTree -cnotmatch '^[0-9a-f]{40}$') { throw 'Failed to compute the staged tree.' }

    $treeEntries = [System.Collections.Generic.List[object]]::new()
    $rawPath = Join-Path ([System.IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString())
    try {
        git -c core.quotePath=false diff --cached --raw --no-abbrev --no-renames -z "--output=$rawPath"
        if ($LASTEXITCODE -ne 0) { throw 'Failed to inspect staged entries.' }
        $raw = [System.Text.UTF8Encoding]::new($false, $true).GetString([System.IO.File]::ReadAllBytes($rawPath))
        $parts = $raw.Split([char]0, [System.StringSplitOptions]::RemoveEmptyEntries)
        if ($parts.Count % 2 -ne 0) { throw 'Invalid staged update metadata.' }
        for ($i = 0; $i -lt $parts.Count; $i += 2) {
            $header = $parts[$i]
            $path = $parts[$i + 1]
            if ($header -cnotmatch '^:(000000|100644) (000000|100644) [0-9a-f]{40} ([0-9a-f]{40}) ([AMD])$') {
                throw 'Invalid staged entry metadata.'
            }
            $newSha = $Matches[3]
            $status = $Matches[4]
            if ($status -ceq 'D') {
                $treeEntries.Add([ordered]@{ path = $path; mode = '100644'; type = 'blob'; sha = $null })
                continue
            }
            $bytes = Get-StagedBlobBytes $RepoRoot $path
            $blobBody = @{
                content = [Convert]::ToBase64String($bytes)
                encoding = 'base64'
            } | ConvertTo-Json -Compress
            $blob = Invoke-RestMethod -Method Post -Uri "$repoApi/git/blobs" -Headers $headers -ContentType 'application/json' -Body $blobBody
            if (-not $blob -or $blob.sha -cne $newSha) {
                throw "Uploaded blob SHA mismatch for $path."
            }
            $treeEntries.Add([ordered]@{ path = $path; mode = '100644'; type = 'blob'; sha = $blob.sha })
        }
    } finally { Remove-Item -LiteralPath $rawPath -Force -ErrorAction SilentlyContinue }

    $treeBody = @{
        base_tree = $baseTree
        tree = @($treeEntries)
    } | ConvertTo-Json -Depth 10 -Compress
    $tree = Invoke-RestMethod -Method Post -Uri "$repoApi/git/trees" -Headers $headers -ContentType 'application/json' -Body $treeBody
    if (-not $tree -or $tree.sha -cne $expectedTree) {
        throw 'Created tree SHA does not match the validated staged tree.'
    }

    $commitBody = @{
        message = $title
        tree = $tree.sha
        parents = @($base)
        author = @{
            name = 'azure-sdk'
            email = 'azuresdk@microsoft.com'
        }
    } | ConvertTo-Json -Depth 10 -Compress
    $commit = Invoke-RestMethod -Method Post -Uri "$repoApi/git/commits" -Headers $headers -ContentType 'application/json' -Body $commitBody
    if (-not $commit -or $commit.sha -cnotmatch '^[0-9a-f]{40}$') {
        throw 'Failed to create the update commit.'
    }

    # POST /git/refs is atomic create-only: it never overwrites an existing branch.
    $ref = "refs/heads/$Branch"
    $refBody = @{
        ref = $ref
        sha = $commit.sha
    } | ConvertTo-Json -Compress
    try {
        $createdRef = Invoke-RestMethod -Method Post -Uri "$repoApi/git/refs" -Headers $headers -ContentType 'application/json' -Body $refBody
        if (-not $createdRef -or $createdRef.ref -cne $ref -or $createdRef.object.sha -cne $commit.sha) {
            throw 'Created reference does not match the published commit.'
        }
        Write-Host '##vso[task.setvariable variable=HasChanges]true'
        Write-Host "##vso[task.setvariable variable=publishedCommit]$($commit.sha)"
        return
    } catch {
        $createError = $_
    }

    # A competing attempt may have created the branch since preflight. Reuse its
    # exact commit; never reapply our changes or overwrite the remote branch.
    try {
        $existingRef = Invoke-RestMethod -Method Get -Uri "$repoApi/git/ref/heads/$Branch" -Headers $headers
    } catch {
        throw $createError
    }
    # GitHub returns an array of prefix-matching refs when the exact branch does not exist.
    $matchedRef = @($existingRef | Where-Object { $_.ref -ceq $ref }) | Select-Object -First 1
    if (-not $matchedRef) { throw $createError }
    $reusedCommit = $matchedRef.object.sha
    if ($reusedCommit -cnotmatch '^[0-9a-f]{40}$') { throw 'Failed to identify the competing update commit.' }
    $existingCommit = Invoke-RestMethod -Method Get -Uri "$repoApi/git/commits/$reusedCommit" -Headers $headers
    if (-not $existingCommit -or $null -eq $existingCommit.message) { throw 'Failed to read the competing update commit.' }
    $subject = ($existingCommit.message -split "`r?`n", 2)[0]
    git reset --hard $base
    if ($LASTEXITCODE -ne 0) { throw 'Failed to discard the local competing update.' }
    Write-Host '##vso[task.setvariable variable=HasChanges]false'
    Write-Host '##vso[task.setvariable variable=ReuseExistingDependencyPR]true'
    Write-Host "##vso[task.setvariable variable=reusedCommit]$reusedCommit"
    $remoteFailed = ($subject -eq $failedTitle).ToString().ToLowerInvariant()
    Write-Host "##vso[task.setvariable variable=ProvisioningDependencyFailed]$remoteFailed"
} finally {
    Pop-Location
}
