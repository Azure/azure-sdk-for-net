# .NET Foundry live sample pipeline

[tests.yml](../../../tests.yml) is the manually queued .NET Foundry sample
pipeline. Each active worker provisions a public-network Standard Foundry
environment, runs its assigned samples, and cleans up its own resource group.
Queueing a live run can incur charges.

## What gets provisioned

Each worker creates a Foundry account and project with one configurable OpenAI
model deployment. Azure AI Search, Storage, Cosmos DB, their project
connections, and the capability hosts are included because Standard Agent
setup requires them. The template also grants the project identity native
Cosmos DB access to the agent database.

The pipeline does not deploy sample-specific Search indexes or indexers, an
embedding model, Azure Functions or queues, Bing, Playwright, or GitHub MCP
and OpenAPI connections. It does not pass the secrets for those
integrations. Existing SDK tests and samples are unchanged; to run cases
that need additional services, supply those services and the corresponding
environment variables in a separately configured live run.

## Prerequisites

Authorize the agent pool, the **azure-sdk-tests** Azure Resource Manager service
connection, and the [Foundry SDK Env Vars and Secrets Library group](https://dev.azure.com/azure-sdk/internal/_library?view=VariableGroupView&variableGroupId=163).
The pipeline uses these variables from the group:

| Variable | Value |
| --- | --- |
| `AZURE_SUBSCRIPTION_ID` | Target subscription GUID. |
| `AZURE_TENANT_ID` | Target tenant GUID. |
| `FOUNDRY_SDK_TEST_RESOURCES_URL` | Credential-free HTTPS Azure Repos Git URL for the shared assets. |

The service connection identity needs **Read** access to the shared repository in
its Azure DevOps organization. Set `fetchSharedResourcesOnly: true` to check
access without provisioning. On failure, the fetch task reports recognized Git
and Azure Repos errors without logging raw Git output. Each worker checks out
only the resource-group and Standard Foundry templates and the common helper
and cleanup scripts at the commit pinned by
[Get-SharedSampleResources.ps1](./Get-SharedSampleResources.ps1).

Set `identityResourceGroup` to the permanent managed identity resource group
used by the Python sample pipeline. The shared resolver verifies the existing
project, account, Search, and Function identity metadata, including common
ownership and region. Standard Foundry attaches only the first three; the
Function identity is not used by the deployment. Workers never create
identities or Azure IAM role assignments.

The service connection must be authorized for resource-group and deployment
operations, attachment of the existing identities, native Cosmos SQL role
assignments, and Foundry access (the preconfigured Foundry User grant). The
project identity needs the Standard setup service grants. The subscription
must have the Cognitive Services, Storage, Cosmos DB, Search, and Managed
Identity providers registered, and enough regional capacity for the active
workers. Preflight checks do not reserve capacity.

## Selection and execution

The Plan stage uses NUnit XML discovery without running tests. It selects
runnable sync cases (`False` fixture) from the three packages, sorts the exact
test IDs, and assigns them round-robin to up to four workers. Empty queues do not
provision. The default selection remains two smoke samples from each package:

| Package | Samples |
| --- | --- |
| `Azure.AI.Projects` | `Sample_AIAgents.AgentsBasics`, `Sample_Deployment.DeploymentExample` |
| `Azure.AI.Projects.Agents` | `Sample_agents_CRUD.VersionSelection`, `Sample_agents_CRUD.AgentCRUD` |
| `Azure.AI.Extensions.OpenAI` | `Sample_ResponseBasic.AgentResponseSync`, `Sample_ResponseStreaming.AgentResponseStreamingSync` |

Use `test-id` with `FullyQualifiedName` or `Name` comparisons (`=`, `!=`, `~`,
`!~`), parentheses, `&`, and `|`, or use `sample-path` with exact C# files or
directories under the packages' `tests/Samples` directories. Semicolon-separated
selections are ORed. Pick samples that can run against the Standard setup alone.
The default model is `gpt-4.1` version `2025-04-14`, `GlobalStandard`, capacity
40. Ensure overrides support both the APIs and capabilities of selected samples.

The pipeline publishes the project endpoint, model name, generated agent name,
and subscription, tenant, and resource group as environment variables after
deployment succeeds. `MODEL_PUBLISHER` is set to `OpenAI`. In Azure Pipelines,
test environments use `AzurePipelinesCredential` and samples using
`DefaultAzureCredential` use the scoped Azure CLI session from the package-local
[sample job](./sample-live-job.yml). Local live
and record runs use `DefaultAzureCredential` and process environment variables;
the tests never provision resources on a missing setting or load legacy
encrypted test-resource env files.

The worker verifies that each assigned sample passed exactly once using its TRX
results. The pipeline publishes discovery and worker assignments, provisioning
and cleanup state (`standard-foundry`), and combined console output. Individual
sample results also include a `console-output.txt` attachment.

## Cleanup and validation

The worker writes ownership state before creating resources. An always-run step
checks the run, queue, subscription, resource group ID, and ownership tags before
deleting the worker's resource group and deployment record. Hard cancellation,
agent loss, or Azure errors can interrupt cleanup. Expiry tags are not automatic
deletion; inspect the saved state if manual cleanup is needed.

Run the offline checks from this directory using PowerShell 7.2+:

```powershell
Import-Module Pester -RequiredVersion 4.10.1
Invoke-Pester -Script @('./StandardProvisioning.Tests.ps1', './SampleTestPlan.Tests.ps1') -EnableExit
```

After fetching the pinned shared assets, compile the deployment without
provisioning with `az bicep build --file ./infra/standard-with-model.bicep --stdout`.
