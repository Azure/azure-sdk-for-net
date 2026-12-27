// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.PolicyInsights.Models;

namespace Azure.ResourceManager.PolicyInsights.Mocking
{
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("CheckAtResourceGroupScopeAsync", typeof(CheckPolicyRestrictionsContent), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("CheckAtResourceGroupScope", typeof(CheckPolicyRestrictionsContent), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroupAsync", typeof(PolicyEventType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroup", typeof(PolicyEventType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroupAsync", typeof(PolicyStateType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroup", typeof(PolicyStateType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("SummarizeForResourceGroupAsync", typeof(PolicyStateSummaryType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("SummarizeForResourceGroup", typeof(PolicyStateSummaryType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroupAsync", typeof(PolicyTrackedResourceType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroup", typeof(PolicyTrackedResourceType), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    // ComponentPolicyStates — fix queryOptions forwarding (generator bug #59950)
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroupComponentPolicyStatesAsync", typeof(ComponentPolicyStatesResource), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    [Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppress("GetQueryResultsForResourceGroupComponentPolicyStates", typeof(ComponentPolicyStatesResource), typeof(PolicyQuerySettings), typeof(CancellationToken))]
    public partial class MockablePolicyInsightsResourceGroupResource
    {
        /// <summary>
        /// Checks what restrictions Azure Policy will place on a resource within a resource group. Use this when the resource group the resource will be created in is already known.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.PolicyInsights/checkPolicyRestrictions. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyRestrictionsOperationGroup_CheckAtResourceGroupScope. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="content"> The request body. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        public virtual async Task<Response<CheckPolicyRestrictionsResult>> CheckPolicyRestrictionsAsync(CheckPolicyRestrictionsContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));

            using DiagnosticScope scope = PolicyRestrictionsClientDiagnostics.CreateScope("MockablePolicyInsightsResourceGroupResource.CheckPolicyRestrictions");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext
                {
                    CancellationToken = cancellationToken
                };
                HttpMessage message = PolicyRestrictionsRestClient.CreateCheckAtResourceGroupScopeRequest(Id.SubscriptionId, Id.ResourceGroupName, CheckPolicyRestrictionsContent.ToRequestContent(content), context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                Response<CheckPolicyRestrictionsResult> response = Response.FromValue(CheckPolicyRestrictionsResult.FromResponse(result), result);
                if (response.Value == null)
                {
                    throw new RequestFailedException(response.GetRawResponse());
                }
                return response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Checks what restrictions Azure Policy will place on a resource within a resource group. Use this when the resource group the resource will be created in is already known.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.PolicyInsights/checkPolicyRestrictions. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyRestrictionsOperationGroup_CheckAtResourceGroupScope. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="content"> The request body. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        public virtual Response<CheckPolicyRestrictionsResult> CheckPolicyRestrictions(CheckPolicyRestrictionsContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));

            using DiagnosticScope scope = PolicyRestrictionsClientDiagnostics.CreateScope("MockablePolicyInsightsResourceGroupResource.CheckPolicyRestrictions");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext
                {
                    CancellationToken = cancellationToken
                };
                HttpMessage message = PolicyRestrictionsRestClient.CreateCheckAtResourceGroupScopeRequest(Id.SubscriptionId, Id.ResourceGroupName, CheckPolicyRestrictionsContent.ToRequestContent(content), context);
                Response result = Pipeline.ProcessMessage(message, context);
                Response<CheckPolicyRestrictionsResult> response = Response.FromValue(CheckPolicyRestrictionsResult.FromResponse(result), result);
                if (response.Value == null)
                {
                    throw new RequestFailedException(response.GetRawResponse());
                }
                return response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        // ===== Renamed: GetQueryResultsForResourceGroup -> GetPolicyEventQueryResults / GetPolicyStateQueryResults =====

        /// <summary> Queries policy events for the resources under the resource group. </summary>
        public virtual AsyncPageable<PolicyEvent> GetPolicyEventQueryResultsAsync(PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyEvents.GetQueryResultsForResourceGroupAsyncCollectionResultOfT(
                PolicyEventsRestClient, Id.SubscriptionId, Id.ResourceGroupName, policyEventType.ToString(),
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, "MockablePolicyInsightsResourceGroupResource.GetPolicyEventQueryResults");
        }

        /// <summary> Queries policy events for the resources under the resource group. </summary>
        public virtual Pageable<PolicyEvent> GetPolicyEventQueryResults(PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyEvents.GetQueryResultsForResourceGroupCollectionResultOfT(
                PolicyEventsRestClient, Id.SubscriptionId, Id.ResourceGroupName, policyEventType.ToString(),
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, "MockablePolicyInsightsResourceGroupResource.GetPolicyEventQueryResults");
        }

        /// <summary> Queries policy states for the resources under the resource group. </summary>
        public virtual AsyncPageable<PolicyState> GetPolicyStateQueryResultsAsync(PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyStates.GetQueryResultsForResourceGroupAsyncCollectionResultOfT(
                PolicyStatesRestClient, Id.SubscriptionId, Id.ResourceGroupName, policyStateType.ToString(),
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, "MockablePolicyInsightsResourceGroupResource.GetPolicyStateQueryResults");
        }

        /// <summary> Queries policy states for the resources under the resource group. </summary>
        public virtual Pageable<PolicyState> GetPolicyStateQueryResults(PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyStates.GetQueryResultsForResourceGroupCollectionResultOfT(
                PolicyStatesRestClient, Id.SubscriptionId, Id.ResourceGroupName, policyStateType.ToString(),
                policyQuerySettings?.Top, policyQuerySettings?.OrderBy, policyQuerySettings?.Select,
                policyQuerySettings?.From, policyQuerySettings?.To, policyQuerySettings?.Filter,
                policyQuerySettings?.Apply, policyQuerySettings?.SkipToken,
                context, "MockablePolicyInsightsResourceGroupResource.GetPolicyStateQueryResults");
        }

        /// <summary>
        /// Summarizes policy states for the resources under the resource group.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.PolicyInsights/policyStates/{policyStatesSummaryResource}/summarize. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyStatesOperationGroup_SummarizeForResourceGroup. </description>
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
            return new PolicyStates.SummarizeForResourceGroupAsyncCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                Id.ResourceGroupName,
                policyStateSummaryType.ToString(),
                policyQuerySettings?.Top,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                context,
                "MockablePolicyInsightsResourceGroupResource.SummarizePolicyStates");
        }

        /// <summary>
        /// Summarizes policy states for the resources under the resource group.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.PolicyInsights/policyStates/{policyStatesSummaryResource}/summarize. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> PolicyStatesOperationGroup_SummarizeForResourceGroup. </description>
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
            return new PolicyStates.SummarizeForResourceGroupCollectionResultOfT(
                PolicyStatesRestClient,
                Id.SubscriptionId,
                Id.ResourceGroupName,
                policyStateSummaryType.ToString(),
                policyQuerySettings?.Top,
                policyQuerySettings?.From,
                policyQuerySettings?.To,
                policyQuerySettings?.Filter,
                context,
                "MockablePolicyInsightsResourceGroupResource.SummarizePolicyStates");
        }

        /// <summary>
        /// Queries component policy states under resource group scope.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.PolicyInsights/componentPolicyStates/{componentPolicyStatesResource}/queryResults. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> ComponentPolicyStatesOperationGroup_ListQueryResultsForResourceGroup. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="componentPolicyStatesResource"></param>
        /// <param name="queryOptions"></param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual AsyncPageable<ComponentPolicyState> GetQueryResultsForResourceGroupComponentPolicyStatesAsync(ComponentPolicyStatesResource componentPolicyStatesResource, PolicyQuerySettings queryOptions = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new ComponentPolicyStates.GetQueryResultsForResourceGroupComponentPolicyStatesAsyncCollectionResultOfT(
                ComponentPolicyStatesRestClient, Id.SubscriptionId, Id.ResourceGroupName, componentPolicyStatesResource.ToString(),
                queryOptions?.Top, queryOptions?.OrderBy, queryOptions?.Select,
                queryOptions?.From, queryOptions?.To, queryOptions?.Filter, queryOptions?.Apply,
                context, "MockablePolicyInsightsResourceGroupResource.GetQueryResultsForResourceGroupComponentPolicyStates");
        }

        /// <summary>
        /// Queries component policy states under resource group scope.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.PolicyInsights/componentPolicyStates/{componentPolicyStatesResource}/queryResults. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> ComponentPolicyStatesOperationGroup_ListQueryResultsForResourceGroup. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2024-10-01. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="componentPolicyStatesResource"></param>
        /// <param name="queryOptions"></param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Pageable<ComponentPolicyState> GetQueryResultsForResourceGroupComponentPolicyStates(ComponentPolicyStatesResource componentPolicyStatesResource, PolicyQuerySettings queryOptions = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new ComponentPolicyStates.GetQueryResultsForResourceGroupComponentPolicyStatesCollectionResultOfT(
                ComponentPolicyStatesRestClient, Id.SubscriptionId, Id.ResourceGroupName, componentPolicyStatesResource.ToString(),
                queryOptions?.Top, queryOptions?.OrderBy, queryOptions?.Select,
                queryOptions?.From, queryOptions?.To, queryOptions?.Filter, queryOptions?.Apply,
                context, "MockablePolicyInsightsResourceGroupResource.GetQueryResultsForResourceGroupComponentPolicyStates");
        }

        /// <summary> Queries policy tracked resources under the resource group. </summary>
        public virtual AsyncPageable<PolicyTrackedResourceRecord> GetPolicyTrackedResourceQueryResultsAsync(PolicyTrackedResourceType policyTrackedResourceType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyTrackedResources.GetQueryResultsForResourceGroupAsyncCollectionResultOfT(
                PolicyTrackedResourcesRestClient, Id.SubscriptionId, Id.ResourceGroupName, policyTrackedResourceType.ToString(),
                policyQuerySettings?.Top, policyQuerySettings?.Filter,
                context, "MockablePolicyInsightsResourceGroupResource.GetPolicyTrackedResourceQueryResults");
        }

        /// <summary> Queries policy tracked resources under the resource group. </summary>
        public virtual Pageable<PolicyTrackedResourceRecord> GetPolicyTrackedResourceQueryResults(PolicyTrackedResourceType policyTrackedResourceType, PolicyQuerySettings policyQuerySettings = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            return new PolicyTrackedResources.GetQueryResultsForResourceGroupCollectionResultOfT(
                PolicyTrackedResourcesRestClient, Id.SubscriptionId, Id.ResourceGroupName, policyTrackedResourceType.ToString(),
                policyQuerySettings?.Top, policyQuerySettings?.Filter,
                context, "MockablePolicyInsightsResourceGroupResource.GetPolicyTrackedResourceQueryResults");
        }

        // ===== GA-shape ComponentPolicyStates query overloads (obsolete + throw) =====

        /// <summary> [Obsolete] Use the new GetQueryResultsForResourceGroupComponentPolicyStatesAsync(ComponentPolicyStatesResource, PolicyQuerySettings, CancellationToken) overload instead. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use GetQueryResultsForResourceGroupComponentPolicyStatesAsync(ComponentPolicyStatesResource, PolicyQuerySettings, CancellationToken) instead.")]
        public virtual AsyncPageable<ComponentPolicyState> GetQueryResultsForResourceGroupComponentPolicyStatesAsync(ResourceGroupResourceGetQueryResultsForResourceGroupComponentPolicyStatesOptions options, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use GetQueryResultsForResourceGroupComponentPolicyStatesAsync(ComponentPolicyStatesResource, PolicyQuerySettings, CancellationToken) instead.");
        }

        /// <summary> [Obsolete] Use the new GetQueryResultsForResourceGroupComponentPolicyStates(ComponentPolicyStatesResource, PolicyQuerySettings, CancellationToken) overload instead. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use GetQueryResultsForResourceGroupComponentPolicyStates(ComponentPolicyStatesResource, PolicyQuerySettings, CancellationToken) instead.")]
        public virtual Pageable<ComponentPolicyState> GetQueryResultsForResourceGroupComponentPolicyStates(ResourceGroupResourceGetQueryResultsForResourceGroupComponentPolicyStatesOptions options, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use GetQueryResultsForResourceGroupComponentPolicyStates(ComponentPolicyStatesResource, PolicyQuerySettings, CancellationToken) instead.");
        }

        /// <summary> [Obsolete] Use the new GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStatesAsync(...) overload instead. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the new GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStatesAsync overload on ArmClient instead.")]
        public virtual AsyncPageable<ComponentPolicyState> GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStatesAsync(ResourceGroupResourceGetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStatesOptions options, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the new GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStatesAsync overload on ArmClient instead.");
        }

        /// <summary> [Obsolete] Use the new GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStates(...) overload instead. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the new GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStates overload on ArmClient instead.")]
        public virtual Pageable<ComponentPolicyState> GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStates(ResourceGroupResourceGetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStatesOptions options, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the new GetQueryResultsForResourceGroupLevelPolicyAssignmentComponentPolicyStates overload on ArmClient instead.");
        }

        // ===== Orphaned GA Mockable Get/Summarize* with (string name, ...) signature (obsolete + throw) =====
        // These were never reached by any extension method on PolicyInsightsExtensions in GA.
        // Retained only to satisfy ApiCompat; use the dedicated Subscription/RG PolicyDefinition/PolicyAssignment resources instead.

        /// <summary> [Obsolete] Orphan GA shape. No replacement; use the dedicated *PolicyAssignmentResource APIs. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.")]
        public virtual AsyncPageable<PolicyEvent> GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyEventsAsync(string policyAssignmentName, PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = null, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.");
        }

        /// <summary> [Obsolete] Orphan GA shape. No replacement; use the dedicated *PolicyAssignmentResource APIs. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.")]
        public virtual Pageable<PolicyEvent> GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyEvents(string policyAssignmentName, PolicyEventType policyEventType, PolicyQuerySettings policyQuerySettings = null, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.");
        }

        /// <summary> [Obsolete] Orphan GA shape. No replacement; use the dedicated *PolicyAssignmentResource APIs. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.")]
        public virtual AsyncPageable<PolicyState> GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyStatesAsync(string policyAssignmentName, PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = null, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.");
        }

        /// <summary> [Obsolete] Orphan GA shape. No replacement; use the dedicated *PolicyAssignmentResource APIs. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.")]
        public virtual Pageable<PolicyState> GetQueryResultsForResourceGroupLevelPolicyAssignmentPolicyStates(string policyAssignmentName, PolicyStateType policyStateType, PolicyQuerySettings policyQuerySettings = null, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.");
        }

        /// <summary> [Obsolete] Orphan GA shape. No replacement; use the dedicated *PolicyAssignmentResource APIs. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.")]
        public virtual AsyncPageable<PolicySummary> SummarizeForResourceGroupLevelPolicyAssignmentPolicyStatesAsync(string policyAssignmentName, PolicyStateSummaryType policyStateSummaryType, PolicyQuerySettings policyQuerySettings = null, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.");
        }

        /// <summary> [Obsolete] Orphan GA shape. No replacement; use the dedicated *PolicyAssignmentResource APIs. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.")]
        public virtual Pageable<PolicySummary> SummarizeForResourceGroupLevelPolicyAssignmentPolicyStates(string policyAssignmentName, PolicyStateSummaryType policyStateSummaryType, PolicyQuerySettings policyQuerySettings = null, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("This overload is no longer supported. Use the dedicated PolicyAssignmentResource APIs instead.");
        }
    }
}
