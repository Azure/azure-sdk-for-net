// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Threading;

namespace Azure.AI.Projects.Agents;

// Override the existing virtual methods so generated paging stays untouched.
internal sealed class InternalVoiceAgentsTelephonyClient : BetaVoiceAgentsTelephony
{
    internal InternalVoiceAgentsTelephonyClient(ClientDiagnostics clientDiagnostics, ClientPipeline pipeline, Uri endpoint, string apiVersion)
        : base(clientDiagnostics, pipeline, endpoint, apiVersion)
    {
    }

    internal override CollectionResult GetTelephonyCalls(string agentName, string foundryFeatures, string provider, string status, DateTimeOffset? startedAfter, DateTimeOffset? startedBefore, int? limit, string order, string after, string before, RequestOptions options)
        => CreateTelephonyCallsCollection(agentName, foundryFeatures, provider, status, startedAfter, startedBefore, limit, order, after, before, options);

    internal override AsyncCollectionResult GetTelephonyCallsAsync(string agentName, string foundryFeatures, string provider, string status, DateTimeOffset? startedAfter, DateTimeOffset? startedBefore, int? limit, string order, string after, string before, RequestOptions options)
        => CreateTelephonyCallsAsyncCollection(agentName, foundryFeatures, provider, status, startedAfter, startedBefore, limit, order, after, before, options);

    internal override CollectionResult<TelephonyCallSummary> GetTelephonyCalls(string agentName, AgentDefinitionOptInKeys? foundryFeatures, TelephonyProvider? provider, TelephonyCallStatus? status, DateTimeOffset? startedAfter, DateTimeOffset? startedBefore, int? limit, AgentListOrder? order, string after, string before, CancellationToken cancellationToken)
        => CreateTelephonyCallsCollection(agentName, foundryFeatures?.ToSerialString(), provider?.ToString(), status?.ToString(), startedAfter, startedBefore, limit, order?.ToString(), after, before, cancellationToken.ToRequestOptions());

    internal override AsyncCollectionResult<TelephonyCallSummary> GetTelephonyCallsAsync(string agentName, AgentDefinitionOptInKeys? foundryFeatures, TelephonyProvider? provider, TelephonyCallStatus? status, DateTimeOffset? startedAfter, DateTimeOffset? startedBefore, int? limit, AgentListOrder? order, string after, string before, CancellationToken cancellationToken)
        => CreateTelephonyCallsAsyncCollection(agentName, foundryFeatures?.ToSerialString(), provider?.ToString(), status?.ToString(), startedAfter, startedBefore, limit, order?.ToString(), after, before, cancellationToken.ToRequestOptions());

    internal override CollectionResult<TelephonyCallJob> GetTelephonyCallJobs(string agentName, int? limit, AgentListOrder? order, string after, string before, TelephonyCallJobStatus? status, string campaignName, CancellationToken cancellationToken)
        => CreateCallJobsCollection(agentName, limit, order?.ToString(), after, before, status?.ToString(), campaignName, cancellationToken.ToRequestOptions());

    internal override AsyncCollectionResult<TelephonyCallJob> GetTelephonyCallJobsAsync(string agentName, int? limit, AgentListOrder? order, string after, string before, TelephonyCallJobStatus? status, string campaignName, CancellationToken cancellationToken)
        => CreateCallJobsAsyncCollection(agentName, limit, order?.ToString(), after, before, status?.ToString(), campaignName, cancellationToken.ToRequestOptions());

    internal override CollectionResult GetTelephonyCallJobs(string agentName, int? limit, string order, string after, string before, string status, string campaignName, RequestOptions options)
        => CreateCallJobsCollection(agentName, limit, order, after, before, status, campaignName, options);

    internal override AsyncCollectionResult GetTelephonyCallJobsAsync(string agentName, int? limit, string order, string after, string before, string status, string campaignName, RequestOptions options)
        => CreateCallJobsAsyncCollection(agentName, limit, order, after, before, status, campaignName, options);

    private CollectionResult<TelephonyCallJob> CreateCallJobsCollection(string agentName, int? limit, string order, string after, string before, string status, string campaignName, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAICollectionResultOfT<TelephonyCallJob>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetTelephonyCallJobsRequest(
                    agentName, localCollectionOptions.Limit, localCollectionOptions.Order,
                    localCollectionOptions.AfterId, localCollectionOptions.BeforeId,
                    status, campaignName, localRequestOptions),
            dataItemDeserializer: (e, o) => TelephonyCallJob.DeserializeTelephonyCallJob(e, o),
            new InternalOpenAICollectionResultOptions(limit, order, after, before) { UseBeforeAsContinuation = true },
            options);
    }

    private AsyncCollectionResult<TelephonyCallJob> CreateCallJobsAsyncCollection(string agentName, int? limit, string order, string after, string before, string status, string campaignName, RequestOptions options)
    {
        Argument.AssertNotNullOrEmpty(agentName, nameof(agentName));

        return new InternalOpenAIAsyncCollectionResultOfT<TelephonyCallJob>(
            Pipeline,
            messageGenerator: (localCollectionOptions, localRequestOptions)
                => CreateGetTelephonyCallJobsRequest(
                    agentName, localCollectionOptions.Limit, localCollectionOptions.Order,
                    localCollectionOptions.AfterId, localCollectionOptions.BeforeId,
                    status, campaignName, localRequestOptions),
            dataItemDeserializer: (e, o) => TelephonyCallJob.DeserializeTelephonyCallJob(e, o),
            new InternalOpenAICollectionResultOptions(limit, order, after, before) { UseBeforeAsContinuation = true },
            options);
    }
}
