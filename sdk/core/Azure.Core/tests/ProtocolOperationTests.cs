// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Core.Tests
{
    public class ProtocolOperationTests
    {
        private const string JobPath = "/jobs/{jobId}/status";

        [TestCase("""{"details":{"wire_id":"body-id"}}""", "body-id")]
        [TestCase("""{"details":{}}""", "path/id")]
        [TestCase("""{"details":{"wire_id":42}}""", "path/id")]
        [TestCase("not json", "path/id")]
        public void OperationIdPrefersMonitorBodyThenPollingUri(string body, string expected)
        {
            var (operation, _, _) = Start("{}", "Operation-Location", "https://test/base/jobs/path%2Fid/status?api-version=1");
            using var monitorResponse = new MockResponse(200);
            monitorResponse.SetContent(body);

            Assert.AreEqual(expected, ProtocolOperationHelpers.GetOperationId(
                operation, monitorResponse, ["details", "wire_id"], "Operation-Location", JobPath, "jobId"));
            Assert.AreEqual(body.Contains("body-id") ? "body-id" : "NOT_SET", ProtocolOperationHelpers.GetOperationId(
                operation, monitorResponse, ["details", "wire_id"], null, null, null));
        }

        [Test]
        public void OperationIdReadsMonitorBodyFromUnbufferedSeekableStream()
        {
            var (operation, _, _) = Start("{}", "Operation-Location", "https://test/jobs/path-id/status");
            using var monitorResponse = new MockResponse(200);
            // The pipeline does not buffer a seekable stream into a MemoryStream, so Response.Content would throw.
            monitorResponse.ContentStream = new BufferedStream(new MemoryStream(Encoding.UTF8.GetBytes("""{"id":"body-id"}""")));
            monitorResponse.ContentStream.Position = 3;

            Assert.AreEqual("body-id", ProtocolOperationHelpers.GetOperationId(
                operation, monitorResponse, ["id"], "Operation-Location", JobPath, "jobId"));
            Assert.AreEqual(3, monitorResponse.ContentStream.Position);
        }

        [TestCase("Operation-Location", "Operation-Location", "job")]
        [TestCase("Operation-Location", "operation-location", "job")]
        [TestCase("Operation-Location", "Azure-AsyncOperation", "NOT_SET")]
        [TestCase("Operation-Location", null, "NOT_SET")]
        [TestCase("Operation-Location", "Custom-Link", "NOT_SET")]
        [TestCase("Azure-AsyncOperation", "Azure-AsyncOperation", "job")]
        [TestCase("Location", "Location", "job")]
        [TestCase(null, null, "job")]
        [TestCase(null, "Operation-Location", "NOT_SET")]
        public void OperationIdOnlyUsesSelectedPollingLink(string responseHeader, string selectedHeader, string expected)
        {
            var (operation, monitor, _) = Start("{}", responseHeader, "https://test/jobs/job/status", requestUri: "https://test/jobs/job/status");

            Assert.AreEqual(expected, ProtocolOperationHelpers.GetOperationId(
                operation, monitor(), null, selectedHeader, JobPath, "jobId"));
        }

        // Whole segments, including the endpoint's own leading segments.
        [TestCase("/jobs/{jobId}/status", "/jobs/abc/status", "abc")]
        [TestCase("/jobs/{jobId}", "/jobs/abc", "abc")]
        [TestCase("/jobs/{jobId}/status", "/language/v1/jobs/abc/status", "abc")]
        [TestCase("/jobs/{jobId}/status", "/jobs/a%20b/status", "a b")]
        [TestCase("/jobs/{jobId}/status", "/jobs/a%2Fb/status", "a/b")]
        [TestCase("/jobs/{jobId}/status?fixed=true", "/jobs/abc/status", "abc")]
        [TestCase("/jobs/{jobId}.json", "/jobs/abc.json", "abc")]
        [TestCase("/jobs-{jobId}/status", "/jobs-abc/status", "abc")]
        // Paths that do not match the route.
        [TestCase("/jobs/{jobId}/status", "/other/abc/status", "NOT_SET")]
        [TestCase("/jobs/{jobId}/status", "/jobs/abc/result", "NOT_SET")]
        [TestCase("/jobs/{jobId}/status", "/jobs/status", "NOT_SET")]
        [TestCase("/jobs/{jobId}/status", "/jobs/abc/status/", "NOT_SET")]
        [TestCase("/jobs/{jobId}/status", "/jobs/a/b/status", "NOT_SET")]
        [TestCase("/jobs/{jobId}/status", "/jobs//status", "NOT_SET")]
        [TestCase("/jobs/{jobId}.json", "/jobs/abc.xml", "NOT_SET")]
        [TestCase("/jobs/{otherId}/status", "/jobs/abc/status", "NOT_SET")]
        // Expansion operators of the selected parameter.
        [TestCase("/primitive{id}", "/primitive.a", ".a")]
        [TestCase("/primitive{.id}", "/primitive.a", "a")]
        [TestCase("/primitive{.id}", "/primitivea", "NOT_SET")]
        [TestCase("/primitive{;id}", "/primitive;id=a", "a")]
        [TestCase("/primitive{;id}", "/primitive;id=a%3Bb", "a;b")]
        [TestCase("/primitive{;id}", "/primitive;id", "")]
        [TestCase("/primitive{;id}", "/primitive;other=a", "NOT_SET")]
        [TestCase("/primitive{;id}", "/primitive;idx=a", "NOT_SET")]
        [TestCase("/primitive{;id}", "/primitive;id=a;other=b", "NOT_SET")]
        [TestCase("/primitive{/id}", "/primitive/a%20b", "a b")]
        [TestCase("/primitive{#id}", "/primitive", "NOT_SET")]
        // A reserved expansion can span segments.
        [TestCase("/jobs/{+jobId}/status", "/jobs/a/b%2Fc/status", "a/b/c")]
        [TestCase("/jobs/{+jobId}/status", "/base/jobs/a/b/status", "a/b")]
        [TestCase("/files/{+path}", "/files/a/b/c", "a/b/c")]
        [TestCase("/jobs/{jobId}/status", "/jobs/a/b%2Fc/status", "NOT_SET")]
        // Other placeholders can use any expansion, but must not share the selected parameter's segment.
        [TestCase("/jobs{region}/{id}/status", "/jobs/west/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobs.west/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobs;region=west/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobswest/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobs/abc/status", "abc")]
        [TestCase("/models/{modelId}/results/{id}", "/models/m1/results/abc", "abc")]
        [TestCase("/jobs/{region}{id}", "/jobs/westabc", "NOT_SET")]
        public void OperationIdMatchesPollingRoute(string route, string path, string expected)
        {
            var parameter = route.Contains("jobId") ? "jobId" : route.Contains("{+path}") ? "path" : "id";
            var (operation, monitor, _) = Start("{}", "Operation-Location", "https://test" + path + "?api-version=1");

            Assert.AreEqual(expected, ProtocolOperationHelpers.GetOperationId(
                operation, monitor(), null, "Operation-Location", route, parameter));
        }

        [Test]
        public async Task ProcessMessageWithMonitorAsyncCreatesWaitForCompletionScope()
        {
            using var testListener = new ClientDiagnosticListener("Azure.Core.TestFramework");
            using var initial = new MockResponse(202);
            initial.AddHeader("Operation-Location", "https://test/jobs/job/status");
            using var completed = new MockResponse(200);
            completed.SetContent("""{"status":"Succeeded"}""");
            var pipeline = new HttpPipeline(new MockTransport(initial, completed), default);
            using var message = pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Post;
            message.Request.Uri.Reset(new Uri("https://test/jobs"));

            await ProtocolOperationHelpers.ProcessMessageWithMonitorAsync<BinaryData, Operation<BinaryData>>(
                pipeline, message, new ClientDiagnostics(new TestClientOptions()), "TestClient.Start", OperationFinalStateVia.OperationLocation,
                null, WaitUntil.Completed, response => response.Content, (inner, _) => inner);

            testListener.AssertScope("TestClient.Start.WaitForCompletion");
        }

        [TestCase(true, WaitUntil.Started)]
        [TestCase(false, WaitUntil.Started)]
        [TestCase(true, WaitUntil.Completed)]
        [TestCase(false, WaitUntil.Completed)]
        public async Task ProcessMessageWithMonitorTracksLatestMonitorAndPollsCompleteUrl(bool isAsync, WaitUntil waitUntil)
        {
            const string pollingUri = "https://test/jobs/job/status?api-version=1&opaque=retained";
            using var initial = new MockResponse(202);
            initial.AddHeader("Operation-Location", pollingUri);
            initial.SetContent("""{"id":"initial"}""");
            using var completed = new MockResponse(200);
            completed.SetContent("""{"status":"Succeeded","id":"latest"}""");
            var transport = new MockTransport(initial, completed);
            var pipeline = new HttpPipeline(transport, default);
            using var message = pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Post;
            message.Request.Uri.Reset(new Uri("https://test/jobs"));
            Func<Response> monitor = null;
            Func<Operation<BinaryData>, Func<Response>, Operation<BinaryData>> createOperation = (inner, getMonitor) =>
            {
                monitor = getMonitor;
                return inner;
            };
            var diagnostics = new ClientDiagnostics(ClientOptions.Default);
            var operation = isAsync
                ? await ProtocolOperationHelpers.ProcessMessageWithMonitorAsync(
                    pipeline, message, diagnostics, "test", OperationFinalStateVia.OperationLocation, null,
                    waitUntil, response => response.Content, createOperation)
                : ProtocolOperationHelpers.ProcessMessageWithMonitor(
                    pipeline, message, diagnostics, "test", OperationFinalStateVia.OperationLocation, null,
                    waitUntil, response => response.Content, createOperation);

            Assert.AreEqual(waitUntil == WaitUntil.Completed, operation.HasCompleted);
            // The initial response body also has "id", but it is not a status-monitor response.
            Assert.AreEqual(waitUntil == WaitUntil.Completed ? "latest" : "NOT_SET",
                ProtocolOperationHelpers.GetOperationId(operation, monitor(), ["id"], null, null, null));
            Assert.AreEqual("job", ProtocolOperationHelpers.GetOperationId(
                operation, null, null, "Operation-Location", JobPath, "jobId"));
            Assert.AreEqual(waitUntil == WaitUntil.Completed ? 2 : 1, transport.Requests.Count);
            if (waitUntil == WaitUntil.Completed)
            {
                Assert.AreEqual(pollingUri, transport.Requests[1].Uri.ToUri().AbsoluteUri);
            }
        }

        private static (Operation<BinaryData> Operation, Func<Response> Monitor, MockTransport Transport) Start(
            string body, string header, string pollingUri, string requestUri = "https://test/jobs")
        {
            var initial = new MockResponse(202);
            if (header is not null)
            {
                initial.AddHeader(header, pollingUri);
            }
            initial.SetContent(body);
            var transport = new MockTransport(initial);
            var pipeline = new HttpPipeline(transport, default);
            var message = pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Post;
            message.Request.Uri.Reset(new Uri(requestUri));
            Func<Response> monitor = null;
            var operation = ProtocolOperationHelpers.ProcessMessageWithMonitor<BinaryData, Operation<BinaryData>>(
                pipeline, message, new ClientDiagnostics(ClientOptions.Default), "test", OperationFinalStateVia.OperationLocation,
                null, WaitUntil.Started, response => response.Content, (inner, getMonitor) =>
                {
                    monitor = getMonitor;
                    return inner;
                });
            return (operation, monitor, transport);
        }

        [Test]
        public void GetRehydrationToken()
        {
            const string OperationId = "oper-ati-oni-d00";
            const string RequestUri = "https://www.example.com/request";
            const string LocationUri = $"https://www.example.com/{OperationId}";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport();
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));
            response.AddHeader("Location", LocationUri);

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();

            Assert.True(token.HasValue);
            Assert.AreEqual(OperationId, token.Value.Id);
            Assert.AreEqual(NextLinkOperationImplementation.RehydrationTokenVersion, token.Value.Version);
            Assert.AreEqual("Location", token.Value.HeaderSource);
            Assert.AreEqual(LocationUri, token.Value.NextRequestUri);
            Assert.AreEqual(RequestUri, token.Value.InitialUri);
            Assert.AreEqual(RequestMethod.Post, token.Value.RequestMethod);
            Assert.AreEqual(LocationUri, token.Value.LastKnownLocation);
            Assert.AreEqual("Location", token.Value.FinalStateVia);
        }

        [Test]
        public void GetRehydrationTokenWithCompletedOperation()
        {
            const string RequestUri = "https://www.example.com/request";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport();
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();

            Assert.True(token.HasValue);
            Assert.AreEqual("NOT_SET", token.Value.Id);
            Assert.AreEqual(NextLinkOperationImplementation.RehydrationTokenVersion, token.Value.Version);
            Assert.AreEqual("None", token.Value.HeaderSource);
            Assert.AreEqual(RequestUri, token.Value.NextRequestUri);
            Assert.AreEqual(RequestUri, token.Value.InitialUri);
            Assert.AreEqual(RequestMethod.Post, token.Value.RequestMethod);
            Assert.Null(token.Value.LastKnownLocation);
            Assert.AreEqual("Location", token.Value.FinalStateVia);
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";
            const string LocationUri = "https://www.example.com/oper-ati-oni-d00";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));
            response.AddHeader("Location", LocationUri);

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            _ = isAsync
                ? await Operation.RehydrateAsync(pipeline, token.Value)
                : Operation.Rehydrate(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(LocationUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationWithCompletedOperationCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);

            request.Uri.Reset(new Uri(RequestUri));

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            _ = isAsync
                ? await Operation.RehydrateAsync(pipeline, token.Value)
                : Operation.Rehydrate(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(RequestUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationOfTCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";
            const string LocationUri = "https://www.example.com/oper-ati-oni-d00";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);
            using var responseContentStream = new MemoryStream(Encoding.UTF8.GetBytes("""
                {
                    "IntValue": 1,
                    "StringValue": "one"
                }
                """));

            request.Uri.Reset(new Uri(RequestUri));
            response.AddHeader("Location", LocationUri);
            response.ContentStream = responseContentStream;

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            var rehydrationOperation = isAsync
                ? await Operation.RehydrateAsync<MockJsonModel>(pipeline, token.Value)
                : Operation.Rehydrate<MockJsonModel>(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(LocationUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);

            Assert.True(rehydrationOperation.HasValue);
            Assert.AreEqual(rehydrationOperation.Value.IntValue, 1);
            Assert.AreEqual(rehydrationOperation.Value.StringValue, "one");
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RehydrationOperationOfTWithCompletedOperationCanPoll(bool isAsync)
        {
            const string RequestUri = "https://www.example.com/request";

            using var request = new MockRequest() { Method = RequestMethod.Post };
            using var response = new MockResponse(200);
            var transport = new MockTransport(response);
            var pipeline = new HttpPipeline(transport);
            using var responseContentStream = new MemoryStream(Encoding.UTF8.GetBytes("""
                {
                    "IntValue": 1,
                    "StringValue": "one"
                }
                """));

            request.Uri.Reset(new Uri(RequestUri));
            response.ContentStream = responseContentStream;

            var operation = new ProtocolOperation<MockJsonModel>(null, pipeline, request, response, OperationFinalStateVia.Location, null, null);
            var token = operation.GetRehydrationToken();
            var rehydrationOperation = isAsync
                ? await Operation.RehydrateAsync<MockJsonModel>(pipeline, token.Value)
                : Operation.Rehydrate<MockJsonModel>(pipeline, token.Value);
            var rehydrationUpdateRequest = transport.SingleRequest;

            Assert.AreEqual(RequestUri, rehydrationUpdateRequest.Uri.ToString());
            Assert.AreEqual(RequestMethod.Get, rehydrationUpdateRequest.Method);

            Assert.True(rehydrationOperation.HasValue);
            Assert.AreEqual(rehydrationOperation.Value.IntValue, 1);
            Assert.AreEqual(rehydrationOperation.Value.StringValue, "one");
        }
    }
}
