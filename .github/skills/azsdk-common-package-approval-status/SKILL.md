---
name: azsdk-common-package-approval-status
license: MIT
metadata:
  version: "1.0.0"
  distribution: shared
description: 'Check API and package name approval for an Azure SDK release candidate. WHEN: "is my package approved for release", "check API approval", "check package name approval". DO NOT USE FOR: creating an API review or triggering a release.'
compatibility: "Requires the azsdk CLI with package get-approval-status and access to the approval services."
---

# Check Package Approval Status

1. Identify the SDK language, exact package name, and candidate version. Ask for any missing required values. Use the candidate's API Review Hub API hash if known; do not substitute a commit SHA or an approval record's hash. Add `--repo-owner` only when checking a specific GitHub repository owner.
2. Run:

   ```sh
   azsdk package get-approval-status --language "<language>" --package-name "<package>" --package-version "<version>" --api-hash "<api-hash>" --output json
   ```

   If the hash is unavailable, omit `--api-hash`. Explain that the check can show current approvals but cannot verify that this exact artifact was approved in API Review Hub.

3. Read the JSON even if the command exits nonzero. Report the overall decision from `result.isApproved`, the API and package name approvals where available, and the reason or blocker. Note if the decision came from legacy APIView. Distinguish an unavailable check from a negative approval decision. Do not trigger a release.
