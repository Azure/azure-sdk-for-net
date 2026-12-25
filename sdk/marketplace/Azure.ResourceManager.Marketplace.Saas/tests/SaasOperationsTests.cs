// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.Core.Tests;
using Azure.ResourceManager.Marketplace.Saas.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;
using Assert = NUnit.Framework.Legacy.ClassicAssert;

namespace Azure.ResourceManager.Marketplace.Saas.Tests
{
    public class SaasOperationsTests : ClientTestBase
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string ResourceGroupName = "saas-tests";
        private const string ResourceName = "subscription";
        private static readonly ResourceIdentifier ResourceId = SaasResource.CreateResourceIdentifier(SubscriptionId, ResourceGroupName, ResourceName);
        private const string PollingUri = "https://management.azure.com/subscriptions/" + SubscriptionId + "/providers/Microsoft.SaaS/operationStatuses/test-operation?api-version=2026-04-01";

        public SaasOperationsTests(bool isAsync) : base(isAsync)
        {
        }

        [Test]
        public async Task CreateOrUpdatePollsAndReadsFinalResource()
        {
            var transport = new MockTransport(
                new MockResponse(201).SetContent(ResourceJson()).WithHeader("Azure-AsyncOperation", PollingUri),
                new MockResponse(200).SetContent("""{"status":"Succeeded"}"""),
                new MockResponse(200).SetContent(ResourceJson()));
            ArmClient client = CreateArmClient(transport);
            SaasCollection collection = client.GetResourceGroupResource(ResourceId.Parent).GetAllSaas();
            var data = new SaasData("global")
            {
                Properties = new SaasResourceProperties { ProductCode = "product", Quantity = 3, IsAutoRenew = false }
            };

            ArmOperation<SaasResource> operation = await collection.CreateOrUpdateAsync(WaitUntil.Completed, ResourceName, data);

            Assert.IsTrue(operation.HasCompleted);
            Assert.AreEqual(ResourceId, operation.Value.Id);
            Assert.AreEqual("P1Y", operation.Value.Data.Properties.TermUnit);
            Assert.AreEqual("P1M", operation.Value.Data.Properties.BillingPeriod);
            Assert.AreEqual(3, transport.Requests.Count);
            AssertRequest(transport.Requests[0], RequestMethod.Put, ResourceId.ToString());
            Assert.AreEqual(PollingUri, transport.Requests[1].Uri.ToString());
            AssertRequest(transport.Requests[2], RequestMethod.Get, ResourceId.ToString());
            using JsonDocument body = ReadBody(transport.Requests[0]);
            Assert.AreEqual("global", body.RootElement.GetProperty("location").GetString());
            JsonElement properties = body.RootElement.GetProperty("properties");
            Assert.AreEqual("product", properties.GetProperty("productCode").GetString());
            Assert.AreEqual(3, properties.GetProperty("quantity").GetInt64());
            Assert.IsFalse(properties.GetProperty("autoRenew").GetBoolean());
            Assert.IsFalse(properties.TryGetProperty("provisioningState", out _));
        }

        [Test]
        public async Task UpdateSendsOnlyPatchPropertiesAndWaitsForCompletion()
        {
            var transport = new MockTransport(
                new MockResponse(202).WithHeader("Location", PollingUri),
                new MockResponse(200).SetContent(ResourceJson()));
            SaasResource resource = CreateArmClient(transport).GetSaasResource(ResourceId);
            var patch = new SaasPatch
            {
                Properties = new SaasResourceUpdateProperties { IsAutoRenew = false, Quantity = 4 }
            };
            patch.Tags.Add("environment", "test");

            ArmOperation<SaasResource> operation = await resource.UpdateAsync(WaitUntil.Completed, patch);

            Assert.IsTrue(operation.HasCompleted);
            Assert.AreEqual(ResourceId, operation.Value.Id);
            Assert.AreEqual(2, transport.Requests.Count);
            AssertRequest(transport.Requests[0], RequestMethod.Patch, ResourceId.ToString());
            Assert.AreEqual(PollingUri, transport.Requests[1].Uri.ToString());
            using JsonDocument body = ReadBody(transport.Requests[0]);
            JsonElement properties = body.RootElement.GetProperty("properties");
            Assert.IsFalse(properties.GetProperty("autoRenew").GetBoolean());
            Assert.AreEqual(4, properties.GetProperty("quantity").GetInt64());
            Assert.IsFalse(properties.TryGetProperty("productCode", out _));
            Assert.IsFalse(body.RootElement.TryGetProperty("location", out _));
            Assert.AreEqual("test", body.RootElement.GetProperty("tags").GetProperty("environment").GetString());
        }

        [Test]
        public async Task UnsubscribePreservesOptionsAndReturnsCancelledSubscription()
        {
            var transport = new MockTransport(
                new MockResponse(202).WithHeader("Location", PollingUri),
                new MockResponse(200).SetContent(ResourceJson(status: "Unsubscribed")));
            SaasResource resource = CreateArmClient(transport).GetSaasResource(ResourceId);
            var content = new SaasUnsubscribeConfig
            {
                IsUnsubscribeOnly = true,
                ReasonCode = 2,
                Feedback = "No longer needed",
                DeletionSource = SaasDeletionSource.CustomerCancellation
            };

            ArmOperation<SaasResource> operation = await resource.UnsubscribeAsync(WaitUntil.Completed, content);

            Assert.IsTrue(operation.HasCompleted);
            Assert.AreEqual(SaasResourceStatus.Unsubscribed, operation.Value.Data.Properties.Status);
            Assert.AreEqual(2, transport.Requests.Count);
            AssertRequest(transport.Requests[0], RequestMethod.Post, ResourceId + "/unsubscribe");
            using JsonDocument body = ReadBody(transport.Requests[0]);
            Assert.IsTrue(body.RootElement.GetProperty("unsubscribeOnly").GetBoolean());
            Assert.AreEqual(2, body.RootElement.GetProperty("reasonCode").GetInt32());
            Assert.AreEqual("No longer needed", body.RootElement.GetProperty("feedback").GetString());
            Assert.AreEqual("CustomerCancellation", body.RootElement.GetProperty("deletionSource").GetString());
        }

        [TestCase("resource-group")]
        [TestCase("subscription")]
        [TestCase("tenant")]
        public async Task ListingFollowsContinuationAtEachScope(string scope)
        {
            bool tenant = scope == "tenant";
            string path = tenant ? "/providers/Microsoft.SaaS/saasresources"
                : scope == "subscription" ? "/subscriptions/" + SubscriptionId + "/providers/Microsoft.SaaS/resources"
                : ResourceId.Parent + "/providers/Microsoft.SaaS/resources";
            string nextLink = path + "?api-version=2026-04-01&skiptoken=next";
            var transport = new MockTransport(
                new MockResponse(200).SetContent($$"""{"value":[{{ResourceJson(tenant)}}],"nextLink":"{{nextLink}}"}"""),
                new MockResponse(200).SetContent("""{"value":[]}"""));
            ArmClient client = CreateArmClient(transport);
            var identifiers = new List<ResourceIdentifier>();

            if (tenant)
            {
                SaasTenantCollection collection = InstrumentClient(new SaasTenantCollection(client, new ResourceIdentifier("/")));
                await foreach (SaasTenantResource resource in collection.GetAllAsync())
                {
                    identifiers.Add(resource.Id);
                }
            }
            else
            {
                AsyncPageable<SaasResource> resources = scope == "subscription"
                    ? client.GetSubscriptionResource(SubscriptionResource.CreateResourceIdentifier(SubscriptionId)).GetSaasAsync()
                    : client.GetResourceGroupResource(ResourceId.Parent).GetAllSaas().GetAllAsync();
                await foreach (SaasResource resource in resources)
                {
                    identifiers.Add(resource.Id);
                }
            }

            Assert.AreEqual(1, identifiers.Count);
            Assert.AreEqual(tenant ? SaasTenantResource.CreateResourceIdentifier(ResourceName) : ResourceId, identifiers[0]);
            Assert.AreEqual(2, transport.Requests.Count);
            AssertRequest(transport.Requests[0], RequestMethod.Get, path);
            Assert.AreEqual(nextLink, transport.Requests[1].Uri.ToUri().PathAndQuery);
        }

        [Test]
        public async Task ValidatePurchaseSendsProposedNameAndReturnsValidationErrors()
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(
                """{"isValid":false,"details":[{"code":"InvalidProductCode","message":"The product was not found."}]}"""));
            ResourceGroupResource group = CreateArmClient(transport).GetResourceGroupResource(ResourceId.Parent);
            var content = new SaasPurchaseValidationContent("global",
                new SaasPurchaseValidationProperties(ResourceName) { ProductCode = "invalid-product", IsAutoRenew = false });
            using var listener = new ClientDiagnosticListener("Azure.ResourceManager.Marketplace.Saas.Mocking", asyncLocal: true);

            Response<SaasResourceValidationResult> response = await group.ValidatePurchaseAsync(content);

            Assert.IsFalse(response.Value.IsValid);
            Assert.AreEqual("InvalidProductCode", response.Value.Details[0].Code);
            Assert.AreEqual("The product was not found.", response.Value.Details[0].Message);
            listener.AssertScope("MockableMarketplaceSaasResourceGroupResource.ValidatePurchase",
                new KeyValuePair<string, string>("az.namespace", "Microsoft.SaaS"));
            AssertRequest(transport.SingleRequest, RequestMethod.Post, ResourceId.Parent + "/providers/Microsoft.SaaS/validate");
            using JsonDocument body = ReadBody(transport.SingleRequest);
            JsonElement properties = body.RootElement.GetProperty("properties");
            Assert.AreEqual(ResourceName, properties.GetProperty("name").GetString());
            Assert.AreEqual("invalid-product", properties.GetProperty("productCode").GetString());
            Assert.IsFalse(properties.GetProperty("autoRenew").GetBoolean());
        }

        [Test]
        public async Task CheckNameAvailabilityUsesArmResourceTypeWireValue()
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(
                """{"nameAvailable":false,"reason":"AlreadyExists","message":"Choose another name."}"""));
            SubscriptionResource subscription = CreateArmClient(transport).GetSubscriptionResource(
                SubscriptionResource.CreateResourceIdentifier(SubscriptionId));

            Response<SaasNameAvailabilityResult> response = await subscription.CheckSaasNameAvailabilityAsync(
                new SaasNameAvailabilityContent { Name = ResourceName, ResourceType = SaasResource.ResourceType });

            Assert.IsFalse(response.Value.IsNameAvailable);
            Assert.AreEqual(SaasNameUnavailableReason.AlreadyExists, response.Value.Reason);
            AssertRequest(transport.SingleRequest, RequestMethod.Post,
                "/subscriptions/" + SubscriptionId + "/providers/Microsoft.SaaS/checkNameAvailability");
            using JsonDocument body = ReadBody(transport.SingleRequest);
            Assert.AreEqual("Microsoft.SaaS/resources", body.RootElement.GetProperty("type").GetString());
            Assert.IsFalse(body.RootElement.TryGetProperty("resourceType", out _));
        }

        [Test]
        public async Task GetAccessTokenPreservesEncodedOfferUri()
        {
            const string offerUri = "https://publisher.example/offer?token=test%2Btoken%2Fvalue%3D";
            var transport = new MockTransport(new MockResponse(200).SetContent(
                $$"""{"publisherOfferBaseUri":"https://publisher.example/offer","token":"test+token/value=","offerUriWithToken":"{{offerUri}}","expiryTime":"2026-04-01T12:00:00Z"}"""));
            SaasResource resource = CreateArmClient(transport).GetSaasResource(ResourceId);

            Response<SaasAccessTokenResult> response = await resource.GetAccessTokenAsync();

            Assert.AreEqual(new Uri("https://publisher.example/offer"), response.Value.PublisherOfferBaseUri);
            Assert.AreEqual(offerUri, response.Value.OfferUriWithToken.OriginalString);
            Assert.AreEqual("test+token/value=", response.Value.Token);
            Assert.AreEqual(new DateTimeOffset(2026, 4, 1, 12, 0, 0, TimeSpan.Zero), response.Value.ExpiryOn);
            AssertRequest(transport.SingleRequest, RequestMethod.Post, ResourceId + "/listAccessToken");
        }

        private ArmClient CreateArmClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return InstrumentClient(new ArmClient(new MockCredential(), SubscriptionId, options));
        }

        private static string ResourceJson(bool tenant = false, string status = "Subscribed")
        {
            ResourceIdentifier id = tenant ? SaasTenantResource.CreateResourceIdentifier(ResourceName) : ResourceId;
            return $$$"""{"id":"{{{id}}}","name":"{{{ResourceName}}}","type":"{{{id.ResourceType}}}","location":"global","properties":{"provisioningState":"Succeeded","status":"{{{status}}}","termUnit":"P1Y","billingPeriod":"P1M"}}""";
        }

        private static void AssertRequest(MockRequest request, RequestMethod method, string path)
        {
            Assert.AreEqual(method, request.Method);
            Assert.AreEqual(path + "?api-version=2026-04-01", request.Uri.ToUri().PathAndQuery);
        }

        private static JsonDocument ReadBody(MockRequest request)
        {
            using var stream = new MemoryStream();
            request.Content.WriteTo(stream, CancellationToken.None);
            return JsonDocument.Parse(stream.ToArray());
        }
    }
}
