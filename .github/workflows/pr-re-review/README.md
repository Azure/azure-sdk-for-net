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
- **Review history:** `history/` beside the patches holds the review threads, reviews, and conversation comments that were public at the cutoff. The prompt tells the agent to read them instead of the live pull request, and to read code only at the replayed commits.
- **Package pins:** `dependency-report.md` beside the patches comes from the replayed commits and the dev feed's metadata for the exact pinned versions, which doesn't change, so a replay gets the report a live run at that head would have, unless a pinned version reached the feed after the cutoff.
- **Publishing:** nothing is published. A replay's safe outputs are staged, so `Process Safe Outputs` previews them instead of calling GitHub, and the live guard and `unresolve_review_thread` are skipped. `Evaluate the replayed re-review` records how the publication guard judged the run, and fails the job if the compiled workflow does not stage `Process Safe Outputs` for `workflow_dispatch`. Otherwise a replay ends green whatever its outcome, so read the outcome from the result.

## Read the result

The `pr-re-review-replay` artifact holds `replay-result.json`, and the job summary shows the same verdicts.

- `outcome`: `would-publish`, `blocked` (a review the guard would have refused), `incomplete` (`report_incomplete` or another incomplete-work output), or `no-review`.
- `coverage` and `readCoverage`: the publication guard's checks, evaluated against the replayed history and files.
- `contaminated` and `contamination`: tool calls that read the pull request, its history, or code at any other commit. They can reveal what happened after the cutoff, such as the fixes, so do not score a contaminated run unless every flagged call failed and returned nothing.
- `items`: everything the agent submitted, including the review body and inline comments to score.

The `agent` artifact's `aw_info.json` records the model the run used. Compare only replays that ran on the same model.

## MCP integrity filtering

Compile this workflow with gh-aw v0.93.2, which pins MCP gateway v0.4.37 to correctly
classify wrapped `issue_read` responses, including conversation comments, without
lowering the public-repository `approved` integrity requirement. Earlier gateways
can classify the response envelope as `issue:<owner>/<repo>#unknown` and reject it
before examining the comments. Keep strict mode enabled; it does not permit a
workflow-level override of the gateway version.

An approving pull request review is not the guard's `approved` integrity level.
Moving a branch out of a fork does not fix response-envelope classification either.
After deploying a workflow runtime fix to the default branch, trigger a new run:
rerunning an existing run uses its original workflow revision.

## Limits

- Thread resolution and outdated states, and the text of the pull request, comments, and reviews, are as they are now, not as they were at the cutoff. GitHub keeps no history for them.
- The contamination check recognizes the tool calls and shell forms agents use, including command substitutions and unquoted heredocs in a `safeoutputs` command, but it does not parse every shell construct, so a clean result is not proof.
- Replays count toward the workflow's daily AI-credit limit, which live re-reviews share. A re-review uses about 55 credits for a small pull request and up to about 480 for a large one, of the 10,000 a day that `max-daily-ai-credits` sets in `pr-re-review.md`, so dispatch replays in small batches.
- A re-review or replay whose read set is over 700,000 characters skips the agent and spends no AI credits. The `size_gate` job measures the read set with the exporter before the agent job starts. The limit, passed to `Invoke-PrReReviewSizeGate.ps1` by the workflow, is about the largest read set a replay has finished (#63806, 668,320 characters), so raise it only after replays of larger pull requests finish. A live oversized run fails and posts a PR conversation comment requesting manual review. Live runs with explicit incomplete agent output, a failed or skipped publication job, or unconfirmed publication also post a manual-review notification. For `completed_with_skips` or `completed_with_warnings`, the workflow checks current-attempt receipts for the review and the requested inline-comment paths and replies; skipped thread resolutions are tolerated. Missing or stale evidence is treated as unconfirmed. A run with skipped or unconfirmed publication fails even if output validation succeeded. Subsequent failures update the open notification rather than posting a new one; after a later successful live review marks it complete, another failure creates a new notification. Notifications are not marked complete when thread reopening was requested, because its completion is not independently reported. On a partial retry, the workflow will not reuse an earlier attempt's review or size measurement to change a notification; rerun all jobs if needed. Replays never post notifications.
- Keep the expected findings for a replay out of `.github`. The agent can read the `.github` checkout, and a replay that sees the answers measures nothing.
