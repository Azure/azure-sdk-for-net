// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Net;
using System.Text.Json;
using NUnit.Framework;

namespace Azure.Compute.Batch.Tests.UnitTests
{
    public class BatchStringPropertyTests
    {
        [Test]
        public void RegistryServerRoundTripsAsString(
            [Values("docker.io", "myregistry.azurecr.io", "myregistry.azurecr.io:5000", "https://myregistry.azurecr.io/path", "")] string server,
            [Values("J", "W")] string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var registry = new ContainerRegistryReference { RegistryServer = server };

            BinaryData data = ModelReaderWriter.Write(registry, options);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.AreEqual(server, document.RootElement.GetProperty("registryServer").GetString());
            ContainerRegistryReference restored = ModelReaderWriter.Read<ContainerRegistryReference>(data, options);
            Assert.AreEqual(server, restored.RegistryServer);
            Assert.AreEqual(server, ComputeBatchModelFactory.ContainerRegistryReference(registryServer: server).RegistryServer);
        }

        [Test]
        public void RegistryServerCanBeOmitted()
        {
            BinaryData data = ModelReaderWriter.Write(new ContainerRegistryReference());
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.IsFalse(document.RootElement.TryGetProperty("registryServer", out _));
            Assert.IsNull(ModelReaderWriter.Read<ContainerRegistryReference>(data).RegistryServerUri);
        }

        [Test]
        public void InboundAddressRoundTripsAsIPAddress(
            [Values("192.0.2.1", "2001:0db8:0:0:0:0:0:1")] string address,
            [Values("J", "W")] string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var endpoint = ComputeBatchModelFactory.InboundEndpoint(
                name: "endpoint",
                protocol: new InboundEndpointProtocol("tcp"),
                publicIpAddress: IPAddress.Parse(address),
                publicFqdn: "node.example",
                frontendPort: 443,
                backendPort: 443);

            BinaryData data = ModelReaderWriter.Write(endpoint, options);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.AreEqual(IPAddress.Parse(address), IPAddress.Parse(document.RootElement.GetProperty("publicIPAddress").GetString()));
            InboundEndpoint restored = ModelReaderWriter.Read<InboundEndpoint>(data, options);
            Assert.AreEqual(IPAddress.Parse(address), restored.PublicIpAddress);
        }

        [Test]
        public void NullableEnumConversionsPreserveNull()
        {
            string value = null;
            VirtualMachineSkuAllocationStrategy? strategy = value;
            ZonePlacementPolicyType? placement = value;

            Assert.IsNull(strategy);
            Assert.IsNull(placement);

            strategy = "prioritized";
            placement = "Auto";
            Assert.AreEqual("prioritized", strategy.Value.ToString());
            Assert.AreEqual("Auto", placement.Value.ToString());
        }

        [Test]
        public void PublicPropertiesPreserveCompatibleTypes()
        {
            Assert.AreEqual(typeof(Uri), typeof(ContainerRegistryReference).GetProperty(nameof(ContainerRegistryReference.RegistryServerUri)).PropertyType);
            Assert.AreEqual(typeof(string), typeof(ContainerRegistryReference).GetProperty(nameof(ContainerRegistryReference.RegistryServer)).PropertyType);
            Assert.AreEqual(typeof(IPAddress), typeof(InboundEndpoint).GetProperty(nameof(InboundEndpoint.PublicIpAddress)).PropertyType);
            Assert.AreEqual(typeof(IPAddress), typeof(BatchNode).GetProperty(nameof(BatchNode.PublicIPAddress)).PropertyType);
            Assert.AreEqual(typeof(IPAddress), typeof(BatchNode).GetProperty(nameof(BatchNode.PublicIPv6Address)).PropertyType);
        }

        [TestCase("myregistry.azurecr.io")]
        [TestCase("https://myregistry.azurecr.io/path")]
        public void LegacyRegistryUriPreservesOriginalString(string server)
        {
            var uri = new Uri(server, UriKind.RelativeOrAbsolute);
            var registry = new ContainerRegistryReference { RegistryServerUri = uri };
            Assert.AreEqual(server, registry.RegistryServer);
            Assert.AreEqual(server, registry.RegistryServerUri.OriginalString);
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(registry));
            Assert.AreEqual(server, document.RootElement.GetProperty("registryServer").GetString());
            Assert.AreEqual(server, ComputeBatchModelFactory.ContainerRegistryReference(null, null, uri, null).RegistryServer);
            Assert.AreEqual(server, ComputeBatchModelFactory.ContainerRegistryReference(registryServerUri: uri).RegistryServer);
            Assert.IsNull(ComputeBatchModelFactory.ContainerRegistryReference(null, null, null, null).RegistryServer);
            registry.RegistryServerUri = null;
            Assert.IsNull(registry.RegistryServer);
            Assert.IsNull(registry.RegistryServerUri);
        }
    }
}
