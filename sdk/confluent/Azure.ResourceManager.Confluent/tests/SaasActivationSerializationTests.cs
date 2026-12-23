// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Confluent.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Confluent.Tests
{
    public class SaasActivationSerializationTests
    {
        [TestCase("J")]
        [TestCase("W")]
        public void SaasGuidRoundTripsAsJsonString(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var saasGuid = Guid.Parse("a1234567-89ab-4cde-8f01-23456789abcd");
            var models = new[]
            {
                new ActivateSaaSParameterContent(saasGuid) { PublisherId = "confluent" },
                ArmConfluentModelFactory.ActivateSaaSParameterContent(saasGuid, "confluent")
            };

            foreach (ActivateSaaSParameterContent model in models)
            {
                BinaryData json = ModelReaderWriter.Write(model, options);
                using JsonDocument document = JsonDocument.Parse(json);
                Assert.AreEqual(JsonValueKind.String, document.RootElement.GetProperty("saasGuid").ValueKind);
                Assert.AreEqual(saasGuid, document.RootElement.GetProperty("saasGuid").GetGuid());
                Assert.AreEqual("confluent", document.RootElement.GetProperty("publisherId").GetString());

                ActivateSaaSParameterContent roundTrip = ModelReaderWriter.Read<ActivateSaaSParameterContent>(
                    json, options, AzureResourceManagerConfluentContext.Default);
                Assert.AreEqual(saasGuid, roundTrip.SaasGuid);
                Assert.AreEqual("confluent", roundTrip.PublisherId);
            }
        }

        [Test]
        public void InvalidSaasGuidIsRejected()
        {
            Assert.Throws<FormatException>(() => ModelReaderWriter.Read<ActivateSaaSParameterContent>(
                BinaryData.FromString("""{"saasGuid":"not-a-guid"}""")));
        }

        [TestCase("J")]
        [TestCase("W")]
        public void OfferDetailSaasResourceIdRoundTripsAsJsonString(string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var saasResourceId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/myResourceGroup/providers/Microsoft.SaaS/resources/mySaaSResource");
            var models = new[]
            {
                new ConfluentOfferDetail("confluentinc", "confluent-cloud-azure-prod", "confluent-cloud-azure-payg-prod", "Pay as you Go", "P1M")
                {
                    SaasResourceId = saasResourceId
                },
                ArmConfluentModelFactory.ConfluentOfferDetail(
                    publisherId: "confluentinc",
                    id: "confluent-cloud-azure-prod",
                    planId: "confluent-cloud-azure-payg-prod",
                    planName: "Pay as you Go",
                    termUnit: "P1M",
                    termId: null,
                    privateOfferId: null,
                    saasResourceId: saasResourceId)
            };

            foreach (ConfluentOfferDetail model in models)
            {
                BinaryData json = ModelReaderWriter.Write(model, options);
                using JsonDocument document = JsonDocument.Parse(json);
                Assert.AreEqual(JsonValueKind.String, document.RootElement.GetProperty("saasResourceId").ValueKind);
                Assert.AreEqual(saasResourceId.ToString(), document.RootElement.GetProperty("saasResourceId").GetString());

                ConfluentOfferDetail roundTrip = ModelReaderWriter.Read<ConfluentOfferDetail>(
                    json, options, AzureResourceManagerConfluentContext.Default);
                Assert.AreEqual(saasResourceId, roundTrip.SaasResourceId);
            }
        }

        [Test]
        public void OfferDetailNullSaasResourceIdDeserializesAsNull()
        {
            ConfluentOfferDetail offerDetail = ModelReaderWriter.Read<ConfluentOfferDetail>(
                BinaryData.FromString("""{"publisherId":"confluentinc","id":"offer","planId":"plan","planName":"Plan","termUnit":"P1M","saasResourceId":null}"""),
                ModelReaderWriterOptions.Json,
                AzureResourceManagerConfluentContext.Default);
            Assert.IsNull(offerDetail.SaasResourceId);
        }
    }
}
