// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Network.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Network.Tests
{
    [Category("Compatibility")]
    public class NetworkSecurityPerimeterCompatibilityTests
    {
        private const string PerimeterId = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg/providers/Microsoft.Network/networkSecurityPerimeters/primary";

        [TestCase(PerimeterId)]
        [TestCase(null)]
        public void FactoryAcceptsTypedRemotePerimeterIdAndPreservesModelValues(string value)
        {
            var factory = typeof(ArmNetworkModelFactory).GetMethods()
                .Single(method => method.Name == nameof(ArmNetworkModelFactory.NetworkSecurityPerimeterData) && method.GetParameters().Length == 10);
            Assert.That(factory.GetParameters()[9].ParameterType, Is.EqualTo(typeof(ResourceIdentifier)));
            ResourceIdentifier remoteId = value is null ? null : new ResourceIdentifier(value);
            var perimeterGuid = Guid.NewGuid();
            var createMode = value is null ? NetworkSecurityPerimeterCreateMode.Default : NetworkSecurityPerimeterCreateMode.GeoLinkedPerimeter;
            var model = ArmNetworkModelFactory.NetworkSecurityPerimeterData(
                id: new ResourceIdentifier(PerimeterId), name: "primary",
                resourceType: new ResourceType("Microsoft.Network/networkSecurityPerimeters"),
                tags: new Dictionary<string, string> { ["owner"] = "network" }, location: AzureLocation.WestUS,
                provisioningState: NetworkSecurityPerimeterProvisioningState.Succeeded, perimeterGuid: perimeterGuid,
                createMode: createMode, remotePerimeterId: remoteId);
            Assert.That(model.Name, Is.EqualTo("primary"));
            Assert.That(model.Tags["owner"], Is.EqualTo("network"));
            Assert.That(model.Location, Is.EqualTo(AzureLocation.WestUS));
            Assert.That(model.ProvisioningState, Is.EqualTo(NetworkSecurityPerimeterProvisioningState.Succeeded));
            Assert.That(model.PerimeterGuid, Is.EqualTo(perimeterGuid));
            Assert.That(model.CreateMode, Is.EqualTo(createMode));
            Assert.That(model.RemotePerimeterId, Is.EqualTo(remoteId));
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json));
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.That(properties.GetProperty("createMode").GetString(), Is.EqualTo(createMode.ToString()));
            Assert.That(properties.TryGetProperty("remotePerimeterId", out JsonElement id), Is.EqualTo(value is not null));
            if (value is not null)
                Assert.That(id.GetString(), Is.EqualTo(value));
        }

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
