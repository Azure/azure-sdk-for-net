// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.DataProtectionBackup.Models;
using Azure.ResourceManager.Resources;

namespace Azure.ResourceManager.DataProtectionBackup
{
    public static partial class DataProtectionBackupExtensions
    {
        // Match the GA signatures of the mockable client instead of exposing the shared raw data models.

        /// <summary> Returns secondary recovery points that can be used for cross-region restore. </summary>
        /// <param name="resourceGroupResource"> The resource group. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The recovery-point request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="skipToken"> The pagination token. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static AsyncPageable<DataProtectionBackupRecoveryPointResource> GetSecondaryRecoveryPointsAsync(this ResourceGroupResource resourceGroupResource, AzureLocation location, FetchSecondaryRPsRequestContent content, string filter = default, string skipToken = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return GetMockableDataProtectionBackupResourceGroupResource(resourceGroupResource).GetSecondaryRecoveryPointsAsync(location, content, filter, skipToken, cancellationToken);
        }

        /// <summary> Returns secondary recovery points that can be used for cross-region restore. </summary>
        /// <param name="resourceGroupResource"> The resource group. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The recovery-point request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="skipToken"> The pagination token. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static Pageable<DataProtectionBackupRecoveryPointResource> GetSecondaryRecoveryPoints(this ResourceGroupResource resourceGroupResource, AzureLocation location, FetchSecondaryRPsRequestContent content, string filter = default, string skipToken = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return GetMockableDataProtectionBackupResourceGroupResource(resourceGroupResource).GetSecondaryRecoveryPoints(location, content, filter, skipToken, cancellationToken);
        }

        /// <summary> Gets a cross-region restore job. </summary>
        /// <param name="resourceGroupResource"> The resource group. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The job request. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static async Task<Response<DataProtectionBackupJobResource>> GetCrossRegionRestoreJobAsync(this ResourceGroupResource resourceGroupResource, AzureLocation location, CrossRegionRestoreJobContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return await GetMockableDataProtectionBackupResourceGroupResource(resourceGroupResource).GetCrossRegionRestoreJobAsync(location, content, cancellationToken).ConfigureAwait(false);
        }

        /// <summary> Gets a cross-region restore job. </summary>
        /// <param name="resourceGroupResource"> The resource group. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The job request. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static Response<DataProtectionBackupJobResource> GetCrossRegionRestoreJob(this ResourceGroupResource resourceGroupResource, AzureLocation location, CrossRegionRestoreJobContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return GetMockableDataProtectionBackupResourceGroupResource(resourceGroupResource).GetCrossRegionRestoreJob(location, content, cancellationToken);
        }

        /// <summary> Lists cross-region restore jobs. </summary>
        /// <param name="resourceGroupResource"> The resource group. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The jobs request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static AsyncPageable<DataProtectionBackupJobResource> GetCrossRegionRestoreJobsAsync(this ResourceGroupResource resourceGroupResource, AzureLocation location, CrossRegionRestoreJobsContent content, string filter = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return GetMockableDataProtectionBackupResourceGroupResource(resourceGroupResource).GetCrossRegionRestoreJobsAsync(location, content, filter, cancellationToken);
        }

        /// <summary> Lists cross-region restore jobs. </summary>
        /// <param name="resourceGroupResource"> The resource group. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="content"> The jobs request. </param>
        /// <param name="filter"> The OData filter. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static Pageable<DataProtectionBackupJobResource> GetCrossRegionRestoreJobs(this ResourceGroupResource resourceGroupResource, AzureLocation location, CrossRegionRestoreJobsContent content, string filter = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceGroupResource, nameof(resourceGroupResource));
            return GetMockableDataProtectionBackupResourceGroupResource(resourceGroupResource).GetCrossRegionRestoreJobs(location, content, filter, cancellationToken);
        }
    }
}
