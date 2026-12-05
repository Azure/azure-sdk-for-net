// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Marketplace.ProfessionalService.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using Assert = NUnit.Framework.Legacy.ClassicAssert;

namespace Azure.ResourceManager.Marketplace.ProfessionalService.Tests
{
    [TestFixture(false)]
    [TestFixture(true)]
    public class ProfessionalServiceOperationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string ResourceGroupName = "test-rg";
        private const string ResourceName = "test-service";
        private const string ResourcePath = "/subscriptions/" + SubscriptionId + "/resourceGroups/" + ResourceGroupName + "/providers/Microsoft.ProfessionalService/resources/" + ResourceName;
        private readonly bool _isAsync;

        public ProfessionalServiceOperationTests(bool isAsync)
        {
            _isAsync = isAsync;
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task PurchaseValidationPreservesPayloadAndErrors(bool subscriptionScope)
        {
            MockTransport transport = new MockTransport(Response(200, """
                {"isValid":false,"details":[{"code":"InvalidProduct","message":"Unknown product"}]}
                """));
            ArmClient client = CreateClient(transport);
            ProfessionalServicePurchaseValidationContent content = new ProfessionalServicePurchaseValidationContent(
                "global", new ProfessionalServicePurchaseValidationProperties("product-code", ResourceName) { IsAutoRenew = false });
            content.Tags.Add("environment", "test");

            Response<ProfessionalServiceValidationResult> result;
            if (subscriptionScope)
            {
                SubscriptionResource subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
                result = _isAsync ? await subscription.ValidatePurchaseBySubscriptionAsync(content) : subscription.ValidatePurchaseBySubscription(content);
            }
            else
            {
                ResourceGroupResource resourceGroup = client.GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
                result = _isAsync ? await resourceGroup.ValidatePurchaseAsync(content) : resourceGroup.ValidatePurchase(content);
            }

            Assert.IsFalse(result.Value.IsValid);
            Assert.AreEqual("InvalidProduct", result.Value.Details.Single().Code);
            Assert.AreEqual("Unknown product", result.Value.Details.Single().Message);
            MockRequest request = transport.SingleRequest;
            Assert.AreEqual(RequestMethod.Post, request.Method);
            string scope = subscriptionScope ? "" : "/resourceGroups/" + ResourceGroupName;
            Assert.AreEqual("/subscriptions/" + SubscriptionId + scope + "/providers/Microsoft.ProfessionalService/validate", request.Uri.ToUri().AbsolutePath);
            Assert.AreEqual("?api-version=2026-05-01", request.Uri.ToUri().Query);
            using JsonDocument payload = await ReadContent(request);
            Assert.AreEqual("global", payload.RootElement.GetProperty("location").GetString());
            Assert.AreEqual("test", payload.RootElement.GetProperty("tags").GetProperty("environment").GetString());
            JsonElement properties = payload.RootElement.GetProperty("properties");
            Assert.AreEqual("product-code", properties.GetProperty("productCode").GetString());
            Assert.AreEqual(ResourceName, properties.GetProperty("name").GetString());
            Assert.IsFalse(properties.GetProperty("autoRenew").GetBoolean());
            Assert.IsFalse(properties.TryGetProperty("provisioningState", out _));
        }

        [TestCase(null)]
        [TestCase(false)]
        [TestCase(true)]
        public async Task GetPreservesCustomerDataOptIn(bool? expandCustomerData)
        {
            MockTransport transport = new MockTransport(Response(200, ResourceJson(ResourceName)));
            ProfessionalServiceResource resource = CreateClient(transport).GetProfessionalServiceResource(new ResourceIdentifier(ResourcePath));

            Response<ProfessionalServiceResource> result = _isAsync ? await resource.GetAsync(expandCustomerData) : resource.Get(expandCustomerData);

            Assert.AreEqual(ResourceName, result.Value.Data.Name);
            Assert.AreEqual("P1M", result.Value.Data.Properties.TermUnit);
            Assert.AreEqual("P1Y", result.Value.Data.Properties.BillingPeriod);
            Assert.AreEqual(ResourcePath, transport.SingleRequest.Uri.ToUri().AbsolutePath);
            string expectedQuery = "?api-version=2026-05-01";
            if (expandCustomerData.HasValue)
            {
                expectedQuery += "&$expandCustomerData=" + (expandCustomerData.Value ? "true" : "false");
            }
            Assert.AreEqual(expectedQuery, transport.SingleRequest.Uri.ToUri().Query);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task PagingFollowsRelativeContinuationAndPreservesResources(bool subscriptionScope)
        {
            string listPath = subscriptionScope
                ? "/subscriptions/" + SubscriptionId + "/providers/Microsoft.ProfessionalService/resources"
                : ResourcePath.Substring(0, ResourcePath.LastIndexOf('/'));
            string nextLink = listPath + "?api-version=2026-05-01&continuationToken=next";
            MockTransport transport = new MockTransport(
                Response(200, $$"""{"value":[{{ResourceJson(ResourceName)}}],"nextLink":"{{nextLink}}"}"""),
                Response(200, $$"""{"value":[{{ResourceJson("second-service")}}]}"""));
            ArmClient client = CreateClient(transport);
            List<ProfessionalServiceResource> resources = new List<ProfessionalServiceResource>();
            if (subscriptionScope)
            {
                SubscriptionResource subscription = client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId));
                if (_isAsync)
                {
                    await foreach (ProfessionalServiceResource resource in subscription.GetProfessionalServicesAsync())
                    {
                        resources.Add(resource);
                    }
                }
                else
                {
                    resources.AddRange(subscription.GetProfessionalServices());
                }
            }
            else
            {
                ProfessionalServiceCollection collection = client.GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName)).GetProfessionalServices();
                if (_isAsync)
                {
                    await foreach (ProfessionalServiceResource resource in collection.GetAllAsync())
                    {
                        resources.Add(resource);
                    }
                }
                else
                {
                    resources.AddRange(collection.GetAll());
                }
            }

            CollectionAssert.AreEqual(new[] { ResourceName, "second-service" }, resources.Select(resource => resource.Data.Name));
            Assert.AreEqual(2, transport.Requests.Count);
            Assert.AreEqual(listPath, transport.Requests[0].Uri.ToUri().AbsolutePath);
            Assert.AreEqual(nextLink, transport.Requests[1].Uri.ToUri().PathAndQuery);
            Assert.IsTrue(resources.All(resource => resource.Data.Properties.ProductCode == "product-code"));
        }

        [Test]
        public async Task CreatePollsSubscriptionOperationStatusAndReturnsFinalResource()
        {
            string operationPath = "/subscriptions/" + SubscriptionId + "/providers/Microsoft.ProfessionalService/operationStatuses/operation-id";
            MockTransport transport = new MockTransport(
                Response(201, ResourceJson(ResourceName)).WithHeader("Azure-AsyncOperation", "https://management.azure.com" + operationPath),
                Response(200, """{"status":"Succeeded"}"""),
                Response(200, ResourceJson(ResourceName)));
            ProfessionalServiceCollection collection = CreateClient(transport).GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName)).GetProfessionalServices();
            ProfessionalServiceData data = new ProfessionalServiceData("global") { Properties = new ProfessionalServiceResourceProperties("product-code") };

            ArmOperation<ProfessionalServiceResource> operation = _isAsync
                ? await collection.CreateOrUpdateAsync(WaitUntil.Started, ResourceName, data)
                : collection.CreateOrUpdate(WaitUntil.Started, ResourceName, data);
            Assert.IsFalse(operation.HasCompleted);
            Assert.AreEqual(1, transport.Requests.Count);
            if (_isAsync)
            {
                await operation.UpdateStatusAsync();
            }
            else
            {
                operation.UpdateStatus();
            }

            Assert.IsTrue(operation.HasCompleted);
            Assert.AreEqual(ResourceName, operation.Value.Data.Name);
            Assert.AreEqual("product-code", operation.Value.Data.Properties.ProductCode);
            Assert.AreEqual(3, transport.Requests.Count);
            Assert.AreEqual(RequestMethod.Put, transport.Requests[0].Method);
            Assert.AreEqual(operationPath, transport.Requests[1].Uri.ToUri().AbsolutePath);
            Assert.AreEqual(ResourcePath, transport.Requests[2].Uri.ToUri().AbsolutePath);
        }

        [Test]
        public async Task ValidateUpdateUsesPatchWireNames()
        {
            MockTransport transport = new MockTransport(Response(200, """{"isValid":true,"details":[]}"""));
            ProfessionalServiceResource resource = CreateClient(transport).GetProfessionalServiceResource(new ResourceIdentifier(ResourcePath));
            ProfessionalServicePatch patch = new ProfessionalServicePatch
            {
                Properties = new ProfessionalServiceResourceUpdateProperties { IsAutoRenew = false, Quantity = 2 }
            };

            Response<ProfessionalServiceValidationResult> result = _isAsync ? await resource.ValidateUpdateAsync(patch) : resource.ValidateUpdate(patch);

            Assert.IsTrue(result.Value.IsValid);
            Assert.IsEmpty(result.Value.Details);
            Assert.AreEqual(RequestMethod.Post, transport.SingleRequest.Method);
            Assert.AreEqual(ResourcePath + "/validate", transport.SingleRequest.Uri.ToUri().AbsolutePath);
            using JsonDocument payload = await ReadContent(transport.SingleRequest);
            JsonElement properties = payload.RootElement.GetProperty("properties");
            Assert.IsFalse(properties.GetProperty("autoRenew").GetBoolean());
            Assert.AreEqual(2, properties.GetProperty("quantity").GetInt64());
        }

        [Test]
        public async Task UpdateUnsubscribeAndDeleteUseExpectedRoutesAndPayloads()
        {
            MockTransport transport = new MockTransport(
                Response(200, ResourceJson(ResourceName)),
                Response(200, ResourceJson(ResourceName)),
                new MockResponse(204));
            ProfessionalServiceResource resource = CreateClient(transport).GetProfessionalServiceResource(new ResourceIdentifier(ResourcePath));
            ProfessionalServicePatch patch = new ProfessionalServicePatch
            {
                Properties = new ProfessionalServiceResourceUpdateProperties { Quantity = 2 }
            };
            ArmOperation<ProfessionalServiceResource> update = _isAsync
                ? await resource.UpdateAsync(WaitUntil.Completed, patch)
                : resource.Update(WaitUntil.Completed, patch);
            Assert.IsTrue(update.HasCompleted);
            Assert.AreEqual(ResourceName, update.Value.Data.Name);

            ProfessionalServiceUnsubscribeContent content = new ProfessionalServiceUnsubscribeContent { IsUnsubscribeOnly = true };
            ArmOperation<ProfessionalServiceResource> unsubscribe = _isAsync
                ? await resource.UnsubscribeAsync(WaitUntil.Completed, content)
                : resource.Unsubscribe(WaitUntil.Completed, content);
            Assert.IsTrue(unsubscribe.HasCompleted);
            Assert.AreEqual(ResourceName, unsubscribe.Value.Data.Name);

            ArmOperation delete = _isAsync
                ? await resource.DeleteAsync(WaitUntil.Completed)
                : resource.Delete(WaitUntil.Completed);
            Assert.IsTrue(delete.HasCompleted);
            Assert.AreEqual(3, transport.Requests.Count);
            Assert.AreEqual(RequestMethod.Patch, transport.Requests[0].Method);
            Assert.AreEqual(ResourcePath, transport.Requests[0].Uri.ToUri().AbsolutePath);
            using JsonDocument patchPayload = await ReadContent(transport.Requests[0]);
            Assert.AreEqual(2, patchPayload.RootElement.GetProperty("properties").GetProperty("quantity").GetInt64());
            Assert.AreEqual(RequestMethod.Post, transport.Requests[1].Method);
            Assert.AreEqual(ResourcePath + "/unsubscribe", transport.Requests[1].Uri.ToUri().AbsolutePath);
            using JsonDocument unsubscribePayload = await ReadContent(transport.Requests[1]);
            Assert.IsTrue(unsubscribePayload.RootElement.GetProperty("unsubscribeOnly").GetBoolean());
            Assert.AreEqual(RequestMethod.Delete, transport.Requests[2].Method);
            Assert.AreEqual(ResourcePath, transport.Requests[2].Uri.ToUri().AbsolutePath);
        }

        [Test]
        public void ValidationPropagatesCancellationToTransport()
        {
            CancellationToken observedCancellationToken = default;
            MockTransport transport = MockTransport.FromMessageCallback(message =>
            {
                observedCancellationToken = message.CancellationToken;
                message.CancellationToken.ThrowIfCancellationRequested();
                return Response(200, """{"isValid":true,"details":[]}""");
            });
            ResourceGroupResource resourceGroup = CreateClient(transport).GetResourceGroupResource(ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName));
            ProfessionalServicePurchaseValidationContent content = new ProfessionalServicePurchaseValidationContent(
                "global", new ProfessionalServicePurchaseValidationProperties("product-code", ResourceName));
            CancellationToken cancellationToken = new CancellationToken(true);

            if (_isAsync)
            {
                Assert.CatchAsync<OperationCanceledException>(async () => await resourceGroup.ValidatePurchaseAsync(content, cancellationToken));
            }
            else
            {
                Assert.Catch<OperationCanceledException>(() => resourceGroup.ValidatePurchase(content, cancellationToken));
            }
            Assert.IsTrue(observedCancellationToken.IsCancellationRequested);
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            ArmClientOptions options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }

        private static MockResponse Response(int status, string content)
        {
            MockResponse response = new MockResponse(status);
            response.SetContent(content);
            return response;
        }

        private static string ResourceJson(string name) => $$"""
            {
              "id":"/subscriptions/{{SubscriptionId}}/resourceGroups/{{ResourceGroupName}}/providers/Microsoft.ProfessionalService/resources/{{name}}",
              "name":"{{name}}",
              "type":"Microsoft.ProfessionalService/resources",
              "location":"global",
              "properties":{"productCode":"product-code","provisioningState":"Succeeded","termUnit":"P1M","billingPeriod":"P1Y"}
            }
            """;

        private static async Task<JsonDocument> ReadContent(MockRequest request)
        {
            using MemoryStream stream = new MemoryStream();
            await request.Content.WriteToAsync(stream, CancellationToken.None);
            stream.Position = 0;
            return JsonDocument.Parse(stream);
        }
    }
}
