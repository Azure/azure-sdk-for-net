// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Playwright.Models;
using Moq;
using Moq.Protected;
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
            resource.Protected().Setup<ArmClient>("Client").Returns(new ArmClient(new MockCredential()));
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

        [TestCase(false, "Failed")]
        [TestCase(true, "Failed")]
        [TestCase(false, "Canceled")]
        [TestCase(true, "Canceled")]
        [TestCase(false, "Updating")]
        [TestCase(true, "Updating")]
        public async Task GaUpdateReturnsSuccessfulResponseWithoutPolling(bool isAsync, string provisioningState)
        {
            var id = PlaywrightWorkspaceResource.CreateResourceIdentifier("00000000-0000-0000-0000-000000000000", "test", "workspace");
            var rawResponse = new MockResponse(200).SetContent(
                $"{{\"id\":\"{id}\",\"name\":\"workspace\",\"type\":\"Microsoft.LoadTestService/playwrightWorkspaces\",\"location\":\"eastus\",\"properties\":{{\"provisioningState\":\"{provisioningState}\"}}}}");
            var transport = new MockTransport(rawResponse);
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(PlaywrightWorkspaceResource.ResourceType, "2025-09-01");
            var client = new ArmClient(new MockCredential(), id.SubscriptionId, options);
            var resource = client.GetPlaywrightWorkspaceResource(id);
            var patch = new PlaywrightWorkspacePatch();

            Response<PlaywrightWorkspaceResource> response = isAsync
                ? await resource.UpdateAsync(patch)
                : resource.Update(patch);

            Assert.AreEqual(id, response.Value.Id);
            Assert.AreEqual(new PlaywrightProvisioningState(provisioningState), response.Value.Data.Properties.ProvisioningState);
            Assert.AreSame(rawResponse, response.GetRawResponse());
            Assert.IsFalse(rawResponse.IsDisposed);
            Assert.AreEqual(1, transport.Requests.Count);
            Assert.AreEqual(RequestMethod.Patch, transport.Requests[0].Method);
            StringAssert.Contains("api-version=2025-09-01", transport.Requests[0].Uri.ToString());
        }
    }
}
