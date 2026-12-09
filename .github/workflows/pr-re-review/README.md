# Replaying a re-review

`pr-re-review.md` can replay an earlier re-review against the same commits and the review history that run saw. Use a replay to measure a change to the workflow, its prompt, or these helpers before it ships, by comparing what the replay finds with what the original run found.

## Start a replay

```powershell
gh workflow run pr-re-review.lock.yml --repo Azure/azure-sdk-for-net --ref <branch> `
  -f pull_request=64619 `
  -f head_sha=1a08b1c4cdac75614ce0052936c303b6216aba14 `
  -f base_sha=d367aa2a5525241d3792b9e9885e4db37d2f4c5a `
  -f history_cutoff=2026-11-10T19:03:22Z
```

- `--ref` selects the workflow and helpers to test. A replay runs that branch's prompt and helpers, not the default branch's.
- `head_sha` is the head in the original run's name, `Re-review PR #<number> at <head_sha>`.
- `base_sha` is the `PR_BASE_SHA` value in the log of the original run's `Export changed-file patches for the re-review` step.
- `history_cutoff` is when the original agent first read the review history: the timestamp of its first `pull_request_read` call in `events.jsonl` in the original run's `agent` artifact. If that artifact has expired, use the run's start time. Anything published after the cutoff, including the original run's own review, is hidden from the replay.

## What a replay changes

- **Changed files:** the patches come from GitHub's comparison of `base_sha...head_sha`, which is the pull request's diff at that head. GitHub lists at most 300 files for a comparison, so a replay fails rather than review a partial list.
- **Review history:** `history/` beside the patches holds the review threads and reviews that were public at the cutoff, and `conversation-comments.json` holds the conversation comments from then. The prompt tells the agent to read them instead of the live pull request, and to read code only at the replayed commits.
- **Conversation comments:** a live run gets `conversation-comments.json` too, because the MCP gateway's integrity filter blocks `issue_read get_comments` whenever one comment's author is below its `approved` level, and most pull requests have a comment from a bot it doesn't trust. Like the gateway, the file keeps the text only of comments by GitHub's own bots, owners, members, collaborators, and people with write access, and lists the others by author and link.
- **Package pins:** `dependency-report.md` beside the patches comes from the replayed commits and the dev feed's metadata for the exact pinned versions, which doesn't change, so a replay gets the report a live run at that head would have, unless a pinned version reached the feed after the cutoff.
- **Publishing:** nothing is published. A replay's safe outputs are staged, so `Process Safe Outputs` previews them instead of calling GitHub, and the live guard is skipped. `Evaluate the replayed re-review` records how the publication guard judged the run, and fails the job if the compiled workflow does not stage `Process Safe Outputs` for `workflow_dispatch`. Otherwise a replay ends green whatever its outcome, so read the outcome from the result.

## Read the result

The `pr-re-review-replay` artifact holds `replay-result.json`, and the job summary shows the same verdicts.

- `outcome`: `would-publish`, `blocked` (a review the guard would have refused), `incomplete` (`report_incomplete` or another incomplete-work output), or `no-review`.
- `coverage`, `readCoverage`, and `reRaises`: the publication guard's checks, evaluated against the replayed history and files. `reRaises` uses the review threads that were public at the cutoff.
- `contaminated` and `contamination`: tool calls that read the pull request, its history, or code at any other commit. They can reveal what happened after the cutoff, such as the fixes, so do not score a contaminated run unless every flagged call failed and returned nothing.
- `items`: everything the agent submitted, including the review body and inline comments to score.

The `agent` artifact's `aw_info.json` records the model the run used. Compare only replays that ran on the same model.

## Limits

- Thread resolution and outdated states, the text of the pull request, comments, and reviews, and commenters' write access are as they are now, not as they were at the cutoff. GitHub keeps no history for them.
- The contamination check recognizes the tool calls and shell forms agents use, including command substitutions and unquoted heredocs in a `safeoutputs` command, but it does not parse every shell construct, so a clean result is not proof.
- Replays count toward the workflow's daily AI-credit limit, which live re-reviews share. A re-review uses about 55 credits for a small pull request, about 380 to 460 for one of 1.4 to 2.1 million characters, and an estimated 1,000 to 1,300 near the size limit, of the 15,000 a day that `max-daily-ai-credits` sets in `pr-re-review.md`, so dispatch replays in small batches.
- A re-review or replay whose read set is over 5,000,000 characters skips the agent and spends no AI credits. The `size_gate` job measures the read set with the exporter before the agent job starts. Each package's `api/*.cs` listing is exported only for its newest target framework whose listing the pull request doesn't remove, since the other frameworks' listings repeat the same public API; that cut generated management-plane read sets by about a quarter. The limit, passed to `Invoke-PrReReviewSizeGate.ps1` by the workflow, comes with a 60-minute agent timeout inside a 70-minute agent job, which leaves time to set up and upload results, and a 3,000-credit per-run budget (`max-ai-credits`). Replays at 1.38 and 2.12 million characters (#64745 and #65028) finished with full coverage in 7.3 and 6.5 minutes; the larger one compacted its context once and still read every patch. Nothing larger has been replayed, because a replay can't cover 300 or more changed files. A live oversized run posts a PR conversation comment requesting manual review and ends with a warning rather than a failure, because large generated pull requests are expected to exceed the limit. Live runs with explicit incomplete agent output, a failed or skipped publication job, or unconfirmed publication also post a manual-review notification. For `completed_with_skips` or `completed_with_warnings`, the workflow checks current-attempt receipts for the review and the requested inline-comment paths and replies; skipped thread resolutions are tolerated. Missing or stale evidence is treated as unconfirmed. A run with skipped or unconfirmed publication fails even if output validation succeeded. Subsequent failures update the open notification rather than posting a new one; after a later successful live review marks it complete, another failure creates a new notification. On a partial retry, the workflow will not reuse an earlier attempt's review or size measurement to change a notification; rerun all jobs if needed. Replays never post notifications.
- Keep the expected findings for a replay out of `.github`. The agent can read the `.github` checkout, and a replay that sees the answers measures nothing.
