// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.Tracing;
using System.Threading.Tasks;
using Azure.Core.Diagnostics;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Core.Tests
{
    public class RedirectPolicyTests : SyncAsyncPolicyTestBase
    {
        public RedirectPolicyTests(bool isAsync) : base(isAsync)
        {
        }

        [TestCaseSource(nameof(RedirectStatusCodes))]
        [NonParallelizable]
        public async Task UsesLocationResponseHeaderAsNewRequestUri(int code)
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var fistResponse = new MockResponse(code).AddHeader("Location", "https://new.host/");
            var mockTransport = new MockTransport(
                fistResponse,
                new MockResponse(200));

            var response = await SendRequestAsync(mockTransport, messageAction: message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(new Uri("https://example.com/"));
            }, RedirectPolicy.Shared);

            Assert.AreEqual(200, response.Status);
            Assert.AreEqual(2, mockTransport.Requests.Count);
            Assert.AreEqual("https://new.host/", mockTransport.Requests[1].Uri.ToString());
            Assert.True(fistResponse.IsDisposed);

            var e = testListener.SingleEventById(20);

            Assert.AreEqual(EventLevel.Verbose, e.Level);
            Assert.AreEqual("RequestRedirect", e.EventName);
            Assert.AreEqual(mockTransport.Requests[0].ClientRequestId, e.GetProperty<string>("requestId"));
            Assert.AreEqual("https://example.com/", e.GetProperty<string>("from"));
            Assert.AreEqual("https://new.host/", e.GetProperty<string>("to"));
            Assert.AreEqual(code, e.GetProperty<int>("status"));
        }

        [TestCaseSource(nameof(RedirectStatusCodes))]
        public async Task UsesRelativeLocationResponseHeaderAsNewRequestUri(int code)
        {
            var fistResponse = new MockResponse(code).AddHeader("Location", "/uploads/");
            var mockTransport = new MockTransport(
                fistResponse,
                new MockResponse(200));

            var response = await SendRequestAsync(mockTransport, messageAction: message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(new Uri("https://example.com/"));
            }, RedirectPolicy.Shared);

            Assert.AreEqual(200, response.Status);
            Assert.AreEqual(2, mockTransport.Requests.Count);
            Assert.AreEqual("https://example.com/uploads/", mockTransport.Requests[1].Uri.ToString());
        }

        [TestCaseSource(nameof(RedirectStatusCodesOldMethodsNewMethods))]
        public async Task ChangesMethodWhenRequired(int code, string oldMethod, string newMethod)
        {
            var mockTransport = new MockTransport(
                new MockResponse(code).AddHeader("Location", "https://new.host/"),
                new MockResponse(200));

            await SendRequestAsync(mockTransport, message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(new Uri("http://example.com/"));
                message.Request.Method = new RequestMethod(oldMethod);
            }, RedirectPolicy.Shared);

            Assert.AreEqual(2, mockTransport.Requests.Count);
            Assert.AreEqual("https://new.host/", mockTransport.Requests[1].Uri.ToString());
            Assert.AreEqual(newMethod, mockTransport.Requests[1].Method.ToString());
        }

        [Test]
        [NonParallelizable]
        public async Task ReturnsOnMaxRedirects()
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var mockTransport = new MockTransport(_ =>
                new MockResponse(300).AddHeader("Location", "https://new.host/"));

            var response = await SendRequestAsync(mockTransport, messageAction: message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(new Uri("https://example.com/"));
            }, RedirectPolicy.Shared);

            Assert.AreEqual(300, response.Status);
            Assert.AreEqual(51, mockTransport.Requests.Count);
            Assert.AreEqual("https://new.host/", mockTransport.Requests[1].Uri.ToString());

            var e = testListener.SingleEventById(22);

            Assert.AreEqual(EventLevel.Warning, e.Level);
            Assert.AreEqual("RequestRedirectCountExceeded", e.EventName);
            Assert.AreEqual(mockTransport.Requests[0].ClientRequestId, e.GetProperty<string>("requestId"));
            Assert.AreEqual("https://new.host/", e.GetProperty<string>("from"));
            Assert.AreEqual("https://new.host/", e.GetProperty<string>("to"));
        }

        [Test]
        [NonParallelizable]
        public async Task BlocksUnsafeRedirect()
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var mockTransport = new MockTransport(_ =>
                new MockResponse(300).AddHeader("Location", "http://new.host/"));

            var response = await SendRequestAsync(mockTransport, messageAction: message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(new Uri("https://example.com/"));
            }, RedirectPolicy.Shared);

            Assert.AreEqual(300, response.Status);
            Assert.AreEqual(1, mockTransport.Requests.Count);

            var e = testListener.SingleEventById(21);

            Assert.AreEqual(EventLevel.Warning, e.Level);
            Assert.AreEqual("RequestRedirectBlocked", e.EventName);
            Assert.AreEqual(mockTransport.Requests[0].ClientRequestId, e.GetProperty<string>("requestId"));
            Assert.AreEqual("https://example.com/", e.GetProperty<string>("from"));
            Assert.AreEqual("http://new.host/", e.GetProperty<string>("to"));
        }

        [Test]
        [NonParallelizable]
        public async Task RequestRedirectEventSanitizesUrls()
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var redirectResponse = new MockResponse(302).AddHeader("Location", "https://new.host/?api-version=2021&token=secret");
            var otherClientSanitizer = new HttpMessageSanitizer(new[] { "api-version", "token", "sig" }, Array.Empty<string>());
            redirectResponse.Sanitizer = otherClientSanitizer;
            var mockTransport = new MockTransport(new MockResponse(200));

            var requestUri = new Uri("https://example.com/?api-version=2020&sig=secret");
            var sanitizer = new HttpMessageSanitizer(new[] { "api-version" }, Array.Empty<string>());
            var pipeline = new HttpPipeline(
                mockTransport,
                new HttpPipelinePolicy[]
                {
                    new RedirectPolicy(false, sanitizer),
                    new CachedResponsePolicy(1, () => redirectResponse)
                });
            string requestId = string.Empty;
            var response = await SendRequestAsync(pipeline, message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(requestUri);
                requestId = message.Request.ClientRequestId;
            });

            Assert.AreEqual(200, response.Status);
            Assert.AreEqual(1, mockTransport.Requests.Count);

            var e = testListener.SingleEventById(20);

            Assert.AreEqual("RequestRedirect", e.EventName);
            Assert.AreEqual(requestId, e.GetProperty<string>("requestId"));
            Assert.AreEqual("https://example.com/?api-version=2020&sig=REDACTED", e.GetProperty<string>("from"));
            Assert.AreEqual("https://new.host/?api-version=2021&token=REDACTED", e.GetProperty<string>("to"));
        }

        [Test]
        [NonParallelizable]
        public async Task RequestRedirectCountExceededEventSanitizesUrls()
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var sanitizer = new HttpMessageSanitizer(new[] { "api-version" }, Array.Empty<string>());
            var otherClientSanitizer = new HttpMessageSanitizer(new[] { "api-version", "token", "sig" }, Array.Empty<string>());
            var mockTransport = new MockTransport(new MockResponse(200));

            var requestUri = new Uri("https://example.com/?api-version=2020&sig=secret");
            var pipeline = new HttpPipeline(
                mockTransport,
                new HttpPipelinePolicy[]
                {
                    new RedirectPolicy(false, sanitizer),
                    new CachedResponsePolicy(51, () =>
                    {
                        var cachedResponse = new MockResponse(300).AddHeader("Location", "https://new.host/?api-version=2021&token=secret");
                        cachedResponse.Sanitizer = otherClientSanitizer;
                        return cachedResponse;
                    })
                });
            string requestId = string.Empty;
            var response = await SendRequestAsync(pipeline, message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(requestUri);
                requestId = message.Request.ClientRequestId;
            });

            Assert.AreEqual(300, response.Status);
            Assert.AreEqual(0, mockTransport.Requests.Count);

            var e = testListener.SingleEventById(22);

            Assert.AreEqual("RequestRedirectCountExceeded", e.EventName);
            Assert.AreEqual(requestId, e.GetProperty<string>("requestId"));
            Assert.AreEqual("https://new.host/?api-version=2021&token=REDACTED", e.GetProperty<string>("from"));
            Assert.AreEqual("https://new.host/?api-version=2021&token=REDACTED", e.GetProperty<string>("to"));
        }

        [Test]
        [NonParallelizable]
        public async Task RequestRedirectBlockedEventSanitizesUrls()
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var sanitizer = new HttpMessageSanitizer(new[] { "api-version" }, Array.Empty<string>());
            var otherClientSanitizer = new HttpMessageSanitizer(new[] { "api-version", "token", "sig" }, Array.Empty<string>());
            var cachedResponse = new MockResponse(300).AddHeader("Location", "http://new.host/?api-version=2021&token=secret");
            cachedResponse.Sanitizer = otherClientSanitizer;
            var mockTransport = new MockTransport(new MockResponse(200));

            var requestUri = new Uri("https://example.com/?api-version=2020&sig=secret");
            var pipeline = new HttpPipeline(
                mockTransport,
                new HttpPipelinePolicy[]
                {
                    new RedirectPolicy(false, sanitizer),
                    new CachedResponsePolicy(1, () => cachedResponse)
                });
            string requestId = string.Empty;
            var response = await SendRequestAsync(pipeline, message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(requestUri);
                requestId = message.Request.ClientRequestId;
            });

            Assert.AreEqual(300, response.Status);
            Assert.AreEqual(0, mockTransport.Requests.Count);

            var e = testListener.SingleEventById(21);

            Assert.AreEqual("RequestRedirectBlocked", e.EventName);
            Assert.AreEqual(requestId, e.GetProperty<string>("requestId"));
            Assert.AreEqual("https://example.com/?api-version=2020&sig=REDACTED", e.GetProperty<string>("from"));
            Assert.AreEqual("http://new.host/?api-version=2021&token=REDACTED", e.GetProperty<string>("to"));
        }

        [TestCase(20, "https://new.host/?%61pi-version=encoded-secret&api-version=2021", "https://new.host/")]
        [TestCase(20, "/next?%61pi-version=encoded-secret&api-version=2021", "https://example.com/next")]
        [TestCase(20, "//new.host/?%61pi-version=encoded-secret&api-version=2021", "https://new.host/")]
        [TestCase(21, "http://new.host/?%61pi-version=encoded-secret&api-version=2021", "http://new.host/")]
        [TestCase(22, "https://new.host/?%61pi-version=encoded-secret&api-version=2021", "https://new.host/")]
        [TestCase(22, "/next?%61pi-version=encoded-secret&api-version=2021", "https://example.com/next")]
        [NonParallelizable]
        public async Task RedirectEventsSanitizeEncodedTargetQueryNames(int eventId, string location, string expectedTarget)
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var sanitizer = new HttpMessageSanitizer(new[] { "api-version" }, Array.Empty<string>());
            int responseCount = eventId == 22 ? 51 : 1;
            var mockTransport = new MockTransport(new MockResponse(200));
            var pipeline = new HttpPipeline(mockTransport, new HttpPipelinePolicy[]
            {
                new RedirectPolicy(true, sanitizer),
                new CachedResponsePolicy(responseCount, () => new MockResponse(302).AddHeader("Location", location))
            });

            var response = await SendRequestAsync(pipeline, message =>
                message.Request.Uri.Reset(new Uri("https://example.com/start#original")));

            Assert.AreEqual(eventId == 20 ? 200 : 302, response.Status);
            Assert.AreEqual(eventId == 20 ? 1 : 0, mockTransport.Requests.Count);
            if (eventId == 20)
            {
                Assert.AreEqual("original", mockTransport.Requests[0].Uri.ToUri().Fragment.TrimStart('#'));
                Assert.AreEqual(new Uri(new Uri("https://example.com/start"), location).Query, mockTransport.Requests[0].Uri.ToUri().Query);
            }

            var e = testListener.SingleEventById(eventId);
            Assert.AreEqual(expectedTarget + "?api-version=REDACTED&api-version=2021#original", e.GetProperty<string>("to"));
        }

        [Test]
        [NonParallelizable]
        public async Task RedirectEventSanitizesInheritedEncodedQueryName()
        {
            using var testListener = new TestEventListener();
            testListener.EnableEvents(AzureCoreEventSource.Singleton, EventLevel.Verbose);

            var mockTransport = new MockTransport(
                new MockResponse(302).AddHeader("Location", "#redirect"),
                new MockResponse(200));
            var sanitizer = new HttpMessageSanitizer(new[] { "api-version" }, Array.Empty<string>());

            await SendRequestAsync(mockTransport, message =>
            {
                message.Request.Uri.Reset(new Uri("https://example.com/start"));
                message.Request.Uri.AppendQuery("%61pi-version", "encoded-secret");
            }, new RedirectPolicy(true, sanitizer));

            var e = testListener.SingleEventById(20);
            Assert.AreEqual("https://example.com/start?api-version=REDACTED#redirect", e.GetProperty<string>("to"));
        }

        [Test]
        public async Task RemovesAuthHeader()
        {
            var mockTransport = new MockTransport(
                new MockResponse(300)
                    .AddHeader("Location", "https://new.host/")
                    .AddHeader("Authorization", "secret value"),
                new MockResponse(200));

            var response = await SendRequestAsync(mockTransport, messageAction: message =>
            {
                RedirectPolicy.SetAllowAutoRedirect(message, true);
                message.Request.Uri.Reset(new Uri("https://example.com/"));
            }, RedirectPolicy.Shared);

            Assert.AreEqual(200, response.Status);
            Assert.AreEqual(2, mockTransport.Requests.Count);
            Assert.False(mockTransport.Requests[1].Headers.Contains("Authorization"));
        }

        [Test]
        [TestCase(true)]
        [TestCase(false)]
        public async Task RespectsCtorParameter(bool isClientRedirectEnabled)
        {
            var mockTransport = new MockTransport(
                new MockResponse(300)
                    .AddHeader("Location", "https://new.host/"),
                new MockResponse(200));

            var response = await SendRequestAsync(mockTransport, messageAction: message =>
            {
                message.Request.Uri.Reset(new Uri("https://example.com/"));
            }, new RedirectPolicy(isClientRedirectEnabled));

            if (isClientRedirectEnabled)
            {
                Assert.AreEqual(200, response.Status);
                Assert.AreEqual(2, mockTransport.Requests.Count);
            }
            else
            {
                Assert.AreEqual(300, response.Status);
                Assert.AreEqual(1, mockTransport.Requests.Count);
            }
        }

        [Test]
        public async Task SetAllowAutoRedirectTakesPrecedenceWhenSet(
            [Values(true, false)] bool isClientRedirectEnabled,
            [Values(true, false, null)] bool? setAllowAutoRedirect)
        {
            var mockTransport = new MockTransport(
                new MockResponse(300)
                    .AddHeader("Location", "https://new.host/"),
                new MockResponse(200));

            var response = await SendRequestAsync(mockTransport, messageAction: message =>
            {
                message.Request.Uri.Reset(new Uri("https://example.com/"));
                if (setAllowAutoRedirect.HasValue)
                {
                    RedirectPolicy.SetAllowAutoRedirect(message, setAllowAutoRedirect.Value);
                }
            }, new RedirectPolicy(isClientRedirectEnabled));

            if (setAllowAutoRedirect ?? false || (!setAllowAutoRedirect.HasValue && isClientRedirectEnabled))
            {
                Assert.AreEqual(200, response.Status);
                Assert.AreEqual(2, mockTransport.Requests.Count);
            }
            else
            {
                Assert.AreEqual(300, response.Status);
                Assert.AreEqual(1, mockTransport.Requests.Count);
            }
        }

        public static readonly object[][] RedirectStatusCodes = {
            new object[] { 300 },
            new object[] { 301 },
            new object[] { 302 },
            new object[] { 303 },
            new object[] { 307 },
            new object[] { 308 }
        };

        public static readonly object[][] RedirectStatusCodesOldMethodsNewMethods = {
            new object[] { 300, "GET", "GET" },
            new object[] { 300, "POST", "GET" },
            new object[] { 300, "HEAD", "HEAD" },

            new object[] { 301, "GET", "GET" },
            new object[] { 301, "POST", "GET" },
            new object[] { 301, "HEAD", "HEAD" },

            new object[] { 302, "GET", "GET" },
            new object[] { 302, "POST", "GET" },
            new object[] { 302, "HEAD", "HEAD" },

            new object[] { 303, "GET", "GET" },
            new object[] { 303, "POST", "GET" },
            new object[] { 303, "HEAD", "HEAD" },

            new object[] { 307, "GET", "GET" },
            new object[] { 307, "POST", "POST" },
            new object[] { 307, "HEAD", "HEAD" },

            new object[] { 308, "GET", "GET" },
            new object[] { 308, "POST", "POST" },
            new object[] { 308, "HEAD", "HEAD" },
        };

        private sealed class CachedResponsePolicy : HttpPipelinePolicy
        {
            private readonly Func<Response> _responseFactory;
            private int _responsesRemaining;

            public CachedResponsePolicy(int responseCount, Func<Response> responseFactory)
            {
                _responsesRemaining = responseCount;
                _responseFactory = responseFactory;
            }

            public override ValueTask ProcessAsync(HttpMessage message, ReadOnlyMemory<HttpPipelinePolicy> pipeline)
            {
                if (_responsesRemaining > 0)
                {
                    _responsesRemaining--;
                    message.Response = _responseFactory();
                    return default;
                }

                return ProcessNextAsync(message, pipeline);
            }

            public override void Process(HttpMessage message, ReadOnlyMemory<HttpPipelinePolicy> pipeline)
            {
                if (_responsesRemaining > 0)
                {
                    _responsesRemaining--;
                    message.Response = _responseFactory();
                    return;
                }

                ProcessNext(message, pipeline);
            }
        }
    }
}
