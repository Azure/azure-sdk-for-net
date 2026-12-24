// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading;
using System.Threading.Tasks;
using Azure.ResourceManager.Playwright.Models;
using Moq;
using NUnit.Framework;

namespace Azure.ResourceManager.Playwright.Tests
{
    public class PlaywrightWorkspaceCompatibilityTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public async Task LegacyUpdateWaitsForCompletionAndReturnsResponse(bool isAsync)
        {
            var patch = new PlaywrightWorkspacePatch();
            using var cancellationSource = new CancellationTokenSource();
            var workspace = Mock.Of<PlaywrightWorkspaceResource>();
            var rawResponse = Mock.Of<Response>();
            var operation = new Mock<ArmOperation<PlaywrightWorkspaceResource>>();
            operation.SetupGet(value => value.Value).Returns(workspace);
            operation.Setup(value => value.GetRawResponse()).Returns(rawResponse);
            var resource = new Mock<PlaywrightWorkspaceResource> { CallBase = true };
            resource.Setup(value => value.Update(WaitUntil.Completed, patch, cancellationSource.Token)).Returns(operation.Object);
            resource.Setup(value => value.UpdateAsync(WaitUntil.Completed, patch, cancellationSource.Token)).ReturnsAsync(operation.Object);

            Response<PlaywrightWorkspaceResource> response = isAsync
                ? await resource.Object.UpdateAsync(patch, cancellationSource.Token)
                : resource.Object.Update(patch, cancellationSource.Token);

            Assert.AreSame(workspace, response.Value);
            Assert.AreSame(rawResponse, response.GetRawResponse());
            if (isAsync)
            {
                resource.Verify(value => value.UpdateAsync(WaitUntil.Completed, patch, cancellationSource.Token), Times.Once);
            }
            else
            {
                resource.Verify(value => value.Update(WaitUntil.Completed, patch, cancellationSource.Token), Times.Once);
            }
        }
    }
}
