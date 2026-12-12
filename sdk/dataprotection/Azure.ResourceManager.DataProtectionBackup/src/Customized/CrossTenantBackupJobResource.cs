// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.ResourceManager.DataProtectionBackup
{
    public partial class CrossTenantBackupJobResource
    {
        // The response identifies the source resource, not the cross-tenant proxy used for requests.
        internal CrossTenantBackupJobResource(ArmClient client, ResourceIdentifier proxyId, DataProtectionBackupJobData data)
            : this(client, proxyId)
        {
            HasData = true;
            _data = data;
        }

        /// <summary>
        /// Gets the backup job through its cross-tenant vault mapping.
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
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="CrossTenantBackupJobResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="CrossTenantBackupJobResource"/>. </returns>
        public virtual async Task<Response<CrossTenantBackupJobResource>> GetAsync(CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _jobFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupJobResource.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _jobFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, context);
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupJobResource(Client, Id, data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Gets the backup job through its cross-tenant vault mapping.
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
        /// <item>
        /// <term> Resource. </term>
        /// <description> <see cref="CrossTenantBackupJobResource"/>. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="CrossTenantBackupJobResource"/>. </returns>
        public virtual Response<CrossTenantBackupJobResource> Get(CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _jobFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupJobResource.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _jobFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, context);
                Response response = Pipeline.ProcessMessage(message, context);
                DataProtectionBackupJobData data = DataProtectionBackupJobData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupJobResource(Client, Id, data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
