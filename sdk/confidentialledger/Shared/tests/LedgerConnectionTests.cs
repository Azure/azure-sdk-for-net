// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Security.Ledger.Tests
{
    public class LedgerConnectionTests : ClientTestBase
    {
        private static readonly Uri Endpoint = new("https://audit-a.confidential-ledger.azure.com");

        public LedgerConnectionTests(bool isAsync) : base(isAsync) { }

        [TestCase(307)]
        [TestCase(308)]
        public async Task PrimaryHopPreservesRequestWithoutReplayingErrors(int status)
        {
            var transport = new MockTransport(
                new MockResponse(status).AddHeader("Location", "https://node-0.audit-a.confidential-ledger.azure.com/entries"),
                new MockResponse(503).AddHeader(LedgerRequest.IdHeader, "7.42"));
            using var connection = new LedgerConnection(Endpoint, new LedgerSetOptions { TestTransport = _ => transport }.Snapshot(), null, null);
            var state = new LedgerRequest();
            await SendAsync(connection, state);
            Assert.That(transport.Requests.Select(r => r.Uri.Host), Is.EqualTo(new[] { Endpoint.Host, "node-0." + Endpoint.Host }));
            Assert.That(transport.Requests.Select(r => r.Uri.ToUri().PathAndQuery), Is.All.EqualTo("/entries?api-version=1&tags=a%2Bb"));
            Assert.AreEqual("7.42", state.TransactionId);
            Assert.IsTrue(state.Accepted);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void InterruptedBodyPreservesAcceptance(bool cleanEof)
        {
            var response = new MockResponse(200).AddHeader(LedgerRequest.IdHeader, "7.42");
            if (cleanEof)
            {
                response.AddHeader("Content-Length", "2").SetContent("{");
            }
            else
            {
                response.ContentStream = new BrokenStream();
            }
            var transport = new MockTransport(response);
            using var connection = new LedgerConnection(Endpoint, new LedgerSetOptions { TestTransport = _ => transport }.Snapshot(), null, null);
            var state = new LedgerRequest();
            Assert.CatchAsync<IOException>(() => SendAsync(connection, state));
            Assert.AreEqual(1, transport.Requests.Count);
            Assert.AreEqual("7.42", state.TransactionId);
            Assert.IsTrue(state.Accepted);
        }

        private async Task SendAsync(LedgerConnection connection, LedgerRequest state)
        {
            using HttpMessage message = connection.Pipeline.CreateMessage();
            message.ResponseClassifier = state;
            message.Request.Method = RequestMethod.Post;
            message.Request.Uri.Reset(new Uri(Endpoint, "/entries?api-version=1&tags=a%2Bb"));
            message.Request.Content = RequestContent.Create(Encoding.UTF8.GetBytes("statement"));
            if (IsAsync)
            {
                await connection.Pipeline.SendAsync(message, default);
            }
            else
            {
                connection.Pipeline.Send(message, default);
            }
        }

        internal sealed class BrokenStream : MemoryStream
        {
            public override bool CanSeek => false;
            public override int Read(byte[] buffer, int offset, int count) => throw new IOException();
            public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) => throw new IOException();
        }
    }
}
