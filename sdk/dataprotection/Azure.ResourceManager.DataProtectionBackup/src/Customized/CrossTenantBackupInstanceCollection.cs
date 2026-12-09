// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.ResourceManager.DataProtectionBackup
{
    public partial class CrossTenantBackupInstanceCollection
    {
        // Keep the requested proxy path separate from the source-vault identity in each response.
        /// <summary> Gets a backup instance through this cross-tenant vault mapping. </summary>
        /// <param name="backupInstanceName"> The name of the backup instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual async Task<Response<CrossTenantBackupInstanceResource>> GetAsync(string backupInstanceName, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(backupInstanceName, nameof(backupInstanceName));
            using DiagnosticScope scope = _backupInstanceFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupInstanceCollection.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _backupInstanceFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, backupInstanceName, context);
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                CrossTenantBackupInstanceResourceData data = CrossTenantBackupInstanceResourceData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupInstanceResource(Client, Id.AppendChildResource("backupInstances", backupInstanceName), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Gets a backup instance through this cross-tenant vault mapping. </summary>
        /// <param name="backupInstanceName"> The name of the backup instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Response<CrossTenantBackupInstanceResource> Get(string backupInstanceName, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(backupInstanceName, nameof(backupInstanceName));
            using DiagnosticScope scope = _backupInstanceFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupInstanceCollection.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _backupInstanceFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, backupInstanceName, context);
                Response response = Pipeline.ProcessMessage(message, context);
                CrossTenantBackupInstanceResourceData data = CrossTenantBackupInstanceResourceData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new CrossTenantBackupInstanceResource(Client, Id.AppendChildResource("backupInstances", backupInstanceName), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Lists the backup instances of the mapped source vault. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual AsyncPageable<CrossTenantBackupInstanceResource> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var context = new RequestContext { CancellationToken = cancellationToken };
            return new AsyncPageableWrapper<CrossTenantBackupInstanceResourceData, CrossTenantBackupInstanceResource>(
                PageableHelpers.CreateAsyncPageable(
                    _ => _backupInstancesFromDppCrossTenantVaultRestClient.CreateGetAllRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    (_, nextLink) => _backupInstancesFromDppCrossTenantVaultRestClient.CreateNextGetAllRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    element => CrossTenantBackupInstanceResourceData.DeserializeCrossTenantBackupInstanceResourceData(element, ModelSerializationExtensions.WireOptions),
                    _backupInstancesFromDppCrossTenantVaultRestClient.ClientDiagnostics, Pipeline,
                    "CrossTenantBackupInstanceCollection.GetAll", "value", "nextLink", context),
                data => new CrossTenantBackupInstanceResource(Client, Id.AppendChildResource("backupInstances", data.Name), data));
        }

        /// <summary> Lists the backup instances of the mapped source vault. </summary>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Pageable<CrossTenantBackupInstanceResource> GetAll(CancellationToken cancellationToken = default)
        {
            var context = new RequestContext { CancellationToken = cancellationToken };
            return new PageableWrapper<CrossTenantBackupInstanceResourceData, CrossTenantBackupInstanceResource>(
                PageableHelpers.CreatePageable(
                    _ => _backupInstancesFromDppCrossTenantVaultRestClient.CreateGetAllRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    (_, nextLink) => _backupInstancesFromDppCrossTenantVaultRestClient.CreateNextGetAllRequest(
                        new Uri(nextLink, UriKind.RelativeOrAbsolute), Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, context),
                    element => CrossTenantBackupInstanceResourceData.DeserializeCrossTenantBackupInstanceResourceData(element, ModelSerializationExtensions.WireOptions),
                    _backupInstancesFromDppCrossTenantVaultRestClient.ClientDiagnostics, Pipeline,
                    "CrossTenantBackupInstanceCollection.GetAll", "value", "nextLink", context),
                data => new CrossTenantBackupInstanceResource(Client, Id.AppendChildResource("backupInstances", data.Name), data));
        }

        /// <summary> Gets a backup instance if it exists through this cross-tenant vault mapping. </summary>
        /// <param name="backupInstanceName"> The name of the backup instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual async Task<NullableResponse<CrossTenantBackupInstanceResource>> GetIfExistsAsync(string backupInstanceName, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(backupInstanceName, nameof(backupInstanceName));
            using DiagnosticScope scope = _backupInstanceFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupInstanceCollection.GetIfExists");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _backupInstanceFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, backupInstanceName, context);
                await Pipeline.SendAsync(message, context.CancellationToken).ConfigureAwait(false);
                Response response = message.Response;
                if (response.Status == 404)
                {
                    return new NoValueResponse<CrossTenantBackupInstanceResource>(response);
                }
                if (response.Status != 200)
                {
                    throw new RequestFailedException(response);
                }
                CrossTenantBackupInstanceResourceData data = CrossTenantBackupInstanceResourceData.FromResponse(response);
                return data == null
                    ? new NoValueResponse<CrossTenantBackupInstanceResource>(response)
                    : Response.FromValue(new CrossTenantBackupInstanceResource(Client, Id.AppendChildResource("backupInstances", backupInstanceName), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Gets a backup instance if it exists through this cross-tenant vault mapping. </summary>
        /// <param name="backupInstanceName"> The name of the backup instance. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual NullableResponse<CrossTenantBackupInstanceResource> GetIfExists(string backupInstanceName, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(backupInstanceName, nameof(backupInstanceName));
            using DiagnosticScope scope = _backupInstanceFromDppCrossTenantVaultClientDiagnostics.CreateScope("CrossTenantBackupInstanceCollection.GetIfExists");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _backupInstanceFromDppCrossTenantVaultRestClient.CreateGetRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, backupInstanceName, context);
                Pipeline.Send(message, context.CancellationToken);
                Response response = message.Response;
                if (response.Status == 404)
                {
                    return new NoValueResponse<CrossTenantBackupInstanceResource>(response);
                }
                if (response.Status != 200)
                {
                    throw new RequestFailedException(response);
                }
                CrossTenantBackupInstanceResourceData data = CrossTenantBackupInstanceResourceData.FromResponse(response);
                return data == null
                    ? new NoValueResponse<CrossTenantBackupInstanceResource>(response)
                    : Response.FromValue(new CrossTenantBackupInstanceResource(Client, Id.AppendChildResource("backupInstances", backupInstanceName), data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
