// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Maps.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Maps.Tests
{
    public class MapsAccountCompatTests
    {
        [Test]
        public void MapsAccountPropertiesCompatOverloadInitializesCollectionsAndForwardsCors()
        {
            Guid uniqueId = Guid.NewGuid();
            MapsCorsRule corsRule = new MapsCorsRule(new[] { "https://example.com" });

            MapsAccountProperties properties = ArmMapsModelFactory.MapsAccountProperties(
                uniqueId,
                true,
                "Succeeded",
                null,
                new[] { corsRule },
                null);

            Assert.AreEqual(uniqueId, properties.UniqueId);
            Assert.AreEqual(true, properties.DisableLocalAuth);
            Assert.AreEqual("Succeeded", properties.ProvisioningState);
            Assert.IsNotNull(properties.LinkedResources);
            Assert.IsEmpty(properties.LinkedResources);
            Assert.IsNotNull(properties.Locations);
            Assert.IsEmpty(properties.Locations);
            Assert.IsNotNull(properties.PrivateEndpointConnections);
            Assert.IsEmpty(properties.PrivateEndpointConnections);
            Assert.AreEqual(1, properties.CorsRules.Count);
            Assert.AreEqual(1, properties.CorsRulesValue.Count);
            Assert.AreEqual("https://example.com", properties.CorsRules[0].AllowedOrigins[0]);

            BinaryData serialized = ModelReaderWriter.Write(properties, ModelReaderWriterOptions.Json, AzureResourceManagerMapsContext.Default);
            using JsonDocument doc = JsonDocument.Parse(serialized);
            Assert.IsFalse(doc.RootElement.TryGetProperty("locations", out _));
            Assert.IsFalse(doc.RootElement.TryGetProperty("privateEndpointConnections", out _));
            Assert.IsTrue(doc.RootElement.TryGetProperty("cors", out _));
        }

        [Test]
        public void MapsAccountPatchCompatOverloadPreservesProvisioningStateCorsAndCollections()
        {
            MapsCorsRule corsRule = new MapsCorsRule(new[] { "https://contoso.com" });

            MapsAccountPatch patch = ArmMapsModelFactory.MapsAccountPatch(
                null,
                MapsAccountKind.Gen2,
                null,
                null,
                null,
                null,
                "Succeeded",
                null,
                new[] { corsRule },
                null);

            Assert.IsNotNull(patch.Tags);
            Assert.AreEqual(MapsAccountKind.Gen2, patch.Kind);
            Assert.AreEqual("Succeeded", patch.ProvisioningState);
            Assert.IsNotNull(patch.Locations);
            Assert.IsEmpty(patch.Locations);
            Assert.IsNotNull(patch.PrivateEndpointConnections);
            Assert.IsEmpty(patch.PrivateEndpointConnections);
            Assert.AreEqual(1, patch.CorsRules.Count);
            Assert.AreEqual(1, patch.CorsRulesValue.Count);

            MapsAccountPatch onlyCorsPatch = ArmMapsModelFactory.MapsAccountPatch(
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                new[] { corsRule },
                null);
            Assert.AreEqual(1, onlyCorsPatch.CorsRules.Count);
            Assert.AreEqual("https://contoso.com", onlyCorsPatch.CorsRules[0].AllowedOrigins[0]);
        }

        [Test]
        public async Task MapsAccountResourceUpdateCompatForwardsToLro()
        {
            StubMapsAccountResource resource = new StubMapsAccountResource();
            MapsAccountPatch patch = new MapsAccountPatch();

            Response<MapsAccountResource> syncResponse = resource.Update(patch);
            Assert.AreSame(resource, syncResponse.Value);
            Assert.AreEqual(WaitUntil.Completed, resource.LastWaitUntil);
            Assert.AreSame(patch, resource.LastPatch);

            resource.LastWaitUntil = null;
            resource.LastPatch = null;

            Response<MapsAccountResource> asyncResponse = await resource.UpdateAsync(patch);
            Assert.AreSame(resource, asyncResponse.Value);
            Assert.AreEqual(WaitUntil.Completed, resource.LastWaitUntil);
            Assert.AreSame(patch, resource.LastPatch);
        }

        [Test]
        public void RetiredMapsCreatorSurfacePreservesModelFactoryAndThrowsOnOperations()
        {
            ResourceIdentifier id = MapsCreatorResource.CreateResourceIdentifier("00000000-0000-0000-0000-000000000000", "rg", "acct", "creator1");
            Assert.AreEqual("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Maps/accounts/acct/creators/creator1", id.ToString());
            Assert.AreEqual(new ResourceType("Microsoft.Maps/accounts/creators"), MapsCreatorResource.ResourceType);

            MapsCreatorProperties props = ArmMapsModelFactory.MapsCreatorProperties(provisioningState: "Succeeded", storageUnits: 5);
            Assert.AreEqual("Succeeded", props.ProvisioningState);
            Assert.AreEqual(5, props.StorageUnits);

            MapsCreatorPatch patch = ArmMapsModelFactory.MapsCreatorPatch(provisioningState: "Succeeded", storageUnits: 10);
            Assert.IsNotNull(patch.Tags);
            Assert.AreEqual("Succeeded", patch.ProvisioningState);
            Assert.AreEqual(10, patch.StorageUnits);

            MapsCreatorData data = ArmMapsModelFactory.MapsCreatorData(id: id, name: "creator1", location: AzureLocation.EastUS, properties: props);
            Assert.AreEqual(id, data.Id);
            Assert.AreEqual("creator1", data.Name);
            Assert.AreEqual(AzureLocation.EastUS, data.Location);
            Assert.AreSame(props, data.Properties);

            StubMapsAccountResource account = new StubMapsAccountResource();
            Assert.Throws<NotSupportedException>(() => account.GetMapsCreators());
            Assert.Throws<NotSupportedException>(() => account.GetMapsCreator("creator1"));
            Assert.Throws<NotSupportedException>(() => account.GetMapsCreatorAsync("creator1"));

            StubMapsCreatorResource creator = new StubMapsCreatorResource();
            Assert.IsFalse(creator.HasData);
            Assert.Throws<NotSupportedException>(() => _ = creator.Data);
            Assert.Throws<NotSupportedException>(() => creator.Get());
            Assert.Throws<NotSupportedException>(() => creator.Delete(WaitUntil.Completed));

            StubMapsCreatorCollection collection = new StubMapsCreatorCollection();
            Assert.Throws<NotSupportedException>(() => collection.GetAll());
            Assert.Throws<NotSupportedException>(() => collection.Get("creator1"));
        }

        private sealed class StubMapsAccountResource : MapsAccountResource
        {
            public WaitUntil? LastWaitUntil { get; set; }
            public MapsAccountPatch LastPatch { get; set; }

            public override ArmOperation<MapsAccountResource> Update(WaitUntil waitUntil, MapsAccountPatch patch, CancellationToken cancellationToken = default)
            {
                LastWaitUntil = waitUntil;
                LastPatch = patch;
                return new StubArmOperation(this);
            }

            public override Task<ArmOperation<MapsAccountResource>> UpdateAsync(WaitUntil waitUntil, MapsAccountPatch patch, CancellationToken cancellationToken = default)
            {
                LastWaitUntil = waitUntil;
                LastPatch = patch;
                return Task.FromResult<ArmOperation<MapsAccountResource>>(new StubArmOperation(this));
            }
        }

        private sealed class StubArmOperation : ArmOperation<MapsAccountResource>
        {
            private readonly MapsAccountResource _value;
            private readonly Response _response = new MockResponse(200);

            public StubArmOperation(MapsAccountResource value)
            {
                _value = value;
            }

            public override string Id => "stub";
            public override MapsAccountResource Value => _value;
            public override bool HasCompleted => true;
            public override bool HasValue => true;
            public override Response GetRawResponse() => _response;
            public override Response UpdateStatus(CancellationToken cancellationToken = default) => _response;
            public override ValueTask<Response> UpdateStatusAsync(CancellationToken cancellationToken = default) => new ValueTask<Response>(_response);
            public override Response<MapsAccountResource> WaitForCompletion(CancellationToken cancellationToken = default) => Response.FromValue(_value, _response);
            public override ValueTask<Response<MapsAccountResource>> WaitForCompletionAsync(CancellationToken cancellationToken = default) => new ValueTask<Response<MapsAccountResource>>(Response.FromValue(_value, _response));
        }

        private sealed class StubMapsCreatorResource : MapsCreatorResource
        {
        }

        private sealed class StubMapsCreatorCollection : MapsCreatorCollection
        {
        }
    }
}
