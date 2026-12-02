---
name: azsdk-common-sdk-breaking-change
license: MIT
metadata:
  version: "1.0.0"
  distribution: shared
description: 'Detect and mitigate SDK Breaking changes for an SDK package which is generated from TypeSpec. WHEN: "Detect SDK breaking changes for a service", "Detect SDK breaking changes for an SDK package", "Detect and mitigate SDK breaking changes for a service", "Detect and mitigate SDK breaking changes for an SDK package". INVOKES: skill: azsdk-common-generate-sdk-locally; MCP tools: azure-sdk-mcp:azsdk_customized_code_update, azure-sdk-mcp:azsdk_package_detect_breaking_change.'
compatibility: "azure-sdk-mcp server, local azure-sdk-for-{language} clone, language build tools"
---

# SDK Breaking Change Detection and Mitigation

## MCP Tools

| Tool                                                 | Purpose                     |
| ---------------------------------------------------- | --------------------------- |
| `azure-sdk-mcp:azsdk_customized_code_update`         | Apply customizations        |
| `azure-sdk-mcp:azsdk_package_detect_breaking_change` | Detect SDK breaking changes |

Prerequisites: azure-sdk-mcp server must be running.

## Steps

1. **Select language** — First extract one or more target languages from the user's prompt. If the prompt specifies any target languages, use them without asking the user to confirm. If it does not specify a target language, prompt the user to choose one or more from this list, presented in exactly this order: Go, Java, JavaScript, Python, .NET.

- For each selected language in step 1, execute steps 2 through 8 **one language at a time** — fully complete all steps for one language before starting the next. Process multiple selected languages in the same order they appear in the list above.

2. Follow `azsdk-common-generate-sdk-locally` skill to generate SDK only. For .NET, require the preparatory build to disable API compatibility checks using additionalArguments: "/p:RunApiCompat=false". This is a requirement of this workflow: compatibility findings must reach the detection and user-selection steps rather than be automatically repaired during generation.
3. **Detect SDK breaking Changes** - Run `azure-sdk-mcp:azsdk_package_detect_breaking_change`
4. **Display detected breaking changes** — If step 3 fails, display the `ResponseError` message and stop processing the current language. If step 3 detects breaking changes, display a `## Detected Breaking Changes` title followed by a Markdown table. Include exactly one breaking change per row with these columns: `Breaking Change`, `Category`, and `Resolution`. Preserve the category and resolution returned by the detection tool; do not replace them with a summary. If no breaking changes are detected, report that result and stop processing the current language.
5. **Prompt the user to choose breaking changes to mitigate** — If the user requested detection only, stop processing the current language after displaying the results. Otherwise, present the list from step 3 as a multiple-choice selection.
6. **Mitigate selected SDK breaking changes** — If the user selects no changes in step 5, proceed to step 7. Otherwise, run `azure-sdk-mcp:azsdk_customized_code_update` for the selected changes with these parameters:

- packagePath: The SDK package path
- customizationRequest: resolve the 'breakingChanges' chosen in step 5
- tspProjectPath: the typespec project path
- editScope: Set this based on the repository where the skill is running. When running in the target SDK language repository, use `'CustomCode'`. When running in `azure-rest-api-specs`, use `'All'` if the target SDK language repository is also available as a local clone; otherwise, use `'SpecInputs'`.

After mitigation in step 6, begin the next iteration. If the customization modified TypeSpec, first repeat step 2 to regenerate the SDK; otherwise, resume at step 3. Then repeat steps 3 through 6. Run at most three detection-and-mitigation iterations per language, stopping earlier if no breaking changes remain or the user declines further mitigation. After the third mitigation, run step 3 once more to identify and report any remaining breaking changes, then proceed to step 7 without offering a fourth mitigation. If the user declines further mitigation before that limit, also proceed to step 7.

7. **Prompt the user to choose breaking changes to suppress** — Use the latest successful detection result to present remaining changes whose `suppressionStatus` is `none` or `partiallySuppressed` as a multiple-choice selection, using the available user-input tool. Include their categories, resolutions, and suppression statuses. Allow the user to select none; never infer consent to suppress from a decision not to mitigate. If detection or classification was unavailable, do not offer suppression based on unknown results. If no eligible changes remain or the user selects none, stop processing the current language.
8. **Suppress selected SDK breaking changes** — Update `sdk-suppressions.yaml` in the TypeSpec project directory only for the changes explicitly selected in step 7. Under `suppressions`, use the current language's repository key (`azure-sdk-for-go`, `azure-sdk-for-java`, `azure-sdk-for-js`, `azure-sdk-for-python`, or `azure-sdk-for-net`) and the exact SDK `package` name. Add each selected change's exact `originBreaks` strings to that package's `breaking-changes` array, adding only missing strings for partially suppressed changes. Do not use summaries or rewritten messages. Preserve existing entries for all packages and languages, avoid duplicates, and create the file or missing entries when needed. If the existing file is invalid, report the error and stop rather than overwriting it. If the package name or original messages are unavailable, report the missing information instead of guessing. Rerun step 3 to verify suppression statuses and report any remaining actionable changes; do not report success if verification fails. Suppression does not remove breaking changes or change `hasBreakingChange`, and recording it does not imply review approval.

## Examples

- "Detect and mitigate SDK breaking changes for the service"
- "Detect SDK breaking changes for the service"
- "Detect SDK breaking changes for Go SDK package"
- "Detect and mitigate SDK breaking changes for Go SDK package"

## Troubleshooting

- Requires the `azure-sdk-mcp` server. If it is unavailable, direct the user to the [quick-start guide](https://github.com/Azure/azure-sdk-tools/blob/main/tools/azsdk-cli/Azure.Sdk.Tools.Cli/README.md#quick-start) to configure it before continuing.
- Requires a local clone of the target SDK repository. If unavailable, prompt the user to clone it before continuing.
