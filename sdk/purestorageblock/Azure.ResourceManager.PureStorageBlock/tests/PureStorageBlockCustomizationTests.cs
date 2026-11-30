// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.PureStorageBlock.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.PureStorageBlock.Tests
{
    public class PureStorageBlockCustomizationTests
    {
        private const string SubscriptionId = "11111111-2222-3333-4444-555555555555";
        private const string ResourceGroupName = "rg-test";
        private const string StoragePoolName = "pool-test";
        private const string VolumeGroupName = "vg-test";

        [Test]
        public async Task GetSnapshotsAsync_MultiPageWithTotalCount_PaginatesAndDoesNotMutateInput()
        {
            List<string> capturedBodies = new List<string>();
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(capturedBodies,
                CreateSnapshotListResponse(new[] { "snap-0", "snap-1" }, totalCount: 5),
                CreateSnapshotListResponse(new[] { "snap-2", "snap-3" }, totalCount: 5),
                CreateSnapshotListResponse(new[] { "snap-4" }, totalCount: 5));

            PureStorageBlockVolumeGroupSnapshotListContent content = new PureStorageBlockVolumeGroupSnapshotListContent
            {
                Filter = "status eq 'ready'",
                OrderBy = "name asc",
                Top = 2
            };

            List<Page<VolumeGroupSnapshotResource>> pages = new List<Page<VolumeGroupSnapshotResource>>();
            await foreach (Page<VolumeGroupSnapshotResource> page in volumeGroup.GetSnapshotsAsync(content).AsPages())
            {
                pages.Add(page);
            }

            Assert.AreEqual(3, pages.Count);
            Assert.AreEqual("2", pages[0].ContinuationToken);
            Assert.AreEqual("4", pages[1].ContinuationToken);
            Assert.IsNull(pages[2].ContinuationToken);

            List<string> names = pages.SelectMany(p => p.Values).Select(s => s.Data.Name).ToList();
            CollectionAssert.AreEqual(new[] { "snap-0", "snap-1", "snap-2", "snap-3", "snap-4" }, names);

            Assert.AreEqual(3, capturedBodies.Count);
            AssertRequestBody(capturedBodies[0], expectedFilter: "status eq 'ready'", expectedOrderBy: "name asc", expectedTop: 2, expectedSkip: null);
            AssertRequestBody(capturedBodies[1], expectedFilter: "status eq 'ready'", expectedOrderBy: "name asc", expectedTop: 2, expectedSkip: 2);
            AssertRequestBody(capturedBodies[2], expectedFilter: "status eq 'ready'", expectedOrderBy: "name asc", expectedTop: 2, expectedSkip: 4);

            // Input content must not be mutated during pagination.
            Assert.AreEqual("status eq 'ready'", content.Filter);
            Assert.AreEqual("name asc", content.OrderBy);
            Assert.AreEqual(2, content.Top);
            Assert.IsNull(content.Skip);
        }

        [Test]
        public void GetSnapshots_MultiPageWithTotalCount_PaginatesAndDoesNotMutateInput()
        {
            List<string> capturedBodies = new List<string>();
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(capturedBodies,
                CreateSnapshotListResponse(new[] { "snap-0", "snap-1" }, totalCount: 5),
                CreateSnapshotListResponse(new[] { "snap-2", "snap-3" }, totalCount: 5),
                CreateSnapshotListResponse(new[] { "snap-4" }, totalCount: 5));

            PureStorageBlockVolumeGroupSnapshotListContent content = new PureStorageBlockVolumeGroupSnapshotListContent
            {
                Filter = "status eq 'ready'",
                OrderBy = "name asc",
                Top = 2
            };

            List<Page<VolumeGroupSnapshotResource>> pages = volumeGroup.GetSnapshots(content).AsPages().ToList();

            Assert.AreEqual(3, pages.Count);
            Assert.AreEqual("2", pages[0].ContinuationToken);
            Assert.AreEqual("4", pages[1].ContinuationToken);
            Assert.IsNull(pages[2].ContinuationToken);

            List<string> names = pages.SelectMany(p => p.Values).Select(s => s.Data.Name).ToList();
            CollectionAssert.AreEqual(new[] { "snap-0", "snap-1", "snap-2", "snap-3", "snap-4" }, names);

            Assert.AreEqual(3, capturedBodies.Count);
            AssertRequestBody(capturedBodies[0], expectedFilter: "status eq 'ready'", expectedOrderBy: "name asc", expectedTop: 2, expectedSkip: null);
            AssertRequestBody(capturedBodies[1], expectedFilter: "status eq 'ready'", expectedOrderBy: "name asc", expectedTop: 2, expectedSkip: 2);
            AssertRequestBody(capturedBodies[2], expectedFilter: "status eq 'ready'", expectedOrderBy: "name asc", expectedTop: 2, expectedSkip: 4);

            Assert.AreEqual("status eq 'ready'", content.Filter);
            Assert.AreEqual("name asc", content.OrderBy);
            Assert.AreEqual(2, content.Top);
            Assert.IsNull(content.Skip);
        }

        [Test]
        public async Task GetSnapshotsAsync_ResumeWithContinuationToken_UsesParsedOffsetAndPageSizeHint()
        {
            List<string> capturedBodies = new List<string>();
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(capturedBodies,
                CreateSnapshotListResponse(new[] { "snap-2", "snap-3" }, totalCount: 5),
                CreateSnapshotListResponse(new[] { "snap-4" }, totalCount: 5));

            PureStorageBlockVolumeGroupSnapshotListContent content = new PureStorageBlockVolumeGroupSnapshotListContent
            {
                Filter = "f",
                OrderBy = "created desc",
                Top = 10,
                Skip = 0
            };

            List<Page<VolumeGroupSnapshotResource>> pages = new List<Page<VolumeGroupSnapshotResource>>();
            await foreach (Page<VolumeGroupSnapshotResource> page in volumeGroup.GetSnapshotsAsync(content).AsPages(continuationToken: "2", pageSizeHint: 2))
            {
                pages.Add(page);
            }

            Assert.AreEqual(2, pages.Count);
            Assert.AreEqual("4", pages[0].ContinuationToken);
            Assert.IsNull(pages[1].ContinuationToken);
            CollectionAssert.AreEqual(new[] { "snap-2", "snap-3", "snap-4" }, pages.SelectMany(p => p.Values).Select(s => s.Data.Name).ToList());

            AssertRequestBody(capturedBodies[0], expectedFilter: "f", expectedOrderBy: "created desc", expectedTop: 2, expectedSkip: 2);
            AssertRequestBody(capturedBodies[1], expectedFilter: "f", expectedOrderBy: "created desc", expectedTop: 2, expectedSkip: 4);

            Assert.AreEqual(10, content.Top);
            Assert.AreEqual(0, content.Skip);
        }

        [Test]
        public void GetSnapshots_ResumeWithContinuationToken_UsesParsedOffsetAndPageSizeHint()
        {
            List<string> capturedBodies = new List<string>();
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(capturedBodies,
                CreateSnapshotListResponse(new[] { "snap-2", "snap-3" }, totalCount: 5),
                CreateSnapshotListResponse(new[] { "snap-4" }, totalCount: 5));

            PureStorageBlockVolumeGroupSnapshotListContent content = new PureStorageBlockVolumeGroupSnapshotListContent
            {
                Filter = "f",
                OrderBy = "created desc",
                Top = 10,
                Skip = 0
            };

            List<Page<VolumeGroupSnapshotResource>> pages = volumeGroup.GetSnapshots(content).AsPages(continuationToken: "2", pageSizeHint: 2).ToList();

            Assert.AreEqual(2, pages.Count);
            Assert.AreEqual("4", pages[0].ContinuationToken);
            Assert.IsNull(pages[1].ContinuationToken);
            CollectionAssert.AreEqual(new[] { "snap-2", "snap-3", "snap-4" }, pages.SelectMany(p => p.Values).Select(s => s.Data.Name).ToList());

            AssertRequestBody(capturedBodies[0], expectedFilter: "f", expectedOrderBy: "created desc", expectedTop: 2, expectedSkip: 2);
            AssertRequestBody(capturedBodies[1], expectedFilter: "f", expectedOrderBy: "created desc", expectedTop: 2, expectedSkip: 4);

            Assert.AreEqual(10, content.Top);
            Assert.AreEqual(0, content.Skip);
        }

        [Test]
        public async Task GetSnapshotsAsync_EmptyPageTerminatesEvenWithTotalCount()
        {
            List<string> capturedBodies = new List<string>();
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(capturedBodies,
                CreateSnapshotListResponse(Array.Empty<string>(), totalCount: 5));

            PureStorageBlockVolumeGroupSnapshotListContent content = new PureStorageBlockVolumeGroupSnapshotListContent { Top = 2 };

            List<Page<VolumeGroupSnapshotResource>> pages = new List<Page<VolumeGroupSnapshotResource>>();
            await foreach (Page<VolumeGroupSnapshotResource> page in volumeGroup.GetSnapshotsAsync(content).AsPages())
            {
                pages.Add(page);
            }

            Assert.AreEqual(1, pages.Count);
            Assert.AreEqual(0, pages[0].Values.Count);
            Assert.IsNull(pages[0].ContinuationToken);
            Assert.AreEqual(1, capturedBodies.Count);
        }

        [Test]
        public void GetSnapshots_EmptyPageTerminatesEvenWithTotalCount()
        {
            List<string> capturedBodies = new List<string>();
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(capturedBodies,
                CreateSnapshotListResponse(Array.Empty<string>(), totalCount: 5));

            PureStorageBlockVolumeGroupSnapshotListContent content = new PureStorageBlockVolumeGroupSnapshotListContent { Top = 2 };

            List<Page<VolumeGroupSnapshotResource>> pages = volumeGroup.GetSnapshots(content).AsPages().ToList();

            Assert.AreEqual(1, pages.Count);
            Assert.AreEqual(0, pages[0].Values.Count);
            Assert.IsNull(pages[0].ContinuationToken);
            Assert.AreEqual(1, capturedBodies.Count);
        }

        [TestCase("not-a-number")]
        [TestCase("-1")]
        [TestCase("")]
        public void GetSnapshots_InvalidContinuationToken_ThrowsArgumentException(string invalidToken)
        {
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(new List<string>());
            PureStorageBlockVolumeGroupSnapshotListContent content = new PureStorageBlockVolumeGroupSnapshotListContent();

            Assert.Throws<ArgumentException>(() =>
            {
                foreach (Page<VolumeGroupSnapshotResource> _ in volumeGroup.GetSnapshots(content).AsPages(invalidToken))
                {
                }
            });

            Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await foreach (Page<VolumeGroupSnapshotResource> _ in volumeGroup.GetSnapshotsAsync(content).AsPages(invalidToken))
                {
                }
            });
        }

        [Test]
        public void GetSnapshots_NullContent_ThrowsArgumentNullException()
        {
            VolumeGroupResource volumeGroup = CreateVolumeGroupResource(new List<string>());

            Assert.Throws<ArgumentNullException>(() => volumeGroup.GetSnapshots(null));
            Assert.Throws<ArgumentNullException>(() => volumeGroup.GetSnapshotsAsync(null));
        }

        [Test]
        public void PureStoragePoolPatch_StoragePoolUpdateProvisionedBandwidthMbPerSec_ForwardsToProperties()
        {
            PureStoragePoolPatch patch = new PureStoragePoolPatch();

            Assert.IsNull(patch.Properties);
            Assert.IsNull(patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);
            Assert.IsNull(patch.Properties);

            patch.StoragePoolUpdateProvisionedBandwidthMbPerSec = 512;
            Assert.IsNotNull(patch.Properties);
            Assert.AreEqual(512, patch.Properties.ProvisionedBandwidthMbPerSec);
            Assert.AreEqual(512, patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);

            patch.Properties.ProvisionedBandwidthMbPerSec = 1024;
            Assert.AreEqual(1024, patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);

            patch.StoragePoolUpdateProvisionedBandwidthMbPerSec = null;
            Assert.IsNull(patch.Properties.ProvisionedBandwidthMbPerSec);
            Assert.IsNull(patch.StoragePoolUpdateProvisionedBandwidthMbPerSec);
        }

        [Test]
        public void PureStorageVolumePatch_ProvisionedSize_ForwardsAndSerializes()
        {
            PureStorageVolumePatch patch = new PureStorageVolumePatch();
            Assert.IsNull(patch.ProvisionedSize);

            patch.ProvisionedSize = 4096;
            Assert.AreEqual(4096, patch.ProvisionedSize);

            BinaryData serialized = ModelReaderWriter.Write(patch, ModelReaderWriterOptions.Json, AzureResourceManagerPureStorageBlockContext.Default);
            using JsonDocument doc = JsonDocument.Parse(serialized);
            Assert.AreEqual(4096, doc.RootElement.GetProperty("properties").GetProperty("provisionedSize").GetInt64());
        }

        private static VolumeGroupResource CreateVolumeGroupResource(List<string> capturedBodies, params string[] responseBodies)
        {
            int callIndex = 0;
            MockTransport transport = new MockTransport(request =>
            {
                using MemoryStream stream = new MemoryStream();
                request.Content?.WriteTo(stream, default);
                capturedBodies.Add(Encoding.UTF8.GetString(stream.ToArray()));

                MockResponse response = new MockResponse(200);
                response.AddHeader("Content-Type", "application/json");
                response.SetContent(responseBodies[callIndex++]);
                return response;
            });

            ArmClient client = new ArmClient(new MockCredential(), SubscriptionId, new ArmClientOptions
            {
                Transport = transport
            });

            ResourceIdentifier volumeGroupId = VolumeGroupResource.CreateResourceIdentifier(
                SubscriptionId,
                ResourceGroupName,
                StoragePoolName,
                VolumeGroupName);
            return client.GetVolumeGroupResource(volumeGroupId);
        }

        private static string CreateSnapshotListResponse(string[] snapshotNames, int? totalCount)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{\"value\":[");
            for (int i = 0; i < snapshotNames.Length; i++)
            {
                if (i > 0)
                {
                    sb.Append(',');
                }
                string name = snapshotNames[i];
                string id = $"/subscriptions/{SubscriptionId}/resourceGroups/{ResourceGroupName}/providers/PureStorage.Block/storagePools/{StoragePoolName}/volumeGroups/{VolumeGroupName}/snapshots/{name}";
                sb.Append($"{{\"id\":\"{id}\",\"name\":\"{name}\",\"type\":\"PureStorage.Block/storagePools/volumeGroups/snapshots\"}}");
            }
            sb.Append($"],\"count\":{snapshotNames.Length}");
            if (totalCount.HasValue)
            {
                sb.Append($",\"totalCount\":{totalCount.Value}");
            }
            sb.Append('}');
            return sb.ToString();
        }

        private static void AssertRequestBody(string json, string expectedFilter, string expectedOrderBy, int? expectedTop, int? expectedSkip)
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;

            if (expectedFilter is null)
            {
                Assert.IsFalse(root.TryGetProperty("filter", out _));
            }
            else
            {
                Assert.AreEqual(expectedFilter, root.GetProperty("filter").GetString());
            }

            if (expectedOrderBy is null)
            {
                Assert.IsFalse(root.TryGetProperty("orderby", out _));
            }
            else
            {
                Assert.AreEqual(expectedOrderBy, root.GetProperty("orderby").GetString());
            }

            if (expectedTop.HasValue)
            {
                Assert.AreEqual(expectedTop.Value, root.GetProperty("top").GetInt32());
            }
            else
            {
                Assert.IsFalse(root.TryGetProperty("top", out _));
            }

            if (expectedSkip.HasValue)
            {
                Assert.AreEqual(expectedSkip.Value, root.GetProperty("skip").GetInt32());
            }
            else
            {
                Assert.IsFalse(root.TryGetProperty("skip", out _));
            }
        }
    }
}
