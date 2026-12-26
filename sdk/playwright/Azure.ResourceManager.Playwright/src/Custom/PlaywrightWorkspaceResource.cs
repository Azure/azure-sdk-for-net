// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.Playwright.Models;

namespace Azure.ResourceManager.Playwright
{
    // PATCH is now long-running, but 1.0.0 shipped Response-returning updates. Preserve that public contract.
    public partial class PlaywrightWorkspaceResource
    {
        /// <summary> Updates a Playwright workspace and waits for completion. </summary>
        /// <param name="patch"> The resource properties to update. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The updated workspace. </returns>
        // Existing callers do not supply WaitUntil or consume ArmOperation; adapt the new service operation to their response contract.
        // Hide this compatibility overload so new callers explicitly choose whether to wait for the long-running PATCH.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<PlaywrightWorkspaceResource> Update(PlaywrightWorkspacePatch patch, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));
            // The GA PATCH is synchronous: resource provisioningState is data, not an LRO status.
            // Polling its successful response would reject Failed/Canceled resources or send extra GETs.
            if (TryGetApiVersion(ResourceType, out string apiVersion) && apiVersion == "2025-09-01")
            {
                using DiagnosticScope scope = _playwrightWorkspacesClientDiagnostics.CreateScope("PlaywrightWorkspaceResource.Update");
                scope.Start();
                try
                {
                    RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                    using HttpMessage message = _playwrightWorkspacesRestClient.CreateUpdateRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, PlaywrightWorkspacePatch.ToRequestContent(patch), context);
                    Response response = Pipeline.ProcessMessage(message, context);
                    var resource = new PlaywrightWorkspaceResource(Client, PlaywrightWorkspaceData.FromResponse(response));
                    // Transfer response ownership to the caller before disposing the message.
                    message.Response = null;
                    return Response.FromValue(resource, response);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            ArmOperation<PlaywrightWorkspaceResource> operation = Update(WaitUntil.Completed, patch, cancellationToken);
            return Response.FromValue(operation.Value, operation.GetRawResponse());
        }

        /// <summary> Updates a Playwright workspace and waits for completion. </summary>
        /// <param name="patch"> The resource properties to update. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The updated workspace. </returns>
        // Preserve the shipped Task<Response<T>> signature while the generated PATCH method now returns Task<ArmOperation<T>>.
        // Hide this compatibility overload so new callers explicitly choose whether to wait for the long-running PATCH.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Response<PlaywrightWorkspaceResource>> UpdateAsync(PlaywrightWorkspacePatch patch, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(patch, nameof(patch));
            // Preserve the synchronous GA wire contract instead of interpreting resource state as PATCH completion.
            if (TryGetApiVersion(ResourceType, out string apiVersion) && apiVersion == "2025-09-01")
            {
                using DiagnosticScope scope = _playwrightWorkspacesClientDiagnostics.CreateScope("PlaywrightWorkspaceResource.Update");
                scope.Start();
                try
                {
                    RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                    using HttpMessage message = _playwrightWorkspacesRestClient.CreateUpdateRequest(
                        Guid.Parse(Id.SubscriptionId), Id.ResourceGroupName, Id.Name, PlaywrightWorkspacePatch.ToRequestContent(patch), context);
                    Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                    var resource = new PlaywrightWorkspaceResource(Client, PlaywrightWorkspaceData.FromResponse(response));
                    // Transfer response ownership to the caller before disposing the message.
                    message.Response = null;
                    return Response.FromValue(resource, response);
                }
                catch (Exception e)
                {
                    scope.Failed(e);
                    throw;
                }
            }

            ArmOperation<PlaywrightWorkspaceResource> operation = await UpdateAsync(WaitUntil.Completed, patch, cancellationToken).ConfigureAwait(false);
            return Response.FromValue(operation.Value, operation.GetRawResponse());
        }
    }
}
