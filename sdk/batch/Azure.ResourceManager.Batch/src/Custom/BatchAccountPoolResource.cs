// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.Batch.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Batch
{
    // The new PATCH model would make the shipped Update(BatchAccountPoolData) methods ambiguous for null.
    // The management generator fixes resource operation names, so expose the patch through UpdateSettings
    // in custom code while preserving the original data-based methods and request serialization.
    [CodeGenSuppress("Update", typeof(BatchAccountPoolPatch), typeof(ETag?), typeof(CancellationToken))]
    [CodeGenSuppress("UpdateAsync", typeof(BatchAccountPoolPatch), typeof(ETag?), typeof(CancellationToken))]
    public partial class BatchAccountPoolResource
    {
        /// <summary> Updates the properties of an existing pool. </summary>
        /// <param name="data"> Pool properties to update. Properties not supplied are unchanged. </param>
        /// <param name="ifMatch"> The entity tag of the pool. Omit it or use "*" to update unconditionally. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="data"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Response<BatchAccountPoolResource>> UpdateAsync(BatchAccountPoolData data, ETag? ifMatch = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(data, nameof(data));

            using DiagnosticScope scope = _poolClientDiagnostics.CreateScope("BatchAccountPoolResource.Update");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _poolRestClient.CreateUpdateRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, BatchAccountPoolData.ToRequestContent(data), ifMatch, context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                return CreateUpdateResponse(result);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Updates the properties of an existing pool. </summary>
        /// <param name="data"> Pool properties to update. Properties not supplied are unchanged. </param>
        /// <param name="ifMatch"> The entity tag of the pool. Omit it or use "*" to update unconditionally. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="data"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<BatchAccountPoolResource> Update(BatchAccountPoolData data, ETag? ifMatch = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(data, nameof(data));

            using DiagnosticScope scope = _poolClientDiagnostics.CreateScope("BatchAccountPoolResource.Update");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _poolRestClient.CreateUpdateRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, BatchAccountPoolData.ToRequestContent(data), ifMatch, context);
                Response result = Pipeline.ProcessMessage(message, context);
                return CreateUpdateResponse(result);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Updates the properties of an existing pool using a patch model. </summary>
        /// <param name="patch"> Pool properties to update. Properties not supplied are unchanged. </param>
        /// <param name="ifMatch"> The entity tag of the pool. Omit it or use "*" to update unconditionally. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        public virtual async Task<Response<BatchAccountPoolResource>> UpdateSettingsAsync(BatchAccountPoolPatch patch, ETag? ifMatch = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));

            using DiagnosticScope scope = _poolClientDiagnostics.CreateScope("BatchAccountPoolResource.UpdateSettings");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _poolRestClient.CreateUpdateRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, BatchAccountPoolPatch.ToRequestContent(patch), ifMatch, context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                return CreateUpdateResponse(result);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Updates the properties of an existing pool using a patch model. </summary>
        /// <param name="patch"> Pool properties to update. Properties not supplied are unchanged. </param>
        /// <param name="ifMatch"> The entity tag of the pool. Omit it or use "*" to update unconditionally. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="patch"/> is null. </exception>
        public virtual Response<BatchAccountPoolResource> UpdateSettings(BatchAccountPoolPatch patch, ETag? ifMatch = default, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));

            using DiagnosticScope scope = _poolClientDiagnostics.CreateScope("BatchAccountPoolResource.UpdateSettings");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = _poolRestClient.CreateUpdateRequest(Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Parent.Name, Id.Name, BatchAccountPoolPatch.ToRequestContent(patch), ifMatch, context);
                Response result = Pipeline.ProcessMessage(message, context);
                return CreateUpdateResponse(result);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        // Generated tag helpers use these typed bridges; keeping them private avoids public overload ambiguity.
        private Response<BatchAccountPoolResource> Update(BatchAccountPoolPatch patch, ETag? ifMatch = default, CancellationToken cancellationToken = default)
            => UpdateSettings(patch, ifMatch, cancellationToken);

        private Task<Response<BatchAccountPoolResource>> UpdateAsync(BatchAccountPoolPatch patch, ETag? ifMatch = default, CancellationToken cancellationToken = default)
            => UpdateSettingsAsync(patch, ifMatch, cancellationToken);

        private Response<BatchAccountPoolResource> CreateUpdateResponse(Response response)
        {
            BatchAccountPoolData data = BatchAccountPoolData.FromResponse(response);
            if (data == null)
            {
                throw new RequestFailedException(response);
            }

            return Response.FromValue(new BatchAccountPoolResource(Client, data), response);
        }
    }
}
