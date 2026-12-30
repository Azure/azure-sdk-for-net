// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Compute.Batch.Custom;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Compute.Batch.Tests.UnitTests
{
    public class BatchSharedKeySigningTests
    {
        private const string ContentType = "application/json;odata=minimalmetadata";
        private static readonly byte[] s_key = Encoding.UTF8.GetBytes("unit-test-signing-key");

        [Test]
        public async Task SignsContentLength(
            [Values("POST", "PUT", "GET", "DELETE")] string method,
            [Values(null, "", "{}")] string body,
            [Values(false, true)] bool isAsync)
        {
            var options = new BatchClientOptions { Transport = new MockTransport(new MockResponse(200)) };
            HttpPipeline pipeline = HttpPipelineBuilder.Build(options, new BatchNamedKeyCredentialPolicy(CreateCredential()));
            using HttpMessage message = pipeline.CreateMessage();
            message.Request.Method = new RequestMethod(method);
            message.Request.Uri.Reset(new Uri("https://account.region.batch.azure.com/pools/pool/enable"));
            message.Request.Headers.SetValue("Content-Type", ContentType);
            if (body != null)
            {
                message.Request.Content = RequestContent.Create(Encoding.UTF8.GetBytes(body));
            }

            if (isAsync)
            {
                await pipeline.SendAsync(message, CancellationToken.None);
            }
            else
            {
                pipeline.Send(message, CancellationToken.None);
            }

            Assert.IsTrue(message.Request.Headers.TryGetValue("ocp-date", out string date));
            Assert.IsTrue(message.Request.Headers.TryGetValue("Authorization", out string actual));
            string contentLength = body == null
                ? (method == "GET" ? "" : "0")
                : Encoding.UTF8.GetByteCount(body).ToString(CultureInfo.InvariantCulture);
            if (body == null)
            {
                // Bodyless requests that can carry a body get explicit empty content so every transport sends "Content-Length: 0".
                Assert.AreEqual(method != "GET", message.Request.Content != null);
            }

            Assert.AreEqual(ExpectedAuthorization(method, contentLength, ContentType, date, "/account/pools/pool/enable"), actual);
        }

        [Test]
        public async Task WireContentLengthMatchesSignature(
            [Values("POST", "PUT", "GET", "DELETE")] string method,
            [Values(false, true)] bool useHttpClientTransport,
            [Values(false, true)] bool isAsync)
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            try
            {
                int port = ((IPEndPoint)listener.LocalEndpoint).Port;
                var options = new BatchClientOptions();
                options.Retry.MaxRetries = 0;
                if (useHttpClientTransport)
                {
                    options.Transport = new HttpClientTransport();
                }

                HttpPipeline pipeline = HttpPipelineBuilder.Build(options, new BatchNamedKeyCredentialPolicy(CreateCredential()));
                using HttpMessage message = pipeline.CreateMessage();
                message.Request.Method = new RequestMethod(method);
                message.Request.Uri.Reset(new Uri($"http://127.0.0.1:{port}/pools/pool"));

                Task<WireRequest> server = AcceptOneRequestAsync(listener);
                if (isAsync)
                {
                    await pipeline.SendAsync(message, CancellationToken.None);
                }
                else
                {
                    await Task.Run(() => pipeline.Send(message, CancellationToken.None));
                }

                WireRequest wire = await server;
                Assert.AreEqual(200, message.Response.Status);
                Assert.AreEqual(method, wire.Method);
                Assert.AreEqual(method == "GET" ? "" : "0", wire.ContentLength, "Unexpected Content-Length on the wire.");
                Assert.AreEqual(
                    ExpectedAuthorization(method, wire.ContentLength, wire.ContentType, wire.OcpDate, "/account/pools/pool"),
                    wire.Authorization,
                    "The signature must be computed from the Content-Length the service receives.");
            }
            finally
            {
                listener.Stop();
            }
        }

        private static AzureNamedKeyCredential CreateCredential() => new AzureNamedKeyCredential("account", Convert.ToBase64String(s_key));

        private static string ExpectedAuthorization(string method, string contentLength, string contentType, string date, string resource)
        {
            string canonicalRequest = string.Join("\n", new[]
            {
                method, "", "", contentLength, "", contentType, "", "", "", "", "", ""
            }) + "\nocp-date:" + date + "\n" + resource;
            using var hmac = new HMACSHA256(s_key);
            return "SharedKey account:" + Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(canonicalRequest)));
        }

        private static async Task<WireRequest> AcceptOneRequestAsync(TcpListener listener)
        {
            using TcpClient client = await listener.AcceptTcpClientAsync().ConfigureAwait(false);
            using NetworkStream stream = client.GetStream();
            stream.ReadTimeout = 10000;
            using var reader = new StreamReader(stream, Encoding.ASCII, false, 1024, leaveOpen: true);
            var wire = new WireRequest { Method = (await reader.ReadLineAsync().ConfigureAwait(false)).Split(' ')[0] };
            string line;
            while (!string.IsNullOrEmpty(line = await reader.ReadLineAsync().ConfigureAwait(false)))
            {
                int colon = line.IndexOf(':');
                string name = line.Substring(0, colon).Trim();
                string value = line.Substring(colon + 1).Trim();
                switch (name.ToLowerInvariant())
                {
                    case "content-length":
                        wire.ContentLength = value;
                        break;
                    case "content-type":
                        wire.ContentType = value;
                        break;
                    case "authorization":
                        wire.Authorization = value;
                        break;
                    case "ocp-date":
                        wire.OcpDate = value;
                        break;
                }
            }

            byte[] response = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");
            await stream.WriteAsync(response, 0, response.Length).ConfigureAwait(false);
            return wire;
        }

        private sealed class WireRequest
        {
            public string Method { get; set; }
            public string ContentLength { get; set; } = "";
            public string ContentType { get; set; } = "";
            public string Authorization { get; set; }
            public string OcpDate { get; set; }
        }
    }
}
