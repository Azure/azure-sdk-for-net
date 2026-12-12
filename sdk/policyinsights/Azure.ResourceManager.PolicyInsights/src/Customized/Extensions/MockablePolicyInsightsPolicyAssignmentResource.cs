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
    /// A class to add extension methods to <see cref="Azure.ResourceManager.Resources.PolicyAssignmentResource"/>.
    /// Re-hosts PolicyEvents/PolicyStates/Summarize from generic <c>ArmClient</c> scope. Internally branches on
    /// whether the assignment is at subscription or resource-group level (<c>Id.ResourceGroupName</c>).
    /// </summary>
    public partial class MockablePolicyInsightsPolicyAssignmentResource : ArmResource
    {
        private ClientDiagnostics _policyEventsClientDiagnostics;
        private PolicyEvents _policyEventsRestClient;
        private ClientDiagnostics _policyStatesClientDiagnostics;
        private PolicyStates _policyStatesRestClient;

        /// <summary> Initializes a new instance of <see cref="MockablePolicyInsightsPolicyAssignmentResource"/> for mocking. </summary>
        protected MockablePolicyInsightsPolicyAssignmentResource()
        {
        }

        /// <summary> Initializes a new instance of <see cref="MockablePolicyInsightsPolicyAssignmentResource"/>. </summary>
        /// <param name="client"> The client parameters to use in these operations. </param>
        /// <param name="id"> The identifier of the resource that is the target of operations. </param>
        internal MockablePolicyInsightsPolicyAssignmentResource(ArmClient client, ResourceIdentifier id) : base(client, id)
        {
        }

        private ClientDiagnostics PolicyEventsClientDiagnostics => _policyEventsClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.PolicyInsights.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);
        private PolicyEvents PolicyEventsRestClient => _policyEventsRestClient ??= new PolicyEvents(PolicyEventsClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2024-10-01");
        private ClientDiagnostics PolicyStatesClientDiagnostics => _policyStatesClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.PolicyInsights.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);
        private PolicyStates PolicyStatesRestClient => _policyStatesRestClient ??= new PolicyStates(PolicyStatesClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2024-10-01");

        /// <summary> Queries policy events for the policy assignment (sub or RG scope). </summary>
        public virtual AsyncPageable<PolicyEvent> GetPolicyEventQueryResultsAsync(PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            string diag = "MockablePolicyInsightsPolicyAssignmentResource.GetPolicyEventQueryResults";
            if (Id.ResourceGroupName != null)
            {
                return new PolicyEvents.GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyEventsAsyncCollectionResultOfT(
                    PolicyEventsRestClient,
                    Id.SubscriptionId, Id.ResourceGroupName, policyEventType.ToString(), Id.Name,
                    policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                    policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                    policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                    context, diag);
            }
            return new PolicyEvents.GetQueryResultsForSubscriptionLevelPolicyAssignmentPolicyEventsAsyncCollectionResultOfT(
                PolicyEventsRestClient,
                Id.SubscriptionId, policyEventType.ToString(), Id.Name,
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, diag);
        }

        /// <summary> Queries policy events for the policy assignment (sub or RG scope). </summary>
        public virtual Pageable<PolicyEvent> GetPolicyEventQueryResults(PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            string diag = "MockablePolicyInsightsPolicyAssignmentResource.GetPolicyEventQueryResults";
            if (Id.ResourceGroupName != null)
            {
                return new PolicyEvents.GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyEventsCollectionResultOfT(
                    PolicyEventsRestClient,
                    Id.SubscriptionId, Id.ResourceGroupName, policyEventType.ToString(), Id.Name,
                    policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                    policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                    policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                    context, diag);
            }
            return new PolicyEvents.GetQueryResultsForSubscriptionLevelPolicyAssignmentPolicyEventsCollectionResultOfT(
                PolicyEventsRestClient,
                Id.SubscriptionId, policyEventType.ToString(), Id.Name,
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, diag);
        }

        /// <summary> Queries policy states for the policy assignment (sub or RG scope). </summary>
        public virtual AsyncPageable<PolicyState> GetPolicyStateQueryResultsAsync(PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            string diag = "MockablePolicyInsightsPolicyAssignmentResource.GetPolicyStateQueryResults";
            if (Id.ResourceGroupName != null)
            {
                return new PolicyStates.GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyStatesAsyncCollectionResultOfT(
                    PolicyStatesRestClient,
                    Id.SubscriptionId, Id.ResourceGroupName, policyStateType.ToString(), Id.Name,
                    policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                    policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                    policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                    context, diag);
            }
            return new PolicyStates.GetQueryResultsForSubscriptionLevelPolicyAssignmentPolicyStatesAsyncCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId, policyStateType.ToString(), Id.Name,
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, diag);
        }

        /// <summary> Queries policy states for the policy assignment (sub or RG scope). </summary>
        public virtual Pageable<PolicyState> GetPolicyStateQueryResults(PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            string diag = "MockablePolicyInsightsPolicyAssignmentResource.GetPolicyStateQueryResults";
            if (Id.ResourceGroupName != null)
            {
                return new PolicyStates.GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyStatesCollectionResultOfT(
                    PolicyStatesRestClient,
                    Id.SubscriptionId, Id.ResourceGroupName, policyStateType.ToString(), Id.Name,
                    policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                    policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                    policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                    context, diag);
            }
            return new PolicyStates.GetQueryResultsForSubscriptionLevelPolicyAssignmentPolicyStatesCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId, policyStateType.ToString(), Id.Name,
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, diag);
        }

        /// <summary>
        /// Summarizes policy states for the policy assignment (sub or RG scope).
        /// Routes to <c>PolicyStatesOperationGroup_SummarizeForResourceGroupLevelPolicyAssignment</c> when <see cref="Core.ResourceIdentifier.ResourceGroupName"/> is set,
        /// otherwise <c>PolicyStatesOperationGroup_SummarizeForSubscriptionLevelPolicyAssignment</c>.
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
            if (Id.ResourceGroupName != null)
            {
                return new PolicyStates.SummarizeForResourceGroupLevelPolicyAssignmentPolicyStatesAsyncCollectionResultOfT(
                    PolicyStatesRestClient,
                    Id.SubscriptionId,
                    Id.ResourceGroupName,
                    policyStateSummaryType.ToString(),
                    Id.Name,
                    policyQuerySettings?.Top,
                    policyQuerySettings?.From,
                    policyQuerySettings?.To,
                    policyQuerySettings?.Filter,
                    context,
                    "MockablePolicyInsightsPolicyAssignmentResource.SummarizePolicyStates");
            }
            return new PolicyStates.SummarizeForSubscriptionLevelPolicyAssignmentPolicyStatesAsyncCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                policyStateSummaryType.ToString(),
                Id.Name,
                policyQuerySettings?.Top,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                context,
                "MockablePolicyInsightsPolicyAssignmentResource.SummarizePolicyStates");
        }

        /// <summary>
        /// Summarizes policy states for the policy assignment (sub or RG scope).
        /// Routes to <c>PolicyStatesOperationGroup_SummarizeForResourceGroupLevelPolicyAssignment</c> when <see cref="Core.ResourceIdentifier.ResourceGroupName"/> is set,
        /// otherwise <c>PolicyStatesOperationGroup_SummarizeForSubscriptionLevelPolicyAssignment</c>.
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
            if (Id.ResourceGroupName != null)
            {
                return new PolicyStates.SummarizeForResourceGroupLevelPolicyAssignmentPolicyStatesCollectionResultOfT(
                    PolicyStatesRestClient,
                    Id.SubscriptionId,
                    Id.ResourceGroupName,
                    policyStateSummaryType.ToString(),
                    Id.Name,
                    policyQuerySettings?.Top,
                    policyQuerySettings?.From,
                    policyQuerySettings?.To,
                    policyQuerySettings?.Filter,
                    context,
                    "MockablePolicyInsightsPolicyAssignmentResource.SummarizePolicyStates");
            }
            return new PolicyStates.SummarizeForSubscriptionLevelPolicyAssignmentPolicyStatesCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                policyStateSummaryType.ToString(),
                Id.Name,
                policyQuerySettings?.Top,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                context,
                "MockablePolicyInsightsPolicyAssignmentResource.SummarizePolicyStates");
        }
    }
}
