# Release History

## 3.2.0-beta.1 (Unreleased)

### Features Added

### Breaking Changes

### Bugs Fixed

### Other Changes

## 3.1.0 (2026-12-17)

### Features Added
- Added experimental `ProjectsLiveClient`, `ProjectsLiveSessionClient`, and `ProjectsLiveSessionClientOptions` for native GPT Live Voice Agent sessions, including generated event streaming, raw audio, text guidance, Responses tool results, and confirmed native graceful shutdown.
- Native Live connections require TLS-protected WebSocket endpoints and use the authentication token provider's options factory.
- Added opt-in Voice Agent realtime tracing for connections, sessions, responses, tool milestones, audio usage, cancellation, and errors using the existing Foundry GenAI tracing settings. Added correlated, payload-free realtime diagnostic logs.
- Included first-text/audio latency, reported audio formats and sample rates, session audio totals, consistent session lifecycle events, and bounded opt-in transcript/tool message content in Voice Agent telemetry.
- Added rubric-based evaluator definitions and quality warnings for rubric generation.
- Added `EvaluationDataGenerationJobOutputConfiguration` and `EvaluationRuleActionType` models from the current service contract.
- Added detailed Agent Insights models for priorities, highlighted and linked traces, estimated cost and token usage, suspensions, proposed fixes, and recommended actions.
- Restored evaluator diagnostics and health models, recurring evaluation schedules, trace and conversation evaluation data sources, and user-conversation simulation models.
- Added rubric scoring configuration and safety-generation inputs, including allowed-behavior dimensions and generated weights.
- Added stored-completions evaluation sources with the `ProjectsMetadata` model.
- Exposed public discriminator properties and their extensible enum types (`CredentialType`, `DataGenerationJobKind`, `DataGenerationJobOutputType`, `DataGenerationJobScenario`, `DataGenerationJobSourceType`, `DatasetType`, `EvaluatorGenerationJobSourceType`, and `IndexType`) on polymorphic output models.

### Breaking Changes
- Renamed `StartTime` and `EndTime` to `StartsAt` and `EndsAt` on `CronTrigger` and `RecurrenceTrigger`. On the corresponding `AzureAIProjectsModelFactory` methods, use the named arguments `startsAt` and `endsAt` instead of `startTime` and `endTime`.
- Renamed `ScheduleRun.TriggerTime` to `TriggerAt`. On `AzureAIProjectsModelFactory.ScheduleRun`, use the named argument `triggerAt` instead of `triggerTime`.
- Renamed `AttackStrategy.Url` to `AttackStrategy.Uri`. The serialized value remains `"url"`.
- Removed the `AgentTaxonomyInput(EvaluationTarget, IEnumerable<RiskCategory>)` constructor. Use the parameterless constructor, set `Target`, and add items to `RiskCategories`.
- Removed the `EvaluationTaxonomy(EvaluationTaxonomyInput)` constructor. Use the parameterless constructor and set `TaxonomyInput`.
- Removed the four-parameter `AzureAIProjectsModelFactory.CodeBasedEvaluatorDefinition` and three-parameter `AzureAIProjectsModelFactory.MemoryStoreDefaultOptions` overloads. Use the remaining overloads, which accept the same arguments plus optional parameters. Recompile callers built against the removed overloads.
- Realtime connection options no longer allow overriding the client-managed `Authorization` header; these overrides throw `ArgumentException`. Conditional Voice Agents preview opt-ins may be supplied explicitly through the `Foundry-Features` header or `foundry_features` query.
- `EndpointEvaluatorSchemaVersion`, `TracesPreviewEvalRunDataSource`, and `UserConversationSimulationPreviewEvalRunDataSource` now require the `AAIP001` experimental opt-in.
- `AgentInsightMonitors.GetInsights` and `GetInsightsAsync` now serialize category, severity, and status collections to the plural `categories`, `severities`, and `statuses` query parameters.
- Agent Insights monitor creation now accepts the agent name, model deployment, and optional settings directly instead of `AgentInsightMonitorCreate`. Run creation now accepts evaluator and input arguments instead of `AgentInsightRunCreate`.
- Agent Insights monitors again expose typed `Priorities` and `AgentSummary` instead of `Overview`; the overview request models were removed.

### Bugs Fixed
- Stopped automatically opting GA Realtime sessions and Voice Agent REST operations into preview. Native GPT Live retains its required opt-in, while conditional Handoff, SIP, and post-call configurations require an explicit caller opt-in.
- Preserved per-request feature headers on inherited Agents clients and initialized settings-based connection caching consistently.
- Realtime WebSocket authentication now honors provider-created token options and explicitly rejects unsupported authentication flows.
- Fixed synchronous Realtime event streaming and connection failures when explicitly setting the `realtime` WebSocket subprotocol.
- Native GPT Live usage events accept whole seconds sent with a decimal point, without rounding fractional values.
- Preserved the Agent Insights collection-filter overloads during regeneration so calls that omit optional filters remain unambiguous.

### Sample Updates
- Updated existing Voice Agent examples to distinguish GA Realtime usage from explicitly opted-in native GPT Live definition creation.
- Added native Live samples for connections, session controls, multi-turn text, audio streaming, function calling, and stored-conversation REST APIs, including synchronous/asynchronous typed/protocol overloads, typed delegation ownership and session updates, persistence finalization polling, speech-item validation, and coordinated audio cleanup and graceful shutdown.
- Consolidated the Realtime WebSocket transport and saved-conversation samples into one end-to-end example with bounded requests, completed-response validation, and temporary-agent cleanup.
- Added two focused Voice Agent samples: downloading audio retained after an interruption and delegating native GPT Live work to a Foundry-managed agent.
- Added the `Sample23_RubricEvaluators` sample, covering Likert, Boolean, and safety rubric evaluators, and updated `Sample22_EvaluatorGenerationJob` with quality scoring and safety evaluator generation.
- Added samples for recorded-audio evaluation and voice-agent simulation using built-in audio evaluators.
- Added Realtime function-calling and recorded-speech audio samples.

### Other Changes
- `CronTrigger`, `OneTimeTrigger`, `RecurrenceTrigger`, `ScheduleTrigger`, `ScheduleProvisioningStatus` does not require the `AAIP001` warning suppression anymore.
- `Schedule` and `ProvisioningStatus` properties of `EvaluationRule` are also going GA and does not require `AAIP001` warning suppression.
- `AgentInsightMonitors` and the Agent Insights models no longer require the `AAIP001` warning suppression, and requests no longer include the `AgentInsights=V1Preview` feature header.

## 3.0.0 (2026-11-19)

### Features Added
- Uploading of models now can be cancelled.

### Breaking Changes
- Added `[Experimental("AAIP001")]` to the following APIs that shipped without the attribute in 2.0.x. Using them now requires suppressing the `AAIP001` diagnostic.
  - Types in `Azure.AI.Projects`: `ProjectsScheduleTask`, `TreatmentEffectType`.
  - Types in `Azure.AI.Projects.Evaluation`:
    `AgentClusterInsightRequest`, `AgentClusterInsightResult`, `AgentTaxonomyInput`, `AttackStrategy`,
    `AzureOpenAIModelConfiguration`, `ChartCoordinate`, `ClusterInsightResult`, `ClusterTokenUsage`,
    `CodeBasedEvaluatorDefinition`, `CronTrigger`, `DailyRecurrenceSchedule`, `EvalResult`,
    `EvalRunResultCompareItem`, `EvalRunResultComparison`, `EvalRunResultSummary`,
    `EvaluationComparisonInsightRequest`, `EvaluationComparisonInsightResult`, `EvaluationResultSample`,
    `EvaluationRunClusterInsightRequest`, `EvaluationRunClusterInsightResult`, `EvaluationScheduleTask`,
    `EvaluationTaxonomies`, `EvaluationTaxonomy`, `EvaluationTaxonomyInput`, `HourlyRecurrenceSchedule`,
    `InsightCluster`, `InsightModelConfiguration`, `InsightRequest`, `InsightResult`, `InsightSample`,
    `InsightScheduleTask`, `InsightSummary`, `InsightType`, `InsightsMetadata`, `MonthlyRecurrenceSchedule`,
    `OneTimeTrigger`, `ProjectsInsight`, `ProjectsSchedule`, `PromptBasedEvaluatorDefinition`,
    `RecurrenceSchedule`, `RecurrenceTrigger`, `RedTeam`, `RiskCategory`, `ScheduleProvisioningStatus`,
    `ScheduleRun`, `ScheduleTaskType`, `ScheduleTrigger`, `TargetConfig`, `TaxonomyCategory`,
    `TaxonomySubCategory`, `WeeklyRecurrenceSchedule`.
  - Types in `Azure.AI.Projects.Memory`:
    `ChatSummaryMemoryItem`, `DeleteMemoryStoreResponse`, `MemoryItem`, `MemoryOperation`,
    `MemoryOperationKind`, `MemorySearchItem`, `MemorySearchOptions`, `MemoryStore`,
    `MemoryStoreDefaultDefinition`, `MemoryStoreDefaultOptions`, `MemoryStoreDefinition`,
    `MemoryStoreDeleteScopeResponse`, `MemoryStoreObjectType`, `MemoryStoreOperationUsage`,
    `MemoryStoreSearchResponse`, `MemoryUpdateResult`, `MemoryUpdateResultDetails`, `UserProfileMemoryItem`.
  - `AIProjectClient` properties: `Insights`, `MemoryStores`, `RedTeams`, `Schedules`.
  - `AzureAIProjectsModelFactory` methods:
    `AgentClusterInsightRequest`, `AgentClusterInsightResult`, `AzureOpenAIModelConfiguration`,
    `ChartCoordinate`, `ClusterInsightResult`, `ClusterTokenUsage`, `CodeBasedEvaluatorDefinition`,
    `DeleteMemoryStoreResponse`, `EvalResult`, `EvalRunResultCompareItem`, `EvalRunResultComparison`,
    `EvalRunResultSummary`, `EvaluationComparisonInsightRequest`, `EvaluationComparisonInsightResult`,
    `EvaluationRunClusterInsightRequest`, `EvaluationRunClusterInsightResult`, `EvaluationScheduleTask`,
    `EvaluationTaxonomy`, `HumanEvaluationPreviewRuleAction`, `InsightCluster`, `InsightModelConfiguration`,
    `InsightRequest`, `InsightResult`, `InsightScheduleTask`, `InsightSummary`, `InsightsMetadata`,
    `MemoryOperation`, `MemorySearchItem`, `MemoryStore`, `MemoryStoreDefaultOptions`,
    `MemoryStoreDeleteScopeResponse`, `MemoryStoreSearchResponse`, `MemoryUpdateResultDetails`,
    `ProjectsInsight`, `ProjectsSchedule`, `ProjectsScheduleTask`, `PromptBasedEvaluatorDefinition`,
    `RedTeam`, `ScheduleRun`, `TargetConfig`, `TaxonomyCategory`, `TaxonomySubCategory`.
- `AIProjectClient.GetAIProjectMemoryStoresClient()` also now requires suppression of `AAIP001`. The current `AzureAIProjectsModelFactory.MemoryStoreOperationUsage` overload is experimental as well; its signature differs from the 2.0.x overload.
- Renamed `ModelCredentialRequest` to `ModelCredentialContent`.
- The `ModelSamplingParams` class was removed. Please use `ModelSamplingParams` from `Azure.AI.Projects.Agents` package.
- The `AzureAIModelTarget` property `SamplingParams` was renamed to `SamplingParameters` and now uses `ModelSamplingParams` from `Azure.AI.Projects.Agents`. The corresponding `AzureAIProjectsModelFactory.AzureAIModelTarget` parameter was renamed from `samplingParams` to `samplingParameters`.
- `InputFileContentParam` and `InputTextContentParam` classes were removed.
- `ResponseUsageInputTokensDetails` and `ResponseUsageOutputTokensDetails` were removed: `MemoryStoreOperationUsage.InputTokensDetails` and `OutputTokensDetails` now return `OpenAI.Responses.ResponseInputTokenUsageDetails` and `ResponseOutputTokenUsageDetails`.
- `Azure.AI.Projects.Memory.MemorySearchResultOptions` was removed: `MemorySearchOptions.ResultOptions` is now `Azure.AI.Extensions.OpenAI.MemorySearchResultOptions`.
- `OpenAI.AgentObjectType` was removed.
- The `Azure.AI.Projects.Agents` dependency has renamed agent models and members used by project clients. For example, replace `VersionRefIndicator` with `VersionReferenceIndicator` and `VoiceAgentAudioConfig` with `VoiceAgentAudioConfiguration`. See the `Azure.AI.Projects.Agents` changelog for the complete list.
- Renamed `Azure.AI.Projects.DatasetReference` to `Azure.AI.Projects.Evaluation.VersionedDatasetReference` and renamed the corresponding model-factory method.
- Moved `RubricBasedEvaluatorDefinition` and `TracesEvaluatorGenerationJobSource` from `Azure.AI.Projects` to `Azure.AI.Projects.Evaluation`.
- Renamed timestamp properties and corresponding constructor/model-factory parameters from `*On` to `*At` on routine, data-generation, evaluator-generation, and Agent Insights models.
- Changed `EvaluationsDimension.Weight` and the corresponding constructor/model-factory parameters from `int` to `int?` to support null weights.
- Removed `AgentInsightsV1Preview` from `FoundryFeaturesOptInKeys`.
- The `AzureAIModelTarget` property `SamplingParams` was renamed to `samplingParameters`.
- Added `[Experimental("AAIP002")]` to `AzureAIProjectsModelFactory.AzureAIAgentTarget(string, string, IEnumerable<ToolDescription>)`, which shipped without the attribute in 2.0.x. Using it now requires suppressing the `AAIP002` diagnostic.

## 3.0.0-beta.6 (2026-10-30)

### Features Added

- Added opt-in Voice Agent realtime tracing for connections, sessions, responses, tool milestones, audio usage, cancellation, and errors using the existing Foundry GenAI tracing settings. Added correlated, payload-free realtime diagnostic logs.
- Included first-text/audio latency, reported audio formats and sample rates, session audio totals, consistent session lifecycle events, and bounded opt-in transcript/tool message content in Voice Agent telemetry.
- Added the `MaxSamples` property to `SimulationSeedDataGenerationJobConfiguration`.

### Breaking Changes
- `SimulationSeedDataGenerationJobConfiguration` now requires a `maxSamples` constructor argument. Replace parameterless construction with `new SimulationSeedDataGenerationJobConfiguration(maxSamples)`.
- Added an optional `maxSamples` parameter to `AzureAIProjectsModelFactory.SimulationSeedDataGenerationJobConfiguration`, changing its binary signature. Recompile code that uses this factory.

### Sample Updates
- Added runnable Voice Agent REST and realtime telemetry samples using the existing Foundry tracing settings, OpenTelemetry console exporter, and correlated realtime diagnostic logs.

## 3.0.0-beta.5 (2026-10-16)

### Features Added
- Added `ProjectsRealtimeSessionClientOptions.Transport` to select a Voice Agent's WebSocket or WebRTC signaling transport.

### Breaking Changes
- Removed the `UpdateMemories(string, BinaryContent, RequestOptions)` and `UpdateMemoriesAsync(string, BinaryContent, RequestOptions)` protocol overloads from `AIProjectMemoryStores`. Use the corresponding long-running operation overloads that accept `waitUntilCompleted` instead, passing `false` to return after starting the operation.

### Sample Updates
- Added runnable Voice Agent WebSocket transport samples for stored text conversations and streamed PCM audio with actual input and output byte counts.

## 3.0.0-beta.4 (2026-10-12)

### Features Added
- `EvaluatorGenerationJobs` and `DataGenerationJob` do not require warning suppression anymore.
- Agent optimization does not require `AAIP001` warning suppression anymore.

### Breaking Changes
- `EvaluatorGenerationJobs.Create` and `EvaluatorGenerationJobs.CreateAsync` are now returning the LRO poller.
- To create a data generation job, `DataGenerationJobInputs` is now need to be used. It can be of three types: `EvaluationDataGenerationJobInputs`, `ReinforcementFineTuningDataGenerationJobInputs` and `SupervisedFineTuningDataGenerationJobInputs`. 
- `DataGenerationJobOptions` was replaced by `DataGenerationJobConfiguration` subtypes.
- `DataGenerationJobOutputOptions` was replaced by `EvaluationDataGenerationJobOutputConfiguration`.
- The `EvaluatorName` property of `EvaluatorGenerationInputs` now can only be set through constructor.

## 3.0.0-beta.3 (2026-09-16)

### Features Added
- Added `ProjectsRealtimeClient` and `ProjectsRealtimeSessionClient` to work with voice agents. `AIProjectClient.ProjectsRealtimeClient` gets a `ProjectsRealtimeClient`; calling `StartSessionAsync(model, intent, options, cancellationToken)` on it -- the same method used with OpenAI's own `RealtimeClient` -- connects a `ProjectsRealtimeSessionClient` to the named voice agent's realtime endpoint (`/agents/{agentName}/endpoint/protocols/voice`). Pass `store=true`/`store=false` via `options.QueryString` to control whether the session's conversation is persisted. `ProjectsRealtimeClient` is also available when `AIProjectClient` is constructed from an `AIProjectClientSettings` whose credential resolves a token provider.

### Breaking Changes
- `MaxSamples` member was removed from `DataGenerationJobOptions`.
- `AIProjectClient.GetProjectsRealtimeSessionClient(string, string)` and its replacement `GetProjectsRealtimeSessionClientAsync(string, string, bool?, CancellationToken)` were both removed in favor of `AIProjectClient.ProjectsRealtimeClient.StartSessionAsync(string, string, RealtimeSessionClientOptions, CancellationToken)`, reusing OpenAI's own `RealtimeClient.StartSessionAsync` method rather than introducing a separate one.
- `ProjectsRealtimeSessionClient`'s public constructor was removed. An instance constructed through it could never become connected (its `ConnectAsync` override is only reachable through `ProjectsRealtimeClient.StartSessionAsync`), so it offered no working standalone use; call `AIProjectClient.ProjectsRealtimeClient.StartSessionAsync` to obtain an already-connected instance instead.

### Sample Updates
- Added `Sample_VoiceAgent`, showing how to create a voice agent and exchange a realtime text turn with it, and `Sample_VoiceAgent_ReadConversation`, showing how to persist a realtime session's conversation with `store: true` and read it back afterward through `BetaVoiceAgentsConversations`.

## 3.0.0-beta.2 (2026-09-03)

### Features Added
- Added `AgentInsightMonitors` sub-client.

## 3.0.0-beta.1 (2026-08-24)

### Features Added
- Enabled the Model weights subclient.
- Added the convenience methods `UploadModelAsync` and `UploadModel` to upload model weights.
- Added distributed tracing support.

### Breaking Changes
- The `GetConnectionAsync` and `GetConnection` methods of `AIProjectConnectionsOperations` are now returning `Task<ClientResult<AIProjectConnection>>` and `ClientResult<AIProjectConnection>` respectively.
- The Routines and routine runs listing has been changed: the parameter `before` was removed from both `GetRoutineRuns` and `GetRoutines` methods. In the `GetRoutineRuns` the parameter `name` was replaced by `routineName`. The same changes were done for asynchronous methods.

### Bugs Fixed
- Fix the Foundry-Features header, resulting in 400 error during Agent optimization jobs submission.

### Sample Updates
- Added sample for Model weights.
- Added sample for `GitHubIssueRoutineTrigger`.
- Updated sample for routine with manual dispatching so that it also demonstrates triggering based on message in Teams.

## 2.1.0-beta.4 (2026-06-30)

### Bugs Fixed
- Fixed the `EvaluatorGenerationJob` serialization.

### Sample Updates
- Added sample for evaluator generator job.
- Added sample for dispatching manual routine runs.

## 2.1.0-beta.3 (2026-05-29)

### Features Added
- Added `AIProjectModels` client for model weights management, accessible via `AIProjectClient`.
- Added memory store item CRUD operations for management of memories inside the `MemoryStore`.

## 2.1.0-beta.2 (2026-05-14)

### Features Added
- Added `DataGenerationJobs` client for synthetic data generation, accessible via `AIProjectClient`.
- Added data generation job types: `DataGenerationJob`, `DataGenerationJobInputs`, `DataGenerationJobResult`, `DataGenerationModelOptions`, `DataGenerationTokenUsage`.
- Added data generation job options: `SimpleQnADataGenerationJobOptions`, `TaskDataGenerationJobOptions`, `ToolUseFineTuningDataGenerationJobOptions`, `TracesDataGenerationJobOptions`.
- Added data generation source types: `AgentDataGenerationJobSource`, `DatasetDataGenerationJobSource`, `FileDataGenerationJobSource`, `PromptDataGenerationJobSource`, `TracesDataGenerationJobSource`.
- Added data generation output types: `DatasetDataGenerationJobOutput`, `FileDataGenerationJobOutput`.

### Bugs Fixed
- Fixed missing header required by `ProjectInsights`.

### Sample Updates
- Added evaluation cluster insight sample and documentation.
- Added evaluation comparison insight sample and documentation.
- Added AI-assisted evaluators sample demonstrating Similarity, ROUGE, METEOR, GLEU, F1, and BLEU score evaluations.
- Added built-in evaluators with inline data sample demonstrating violence, F1 score, and coherence evaluations.
- Added built-in evaluators with inline data using OpenAI client sample and documentation.
- Added sample for grading images.
- Added sample for Toolbox search.

## 2.0.1 (2026-04-22)

### Other Changes

- Adopted `Azure.Core` 1.53.0, which type-forwards the `Azure.Identity` namespace. The explicit `Azure.Identity` package dependency has been removed; the `Azure.Identity` types remain available transitively through `Azure.Core`.

## 2.1.0-beta.1 (2026-04-21)

### Features Added
- Added Toolboxes sample.

## 2.0.0 (2026-04-01)

### Breaking Changes
- `Insights` were renamed to `ProjectInsights`.
- `Insight` was renamed to `ProjectsInsight`.
- `Schedules` were renamed to `ProjectSchedules`.
- `Schedule` was renamed to `ProjectsSchedule`.
- `Target` was renamed to `EvaluationTarget`.
- `Trigger` was renamed to `ScheduleTrigger`.
- `ScheduleTask` was renamed to `ProjectsScheduleTask`.
- `Evaluators` client was renamed to `ProjectEvaluators`.
- `DetailEnum` was renamed to `InternalImageDetailLevel` and made internal.
- `InputImageContentParamAutoParam` was renamed to `InternalInputImageContentParamAutoParam` and made internal.
- `Azure.AI.Projects` evaluations and memory operations were moved to `Azure.AI.Projects.Evaluation` and `Azure.AI.Projects.Memory` namespaces respectively.
- `AIProjectMemoryStoresOperations` were renamed to `AIProjectMemoryStores`.
- `AgentManifestOptions` class was removed.
- `EvalResult.Passed` property was renamed to `EvalResult.IsPassed`.
- `EvalRunResultComparison.Evaluator` property was renamed to `EvalRunResultComparison.EvaluatorName`.
- `EvalRunResultComparison.Metric` property was renamed to `EvalRunResultComparison.MetricName`.
- `InsightSummary.Method` property was renamed to `InsightSummary.MethodName`.
- `RedTeam.NumTurns` property was renamed to `RedTeam.TurnCount`.
- `RedTeam.SimulationOnly` property was renamed to `RedTeam.IsSimulationOnly`.
- `TaxonomySubCategory.Enabled` property was renamed to `TaxonomySubCategory.IsEnabled`.
- `DeleteMemoryStoreResponse.Deleted` property was renamed to `DeleteMemoryStoreResponse.IsDeleted`.
- `MemoryStoreDefaultOptions.ChatSummaryEnabled` property was renamed to `MemoryStoreDefaultOptions.IsChatSummaryEnabled`.
- `MemoryStoreDefaultOptions.UserProfileEnabled` property was renamed to `MemoryStoreDefaultOptions.IsUserProfileEnabled`.
- `MemoryStoreDeleteScopeResponse.Deleted` property was renamed to `MemoryStoreDeleteScopeResponse.IsDeleted`.
- `AIProjectClient.OpenAI` property was renamed to `AIProjectClient.ProjectOpenAIClient`.
- `AIProjectClient.Agents` property was renamed to `AIProjectClient.AgentAdministrationClient`.
- `RecurrenceTrigger.StartTime`, `RecurrenceTrigger.EndTime`, `OneTimeTrigger.TriggerAt`, `CronTrigger.StartTime`, `CronTrigger.EndTime` and `ScheduleRun.TriggerTime` properties type was changed from `string` to `DateTimeOffset`.
- Remove the `EvaluationScheduleTaskEvalRun` class.

## 2.0.0-beta.2 (2026-03-12)

### Breaking Changes
* The `Azure.AI.Projects.OpenAI` package was renamed to `Azure.AI.Extensions.OpenAI`
* The Agents administration was moved to the `Azure.AI.Projects.Agents` package.
* OpenAI dependency was upgraded to 2.9.1.

## 2.0.0-beta.1 (2026-02-24)

### Features Added

- Updated for full `net10` framework compatibility, including removal of `<EnablePreviewFeatures>` flagging.

### Breaking Changes

**Transitive from Azure.AI.Projects.OpenAI**:
* `ImageBasedHostedAgentDefinition` has been merged into `HostedAgentDefinition`
  * `Image` is now an optional property on `HostedAgentDefinition`; no other net change
- Tracing: gen_ai.system.instructions event changed to gen_ai.system_instructions attribute.
- Tracing: provider name change from "azure.ai.agents" to "microsoft.foundry".

### Sample Updates
- Added Evaluation sample.

### Known Issues
At the time of release, the following operation areas do not yet support the latest API version and will fail. Please temporarily use the previous library version until the new v1 operations are available.
 - Computer use tool
 - Fine tuning
 - Red teams
 - Evaluation

## 1.2.0-beta.5 (2025-12-12)

### Features Added

- Updated for transitive compatibility with `OpenAI 2.8.0`, including substantial changes to the `[Experimental]` Responses API

### Bugs Fixed
* Fixed the uploading of files fore fine tuning.

### Sample Updates
* Added fine tuning samples.

## 1.2.0-beta.4 (2025-11-17)

- Fixed an issue preventing telemetry from being logged.

## 1.2.0-beta.3 (2025-11-15)

### Bugs Fixed

- Addressed an issue that caused paginated responses like conversation items to never terminate when large numbers of items are fetched

## 1.2.0-beta.2 (2025-11-14)

### Bugs Fixed

- Addressed an issue with memory store creation failing when not providing `metadata`

## 1.2.0-beta.1 (2025-11-14)

### Other Changes
* Added `finetuning` samples for operations create, retrieve, list, list events, list checkpoints, cancel, pause and resume. Also, these samples includes various finetuning techniques like Supervised (SFT), Reinforcement (RFT) and Direct performance optimization (DPO).

### Features Added

This major update brings feature support for Microsoft Foundry Agents Service, integration with the new `Azure.AI.Projects.OpenAI` package, expanded evaluations capabilities, insights, red teaming, schedules, and more.

## 1.1.0 (2025-11-03)

### Other Changes
* Added `files` samples for operations create, delete, list, retrieve and download.
- Remove `clientRequestId` parameter from `AIProjectConnectionsOperations` and `AIProjectDeploymentsOperations` methods as this value is controlled transparently by `System.ClientModel`.
- Remove `type` parameter from `AzureAIProjectsModelFactory.BlobReferenceSasCredential` as this is a hardcoded value.
- Remove `pendingUploadType` parameter from `AzureAIProjectsModelFactory.PendingUploadRequest` and `AzureAIProjectsModelFactory.PendingUploadConfiguration` as this is a hardcoded value.

## 1.0.0 (2025-10-01)

### Features Added
* Added convenience `CreateOrUpdate` methods for `AIProjectIndex` objects

### Breaking Changes
* Name changes:
  * `AssetDeployment` has been renamed to `AIProjectDeployment`
  * `BlobReference` has been renamed to `AIProjectBlobReference`
  * `ConnectionProperties` has been renamed to `AIProjectConnection`
  * `FileDatasetVersion` has been renamed to `FileDataset`
  * `FolderDatasetVersion` has been renamed to `FolderDataset`
  * `SasCredential` has been renamed to `BlobReferenceSasCredential`
  * `SearchIndex` has been renamed to `AIProjectIndex`
* Removed `GetOpenAIClient` method. Look at Inference samples for how to get the client now.
* All other `Get*Client` methods have been removed. Use the `AIProjectClient` properties `Connections`, `Datasets`, `Deployments`, and `Indexes` instead.

### Bugs Fixed
* Properly handle secret key population for `AIProjectConnectionCustomCredential`, [see GitHub issue 52355](https://github.com/Azure/azure-sdk-for-net/issues/52355).

## 1.0.0-beta.11 (2025-08-20)

### Features Added
* Added a constructor for `AIProjectClient` which takes a `System.ClientModel.AuthenticationTokenProvider` object for authentication. We will be switching away from `Azure.Core.TokenCredential` with the upcoming stable release.

### Breaking Changes
* Class changes:
  * `AIDeployment` has been renamed `AssetDeployment`
  * `AssetCredentialResponse` has been renamed `DatasetCredential`
  * `DatasetIndex` has been renamed `SearchIndex`
  * `PendingUploadRequest` has been renamed `PendingUploadConfiguration`
  * `PendingUploadResponse` has been renamed `PendingUploadResult`
* In `Datasets`, methods `PendingUpload` and `PendingUploadAsync`, argument `body` was replaced with `configuration`
* `GetAzureOpenAIChatClient` and `GetAzureOpenAIEmbeddingClient` methods have been removed and replaced with a single `GetOpenAIClient` method. This method returns an OpenAI client which has properties for accessing individual operation clients. More information is available in the `Inference` samples.
* All operations methods have been renamed to include the object the operation is for. For example, `Connections.GetDefault` has been renamed to `Connections.GetDefaultConnection`, and `Datasets.Get` has been renamed to `Datasets.GetDatasets`.
* `Deployments.GetModelDeployment` and `Deployments.GetModelDeploymentAsync` methods have been removed. Use `Deployments.GetDeployment` and `Deployments.GetDeploymentAsync` instead.`

## 1.0.0-beta.10 (2025-07-11)

### Features Added
* Support for generating embeddings through Azure OpenAI using `GetAzureOpenAIEmbeddingClient`.

### Breaking Changes
* Name changes:
  * In `Datasets` methods `PendingUpload` and `PendingUploadAsync`, argument `body` was replaced with `pendingUploadRequest`
  * `Connection` has been renamed `ConnectionProperties`
  * `Deployment` has been renamed `AIDeployment`
  * `Index` has been renamed `DatasetIndex`
  * `SasCredential` has been renamed `BlobReferenceSasCredential`
  * `Sku` has been renamed `ModelDeploymentSku`
* Removing `GetChatCompletionsClient`, `GetEmbeddingsClient`, and `GetImageEmbeddingsClient` methods from `AIProjectClient`. The Inference client should be used directly instead.
* Replacing `GetConnectionsClient`, `GetDatasetsClient`, `GetDeploymentsClient`, and`GetIndexesClient` with `Connections`, `Datasets`, `Deployments`, and `Indexes` properties.

### Bugs Fixed
* Fix getting model deployed on the Azure Open AI resource, if the resource is authenticated using Entra ID. [see GitHub issue 49064](https://github.com/Azure/azure-sdk-for-net/issues/49064)
* Fix dataset uploading datasets.

## 1.0.0-beta.9 (2025-05-16)

### Features Added
* `Deployments` methods to enumerate AI models deployed to your AI Foundry Project.
* `Datasets` methods to upload documents and reference them. To be used with Evaluations.
* `Indexes` methods to handle Search Indexes.

### Breaking Changes
* Azure AI Foundry Project endpoint is now required to construct the `AIProjectClient`. It has the form
`https://<your-ai-services-account-name>.services.ai.azure.com/api/projects/<your-project-name>`. Find it in your AI Foundry Project Overview page. Support for project connection string and hub-based projects has been discontinued. We recommend creating a new Azure AI Foundry resource utilizing project endpoint. If this is not possible, please pin the version of `Azure.AI.Projects` to version `1.0.0-beta.8` or earlier.
* Agents are now implemented in a separate package `Azure.AI.Agents.Persistent`. Use the `GetPersistentAgentsClient` method on the
`AIProjectsClient` to create, run and delete agents. However there have been some breaking changes in these operations. See [Agents package document and samples](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/ai/Azure.AI.Agents.Persistent) for more details.
* Several changes to the `Connections` methods, including the response object (now it is simply called `Connection`). The class `ConnectionProperties` was renamed to `Connection`, and its properties have changed.
* `GetAzureOpenAIChatClient` now supports returning an authenticated `AzureOpenAI` ChatClient to be used with
AI models deployed to the Project's AI Services.
* The method `UploadFileRequest` on `AIProjectClient` had been removed, use `UploadFile` in `Datasets` instead.
* Property `scope` on `AIProjectClient` is removed.
* Evaluator Ids are available using the class `EvaluatorIDs` and no longer require `Azure.AI.Evaluation` package to be installed.
* Property `Id` on Evaluation is replaced with `name`.
* Please see the [agents migration guide](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/ai/Azure.AI.Projects/AGENTS_MIGRATION_GUIDE.md) on how to use the new `azure-ai-projects` with `azure-ai-agents` package.

### Sample Updates
* All samples have been updated. New ones have been added for Deployments, Datasets, and Indexes.

## 1.0.0-beta.8 (2025-04-23)

### Sample Updates
* New sample added for connected agent tool.

### Bugs Fixed
* Fix for filtering of messages by run ID [see GitHub issue 49513](https://github.com/Azure/azure-sdk-for-net/issues/49513).

## 1.0.0-beta.7 (2025-04-18)

### Features Added
* Added image input support for agents create message
* Added list threads support for agents

### Sample Updates
* New samples added for image input from url and file.
* New Fabric tool sample for agents

## 1.0.0-beta.6 (2025-03-28)

### Features Added
* Added `QueryType` parameter to `AISearchIndexResource` to allow different search types performed by an agent [issue](https://github.com/Azure/azure-sdk-for-net/issues/49069).
* Added sample for Azure AI Search in streaming scenarios [issue](https://github.com/Azure/azure-sdk-for-net/issues/49069).

### Breaking Changes
* `MicrosoftFabricToolDefinition` constructor parameter was renamed from `fabricAiskill` to `fabricDataagent`, the corresponding parameter was renamed from `FabricAiskill` to `FabricDataagent`.

### Bugs Fixed
* Fixed Azure AI Search in streaming scenarios.

### Sample updates
* Added documentation for each sample.
* The unnecessary code was removed from samples.

## 1.0.0-beta.5 (2025-03-17)

### Features Added

* Added `ConnectionProvider` abstraction in `AIProjectClient` to enable seamless connectivity with Azure OpenAI, Inference, and Search SDKs.
* Added `CognitiveService` connection type.
* Added support for URL citations with the `MessageTextUrlCitationAnnotation` class. `MessageTextContent` objects now can possibly have `Annotations` populated in order to provide information on URL citations.

## 1.0.0-beta.4 (2025-02-28)

### Bugs Fixed

* Fixed deserialization failure for AzureBlobStorage connection [issue](https://github.com/Azure/azure-sdk-for-net/issues/47874)
* Fixed a bug on deserialization of RunStepDeltaFileSearchToolCall [issue](https://github.com/Azure/azure-sdk-for-net/issues/48333)

## 1.0.0-beta.3 (2025-01-22)

### Bugs Fixed

* Fixed the bug preventing addition of a single Azure blob URI to the VectorStore.
* Fixed deserialization of Run Step when the file search is used [issue](https://github.com/Azure/azure-sdk-for-net/issues/47836).
* Fixed the issue preventing using streaming with function tools [issue](https://github.com/Azure/azure-sdk-for-net/issues/47797).

## 1.0.0-beta.2 (2024-12-13)

### Features Added

* Added `AzureFunctionToolDefinition` support to inform Agents about Azure Functions.
* Added `OpenApiTool` for Agents, which creates and executes a REST function defined by an OpenAPI spec.
* Add `parallelToolCalls` parameter to `CreateRunRequest`, `CreateRunAsync`, `CreateRunStreaming` and `CreateRunStreamingAsync`,  which allows parallel tool execution for Agents.

### Bugs Fixed

* Fix a bug preventing additional messages to be created when using `CreateRunStreamingAsync` and `CreateRunAsync` see [issue](https://github.com/Azure/azure-sdk-for-net/issues/47244).
* Fixed a bug where an exception would occur when run was not completed due to RAI check fail see [issue](https://github.com/Azure/azure-sdk-for-net/issues/47243).

## 1.0.0-beta.1 (2024-11-19)

### Features Added
- Initial release
