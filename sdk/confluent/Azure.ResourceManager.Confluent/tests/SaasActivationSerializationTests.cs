// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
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
    }
}
