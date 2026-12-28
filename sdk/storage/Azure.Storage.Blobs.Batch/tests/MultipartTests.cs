// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.Storage.Blobs.Batch;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using NUnit.Framework;

namespace Azure.Storage.Blobs.Test
{
    public class MultipartTests
    {
        [TestCase("tag\r\nx-ms-delete-snapshots: include")]
        [TestCase("tag\nx-ms-delete-snapshots: include")]
        public void CreateAsync_RejectsHeaderValuesContainingNewLines(string ifTags)
        {
            var request = new TestMockRequest();
            using HttpMessage message = new HttpMessage(request, new ResponseClassifier());
            request.Method = RequestMethod.Delete;
            request.Uri.Reset(new Uri("https://account.blob.core.windows.net/container/blob"));

            request.SetRawHeader("x-ms-if-tags", ifTags);

            ArgumentException exception = Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await Multipart.CreateAsync(new[] { message }, "batch", async: true, CancellationToken.None);
            });

            StringAssert.Contains("x-ms-if-tags", exception.Message);
        }

        [TestCase("x-ms-if-tags\r\nx-ms-delete-snapshots")]
        [TestCase("x-ms-if-tags\nx-ms-delete-snapshots")]
        public void CreateAsync_RejectsHeaderNamesContainingNewLines(string headerName)
        {
            var request = new TestMockRequest();
            using HttpMessage message = new HttpMessage(request, new ResponseClassifier());
            request.Method = RequestMethod.Delete;
            request.Uri.Reset(new Uri("https://account.blob.core.windows.net/container/blob"));

            request.SetRawHeader(headerName, "value");

            Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await Multipart.CreateAsync(new[] { message }, "batch", async: true, CancellationToken.None);
            });
        }

        [TestCase("/container/blob HTTP/1.1\r\nx-ms-delete-snapshots: include\r\nx-poc: absorber")]
        [TestCase("/container/blob\rx")]
        [TestCase("/container/blob\nx")]
        [TestCase("/container/blob x")]
        [TestCase("/container/blob\tx")]
        public void CreateAsync_RejectsRequestTargetsContainingControlCharacters(string path)
        {
            var request = new TestMockRequest();
            using HttpMessage message = new HttpMessage(request, new ResponseClassifier());
            request.Method = RequestMethod.Delete;
            request.Uri.Reset(new Uri("https://account.blob.core.windows.net/"));
            request.Uri.Path = path;

            Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await Multipart.CreateAsync(new[] { message }, "batch", async: true, CancellationToken.None);
            });
        }

        [Test]
        public void CreateAsync_RejectsQueryContainingNewLines()
        {
            var request = new TestMockRequest();
            using HttpMessage message = new HttpMessage(request, new ResponseClassifier());
            request.Method = RequestMethod.Delete;
            request.Uri.Reset(new Uri("https://account.blob.core.windows.net/container/blob"));
            request.Uri.Query = "?versionid=1\r\nx-ms-delete-snapshots: include";

            Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await Multipart.CreateAsync(new[] { message }, "batch", async: true, CancellationToken.None);
            });
        }

        [Test]
        public async Task CreateAsync_AcceptsEscapedRequestTargets()
        {
            var request = new TestMockRequest();
            using HttpMessage message = new HttpMessage(request, new ResponseClassifier());
            request.Method = RequestMethod.Delete;
            request.Uri.Reset(new Uri("https://account.blob.core.windows.net/container/dir/blob%20name%2B.txt?versionid=2020-01-01T00%3A00%3A00.0000000Z"));

            (Stream content, _) = await Multipart.CreateAsync(new[] { message }, "batch", async: true, CancellationToken.None);

            StringAssert.Contains(
                "DELETE /container/dir/blob%20name%2B.txt?versionid=2020-01-01T00%3A00%3A00.0000000Z HTTP/1.1\r\n",
                new StreamReader(content).ReadToEnd());
        }

        [TestCase("container/exploit-target HTTP/1.1\r\nx-ms-delete-snapshots: include\r\nx-poc: absorber", false)]
        [TestCase("container/exploit-target HTTP/1.1\r\nx-ms-delete-snapshots: include\r\nx-poc: absorber", true)]
        [TestCase("container\r\n", false)]
        [TestCase("container\r", true)]
        [TestCase("container\n", false)]
        [TestCase("\r\ncontainer", true)]
        public void BatchOperations_RejectContainerNamesContainingNewLines(string containerName, bool containerScoped)
        {
            BlobBatch batch = CreateBatchClient(containerScoped).CreateBatch();

            Assert.Throws<ArgumentException>(() => batch.DeleteBlob(containerName, "blob"));
            Assert.Throws<ArgumentException>(() => batch.SetBlobAccessTier(containerName, "blob", AccessTier.Cool));

            // Rejected operations aren't added and don't lock the batch type
            Assert.AreEqual(0, batch.RequestCount);
            Assert.DoesNotThrow(() => batch.DeleteBlob("container", "blob"));
            Assert.AreEqual(1, batch.RequestCount);
        }

        [Test]
        public async Task BatchOperations_UriContainerNamesCannotContainNewLines()
        {
            BlobBatch batch = CreateBatchClient(containerScoped: false).CreateBatch();

            // System.Uri percent-encodes CR and LF, so a container name taken
            // from a Uri stays a single path segment
            batch.DeleteBlob(new Uri("https://account.blob.core.windows.net/container\r\nx-ms-delete-snapshots: include/blob"), DeleteSnapshotsOption.None);

            string body = await Serialize(batch);
            string[] lines = body.Split(new[] { "\r\n" }, StringSplitOptions.None);

            Assert.AreEqual(1, lines.Count(l => l.EndsWith(" HTTP/1.1", StringComparison.Ordinal)), body);
            CollectionAssert.IsEmpty(lines.Where(l => l.StartsWith("x-ms-delete-snapshots", StringComparison.Ordinal)), body);
        }
        [TestCase("blob\r\nx-ms-delete-snapshots: include", "blob%0D%0Ax-ms-delete-snapshots%3A%20include")]
        [TestCase("blob\rx", "blob%0Dx")]
        [TestCase("blob\nx", "blob%0Ax")]
        [TestCase("blob?deletetype=permanent", "blob%3Fdeletetype%3Dpermanent")]
        public async Task BatchOperations_EscapeBlobNames(string blobName, string escapedBlobName)
        {
            foreach (bool containerScoped in new[] { false, true })
            {
                BlobBatch deleteBatch = CreateBatchClient(containerScoped).CreateBatch();
                deleteBatch.DeleteBlob("container", blobName);
                StringAssert.Contains($"DELETE /container/{escapedBlobName} HTTP/1.1\r\n", await Serialize(deleteBatch));

                BlobBatch tierBatch = CreateBatchClient(containerScoped).CreateBatch();
                tierBatch.SetBlobAccessTier("container", blobName, AccessTier.Cool);
                StringAssert.Contains($"PUT /container/{escapedBlobName}?comp=tier HTTP/1.1\r\n", await Serialize(tierBatch));
            }
        }

        [Test]
        public void BatchOperations_RejectHeaderValuesContainingNewLinesWhenAdded()
        {
            BlobBatch batch = CreateBatchClient(containerScoped: false).CreateBatch();

            Assert.Throws<ArgumentException>(() => batch.DeleteBlob(
                "container",
                "blob",
                new BatchDeleteBlobOptions { Conditions = new BlobRequestConditions { LeaseId = "lease\r\nx-ms-delete-snapshots: include" } }));
            Assert.Throws<ArgumentException>(() => batch.DeleteBlob(
                "container",
                "blob",
                new BatchDeleteBlobOptions { Conditions = new BlobRequestConditions { TagConditions = "tag\nx-ms-delete-snapshots: include" } }));
            Assert.Throws<ArgumentException>(() => batch.SetBlobAccessTier(
                "container",
                "blob",
                new AccessTier("Cool\r\nx-ms-delete-snapshots: include")));

            Assert.AreEqual(0, batch.RequestCount);
        }

        [Test]
        public async Task BatchOperations_PreserveValidNames()
        {
            BlobBatch batch = CreateBatchClient(containerScoped: false).CreateBatch();
            batch.DeleteBlob("my-container", "dir/blob name+.txt");
            batch.DeleteBlob(new Uri("https://account.blob.core.windows.net/other-container/dir/blob%20name.txt"), DeleteSnapshotsOption.None);
            batch.DeleteBlob(new Uri("https://account.blob.core.windows.net/$root/blob.txt"), DeleteSnapshotsOption.None);

            string body = await Serialize(batch);

            StringAssert.Contains("DELETE /my-container/dir/blob%20name%2B.txt HTTP/1.1\r\n", body);
            StringAssert.Contains("DELETE /other-container/dir/blob%20name.txt HTTP/1.1\r\n", body);
            StringAssert.Contains("DELETE /$root/blob.txt HTTP/1.1\r\n", body);
        }

        private static BlobBatchClient CreateBatchClient(bool containerScoped)
        {
            var credential = new StorageSharedKeyCredential("account", Convert.ToBase64String(new byte[32]));
            return containerScoped
                ? new BlobContainerClient(new Uri("https://account.blob.core.windows.net/container"), credential).GetBlobBatchClient()
                : new BlobServiceClient(new Uri("https://account.blob.core.windows.net"), credential).GetBlobBatchClient();
        }

        private static async Task<string> Serialize(BlobBatch batch)
        {
            (Stream content, _) = await Multipart.CreateAsync(batch.GetMessagesToSubmit(), "batch", async: true, CancellationToken.None);
            return new StreamReader(content).ReadToEnd();
        }

        private class TestMockRequest : MockRequest
        {
            public void SetRawHeader(string name, string value) => SetHeader(name, value);
        }
    }
}
