// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.ResourceHealth.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ResourceHealth.Tests
{
    public class ResourceHealthModelFactoryTests
    {
        [Test]
        public void LegacyFactoryPreservesImpactStartOn()
        {
            DateTimeOffset impactStartOn = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);

            ResourceHealthEventData data = CreateLegacyEvent(impactStartOn, null);

            Assert.That(data.ImpactStartOn, Is.EqualTo(impactStartOn));
        }

        [Test]
        public void LegacyFactoryDoesNotCreateAdvisorRecommendationsFromDescription()
        {
            ResourceHealthEventData data = CreateLegacyEvent(null, "Event communication");

            Assert.That(data.Description, Is.EqualTo("Event communication"));
            Assert.That(data.AdvisorRecommendations, Is.Null);
        }

        [Test]
        public void LegacyFactoryRoundTripsDescriptionAndImpactStartOn()
        {
            DateTimeOffset impactStartOn = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);
            ResourceHealthEventData data = CreateLegacyEvent(impactStartOn, "Event communication");

            BinaryData json = ModelReaderWriter.Write(data, ModelReaderWriterOptions.Json, AzureResourceManagerResourceHealthContext.Default);
            using JsonDocument document = JsonDocument.Parse(json);
            Assert.That(document.RootElement.GetProperty("properties").TryGetProperty("advisorRecommendations", out _), Is.False);
            ResourceHealthEventData roundTrip = ModelReaderWriter.Read<ResourceHealthEventData>(json, ModelReaderWriterOptions.Json, AzureResourceManagerResourceHealthContext.Default);

            Assert.That(roundTrip.Description, Is.EqualTo("Event communication"));
            Assert.That(roundTrip.ImpactStartOn, Is.EqualTo(impactStartOn));
            Assert.That(roundTrip.AdvisorRecommendations, Is.Null);
        }

        [Test]
        public void FactorySupportsGaPositionalPrefixes()
        {
            ResourceHealthEventSourceValue source = new ResourceHealthEventSourceValue("ResourceHealth");

            ResourceHealthEventData data = ArmResourceHealthModelFactory.ResourceHealthEventData(
                null, null, default, null, null, null, source);

            Assert.That(data.EventSource, Is.EqualTo(source));
        }

        [Test]
        public void FactorySupportsParameterlessAndNamedCalls()
        {
            Assert.That(ArmResourceHealthModelFactory.ResourceHealthEventData(), Is.Not.Null);
            DateTimeOffset impactStartOn = new DateTimeOffset(2026, 7, 1, 12, 0, 0, TimeSpan.Zero);

            ResourceHealthEventData data = ArmResourceHealthModelFactory.ResourceHealthEventData(
                description: "Event communication", impactStartOn: impactStartOn);

            Assert.That(data.Description, Is.EqualTo("Event communication"));
            Assert.That(data.ImpactStartOn, Is.EqualTo(impactStartOn));
            Assert.That(data.AdvisorRecommendations, Is.Null);
        }

        [Test]
        public void FactoryRoundTripsAdvisorOperation()
        {
            Uri uri = new Uri("https://management.azure.com/subscriptions/opaque/providers/Microsoft.Advisor/recommendations?api-version=2026-07-01&$filter=eventId%20eq%20%27opaque%27");
            ResourceHealthEventOperationLink operation = ArmResourceHealthModelFactory.ResourceHealthEventOperationLink(
                "GET", uri, "List recommendations");
            ResourceHealthEventData data = ArmResourceHealthModelFactory.ResourceHealthEventData(
                description: "Event communication", advisorRecommendations: operation);

            BinaryData json = ModelReaderWriter.Write(data, ModelReaderWriterOptions.Json, AzureResourceManagerResourceHealthContext.Default);
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement link = document.RootElement.GetProperty("properties").GetProperty("advisorRecommendations");
            Assert.That(link.GetProperty("httpMethod").GetString(), Is.EqualTo("GET"));
            Assert.That(link.GetProperty("url").GetString(), Is.EqualTo(uri.AbsoluteUri));
            Assert.That(link.GetProperty("description").GetString(), Is.EqualTo("List recommendations"));
            ResourceHealthEventData roundTrip = ModelReaderWriter.Read<ResourceHealthEventData>(json, ModelReaderWriterOptions.Json, AzureResourceManagerResourceHealthContext.Default);

            Assert.That(roundTrip.Description, Is.EqualTo("Event communication"));
            Assert.That(roundTrip.AdvisorRecommendations.HttpMethod, Is.EqualTo("GET"));
            Assert.That(roundTrip.AdvisorRecommendations.Uri, Is.EqualTo(uri));
            Assert.That(roundTrip.AdvisorRecommendations.Description, Is.EqualTo("List recommendations"));
        }

        private static ResourceHealthEventData CreateLegacyEvent(DateTimeOffset? impactStartOn, string description)
        {
            return ArmResourceHealthModelFactory.ResourceHealthEventData(
                null, null, default, null, null, null,
                default(ResourceHealthEventSourceValue?), null, null, null, null, null, null, null, null, null, null, null,
                impactStartOn, null, null, null, null, null, null, description,
                null, null, null, null, null, null, null, null, null, null, null, null, null);
        }
    }
}
