// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.ClientModel.TestFramework;
using Microsoft.ClientModel.TestFramework.Mocks;
using NUnit.Framework;

namespace Azure.AI.Projects.Tests;

/// <summary>
/// Checks the blob names and the dataUri that UploadFolder/UploadFolderAsync use, against an in-process fake
/// blob endpoint (no Azure resources needed).
/// </summary>
[NonParallelizable]
public class DatasetsUploadFolderTests
{
    [TestCase(false)]
    [TestCase(true)]
    public async Task UploadFolderDoesNotCollideOnSameFileNameInSubfolders(bool isAsync)
    {
        // Before the fix both files were uploaded as "data.csv" and the second upload failed with 409 BlobAlreadyExists.
        await AssertUploadFolderAsync(
            isAsync,
            new[] { "train/data.csv", "test/nested/data.csv", "readme.txt" });
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task UploadFolderKeepsRelativePathsAndRegistersContainerUri(bool isAsync)
    {
        // Before the fix the blobs were flattened to "a.csv"/"b.csv" and dataUri pointed at the last uploaded file.
        await AssertUploadFolderAsync(
            isAsync,
            new[] { "train/a.csv", "test/b.csv" });
    }

    private static async Task AssertUploadFolderAsync(bool isAsync, string[] relativeFiles)
    {
        string folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        foreach (string relativeFile in relativeFiles)
        {
            string fullPath = Path.Combine(folder, relativeFile.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            File.WriteAllText(fullPath, relativeFile);
        }

        using var blobServer = new FakeBlobServer();
        string containerUri = $"{blobServer.BaseUri}dataset-container";
        string datasetRequestBody = null;

        var transport = new MockPipelineTransport(message =>
        {
            string path = message.Request.Uri.AbsolutePath;
            if (path.EndsWith("/startPendingUpload", StringComparison.Ordinal))
            {
                return new MockPipelineResponse(200).WithContent(
                    "{\"blobReference\":{\"blobUri\":\"" + containerUri + "\",\"storageAccountArmId\":\"id\"," +
                    "\"credential\":{\"sasUri\":\"" + containerUri + "?sv=2025-01-01&sig=fake\",\"type\":\"SAS\"}}," +
                    "\"pendingUploadId\":\"id\",\"pendingUploadType\":\"TemporaryBlobReference\"}");
            }
            using var content = new MemoryStream();
            message.Request.Content.WriteTo(content);
            datasetRequestBody = System.Text.Encoding.UTF8.GetString(content.ToArray());
            using JsonDocument request = JsonDocument.Parse(datasetRequestBody);
            string dataUri = request.RootElement.GetProperty("dataUri").GetString();
            return new MockPipelineResponse(200).WithContent(
                "{\"type\":\"uri_folder\",\"dataUri\":\"" + dataUri + "\",\"name\":\"ds\",\"version\":\"1\"}");
        })
        {
            ExpectSyncPipeline = null
        };
        AIProjectClient client = new(new Uri("https://example.services.ai.azure.com/api/projects/p"),
            new MockCredential(), new AIProjectClientOptions { Transport = transport, EnableDistributedTracing = false });

        try
        {
            FolderDataset dataset = isAsync
                ? await client.Datasets.UploadFolderAsync("ds", "1", folder)
                : client.Datasets.UploadFolder("ds", "1", folder);

            Assert.That(
                blobServer.UploadedBlobs.OrderBy(b => b, StringComparer.Ordinal),
                Is.EqualTo(relativeFiles.Select(f => "dataset-container/" + f).OrderBy(b => b, StringComparer.Ordinal)));
            Assert.That(datasetRequestBody, Does.Contain("\"dataUri\":\"" + containerUri + "\""));
            Assert.That(dataset.DataUri.AbsoluteUri, Is.EqualTo(containerUri));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>
    /// Minimal blob endpoint: accepts Put Blob once per name (409 BlobAlreadyExists after that, like Azure
    /// Storage with If-None-Match: *) and records the uploaded blob names.
    /// </summary>
    private sealed class FakeBlobServer : IDisposable
    {
        private readonly HttpListener _listener = new();
        private readonly ConcurrentDictionary<string, bool> _blobs = new();

        public FakeBlobServer()
        {
            var probe = new TcpListener(IPAddress.Loopback, 0);
            probe.Start();
            int port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();
            BaseUri = $"http://localhost:{port}/";
            _listener.Prefixes.Add(BaseUri);
            _listener.Start();
            _ = Task.Run(ServeAsync);
        }

        public string BaseUri { get; }

        public IReadOnlyCollection<string> UploadedBlobs => _blobs.Keys.ToList();

        private async Task ServeAsync()
        {
            while (_listener.IsListening)
            {
                HttpListenerContext context;
                try
                {
                    context = await _listener.GetContextAsync().ConfigureAwait(false);
                }
                catch (Exception) when (!_listener.IsListening)
                {
                    return;
                }
                catch (HttpListenerException)
                {
                    return;
                }
                using (var sink = new MemoryStream())
                {
                    await context.Request.InputStream.CopyToAsync(sink).ConfigureAwait(false);
                }
                string blobName = Uri.UnescapeDataString(context.Request.Url.AbsolutePath.TrimStart('/'));
                bool created = context.Request.HttpMethod == "PUT" && _blobs.TryAdd(blobName, true);
                context.Response.StatusCode = created ? 201 : 409;
                if (!created)
                {
                    context.Response.Headers["x-ms-error-code"] = "BlobAlreadyExists";
                }
                context.Response.Close();
            }
        }

        public void Dispose()
        {
            _listener.Stop();
            _listener.Close();
        }
    }
}
