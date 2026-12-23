// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.ResourceManager.DataProtectionBackup
{
    public partial class CrossTenantBackupRecoveryPointCollection
    {
        // Keep the requested proxy path separate from the source-vault identity in each response.

        /// <summary>
        /// Gets a recovery point through this cross-tenant vault mapping.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupInstances/{backupInstanceName}/recoveryPoints/{recoveryPointId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> RecoveryPointFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="recoveryPointId"> The name of the recovery point. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="recoveryPointId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="recoveryPointId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="CrossTenantBackupRecoveryPointResource"/>. </returns>
        public virtual async Task<Response<CrossTenantBackupRecoveryPointResource>> GetAsync(string recoveryPointId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(recoveryPointId, nameof(recoveryPointId));
            using DiagnosticScope scope = _recoveryPointFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupRecoveryPointCollection.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _recoveryPointFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, recoveryPointId, context);
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                DataProtectionBackupRecoveryPointData data = DataProtectionBackupRecoveryPointData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupRecoveryPointResource(Client, Id.AppendChildResource("recoveryPoints", recoveryPointId), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Gets a recovery point through this cross-tenant vault mapping.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupInstances/{backupInstanceName}/recoveryPoints/{recoveryPointId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> RecoveryPointFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="recoveryPointId"> The name of the recovery point. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="recoveryPointId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="recoveryPointId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="Response{T}"/> containing the <see cref="CrossTenantBackupRecoveryPointResource"/>. </returns>
        public virtual Response<CrossTenantBackupRecoveryPointResource> Get(string recoveryPointId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(recoveryPointId, nameof(recoveryPointId));
            using DiagnosticScope scope = _recoveryPointFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupRecoveryPointCollection.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _recoveryPointFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, recoveryPointId, context);
                Response response = Pipeline.ProcessMessage(message, context);
                DataProtectionBackupRecoveryPointData data = DataProtectionBackupRecoveryPointData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupRecoveryPointResource(Client, Id.AppendChildResource("recoveryPoints", recoveryPointId), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary>
        /// Lists the vault-tier recovery points of the mapped source backup instance.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupInstances/{backupInstanceName}/recoveryPoints. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> RecoveryPointsFromDppCrossTenantVault_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter"> OData filter options. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="CrossTenantBackupRecoveryPointResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<CrossTenantBackupRecoveryPointResource> GetAllAsync(string filter = default, CancellationToken cancellationToken = default)
        {
            var context = new RequestContext { CancellationToken = cancellationToken };
            return new AsyncPageableWrapper<DataProtectionBackupRecoveryPointData, CrossTenantBackupRecoveryPointResource>(
                PageableHelpers.CreateAsyncPageable(
                    _ => _recoveryPointsFromDppCrossTenantVaultRestClient.CreateGetAllRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, filter, context),
                    (_, nextLink) => _recoveryPointsFromDppCrossTenantVaultRestClient.CreateNextGetAllRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, filter, context),
                    element => DataProtectionBackupRecoveryPointData.DeserializeDataProtectionBackupRecoveryPointData(element, ModelSerializationExtensions.WireOptions),
                    _recoveryPointsFromDppCrossTenantVaultRestClient.ClientDiagnostics, Pipeline,
                    "CrossTenantBackupRecoveryPointCollection.GetAll", "value", "nextLink", context),
                data => new CrossTenantBackupRecoveryPointResource(Client, Id.AppendChildResource("recoveryPoints", data.Name), data));
        }

        /// <summary>
        /// Lists the vault-tier recovery points of the mapped source backup instance.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupInstances/{backupInstanceName}/recoveryPoints. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> RecoveryPointsFromDppCrossTenantVault_List. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="filter"> OData filter options. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> A collection of <see cref="CrossTenantBackupRecoveryPointResource"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<CrossTenantBackupRecoveryPointResource> GetAll(string filter = default, CancellationToken cancellationToken = default)
        {
            var context = new RequestContext { CancellationToken = cancellationToken };
            return new PageableWrapper<DataProtectionBackupRecoveryPointData, CrossTenantBackupRecoveryPointResource>(
                PageableHelpers.CreatePageable(
                    _ => _recoveryPointsFromDppCrossTenantVaultRestClient.CreateGetAllRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, filter, context),
                    (_, nextLink) => _recoveryPointsFromDppCrossTenantVaultRestClient.CreateNextGetAllRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, filter, context),
                    element => DataProtectionBackupRecoveryPointData.DeserializeDataProtectionBackupRecoveryPointData(element, ModelSerializationExtensions.WireOptions),
                    _recoveryPointsFromDppCrossTenantVaultRestClient.ClientDiagnostics, Pipeline,
                    "CrossTenantBackupRecoveryPointCollection.GetAll", "value", "nextLink", context),
                data => new CrossTenantBackupRecoveryPointResource(Client, Id.AppendChildResource("recoveryPoints", data.Name), data));
        }

        /// <summary>
        /// Tries to get details for this resource from the service.
        /// <list type="bullet">
        /// <item>
        /// <term> Request Path. </term>
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupInstances/{backupInstanceName}/recoveryPoints/{recoveryPointId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> RecoveryPointFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="recoveryPointId"> The name of the recovery point. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="recoveryPointId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="recoveryPointId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="NullableResponse{T}"/> containing the <see cref="CrossTenantBackupRecoveryPointResource"/> if it exists, or a response with no value if it does not. </returns>
        public virtual async Task<NullableResponse<CrossTenantBackupRecoveryPointResource>> GetIfExistsAsync(string recoveryPointId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(recoveryPointId, nameof(recoveryPointId));
            using DiagnosticScope scope = _recoveryPointFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupRecoveryPointCollection.GetIfExists");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _recoveryPointFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, recoveryPointId, context);
                await Pipeline.SendAsync(message, context.CancellationToken).ConfigureAwait(false);
                Response response = message.Response;
                if (response.Status == 404)
                {
                    return new NoValueResponse<CrossTenantBackupRecoveryPointResource>(response);
                }
                if (response.Status != 200)
                {
                    throw new RequestFailedException(response);
                }
                DataProtectionBackupRecoveryPointData data = DataProtectionBackupRecoveryPointData.FromResponse(response);
                return data == null
                    ? new NoValueResponse<CrossTenantBackupRecoveryPointResource>(response)
                    : Response.FromValue(new CrossTenantBackupRecoveryPointResource(Client, Id.AppendChildResource("recoveryPoints", recoveryPointId), data), response);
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
        /// <description> /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.DataProtection/backupVaults/{vaultName}/crossTenantVaultMappings/{mappingName}/backupInstances/{backupInstanceName}/recoveryPoints/{recoveryPointId}. </description>
        /// </item>
        /// <item>
        /// <term> Operation Id. </term>
        /// <description> RecoveryPointFromDppCrossTenantVault_Get. </description>
        /// </item>
        /// <item>
        /// <term> Default Api Version. </term>
        /// <description> 2026-08-31-preview. </description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="recoveryPointId"> The name of the recovery point. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="recoveryPointId"/> is null. </exception>
        /// <exception cref="ArgumentException"> <paramref name="recoveryPointId"/> is an empty string, and was expected to be non-empty. </exception>
        /// <returns> A <see cref="NullableResponse{T}"/> containing the <see cref="CrossTenantBackupRecoveryPointResource"/> if it exists, or a response with no value if it does not. </returns>
        public virtual NullableResponse<CrossTenantBackupRecoveryPointResource> GetIfExists(string recoveryPointId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(recoveryPointId, nameof(recoveryPointId));
            using DiagnosticScope scope = _recoveryPointFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupRecoveryPointCollection.GetIfExists");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _recoveryPointFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Parent.Name, Id.Parent.Name, Id.Name, recoveryPointId, context);
                Pipeline.Send(message, context.CancellationToken);
                Response response = message.Response;
                if (response.Status == 404)
                {
                    return new NoValueResponse<CrossTenantBackupRecoveryPointResource>(response);
                }
                if (response.Status != 200)
                {
                    throw new RequestFailedException(response);
                }
                DataProtectionBackupRecoveryPointData data = DataProtectionBackupRecoveryPointData.FromResponse(response);
                return data == null
                    ? new NoValueResponse<CrossTenantBackupRecoveryPointResource>(response)
                    : Response.FromValue(new CrossTenantBackupRecoveryPointResource(Client, Id.AppendChildResource("recoveryPoints", recoveryPointId), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
