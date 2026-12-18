// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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

        [Test]
        public void OperationIdReadsEachSelectedPropertyOfACachedMonitorResponse()
        {
            var (operation, _, _) = Start("{}", "Operation-Location", "https://test/jobs/path-id/status");
            using var monitorResponse = new MockResponse(200);
            monitorResponse.SetContent("""{"id":"first","details":{"id":"second"}}""");

            for (int i = 0; i < 2; i++)
            {
                Assert.AreEqual("first", ProtocolOperationHelpers.GetOperationId(operation, monitorResponse, ["id"], null, null, null));
                Assert.AreEqual("second", ProtocolOperationHelpers.GetOperationId(operation, monitorResponse, ["details", "id"], null, null, null));
            }
        }

        // Azure.Core polls Operation-Location first, so a selected Location link's monitor isn't the one polled.
        [TestCase("Operation-Location", "body-id")]
        [TestCase("Location", "NOT_SET")]
        public void OperationIdIgnoresMonitorBodyFromAnotherPollingLink(string selectedHeader, string expected)
        {
            using var initial = new MockResponse(202);
            initial.AddHeader("Operation-Location", "https://test/jobs/job/status");
            initial.AddHeader("Location", "https://test/jobs/job/status");
            var pipeline = new HttpPipeline(new MockTransport(initial), default);
            using var message = pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Post;
            message.Request.Uri.Reset(new Uri("https://test/jobs"));
            var operation = ProtocolOperationHelpers.ProcessMessageWithMonitor<BinaryData, Operation<BinaryData>>(
                pipeline, message, new ClientDiagnostics(ClientOptions.Default), "test", OperationFinalStateVia.OperationLocation,
                null, WaitUntil.Started, response => response.Content, (inner, _) => inner);
            using var monitorResponse = new MockResponse(200);
            monitorResponse.SetContent("""{"id":"body-id"}""");

            Assert.AreEqual(expected, ProtocolOperationHelpers.GetOperationId(
                operation, monitorResponse, ["id"], selectedHeader, JobPath, "jobId"));
        }

        [TestCase("Operation-Location", "Operation-Location", "job")]
        [TestCase("Operation-Location", "operation-location", "job")]
        [TestCase("Operation-Location", "Azure-AsyncOperation", "NOT_SET")]
        [TestCase("Operation-Location", null, "NOT_SET")]
        [TestCase("Operation-Location", "Custom-Link", "NOT_SET")]
        [TestCase("Azure-AsyncOperation", "Azure-AsyncOperation", "job")]
        [TestCase("Location", "Location", "job")]
        [TestCase(null, null, "NOT_SET")]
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
        [TestCase("/jobs-{+jobId}/status", "/base/jobs-a/b/status", "a/b")]
        [TestCase("/jobs/{jobId}/status", "/jobs/a/b%2Fc/status", "NOT_SET")]
        // Without the endpoint's path, a reserved value that could start at more than one position is ambiguous.
        [TestCase("/jobs/{+jobId}/status", "/jobs/acme/jobs/op/status", "NOT_SET")]
        [TestCase("/files/{+path}/content", "/x/files/a/files/b/content", "NOT_SET")]
        [TestCase("/{+path}", "/a/b/c", "NOT_SET")]
        [TestCase("/{+path}", "/abc", "abc")]
        // Other placeholders match any text within their segment, but not the selected parameter's segment or a '/'.
        [TestCase("/jobs{region}/{id}/status", "/jobs.west/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobs;region=west/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobswest/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobs/abc/status", "abc")]
        [TestCase("/jobs{region}/{id}/status", "/jobs/west/abc/status", "NOT_SET")]
        [TestCase("/jobs/{id}/status{region}", "/jobs/abc/statuswest", "abc")]
        [TestCase("/jobs/{id}/status{region}", "/jobs/abc/status/west", "NOT_SET")]
        [TestCase("/models/{modelId}/results/{id}", "/models/m1/results/abc", "abc")]
        [TestCase("/jobs/{region}{id}", "/jobs/westabc", "NOT_SET")]
        // The literal text around and between other placeholders must match.
        [TestCase("/v1/jobs-{region}/{id}/status", "/v1/jobs-west/abc/status", "abc")]
        [TestCase("/v1/jobs-{region}/{id}/status", "/v1/workflows/abc/status", "NOT_SET")]
        [TestCase("/jobs/{id}/status{region}", "/jobs/abc/other", "NOT_SET")]
        [TestCase("/jobs/{a}-x-{b}/{id}", "/jobs/1-x-2/abc", "abc")]
        [TestCase("/jobs/{a}-x-{b}/{id}", "/jobs/-x-/abc", "abc")]
        [TestCase("/jobs/{a}-x-{b}/{id}", "/jobs/1-y-2/abc", "NOT_SET")]
        [TestCase("/jobs/{a}-x-{b}.json/{id}", "/jobs/1-x.json/abc", "NOT_SET")]
        // Route shapes and URI normalization.
        [TestCase("/jobs/{jobId}/status/", "/jobs/abc/status/", "abc")]
        [TestCase("jobs/{jobId}", "/base/jobs/abc", "abc")]
        [TestCase("/jobs/{jobId}/copies/{jobId}", "/jobs/abc/copies/def", "abc")]
        [TestCase("/jobs/{jobId}/status", "/jobs/jobs/abc/status", "abc")]
        [TestCase("/models/{modelId}:analyze/results/{id}", "/models/m1:analyze/results/abc", "abc")]
        [TestCase("/models/{modelId}:analyze/results/{id}", "/models/m1:cancel/results/abc", "NOT_SET")]
        [TestCase("/jobs/{jobId}/status", "/jobs/x/../abc/status", "abc")]
        [TestCase("/jobs/{jobId}/status", "/jobs/./status", "NOT_SET")]
        [TestCase("/jobs/{jobId}/status", "/jobs/%61bc/status", "abc")]
        [TestCase("/jobs/{jobId}/status", "/Jobs/abc/status", "NOT_SET")]
        public void OperationIdMatchesPollingRoute(string route, string path, string expected)
        {
            var parameter = route.Contains("jobId") ? "jobId" : route.Contains("{+path}") ? "path" : "id";
            var (operation, monitor, _) = Start("{}", "Operation-Location", "https://test" + path + "?api-version=1");

            Assert.AreEqual(expected, ProtocolOperationHelpers.GetOperationId(
                operation, monitor(), null, "Operation-Location", route, parameter));
        }

        [TestCaseSource(nameof(ExpandedRouteCases))]
        public void OperationIdReadsExpandedPollingRoute(string route, string pollingUri, string expected)
        {
            var (operation, monitor, _) = Start("{}", "Operation-Location", pollingUri + "?api-version=1");

            Assert.AreEqual(expected, ProtocolOperationHelpers.GetOperationId(
                operation, monitor(), null, "Operation-Location", route, "jobId"));
        }

        // Polling URIs built by RFC 6570 expansion of the selected parameter, which GetOperationId must read back.
        private static IEnumerable<TestCaseData> ExpandedRouteCases()
        {
            // "@" marks the selected parameter; other placeholders are filled with fixed values.
            string[] shapes = ["/jobs/@", "/jobs/@/status", "/@", "/jobs@/status", "/jobs/job-@.json", "/models/{modelId}/jobs/@/results/{resultId}"];
            string[] prefixes = ["", "/language", "/base/v1/x"];
            string[] values =
            [
                "abc", "a b", "a/b", "a;b", "a.b", "a=b", "a%b", "a+b", "a:b@c", "a,b&c", "(a)!*$'", "_~-.", "a?b", "a#b",
                "\u00FC\u00E9", "\U0001F600", string.Concat(Enumerable.Repeat("seg/", 50)) + "end"
            ];
            foreach (string expansion in new[] { "", "+", ".", "/", ";" })
            {
                foreach (string shape in shapes)
                {
                    foreach (string prefix in prefixes)
                    {
                        foreach (string value in values)
                        {
                            // A reserved expansion leaves '?' and '#' unencoded, so they end the path.
                            if (expansion == "+" && (value.Contains("?") || value.Contains("#")))
                            {
                                continue;
                            }
                            // A reserved value at the route root can't be told apart from the endpoint's segments, so it is ambiguous.
                            if (expansion == "+" && shape == "/@" && (prefix.Length > 0 || value.Contains("/")))
                            {
                                continue;
                            }
                            string route = shape.Replace("@", "{" + expansion + "jobId}");
                            string path = shape.Replace("{modelId}", "m1").Replace("{resultId}", "r1").Replace("@", Expand(expansion, "jobId", value));
                            yield return new TestCaseData(route, "https://test" + prefix + path, value)
                                .SetArgDisplayNames(route, prefix, value.Length > 20 ? "long" : value);
                        }
                    }
                }
            }
        }

        private static string Expand(string expansion, string name, string value)
        {
            string encoded = Encode(value, allowReserved: expansion == "+");
            return expansion switch
            {
                "." or "/" => expansion + encoded,
                ";" => value.Length == 0 ? ";" + name : ";" + name + "=" + encoded,
                _ => encoded
            };
        }

        private static string Encode(string value, bool allowReserved)
        {
            var builder = new StringBuilder();
            foreach (byte b in Encoding.UTF8.GetBytes(value))
            {
                char c = (char)b;
                bool unreserved = b < 0x80 && (char.IsLetterOrDigit(c) || "-._~".IndexOf(c) >= 0);
                bool reserved = b < 0x80 && ":/?#[]@!$&'()*+,;=".IndexOf(c) >= 0;
                builder.Append(unreserved || (allowReserved && reserved) ? c.ToString() : "%" + b.ToString("X2"));
            }
            return builder.ToString();
        }

        [Test]
        public void OperationIdNeverThrowsForMalformedRoutesOrPaths()
        {
            string[] routes =
            [
                "", "/", "{", "}", "{jobId", "jobId}", "{{jobId}}", "{jobId}", "/{jobId}{jobId}", "/jobs/{jobId}/{jobId}", "{+jobId}", "{.jobId}",
                "{/jobId}", "{;jobId}", "{#jobId}", "?{jobId}", "/jobs/{jobId}?x={y}", "//{jobId}//", "/a/b/c/d/e/f/{+jobId}/g", "/{jobId}.{jobId}"
            ];
            string[] paths = ["/", "//", "///", "/jobs", "/jobs/", "/a/b/c", "/jobs/abc/status", "/;jobId", "/.x", "/%", "/%2", "/%zz", "/" + new string('/', 50)];
            foreach (string route in routes)
            {
                foreach (string path in paths)
                {
                    var (operation, monitor, _) = Start("{}", "Operation-Location", "https://test" + path);
                    string id = null;
                    Assert.DoesNotThrow(() => id = ProtocolOperationHelpers.GetOperationId(
                        operation, monitor(), null, "Operation-Location", route, "jobId"), $"{route} {path}");
                    Assert.IsNotNull(id, $"{route} {path}");
                }
            }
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

        // A Location-polled DELETE completes with a bodiless 204, which must not replace the monitor that carried the ID.
        [TestCase(true)]
        [TestCase(false)]
        public async Task ProcessMessageWithMonitorKeepsMonitorAcrossNoContentCompletion(bool isAsync)
        {
            using var initial = new MockResponse(202);
            initial.AddHeader("Location", "https://test/jobs/job");
            using var running = new MockResponse(202);
            running.SetContent("""{"id":"job"}""");
            using var completed = new MockResponse(204);
            var transport = new MockTransport(initial, running, completed);
            var pipeline = new HttpPipeline(transport, default);
            using var message = pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Delete;
            message.Request.Uri.Reset(new Uri("https://test/jobs/job"));
            Func<Response> monitor = null;
            Func<Operation<VoidValue>, Func<Response>, Operation<VoidValue>> createOperation = (inner, getMonitor) =>
            {
                monitor = getMonitor;
                return inner;
            };
            var diagnostics = new ClientDiagnostics(ClientOptions.Default);
            var operation = isAsync
                ? await ProtocolOperationHelpers.ProcessMessageWithMonitorAsync(
                    pipeline, message, diagnostics, "test", OperationFinalStateVia.Location, null,
                    WaitUntil.Completed, _ => new VoidValue(), createOperation)
                : ProtocolOperationHelpers.ProcessMessageWithMonitor(
                    pipeline, message, diagnostics, "test", OperationFinalStateVia.Location, null,
                    WaitUntil.Completed, _ => new VoidValue(), createOperation);

            Assert.IsTrue(operation.HasCompleted);
            Assert.AreEqual(3, transport.Requests.Count);
            Assert.AreEqual("job", ProtocolOperationHelpers.GetOperationId(operation, monitor(), ["id"], "Location", null, null));
        }

        // Operations without a monitor callback, such as every LRO that doesn't select an operation ID, must not inspect poll bodies.
        [Test]
        public void ProcessMessageWithoutMonitorDoesNotReadPollBodyLength()
        {
            using var initial = new MockResponse(202);
            initial.AddHeader("Location", "https://test/jobs/job");
            using var completed = new MockResponse(200);
            completed.ContentStream = new UnknownLengthStream();
            var transport = new MockTransport(initial, completed);
            var pipeline = new HttpPipeline(transport, default);
            using var message = pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Post;
            message.Request.Uri.Reset(new Uri("https://test/jobs"));

            var operation = ProtocolOperationHelpers.ProcessMessageWithoutResponseValue(
                pipeline, message, new ClientDiagnostics(ClientOptions.Default), "test", OperationFinalStateVia.Location, null, WaitUntil.Completed);

            Assert.IsTrue(operation.HasCompleted);
            Assert.AreEqual(2, transport.Requests.Count);
        }

        // A seekable stream that can't report its length.
        private sealed class UnknownLengthStream : MemoryStream
        {
            public override long Length => throw new NotSupportedException();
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
