// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading;
using Azure.Core;
using Azure.ResourceManager.Advisor.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Advisor
{
    // ListRecommendationsByServiceGroup can return recommendations whose data.Id is scoped to an individual
    // Azure resource (e.g., a VM) rather than the service group. Suppress the generated GetAll/GetAllAsync
    // methods so each wrapped AdvisorServiceGroupRecommendationResource uses the service-group-scoped
    // ResourceIdentifier derived from this collection's service group name (Id.Name) and recommendation name.
    [CodeGenSuppress("GetAllAsync", typeof(string), typeof(RecommendationListMode?), typeof(int?), typeof(string), typeof(CancellationToken))]
    [CodeGenSuppress("GetAll", typeof(string), typeof(RecommendationListMode?), typeof(int?), typeof(string), typeof(CancellationToken))]
    public partial class AdvisorServiceGroupRecommendationCollection
    {
        /// <summary>
        /// Obtains recommendations for a service group.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /providers/Microsoft.Management/serviceGroups/{serviceGroupName}/providers/Microsoft.Advisor/recommendations. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> ServiceGroupRecommendations_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-01-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter">
        /// The filter to apply to the recommendations.&lt;br&gt;Filter can be applied to properties ['ResourceId', 'ResourceGroup', 'RecommendationTypeGuid', '[Category](#category)', 'SubCategory', 'RetirementDate', '[RecommendationStatus](#recommendationStatus)', 'Criticality'] with operators ['eq', 'and', 'or', 'lt', 'gt', 'le', 'ge']&lt;br&gt;.
        /// &lt;br&gt;<b>Note:</b> `Control` is a legacy filter property and will be deprecated in the future. Please use `SubCategory` for filtering recommendation subcategory.&lt;br&gt;
        /// &lt;br&gt;<b>Note:</b> `RecommendationStatus` filter is available from API Version 2026-02-01-preview and onwards.&lt;br&gt;
        /// &lt;br&gt;<b>Note:</b> `Criticality` filter is available from API Version 2026-08-01-preview and onwards.&lt;br&gt;
        /// &lt;br&gt;Valid options for SubCategory:&lt;br&gt;['BusinessContinuity', 'DisasterRecovery', 'HighAvailability', 'MonitoringAndAlerting', 'Other', 'Personalized', 'PrioritizedRecommendations', 'Scalability', 'ServiceUpgradeAndRetirement', 'Validation']&lt;br&gt;
        /// &lt;br&gt;Example:&lt;br&gt;- $filter=Category eq 'Cost' and ResourceGroup eq 'MyResourceGroup'&lt;br&gt;-$filter=SubCategory eq 'ServiceUpgradeAndRetirement' and RetirementDate le '2028-01-01' and RetirementDate ge '2024-01-01'&lt;br&gt;-$filter=Criticality eq 'High'
        /// </param>
        /// <param name="mode"> The recommendation retrieval mode. </param>
        /// <param name="top"> The number of recommendations per page. </param>
        /// <param name="skipToken"> The page-continuation token for the next page. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="AdvisorServiceGroupRecommendationResource"/> that may take multiple service requests to iterate over. </returns>
        // Custom wrapper preserves service-group scope (Id.Name) on listed items whose data.Id is resource-scoped.
        public virtual AsyncPageable<AdvisorServiceGroupRecommendationResource> GetAllAsync(string filter = default, RecommendationListMode? mode = default, int? top = default, string skipToken = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new AsyncPageableWrapper<AdvisorRecommendationData, AdvisorServiceGroupRecommendationResource>(new ServiceGroupRecommendations.ListByServiceGroupAsyncCollectionResultOfT(
                _serviceGroupRecommendationsRestClient,
                Id.Name,
                filter,
                mode?.ToString(),
                top,
                skipToken,
                context,
                "AdvisorServiceGroupRecommendationCollection.GetAll"), CreateRecommendationResource);
        }

        /// <summary>
        /// Obtains recommendations for a service group.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /providers/Microsoft.Management/serviceGroups/{serviceGroupName}/providers/Microsoft.Advisor/recommendations. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> ServiceGroupRecommendations_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-01-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter">
        /// The filter to apply to the recommendations.&lt;br&gt;Filter can be applied to properties ['ResourceId', 'ResourceGroup', 'RecommendationTypeGuid', '[Category](#category)', 'SubCategory', 'RetirementDate', '[RecommendationStatus](#recommendationStatus)', 'Criticality'] with operators ['eq', 'and', 'or', 'lt', 'gt', 'le', 'ge']&lt;br&gt;.
        /// &lt;br&gt;<b>Note:</b> `Control` is a legacy filter property and will be deprecated in the future. Please use `SubCategory` for filtering recommendation subcategory.&lt;br&gt;
        /// &lt;br&gt;<b>Note:</b> `RecommendationStatus` filter is available from API Version 2026-02-01-preview and onwards.&lt;br&gt;
        /// &lt;br&gt;<b>Note:</b> `Criticality` filter is available from API Version 2026-08-01-preview and onwards.&lt;br&gt;
        /// &lt;br&gt;Valid options for SubCategory:&lt;br&gt;['BusinessContinuity', 'DisasterRecovery', 'HighAvailability', 'MonitoringAndAlerting', 'Other', 'Personalized', 'PrioritizedRecommendations', 'Scalability', 'ServiceUpgradeAndRetirement', 'Validation']&lt;br&gt;
        /// &lt;br&gt;Example:&lt;br&gt;- $filter=Category eq 'Cost' and ResourceGroup eq 'MyResourceGroup'&lt;br&gt;-$filter=SubCategory eq 'ServiceUpgradeAndRetirement' and RetirementDate le '2028-01-01' and RetirementDate ge '2024-01-01'&lt;br&gt;-$filter=Criticality eq 'High'
        /// </param>
        /// <param name="mode"> The recommendation retrieval mode. </param>
        /// <param name="top"> The number of recommendations per page. </param>
        /// <param name="skipToken"> The page-continuation token for the next page. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="AdvisorServiceGroupRecommendationResource"/> that may take multiple service requests to iterate over. </returns>
        // Custom wrapper preserves service-group scope (Id.Name) on listed items whose data.Id is resource-scoped.
        public virtual Pageable<AdvisorServiceGroupRecommendationResource> GetAll(string filter = default, RecommendationListMode? mode = default, int? top = default, string skipToken = default, CancellationToken cancellationToken = default)
        {
            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            return new PageableWrapper<AdvisorRecommendationData, AdvisorServiceGroupRecommendationResource>(new ServiceGroupRecommendations.ListByServiceGroupCollectionResultOfT(
                _serviceGroupRecommendationsRestClient,
                Id.Name,
                filter,
                mode?.ToString(),
                top,
                skipToken,
                context,
                "AdvisorServiceGroupRecommendationCollection.GetAll"), CreateRecommendationResource);
        }

        private AdvisorServiceGroupRecommendationResource CreateRecommendationResource(AdvisorRecommendationData data)
        {
            string recommendationId = string.IsNullOrEmpty(data.Name) ? data.Id?.Name : data.Name;
            ResourceIdentifier resourceId = string.IsNullOrEmpty(recommendationId)
                ? data.Id
                : AdvisorServiceGroupRecommendationResource.CreateResourceIdentifier(Id.Name, recommendationId);
            return new AdvisorServiceGroupRecommendationResource(Client, resourceId, data);
        }
    }
}
