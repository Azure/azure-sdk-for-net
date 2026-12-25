# .NET Foundry live sample pipeline

[tests.yml](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/tests.yml)
provisions a Standard Foundry project for each active sample
worker, runs the .NET live samples, and cleans up the worker's temporary resource
group even when provisioning or tests fail. Queueing it authorizes billable
resources. There is no automatic CI or PR trigger.

## Resources

[main.bicep](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/tests/Samples/ci/shared/infra/main.bicep) uses templates checked into the .NET
SDK to create:

- A Foundry account and project.
- Storage, Cosmos DB, Search, their project connections, and account/project
  capability hosts required by Standard agents.
- The project identity's native Cosmos data role and one configurable model
  deployment.

The Search service is required by Standard agents; the pipeline does not create
a sample index, documents, or an embedding deployment. It also does not
deploy a Function App, queues, Bing, Playwright, MCP, or OpenAPI integrations.
There are no new managed identities or Azure IAM role assignments. Workers
read their assets from the SDK checkout and do not fetch them from another repo.
The Foundry account disables local authentication; the pipeline and samples use
Microsoft Entra credentials.

## Prerequisites

Authorize the pipeline to use the **azure-sdk-tests** Azure Resource Manager
service connection, the configured agent pool, and
[Library group 163: Foundry SDK Env Vars and Secrets](https://dev.azure.com/azure-sdk/internal/_library?view=VariableGroupView&variableGroupId=163).
The pipeline imports this shared group at pipeline scope. Maintain these normal
variables in the Library group, not as duplicate pipeline-level entries:

| Variable | Value |
| --- | --- |
| `AZURE_SUBSCRIPTION_ID` | Explicit target subscription GUID. |
| `AZURE_TENANT_ID` | Explicit target tenant GUID. |

The sample pipeline does not use a validation project or integration secrets.
Library authorization is per pipeline; do not enable access for all pipelines.

Supply `identityResourceGroup` when queueing: the same permanent identity RG
used by the Python sample pipeline. The resolver verifies the bootstrap-owned
project, account, and Search identities, their tags, owner, tenant, principal IDs,
and common region. The region comes from these identities. The Function identity,
if present in the group, is ignored.

The service connection must already be authorized for the target subscription,
resource-group/deployment operations, attachment of the existing identities,
and native Cosmos SQL role assignments. It also needs the preconfigured
subscription-scoped Foundry User grant so it can access each fresh project.
The project identity must already have the Standard setup's service grants.
See the
[Python shared-identity setup](https://github.com/Azure/azure-sdk-for-python/blob/main/sdk/ai/azure-ai-projects/tests/samples/ci/README.md)
for the bootstrap requirements and role-scope warnings.

Workers never create or repair Azure IAM grants. The account identity remains
without grants. Missing permissions fail
provisioning or live tests explicitly; an authorized administrator must resolve
them. Regional account, model, Search, Cosmos, and Storage eligibility and quota
must be available.
Registered providers must include Microsoft.CognitiveServices, Microsoft.Storage,
Microsoft.DocumentDB, Microsoft.Search, and Microsoft.ManagedIdentity.
Preflight checks do not reserve capacity across parallel workers.

## Execution and results

- A non-billable Plan stage builds the three test projects and uses NUnit's
  XML discovery (`--list-tests`, `NUnit.DumpXmlTestDiscovery=true`) without
  executing samples. It selects runnable cases from the `False` (sync) fixture,
  sorts exact fully qualified IDs using ordinal ordering, then distributes
  them round-robin across `min(testQueueCount, selected test count)` workers.
  Each sample executes once, with one framework (`net10.0`), Debug, and one
  package-reference configuration. No empty worker provisions resources.
- The default smoke selection runs six distinct samples, two per package:

  | Package | Samples |
  | --- | --- |
  | `Azure.AI.Projects` | `Sample_AIAgents.AgentsBasics`, `Sample_Deployment.DeploymentExample` |
  | `Azure.AI.Projects.Agents` | `Sample_agents_CRUD.VersionSelection`, `Sample_agents_CRUD.AgentCRUD` |
  | `Azure.AI.Extensions.OpenAI` | `Sample_ResponseBasic.AgentResponseSync`, `Sample_ResponseStreaming.AgentResponseStreamingSync` |

  With the default four-worker limit, six sorted cases give q1 cases 1 and 5,
  q2 cases 2 and 6, q3 case 3 and q4 case 4: a 2 + 2 + 1 + 1 distribution.
  Assignments may cross package boundaries. Each worker provisions and cleans
  up its own full resource bundle.

- `test-id` accepts comparisons on `FullyQualifiedName` and `Name` using
  `=`, `!=`, `~`, `!~`, parentheses, `&` and `|`. Semicolon-separated
  expressions are ORed. Unsupported or malformed expressions fail planning.
  `sample-path` accepts exact C# files or folders beneath the three packages'
  `tests/Samples` directories, selecting only classes in those paths.
  No fixed sample list limits the discovery selection.
- The `sample-plan-<job attempt>` artifact contains discovery XML,
  `queue-matrix.json` and `<queue>/selected-tests.json` with exact IDs and
  filters. Each worker downloads its manifest from the current run, logs
  every assigned ID and sets the writable `AdditionalTestFilters` variable.
  The manifest is also published as `sample-assignment-<queue>-<job attempt>`.
  Matrix variables remain read-only. Successful test jobs verify their TRX
  results against the manifest; missing, skipped, duplicate or unassigned cases
  fail the worker instead of reporting a successful partial run.
- Each worker uses PowerShell 7.2+ and Azure CLI under the service connection.
  [Invoke-BundleProvisioning.ps1](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/tests/Samples/ci/Invoke-BundleProvisioning.ps1) creates an
  offline plan, resolves identities, calls the language-neutral provisioner,
  and publishes bindings only after Standard Foundry and the model are ready.
  Partial failures retain cleanup state.
- Model name, version, SKU, and capacity remain run parameters. The default is
  `gpt-4.1` (`2025-04-14`) for both classic Agents and Responses samples.
  `MODEL_PUBLISHER` is set to `OpenAI`, matching the Bicep model format, for
  the deployment-listing sample.
  Overrides must support the selected APIs: reasoning models can reject
  sampling defaults used internally by the classic Agents service even when
  the sample does not set sampling parameters.
- Build and live tests use the shared template's existing federated-auth
  `AzurePowerShell@5` task and its service connection. The samples'
  `DefaultAzureCredential` is pinned to `AzurePowerShellCredential`, ensuring
  it uses that task's Azure PowerShell login instead of falling back to an
  agent credential. The test environments use `AzurePipelinesCredential` with
  the task's service-connection tenant/client/connection IDs and runtime
  `SYSTEM_ACCESSTOKEN`. Missing metadata or a mismatched target tenant fails
  without falling back to the agent's managed identity. Tokens are not written
  to state or artifacts.
  Local developer runs still use `DefaultAzureCredential`. Failed tests fail
  the job.
- An always-run step calls the existing ownership-checked cleanup script.
  It deletes only the fresh run-owned RG and its subscription deployment record,
  never the permanent identities or another worker's RG.
- Each executed sample attaches its captured console output as `console-output.txt`
  to its individual test result, including on failure. Download it from the
  pipeline's Tests tab, under the test result's Attachments. An empty file is
  attached when a sample writes no output. Normal console logging is unchanged.
  The output hook lives in the already-linked shared test bootstrap source;
  no sample-source or test-project file changes are required.
  Combined console output is also published as a separate pipeline artifact.
  Plans and provisioning/cleanup state are published in each
  worker's `standard-foundry` artifact, including on failure.

Discovery selects only the requested runnable sync samples. Choose samples that
can run with Standard Foundry alone, or supply additional resources separately.

## .NET environment compatibility

The worker publishes `FOUNDRY_PROJECT_ENDPOINT`, `FOUNDRY_MODEL_NAME`,
`FOUNDRY_AGENT_NAME`, `AZURE_SUBSCRIPTION_ID`, `AZURE_TENANT_ID`, and
`AZURE_RESOURCE_GROUP` after provisioning succeeds. The test environments
read process environment variables rather than bootstrapping resources or
loading the legacy encrypted test-resource environment file.

Each worker plans, resolves identities, and provisions only its own bundle
through `Invoke-BundleProvisioning.ps1`; empty queues never start provisioning.
There is no batch admission step: workers do not check aggregate quota across
queues or look for leftover sample resource groups from earlier runs.
The permanent identity bootstrap is maintained only in
[foundry-sdk-test-resources](https://dev.azure.com/msdata/Vienna/_git/foundry-sdk-test-resources?path=/shared-identities/infra).
Neither SDK contains a copy. Administrators provision identities from that
repository and pass the existing group to the SDK pipelines; the live-test
pipeline never invokes that bootstrap or creates its role grants.

## Cleanup safety

State is written before the first deployment mutation, including on partial
failure. Cleanup verifies the exact subscription, pipeline run, queue, RG ID,
and ownership tags before deletion. Hard cancellation, agent loss, or Azure
errors can still prevent cleanup. Expiry tags do not automatically delete
resources; inspect the saved state before manual cleanup. Nothing in the
pipeline blocks a new run while an earlier run's resources remain, so confirm
that earlier cleanup finished (no resource groups tagged
`purpose=azure-ai-projects-sample-ci` remain) before queueing another run.
Agents test teardown propagates read and deletion authorization failures rather
than treating HTTP 403 as successful cleanup, including outside this pipeline.

## Maintainer validation

Use PowerShell 7.2+ with Pester 4.10.1 from this directory:

```powershell
Import-Module Pester -RequiredVersion 4.10.1
Invoke-Pester -Script @('./shared/validation', './BundleProvisioning.Tests.ps1', './SampleTestPlan.Tests.ps1')
./shared/validation/Test-BicepTemplates.ps1
```

The Bicep checker compiles the templates and verifies the exact resource types,
identity bindings, and non-secret outputs without deploying. Offline checks do
not verify live RBAC, regional availability, or that the live samples pass.
