// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.AI.DocumentIntelligence.Tests
{
    public class OperationRehydrationMockTests
    {
        private const string SucceededResponse = """
            {
              "status": "succeeded",
              "createdDateTime": "2026-01-01T00:00:00Z",
              "lastUpdatedDateTime": "2026-01-01T00:00:01Z",
              "analyzeResult": {
                "apiVersion": "2024-11-30",
                "modelId": "prebuilt-read",
                "stringIndexType": "textElements",
                "content": "Hello, world",
                "pages": [],
                "styles": []
              }
            }
            """;

        private static MockResponse CreateRunningResponse()
            => new MockResponse(202)
                .AddHeader("Operation-Location", "http://localhost/documentintelligence/documentModels/prebuilt-read/analyzeResults/operation-id?api-version=2024-11-30")
                .AddHeader("Content-Type", "application/json");

        private static MockResponse CreateSucceededResponse()
            => new MockResponse(200)
                .SetContent(SucceededResponse)
                .AddHeader("Content-Type", "application/json");

        [TestCase(false, false, false)]
        [TestCase(true, false, false)]
        [TestCase(false, true, false)]
        [TestCase(true, true, false)]
        [TestCase(false, true, true)]
        [TestCase(true, true, true)]
        public async Task AnalyzeDocumentRehydrationRestoresResult(bool isAsync, bool restoreAfterCompletion, bool completeRehydrationImmediately)
        {
            var initial = CreateRunningResponse();
            var transport = new MockTransport(
                initial,
                CreateSucceededResponse(),
                CreateSucceededResponse(),
                CreateSucceededResponse(),
                CreateSucceededResponse());
            var options = new DocumentIntelligenceClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            var client = new DocumentIntelligenceClient(new Uri("http://localhost"), new AzureKeyCredential("fakeKey"), options);

            Operation<AnalyzeResult> operation = isAsync
                ? await client.AnalyzeDocumentAsync(WaitUntil.Started, "prebuilt-read", new Uri("https://example.com/document.pdf"))
                : client.AnalyzeDocument(WaitUntil.Started, "prebuilt-read", new Uri("https://example.com/document.pdf"));

            Assert.That(operation.Id, Is.EqualTo("operation-id"));
            RehydrationToken? token = null;
            if (!restoreAfterCompletion)
            {
                token = operation.GetRehydrationToken();
            }

            if (isAsync)
            {
                await operation.WaitForCompletionAsync();
            }
            else
            {
                operation.WaitForCompletion();
            }

            Assert.That(operation.Value.Content, Is.EqualTo("Hello, world"));
            if (restoreAfterCompletion)
            {
                token = operation.GetRehydrationToken();
            }
            Assert.That(token, Is.Not.Null);

            BinaryData serialized = ModelReaderWriter.Write(token.Value);
            RehydrationToken restoredToken = ModelReaderWriter.Read<RehydrationToken>(serialized);

            // Reset the transport for rehydration so the initial and later polling responses are deterministic.
            var rehydrationTransport = new MockTransport(
                completeRehydrationImmediately
                    ? CreateSucceededResponse()
                    : new MockResponse(200).SetContent("""{"status":"running"}""").AddHeader("Content-Type", "application/json"),
                CreateSucceededResponse(),
                CreateSucceededResponse());
            var rehydrationOptions = new DocumentIntelligenceClientOptions { Transport = rehydrationTransport };
            var rehydrationClient = new DocumentIntelligenceClient(new Uri("http://localhost"), new AzureKeyCredential("fakeKey"), rehydrationOptions);

            Operation<AnalyzeResult> restored = isAsync
                ? await Operation.RehydrateAsync<AnalyzeResult>(rehydrationClient.Pipeline, restoredToken, rehydrationOptions)
                : Operation.Rehydrate<AnalyzeResult>(rehydrationClient.Pipeline, restoredToken, rehydrationOptions);

            if (isAsync)
            {
                await restored.WaitForCompletionAsync();
            }
            else
            {
                restored.WaitForCompletion();
            }

            Assert.That(restored.Value.Content, Is.EqualTo(operation.Value.Content));
            Assert.That(restored.Value.ModelId, Is.EqualTo("prebuilt-read"));
            Assert.That(restored.GetRehydrationToken(), Is.Not.Null);
        }

        [Test]
        public void AnalyzeDocumentReturnsRehydrationToken()
        {
            var transport = new MockTransport(CreateRunningResponse());
            var client = new DocumentIntelligenceClient(
                new Uri("http://localhost"),
                new AzureKeyCredential("fakeKey"),
                new DocumentIntelligenceClientOptions { Transport = transport });

            Operation<AnalyzeResult> operation = client.AnalyzeDocument(WaitUntil.Started, "prebuilt-read", new Uri("https://example.com/document.pdf"));

            Assert.That(operation.GetRehydrationToken(), Is.Not.Null);
        }
    }
}
