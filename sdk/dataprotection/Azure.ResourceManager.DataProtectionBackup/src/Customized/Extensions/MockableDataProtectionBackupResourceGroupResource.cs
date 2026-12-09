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

        /// <summary> Returns secondary recovery points that can be used for cross-region restore. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The recovery-point request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="skipToken"> The pagination token. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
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

        /// <summary> Returns secondary recovery points that can be used for cross-region restore. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The recovery-point request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="skipToken"> The pagination token. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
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

        /// <summary> Gets a cross-region restore job. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The job request. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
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

        /// <summary> Gets a cross-region restore job. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The job request. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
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

        /// <summary> Lists cross-region restore jobs. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The jobs request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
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

        /// <summary> Lists cross-region restore jobs. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The jobs request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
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
