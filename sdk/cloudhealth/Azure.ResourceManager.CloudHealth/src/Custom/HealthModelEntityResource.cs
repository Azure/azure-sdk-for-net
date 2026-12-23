// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.CloudHealth.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.CloudHealth
{
    [CodeGenSuppress("Update", typeof(HealthModelEntityPatch), typeof(CancellationToken))]
    [CodeGenSuppress("UpdateAsync", typeof(HealthModelEntityPatch), typeof(CancellationToken))]
    public partial class HealthModelEntityResource
    {
        // The GA Update methods use PUT and accept signal groups and alerts, which PATCH cannot update.
        /// <summary> Replaces the entity using its complete resource data. </summary>
        /// <param name="waitUntil"> Whether to wait for the operation to complete. </param>
        /// <param name="data"> The entity data to write. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="data"/> is null. </exception>
        public virtual async Task<ArmOperation<HealthModelEntityResource>> UpdateAsync(
            WaitUntil waitUntil, HealthModelEntityData data, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(data, nameof(data));

            return await new HealthModelEntityCollection(Client, Id.Parent)
                .CreateOrUpdateAsync(waitUntil, Id.Name, data, cancellationToken).ConfigureAwait(false);
        }

        /// <summary> Replaces the entity using its complete resource data. </summary>
        /// <param name="waitUntil"> Whether to wait for the operation to complete. </param>
        /// <param name="data"> The entity data to write. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="data"/> is null. </exception>
        public virtual ArmOperation<HealthModelEntityResource> Update(
            WaitUntil waitUntil, HealthModelEntityData data, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(data, nameof(data));

            return new HealthModelEntityCollection(Client, Id.Parent)
                .CreateOrUpdate(waitUntil, Id.Name, data, cancellationToken);
        }

        /// <summary> Updates selected entity properties without replacing PUT-only signal groups or alerts. </summary>
        /// <param name="patch"> The properties to update. Omitted properties are unchanged. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        public virtual async Task<Response<HealthModelEntityResource>> UpdatePropertiesAsync(
            HealthModelEntityPatch patch, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));

            using DiagnosticScope scope = _entitiesClientDiagnostics.CreateScope("HealthModelEntityResource.UpdateProperties");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _entitiesRestClient.CreateUpdatePropertiesRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name,
                    HealthModelEntityPatch.ToRequestContent(patch), context);
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                HealthModelEntityData data = HealthModelEntityData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new HealthModelEntityResource(Client, data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Updates selected entity properties without replacing PUT-only signal groups or alerts. </summary>
        /// <param name="patch"> The properties to update. Omitted properties are unchanged. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        public virtual Response<HealthModelEntityResource> UpdateProperties(
            HealthModelEntityPatch patch, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));

            using DiagnosticScope scope = _entitiesClientDiagnostics.CreateScope("HealthModelEntityResource.UpdateProperties");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _entitiesRestClient.CreateUpdatePropertiesRequest(
                    Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name,
                    HealthModelEntityPatch.ToRequestContent(patch), context);
                Response response = Pipeline.ProcessMessage(message, context);
                HealthModelEntityData data = HealthModelEntityData.FromResponse(response);
                if (data == null)
                {
                    throw new RequestFailedException(response);
                }
                return Response.FromValue(new HealthModelEntityResource(Client, data), response);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
