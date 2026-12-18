// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure.AI.Projects.Agents.Custom.Internal;

namespace Azure.AI.Projects.Agents;

[CodeGenSuppress("CreateAgent", typeof(string), typeof(ProjectsAgentDefinition), typeof(AgentState?), typeof(IDictionary<string, string>), typeof(string), typeof(AgentBlueprintReference), typeof(DigitalWorkerType?), typeof(bool?), typeof(AgentEndpointConfiguration), typeof(AgentCard), typeof(AgentDefinitionOptInKeys), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentAsync", typeof(string), typeof(ProjectsAgentDefinition), typeof(AgentState?), typeof(IDictionary<string, string>), typeof(string), typeof(AgentBlueprintReference), typeof(DigitalWorkerType?), typeof(bool?), typeof(AgentEndpointConfiguration), typeof(AgentCard), typeof(AgentDefinitionOptInKeys), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentFromManifest", typeof(string), typeof(string), typeof(IDictionary<string, BinaryData>), typeof(IDictionary<string, string>), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentFromManifestAsync", typeof(string), typeof(string), typeof(IDictionary<string, BinaryData>), typeof(IDictionary<string, string>), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentVersionFromManifest", typeof(string), typeof(string), typeof(IDictionary<string, BinaryData>), typeof(IDictionary<string, string>), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentVersionFromManifestAsync", typeof(string), typeof(string), typeof(IDictionary<string, BinaryData>), typeof(IDictionary<string, string>), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentFromCode", typeof(string), typeof(string), typeof(BinaryContent), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("CreateAgentFromCodeAsync", typeof(string), typeof(string), typeof(BinaryContent), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("CreateAgentFromCode", typeof(string), typeof(string), typeof(AgentFromCodeOptions), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentFromCodeAsync", typeof(string), typeof(string), typeof(AgentFromCodeOptions), typeof(CancellationToken))]
[CodeGenSuppress("UpdateAgentFromCode", typeof(string), typeof(string), typeof(BinaryContent), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("UpdateAgentFromCodeAsync", typeof(string), typeof(string), typeof(BinaryContent), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("UpdateAgentFromCode", typeof(string), typeof(string), typeof(CreateAgentVersionFromCodeContent), typeof(CancellationToken))]
[CodeGenSuppress("UpdateAgentFromCodeAsync", typeof(string), typeof(string), typeof(CreateAgentVersionFromCodeContent), typeof(CancellationToken))]
[CodeGenSuppress("GetAgents", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("GetAgentsAsync", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("GetAgentVersions", typeof(string), typeof(int?), typeof(AgentListOrder?), typeof(string), typeof(string), typeof(AgentDefinitionOptInKeys?), typeof(bool?), typeof(CancellationToken))]
[CodeGenSuppress("GetAgentVersionsAsync", typeof(string), typeof(int?), typeof(AgentListOrder?), typeof(string), typeof(string), typeof(AgentDefinitionOptInKeys?), typeof(bool?), typeof(CancellationToken))]
[CodeGenSuppress("GetAgentVersions", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(RequestOptions))]
[CodeGenSuppress("GetAgentVersionsAsync", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(RequestOptions))]
[CodeGenSuppress("GetInternalAgentResponsesClient")]
[CodeGenSuppress("CreateAgentVersion", typeof(string), typeof(ProjectsAgentDefinition), typeof(IDictionary<string, string>), typeof(string), typeof(AgentBlueprintReference), typeof(DigitalWorkerType?), typeof(bool?), typeof(AgentDefinitionOptInKeys), typeof(CancellationToken))]
[CodeGenSuppress("CreateAgentVersionAsync", typeof(string), typeof(ProjectsAgentDefinition), typeof(IDictionary<string, string>), typeof(string), typeof(AgentBlueprintReference), typeof(DigitalWorkerType?), typeof(bool?), typeof(AgentDefinitionOptInKeys), typeof(CancellationToken))]
[CodeGenSuppress("UpdateAgent", typeof(string), typeof(ProjectsAgentDefinition), typeof(IDictionary<string, string>), typeof(string), typeof(AgentBlueprintReference), typeof(AgentDefinitionOptInKeys), typeof(CancellationToken))]
[CodeGenSuppress("UpdateAgentAsync", typeof(string), typeof(ProjectsAgentDefinition), typeof(IDictionary<string, string>), typeof(string), typeof(AgentBlueprintReference), typeof(AgentDefinitionOptInKeys), typeof(CancellationToken))]
[CodeGenSuppress("UpdateAgentFromManifest", typeof(string), typeof(string), typeof(IDictionary<string, BinaryData>), typeof(IDictionary<string, string>), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("UpdateAgentFromManifestAsync", typeof(string), typeof(string), typeof(IDictionary<string, BinaryData>), typeof(IDictionary<string, string>), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("GetSessions", typeof(string), typeof(int?), typeof(AgentListOrder?), typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("GetSessionsAsync", typeof(string), typeof(int?), typeof(AgentListOrder?), typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("GetSessions", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("GetSessionsAsync", typeof(string), typeof(int?), typeof(string), typeof(string), typeof(string), typeof(RequestOptions))]
[CodeGenSuppress("CreateSession", typeof(string), typeof(VersionIndicator), typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("CreateSessionAsync", typeof(string), typeof(VersionIndicator), typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("GetSession", typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("GetSessionAsync", typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("DeleteSession", typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("DeleteSessionAsync", typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("GetSessionLogStream", typeof(string), typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("GetSessionLogStreamAsync", typeof(string), typeof(string), typeof(string), typeof(CancellationToken))]
[CodeGenSuppress("AgentAdministrationClient", typeof(AuthenticationPolicy), typeof(Uri), typeof(AgentAdministrationClientOptions))]
public partial class AgentAdministrationClient
{
    private AgentToolboxes _cachedAgentsToolboxes;
    [Experimental("AAIP001")]
    private ProjectAgentSkills _cachedAgentSkills;
    private AgentOptimizationJobs _cachedAgentOptimizationJobs;
    private VoiceAgentsConversations _cachedAgentEndpointConversations;
    private VoiceAgentsTelephony _cachedAgentTelephony;
    [Experimental("AAIP001")]
    private TelephonyCampaigns _cachedAgentTelephonyCampaigns;
    private AgentOptimizationJobCandidates _cachedAgentOptimizationJobCandidates;
    /// <summary>
    /// Initializes a new <see cref="AgentAdministrationClient"/> with the specified
    /// service endpoint and authentication token provider.
    /// </summary>
    /// <param name="endpoint">The service endpoint to target.</param>
    /// <param name="tokenProvider">The token provider used to authenticate requests.</param>
    /// <param name="options">Optional client configuration options.</param>
    public AgentAdministrationClient(Uri endpoint, AuthenticationTokenProvider tokenProvider, AgentAdministrationClientOptions options = null)
    {
        Argument.AssertNotNull(endpoint, nameof(endpoint));
        Argument.AssertNotNull(tokenProvider, nameof(tokenProvider));
        options ??= new();

        Dictionary<string, object>[] _flows = new Dictionary<string, object>[]
        {
            new Dictionary<string, object>
            {
                { GetTokenOptions.ScopesPropertyName, new string[] { "https://ai.azure.com/.default" } },
                { GetTokenOptions.AuthorizationUrlPropertyName, "https://login.microsoftonline.com/common/oauth2/v2.0/authorize" }
            }
        };
        _endpoint = endpoint;
        Pipeline = ClientPipeline.Create(options, Array.Empty<PipelinePolicy>(), new PipelinePolicy[] {
            new UserAgentPolicy(typeof(InternalProjectsClient).Assembly),
            new BearerTokenPolicy(tokenProvider, _flows),
            new FoundryFeaturesPolicy("MemoryStores=V1Preview,WorkflowAgents=V1Preview,Evaluations=V1Preview,Schedules=V1Preview,RedTeams=V1Preview,AgentEndpoints=V1Preview,Skills=V1Preview,Insights=V1Preview,DataGenerationJobs=V1Preview,Models=V1Preview,Routines=V2Preview,DraftAgents=V1Preview,ModelRouterControls=V1Preview,DigitalWorker=V1Preview,GitHubCopilot=V1Preview,FineTuningSessions=V1Preview,MicrosoftCopilot=V1Preview", endpoint),
        }, Array.Empty<PipelinePolicy>());
        _modelReaderWriterOptions = options.ToWireOptions();
        _apiVersion = options.Version;
        ClientDiagnostics = new ClientDiagnostics(options, true);
    }

    /// <summary> Initializes a new instance of AgentsClient. </summary>
    /// <param name="endpoint"> Service endpoint. </param>
    /// <param name="options"> The options for configuring the client. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="endpoint"/> is null. </exception>
    public AgentAdministrationClient(Uri endpoint, AgentAdministrationClientOptions options)
    {
        Argument.AssertNotNull(endpoint, nameof(endpoint));

        options ??= new AgentAdministrationClientOptions();

        _endpoint = endpoint;
        Pipeline = ClientPipeline.Create(options, Array.Empty<PipelinePolicy>(), new PipelinePolicy[] {
            new UserAgentPolicy(typeof(AgentAdministrationClient).Assembly),
            new FoundryFeaturesPolicy(null, endpoint)
        }, Array.Empty<PipelinePolicy>());
        _modelReaderWriterOptions = options.ToWireOptions();
        _apiVersion = options.Version;
        ClientDiagnostics = new ClientDiagnostics(options, true);
    }

    internal AgentAdministrationClient(AuthenticationPolicy authenticationPolicy, Uri endpoint, AgentAdministrationClientOptions options)
    {
        Argument.AssertNotNull(endpoint, nameof(endpoint));
        options ??= new AgentAdministrationClientOptions();
        _endpoint = endpoint;
        _apiVersion = options.Version;
        PipelinePolicy[] policies = authenticationPolicy is null
            ? [new UserAgentPolicy(typeof(AgentAdministrationClient).Assembly), new FoundryFeaturesPolicy(null, endpoint)]
            : [new UserAgentPolicy(typeof(AgentAdministrationClient).Assembly), authenticationPolicy, new FoundryFeaturesPolicy(null, endpoint)];
        Pipeline = ClientPipeline.Create(options, Array.Empty<PipelinePolicy>(), policies, Array.Empty<PipelinePolicy>());
        _modelReaderWriterOptions = options.ToWireOptions();
        ClientDiagnostics = new ClientDiagnostics(options, true);
    }

    /// <summary> Retrieves the agent. </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult<ProjectsAgentRecord> GetAgent(string agentName, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        ClientResult result = GetAgent(agentName, cancellationToken.ToRequestOptions());
        return result.ToProjectAgentsResult<ProjectsAgentRecord>();
    }

    /// <summary> Retrieves the agent. </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult<ProjectsAgentRecord>> GetAgentAsync(string agentName, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        ClientResult result = await GetAgentAsync(agentName, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return result.ToProjectAgentsResult<ProjectsAgentRecord>();
    }

    /// <summary> Create a new agent version. </summary>
    /// <param name="agentName"> The name of the agent for which a new version should be created. </param>
    /// <param name="options"> Options, including the definition, for the new agent version to create. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="options"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult<ProjectsAgentVersion> CreateAgentVersion(string agentName, ProjectsAgentVersionCreationOptions options, string foundryFeatures = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(options, nameof(options));

        ClientResult result = CreateAgentVersion(
            agentName: agentName,
            content: BinaryContent.Create(ModelReaderWriter.Write(options, ModelSerializationExtensions.WireOptions, AzureAIProjectsAgentsContext.Default)),
            foundryFeatures: foundryFeatures,
            options: cancellationToken.ToRequestOptions());
        return result.ToProjectAgentsResult<ProjectsAgentVersion>();
    }

    /// <summary> Create a new agent version. </summary>
    /// <param name="agentName"> The name of the agent for which a new version should be created. </param>
    /// <param name="options"> Options, including the definition, for the new agent version to create. </param>
    /// <param name="foundryFeatures">Optional experimental features to be used.</param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="options"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult<ProjectsAgentVersion>> CreateAgentVersionAsync(string agentName, ProjectsAgentVersionCreationOptions options = null, string foundryFeatures = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(options, nameof(options));

        ClientResult result = await CreateAgentVersionAsync(
            agentName: agentName,
            content: BinaryContent.Create(ModelReaderWriter.Write(options, ModelSerializationExtensions.WireOptions, AzureAIProjectsAgentsContext.Default)),
            foundryFeatures: foundryFeatures,
            options: cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return result.ToProjectAgentsResult<ProjectsAgentVersion>();
    }

    /// <summary> Creates a new version of an agent from an agent manifest. </summary>
    /// <param name="agentName">The name of the agent to create a version for.</param>
    /// <param name="manifestId">The identifier of the agent manifest to use.</param>
    /// <param name="options">Options describing the manifest-based creation request.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public virtual ClientResult<ProjectsAgentVersion> CreateAgentVersionFromManifest(string agentName, string manifestId, AgentManifestOptions options = null, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(manifestId, nameof(manifestId));
        Argument.AssertNotNull(options, nameof(options));

        options ??= new();

        using BinaryContent content = BinaryContent.Create(options);
        ClientResult result = CreateAgentVersionFromManifest(agentName, content: content, options: cancellationToken.ToRequestOptions());
        return result.ToProjectAgentsResult<ProjectsAgentVersion>();
    }

    /// <summary> Creates a new version of an agent from an agent manifest. </summary>
    /// <param name="agentName">The name of the agent to create a version for.</param>
    /// <param name="manifestId">The identifier of the agent manifest to use.</param>
    /// <param name="options">Options describing the manifest-based creation request.</param>
    /// <param name="cancellationToken">The cancellation token to use.</param>
    public virtual async Task<ClientResult<ProjectsAgentVersion>> CreateAgentVersionFromManifestAsync(string agentName, string manifestId, AgentManifestOptions options = null, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(manifestId, nameof(manifestId));
        Argument.AssertNotNull(options, nameof(options));

        using BinaryContent content = BinaryContent.Create(options);
        ClientResult result = await CreateAgentVersionFromManifestAsync(agentName, content: content, options: cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return result.ToProjectAgentsResult<ProjectsAgentVersion>();
    }

    /// <summary> Returns the list of all agents. </summary>
    /// <param name="kind"> Filter agents by kind. If not provided, all agents are returned. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<ProjectsAgentRecord> GetAgents(ProjectsAgentKind? kind = default, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        return new InternalOpenAICollectionResultOfT<ProjectsAgentRecord>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAgentsRequest(
                    localCollectionOptions.Filters.Count > 0 ? localCollectionOptions.Filters[0] : null,
                    localCollectionOptions.Limit,
                    localCollectionOptions.Order,
                    localCollectionOptions.AfterId,
                    localCollectionOptions.BeforeId,
                    localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<ProjectsAgentRecord>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [kind?.ToString()]),
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Returns the list of all agents. </summary>
    /// <param name="kind"> Filter agents by kind. If not provided, all agents are returned. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<ProjectsAgentRecord> GetAgentsAsync(ProjectsAgentKind? kind = default, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        return new InternalOpenAIAsyncCollectionResultOfT<ProjectsAgentRecord>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAgentsRequest(
                    localCollectionOptions.Filters.Count > 0 ? localCollectionOptions.Filters[0] : null,
                    localCollectionOptions.Limit,
                    localCollectionOptions.Order,
                    localCollectionOptions.AfterId,
                    localCollectionOptions.BeforeId,
                    localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<ProjectsAgentRecord>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [kind?.ToString()]),
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Returns the list of versions of an agent. </summary>
    /// <param name="agentName"> The name of the agent to retrieve versions for. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<ProjectsAgentVersion> GetAgentVersions(string agentName, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        return GetAgentVersions(
            agentName: agentName,
            limit: limit,
            order: order,
            after: after,
            before: before,
            includeDrafts: default,
            cancellationToken: cancellationToken);
    }

    /// <summary> Returns the list of versions of an agent. </summary>
    /// <param name="includeDrafts"> (Preview) Whether to include draft versions in the listing. The service defaults to `false` if a value is not specified by the caller (only non-draft versions are returned). </param>
    /// <param name="agentName"> The name of the agent to retrieve versions for. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<ProjectsAgentVersion> GetAgentVersions(string agentName, bool? includeDrafts, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAICollectionResultOfT<ProjectsAgentVersion>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAgentVersionsRequest(
                    agentName: localCollectionOptions.ParentResourceId,
                    foundryFeatures: default,
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    includeDrafts: includeDrafts,
                    options: localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<ProjectsAgentVersion>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before)
            {
                ParentResourceId = agentName,
            },
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Returns the list of versions of an agent. </summary>
    /// <param name="agentName"> The name of the agent to retrieve versions for. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<ProjectsAgentVersion> GetAgentVersionsAsync(string agentName, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        return GetAgentVersionsAsync(
            agentName: agentName,
            limit: limit,
            order: order,
            after: after,
            before: before,
            includeDrafts: default,
            cancellationToken: cancellationToken);
    }
    /// <summary> Returns the list of versions of an agent. </summary>
    /// <param name = "includeDrafts" > (Preview)Whether to include draft versions in the listing.The service defaults to `false` if a value is not specified by the caller (only non-draft versions are returned). </param>
    /// <param name="agentName"> The name of the agent to retrieve versions for. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<ProjectsAgentVersion> GetAgentVersionsAsync(string agentName, bool? includeDrafts, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAIAsyncCollectionResultOfT<ProjectsAgentVersion>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetAgentVersionsRequest(
                    agentName: localCollectionOptions.ParentResourceId,
                    foundryFeatures: default,
                    limit: localCollectionOptions.Limit,
                    order: localCollectionOptions.Order,
                    after: localCollectionOptions.AfterId,
                    before: localCollectionOptions.BeforeId,
                    includeDrafts: includeDrafts,
                    options: localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<ProjectsAgentVersion>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before)
            {
                ParentResourceId = agentName,
            },
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Deletes an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult DeleteAgent(string agentName, CancellationToken cancellationToken = default)
    {
        return DeleteAgent(
            agentName: agentName,
            force: null,
            cancellationToken: cancellationToken
        );
    }

    /// <summary> Deletes an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the agent even if its versions have active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult DeleteAgent(string agentName, bool? force, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        ClientResult result = DeleteAgent(agentName, force, cancellationToken.ToRequestOptions());
        return result;
    }

    /// <summary> Deletes an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult> DeleteAgentAsync(string agentName, CancellationToken cancellationToken = default)
    {
        return await DeleteAgentAsync(
            agentName: agentName,
            force: null,
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
    }

    /// <summary> Deletes an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the agent even if its versions have active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult> DeleteAgentAsync(string agentName, bool? force, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        ClientResult result = await DeleteAgentAsync(agentName, force, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return result;
    }

    /// <summary> Deletes a specific version of an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult DeleteAgentVersion(string agentName, string agentVersion, CancellationToken cancellationToken = default)
    {
        return DeleteAgentVersion(
            agentName: agentName,
            agentVersion: agentVersion,
            force: null,
            cancellationToken: cancellationToken
        );
    }

    /// <summary> Deletes a specific version of an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the version even if it has active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult DeleteAgentVersion(string agentName, string agentVersion, bool? force, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        ClientResult result = DeleteAgentVersion(agentName, agentVersion, force, cancellationToken.ToRequestOptions());
        return result;
    }

    /// <summary> Deletes a specific version of an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult> DeleteAgentVersionAsync(string agentName, string agentVersion, CancellationToken cancellationToken = default)
    {
        return await DeleteAgentVersionAsync(
            agentName: agentName,
            agentVersion: agentVersion,
            force: null,
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
    }

    /// <summary> Deletes a specific version of an agent. </summary>
    /// <param name="agentName"> The name of the agent to delete. </param>
    /// <param name="agentVersion"> The version of the agent to delete. </param>
    /// <param name="force"> For Hosted Agents, if true, force-deletes the version even if it has active sessions, cascading deletion to all associated sessions. This value is not relevant for other Agent types. Defaults to false. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="agentVersion"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult> DeleteAgentVersionAsync(string agentName, string agentVersion, bool? force, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));

        ClientResult result = await DeleteAgentVersionAsync(agentName, agentVersion, force, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return result;
    }

    /// <summary>
    /// Creates a new session for an agent endpoint.
    /// The endpoint resolves the backing agent version from `version_indicator` and
    /// enforces session ownership using the provided isolation key for session-mutating operations.
    /// </summary>
    /// <param name="agentName"> The name of the agent to create a session for. </param>
    /// <param name="versionIndicator"> Determines which agent version backs the session. </param>
    /// <param name="agentSessionId"> Optional caller-provided session ID. If specified, it must be unique within the agent endpoint. Auto-generated if omitted. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="versionIndicator"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult<ProjectAgentSession> CreateSession(string agentName, VersionIndicator versionIndicator, string agentSessionId = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        CreateSessionContent spreadModel = new CreateSessionContent(agentSessionId, versionIndicator, default);
        ClientResult result = CreateSession(agentName, spreadModel, cancellationToken.ToRequestOptions());
        return ClientResult.FromValue((ProjectAgentSession)result, result.GetRawResponse());
    }

    /// <summary>
    /// Creates a new session for an agent endpoint.
    /// The endpoint resolves the backing agent version from `version_indicator` and
    /// enforces session ownership using the provided isolation key for session-mutating operations.
    /// </summary>
    /// <param name="agentName"> The name of the agent to create a session for. </param>
    /// <param name="versionIndicator"> Determines which agent version backs the session. </param>
    /// <param name="agentSessionId"> Optional caller-provided session ID. If specified, it must be unique within the agent endpoint. Auto-generated if omitted. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="versionIndicator"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult<ProjectAgentSession>> CreateSessionAsync(string agentName, VersionIndicator versionIndicator, string agentSessionId = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        CreateSessionContent spreadModel = new CreateSessionContent(agentSessionId, versionIndicator, default);
        ClientResult result = await CreateSessionAsync(agentName, spreadModel, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return ClientResult.FromValue((ProjectAgentSession)result, result.GetRawResponse());
    }

    /// <summary> Returns a list of sessions for the specified agent. </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual CollectionResult<ProjectAgentSession> GetSessions(string agentName, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        return new InternalOpenAICollectionResultOfT<ProjectAgentSession>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetSessionsRequest(
                    localCollectionOptions.Filters[0],
                    localCollectionOptions.Limit,
                    localCollectionOptions.Order,
                    localCollectionOptions.AfterId,
                    localCollectionOptions.BeforeId,
                    localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<ProjectAgentSession>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [agentName]),
            cancellationToken.ToRequestOptions());
    }

    /// <summary> Returns a list of sessions for the specified agent. </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="limit">
    /// A limit on the number of objects to be returned. Limit can range between 1 and 100, and the
    /// default is 20.
    /// </param>
    /// <param name="order">
    /// Sort order by the `created_at` timestamp of the objects. `asc` for ascending order and`desc`
    /// for descending order.
    /// </param>
    /// <param name="after">
    /// A cursor for use in pagination. `after` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include after=obj_foo in order to fetch the next page of the list.
    /// </param>
    /// <param name="before">
    /// A cursor for use in pagination. `before` is an object ID that defines your place in the list.
    /// For instance, if you make a list request and receive 100 objects, ending with obj_foo, your
    /// subsequent call can include before=obj_foo in order to fetch the previous page of the list.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual AsyncCollectionResult<ProjectAgentSession> GetSessionsAsync(string agentName, int? limit = default, AgentListOrder? order = default, string after = default, string before = default, CancellationToken cancellationToken = default)
    {
        return new InternalOpenAIAsyncCollectionResultOfT<ProjectAgentSession>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetSessionsRequest(
                    localCollectionOptions.Filters[0],
                    localCollectionOptions.Limit,
                    localCollectionOptions.Order,
                    localCollectionOptions.AfterId,
                    localCollectionOptions.BeforeId,
                    localRequestOptions),
            dataItemDeserializer: (e, o) => CustomSerializationHelpers.DeserializeProjectOpenAIType<ProjectAgentSession>(e, o),
            new InternalOpenAICollectionResultOptions(limit, order?.ToString(), after, before, filters: [agentName]),
            cancellationToken.ToRequestOptions());
    }

    /// <summary>
    /// Deletes a session synchronously.
    /// Returns 204 No Content when the session is deleted or does not exist.
    /// </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="sessionId"> The session identifier. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="sessionId"/>/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="sessionId"/>/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult DeleteSession(string agentName, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(sessionId, nameof(sessionId));

        RequestOptions options = cancellationToken.ToRequestOptions();
        using PipelineMessage message = CreateDeleteSessionRequest(agentName, sessionId, options);
        return ClientResult.FromResponse(Pipeline.ProcessMessage(message, options));
    }

    /// <summary>
    /// Deletes a session synchronously.
    /// Returns 204 No Content when the session is deleted or does not exist.
    /// </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="sessionId"> The session identifier. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult> DeleteSessionAsync(string agentName, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(sessionId, nameof(sessionId));

        RequestOptions options = cancellationToken.ToRequestOptions();
        using PipelineMessage message = CreateDeleteSessionRequest(agentName, sessionId, options);
        return ClientResult.FromResponse(await Pipeline.ProcessMessageAsync(message, options).ConfigureAwait(false));
    }

    /// <summary> Retrieves a session by ID. </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="sessionId"> The session identifier. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult<ProjectAgentSession> GetSession(string agentName, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(sessionId, nameof(sessionId));

        ClientResult result = GetSession(agentName, sessionId, cancellationToken.ToRequestOptions());
        return ClientResult.FromValue((ProjectAgentSession)result, result.GetRawResponse());
    }

    /// <summary> Retrieves a session by ID. </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="sessionId"> The session identifier. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult<ProjectAgentSession>> GetSessionAsync(string agentName, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(sessionId, nameof(sessionId));

        ClientResult result = await GetSessionAsync(agentName, sessionId, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return ClientResult.FromValue((ProjectAgentSession)result, result.GetRawResponse());
    }

    /// <summary>
    /// Stops a session.
    /// Returns 204 No Content when the stop succeeds.
    /// </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="sessionId"> The session identifier. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult StopSession(string agentName, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentName, nameof(sessionId));
        return StopSession(agentName, sessionId, cancellationToken.ToRequestOptions());
    }

    /// <summary>
    /// Stops a session.
    /// Returns 204 No Content when the stop succeeds.
    /// </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="sessionId"> The session identifier. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult> StopSessionAsync(string agentName, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentName, nameof(sessionId));
        return await StopSessionAsync(agentName, sessionId, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
    }

    /// <summary>
    /// Updates an agent endpoint.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="patchAgentOptions"> The configuration for the agent. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="patchAgentOptions"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    public virtual ClientResult<ProjectsAgentRecord> PatchAgent(string agentName, PatchAgentOptions patchAgentOptions, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(patchAgentOptions, nameof(patchAgentOptions));

        ClientResult result = PatchAgent(
            agentName: agentName,
            content: BinaryContent.Create(((IJsonModel<PatchAgentOptions>)patchAgentOptions).Write(ModelReaderWriterOptions.Json)),
            foundryFeatures: default,
            options: cancellationToken.ToRequestOptions());
        return ClientResult.FromValue((ProjectsAgentRecord)result, result.GetRawResponse());
    }

    /// <summary>
    /// Updates an agent endpoint.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent to retrieve. </param>
    /// <param name="patchAgentOptions"> The configuration for the agent. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="patchAgentOptions"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    public virtual async Task<ClientResult<ProjectsAgentRecord>> PatchAgentAsync(string agentName, PatchAgentOptions patchAgentOptions, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNull(patchAgentOptions, nameof(patchAgentOptions));

        ClientResult result = await PatchAgentAsync(
            agentName: agentName,
            content: BinaryContent.Create(((IJsonModel<PatchAgentOptions>)patchAgentOptions).Write(ModelReaderWriterOptions.Json)),
            foundryFeatures: default,
            options: cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return ClientResult.FromValue((ProjectsAgentRecord)result, result.GetRawResponse());
    }

    /// <summary>
    /// Streams console logs (stdout / stderr) for a specific hosted agent session
    /// as a Server-Sent Events (SSE) stream.
    /// Each SSE frame contains:
    /// <list type="bullet"><item><description>`event`: always `"log"`</description></item><item><description>`data`: a plain-text log line (currently JSON-formatted, but the schema</description></item></list>
    /// is not contractual and may include additional keys or change format
    /// over time — clients should treat it as an opaque string)
    /// Example SSE frames:
    /// ```
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:33:17.121Z","stream":"stdout","message":"Starting FoundryCBAgent server on port 8088"}
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:33:17.130Z","stream":"stderr","message":"INFO: Application startup complete."}
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:34:52.714Z","stream":"status","message":"Successfully connected to container"}
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:35:52.714Z","stream":"status","message":"No logs since last 60 seconds"}
    /// ```
    /// The stream remains open until the client disconnects or the server
    /// terminates the connection. Clients should handle reconnection as needed.
    /// </summary>
    /// <param name="agentName"> The name of the hosted agent. </param>
    /// <param name="agentVersion"> The version of the agent. </param>
    /// <param name="sessionId"> The session ID (maps to an ADC sandbox). </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/>, <paramref name="agentVersion"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/>, <paramref name="agentVersion"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    [Experimental("AAIP001")]
    public virtual ClientResult<SessionLogEvent> GetSessionLogStream(string agentName, string agentVersion, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));
        Argument.AssertNotNullOrEmpty(sessionId, nameof(sessionId));

        ClientResult result = GetSessionLogStream(agentName, agentVersion, sessionId, cancellationToken.ToRequestOptions());
        return ClientResult.FromValue((SessionLogEvent)result, result.GetRawResponse());
    }

    /// <summary>
    /// Streams console logs (stdout / stderr) for a specific hosted agent session
    /// as a Server-Sent Events (SSE) stream.
    /// Each SSE frame contains:
    /// <list type="bullet"><item><description>`event`: always `"log"`</description></item><item><description>`data`: a plain-text log line (currently JSON-formatted, but the schema</description></item></list>
    /// is not contractual and may include additional keys or change format
    /// over time — clients should treat it as an opaque string)
    /// Example SSE frames:
    /// ```
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:33:17.121Z","stream":"stdout","message":"Starting FoundryCBAgent server on port 8088"}
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:33:17.130Z","stream":"stderr","message":"INFO: Application startup complete."}
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:34:52.714Z","stream":"status","message":"Successfully connected to container"}
    /// event: log
    /// data: {"timestamp":"2026-03-10T09:35:52.714Z","stream":"status","message":"No logs since last 60 seconds"}
    /// ```
    /// The stream remains open until the client disconnects or the server
    /// terminates the connection. Clients should handle reconnection as needed.
    /// </summary>
    /// <param name="agentName"> The name of the hosted agent. </param>
    /// <param name="agentVersion"> The version of the agent. </param>
    /// <param name="sessionId"> The session ID (maps to an ADC sandbox). </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/>, <paramref name="agentVersion"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/>, <paramref name="agentVersion"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    [Experimental("AAIP001")]
    public virtual async Task<ClientResult<SessionLogEvent>> GetSessionLogStreamAsync(string agentName, string agentVersion, string sessionId, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(agentVersion, nameof(agentVersion));
        Argument.AssertNotNullOrEmpty(sessionId, nameof(sessionId));

        ClientResult result = await GetSessionLogStreamAsync(agentName, agentVersion, sessionId, cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return ClientResult.FromValue((SessionLogEvent)result, result.GetRawResponse());
    }

    /// <summary>
    /// CreateAgentVersionFromCode
    /// </summary>
    /// <param name="agentName">
    /// The unique name that identifies the agent. Name can be used to retrieve/update/delete the agent.
    /// <list type="bullet"><item><description>Must start and end with alphanumeric characters,</description></item><item><description>Can contain hyphens in the middle</description></item><item><description>Must not exceed 63 characters.</description></item></list>
    /// </param>
    /// <param name="filePath"> The path to the entry point file. </param>
    /// <param name="metadata">Metadata, including metadata itself, hosted agent definition and agent description. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/>, <paramref name="filePath"/> or is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="filePath"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    public virtual ClientResult<ProjectsAgentVersion> CreateAgentVersionFromCode(string agentName, string filePath, AgentVersionFromCodeMetadata metadata, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(filePath, nameof(filePath));

        BinaryData dataZip = FileHelper.CreateAndReadZipFileFromDirectory(filePath);
        string codeZipSha256 = FileHelper.GetSha256Sum(dataZip);
        using MultiPartFormDataBinaryContent content = new();
        BinaryData metadataPart = ModelReaderWriter.Write(metadata, ModelSerializationExtensions.WireOptions, AzureAIProjectsAgentsContext.Default);
        content.Add(metadataPart.ToString(), name: "metadata", contentType: "application/json");
        content.Add(dataZip, name: "code", filename: $"{Path.GetFileName(filePath)}.zip", contentType: "application/zip");
        ClientResult result = CreateAgentVersionFromCode(
            agentName: agentName,
            codeZipSha256: codeZipSha256,
            content: content,
            contentType: content.ContentType,
            options: cancellationToken.ToRequestOptions());
        return ClientResult.FromValue((ProjectsAgentVersion)result, result.GetRawResponse());
    }

    /// <summary>
    /// CreateAgentVersionFromCode
    /// </summary>
    /// <param name="agentName">
    /// The unique name that identifies the agent. Name can be used to retrieve/update/delete the agent.
    /// <list type="bullet"><item><description>Must start and end with alphanumeric characters,</description></item><item><description>Can contain hyphens in the middle</description></item><item><description>Must not exceed 63 characters.</description></item></list>
    /// </param>
    /// <param name="filePath"> The path to the entry point file. </param>
    /// <param name="metadata">Metadata, including metadata itself, hosted agent definition and agent description. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/>, <paramref name="filePath"/> or is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="filePath"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    public virtual async Task<ClientResult<ProjectsAgentVersion>> CreateAgentVersionFromCodeAsync(string agentName, string filePath, AgentVersionFromCodeMetadata metadata, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(filePath, nameof(filePath));

        BinaryData dataZip = FileHelper.CreateAndReadZipFileFromDirectory(filePath);
        string codeZipSha256 = FileHelper.GetSha256Sum(dataZip);
        using MultiPartFormDataBinaryContent content = new();
        BinaryData metadataPart = ModelReaderWriter.Write(metadata, ModelSerializationExtensions.WireOptions, AzureAIProjectsAgentsContext.Default);
        content.Add(metadataPart.ToString(), name: "metadata", contentType: "application/json");
        content.Add(dataZip, name: "code", filename: $"{Path.GetFileName(filePath)}.zip", contentType: "application/zip");
        ClientResult result = await CreateAgentVersionFromCodeAsync(
            agentName: agentName,
            codeZipSha256: codeZipSha256,
            content: content,
            contentType: content.ContentType,
            options: cancellationToken.ToRequestOptions()).ConfigureAwait(false);
        return ClientResult.FromValue((ProjectsAgentVersion)result, result.GetRawResponse());
    }

    /// <summary>
    /// Download the code zip for the latest version of a code-based hosted agent. And unpacks ut to the user directory; returns the zip content as a binary data.
    /// Returns the previously-uploaded zip (`application/zip`).
    /// The SHA-256 digest of the returned bytes matches the `content_hash` on the latest version's `code_configuration`.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent whose latest-version code zip should be downloaded. </param>
    /// <param name="path"> The path to save the agent code. </param>
    /// <param name="agentVersion">
    /// The version of the agent whose code zip should be downloaded.
    /// If omitted, the latest version's code zip is returned.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="path"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="path"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    public virtual ClientResult<BinaryData> DownloadAgentCode(string agentName, string path, string agentVersion = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(path, nameof(path));

        ClientResult result = DownloadAgentCode(
            agentName: agentName,
            agentVersion: agentVersion,
            options: cancellationToken.ToRequestOptions()
        );
        BinaryData data = result.GetRawResponse().Content;
        FileHelper.SaveAndUnzipData(path, data);
        return ClientResult.FromValue(result.GetRawResponse().Content, result.GetRawResponse());
    }

    /// <summary>
    /// Download the code zip for the latest version of a code-based hosted agent and unpacks it to the user directory; returns the zip content as a binary data.
    /// Returns the previously-uploaded zip (`application/zip`).
    /// The SHA-256 digest of the returned bytes matches the `content_hash` on the latest version's `code_configuration`.
    /// <list type="bullet">
    /// <item>
    /// <description> This <see href="https://aka.ms/azsdk/net/protocol-methods">protocol method</see> allows explicit creation of the request and processing of the response for advanced scenarios. </description>
    /// </item>
    /// </list>
    /// </summary>
    /// <param name="agentName"> The name of the agent whose latest-version code zip should be downloaded. </param>
    /// <param name="path"> The path to save the agent code. </param>
    /// <param name="agentVersion">
    /// The version of the agent whose code zip should be downloaded.
    /// If omitted, the latest version's code zip is returned.
    /// </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="path"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="path"/> is an empty string, and was expected to be non-empty. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    /// <returns> The response returned from the service. </returns>
    public virtual async Task<ClientResult<BinaryData>> DownloadAgentCodeAsync(string agentName, string path, string agentVersion = default, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNullOrEmpty(path, nameof(path));

        ClientResult result = await DownloadAgentCodeAsync(
            agentName: agentName,
            agentVersion: agentVersion,
            options: cancellationToken.ToRequestOptions()
        ).ConfigureAwait(false);
        BinaryData data = result.GetRawResponse().Content;
        FileHelper.SaveAndUnzipData(path, data);
        return ClientResult.FromValue(result.GetRawResponse().Content, result.GetRawResponse());
    }

    /// <summary> Gets the lazily-initialized agent toolboxes sub-client. </summary>
    public virtual AgentToolboxes GetAgentToolboxes()
    {
        return Volatile.Read(ref _cachedAgentsToolboxes) ?? Interlocked.CompareExchange(ref _cachedAgentsToolboxes, new AgentToolboxes(ClientDiagnostics, Pipeline, _endpoint, _apiVersion), null) ?? _cachedAgentsToolboxes;
    }

    /// <summary> Gets the lazily-initialized project agent skills sub-client. </summary>
    [Experimental("AAIP001")]
    public virtual ProjectAgentSkills GetAgentSkills()
    {
        return Volatile.Read(ref _cachedAgentSkills) ?? Interlocked.CompareExchange(ref _cachedAgentSkills, new ProjectAgentSkills(ClientDiagnostics, Pipeline, _endpoint, _apiVersion), null) ?? _cachedAgentSkills;
    }

    /// <summary> Gets the lazily-initialized agent session files sub-client. </summary>
    /// <param name="agentName"> The name of the agent. </param>
    /// <param name="sessionId"> The session ID. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is null. </exception>
    /// <exception cref="ArgumentException"> <paramref name="agentName"/> or <paramref name="sessionId"/> is an empty string, and was expected to be non-empty. </exception>
    public virtual AgentSessionFiles GetAgentSessionFiles(string agentName, string sessionId)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));
        Argument.AssertNotNullOrEmpty(sessionId, nameof(sessionId));
        return new AgentSessionFiles(ClientDiagnostics, Pipeline, _endpoint, _apiVersion, agentName, sessionId);
    }

    /// <summary> Gets the lazily-initialized agent optimization jobs sub-client. </summary>
    public virtual AgentOptimizationJobs GetAgentOptimizationJobs()
    {
        return Volatile.Read(ref _cachedAgentOptimizationJobs) ?? Interlocked.CompareExchange(ref _cachedAgentOptimizationJobs, new AgentOptimizationJobs(ClientDiagnostics, Pipeline, _endpoint, _apiVersion), null) ?? _cachedAgentOptimizationJobs;
    }

    /// <summary> Gets the client for the voice Agent. </summary>
    public virtual VoiceAgentsConversations GetVoiceAgentEndpointConversations()
    {
        return Volatile.Read(ref _cachedAgentEndpointConversations) ?? Interlocked.CompareExchange(ref _cachedAgentEndpointConversations, new VoiceAgentsConversations(ClientDiagnostics, Pipeline, _endpoint, _apiVersion), null) ?? _cachedAgentEndpointConversations;
    }

    /// <summary>
    /// Gets the AgentTelephony sub-client.
    /// </summary>
    public virtual VoiceAgentsTelephony GetVoiceAgentTelephony()
    {
        return Volatile.Read(ref _cachedAgentTelephony) ?? Interlocked.CompareExchange(ref _cachedAgentTelephony, new InternalVoiceAgentsTelephonyClient(ClientDiagnostics, Pipeline, _endpoint, _apiVersion), null) ?? _cachedAgentTelephony;
    }

    /// <summary> Gets the client for telephony campaigns owned by voice agents. </summary>
    [Experimental("AAIP001")]
    public virtual TelephonyCampaigns GetBetaVoiceAgentTelephonyCampaigns()
    {
        return Volatile.Read(ref _cachedAgentTelephonyCampaigns) ?? Interlocked.CompareExchange(ref _cachedAgentTelephonyCampaigns, new TelephonyCampaigns(ClientDiagnostics, Pipeline, _endpoint, _apiVersion), null) ?? _cachedAgentTelephonyCampaigns;
    }

    /// <summary>
    /// Generates and creates an agent from kind-specific high-level inputs.
    /// The generated definition remains fully editable through the standard agent versioning operations.
    /// </summary>
    /// <param name="body"> The kind-specific inputs for generating and creating an agent. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="body"/> is null. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual ClientResult<ProjectsAgentRecord> GenerateAgent(GenerateVoiceAgentContent body, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNull(body, nameof(body));

        return GenerateAgent(
            body: ModelReaderWriter.Write(body, ModelReaderWriterOptions.Json, AzureAIProjectsAgentsContext.Default),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Generates and creates an agent from kind-specific high-level inputs.
    /// The generated definition remains fully editable through the standard agent versioning operations.
    /// </summary>
    /// <param name="body"> The kind-specific inputs for generating and creating an agent. </param>
    /// <param name="cancellationToken"> The cancellation token that can be used to cancel the operation. </param>
    /// <exception cref="ArgumentNullException"> <paramref name="body"/> is null. </exception>
    /// <exception cref="ClientResultException"> Service returned a non-success status code. </exception>
    public virtual async Task<ClientResult<ProjectsAgentRecord>> GenerateAgentAsync(GenerateVoiceAgentContent body, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNull(body, nameof(body));

        return await GenerateAgentAsync(
            body: ModelReaderWriter.Write(body, ModelReaderWriterOptions.Json, AzureAIProjectsAgentsContext.Default),
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
    }
    /// <summary> Initializes a new instance of AgentOptimizationJobCandidates. </summary>
    public virtual AgentOptimizationJobCandidates GetAgentOptimizationJobCandidates()
    {
        return Volatile.Read(ref _cachedAgentOptimizationJobCandidates) ?? Interlocked.CompareExchange(ref _cachedAgentOptimizationJobCandidates, new AgentOptimizationJobCandidates(ClientDiagnostics, Pipeline, _endpoint, _apiVersion), null) ?? _cachedAgentOptimizationJobCandidates;
    }
}
