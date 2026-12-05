// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    public class ContinuationTests : ClientTestBase
    {
        private const string Endpoint = "https://cloudhealth.test";

        public ContinuationTests(bool isAsync) : base(isAsync)
        {
            TestDiagnostics = false;
        }

        [Test]
        public async Task FollowsSameAuthorityContinuations(
            [Values("Entity", "EntityTransitionHistory", "EntityHealthStateHistory", "SignalHistory", "DataAnnotations")] string clientName,
            [Values(
                "/api/next?nextMarker=marker&api-version=old",
                "https://CLOUDHEALTH.test:443/api/next?nextMarker=marker&api-version=old",
                "//CLOUDHEALTH.test:443/api/next?nextMarker=marker&api-version=old")] string nextLink,
            [Values] bool resume)
        {
            MockTransport transport = resume
                ? new MockTransport(CreatePage())
                : new MockTransport(CreatePage(nextLink), CreatePage());
            int credentialCalls = 0;
            MockCredential credential = new MockCredential
            {
                GetTokenCallback = (_, _) => credentialCalls++
            };
            DataPlaneClient client = CreateClient(transport, credential);

            int pages = await ReadPagesAsync(GetPages(client, clientName), resume ? nextLink : null);

            Assert.Multiple(() =>
            {
                Assert.That(pages, Is.EqualTo(resume ? 1 : 2));
                Assert.That(transport.Requests, Has.Count.EqualTo(resume ? 1 : 2));
                Assert.That(credentialCalls, Is.GreaterThan(0));
                Assert.That(transport.Requests.All(request =>
                    request.Headers.TryGetValue("Authorization", out string authorization)
                    && authorization.StartsWith("Bearer ", StringComparison.Ordinal)), Is.True);
                Assert.That(transport.Requests.Last().Uri.ToUri().AbsolutePath, Is.EqualTo("/api/next"));
                Assert.That(transport.Requests.Last().Uri.ToUri().Query, Does.Contain("nextMarker=marker"));
                Assert.That(transport.Requests.Last().Uri.ToUri().Query, Does.Contain("api-version=2026-10-01-preview"));
            });
        }

        [Test]
        public void RejectsUntrustedResumeTokensBeforeAuthentication(
            [Values("Entity", "EntityTransitionHistory", "EntityHealthStateHistory", "SignalHistory", "DataAnnotations")] string clientName,
            [Values(
                "https://foreign.test/api/next",
                "//foreign.test/api/next",
                "https://cloudhealth.test:444/api/next",
                "http://cloudhealth.test/api/next")] string continuationToken)
        {
            MockTransport transport = new MockTransport(CreatePage());
            int credentialCalls = 0;
            MockCredential credential = new MockCredential
            {
                GetTokenCallback = (_, _) => credentialCalls++
            };
            DataPlaneClient client = CreateClient(transport, credential);

            Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await ReadPagesAsync(GetPages(client, clientName), continuationToken);
            });

            Assert.Multiple(() =>
            {
                Assert.That(credentialCalls, Is.Zero);
                Assert.That(transport.Requests, Is.Empty);
            });
        }

        [Test]
        public void RejectsUntrustedNextLinks(
            [Values("Entity", "EntityTransitionHistory", "EntityHealthStateHistory", "SignalHistory", "DataAnnotations")] string clientName)
        {
            MockTransport transport = new MockTransport(CreatePage("https://foreign.test/api/next"), CreatePage());
            int credentialCalls = 0;
            MockCredential credential = new MockCredential
            {
                GetTokenCallback = (_, _) => credentialCalls++
            };
            DataPlaneClient client = CreateClient(transport, credential);

            Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await ReadPagesAsync(GetPages(client, clientName));
            });

            Assert.Multiple(() =>
            {
                Assert.That(credentialCalls, Is.EqualTo(1));
                Assert.That(transport.Requests, Has.Count.EqualTo(1));
            });
        }

        [Test]
        public void RechecksAuthorityAfterRedirect()
        {
            MockResponse redirect = new MockResponse(307).AddHeader("Location", "https://foreign.test/api/next");
            MockTransport transport = new MockTransport(redirect, CreatePage());
            DataPlaneClient client = CreateClient(transport, new MockCredential());
            using HttpMessage message = client.Pipeline.CreateMessage();
            message.Request.Method = RequestMethod.Get;
            message.Request.Uri.Reset(new Uri(Endpoint));
            RedirectPolicy.SetAllowAutoRedirect(message, true);

            Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                if (IsAsync)
                {
                    await client.Pipeline.SendAsync(message, default);
                }
                else
                {
                    client.Pipeline.Send(message, default);
                }
            });

            Assert.That(transport.Requests, Has.Count.EqualTo(1));
        }

        [TestCase("https://cloudhealth.test:443", "https://CLOUDHEALTH.test/api/next")]
        [TestCase("https://b\u00fccher.cloudhealth.test", "https://xn--bcher-kva.cloudhealth.test/api/next")]
        [TestCase("https://cloudhealth.test:8443", "https://CLOUDHEALTH.test:8443/api/next")]
        public async Task AcceptsEquivalentEndpointAuthorities(string endpoint, string continuationToken)
        {
            MockTransport transport = new MockTransport(CreatePage());
            DataPlaneClient client = CreateClient(transport, new MockCredential(), new Uri(endpoint));

            int pages = await ReadPagesAsync(GetPages(client, "SignalHistory"), continuationToken);

            Assert.Multiple(() =>
            {
                Assert.That(pages, Is.EqualTo(1));
                Assert.That(transport.Requests, Has.Count.EqualTo(1));
            });
        }

        private DataPlaneClient CreateClient(MockTransport transport, MockCredential credential, Uri endpoint = null)
        {
            DataPlaneClientOptions options = new DataPlaneClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return InstrumentClient(new DataPlaneClient(endpoint ?? new Uri(Endpoint), credential, options));
        }

        private static AsyncPageable<BinaryData> GetPages(DataPlaneClient client, string clientName)
        {
            return clientName switch
            {
                "Entity" => client.GetEntityClient().GetDiagnosisAsync("entity", null, null, context: null),
                "EntityTransitionHistory" => client.GetEntityTransitionHistoryClient().GetAllAsync("entity", null, null, null, context: null),
                "EntityHealthStateHistory" => client.GetEntityHealthStateHistoryClient().GetAllAsync("entity", null, null, null, context: null),
                "SignalHistory" => client.GetSignalHistoryClient().GetAllAsync("entity", "signal", null, null, null, context: null),
                "DataAnnotations" => client.GetDataAnnotationsClient().GetAllAsync("entity", null, null, null, context: null),
                _ => throw new ArgumentOutOfRangeException(nameof(clientName))
            };
        }

        private static async Task<int> ReadPagesAsync(AsyncPageable<BinaryData> pages, string continuationToken = null)
        {
            int count = 0;
            await foreach (Page<BinaryData> _ in pages.AsPages(continuationToken))
            {
                count++;
            }
            return count;
        }

        private static MockResponse CreatePage(string nextLink = null)
        {
            return new MockResponse(200).SetContent(JsonSerializer.Serialize(new { value = Array.Empty<object>(), nextLink }));
        }
    }
}
