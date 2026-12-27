// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager;
using Azure.ResourceManager.PolicyInsights.Models;

namespace Azure.ResourceManager.PolicyInsights.Mocking
{
    /// <summary>
    /// A class to add extension methods to <see cref="Azure.ResourceManager.Resources.SubscriptionPolicyDefinitionResource"/>.
    /// Mirrors the GA shape: re-hosts PolicyEvents query results from generic <c>ArmClient</c> scope
    /// onto the more discoverable <c>SubscriptionPolicyDefinitionResource</c>, named simply
    /// <c>GetPolicyEventQueryResults[Async]</c>.
    /// </summary>
    public partial class MockablePolicyInsightsSubscriptionPolicyDefinitionResource : ArmResource
    {
        private ClientDiagnostics _policyEventsClientDiagnostics;
        private PolicyEvents _policyEventsRestClient;
        private ClientDiagnostics _policyStatesClientDiagnostics;
        private PolicyStates _policyStatesRestClient;

        /// <summary> Initializes a new instance of <see cref="MockablePolicyInsightsSubscriptionPolicyDefinitionResource"/> for mocking. </summary>
        protected MockablePolicyInsightsSubscriptionPolicyDefinitionResource()
        {
        }

        /// <summary> Initializes a new instance of <see cref="MockablePolicyInsightsSubscriptionPolicyDefinitionResource"/>. </summary>
        /// <param name="client"> The client parameters to use in these operations. </param>
        /// <param name="id"> The identifier of the resource that is the target of operations. </param>
        internal MockablePolicyInsightsSubscriptionPolicyDefinitionResource(ArmClient client, ResourceIdentifier id) : base(client, id)
        {
        }

        private ClientDiagnostics PolicyEventsClientDiagnostics => _policyEventsClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.PolicyInsights.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);

        private PolicyEvents PolicyEventsRestClient => _policyEventsRestClient ??= new PolicyEvents(PolicyEventsClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2024-10-01");

        private ClientDiagnostics PolicyStatesClientDiagnostics => _policyStatesClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.PolicyInsights.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);

        private PolicyStates PolicyStatesRestClient => _policyStatesRestClient ??= new PolicyStates(PolicyStatesClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2024-10-01");

        /// <summary>
        /// Queries policy events for the subscription level policy definition.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/providers/Microsoft.Authorization/policyDefinitions/{policyDefinitionName}/providers/Microsoft.PolicyInsights/policyEvents/{policyEventsResource}/queryResults. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyEventsOperationGroup_ListQueryResultsForPolicyDefinition. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="policyEventType"> The name of the virtual resource under PolicyEvents resource type; only "default" is allowed. </param>
        /// <param name="policyQuerySettings"> Optional OData query parameters. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="PolicyEvent"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<PolicyEvent> GetPolicyEventQueryResultsAsync(PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new PolicyEvents.GetQueryResultsForPolicyDefinitionPolicyEventsAsyncCollectionResultOfT(
                PolicyEventsRestClient,
                Id.SubscriptionId,
                policyEventType.ToString(),
                Id.Name,
                policyQuerySettings?.Top,
                policyQuerySettings?.OrderBy,
                policyQuerySettings?.Select,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                policyQuerySettings?.Apply,
                policyQuerySettings?.SkipToken,
                context,
                "MockablePolicyInsightsSubscriptionPolicyDefinitionResource.GetPolicyEventQueryResults");
        }

        /// <summary>
        /// Queries policy events for the subscription level policy definition.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/providers/Microsoft.Authorization/policyDefinitions/{policyDefinitionName}/providers/Microsoft.PolicyInsights/policyEvents/{policyEventType}/queryResults. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyEventsOperationGroup_ListQueryResultsForPolicyDefinition. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="policyEventType"> The name of the virtual resource under PolicyEvents resource type; only "default" is allowed. </param>
        /// <param name="policyQuerySettings"> Optional OData query parameters. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="PolicyEvent"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<PolicyEvent> GetPolicyEventQueryResults(PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new PolicyEvents.GetQueryResultsForPolicyDefinitionPolicyEventsCollectionResultOfT(
                PolicyEventsRestClient,
                Id.SubscriptionId,
                policyEventType.ToString(),
                Id.Name,
                policyQuerySettings?.Top,
                policyQuerySettings?.OrderBy,
                policyQuerySettings?.Select,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                policyQuerySettings?.Apply,
                policyQuerySettings?.SkipToken,
                context,
                "MockablePolicyInsightsSubscriptionPolicyDefinitionResource.GetPolicyEventQueryResults");
        }

        /// <summary> Queries policy states for the subscription level policy definition. </summary>
        /// <param name="policyStateType"> The virtual resource under PolicyStates resource type. </param>
        /// <param name="policyQuerySettings"> Optional OData query parameters. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual AsyncPageable<PolicyState> GetPolicyStateQueryResultsAsync(PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyStates.GetQueryResultsForPolicyDefinitionPolicyStatesAsyncCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                policyStateType.ToString(),
                Id.Name,
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context,
                "MockablePolicyInsightsSubscriptionPolicyDefinitionResource.GetPolicyStateQueryResults");
        }

        /// <summary> Queries policy states for the subscription level policy definition. </summary>
        public virtual Pageable<PolicyState> GetPolicyStateQueryResults(PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyStates.GetQueryResultsForPolicyDefinitionPolicyStatesCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                policyStateType.ToString(),
                Id.Name,
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context,
                "MockablePolicyInsightsSubscriptionPolicyDefinitionResource.GetPolicyStateQueryResults");
        }

        /// <summary>
        /// Summarizes policy states for the subscription level policy definition.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/providers/{authorizationNamespace}/policyDefinitions/{policyDefinitionName}/providers/Microsoft.PolicyInsights/policyStates/{policyStatesSummaryResource}/summarize. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyStatesOperationGroup_SummarizeForPolicyDefinition. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="policyStateSummaryType"></param>
        /// <param name="policyQuerySettings"></param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="PolicySummary"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<PolicySummary> SummarizePolicyStatesAsync(PolicyStateSummaryType policyStateSummaryType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new PolicyStates.SummarizeForPolicyDefinitionPolicyStatesAsyncCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                policyStateSummaryType.ToString(),
                Id.Name,
                policyQuerySettings?.Top,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                context,
                "MockablePolicyInsightsSubscriptionPolicyDefinitionResource.SummarizePolicyStates");
        }

        /// <summary>
        /// Summarizes policy states for the subscription level policy definition.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/providers/{authorizationNamespace}/policyDefinitions/{policyDefinitionName}/providers/Microsoft.PolicyInsights/policyStates/{policyStatesSummaryResource}/summarize. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyStatesOperationGroup_SummarizeForPolicyDefinition. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="policyStateSummaryType"></param>
        /// <param name="policyQuerySettings"></param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="PolicySummary"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<PolicySummary> SummarizePolicyStates(PolicyStateSummaryType policyStateSummaryType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new PolicyStates.SummarizeForPolicyDefinitionPolicyStatesCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                policyStateSummaryType.ToString(),
                Id.Name,
                policyQuerySettings?.Top,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                context,
                "MockablePolicyInsightsSubscriptionPolicyDefinitionResource.SummarizePolicyStates");
        }
    }
}
