// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.Playwright.Models;

namespace Azure.ResourceManager.Playwright
{
    // Preserve the shipped response-returning signatures while adopting the service's long-running PATCH behavior.
    public partial class PlaywrightWorkspaceResource
    {
        /// <summary> Updates a Playwright workspace and waits for completion. </summary>
        /// <param name="patch"> The resource properties to update. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The updated workspace. </returns>
        // Adapt the shipped overload to the LRO; new callers should explicitly choose whether to wait.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual Response<PlaywrightWorkspaceResource> Update(PlaywrightWorkspacePatch patch, CancellationToken cancellationToken = default)
        {
            ArmOperation<PlaywrightWorkspaceResource> operation = Update(WaitUntil.Completed, patch, cancellationToken);
            return Response.FromValue(operation.Value, operation.GetRawResponse());
        }

        /// <summary> Updates a Playwright workspace and waits for completion. </summary>
        /// <param name="patch"> The resource properties to update. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The updated workspace. </returns>
        // Adapt the shipped async overload to the LRO without a separate API-version-specific request path.
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual async Task<Response<PlaywrightWorkspaceResource>> UpdateAsync(PlaywrightWorkspacePatch patch, CancellationToken cancellationToken = default)
        {
            ArmOperation<PlaywrightWorkspaceResource> operation = await UpdateAsync(WaitUntil.Completed, patch, cancellationToken).ConfigureAwait(false);
            return Response.FromValue(operation.Value, operation.GetRawResponse());
        }
    }
}
