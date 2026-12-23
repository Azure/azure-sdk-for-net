// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using NUnit.Framework;

namespace Azure.ResourceManager.Network.Tests
{
    [Category("Compatibility")]
    public class NetworkSecurityPerimeterCompatibilityTests
    {
        private const string PerimeterId = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg/providers/Microsoft.Network/networkSecurityPerimeters/primary";

        [TestCase(PerimeterId)]
        [TestCase("")]
        [TestCase(null)]
        public void RemotePerimeterIdPreservesWireValues(string value)
        {
            string payload = value is null ? "{\"properties\":{}}" : "{\"properties\":{\"remotePerimeterId\":\"" + value + "\"}}";
            var model = ModelReaderWriter.Read<NetworkSecurityPerimeterData>(BinaryData.FromString(payload), ModelReaderWriterOptions.Json);
            Assert.That(model.RemotePerimeterId?.ToString(), Is.EqualTo(string.IsNullOrEmpty(value) ? null : value));
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json));
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.That(properties.TryGetProperty("remotePerimeterId", out JsonElement id), Is.EqualTo(value is not null));
            if (value is not null)
                Assert.That(id.GetString(), Is.EqualTo(value));
        }

        [Test]
        public void RemotePerimeterIdSetterUsesTypedResourceNavigation()
        {
            var model = new NetworkSecurityPerimeterData(AzureLocation.WestUS)
            {
                RemotePerimeterId = new ResourceIdentifier(PerimeterId)
            };
            Assert.That(model.RemotePerimeterId.Name, Is.EqualTo("primary"));
            using (JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json)))
                Assert.That(document.RootElement.GetProperty("properties").GetProperty("remotePerimeterId").GetString(), Is.EqualTo(PerimeterId));
            model.RemotePerimeterId = null;
            Assert.That(model.RemotePerimeterId, Is.Null);
            using JsonDocument cleared = JsonDocument.Parse(ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json));
            Assert.That(cleared.RootElement.GetProperty("properties").TryGetProperty("remotePerimeterId", out _), Is.False);
        }
    }
}
