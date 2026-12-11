// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Moq;
using NUnit.Framework;

namespace Azure.Data.Tables.Tests
{
    public class RequestRequestContentTests
    {
        /// <summary>
        /// Verifies escaped request lines, UTF-8 headers, body bytes, and repeated serialization.
        /// </summary>
        [Test]
        public async Task LengthMatchesWireBytes(
            [Values(false, true)] bool isAsync,
            [Values(false, true)] bool explicitHost,
            [Values(0, 2048, 65536, 1048576)] int bodySize)
        {
            var request = new MockRequest { Method = RequestMethod.Patch };
            request.Uri.Reset(new Uri("https://example.com:8443/Tables(PartitionKey='a%20b',RowKey='%E9%9B%AA')"));
            request.Uri.AppendQuery("filter", "a/b +雪");
            if (explicitHost)
            {
                request.Headers.Add("hOsT", "other.example:1234");
            }
            request.Headers.Add("X-Test", "café 😀\ud800");
            request.Headers.Add("X-Empty", null);
            request.Headers.Add("X-Multi", "one");
            request.Headers.Add("X-Multi", "two");
            string longHeader = new string('x', Math.Min(bodySize, 65536));
            request.Headers.Add("X-Long", longHeader);
            byte[] body = new byte[bodySize];
            for (int i = 0; i < body.Length; i++)
            {
                body[i] = 0xff;
            }
            request.Content = RequestContent.Create(body);
            using var content = new RequestRequestContent(request);

            string header =
                "PATCH https://example.com:8443/Tables(PartitionKey='a%20b',RowKey='%E9%9B%AA')?filter=a%2Fb%20%2B%E9%9B%AA HTTP/1.1\r\n" +
                (explicitHost ? "hOsT: other.example:1234\r\n" : "Host: example.com\r\n") +
                "X-Test: café 😀\ud800\r\nX-Empty: \r\nX-Multi: one,two\r\nX-Long: " +
                longHeader + "\r\n\r\n";
            byte[] expectedHeader = Encoding.UTF8.GetBytes(header);

            for (int attempt = 0; attempt < 3; attempt++)
            {
                Assert.That(content.TryComputeLength(out long length), Is.True);
                using var stream = new MemoryStream();
                await WriteContent(content, stream, isAsync);
                Assert.That(length, Is.EqualTo(expectedHeader.Length + body.Length));
                Assert.That(stream.Length, Is.EqualTo(length));
                Assert.That(stream.ToArray(), Is.EqualTo(Combine(expectedHeader, body)));
            }
        }

        /// <summary>
        /// Checks null, empty, and malformed UTF-16 fields against the original lengths and bytes.
        /// </summary>
        [TestCase(null)]
        [TestCase("")]
        [TestCase("ascii")]
        [TestCase("雪😀")]
        [TestCase("\ud800")]
        [TestCase("\udc00")]
        [TestCase("\ud800\ud800\udc00")]
        public async Task LengthMatchesOriginalEncoding(string value)
        {
            var request = new MockRequest { Method = new RequestMethod("CUSTOM\ud800") };
            request.Uri.Reset(new Uri("https://example.com/"));
            request.Headers.Add("X-\ud800", value);
            request.Headers.Add("Host", value);
            using var content = new RequestRequestContent(request);

            byte[] expected = OriginalHeader(request);
            foreach (bool isAsync in new[] { false, true })
            {
                Assert.That(content.TryComputeLength(out long length), Is.True);
                Assert.That(length, Is.EqualTo(expected.Length));
                using var stream = new MemoryStream();
                await WriteContent(content, stream, isAsync);
                Assert.That(stream.ToArray(), Is.EqualTo(expected));
            }
        }

        /// <summary>
        /// Compares seeded UTF-16 headers and URI variations to the original wire format.
        /// </summary>
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(20261204)]
        public async Task RandomizedHeadersMatchOriginal(int seed)
        {
            var random = new Random(seed);
            foreach (int size in new[] { 0, 1, 127, 2047, 2048, 65536 })
            {
                var chars = new char[size];
                for (int i = 0; i < chars.Length; i++)
                {
                    char value = (char)random.Next(0x10000);
                    chars[i] = value == '\r' || value == '\n' || value == '\0' ? ' ' : value;
                }
                var request = new MockRequest { Method = seed == 0 ? default : RequestMethod.Put };
                request.Uri.Reset(new Uri(seed == 1 ? "http://example.com:80/" : "https://example.com:8443/"));
                request.Uri.AppendPath("a /%雪😀", escape: true);
                request.Uri.AppendQuery("x", "a /+%雪😀");
                request.Headers.Add("X-Test", new string(chars));
                if (seed != 0)
                {
                    request.Headers.Add("Host", seed == 1 ? "" : "override.example");
                }
                using var content = new RequestRequestContent(request);
                byte[] expected = OriginalHeader(request);
                Assert.That(content.TryComputeLength(out long length), Is.True);
                using var stream = new MemoryStream();
                await content.WriteToAsync(stream, CancellationToken.None);
                Assert.That(length, Is.EqualTo(expected.Length));
                Assert.That(stream.ToArray(), Is.EqualTo(expected));
            }
        }

        /// <summary>
        /// Preserves stream validation and permits a fresh write after async cancellation.
        /// </summary>
        [Test]
        public async Task CanceledWriteCanBeRetried()
        {
            var request = new MockRequest { Method = RequestMethod.Get };
            request.Uri.Reset(new Uri("https://example.com/"));
            using var content = new RequestRequestContent(request);
            Assert.Throws<ArgumentNullException>(() => content.WriteTo(null, CancellationToken.None));
            Assert.ThrowsAsync<ArgumentNullException>(() => content.WriteToAsync(null, CancellationToken.None));
            using var canceled = new CancellationTokenSource();
            canceled.Cancel();
            using var stream = new MemoryStream();
            Assert.CatchAsync<OperationCanceledException>(() => content.WriteToAsync(stream, canceled.Token));
            Assert.That(stream.Length, Is.Zero);
            await content.WriteToAsync(stream, CancellationToken.None);
            Assert.That(stream.ToArray(), Is.EqualTo(OriginalHeader(request)));
        }

        /// <summary>
        /// Ensures length and writes observe request mutations instead of retaining stale headers.
        /// </summary>
        [Test]
        public async Task UsesCurrentRequest([Values(false, true)] bool isAsync)
        {
            var request = new MockRequest { Method = RequestMethod.Get };
            request.Uri.Reset(new Uri("http://example.com/"));
            using var content = new RequestRequestContent(request);
            Assert.That(content.TryComputeLength(out _), Is.True);
            await WriteContent(content, Stream.Null, isAsync);

            request.Method = RequestMethod.Delete;
            request.Uri.Reset(new Uri("https://other.example:1234/new?x=%2F"));
            request.Headers.Add("Host", "override.example");
            request.Headers.Add("X-Test", "雪");
            request.Content = RequestContent.Create(new byte[] { 1, 2, 3 });

            Assert.That(content.TryComputeLength(out long length), Is.True);
            using var stream = new MemoryStream();
            await WriteContent(content, stream, isAsync);
            byte[] expected = Combine(OriginalHeader(request), new byte[] { 1, 2, 3 });
            Assert.That(stream.ToArray(), Is.EqualTo(expected));
            Assert.That(length, Is.EqualTo(expected.Length));
            Assert.That(request.IsDisposed, Is.False);
            content.Dispose();
            Assert.That(request.IsDisposed, Is.True);
        }

        /// <summary>
        /// Preserves unknown content lengths and permits a fresh write after a partial body failure.
        /// </summary>
        [Test]
        public async Task UnknownLengthAndFailedWriteCanBeRetried([Values(false, true)] bool isAsync)
        {
            var request = new MockRequest { Method = RequestMethod.Post };
            request.Uri.Reset(new Uri("https://example.com/"));
            var body = new Mock<RequestContent>();
            long unknownLength = 99;
            body.Setup(c => c.TryComputeLength(out unknownLength)).Returns(false);
            int writes = 0;
            body.Setup(c => c.WriteTo(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                .Callback<Stream, CancellationToken>((stream, _) =>
                {
                    if (writes++ == 0)
                    {
                        stream.WriteByte(41);
                        throw new IOException("First attempt fails.");
                    }
                    stream.WriteByte(42);
                });
            body.Setup(c => c.WriteToAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
                .Returns<Stream, CancellationToken>((stream, token) =>
                {
                    body.Object.WriteTo(stream, token);
                    return Task.CompletedTask;
                });
            request.Content = body.Object;
            using var content = new RequestRequestContent(request);

            Assert.That(content.TryComputeLength(out long length), Is.False);
            Assert.That(length, Is.Zero);
            using var failed = new MemoryStream();
            Assert.ThrowsAsync<IOException>(() => WriteContent(content, failed, isAsync));
            Assert.That(failed.ToArray(), Is.EqualTo(Combine(OriginalHeader(request), new byte[] { 41 })));
            using var retry = new MemoryStream();
            await WriteContent(content, retry, isAsync);
            Assert.That(retry.ToArray(), Is.EqualTo(Combine(OriginalHeader(request), new byte[] { 42 })));
        }

        /// <summary>
        /// Ensures an unknown body length returns before the shared header traversal starts.
        /// </summary>
        [Test]
        public void UnknownLengthDoesNotReadHeaders()
        {
            var body = new Mock<RequestContent>();
            long unknownLength = 99;
            body.Setup(c => c.TryComputeLength(out unknownLength)).Returns(false);
            var request = new Mock<Request>();
            request.SetupGet(r => r.Content).Returns(body.Object);
            request.SetupGet(r => r.Method).Throws(new InvalidOperationException("Header traversal started."));
            using var content = new RequestRequestContent(request.Object);

            Assert.That(content.TryComputeLength(out long length), Is.False);
            Assert.That(length, Is.Zero);
        }

        /// <summary>
        /// Preserves a single complete header write before invoking the body writer.
        /// </summary>
        [Test]
        public async Task WritesHeaderOnceBeforeBody([Values(false, true)] bool isAsync)
        {
            var request = new MockRequest { Method = RequestMethod.Get };
            request.Uri.Reset(new Uri("https://example.com/"));
            byte[] expected = OriginalHeader(request);
            int headerWrites = 0;
            Action<byte[], int, int> verifyHeaderWrite = (buffer, offset, count) =>
            {
                Assert.That(buffer, Is.EqualTo(expected));
                Assert.That(offset, Is.Zero);
                Assert.That(count, Is.EqualTo(expected.Length));
                headerWrites++;
            };
            var stream = new Mock<Stream>();
            stream.Setup(s => s.Write(It.IsAny<byte[]>(), It.IsAny<int>(), It.IsAny<int>()))
                .Callback(verifyHeaderWrite);
            stream.Setup(s => s.WriteAsync(It.IsAny<byte[]>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .Callback<byte[], int, int, CancellationToken>((buffer, offset, count, _) => verifyHeaderWrite(buffer, offset, count))
                .Returns(Task.CompletedTask);
            var body = new Mock<RequestContent>();
            body.Setup(c => c.WriteTo(stream.Object, It.IsAny<CancellationToken>()))
                .Callback(() => Assert.That(headerWrites, Is.EqualTo(1)));
            body.Setup(c => c.WriteToAsync(stream.Object, It.IsAny<CancellationToken>()))
                .Returns(() =>
                {
                    Assert.That(headerWrites, Is.EqualTo(1));
                    return Task.CompletedTask;
                });
            request.Content = body.Object;
            using var content = new RequestRequestContent(request);

            await WriteContent(content, stream.Object, isAsync);
            Assert.That(headerWrites, Is.EqualTo(1));
            body.Verify(c => c.WriteTo(stream.Object, It.IsAny<CancellationToken>()), isAsync ? Times.Never() : Times.Once());
            body.Verify(c => c.WriteToAsync(stream.Object, It.IsAny<CancellationToken>()), isAsync ? Times.Once() : Times.Never());
        }

        /// <summary>
        /// Checks concurrent serialization of an unchanged request without shared scratch state.
        /// </summary>
        [Test]
        public async Task ConcurrentLengthsAndWrites()
        {
            var request = new MockRequest { Method = RequestMethod.Get };
            request.Uri.Reset(new Uri("https://example.com/?x=%E9%9B%AA"));
            using var content = new RequestRequestContent(request);
            byte[] expected = OriginalHeader(request);
            var tasks = new Task[8];
            for (int i = 0; i < tasks.Length; i++)
            {
                tasks[i] = Task.Run(async () =>
                {
                    Assert.That(content.TryComputeLength(out long length), Is.True);
                    using var stream = new MemoryStream();
                    await content.WriteToAsync(stream, CancellationToken.None);
                    Assert.That(stream.ToArray(), Is.EqualTo(expected));
                    Assert.That(length, Is.EqualTo(expected.Length));
                });
            }
            await Task.WhenAll(tasks);
        }

        /// <summary>
        /// Verifies nested multipart lengths and byte-identical resends through the retry policy.
        /// </summary>
        [Test]
        public async Task MultipartRetriesPreserveBytes(
            [Values(false, true)] bool isAsync,
            [Values(0, 1, 100)] int count)
        {
            using var multipart = new MultipartContent("mixed", "batch");
            var changeset = new MultipartContent("mixed", "changeset");
            multipart.Add(changeset);
            for (int i = 0; i < count; i++)
            {
                var request = new MockRequest { Method = RequestMethod.Post };
                request.Uri.Reset(new Uri("https://example.com/Tables?x=%2F"));
                request.Headers.Add("X-Test", "雪😀");
                request.Content = RequestContent.Create(new byte[] { 0, 255 });
                changeset.Add(new RequestRequestContent(request));
            }

            int attempts = 0;
            byte[] firstWrite = null;
            var transport = new MockTransport(request =>
            {
                Assert.That(request.Content.TryComputeLength(out long length), Is.True);
                using var stream = new MemoryStream();
                WriteContent(request.Content, stream, isAsync).GetAwaiter().GetResult();
                Assert.That(length, Is.EqualTo(stream.Length));
                if (attempts++ == 0)
                {
                    firstWrite = stream.ToArray();
                    return new MockResponse(503);
                }
                Assert.That(stream.ToArray(), Is.EqualTo(firstWrite));
                return new MockResponse(202);
            });
            var options = new TableClientOptions { Transport = transport };
            options.Diagnostics.IsLoggingEnabled = false;
            options.Retry.MaxRetries = 1;
            options.Retry.Delay = TimeSpan.Zero;
            HttpPipeline pipeline = HttpPipelineBuilder.Build(options);
            using HttpMessage message = pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Post;
            message.Request.Uri.Reset(new Uri("https://example.com/$batch"));
            message.Request.Content = multipart;
            if (isAsync)
            {
                await pipeline.SendAsync(message, CancellationToken.None);
            }
            else
            {
                pipeline.Send(message, CancellationToken.None);
            }
            Assert.That(attempts, Is.EqualTo(2));
            Assert.That(message.Response.Status, Is.EqualTo(202));
        }

#if NET
        /// <summary>
        /// Prevents length calculation from allocating a serialized copy of a large header.
        /// </summary>
        [Test]
        public void ComputingLengthDoesNotMaterializeHeaders()
        {
            var request = new MockRequest { Method = RequestMethod.Get };
            request.Uri.Reset(new Uri("https://example.com/"));
            using var content = new RequestRequestContent(request);
            request.Headers.Add("X-Test", "small");
            long small = MeasureLengthAllocation(content);
            request.Headers.SetValue("X-Test", new string('x', 65536));
            long large = MeasureLengthAllocation(content);
            Assert.That(large, Is.LessThanOrEqualTo(small + 1024));
        }

        /// <summary>
        /// Measures one warmed length computation on the current thread.
        /// </summary>
        private static long MeasureLengthAllocation(RequestContent content)
        {
            content.TryComputeLength(out _);
            long before = GC.GetAllocatedBytesForCurrentThread();
            content.TryComputeLength(out _);
            return GC.GetAllocatedBytesForCurrentThread() - before;
        }
#endif

        /// <summary>
        /// Selects the synchronous or asynchronous content path.
        /// </summary>
        private static async Task WriteContent(RequestContent content, Stream stream, bool isAsync)
        {
            if (isAsync)
            {
                await content.WriteToAsync(stream, CancellationToken.None);
            }
            else
            {
                content.WriteTo(stream, CancellationToken.None);
            }
        }

        /// <summary>
        /// Concatenates the independently encoded header and opaque body bytes.
        /// </summary>
        private static byte[] Combine(byte[] header, byte[] body)
        {
            byte[] result = new byte[header.Length + body.Length];
            Buffer.BlockCopy(header, 0, result, 0, header.Length);
            Buffer.BlockCopy(body, 0, result, header.Length, body.Length);
            return result;
        }

        /// <summary>
        /// Reproduces the original header formatting at commit 11d99156352edc21959e930b793e4ff5680c7407.
        /// </summary>
        private static byte[] OriginalHeader(Request request)
        {
            var message = new StringBuilder(2 * 1024);
            message.Append(request.Method + " ");
            message.Append(request.Uri.ToString() + " ");
            message.Append("HTTP/1.1\r\n");
            if (!request.Headers.TryGetValue("Host", out _))
            {
                message.Append("Host: " + request.Uri.Host + "\r\n");
            }
            foreach (HttpHeader header in request.Headers)
            {
                message.Append(header.Name + ": " + header.Value + "\r\n");
            }
            message.Append("\r\n");
            return Encoding.UTF8.GetBytes(message.ToString());
        }
    }
}
