// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Consumption.Mocking;
using Azure.ResourceManager.Consumption.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Consumption.Tests
{
    public class ReservationRecommendationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private const string ManagementGroupId = "/providers/Microsoft.Management/managementGroups/example-group";

        [TestCase(false)]
        [TestCase(true)]
        public async Task LegacyDetailsOverloadForwardsCancellationToken(bool isAsync)
        {
            using var cancellationSource = new CancellationTokenSource();
            var response = new MockResponse(200);
            response.SetContent("""{"properties":{"currency":"USD"}}""");
            var transport = new MockTransport(response);
            var cancellationPolicy = new CancellationTokenPolicy();
            var options = new ArmClientOptions { Transport = transport };
            options.AddPolicy(cancellationPolicy, HttpPipelinePosition.PerCall);
            var client = new ArmClient(new MockCredential(), SubscriptionId, options);
            var operations = new MockableConsumptionArmClient(client, ResourceIdentifier.Root);
            var scope = new ResourceIdentifier($"/subscriptions/{SubscriptionId}");

            var result = isAsync
                ? await operations.GetConsumptionReservationRecommendationDetailsAsync(scope, ConsumptionReservationRecommendationScope.Single, "eastus", ConsumptionReservationRecommendationTerm.P1Y, ConsumptionReservationRecommendationLookBackPeriod.Last07Days, "Standard_DS1_v2", cancellationSource.Token)
                : operations.GetConsumptionReservationRecommendationDetails(scope, ConsumptionReservationRecommendationScope.Single, "eastus", ConsumptionReservationRecommendationTerm.P1Y, ConsumptionReservationRecommendationLookBackPeriod.Last07Days, "Standard_DS1_v2", cancellationSource.Token);

            Assert.AreEqual("USD", result.Value.Currency);
            Assert.AreEqual(cancellationSource.Token, cancellationPolicy.CancellationToken);
            StringAssert.DoesNotContain("managementGroupId=", transport.SingleRequest.Uri.ToUri().Query);
            StringAssert.DoesNotContain("$filter=", Uri.UnescapeDataString(transport.SingleRequest.Uri.ToUri().Query));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task DetailsSendsManagementGroupId(bool isAsync)
        {
            var response = new MockResponse(200);
            response.SetContent($$"""
                {
                  "properties": {
                    "scope": "ManagementGroup",
                    "managementGroupId": "{{ManagementGroupId}}",
                    "tenantId": "example-tenant",
                    "projectedUsage": { "totalRetailUsageInCUs": 12.5 }
                  }
                }
                """);
            var transport = new MockTransport(response);
            var client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions { Transport = transport });
            var scope = new ResourceIdentifier($"/subscriptions/{SubscriptionId}");

            var result = isAsync
                ? await client.GetConsumptionReservationRecommendationDetailsAsync(scope, ConsumptionReservationRecommendationScope.ManagementGroup, "eastus", ConsumptionReservationRecommendationTerm.P1Y, ConsumptionReservationRecommendationLookBackPeriod.Last07Days, "Standard_DS1_v2", managementGroupId: "example-group")
                : client.GetConsumptionReservationRecommendationDetails(scope, ConsumptionReservationRecommendationScope.ManagementGroup, "eastus", ConsumptionReservationRecommendationTerm.P1Y, ConsumptionReservationRecommendationLookBackPeriod.Last07Days, "Standard_DS1_v2", managementGroupId: "example-group");

            StringAssert.Contains("managementGroupId=example-group", transport.SingleRequest.Uri.ToUri().Query);
            StringAssert.Contains("scope=ManagementGroup", transport.SingleRequest.Uri.ToUri().Query);
            Assert.AreEqual(ManagementGroupId, result.Value.ManagementGroupId.ToString());
            Assert.AreEqual("example-tenant", result.Value.TenantId);
            Assert.AreEqual(12.5f, result.Value.TotalRetailUsageInCUs);

            using var document = JsonDocument.Parse(ModelReaderWriter.Write(result.Value));
            Assert.AreEqual(ManagementGroupId, document.RootElement.GetProperty("properties").GetProperty("managementGroupId").GetString());
            Assert.AreEqual(12.5f, document.RootElement.GetProperty("properties").GetProperty("projectedUsage").GetProperty("totalRetailUsageInCUs").GetSingle());
        }

        [TestCase("legacy")]
        [TestCase("modern")]
        public void ManagementGroupRecommendationRoundTrips(string kind)
        {
            var data = BinaryData.FromString($$"""
                {
                  "kind": "{{kind}}",
                  "properties": {
                    "scope": "ManagementGroup",
                    "managementGroupId": "{{ManagementGroupId}}",
                    "tenantId": "example-tenant"
                  }
                }
                """);
            var recommendation = ModelReaderWriter.Read<ConsumptionReservationRecommendation>(data);

            if (kind == "modern")
            {
                Assert.IsInstanceOf<ConsumptionModernReservationRecommendation>(recommendation);
                Assert.IsInstanceOf<ModernManagementGroupScopeReservationRecommendationProperties>(((ConsumptionModernReservationRecommendation)recommendation).Properties);
            }
            else
            {
                Assert.IsInstanceOf<ConsumptionLegacyReservationRecommendation>(recommendation);
                Assert.IsInstanceOf<LegacyManagementGroupScopeReservationRecommendationProperties>(((ConsumptionLegacyReservationRecommendation)recommendation).Properties);
            }

            using var document = JsonDocument.Parse(ModelReaderWriter.Write(recommendation));
            Assert.AreEqual(ManagementGroupId, document.RootElement.GetProperty("properties").GetProperty("managementGroupId").GetString());
            Assert.AreEqual("example-tenant", document.RootElement.GetProperty("properties").GetProperty("tenantId").GetString());
        }

        [TestCase("{}")]
        [TestCase("""{"managementGroupId":null}""")]
        public void DetailsSupportsOptionalManagementGroupId(string properties)
        {
            var details = ModelReaderWriter.Read<ConsumptionReservationRecommendationDetails>(BinaryData.FromString($$"""{"properties":{{properties}}}"""));

            Assert.IsNull(details.ManagementGroupId);
            Assert.IsNull(details.TenantId);
            Assert.IsNull(details.TotalRetailUsageInCUs);
        }

        [Test]
        public void DetailsFactorySupportsGaNamedEtag()
        {
            var etag = new ETag("test");

            var details = ArmConsumptionModelFactory.ConsumptionReservationRecommendationDetails(etag: etag);

            Assert.AreEqual(etag, details.ETag);
            Assert.IsEmpty(details.Tags);
        }

        [Test]
        public void DetailsFactorySupportsGaPositionalEtagWithoutTags()
        {
            var etag = new ETag("test");

            var details = ArmConsumptionModelFactory.ConsumptionReservationRecommendationDetails(
                null, null, default, null, null, null, "USD", null, null, null, null, null, etag);

            Assert.AreEqual(etag, details.ETag);
            Assert.AreEqual("USD", details.Currency);
            Assert.IsEmpty(details.Tags);
        }

        [Test]
        public void DetailsFactoryIncludesManagementGroupFields()
        {
            var etag = new ETag("test");
            var details = ArmConsumptionModelFactory.ConsumptionReservationRecommendationDetails(
                etag: etag,
                tags: new Dictionary<string, string> { ["environment"] = "test" },
                managementGroupId: new ResourceIdentifier(ManagementGroupId),
                tenantId: "example-tenant",
                totalRetailUsageInCUs: 12.5f);

            Assert.AreEqual(etag, details.ETag);
            Assert.AreEqual("test", details.Tags["environment"]);
            Assert.AreEqual(ManagementGroupId, details.ManagementGroupId.ToString());
            Assert.AreEqual("example-tenant", details.TenantId);
            Assert.AreEqual(12.5f, details.TotalRetailUsageInCUs);

            using var document = JsonDocument.Parse(ModelReaderWriter.Write(details));
            Assert.AreEqual(ManagementGroupId, document.RootElement.GetProperty("properties").GetProperty("managementGroupId").GetString());
            Assert.AreEqual(12.5f, document.RootElement.GetProperty("properties").GetProperty("projectedUsage").GetProperty("totalRetailUsageInCUs").GetSingle());
        }

        private sealed class CancellationTokenPolicy : HttpPipelineSynchronousPolicy
        {
            public CancellationToken CancellationToken { get; private set; }

            public override void OnSendingRequest(HttpMessage message) => CancellationToken = message.CancellationToken;
        }
    }
}
