// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.DataProtectionBackup.Models;

namespace Azure.ResourceManager.DataProtectionBackup.Mocking
{
    public partial class MockableDataProtectionBackupResourceGroupResource
    {
        // Cross-tenant routes share these data models, so generation cannot choose a resource wrapper.
        // Cross-region operations retain the in-tenant resource return types shipped in version 1.9.0.

        /// <summary>
        /// Returns a list of Secondary Recovery Points for a DataSource in a vault, that can be used for Cross Region Restore.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/locations/{location}/fetchSecondaryRecoveryPoints. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> FetchSecondaryRecoveryPointsOperationGroup_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="location"> The name of the Azure region. </param>
        /// <param name="content"> Request body for operation. </param>
        /// <param name="filter"> OData filter options. </param>
        /// <param name="skipToken"> skipToken Filter. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> A collection of <see cref="DataProtectionBackupRecoveryPointResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<DataProtectionBackupRecoveryPointResource> GetSecondaryRecoveryPointsAsync(AzureLocation location, FetchSecondaryRPsRequestContent content, string filter = default, string skipToken = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            RequestContent requestContent = FetchSecondaryRPsRequestContent.ToRequestContent(content);
            return new AsyncPageableWrapper<DataProtectionBackupRecoveryPointData, DataProtectionBackupRecoveryPointResource>(
                PageableHelpers.CreateAsyncPageable(
                    _ => FetchSecondaryRecoveryPointsOperationGroupRestClient.CreateGetSecondaryRecoveryPointsRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, location, requestContent, filter, skipToken, context),
                    (_, nextLink) => FetchSecondaryRecoveryPointsOperationGroupRestClient.CreateNextGetSecondaryRecoveryPointsRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, location, requestContent, filter, skipToken, context),
                    element => DataProtectionBackupRecoveryPointData.DeserializeDataProtectionBackupRecoveryPointData(element, ModelSerializationExtensions.WireOptions),
                    FetchSecondaryRecoveryPointsOperationGroupRestClient.ClientDiagnostics, Pipeline,
                    "MockableDataProtectionBackupResourceGroupResource.GetSecondaryRecoveryPoints", "value", "nextLink", context),
                data => new DataProtectionBackupRecoveryPointResource(Client, data));
        }

        /// <summary>
        /// Returns a list of Secondary Recovery Points for a DataSource in a vault, that can be used for Cross Region Restore.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/locations/{location}/fetchSecondaryRecoveryPoints. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> FetchSecondaryRecoveryPointsOperationGroup_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="location"> The name of the Azure region. </param>
        /// <param name="content"> Request body for operation. </param>
        /// <param name="filter"> OData filter options. </param>
        /// <param name="skipToken"> skipToken Filter. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> A collection of <see cref="DataProtectionBackupRecoveryPointResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<DataProtectionBackupRecoveryPointResource> GetSecondaryRecoveryPoints(AzureLocation location, FetchSecondaryRPsRequestContent content, string filter = default, string skipToken = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            RequestContent requestContent = FetchSecondaryRPsRequestContent.ToRequestContent(content);
            return new PageableWrapper<DataProtectionBackupRecoveryPointData, DataProtectionBackupRecoveryPointResource>(
                PageableHelpers.CreatePageable(
                    _ => FetchSecondaryRecoveryPointsOperationGroupRestClient.CreateGetSecondaryRecoveryPointsRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, location, requestContent, filter, skipToken, context),
                    (_, nextLink) => FetchSecondaryRecoveryPointsOperationGroupRestClient.CreateNextGetSecondaryRecoveryPointsRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, location, requestContent, filter, skipToken, context),
                    element => DataProtectionBackupRecoveryPointData.DeserializeDataProtectionBackupRecoveryPointData(element, ModelSerializationExtensions.WireOptions),
                    FetchSecondaryRecoveryPointsOperationGroupRestClient.ClientDiagnostics, Pipeline,
                    "MockableDataProtectionBackupResourceGroupResource.GetSecondaryRecoveryPoints", "value", "nextLink", context),
                data => new DataProtectionBackupRecoveryPointResource(Client, data));
        }

        /// <summary>
        /// Fetches the Cross Region Restore Job.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/locations/{location}/fetchCrossRegionRestoreJob. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> FetchCrossRegionRestoreJobOperationGroup_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="location"> The name of the Azure region. </param>
        /// <param name="content"> Request body for operation. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="DataProtectionBackupJobResource"/>. </returns>
        public virtual async Task<Response<DataProtectionBackupJobResource>> GetCrossRegionRestoreJobAsync(AzureLocation location, CrossRegionRestoreJobContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));
            using DiagnosticScope scope = FetchCrossRegionRestoreJobOperationGroupClientDiagnostics.CreateScope("MockableDataProtectionBackupResourceGroupResource.GetCrossRegionRestoreJob");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = FetchCrossRegionRestoreJobOperationGroupRestClient.CreateGetCrossRegionRestoreJobRequest(
                    Id.ResourceGroupName, Guid.Parse(Id.SubscriptionId), location, CrossRegionRestoreJobContent.ToRequestContent(content), context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(result);
                if (data == null)
                {
                    throw new RequestFailedException(result);
                }
                return Response.FromValue(new DataProtectionBackupJobResource(Client, data), result);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Fetches the Cross Region Restore Job.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/locations/{location}/fetchCrossRegionRestoreJob. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> FetchCrossRegionRestoreJobOperationGroup_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="location"> The name of the Azure region. </param>
        /// <param name="content"> Request body for operation. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="DataProtectionBackupJobResource"/>. </returns>
        public virtual Response<DataProtectionBackupJobResource> GetCrossRegionRestoreJob(AzureLocation location, CrossRegionRestoreJobContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));
            using DiagnosticScope scope = FetchCrossRegionRestoreJobOperationGroupClientDiagnostics.CreateScope("MockableDataProtectionBackupResourceGroupResource.GetCrossRegionRestoreJob");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = FetchCrossRegionRestoreJobOperationGroupRestClient.CreateGetCrossRegionRestoreJobRequest(
                    Id.ResourceGroupName, Guid.Parse(Id.SubscriptionId), location, CrossRegionRestoreJobContent.ToRequestContent(content), context);
                Response result = Pipeline.ProcessMessage(message, context);
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(result);
                if (data == null)
                {
                    throw new RequestFailedException(result);
                }
                return Response.FromValue(new DataProtectionBackupJobResource(Client, data), result);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Fetches list of Cross Region Restore job belonging to the vault.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/locations/{location}/fetchCrossRegionRestoreJobs. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> FetchCrossRegionRestoreJobsOperationGroup_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="location"> The name of the Azure region. </param>
        /// <param name="content"> Request body for operation. </param>
        /// <param name="filter"> OData filter options. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> A collection of <see cref="DataProtectionBackupJobResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<DataProtectionBackupJobResource> GetCrossRegionRestoreJobsAsync(AzureLocation location, CrossRegionRestoreJobsContent content, string filter = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            RequestContent requestContent = CrossRegionRestoreJobsContent.ToRequestContent(content);
            return new AsyncPageableWrapper<DataProtectionBackupJobData, DataProtectionBackupJobResource>(
                PageableHelpers.CreateAsyncPageable(
                    _ => FetchCrossRegionRestoreJobsOperationGroupRestClient.CreateGetCrossRegionRestoreJobsRequest(
                        Id.ResourceGroupName, Guid.Parse(Id.SubscriptionId), location, requestContent, filter, context),
                    (_, nextLink) => FetchCrossRegionRestoreJobsOperationGroupRestClient.CreateNextGetCrossRegionRestoreJobsRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Id.ResourceGroupName, Guid.Parse(Id.SubscriptionId), location, requestContent, filter, context),
                    element => DataProtectionBackupJobData.DeserializeDataProtectionBackupJobData(element, ModelSerializationExtensions.WireOptions),
                    FetchCrossRegionRestoreJobsOperationGroupRestClient.ClientDiagnostics, Pipeline,
                    "MockableDataProtectionBackupResourceGroupResource.GetCrossRegionRestoreJobs", "value", "nextLink", context),
                data => new DataProtectionBackupJobResource(Client, data));
        }

        /// <summary>
        /// Fetches list of Cross Region Restore job belonging to the vault.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/locations/{location}/fetchCrossRegionRestoreJobs. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> FetchCrossRegionRestoreJobsOperationGroup_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="location"> The name of the Azure region. </param>
        /// <param name="content"> Request body for operation. </param>
        /// <param name="filter"> OData filter options. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        /// <returns> A collection of <see cref="DataProtectionBackupJobResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<DataProtectionBackupJobResource> GetCrossRegionRestoreJobs(AzureLocation location, CrossRegionRestoreJobsContent content, string filter = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));
            RequestContext context = new RequestContext { CancellationToken = cancellationToken };
            RequestContent requestContent = CrossRegionRestoreJobsContent.ToRequestContent(content);
            return new PageableWrapper<DataProtectionBackupJobData, DataProtectionBackupJobResource>(
                PageableHelpers.CreatePageable(
                    _ => FetchCrossRegionRestoreJobsOperationGroupRestClient.CreateGetCrossRegionRestoreJobsRequest(
                        Id.ResourceGroupName, Guid.Parse(Id.SubscriptionId), location, requestContent, filter, context),
                    (_, nextLink) => FetchCrossRegionRestoreJobsOperationGroupRestClient.CreateNextGetCrossRegionRestoreJobsRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Id.ResourceGroupName, Guid.Parse(Id.SubscriptionId), location, requestContent, filter, context),
                    element => DataProtectionBackupJobData.DeserializeDataProtectionBackupJobData(element, ModelSerializationExtensions.WireOptions),
                    FetchCrossRegionRestoreJobsOperationGroupRestClient.ClientDiagnostics, Pipeline,
                    "MockableDataProtectionBackupResourceGroupResource.GetCrossRegionRestoreJobs", "value", "nextLink", context),
                data => new DataProtectionBackupJobResource(Client, data));
        }
    }
}
