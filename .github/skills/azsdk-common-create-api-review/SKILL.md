---
name: azsdk-common-create-api-review
license: MIT
metadata:
  version: "1.0.0"
  distribution: shared
description: 'Request an API Review Hub pull request for an Azure SDK package API surface. WHEN: "create API review", "request an API review", "open an API review PR". DO NOT USE FOR: reviewing TypeSpec or Swagger API changes, checking release approval, or resolving existing review feedback.'
compatibility: "Requires the azsdk CLI with api-review create and access to API Review Hub."
---

# Create an API Review

Use this skill only to request an API Review Hub PR for an SDK package's API surface. It does not review TypeSpec or Swagger API changes.

1. Determine the SDK language and exact package name.
2. Choose the target branch. Prefer the head branch of the SDK pull request containing the changes. If there is no PR, use `main`. Never target a fork: do not pass `--target-owner` or `--target-repo`. If the PR branch is in a fork, warn that forks are not supported and suggest pushing the branch to the origin SDK repository and targeting that branch. Do not request the review until the branch is available there; do not silently substitute `main`.
3. Determine the base tag: the release tag of the most recently released version, which is the API surface being compared against. Ask the user if it is unclear. Omit `--base-tag` only when the package has never been released.
4. Add `--package-type` for a new package (`mgmt`, `data`, `client`, `spring`, or `functions`); for an existing package, omit it unless the type is known.
5. Run:

   ```sh
   azsdk api-review create --language "<language>" --package-name "<package>" --target-branch "<branch>" --base-tag "<release-tag>" --output json
   ```

6. Share the review PR link if returned. If the operation is still pending, report its status and operation ID rather than claiming a PR was created. If it failed, report the returned error and pipeline link if available.
