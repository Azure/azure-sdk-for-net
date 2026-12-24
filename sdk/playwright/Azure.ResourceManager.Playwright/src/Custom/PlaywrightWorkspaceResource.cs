// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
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
            ArmOperation<PlaywrightWorkspaceResource> operation = await UpdateAsync(WaitUntil.Completed, patch, cancellationToken).ConfigureAwait(false);
            return Response.FromValue(operation.Value, operation.GetRawResponse());
        }
    }
}
