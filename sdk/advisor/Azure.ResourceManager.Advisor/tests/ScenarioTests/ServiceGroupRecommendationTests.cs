// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Advisor.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Advisor.Tests
{
    public class ServiceGroupRecommendationTests
    {
        private const string ServiceGroupName = "serviceGroupXYZ";
        private static readonly ResourceIdentifier ServiceGroupScope = new ResourceIdentifier($"/providers/Microsoft.Management/serviceGroups/{ServiceGroupName}");

        private const string ListResponseJson = """
            {
              "value": [
                {
                  "id": "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ/providers/Microsoft.Advisor/recommendations/rec-sg",
                  "name": "rec-sg",
                  "type": "Microsoft.Advisor/recommendations",
                  "properties": {
                    "category": "HighAvailability",
                    "serviceGroupId": "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ"
                  }
                },
                {
                  "id": "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/resourceGroup1/providers/Microsoft.Compute/virtualMachines/virtualMachine1/providers/Microsoft.Advisor/recommendations/rec-vm",
                  "name": "rec-vm",
                  "type": "Microsoft.Advisor/recommendations",
                  "properties": {
                    "category": "HighAvailability",
                    "serviceGroupId": "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ"
                  }
                },
                {
                  "id": "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/resourceGroup1/providers/Microsoft.Compute/virtualMachines/virtualMachine2/providers/Microsoft.Advisor/recommendations/rec-noname",
                  "type": "Microsoft.Advisor/recommendations",
                  "properties": {
                    "category": "Cost"
                  }
                }
              ]
            }
            """;

        private const string SingleRecommendationResponseJson = """
            {
              "id": "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ/providers/Microsoft.Advisor/recommendations/rec-vm",
              "name": "rec-vm",
              "type": "Microsoft.Advisor/recommendations",
              "properties": {
                "category": "HighAvailability",
                "recommendationStatus": "Postponed",
                "serviceGroupId": "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ"
              }
            }
            """;

        [Test]
        public async Task GetAllAsyncWrapsResourceScopedItemsWithServiceGroupId()
        {
            var requestedUris = new List<(RequestMethod Method, string PathAndQuery)>();
            var client = CreateMockArmClient(requestedUris);

            var collection = client.GetAdvisorServiceGroupRecommendations(ServiceGroupScope);
            var items = new List<AdvisorServiceGroupRecommendationResource>();
            await foreach (AdvisorServiceGroupRecommendationResource item in collection.GetAllAsync())
            {
                items.Add(item);
            }

            Assert.AreEqual(3, items.Count);
            Assert.AreEqual(
                AdvisorServiceGroupRecommendationResource.CreateResourceIdentifier(ServiceGroupName, "rec-sg"),
                items[0].Id);
            Assert.AreEqual(
                AdvisorServiceGroupRecommendationResource.CreateResourceIdentifier(ServiceGroupName, "rec-vm"),
                items[1].Id);
            Assert.AreEqual(
                new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/resourceGroup1/providers/Microsoft.Compute/virtualMachines/virtualMachine1/providers/Microsoft.Advisor/recommendations/rec-vm"),
                items[1].Data.Id);
            Assert.AreEqual(
                AdvisorServiceGroupRecommendationResource.CreateResourceIdentifier(ServiceGroupName, "rec-noname"),
                items[2].Id);

            await items[1].GetAsync();
            await items[1].UpdateAsync(new AdvisorRecommendationPatch
            {
                RecommendationStatus = RecommendationStatus.Postponed
            });

            Assert.AreEqual(3, requestedUris.Count);
            Assert.AreEqual(RequestMethod.Get, requestedUris[1].Method);
            Assert.AreEqual(
                "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ/providers/Microsoft.Advisor/recommendations/rec-vm?api-version=2026-08-01-preview",
                requestedUris[1].PathAndQuery);
            Assert.AreEqual(RequestMethod.Patch, requestedUris[2].Method);
            Assert.AreEqual(
                "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ/providers/Microsoft.Advisor/recommendations/rec-vm?api-version=2026-08-01-preview",
                requestedUris[2].PathAndQuery);
        }

        [Test]
        public void GetAllWrapsResourceScopedItemsWithServiceGroupId()
        {
            var requestedUris = new List<(RequestMethod Method, string PathAndQuery)>();
            var client = CreateMockArmClient(requestedUris);

            var collection = client.GetAdvisorServiceGroupRecommendations(ServiceGroupScope);
            var items = new List<AdvisorServiceGroupRecommendationResource>(collection.GetAll());

            Assert.AreEqual(3, items.Count);
            Assert.AreEqual(
                AdvisorServiceGroupRecommendationResource.CreateResourceIdentifier(ServiceGroupName, "rec-sg"),
                items[0].Id);
            Assert.AreEqual(
                AdvisorServiceGroupRecommendationResource.CreateResourceIdentifier(ServiceGroupName, "rec-vm"),
                items[1].Id);
            Assert.AreEqual(
                new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/resourceGroup1/providers/Microsoft.Compute/virtualMachines/virtualMachine1/providers/Microsoft.Advisor/recommendations/rec-vm"),
                items[1].Data.Id);
            Assert.AreEqual(
                AdvisorServiceGroupRecommendationResource.CreateResourceIdentifier(ServiceGroupName, "rec-noname"),
                items[2].Id);

            items[1].Get();
            items[1].Update(new AdvisorRecommendationPatch
            {
                RecommendationStatus = RecommendationStatus.Postponed
            });

            Assert.AreEqual(3, requestedUris.Count);
            Assert.AreEqual(RequestMethod.Get, requestedUris[1].Method);
            Assert.AreEqual(
                "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ/providers/Microsoft.Advisor/recommendations/rec-vm?api-version=2026-08-01-preview",
                requestedUris[1].PathAndQuery);
            Assert.AreEqual(RequestMethod.Patch, requestedUris[2].Method);
            Assert.AreEqual(
                "/providers/Microsoft.Management/serviceGroups/serviceGroupXYZ/providers/Microsoft.Advisor/recommendations/rec-vm?api-version=2026-08-01-preview",
                requestedUris[2].PathAndQuery);
        }

        private static ArmClient CreateMockArmClient(List<(RequestMethod Method, string PathAndQuery)> requestedUris)
        {
            var transport = new MockTransport(request =>
            {
                string pathAndQuery = request.Uri.ToUri().PathAndQuery;
                requestedUris.Add((request.Method, pathAndQuery));

                var response = new MockResponse(200);
                response.AddHeader("Content-Type", "application/json");
                response.SetContent(request.Uri.Path.EndsWith("/recommendations")
                    ? ListResponseJson
                    : SingleRecommendationResponseJson);
                return response;
            });

            return new ArmClient(new MockCredential(), default, new ArmClientOptions { Transport = transport });
        }
    }
}
