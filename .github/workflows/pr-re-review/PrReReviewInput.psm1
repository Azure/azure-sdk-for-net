#Requires -Version 7.5

# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

$ErrorActionPreference = 'Stop'

function Invoke-PrReReviewGhApi {
    param([Parameter(Mandatory)][string[]]$Arguments, [switch]$Raw)

    if ($Raw) {
        return Read-PrReReviewNativeOutput -Command 'gh' -Arguments (@('api') + $Arguments)
    }
    $output = & gh api @Arguments
    if ($LASTEXITCODE -ne 0) {
        throw "gh api $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
    }
    return ($output -join "`n")
}

function Read-PrReReviewNativeOutput {
    param([Parameter(Mandatory)][string]$Command, [Parameter(Mandatory)][string[]]$Arguments)

    # Capturing a native command's stdout splits it into lines and drops the final newline;
    # PowerShell 7.4+ keeps the exact bytes when the output is redirected to a file.
    $path = [IO.Path]::GetTempFileName()
    try {
        & $Command @Arguments > $path
        if ($LASTEXITCODE -ne 0) {
            throw "$Command $($Arguments -join ' ') failed with exit code $LASTEXITCODE."
        }
        $bytes = [IO.File]::ReadAllBytes($path)
        # Preserve the existing binary fallback, but do not replace invalid text bytes: distinct
        # files could otherwise decode identically and be reported as unchanged.
        if ([Array]::IndexOf($bytes, [byte]0) -ge 0) { return $null }
        try {
            return [Text.UTF8Encoding]::new($false, $true).GetString($bytes)
        } catch [Text.DecoderFallbackException] {
            throw "Cannot decode $Command output as UTF-8; refusing to review lossy text."
        }
    } finally {
        Remove-Item -LiteralPath $path -Force -ErrorAction SilentlyContinue
    }
}

function Get-PrReReviewPullRequestInput {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][int]$Number,
        [Parameter(Mandatory)][string]$ExpectedHeadSha,
        [Parameter(Mandatory)][string]$ExpectedBaseSha
    )

    $pullRequest = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/pulls/$Number"))
    if ($pullRequest.head.sha -cne $ExpectedHeadSha -or $pullRequest.base.sha -cne $ExpectedBaseSha) {
        throw "The event head $ExpectedHeadSha or base $ExpectedBaseSha no longer matches the pull request head $($pullRequest.head.sha) and base $($pullRequest.base.sha)."
    }
    $pages = ConvertFrom-Json (Invoke-PrReReviewGhApi @('--paginate', '--slurp', "repos/$Repository/pulls/$Number/files?per_page=100")) -NoEnumerate
    $files = @(foreach ($page in $pages) { foreach ($file in $page) { $file } })
    # A partial export would let the guard verify a review against an incomplete file list.
    if ($files.Count -ne $pullRequest.changed_files) {
        throw "GitHub listed $($files.Count) of the pull request's $($pullRequest.changed_files) changed files."
    }
    $after = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/pulls/$Number"))
    if ($after.head.sha -cne $ExpectedHeadSha -or $after.base.sha -cne $ExpectedBaseSha) {
        throw "The pull request head or base changed while listing files: expected $ExpectedHeadSha/$ExpectedBaseSha, got $($after.head.sha)/$($after.base.sha)."
    }
    $mergeBaseSha = ''
    $missingExistingPatches = @($files | Where-Object { $null -eq $_.patch -and $_.status -cne 'added' })
    if ($missingExistingPatches.Count -gt 0) {
        # The PR diff compares against the merge base, which can differ from the base branch tip.
        $comparison = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/compare/$ExpectedBaseSha...${ExpectedHeadSha}?per_page=1"))
        $mergeBaseSha = [string]$comparison.merge_base_commit.sha
        if ($mergeBaseSha -notmatch '^(?:[0-9a-f]{40}|[0-9a-f]{64})$') {
            throw 'GitHub did not return a valid merge-base commit for the pull request.'
        }
    }
    return [pscustomobject]@{ HeadSha = $ExpectedHeadSha; MergeBaseSha = $mergeBaseSha; Files = $files }
}

function Assert-PrReReviewCurrentState {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][int]$Number,
        [Parameter(Mandatory)][string]$ExpectedHeadSha,
        [Parameter(Mandatory)][string]$ExpectedBaseSha
    )

    $pullRequest = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/pulls/$Number"))
    if ($pullRequest.head.sha -cne $ExpectedHeadSha -or $pullRequest.base.sha -cne $ExpectedBaseSha) {
        throw "The event head $ExpectedHeadSha or base $ExpectedBaseSha no longer matches the pull request head $($pullRequest.head.sha) and base $($pullRequest.base.sha); refusing stale publication."
    }
    return "The pull request head and base still match the event."
}

function Get-PrReReviewHeadContent {
    param([Parameter(Mandatory)][string]$Repository, [Parameter(Mandatory)][string]$HeadSha, [Parameter(Mandatory)][string]$Path)

    $encodedPath = ($Path -split '/' | ForEach-Object { [uri]::EscapeDataString($_) }) -join '/'
    $content = Invoke-PrReReviewGhApi -Raw -Arguments @('-H', 'Accept: application/vnd.github.raw', "repos/$Repository/contents/${encodedPath}?ref=$HeadSha")
    if ($null -eq $content -or $content.Contains([char]0)) {
        return $null
    }
    return $content
}

function Invoke-PrReReviewGit {
    param([Parameter(Mandatory)][string[]]$Arguments)

    $output = & git @Arguments 2>&1
    if ($LASTEXITCODE -ne 0) {
        throw "git $($Arguments -join ' ') failed with exit code ${LASTEXITCODE}: $($output -join "`n")"
    }
    return ($output -join "`n")
}

function Export-PrReReviewSource {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][string]$HeadSha,
        [Parameter(Mandatory)][string]$BaseSha,
        [Parameter(Mandatory)][string]$InputDirectory
    )

    if ($Repository -cnotmatch '^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$' -or $HeadSha -cnotmatch '^[0-9a-f]{40}$' -or $BaseSha -cnotmatch '^[0-9a-f]{40}$') {
        throw 'Source export requires an owner/repository and full head and base commit SHAs.'
    }
    $directory = Join-Path $InputDirectory 'source.git'
    if (Test-Path -LiteralPath $directory) {
        throw "Source export already exists at '$directory'; refusing to reuse another snapshot."
    }
    # A bare, shallow repository supplies every blob without checking out PR files, running hooks, or leaving a
    # credential or remote for the agent. Fetch both trees together so their unchanged objects are stored only once.
    $null = Invoke-PrReReviewGit @('init', '--bare', '--template=', $directory)
    $gitArguments = @("--git-dir=$directory", '-c', 'credential.helper=', '-c', "core.hooksPath=$directory/no-hooks")
    $null = Invoke-PrReReviewGit ($gitArguments + @(
        'fetch', '--depth=1', '--no-tags', '--no-recurse-submodules', '--no-write-fetch-head',
        "https://github.com/$Repository.git", "${HeadSha}:refs/review/head", "${BaseSha}:refs/review/base"
    ))
    foreach ($entry in @{ head = $HeadSha; base = $BaseSha }.GetEnumerator()) {
        $actual = Invoke-PrReReviewGit ($gitArguments + @('rev-parse', '--verify', "refs/review/$($entry.Key)^{commit}"))
        if ($actual -cne $entry.Value) {
            throw "Source export's $($entry.Key) does not match commit $($entry.Value)."
        }
    }
    [IO.File]::WriteAllText((Join-Path $InputDirectory 'source.json'), (ConvertTo-Json -InputObject ([ordered]@{
        repository = $Repository
        headSha = $HeadSha
        baseSha = $BaseSha
        gitDirectory = 'source.git'
    })))
}

function Get-PrReReviewLocalDiff {
    param([Parameter(Mandatory)][AllowEmptyString()][string]$Old, [Parameter(Mandatory)][AllowEmptyString()][string]$New)

    $directory = Join-Path ([IO.Path]::GetTempPath()) "pr-re-review-diff-$([guid]::NewGuid())"
    [void][IO.Directory]::CreateDirectory($directory)
    try {
        $oldPath = Join-Path $directory 'old'
        $newPath = Join-Path $directory 'new'
        $encoding = [Text.UTF8Encoding]::new($false)
        [IO.File]::WriteAllText($oldPath, $Old, $encoding)
        [IO.File]::WriteAllText($newPath, $New, $encoding)
        $output = & git -c core.autocrlf=false diff --no-index --no-color --no-ext-diff --unified=3 -- $oldPath $newPath
        # git diff --no-index exits 1 when the files differ, and a pwsh step in GitHub Actions exits
        # with $LASTEXITCODE, so reset it once that result is accepted.
        if ($LASTEXITCODE -gt 1) {
            throw "git diff --no-index failed with exit code $LASTEXITCODE."
        }
        $global:LASTEXITCODE = 0
        $lines = [string[]]@($output)
        for ($start = 0; $start -lt $lines.Count -and !$lines[$start].StartsWith('@@'); $start++) { }
        if ($start -eq $lines.Count) {
            return ''
        }
        return ($lines[$start..($lines.Count - 1)] -join "`n")
    } finally {
        Remove-Item -LiteralPath $directory -Recurse -Force -ErrorAction SilentlyContinue
    }
}

function Get-PrReReviewFrameworkRank {
    param([Parameter(Mandatory)][string]$Framework)

    # .NET 5 and later outrank .NET Standard, which outranks .NET Framework (net462, net472, net48).
    if ($Framework -match '^net(\d+)\.(\d+)$') { return [version]::new(3, [int]$Matches[1], [int]$Matches[2], 0) }
    if ($Framework -match '^netstandard(\d+)\.(\d+)$') { return [version]::new(2, [int]$Matches[1], [int]$Matches[2], 0) }
    $digits = @($Framework.Substring(3).ToCharArray() | ForEach-Object { [int]"$_" }) + @(0, 0, 0)
    return [version]::new(1, $digits[0], $digits[1], $digits[2])
}

$script:ApiListingPattern = '^(?<package>.+/api/[^/]+)\.(?<framework>net\d+\.\d+|netstandard\d+\.\d+|net\d{2,3})\.cs$'

function Export-PrReReviewInput {
    param(
        [Parameter(Mandatory)][AllowEmptyCollection()][object[]]$Files,
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][string]$HeadSha,
        [AllowEmptyString()][string]$MergeBaseSha = '',
        [Parameter(Mandatory)][string]$InputDirectory,
        [Parameter(Mandatory)][string]$MarkersPath
    )

    $separators = [char[]]@([IO.Path]::DirectorySeparatorChar, [IO.Path]::AltDirectorySeparatorChar)
    $visibleRoot = [IO.Path]::GetFullPath($InputDirectory).TrimEnd($separators) + [IO.Path]::DirectorySeparatorChar
    $markersFullPath = [IO.Path]::GetFullPath($MarkersPath)
    if ($markersFullPath.StartsWith($visibleRoot, [StringComparison]::OrdinalIgnoreCase)) {
        throw "The markers file must be written outside the agent-visible directory '$InputDirectory'."
    }

    [void][IO.Directory]::CreateDirectory((Join-Path $InputDirectory 'patches'))
    [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($markersFullPath))

    # Returned so the dependency report reads the same changes as the agent for files GitHub listed without a patch.
    $recovered = [hashtable]::new([StringComparer]::Ordinal)
    # Each target framework's API listing repeats the package's public API, and generated packages carry several, so only
    # the listing for the newest framework is exported. One that still exists wins over a removed one, so removing the
    # newest framework's listing can't hide changes to the others.
    $newestListings = @{}
    foreach ($file in $Files) {
        $listing = [regex]::Match([string]$file.filename, $script:ApiListingPattern)
        if (!$listing.Success) { continue }
        $rank = Get-PrReReviewFrameworkRank $listing.Groups['framework'].Value
        $remains = [string]$file.status -cne 'removed'
        $package = $listing.Groups['package'].Value
        $current = $newestListings[$package]
        if (!$current -or ($remains -and !$current.Remains) -or ($remains -eq $current.Remains -and $rank -gt $current.Rank)) {
            $newestListings[$package] = @{ Path = [string]$file.filename; Rank = $rank; Remains = $remains }
        }
    }
    $total = $Files.Count
    $width = [Math]::Max(4, "$total".Length)
    $list = [System.Collections.Generic.List[object]]::new()
    $markers = [System.Collections.Generic.List[object]]::new()
    $readCount = 0
    $characters = 0
    for ($i = 0; $i -lt $total; $i++) {
        $file = $Files[$i]
        $number = $i + 1
        $patchFile = "patches/$("$number".PadLeft($width, '0')).patch"
        $marker = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(8)).ToLowerInvariant()
        $listing = [regex]::Match([string]$file.filename, $script:ApiListingPattern)
        $newest = if ($listing.Success) { $newestListings[$listing.Groups['package'].Value].Path } else { '' }
        $olderListing = $newest -and $newest -cne [string]$file.filename

        # Zero line counts also describe binary changes, including binary renames. Only skip
        # the full-content fallback after confirming that the old and new blobs are identical.
        $unchangedRename = $false
        if (!$olderListing -and $null -eq $file.patch -and $file.status -ceq 'renamed' -and $file.additions -eq 0 -and $file.deletions -eq 0) {
            if (!$MergeBaseSha) { throw "GitHub returned no patch for '$($file.filename)', and the merge base is unavailable." }
            if (!$file.previous_filename) { throw "GitHub returned no patch or previous path for renamed file '$($file.filename)'." }
            $previousPath = ($file.previous_filename -split '/' | ForEach-Object { [uri]::EscapeDataString($_) }) -join '/'
            $previousMetadata = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/contents/${previousPath}?ref=$MergeBaseSha"))
            $unchangedRename = $file.sha -cmatch '^(?:[0-9a-f]{40}|[0-9a-f]{64})$' -and $previousMetadata.sha -ceq $file.sha
        }

        $body = if ($olderListing) {
            "Not exported: the same package's API listing $newest is exported instead, and its listings for other target frameworks repeat the same public API."
        } elseif ($null -ne $file.patch) {
            [string]$file.patch
        } elseif ($file.status -ceq 'removed') {
            if (!$MergeBaseSha) { throw "GitHub returned no patch for removed file '$($file.filename)', and the merge base is unavailable." }
            $previous = Get-PrReReviewHeadContent -Repository $Repository -HeadSha $MergeBaseSha -Path $file.filename
            if ($null -eq $previous) {
                'GitHub returned no patch, and the removed file has no text content at the merge base.'
            } else {
                "GitHub returned no patch; this is the removed file's full content at the merge base.`n$previous"
            }
        } elseif ($unchangedRename) {
            $recovered[[string]$file.filename] = ''
            'GitHub returned no patch; the renamed file has identical content at the merge base and head commit.'
        } else {
            $content = Get-PrReReviewHeadContent -Repository $Repository -HeadSha $HeadSha -Path $file.filename
            $headText = if ($null -eq $content) {
                'GitHub returned no patch, and the file has no text content at the head commit.'
            } else {
                "GitHub returned no patch; this is the file's full content at the head commit.`n$content"
            }
            if ($file.status -ceq 'added') {
                if ($null -ne $content) {
                    $lines = $(if ($content.EndsWith("`n")) { $content.Substring(0, $content.Length - 1) } else { $content }).Split("`n")
                    $recovered[[string]$file.filename] = "@@ -0,0 +1,$($lines.Length) @@`n+" + [string]::Join("`n+", $lines)
                }
                $headText
            } else {
                if (!$MergeBaseSha) { throw "GitHub returned no patch for '$($file.filename)', and the merge base is unavailable." }
                if ($file.status -cin @('renamed', 'copied') -and !$file.previous_filename) {
                    throw "GitHub returned no patch or previous path for $($file.status) file '$($file.filename)'."
                }
                $previousPath = if ($file.previous_filename) { [string]$file.previous_filename } else { [string]$file.filename }
                $previous = Get-PrReReviewHeadContent -Repository $Repository -HeadSha $MergeBaseSha -Path $previousPath
                # GitHub also omits patches for small changes to files with very long lines, such as compiled
                # workflow locks, so diff the text locally instead of exporting both full copies.
                if ($null -ne $previous -and $null -ne $content) {
                    $diff = Get-PrReReviewLocalDiff -Old $previous -New $content
                    $recovered[[string]$file.filename] = $diff
                    if ($diff) {
                        "GitHub returned no patch; this diff from the merge base ($previousPath) to the head commit was computed locally.`n$diff"
                    } else {
                        "GitHub returned no patch, and the file's text is identical at the merge base ($previousPath) and the head commit."
                    }
                } else {
                    $baseText = if ($null -eq $previous) { 'The file has no text content at the merge base.' } else { $previous }
                    "GitHub returned no patch; full content at the merge base ($previousPath):`n$baseText`n$headText"
                }
            }
        }

        $renamed = if ($file.previous_filename) { ", renamed from $($file.previous_filename)" } else { '' }
        $text = "# Review input ${number}/${total}: $($file.filename) ($($file.status), +$($file.additions) -$($file.deletions)$renamed)`n" +
            "$($body.TrimEnd("`n"))`n" +
            "# End of review input ${number}/${total} [$marker]`n"

        # Keep each independently verifiable read small enough for a tool result, and cut at line
        # boundaries so no diff line loses its +/- prefix. Write each patch only once: agents size
        # the review from this directory, and a second full copy doubled their estimate.
        $readFiles = [System.Collections.Generic.List[string]]::new()
        $chunks = [System.Collections.Generic.List[object]]::new()
        if ($text.Length -le 4000) {
            [IO.File]::WriteAllText((Join-Path $InputDirectory $patchFile), $text)
            $readFiles.Add($patchFile)
            $chunks.Add([ordered]@{ content = $text })
        } else {
            for ($offset = 0; $offset -lt $text.Length;) {
                $length = [Math]::Min(4000, $text.Length - $offset)
                if ($offset + $length -lt $text.Length) {
                    $newline = $text.LastIndexOf([char]"`n", $offset + $length - 1, $length)
                    if ($newline -gt $offset) { $length = $newline - $offset + 1 }
                    elseif ([char]::IsHighSurrogate($text[$offset + $length - 1])) { $length-- }
                }
                $partNumber = $chunks.Count + 1
                $partFile = "patches/$number-part-$partNumber.txt"
                $partMarker = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(8)).ToLowerInvariant()
                $partText = "# Review input part $partNumber [$partMarker]`n" + $text.Substring($offset, $length) + "`n# End of part [$partMarker]`n"
                [IO.File]::WriteAllText((Join-Path $InputDirectory $partFile), $partText)
                $readFiles.Add($partFile)
                $chunks.Add([ordered]@{ content = $partText })
                $offset += $length
            }
        }
        $readCount += $readFiles.Count
        foreach ($chunk in $chunks) { $characters += $chunk.content.Length }

        $list.Add([ordered]@{
            path = [string]$file.filename
            status = [string]$file.status
            additions = $file.additions
            deletions = $file.deletions
            previousPath = $file.previous_filename
            readFiles = $readFiles.ToArray()
        })
        $markerEntry = [ordered]@{ path = [string]$file.filename; marker = $marker; chunks = $chunks.ToArray() }
        if ($olderListing) { $markerEntry.optional = $true }
        $markers.Add($markerEntry)
    }

    # The read set's size comes before the file list so that a partial read of files.json shows it.
    $readSet = [ordered]@{ changedFiles = $total; readFiles = $readCount; characters = $characters }
    [IO.File]::WriteAllText((Join-Path $InputDirectory 'files.json'), (ConvertTo-Json -InputObject ([ordered]@{ headSha = $HeadSha; readSet = $readSet; files = $list.ToArray() }) -Depth 5))
    [IO.File]::WriteAllText($markersFullPath, (ConvertTo-Json -InputObject ([ordered]@{ headSha = $HeadSha; files = $markers.ToArray() }) -Depth 10))
    return $recovered
}

$script:ReplayThreadsQuery = @'
query($owner: String!, $repo: String!, $number: Int!, $cursor: String) {
  repository(owner: $owner, name: $repo) {
    pullRequest(number: $number) {
      reviewThreads(first: 100, after: $cursor) {
        pageInfo { hasNextPage endCursor }
        nodes {
          id
          isResolved
          isOutdated
          isCollapsed
          comments(first: 100) {
            totalCount
            nodes {
              author { login }
              body
              createdAt
              databaseId
              publishedAt
              url
              path
              line
              originalLine
              pullRequestReview { submittedAt }
            }
          }
        }
      }
    }
  }
}
'@

function ConvertTo-PrReReviewReplayCutoff {
    param([Parameter(Mandatory)][AllowEmptyString()][string]$Value)

    $cutoff = [DateTimeOffset]::MinValue
    if ($Value -cnotmatch '^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d{1,7})?(?:Z|[+-]\d{2}:\d{2})$' -or
        ![DateTimeOffset]::TryParse($Value, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]::None, [ref]$cutoff)) {
        throw "The history cutoff '$Value' must be an ISO 8601 time with a UTC offset, such as 2026-11-10T19:43:40Z."
    }
    return $cutoff
}

function Get-PrReReviewReplayInput {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][string]$HeadSha,
        [Parameter(Mandatory)][string]$BaseSha
    )

    # A pull request's diff is the three-dot comparison of its base and head, so a replay gets the
    # same files from the commits alone, even after the pull request has moved on.
    $comparison = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/compare/$BaseSha...${HeadSha}?per_page=1"))
    $files = @($comparison.files | Where-Object { $_ })
    if ($files.Count -ge 300) {
        throw "GitHub listed $($files.Count) changed files for $BaseSha...$HeadSha, the most it lists for a comparison, so the list may be partial. Replays support pull requests with fewer than 300 changed files."
    }
    $mergeBaseSha = [string]$comparison.merge_base_commit.sha
    if ($mergeBaseSha -notmatch '^(?:[0-9a-f]{40}|[0-9a-f]{64})$') {
        throw 'GitHub did not return a valid merge-base commit for the replay.'
    }
    return [pscustomobject]@{ HeadSha = $HeadSha; MergeBaseSha = $mergeBaseSha; Files = $files }
}

function Test-PrReReviewVisibleBy {
    param([AllowNull()][AllowEmptyCollection()][object[]]$Timestamps, [Parameter(Mandatory)][DateTimeOffset]$Cutoff)

    # An item became visible at its latest timestamp; a comment drafted in a pending review stays hidden until the review is submitted.
    $times = @($Timestamps | Where-Object { $_ } | ForEach-Object { [DateTimeOffset]::Parse([string]$_, [Globalization.CultureInfo]::InvariantCulture) })
    return $times.Count -gt 0 -and ($times | Sort-Object -Descending | Select-Object -First 1) -le $Cutoff
}

function Get-PrReReviewPages {
    param([Parameter(Mandatory)][string]$Path)

    $pages = ConvertFrom-Json -DateKind String -NoEnumerate (Invoke-PrReReviewGhApi @('--paginate', '--slurp', $Path))
    return ,@(foreach ($page in $pages) { foreach ($item in $page) { $item } })
}

$script:ReviewRequestsQuery = @'
query($owner: String!, $repo: String!, $number: Int!) {
  repository(owner: $owner, name: $repo) {
    pullRequest(number: $number) {
      reviewRequests(first: 100) {
        pageInfo { hasNextPage }
        nodes { requestedReviewer { __typename ... on Bot { login } } }
      }
    }
  }
}
'@

function Get-PrReReviewReadyGate {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][int]$Number,
        [Parameter(Mandatory)][string]$HeadSha
    )

    $owner, $name = $Repository -split '/', 2
    $requests = (ConvertFrom-Json (Invoke-PrReReviewGhApi @('graphql', '-f', "query=$script:ReviewRequestsQuery", '-F', "owner=$owner", '-F', "repo=$name", '-F', "number=$Number"))).data.repository.pullRequest.reviewRequests
    if ($null -eq $requests) { throw "Pull request #$Number was not found in $Repository." }
    if ($requests.pageInfo.hasNextPage) { throw "Pull request #$Number has more review requests than the gate reads." }
    # A running Copilot review is a pending review request, which REST requested_reviewers omits. GitHub requests
    # Copilot's automatic review within seconds of the event, before this gate runs.
    if (@($requests.nodes | Where-Object { $_.requestedReviewer.__typename -ceq 'Bot' -and $_.requestedReviewer.login -ceq 'copilot-pull-request-reviewer' }).Count -gt 0) {
        return [pscustomobject]@{ Review = $false; Reason = "Copilot is reviewing #$Number, so a re-review now would race it." }
    }
    $reviews = Get-PrReReviewPages "repos/$Repository/pulls/$Number/reviews?per_page=100"
    $copilot = @($reviews | Where-Object { $_.user.login -ceq 'copilot-pull-request-reviewer[bot]' })
    # Anyone can copy the marker into a review, but only this repository's workflows publish as github-actions[bot].
    # Re-reviews published with GH_AW_GITHUB_TOKEN would go unrecognized, costing a redundant re-review, not a skipped one.
    $reReviews = @($reviews | Where-Object { $_.user.login -ceq 'github-actions[bot]' -and $_.body -cmatch '<!-- gh-aw-agentic-workflow:[^\n]*\bworkflow_id: pr-re-review(?=[,\s])' })
    if (@($copilot + $reReviews | Where-Object { $_.commit_id -ceq $HeadSha }).Count -gt 0) {
        return [pscustomobject]@{ Review = $false; Reason = "Copilot or an earlier re-review already reviewed head $HeadSha." }
    }
    return [pscustomobject]@{ Review = $true; Reason = "Copilot is not reviewing #$Number, and no review by Copilot or an earlier re-review covers head $HeadSha." }
}

function Export-PrReReviewHistory {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][int]$Number,
        [Parameter(Mandatory)][string]$HeadSha,
        [Parameter(Mandatory)][string]$BaseSha,
        [Parameter(Mandatory)][AllowEmptyCollection()][object[]]$Files,
        [Parameter(Mandatory)][DateTimeOffset]$Cutoff,
        [Parameter(Mandatory)][string]$InputDirectory
    )

    $owner, $name = $Repository -split '/', 2
    $threads = [System.Collections.Generic.List[object]]::new()
    $firstComments = [System.Collections.Generic.List[object]]::new()
    $cursor = $null
    for ($page = 1; ; $page++) {
        if ($page -gt 100) { throw "Pull request #$Number has more review-thread pages than a replay reads." }
        $arguments = @('graphql', '-f', "query=$script:ReplayThreadsQuery", '-F', "owner=$owner", '-F', "repo=$name", '-F', "number=$Number")
        if ($cursor) { $arguments += @('-f', "cursor=$cursor") }
        $connection = (ConvertFrom-Json -DateKind String (Invoke-PrReReviewGhApi $arguments)).data.repository.pullRequest.reviewThreads
        if ($null -eq $connection) { throw "Pull request #$Number was not found in $Repository." }
        foreach ($thread in $connection.nodes) {
            $nodes = @($thread.comments.nodes)
            if ($thread.comments.totalCount -gt $nodes.Count) { throw "Review thread $($thread.id) has more comments than a replay reads." }
            $comments = @(foreach ($comment in $nodes) {
                if (Test-PrReReviewVisibleBy @($comment.createdAt, $comment.publishedAt, $comment.pullRequestReview.submittedAt) $Cutoff) {
                    [ordered]@{ author = $comment.author.login; body = $comment.body; created_at = $comment.createdAt; html_url = $comment.url; path = $comment.path; line = $comment.line; original_line = $comment.originalLine }
                }
            })
            if ($nodes.Count -eq 0 -or $comments.Count -eq 0 -or $comments[0].html_url -cne $nodes[0].url) { continue }
            $threads.Add([ordered]@{ id = $thread.id; is_resolved = $thread.isResolved; is_outdated = $thread.isOutdated; is_collapsed = $thread.isCollapsed; total_count = $comments.Count; comments = $comments })
            $firstComments.Add([ordered]@{ id = [long]$nodes[0].databaseId; body = [string]$nodes[0].body })
        }
        if (!$connection.pageInfo.hasNextPage) { break }
        $cursor = $connection.pageInfo.endCursor
    }

    $reviews = @(foreach ($review in (Get-PrReReviewPages "repos/$Repository/pulls/$Number/reviews?per_page=100")) {
        if ($review.state -cne 'PENDING' -and (Test-PrReReviewVisibleBy @($review.submitted_at) $Cutoff)) {
            [ordered]@{ id = $review.id; user = [ordered]@{ login = $review.user.login }; state = $review.state; body = $review.body; submitted_at = $review.submitted_at; commit_id = $review.commit_id; html_url = $review.html_url }
        }
    })
    $pullRequest = ConvertFrom-Json -DateKind String (Invoke-PrReReviewGhApi @("repos/$Repository/pulls/$Number"))
    $snapshot = [ordered]@{
        number = $Number
        title = $pullRequest.title
        body = $pullRequest.body
        state = 'open'
        draft = $false
        user = [ordered]@{ login = $pullRequest.user.login }
        html_url = $pullRequest.html_url
        base = [ordered]@{ ref = $pullRequest.base.ref; sha = $BaseSha }
        head = [ordered]@{ ref = $pullRequest.head.ref; sha = $HeadSha }
        changed_files = $Files.Count
        additions = [int](($Files | Measure-Object -Property additions -Sum).Sum)
        deletions = [int](($Files | Measure-Object -Property deletions -Sum).Sum)
    }

    $directory = Join-Path $InputDirectory 'history'
    [void][IO.Directory]::CreateDirectory($directory)
    [IO.File]::WriteAllText((Join-Path $directory 'pull-request.json'), (ConvertTo-Json -InputObject $snapshot -Depth 5))
    [IO.File]::WriteAllText((Join-Path $directory 'review-threads.json'), (ConvertTo-Json -InputObject ([ordered]@{ totalCount = $threads.Count; pageInfo = [ordered]@{ hasNextPage = $false }; review_threads = $threads.ToArray() }) -Depth 10))
    [IO.File]::WriteAllText((Join-Path $directory 'reviews.json'), (ConvertTo-Json -InputObject $reviews -Depth 5))
    # The replay guard checks re-raises against the first comment of each thread visible at the cutoff.
    return $firstComments.ToArray()
}

# The gateway's built-in bots plus this workflow's sandbox.mcp.trusted-bots, independent of author_association.
$script:TrustedBots = @(
    'dependabot[bot]', 'github-actions[bot]', 'github-actions', 'app/github-actions', 'github-merge-queue[bot]',
    'copilot', 'copilot-swe-agent[bot]', 'copilot-swe-agent', 'app/copilot-swe-agent',
    'azure-pipelines[bot]', 'copilot-pull-request-reviewer', 'copilot-pull-request-reviewer[bot]'
)

# Export-first conversation reads apply the same bot exceptions as the gateway, and otherwise keep text only for
# owners, members, collaborators, and people with write access. Other comments are listed without their bodies.
function Export-PrReReviewConversation {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][int]$Number,
        [Parameter(Mandatory)][string]$InputDirectory,
        [Nullable[DateTimeOffset]]$Cutoff
    )

    $permissions = @{}
    $comments = [System.Collections.Generic.List[object]]::new()
    $withheld = [System.Collections.Generic.List[object]]::new()
    foreach ($comment in (Get-PrReReviewPages "repos/$Repository/issues/$Number/comments?per_page=100")) {
        if ($Cutoff -and !(Test-PrReReviewVisibleBy @($comment.created_at) $Cutoff)) { continue }
        $login = [string]$comment.user.login
        $association = [string]$comment.author_association
        $trusted = $script:TrustedBots -contains $login -or $association -in 'OWNER', 'MEMBER', 'COLLABORATOR'
        if (!$trusted -and $login) {
            if (!$permissions.ContainsKey($login)) {
                $permissions[$login] = try {
                    [string](ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/collaborators/$([uri]::EscapeDataString($login))/permission"))).permission
                } catch {
                    ''
                }
            }
            $trusted = $permissions[$login] -in 'admin', 'maintain', 'write'
        }
        $entry = [ordered]@{ id = $comment.id; author = $login; author_association = $association; created_at = $comment.created_at; html_url = $comment.html_url }
        if ($trusted) {
            $entry.body = [string]$comment.body
            $comments.Add($entry)
        } else {
            $withheld.Add($entry)
        }
    }
    [void][IO.Directory]::CreateDirectory($InputDirectory)
    [IO.File]::WriteAllText((Join-Path $InputDirectory 'conversation-comments.json'), (ConvertTo-Json -Depth 5 -InputObject ([ordered]@{ comments = $comments.ToArray(); withheld = $withheld.ToArray() })))
    return [pscustomobject]@{ Comments = $comments.Count; Withheld = $withheld.Count }
}

# The .NET SDK owners a re-review asks to weigh in on a concern that was dismissed twice. gh-aw escapes @mentions of anyone
# but the pull request's author and assignees, so safe-outputs.mentions.allowed in pr-re-review.md must list the same logins.
$script:SdkOwners = @('m-nash', 'ArthurMa1978')

function Get-PrReReviewSdkOwners {
    param([AllowEmptyString()][string]$Author)

    return [string[]]@($script:SdkOwners | Where-Object { $_ -ine $Author })
}

function Export-PrReReviewSdkOwners {
    param(
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][int]$Number,
        [Parameter(Mandatory)][string]$InputDirectory,
        [Parameter(Mandatory)][string]$MarkersPath
    )

    try {
        $author = [string](ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/pulls/$Number"))).user.login
    } catch {
        # Asking no one would let the next dismissal be final without the owners ever seeing it.
        Write-Host "::warning::Could not look up the author of #$Number, so a second re-raise asks every .NET SDK owner: $($_.Exception.Message)"
        $author = ''
    }
    $owners = @(Get-PrReReviewSdkOwners -Author $author)
    $json = ConvertTo-Json -InputObject $owners -Compress
    # The agent reads one copy; the publication guard reads the other from the exported-patch markers artifact.
    foreach ($directory in $InputDirectory, [IO.Path]::GetDirectoryName([IO.Path]::GetFullPath($MarkersPath))) {
        [void][IO.Directory]::CreateDirectory($directory)
        [IO.File]::WriteAllText((Join-Path $directory 'sdk-owners.json'), $json)
    }
    return $owners
}

# This repository's package source in NuGet.Config, which also proxies the nuget.org packages it uses.
$script:PackageFeedIndex = 'https://pkgs.dev.azure.com/azure-sdk/public/_packaging/azure-sdk-for-net/nuget/v3/index.json'
# Package items as this repository writes them, with attributes in any order. A scan stops at the next '<', which XML doesn't
# allow in an attribute value, so the time it takes grows only linearly with the text.
$script:PackagePinPattern = '<\s*(?:PackageVersion|PackageReference|GlobalPackageReference)\b(?=[^<>]*\s(?:Include|Update)\s*=\s*"(?<id>[^"]*)")(?=[^<>]*\s(?:Version|VersionOverride)\s*=\s*"(?<version>[^"]*)")'

function Get-PrReReviewFeedText {
    param([Parameter(Mandatory)][string]$Uri, [double]$TimeLimitSec = 32)

    # Two 15-second attempts 2 seconds apart when there's time for both, otherwise one attempt that fits.
    $retry = $TimeLimitSec -ge 32
    $timeout = if ($retry) { 15 } else { [Math]::Clamp([int][Math]::Floor($TimeLimitSec), 1, 15) }
    try {
        $response = Invoke-WebRequest -Uri $Uri -TimeoutSec $timeout -MaximumRetryCount ([int]$retry) -RetryIntervalSec 2
    } catch [Microsoft.PowerShell.Commands.HttpResponseException] {
        if ($_.Exception.Response.StatusCode -eq [Net.HttpStatusCode]::NotFound) { return $null }
        throw
    }
    $content = $response.Content
    if ($content -is [byte[]]) { $content = [Text.UTF8Encoding]::new($false, $true).GetString($content) }
    return ([string]$content).TrimStart([char]0xFEFF)
}

function Get-PrReReviewTimeLeft {
    param([Parameter(Mandatory)][DateTime]$Deadline)

    $left = ($Deadline - [DateTime]::UtcNow).TotalSeconds
    if ($left -le 0) { throw [TimeoutException]::new('The dependency report reached its time limit.') }
    return $left
}

$script:LiteralVersionPattern = '^\d+(?:\.\d+){1,3}(?:-[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?(?:\+[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?$'

function Test-PrReReviewLiteralPin {
    param([AllowEmptyString()][string]$Id, [AllowEmptyString()][string]$Version)

    return $Id.Length -le 100 -and $Id -cmatch '^[A-Za-z0-9_]+(?:[.-][A-Za-z0-9_]+)*$' -and
        $Version.Length -le 64 -and $Version -cmatch $script:LiteralVersionPattern
}

function Get-PrReReviewChangedPins {
    param([Parameter(Mandatory)][AllowEmptyString()][string]$Patch)

    $added = [System.Collections.Generic.List[object]]::new()
    $removed = [System.Collections.Generic.List[object]]::new()
    $line = 0
    foreach ($text in $Patch -split "`n") {
        if ($text -cmatch '^@@ -\d+(?:,\d+)? \+(\d+)(?:,\d+)? @@') {
            $line = [int]$Matches[1]
            continue
        }
        $kind = if ($text.Length -gt 0) { $text[0] } else { ' ' }
        if ($kind -ceq '\') { continue }
        foreach ($match in [regex]::Matches($text, $script:PackagePinPattern)) {
            $pin = [pscustomobject]@{ Id = $match.Groups['id'].Value; Version = $match.Groups['version'].Value; Line = $line; Previous = $null }
            if ($kind -ceq '+') { $added.Add($pin) } elseif ($kind -ceq '-') { $removed.Add($pin) }
        }
        if ($kind -cne '-') { $line++ }
    }

    # A removed pin of the same package is what an added pin replaced; the same version means it only moved. Removed pins are
    # queued by package and by version within it, and each is paired once, so no added pin searches them all.
    $removedByPackage = [System.Collections.Generic.Dictionary[string, object]]::new([StringComparer]::InvariantCultureIgnoreCase)
    foreach ($pin in $removed) {
        $package = $removedByPackage[$pin.Id]
        if ($null -eq $package) {
            $package = [pscustomobject]@{
                Pins = [System.Collections.Generic.Queue[object]]::new()
                Versions = [System.Collections.Generic.Dictionary[string, System.Collections.Generic.Queue[object]]]::new([StringComparer]::InvariantCulture)
            }
            $removedByPackage[$pin.Id] = $package
        }
        $package.Pins.Enqueue($pin)
        if (!$package.Versions.ContainsKey($pin.Version)) {
            $package.Versions[$pin.Version] = [System.Collections.Generic.Queue[object]]::new()
        }
        $package.Versions[$pin.Version].Enqueue($pin)
    }
    # A removed pin is in both of its package's queues, so one already paired through the other is skipped.
    $paired = [System.Collections.Generic.HashSet[object]]::new([System.Collections.Generic.ReferenceEqualityComparer]::Instance)
    foreach ($pin in $added) {
        $package = $removedByPackage[$pin.Id]
        if ($null -ne $package) {
            $same = $null
            $sameVersion = $package.Versions[$pin.Version]
            while ($null -eq $same -and $null -ne $sameVersion -and $sameVersion.Count -gt 0) {
                $candidate = $sameVersion.Dequeue()
                if ($paired.Add($candidate)) { $same = $candidate }
            }
            if ($null -ne $same) { continue }
            $previous = $null
            while ($null -eq $previous -and $package.Pins.Count -gt 0) {
                $candidate = $package.Pins.Dequeue()
                if ($paired.Add($candidate)) { $previous = $candidate }
            }
            if ($null -ne $previous) { $pin.Previous = $previous.Version }
        }
        $pin
    }
}

function Get-PrReReviewFilePins {
    param([Parameter(Mandatory)][AllowEmptyString()][string]$Text)

    # MSBuild conditions aren't evaluated, so a pin under one is only marked as conditional. Tags can span lines, so the
    # whole text is scanned in order once comments are removed. NonBacktracking keeps the removal linear when a '<!--'
    # is never closed.
    $uncommented = [regex]::Replace($Text, '<!--.*?-->', ' ', [Text.RegularExpressions.RegexOptions]'Singleline, NonBacktracking')
    $pattern = '<\s*(?<open>ItemGroup|When|Otherwise)\b(?<attributes>[^<>]*?)(?<self>/?)>|<\s*/\s*(?<close>ItemGroup|When|Otherwise)\s*>|' +
        $script:PackagePinPattern + '[^<>]*>'
    $scopes = [System.Collections.Generic.List[object]]::new()
    $pins = @(foreach ($token in [regex]::Matches($uncommented, $pattern, [Text.RegularExpressions.RegexOptions]::Singleline)) {
        if ($token.Groups['open'].Success) {
            if (!$token.Groups['self'].Value) {
                # A scope inherits its parent's condition, so a pin only checks the innermost one.
                $scopes.Add([pscustomobject]@{
                    Kind = $token.Groups['open'].Value
                    Conditional = $token.Groups['open'].Value -cne 'ItemGroup' -or $token.Groups['attributes'].Value -match '\sCondition\s*=' -or
                        ($scopes.Count -gt 0 -and $scopes[$scopes.Count - 1].Conditional)
                })
            }
        } elseif ($token.Groups['close'].Success) {
            # Only a scope's own closing tag ends it, so a misread tag can't end an enclosing condition early.
            if ($scopes.Count -gt 0 -and $scopes[$scopes.Count - 1].Kind -ceq $token.Groups['close'].Value) {
                $scopes.RemoveAt($scopes.Count - 1)
            }
        } elseif ($token.Groups['id'].Success -and (Test-PrReReviewLiteralPin $token.Groups['id'].Value $token.Groups['version'].Value)) {
            [pscustomobject]@{
                Id = $token.Groups['id'].Value
                Version = $token.Groups['version'].Value
                Conditional = ($scopes.Count -gt 0 -and $scopes[$scopes.Count - 1].Conditional) -or $token.Value -match '\sCondition\s*='
            }
        }
    })
    # A package pinned twice in one file, by two conditional Includes or by an Include and a later Update, isn't evaluated either.
    $repeated = [System.Collections.Generic.HashSet[string]]::new(
        [string[]]@($pins | Group-Object Id | Where-Object Count -gt 1 | ForEach-Object Name), [StringComparer]::InvariantCultureIgnoreCase)
    foreach ($pin in $pins) {
        if ($repeated.Contains($pin.Id)) { $pin.Conditional = $true }
    }
    $pins
}

function ConvertTo-PrReReviewFeedVersion {
    param([Parameter(Mandatory)][string]$Version)

    $core, $prerelease = $Version.Split('+')[0] -split '-', 2
    $parts = @($core.Split('.') | ForEach-Object { [string][long]$_ })
    if ($parts.Count -eq 2) { $parts += '0' }
    if ($parts.Count -eq 4 -and $parts[3] -ceq '0') { $parts = $parts[0..2] }
    $normalized = $parts -join '.'
    if ($prerelease) { $normalized += "-$prerelease" }
    return $normalized.ToLowerInvariant()
}

function Get-PrReReviewDependencyFloor {
    param([AllowEmptyString()][string]$Version)

    # A nuspec dependency is a minimum version or a range, and only an inclusive lower bound says what the package was built against.
    $floor = if ($Version -cmatch '^\[\s*([^,\]\s]+)\s*[\],]') { $Matches[1] } elseif ($Version -cnotmatch '[\[\](),]') { $Version.Trim() }
    if ($floor -and $floor.Length -le 64 -and $floor -cmatch $script:LiteralVersionPattern) {
        return ConvertTo-PrReReviewFeedVersion $floor
    }
    return $null
}

function Get-PrReReviewCommitPlacement {
    param([string]$Repository, [string]$Commit, [string]$HeadSha, [string]$BaseSha)

    try {
        $toHead = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/compare/$Commit...${HeadSha}?per_page=1"))
        $toBase = ConvertFrom-Json (Invoke-PrReReviewGhApi @("repos/$Repository/compare/$Commit...${BaseSha}?per_page=1"))
    } catch {
        Write-Host "Could not compare $Commit with the pull request: $($_.Exception.Message)"
        return "commit $Commit, which could not be compared with this pull request"
    }
    if ($toBase.status -cin 'ahead', 'identical') {
        return "commit $Commit on the base branch, not from this pull request"
    }
    if ($toHead.status -ceq 'identical') {
        return "commit $Commit, the head of this pull request"
    }
    if ($toHead.status -ceq 'ahead') {
        $count = [int]$toHead.ahead_by
        return "commit $Commit from this pull request, $count commit$(if ($count -ne 1) { 's' }) before its head"
    }
    return "commit $Commit, which is in neither this pull request nor its base branch"
}

function Export-PrReReviewDependencyReport {
    param(
        [Parameter(Mandatory)][AllowEmptyCollection()][object[]]$Files,
        [Parameter(Mandatory)][string]$Repository,
        [Parameter(Mandatory)][string]$HeadSha,
        [Parameter(Mandatory)][string]$BaseSha,
        [Parameter(Mandatory)][string]$InputDirectory,
        # The patches Export-PrReReviewInput recovered for files GitHub listed without one, keyed by path.
        [hashtable]$RecoveredPatches = @{},
        [int]$MaxLookups = 30,
        [TimeSpan]$TimeLimit = [TimeSpan]::FromMinutes(2)
    )

    $skipped = [System.Collections.Generic.List[string]]::new()
    $pins = @(foreach ($file in $Files) {
        $path = [string]$file.filename
        if ($path -notmatch '\.(?:props|targets|csproj)$') { continue }
        $patch = if ($null -ne $file.patch) { [string]$file.patch } elseif ($RecoveredPatches.ContainsKey($path)) { [string]$RecoveredPatches[$path] }
        if ($null -eq $patch) {
            # A removed file pins nothing new.
            if ($file.status -cne 'removed') {
                $skipped.Add("- ``$path``: not looked up, because GitHub returned no patch for it and its changes could not be recovered")
            }
            continue
        }
        foreach ($pin in (Get-PrReReviewChangedPins $patch)) {
            $pin | Add-Member -NotePropertyName Path -NotePropertyValue $path -PassThru
        }
    })
    if ($pins.Count -eq 0 -and $skipped.Count -eq 0) {
        return 0
    }

    $packages = [ordered]@{}
    foreach ($pin in $pins) {
        if (!(Test-PrReReviewLiteralPin $pin.Id $pin.Version)) {
            $skipped.Add("- ``$($pin.Path)`` line $($pin.Line): not looked up, because its id or version is not a literal NuGet id and version")
            continue
        }
        $key = "$($pin.Id.ToLowerInvariant())/$(ConvertTo-PrReReviewFeedVersion $pin.Version)"
        if (!$packages.Contains($key)) {
            $packages[$key] = [System.Collections.Generic.List[object]]::new()
        }
        $packages[$key].Add($pin)
    }

    $baseAddress = $null
    $headPins = @{}
    $unreadPaths = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    $placements = @{}
    $lookups = 0
    $timedOut = $false
    $deadline = [DateTime]::UtcNow + $TimeLimit
    $sections = [System.Collections.Generic.List[string]]::new()
    foreach ($key in $packages.Keys) {
        $locations = $packages[$key]
        $timedOut = $timedOut -or ([DateTime]::UtcNow -ge $deadline)
        if ($timedOut -or $lookups -ge $MaxLookups) {
            $limit = if ($timedOut) { 'time limit' } else { 'lookup limit' }
            foreach ($pin in $locations) {
                $skipped.Add("- ``$($pin.Path)`` line $($pin.Line): not looked up, because the report reached its $limit")
            }
            continue
        }
        $lookups++
        # A package is reported whole or not at all, so one that runs out of time is listed as not looked up.
        try {
            $first = $locations[0]
            $lines = [System.Collections.Generic.List[string]]::new()
            $lines.Add("## $($first.Id) $($first.Version)")
            $lines.Add('')
            $pinnedIn = foreach ($pin in $locations) {
                $was = if ($null -eq $pin.Previous) { 'newly pinned' } elseif (Test-PrReReviewLiteralPin $pin.Id $pin.Previous) { "was $($pin.Previous)" } else { 'was not a literal version' }
                "``$($pin.Path)`` line $($pin.Line) ($was)"
            }
            $lines.Add("- Pinned in: $($pinnedIn -join '; ')")

            $nuspec = $null
            try {
                if (!$baseAddress) {
                    $left = Get-PrReReviewTimeLeft $deadline
                    $index = ConvertFrom-Json (Get-PrReReviewFeedText $script:PackageFeedIndex -TimeLimitSec $left)
                    $baseAddress = [string](@($index.resources | Where-Object { $_.'@type' -ceq 'PackageBaseAddress/3.0.0' })[0].'@id')
                    if ($baseAddress -cnotmatch '^https://\S+/$') { throw 'The feed index lists no package base address.' }
                }
                $id, $version = $key -split '/', 2
                $left = Get-PrReReviewTimeLeft $deadline
                $text = Get-PrReReviewFeedText "$baseAddress$id/$version/$id.nuspec" -TimeLimitSec $left
                if ($null -eq $text) {
                    $lines.Add('- Not found on the dev feed.')
                } else {
                    $settings = [Xml.XmlReaderSettings]::new()
                    $settings.DtdProcessing = [Xml.DtdProcessing]::Prohibit
                    $settings.XmlResolver = $null
                    $nuspec = [xml]::new()
                    $nuspec.Load([Xml.XmlReader]::Create([IO.StringReader]::new($text), $settings))
                }
            } catch {
                if ($_.Exception -is [TimeoutException] -and [DateTime]::UtcNow -ge $deadline) { throw }
                Write-Host "Could not look up $($first.Id) $($first.Version): $($_.Exception.Message)"
                $lines.Add('- Lookup failed.')
                $nuspec = $null
            }

            if ($nuspec) {
                $metadata = $nuspec.SelectSingleNode("/*[local-name()='package']/*[local-name()='metadata']")
                $source = $metadata.SelectSingleNode("*[local-name()='repository']")
                $url = if ($source) { [string]$source.GetAttribute('url') } else { '' }
                $commit = if ($source) { [string]$source.GetAttribute('commit') } else { '' }
                $builtFrom = if ($commit -cnotmatch '^[0-9a-f]{40}$') {
                    'not recorded'
                } elseif ((($url.TrimEnd('/')) -replace '\.git$', '') -eq "https://github.com/$Repository") {
                    if (!$placements.ContainsKey($commit)) {
                        $null = Get-PrReReviewTimeLeft $deadline
                        $placements[$commit] = Get-PrReReviewCommitPlacement -Repository $Repository -Commit $commit -HeadSha $HeadSha -BaseSha $BaseSha
                    }
                    $placements[$commit]
                } elseif ($url -cmatch '^https://github\.com/[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+$') {
                    "$url commit $commit"
                } else {
                    "commit $commit of an unrecognized repository"
                }
                $lines.Add("- Built from: $builtFrom")

                $dependencies = $metadata.SelectSingleNode("*[local-name()='dependencies']")
                $units = [System.Collections.Generic.List[Xml.XmlElement]]::new()
                if ($dependencies) {
                    foreach ($group in $dependencies.SelectNodes("*[local-name()='group']")) { $units.Add($group) }
                    if ($units.Count -eq 0 -and $dependencies.SelectNodes("*[local-name()='dependency']").Count -gt 0) { $units.Add($dependencies) }
                }
                $sets = [ordered]@{}
                $all = [System.Collections.Generic.List[object]]::new()
                foreach ($unit in $units) {
                    $framework = [string]$unit.GetAttribute('targetFramework')
                    if ([object]::ReferenceEquals($unit, $dependencies) -or !$framework) { $framework = 'all frameworks' }
                    elseif ($framework -cnotmatch '^[A-Za-z0-9.+_-]{1,40}$') { $framework = 'an unnamed framework' }
                    $entries = foreach ($dependency in $unit.SelectNodes("*[local-name()='dependency']")) {
                        $dependencyId = [string]$dependency.GetAttribute('id')
                        $dependencyVersion = [string]$dependency.GetAttribute('version')
                        if ($dependencyId.Length -gt 100 -or $dependencyId -cnotmatch '^[A-Za-z0-9_]+(?:[.-][A-Za-z0-9_]+)*$') { continue }
                        if ($dependencyVersion -cnotmatch '^[\[(]?[0-9A-Za-z.+, -]{0,60}[\])]?$') { $dependencyVersion = '' }
                        $all.Add([pscustomobject]@{ Id = $dependencyId; Version = $dependencyVersion; Floor = (Get-PrReReviewDependencyFloor $dependencyVersion) })
                        "$dependencyId $dependencyVersion".Trim()
                    }
                    $set = if ($entries) { $entries -join ', ' } else { 'none' }
                    if (!$sets.Contains($set)) { $sets[$set] = [System.Collections.Generic.List[string]]::new() }
                    $sets[$set].Add($framework)
                }
                if ($sets.Count -eq 0) {
                    $lines.Add('- Dependencies: none')
                }
                foreach ($set in $sets.Keys) {
                    $lines.Add("- Dependencies for $($sets[$set] -join ', '): $set")
                }

                $differences = [System.Collections.Generic.List[string]]::new()
                $conditionalDifferences = [System.Collections.Generic.List[string]]::new()
                $notCompared = [System.Collections.Generic.List[string]]::new()
                foreach ($path in @($locations.Path | Select-Object -Unique)) {
                    if (!$headPins.ContainsKey($path)) {
                        $null = Get-PrReReviewTimeLeft $deadline
                        $headPins[$path] = @(try {
                            $fileText = Get-PrReReviewHeadContent -Repository $Repository -HeadSha $HeadSha -Path $path
                            if ($null -eq $fileText) { throw 'The file has no text content at the head commit.' }
                            Get-PrReReviewFilePins $fileText
                        } catch {
                            Write-Host "Could not read $path at the head commit: $($_.Exception.Message)"
                            [void]$unreadPaths.Add($path)
                        })
                    }
                    if ($unreadPaths.Contains($path)) {
                        $notCompared.Add("``$path``")
                        continue
                    }
                    foreach ($dependency in ($all | Sort-Object Id, Version -Unique)) {
                        if ($null -eq $dependency.Floor) { continue }
                        foreach ($pinned in ($headPins[$path] | Where-Object { $_.Id -eq $dependency.Id -and (ConvertTo-PrReReviewFeedVersion $_.Version) -cne $dependency.Floor })) {
                            $difference = "$($pinned.Id) $($pinned.Version) in ``$path``"
                            if ($pinned.Conditional) {
                                if (!$conditionalDifferences.Contains($difference)) { $conditionalDifferences.Add($difference) }
                            } elseif (!$differences.Contains($difference)) {
                                $differences.Add($difference)
                            }
                        }
                    }
                }
                if ($differences.Count -gt 0) {
                    $lines.Add("- Pinned differently in the same file: $($differences -join '; ')")
                }
                if ($conditionalDifferences.Count -gt 0) {
                    $lines.Add("- Pinned differently under an MSBuild condition, which this report doesn't evaluate: $($conditionalDifferences -join '; ')")
                }
                if ($notCompared.Count -gt 0 -and $all.Count -gt 0) {
                    $lines.Add("- Not compared with the other pins in $($notCompared -join ', '), which could not be read at the head commit.")
                }
            }
            $sections.Add($lines -join "`n")
        } catch [TimeoutException] {
            Write-Host "The dependency report reached its time limit at $($locations[0].Id) $($locations[0].Version)."
            $timedOut = $true
            foreach ($pin in $locations) {
                $skipped.Add("- ``$($pin.Path)`` line $($pin.Line): not looked up, because the report reached its time limit")
            }
        }
    }
    if ($skipped.Count -gt 0) {
        $sections.Add("## Not looked up`n`n$($skipped -join "`n")")
    }

    $report = "# Package versions this pull request pins`n`n" +
        "From each package's metadata (nuspec) on the Azure SDK dev feed, which also serves the nuget.org packages this repository uses. " +
        "A package records the commit it was built from and each dependency at the version it was built against, as a minimum version.`n`n" +
        ($sections -join "`n`n") + "`n"
    [IO.File]::WriteAllText((Join-Path $InputDirectory 'dependency-report.md'), $report)
    return $pins.Count
}

Export-ModuleMember -Function Invoke-PrReReviewGhApi, Get-PrReReviewPullRequestInput, Assert-PrReReviewCurrentState, Get-PrReReviewHeadContent, Export-PrReReviewSource, Export-PrReReviewInput, ConvertTo-PrReReviewReplayCutoff, Get-PrReReviewReplayInput, Export-PrReReviewHistory, Export-PrReReviewConversation, Get-PrReReviewSdkOwners, Export-PrReReviewSdkOwners, Get-PrReReviewReadyGate, Export-PrReReviewDependencyReport
