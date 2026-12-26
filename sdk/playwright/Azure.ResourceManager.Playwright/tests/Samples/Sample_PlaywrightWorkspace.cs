// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading.Tasks;
using Azure.Core;
using Azure.Identity;
using Azure.ResourceManager.Playwright.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Playwright.Samples
{
    public class Sample_PlaywrightWorkspace
    {
        [Test]
        [Ignore("Only validating compilation of examples")]
        public async Task DisconnectSubnet()
        {
            #region Snippet:PlaywrightWorkspaceDisconnectSubnet
            ArmClient client = new ArmClient(new DefaultAzureCredential());
            ResourceIdentifier workspaceId = PlaywrightWorkspaceResource.CreateResourceIdentifier(
                "<subscription-id>", "<resource-group-name>", "<workspace-name>");
            PlaywrightWorkspaceResource workspace = client.GetPlaywrightWorkspaceResource(workspaceId);

            var properties = ArmPlaywrightModelFactory.PlaywrightWorkspaceUpdateProperties();
            properties.SubnetId = null;
            var patch = new PlaywrightWorkspacePatch { Properties = properties };
            await workspace.UpdateAsync(WaitUntil.Completed, patch);
            #endregion
        }
    }
}
