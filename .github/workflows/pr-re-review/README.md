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
- `head_sha` is the head in the original run's name, `Re-review PR #<number> at <head_sha> against <base_sha>` (older run names omit the base).
- `base_sha` is the `PR_BASE_SHA` value in the log of the original run's `Export changed-file patches for the re-review` step.
- `history_cutoff` is when the original agent first read the review history: the timestamp of its first `pull_request_read` call in `events.jsonl` in the original run's `agent` artifact. If that artifact has expired, use the run's start time. Anything published after the cutoff, including the original run's own review, is hidden from the replay.

## What a replay changes

- **Changed files:** the patches come from GitHub's comparison of `base_sha...head_sha`, which is the pull request's diff at that head. GitHub lists at most 300 files for a comparison, so a replay fails rather than review a partial list.
- **Review history:** `history/` beside the patches holds the review threads and reviews that were public at the cutoff, and `conversation-comments.json` holds the conversation comments from then. The prompt tells the agent to read them instead of the live pull request, and to read code only at the replayed commits.
- **Conversation comments:** a live run gets `conversation-comments.json` too. Like the gateway, the exporter trusts GitHub's built-in bots and this workflow's three configured additional bots, owners, members, collaborators, and people with write access. It lists other comments by identifier, author, and link without their bodies, and the review discloses them. Gateway filter mode can also remove items from otherwise successful responses.
- **Source context:** live runs and replays get `source.json` and an offline bare repository, `source.git`, containing complete trees at the exact head and event-base commits. The exporter fetches both commits together, with depth one and without a blob filter, so unchanged objects are shared but no later fetch is needed. It checks out no PR files, runs no PR code or hooks, and stores no credentials or remote. The agent reads blobs with `git --git-dir=/tmp/gh-aw/pr-review-input/source.git show 'refs/review/head:<path>'` (or `refs/review/base` for a base comparison), never from current main. This includes surrounding code and all API listings; only the selected framework's patch is a mandatory Step 3 read. Source export adds download and disk costs but does not expand the mandatory patch read set, and the size gate does not fetch these optional context trees.
- **Package pins:** `dependency-report.md` beside the patches comes from the replayed commits and the dev feed's metadata for the exact pinned versions, which doesn't change, so a replay gets the report a live run at that head would have, unless a pinned version reached the feed after the cutoff.
- **Publishing:** nothing is published. A replay's safe outputs are staged, so `Process Safe Outputs` previews them instead of calling GitHub, and the live guard is skipped. `Evaluate the replayed re-review` records how the publication guard judged the run, and fails the job if the compiled workflow does not stage `Process Safe Outputs` for `workflow_dispatch`. Otherwise a replay ends green whatever its outcome, so read the outcome from the result.

## Read the result

The `pr-re-review-replay` artifact holds `replay-result.json`, and the job summary shows the same verdicts.

- `outcome`: `would-publish`, `blocked` (a review the guard would have refused), `incomplete` (`report_incomplete` or another incomplete-work output), or `no-review`.
- `coverage`, `readCoverage`, and `reRaises`: the publication guard's checks, evaluated against the replayed history and files. `reRaises` uses the review threads that were public at the cutoff.
- A passing `coverage` count does not override failed `readCoverage`. Clipping long generated lines (for example, with `cut -c1-3000`) is an incomplete read even if the command succeeds or an end marker appears. The agent must reread the entire affected part without filtering before claiming coverage.
- Before submitting, the agent calls `check_read_coverage`, a read-only `mcp-scripts` tool that runs the publication guard's read check on the runner, outside the sandbox, and lists the read files whose full text no tool result has shown yet. The agent can change files in the workspace, so the workflow stages the check and a copy of the markers in a `RUNNER_TEMP` folder the sandbox doesn't mount.
- `contaminated` and `contamination`: tool calls that read the pull request, its history, or code at any other commit. They can reveal what happened after the cutoff, such as the fixes, so do not score a contaminated run unless every flagged call failed and returned nothing.
- `items`: everything the agent submitted, including the review body and inline comments to score.

The `agent` artifact's `aw_info.json` records the model the run used. Compare only replays that ran on the same model.

## MCP integrity filtering

Compile this workflow with gh-aw v1.3.1, which pins MCP gateway v0.5.10. This includes
the v0.5.2 fix for nested `get_review_comments` responses as well as the earlier
`issue_read` envelope fix, without lowering the public-repository `approved`
integrity requirement. Gateway v0.4.37 fixes conversation-comment envelopes but
rejects review-thread responses even when their authors are trusted. gh-aw v1.2.0
includes the gateway fix but cannot serialize this workflow's indented prompt
chunks correctly; v1.3.1 also fixes that compiler bug. Keep compiler strict mode enabled;
it does not permit a workflow-level override of the gateway version.

Preserve the immutable setup-action pin when recompiling:

```powershell
gh aw compile pr-re-review --action-mode action --action-tag dfe97a19c8249d41e2adfc95f92db2b8facea58f
```

The explicit all-forks opt-in preserves the existing `pull_request_target` route;
it does not relax actor authorization or the trusted-helper checks. Model routing
is explicitly disabled to preserve the previous model-selection behavior.
The compiler also adds `id-token: write` to the trusted activation and conclusion
jobs; the agent job does not receive this permission.

Within-limit runs tolerate the skipped oversized-notification job, but still require
successful activation and size measurement. Failed threat detection has a separate
manual-review notification using trusted event metadata only, without reading or
publishing agent output. It also covers tooling warnings when the original run
ends green. `pr-re-review-detection-notification.yml` runs after a live re-review
completes, because gh-aw gates in-workflow post-detection jobs on detection success.
It identifies tooling warnings by the skipped validation job, and checks only jobs
from the completed run's attempt. Replays and skipped detection jobs do not take
this notification path. The companion workflow must be deployed to the default branch.
Before posting a failure notice, it checks for a newer run or attempt
whose name pins the current head and base and whose current-attempt jobs confirm
review publication and successful notification cleanup, even while its final
workflow job is still running. Such a run suppresses a stale warning, even if no earlier
manual-review notification exists. Older successful runs without a base in their
name cannot establish that coverage and do not suppress the notice.
The companion resolves the PR number before acquiring the shared notification
concurrency group, including for fork payloads without `pull_requests`. Its notice
records the failed attempt's start time, so a newer successful run can clear a
delayed notice even when the notice was posted after that successful run started.

The generic `[aw] Detection Runs` issue tracker is disabled for this workflow,
including live runs, because it writes outside staged safe outputs. Threat
detection, its publication gate, run diagnostics, and the live PR failure
notifications above remain enabled.

The envelope fix does not make every comment readable: the gateway also classifies
comments by their author's integrity. Compiler strict mode is separate from gateway
DIFC mode: this workflow uses gateway filter mode, which removes restricted items
from otherwise successful responses and adds `[Filtered] ... removed` notices naming
them. A response containing only a filtered item can instead return an error.
`sandbox.mcp.trusted-bots` adds `azure-pipelines[bot]`,
`copilot-pull-request-reviewer`, and `copilot-pull-request-reviewer[bot]` to the
gateway's trusted bots without lowering `min-integrity` or changing gateway
filtering. Both exact Copilot reviewer identities are needed to read its reviews
and inline comments. Its findings may quote PR text, which Step 3 already reads;
Step 2 still verifies every concern against current code.
`azure-sdk-automation[bot]` remains deliberately untrusted.

The agent reads `conversation-comments.json` first, preserving main's export-time
integrity checks with the same three additional bot exceptions as the gateway,
and discloses every withheld comment's identifier and link. A regression test
exports a comment from every configured gateway bot to keep the policies aligned.
It calls `get_comments` only when that export is missing. The agent also records
every item named by filtering notices from fallback `get_comments` calls and
`get_reviews`, including successful responses, and reads all returned items.
It keeps the page size unchanged, follows pagination metadata when available, and
otherwise continues until a successful empty page without a filtering notice.
Shortened filtered pages and integrity-only errors do not end pagination. The
review lists withheld item identifiers (or method and page if an error supplies no
identifier) and the tool's reason, and states their concerns were not verified.
There is no single-comment retry or additional author trust. Review-thread history
and changed-file coverage remain required; other read failures still make the
re-review incomplete.

Gateway v0.5.10 assigns arbitrary SHA-pinned file reads insufficient integrity.
Do not work around this by omitting the ref: that reads today's default branch,
not necessarily the target head, and contaminates historical replays. The trusted
exporter supplies the offline source repository instead, failing the run if it
cannot fetch or verify the pinned commits. The prompt forbids network source
reads, checking out PR source, or executing its contents. A missing snapshot,
revision mismatch, or unavailable required context makes the review incomplete.

An approving pull request review is not the guard's `approved` integrity level.
Moving a branch out of a fork does not fix response-envelope classification either.
After deploying a workflow runtime fix to the default branch, trigger a new run:
rerunning an existing run uses its original workflow revision.
Before merging a runtime upgrade, inspect a fresh live re-review's tool log and
confirm `get_review_comments` and `get_reviews` return readable history, including
Copilot's prior reviews and inline comments, and that conversation comments are
read from the export (or `get_comments` fallback). Compilation and local tests alone do
not validate hosted gateway access. Check that any filtering notices from
`get_comments` and `get_reviews` are disclosed in the submitted review, and that
`check_read_coverage` lists unread parts rather than reporting that it could not find
the tool log, which it reads from gh-aw's session-state directory.

## Limits

- Thread resolution and outdated states, the text of the pull request, comments, and reviews, and commenters' write access are as they are now, not as they were at the cutoff. GitHub keeps no history for them.
- The contamination check recognizes the tool calls and shell forms agents use, including command substitutions and unquoted heredocs in a `safeoutputs` command, but it does not parse every shell construct, so a clean result is not proof.
- Replays count toward the workflow's daily AI-credit limit, which live re-reviews share. A re-review uses about 55 credits for a small pull request, about 380 to 460 for one of 1.4 to 2.1 million characters, and an estimated 1,000 to 1,300 near the size limit, of the 15,000 a day that `max-daily-ai-credits` sets in `pr-re-review.md`, so dispatch replays in small batches.
- A re-review or replay whose read set is over 5,000,000 characters skips the agent and spends no AI credits. The `size_gate` job measures the read set with the exporter before the agent job starts. Each package's `api/*.cs` listing is exported only for its newest target framework whose listing the pull request doesn't remove, since the other frameworks' listings repeat the same public API; that cut generated management-plane read sets by about a quarter. The limit, passed to `Invoke-PrReReviewSizeGate.ps1` by the workflow, comes with a 60-minute agent timeout inside a 70-minute agent job, which leaves time to set up and upload results, and a 3,000-credit per-run budget (`max-ai-credits`). Replays at 1.38 and 2.12 million characters (#64745 and #65028) finished with full coverage in 7.3 and 6.5 minutes; the larger one compacted its context once and still read every patch. Nothing larger has been replayed, because a replay can't cover 300 or more changed files. A live oversized run posts a PR conversation comment requesting manual review and ends with a warning rather than a failure, because large generated pull requests are expected to exceed the limit. Live runs with explicit incomplete agent output, a failed or skipped publication job, or unconfirmed publication also post a manual-review notification. For `completed_with_skips` or `completed_with_warnings`, the workflow checks current-attempt receipts for the review and the requested inline-comment paths and replies. Missing or stale evidence is treated as unconfirmed. A run with skipped or unconfirmed publication fails even if output validation succeeded. Subsequent failures update the open notification rather than posting a new one; after a later successful live review marks it complete, another failure creates a new notification. On a partial retry, the workflow will not reuse an earlier attempt's review or size measurement to change a notification; rerun all jobs if needed. Replays never post notifications.
- Keep the expected findings for a replay out of `.github`. The agent can read the `.github` checkout, and a replay that sees the answers measures nothing.
