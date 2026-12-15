# Common engineering release history

## Unreleased

### Added

- Added the on-demand service API-version readiness pipeline using the shared CLI installer and GitHub API helpers, with a bounded PR comment.

### Bugs Fixed

- Shared GitHub issue-comment helpers now follow comment pagination and support idempotent deletion. The readiness publisher uses the same authenticated client for reading, writing, and removing duplicate comments.
- Release-plan completion uses the job's `AutoReleaseSdkPullRequestUrl` when no explicit `SdkPullRequest` is supplied. An absent or empty variable is initialized to an empty string at runtime before macro expansion, so manual runs do not pass an unresolved variable. Empty initialization is logged. Existing runtime values and explicit parameters are preserved.
