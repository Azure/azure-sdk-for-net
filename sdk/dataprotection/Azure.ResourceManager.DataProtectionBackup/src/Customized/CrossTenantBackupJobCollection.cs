// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.ResourceManager.DataProtectionBackup
{
    public partial class CrossTenantBackupJobCollection
    {
        // Keep the requested proxy path separate from the source-vault identity in each response.

        /// <summary>
        /// Gets a backup job through this cross-tenant vault mapping.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupJobs/{jobId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> JobFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="jobId"> The name of the backup job. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="jobId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="jobId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="CrossTenantBackupJobResource"/>. </returns>
        public virtual async Task<Response<CrossTenantBackupJobResource>> GetAsync(string jobId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(jobId, nameof(jobId));
            using DiagnosticScope scope = _jobFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupJobCollection.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _jobFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, jobId, context);
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupJobResource(Client, Id.AppendChildResource("backupJobs", jobId), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Gets a backup job through this cross-tenant vault mapping.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupJobs/{jobId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> JobFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="jobId"> The name of the backup job. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="jobId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="jobId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="CrossTenantBackupJobResource"/>. </returns>
        public virtual Response<CrossTenantBackupJobResource> Get(string jobId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(jobId, nameof(jobId));
            using DiagnosticScope scope = _jobFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupJobCollection.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _jobFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, jobId, context);
                Response response = Pipeline.ProcessMessage(message, context);
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupJobResource(Client, Id.AppendChildResource("backupJobs", jobId), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Lists the backup jobs of the mapped source vault.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupJobs. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> BackupJobsFromDppCrossTenantVault_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="CrossTenantBackupJobResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<CrossTenantBackupJobResource> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var context = new RequestContext { CancellationToken = cancellationToken };
            return new AsyncPageableWrapper<DataProtectionBackupJobData, CrossTenantBackupJobResource>(
                PageableHelpers.CreateAsyncPageable(
                    _ => _backupJobsFromDppCrossTenantVaultRestClient.CreateGetAllRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    (_, nextLink) => _backupJobsFromDppCrossTenantVaultRestClient.CreateNextGetAllRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    element => DataProtectionBackupJobData.DeserializeDataProtectionBackupJobData(element, ModelSerializationExtensions.WireOptions),
                    _backupJobsFromDppCrossTenantVaultRestClient.ClientDiagnostics, Pipeline,
                    "CrossTenantBackupJobCollection.GetAll", "value", "nextLink", context),
                data => new CrossTenantBackupJobResource(Client, Id.AppendChildResource("backupJobs", data.Name), data));
        }

        /// <summary>
        /// Lists the backup jobs of the mapped source vault.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupJobs. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> BackupJobsFromDppCrossTenantVault_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="CrossTenantBackupJobResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<CrossTenantBackupJobResource> GetAll(CancellationToken cancellationToken = default)
        {
            var context = new RequestContext { CancellationToken = cancellationToken };
            return new PageableWrapper<DataProtectionBackupJobData, CrossTenantBackupJobResource>(
                PageableHelpers.CreatePageable(
                    _ => _backupJobsFromDppCrossTenantVaultRestClient.CreateGetAllRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    (_, nextLink) => _backupJobsFromDppCrossTenantVaultRestClient.CreateNextGetAllRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    element => DataProtectionBackupJobData.DeserializeDataProtectionBackupJobData(element, ModelSerializationExtensions.WireOptions),
                    _backupJobsFromDppCrossTenantVaultRestClient.ClientDiagnostics, Pipeline,
                    "CrossTenantBackupJobCollection.GetAll", "value", "nextLink", context),
                data => new CrossTenantBackupJobResource(Client, Id.AppendChildResource("backupJobs", data.Name), data));
        }

        /// <summary>
        /// Tries to get details for this resource from the service.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupJobs/{jobId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> JobFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="jobId"> The name of the backup job. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="jobId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="jobId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="NullableResponse{T}"/> containing the <see cref="CrossTenantBackupJobResource"/> if it exists, or a response with no value if it does not. </returns>
        public virtual async Task<NullableResponse<CrossTenantBackupJobResource>> GetIfExistsAsync(string jobId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(jobId, nameof(jobId));
            using DiagnosticScope scope = _jobFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupJobCollection.GetIfExists");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _jobFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, jobId, context);
                await Pipeline.SendAsync(message, context.CancellationToken).ConfigureAwait(false);
                Response response = message.Response;
                if (response.Status == 404)
                {
                    return new NoValueResponse<CrossTenantBackupJobResource>(response);
                }
                if (response.Status != 200)
                {
                    throw new RequestFailedException(response);
                }
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(response);
                return data == null
                    ? new NoValueResponse<CrossTenantBackupJobResource>(response)
                    : Response.FromValue(new CrossTenantBackupJobResource(Client, Id.AppendChildResource("backupJobs", jobId), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Tries to get details for this resource from the service.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupJobs/{jobId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> JobFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="jobId"> The name of the backup job. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="jobId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="jobId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="NullableResponse{T}"/> containing the <see cref="CrossTenantBackupJobResource"/> if it exists, or a response with no value if it does not. </returns>
        public virtual NullableResponse<CrossTenantBackupJobResource> GetIfExists(string jobId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(jobId, nameof(jobId));
            using DiagnosticScope scope = _jobFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupJobCollection.GetIfExists");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _jobFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, jobId, context);
                Pipeline.Send(message, context.CancellationToken);
                Response response = message.Response;
                if (response.Status == 404)
                {
                    return new NoValueResponse<CrossTenantBackupJobResource>(response);
                }
                if (response.Status != 200)
                {
                    throw new RequestFailedException(response);
                }
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(response);
                return data == null
                    ? new NoValueResponse<CrossTenantBackupJobResource>(response)
                    : Response.FromValue(new CrossTenantBackupJobResource(Client, Id.AppendChildResource("backupJobs", jobId), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
