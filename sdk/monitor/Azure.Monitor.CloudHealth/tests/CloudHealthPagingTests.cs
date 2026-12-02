// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    public class CloudHealthPagingTests
    {
        private static readonly Uri s_endpoint = new Uri("https://example.data.cloudhealth.azure.com/healthmodels/test-model");
        private const string SecondPage = "https://example.data.cloudhealth.azure.com/healthmodels/test-model/api/entities/root-entity/dataAnnotations?api-version=2026-10-01-preview&nextMarker=second%2Fpage%2Bmarker";
        private const string ThirdPage = "/healthmodels/test-model/api/entities/root-entity/dataAnnotations?api-version=2026-10-01-preview&nextMarker=last";
        private const string LastPageContent = """{"value":[{"annotationId":"last","createdOn":"2026-10-02T00:00:00Z"}]}""";

        [TestCase(false)]
        [TestCase(true)]
        public async Task ProtocolPagingPreservesUnknownJsonAndTraversesEmptyPages(bool isAsync)
        {
            string firstPageContent = $$"""
                {
                  "value": [{
                    "annotationId": "first",
                    "createdOn": "2026-10-01T00:00:00Z",
                    "futureObject": {"state": "NewServiceState", "values": [1, null, {"nested": true}]},
                    "explicitNull": null
                  }],
                  "nextLink": "{{SecondPage}}"
                }
                """;
            string emptyPageContent = $$"""{"value":[],"nextLink":"{{ThirdPage}}"}""";
            var transport = new MockTransport(
                new MockResponse(200).SetContent(firstPageContent),
                new MockResponse(200).SetContent(emptyPageContent),
                new MockResponse(200).SetContent(LastPageContent));
            DataAnnotations client = CreateClient(transport).GetDataAnnotationsClient();
            var context = new RequestContext();

            List<Page<BinaryData>> pages = await CollectPagesAsync(
                client.GetAll("root-entity", null, null, null, context),
                client.GetAllAsync("root-entity", null, null, null, context),
                isAsync);

            using JsonDocument itemDocument = JsonDocument.Parse(pages[0].Values[0]);
            JsonElement item = itemDocument.RootElement;
            using JsonDocument rawResponse = JsonDocument.Parse(pages[0].GetRawResponse().Content);
            Assert.Multiple(() =>
            {
                Assert.That(pages.Select(page => page.Values.Count), Is.EqualTo(new[] { 1, 0, 1 }));
                Assert.That(pages.Select(page => page.ContinuationToken), Is.EqualTo(new[] { SecondPage, ThirdPage, null }));
                Assert.That(item.GetProperty("futureObject").GetProperty("state").GetString(), Is.EqualTo("NewServiceState"));
                Assert.That(item.GetProperty("futureObject").GetProperty("values")[1].ValueKind, Is.EqualTo(JsonValueKind.Null));
                Assert.That(item.GetProperty("futureObject").GetProperty("values")[2].GetProperty("nested").GetBoolean(), Is.True);
                Assert.That(item.GetProperty("explicitNull").ValueKind, Is.EqualTo(JsonValueKind.Null));
                Assert.That(rawResponse.RootElement.GetProperty("value")[0].GetProperty("annotationId").GetString(), Is.EqualTo("first"));
                Assert.That(transport.Requests.Count, Is.EqualTo(3));
                Assert.That(transport.Requests[1].Uri.ToString(), Is.EqualTo(SecondPage));
                Assert.That(transport.Requests[2].Uri.ToString(), Is.EqualTo(new Uri(s_endpoint, ThirdPage).AbsoluteUri));
                Assert.That(transport.Requests.All(request => request.IsDisposed), Is.True);
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task TypedPagingRetainsValuesAndPageResponses(bool isAsync)
        {
            string firstPageContent = $$"""
                {"value":[{"annotationId":"first","createdOn":"2026-10-01T00:00:00Z","description":"A change"}],"nextLink":"{{SecondPage}}"}
                """;
            var transport = new MockTransport(
                new MockResponse(200).SetContent(firstPageContent),
                new MockResponse(200).SetContent($$"""{"value":[],"nextLink":"{{ThirdPage}}"}"""),
                new MockResponse(200).SetContent(LastPageContent));
            DataAnnotations client = CreateClient(transport).GetDataAnnotationsClient();

            List<Page<DataAnnotation>> pages = await CollectPagesAsync(
                client.GetAll("root-entity"),
                client.GetAllAsync("root-entity"),
                isAsync);

            Assert.Multiple(() =>
            {
                Assert.That(pages.Select(page => page.Values.Count), Is.EqualTo(new[] { 1, 0, 1 }));
                Assert.That(pages.SelectMany(page => page.Values).Select(annotation => annotation.AnnotationId),
                    Is.EqualTo(new[] { "first", "last" }));
                Assert.That(pages[0].Values[0].Description, Is.EqualTo("A change"));
                Assert.That(pages[0].GetRawResponse().Content.ToString(), Is.EqualTo(firstPageContent));
                Assert.That(pages[2].ContinuationToken, Is.Null);
                Assert.That(transport.Requests.Count, Is.EqualTo(3));
                Assert.That(transport.Requests.All(request => request.IsDisposed), Is.True);
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ProtocolPagingResumesFromTheSuppliedContinuation(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(LastPageContent));
            DataAnnotations client = CreateClient(transport).GetDataAnnotationsClient();
            var context = new RequestContext();

            List<Page<BinaryData>> pages = await CollectPagesAsync(
                client.GetAll("root-entity", null, null, null, context),
                client.GetAllAsync("root-entity", null, null, null, context),
                isAsync,
                ThirdPage);

            using JsonDocument item = JsonDocument.Parse(pages.Single().Values.Single());
            Assert.Multiple(() =>
            {
                Assert.That(item.RootElement.GetProperty("annotationId").GetString(), Is.EqualTo("last"));
                Assert.That(pages[0].ContinuationToken, Is.Null);
                Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo(new Uri(s_endpoint, ThirdPage).AbsoluteUri));
                Assert.That(transport.SingleRequest.IsDisposed, Is.True);
            });
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void PagingFailuresDisposeRequestAndResponse(bool isAsync, bool protocol)
        {
            var response = new MockResponse(400).SetContent(
                """{"error":{"code":"InvalidContinuationToken","message":"The continuation token is invalid."}}""");
            var transport = new MockTransport(response);
            DataAnnotations client = CreateClient(transport).GetDataAnnotationsClient();

            RequestFailedException exception = Assert.ThrowsAsync<RequestFailedException>(async () =>
            {
                if (protocol)
                {
                    var context = new RequestContext();
                    await CollectPagesAsync(
                        client.GetAll("root-entity", null, null, null, context),
                        client.GetAllAsync("root-entity", null, null, null, context),
                        isAsync);
                }
                else
                {
                    await CollectPagesAsync(client.GetAll("root-entity"), client.GetAllAsync("root-entity"), isAsync);
                }
            });

            Assert.Multiple(() =>
            {
                Assert.That(exception.ErrorCode, Is.EqualTo("InvalidContinuationToken"));
                Assert.That(transport.SingleRequest.IsDisposed, Is.True);
                Assert.That(response.IsDisposed, Is.True);
            });
        }

        [TestCase("annotations", "/dataAnnotations", false)]
        [TestCase("annotations", "/dataAnnotations", true)]
        [TestCase("health-states", "/healthStateHistory", false)]
        [TestCase("health-states", "/healthStateHistory", true)]
        [TestCase("transitions", "/transitions", false)]
        [TestCase("transitions", "/transitions", true)]
        [TestCase("signals", "/signals/external-check/history", false)]
        [TestCase("signals", "/signals/external-check/history", true)]
        [TestCase("diagnosis", "/diagnosis", false)]
        [TestCase("diagnosis", "/diagnosis", true)]
        public async Task ProtocolPagingDisposesMessagesForEveryOperation(string operation, string route, bool isAsync)
        {
            string expectedPath = "/healthmodels/test-model/api/entities/root-entity" + route;
            string nextLink = s_endpoint.GetLeftPart(UriPartial.Authority) + expectedPath
                + "?api-version=2026-10-01-preview&nextMarker=last";
            var transport = new MockTransport(
                new MockResponse(200).SetContent($$"""{"value":[],"nextLink":"{{nextLink}}"}"""),
                new MockResponse(200).SetContent("""{"value":[]}"""));
            var pageables = CreateProtocolPageables(CreateClient(transport), operation);

            List<Page<BinaryData>> pages = await CollectPagesAsync(pageables.Sync, pageables.Async, isAsync);

            Assert.Multiple(() =>
            {
                Assert.That(pages.Select(page => page.Values.Count), Is.EqualTo(new[] { 0, 0 }));
                Assert.That(transport.Requests.Count, Is.EqualTo(2));
                Assert.That(new Uri(transport.Requests[0].Uri.ToString()).AbsolutePath, Is.EqualTo(expectedPath));
                Assert.That(transport.Requests[1].Uri.ToString(), Is.EqualTo(nextLink));
                Assert.That(transport.Requests.All(request => request.IsDisposed), Is.True);
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public void MalformedProtocolPagesDisposeTheUnreturnedResponse(bool isAsync)
        {
            var response = new MockResponse(200).SetContent("""{"value":[""");
            var transport = new MockTransport(response);
            var pageables = CreateProtocolPageables(CreateClient(transport), "annotations");

            Assert.CatchAsync<JsonException>(async () =>
                await CollectPagesAsync(pageables.Sync, pageables.Async, isAsync));

            Assert.Multiple(() =>
            {
                Assert.That(transport.SingleRequest.IsDisposed, Is.True);
                Assert.That(response.IsDisposed, Is.True);
            });
        }

        [Test]
        public void AsyncPagingHonorsEnumeratorCancellation()
        {
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            var credential = new MockCredential
            {
                GetTokenCallback = (_, token) => token.ThrowIfCancellationRequested()
            };
            var transport = new MockTransport(new MockResponse(200).SetContent("""{"value":[]}"""));
            DataAnnotations client = CreateClient(transport, credential).GetDataAnnotationsClient();

            Assert.CatchAsync<OperationCanceledException>(async () =>
            {
                await foreach (Page<BinaryData> page in client.GetAllAsync(
                    "root-entity", null, null, null, new RequestContext()).AsPages().WithCancellation(cancellation.Token))
                {
                    Assert.Fail("A canceled enumeration must not return a page.");
                }
            });

            Assert.That(transport.Requests, Is.Empty);
        }

        private static (Pageable<BinaryData> Sync, AsyncPageable<BinaryData> Async) CreateProtocolPageables(
            CloudHealthClient client,
            string operation)
        {
            var context = new RequestContext();
            return operation switch
            {
                "annotations" => (
                    client.GetDataAnnotationsClient().GetAll("root-entity", null, null, null, context),
                    client.GetDataAnnotationsClient().GetAllAsync("root-entity", null, null, null, context)),
                "health-states" => (
                    client.GetEntityHealthStateHistoryClient().GetAll("root-entity", null, null, null, context),
                    client.GetEntityHealthStateHistoryClient().GetAllAsync("root-entity", null, null, null, context)),
                "transitions" => (
                    client.GetEntityTransitionHistoryClient().GetAll("root-entity", null, null, null, context),
                    client.GetEntityTransitionHistoryClient().GetAllAsync("root-entity", null, null, null, context)),
                "signals" => (
                    client.GetSignalHistoryClient().GetAll("root-entity", "external-check", null, null, null, context),
                    client.GetSignalHistoryClient().GetAllAsync("root-entity", "external-check", null, null, null, context)),
                "diagnosis" => (
                    client.GetHealthEntityClient().GetDiagnosis("root-entity", null, null, context),
                    client.GetHealthEntityClient().GetDiagnosisAsync("root-entity", null, null, context)),
                _ => throw new ArgumentOutOfRangeException(nameof(operation))
            };
        }

        private static CloudHealthClient CreateClient(MockTransport transport, TokenCredential credential = null)
        {
            var options = new CloudHealthClientOptions
            {
                Transport = transport
            };
            options.Retry.MaxRetries = 0;
            return new CloudHealthClient(s_endpoint, credential ?? new MockCredential(), options);
        }

        private static async Task<List<Page<T>>> CollectPagesAsync<T>(
            Pageable<T> syncPages,
            AsyncPageable<T> asyncPages,
            bool isAsync,
            string continuationToken = null)
        {
            var pages = new List<Page<T>>();
            if (isAsync)
            {
                await foreach (Page<T> page in asyncPages.AsPages(continuationToken))
                {
                    pages.Add(page);
                }
            }
            else
            {
                pages.AddRange(syncPages.AsPages(continuationToken));
            }

            return pages;
        }
    }
}
