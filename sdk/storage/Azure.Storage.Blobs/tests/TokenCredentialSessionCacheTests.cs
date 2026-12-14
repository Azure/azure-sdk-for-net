// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.Storage.Blobs.Models;
using NUnit.Framework;

namespace Azure.Storage.Blobs.Tests
{
    /// <summary>
    /// Unit tests for <see cref="TokenCredentialSessionCache"/> exercised directly,
    /// independent of <see cref="SessionAuthenticationPolicy"/>.
    /// </summary>
    [TestFixture(true)]
    [TestFixture(false)]
    public class TokenCredentialSessionCacheTests
    {
        private readonly bool _async;

        public TokenCredentialSessionCacheTests(bool isAsync)
        {
            _async = isAsync;
        }

        #region Constants
        private const string AccountName = "testaccount";
        private const string ContainerName = "mycontainer";
        private const string BlobName = "myblob";
        private static readonly string s_sessionKey =
            Convert.ToBase64String(Encoding.UTF8.GetBytes("testsessionkey1234567890ab"));

        private static Uri ServiceUri => new Uri($"https://{AccountName}.blob.core.windows.net");
        private static Uri BlobUri => new Uri($"https://{AccountName}.blob.core.windows.net/{ContainerName}/{BlobName}");
        #endregion

        #region Helpers
        private sealed class StaticTokenCredential : TokenCredential
        {
            private static readonly AccessToken s_token =
                new AccessToken("fake-oauth-token", DateTimeOffset.MaxValue);

            public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
                => s_token;

            public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken)
                => new ValueTask<AccessToken>(s_token);
        }

        private static MockResponse CreateSessionMockResponse(
            string sessionToken,
            DateTimeOffset? expiration = null)
        {
            expiration ??= DateTimeOffset.UtcNow.AddMinutes(30);

            string xml =
                $"<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                $"<CreateSessionResult>" +
                $"<Id>test-session-id</Id>" +
                $"<Expiration>{expiration.Value:R}</Expiration>" +
                $"<AuthenticationType>Hmac</AuthenticationType>" +
                $"<Credentials>" +
                $"<SessionToken>{sessionToken}</SessionToken>" +
                $"<SessionKey>{s_sessionKey}</SessionKey>" +
                $"</Credentials>" +
                $"</CreateSessionResult>";

            var response = new MockResponse(201);
            response.AddHeader("Content-Type", "application/xml");
            response.SetContent(xml);
            return response;
        }

        private static MockResponse CreateSessionErrorResponse(int statusCode, string errorCode = null)
        {
            string xml =
                $"<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
                $"<Error>" +
                $"<Code>{errorCode ?? "UnknownError"}</Code>" +
                $"<Message>Simulated error</Message>" +
                $"</Error>";

            var response = new MockResponse(statusCode);
            response.AddHeader("Content-Type", "application/xml");
            if (errorCode != null)
            {
                response.AddHeader("x-ms-error-code", errorCode);
            }
            response.SetContent(xml);
            return response;
        }

        private static (TokenCredentialSessionCache Cache, MockTransport Transport) CreateCache(
            Uri serviceUri,
            params MockResponse[] createSessionResponses)
        {
            var transport = new MockTransport(createSessionResponses);
            var options = new BlobClientOptions
            {
                Transport = transport,
            };
            options.Retry.MaxRetries = 0;

            return (new TokenCredentialSessionCache(serviceUri, new StaticTokenCredential(), options), transport);
        }

        private static SessionContext CreateContext(Uri uri) => new SessionContext { Uri = uri };

        private ValueTask<SessionCache.SessionTokenInfo> GetSessionAsync(
            SessionCache cache, Uri uri)
            => cache.GetSessionAsync(CreateContext(uri), _async, CancellationToken.None);

        private static Uri BlobUriFor(string containerName, string blobName = BlobName)
            => new Uri($"https://{AccountName}.blob.core.windows.net/{containerName}/{blobName}");
        #endregion

        #region Constructor Validation
        [Test]
        public void Ctor_NullServiceUri_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new TokenCredentialSessionCache(
                serviceUri: null,
                credential: new StaticTokenCredential()));
        }

        [Test]
        public void Ctor_NullCredential_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new TokenCredentialSessionCache(
                serviceUri: ServiceUri,
                credential: null));
        }

        [Test]
        public void Ctor_NullServiceUri_IsValidatedBeforeCredential()
        {
            // Both arguments are null; the exception must name serviceUri, locking in
            // that validation follows the declared parameter order.
            var ex = Assert.Throws<ArgumentNullException>(() => new TokenCredentialSessionCache(
                serviceUri: null,
                credential: null));
            Assert.AreEqual("serviceUri", ex.ParamName);
        }

        [Test]
        public void Ctor_NullOptions_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => new TokenCredentialSessionCache(
                ServiceUri,
                new StaticTokenCredential()));
        }
        #endregion

        #region Service Endpoint Reduction
        /// <summary>
        /// The cache must reduce whatever URI it is handed to the account's blob
        /// service endpoint before minting sessions, so callers may pass a blob-,
        /// container-, or service-level URI interchangeably.
        /// </summary>
        [TestCase("https://testaccount.blob.core.windows.net")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer/myblob")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer/myblob?snapshot=2023-01-01T00:00:00.0000000Z")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer/myblob?sv=2021-06-08&sig=fakesignature")]
        public async Task Ctor_ReducesUriToServiceEndpoint(string constructorUri)
        {
            var (cache, transport) = CreateCache(
                new Uri(constructorUri),
                CreateSessionMockResponse("token"));

            await GetSessionAsync(cache, BlobUri);

            Assert.AreEqual(1, transport.Requests.Count);
            Uri actual = transport.Requests[0].Uri.ToUri();

            // Regardless of the constructor URI, CreateSession must target the
            // container under the bare account endpoint with no inherited query state.
            Assert.AreEqual($"{AccountName}.blob.core.windows.net", actual.Host);
            Assert.AreEqual($"/{ContainerName}", actual.AbsolutePath);
            StringAssert.DoesNotContain("sig=", actual.Query);
            StringAssert.DoesNotContain("snapshot=", actual.Query);
        }

        [Test]
        public async Task CreateSession_TargetsContainerFromRequestUri()
        {
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionMockResponse("token"));

            // The session is scoped by the *request* URI, not the constructor URI.
            await GetSessionAsync(cache, BlobUriFor("someothercontainer"));

            Assert.AreEqual(1, transport.Requests.Count);
            Assert.AreEqual("/someothercontainer", transport.Requests[0].Uri.ToUri().AbsolutePath);
        }
        #endregion

        #region Caching
        [Test]
        public async Task GetSession_SameContainer_ReturnsCachedValue()
        {
            // Only one response queued: a second CreateSession would throw.
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionMockResponse("cached-token"));

            SessionCache.SessionTokenInfo first = await GetSessionAsync(cache, BlobUriFor(ContainerName, "blob1"));
            SessionCache.SessionTokenInfo second = await GetSessionAsync(cache, BlobUriFor(ContainerName, "blob2"));

            Assert.AreEqual("cached-token", first.SessionToken);
            Assert.AreEqual("cached-token", second.SessionToken);
            Assert.AreEqual(1, transport.Requests.Count,
                "The second request for the same container must be served from cache.");
        }

        [Test]
        public async Task GetSession_DifferentContainers_MaintainSeparateCaches()
        {
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionMockResponse("token-a"),
                CreateSessionMockResponse("token-b"));

            SessionCache.SessionTokenInfo a = await GetSessionAsync(cache, BlobUriFor("containera"));
            SessionCache.SessionTokenInfo b = await GetSessionAsync(cache, BlobUriFor("containerb"));

            // Re-request both; neither should re-acquire.
            SessionCache.SessionTokenInfo a2 = await GetSessionAsync(cache, BlobUriFor("containera", "other"));
            SessionCache.SessionTokenInfo b2 = await GetSessionAsync(cache, BlobUriFor("containerb", "other"));

            Assert.AreEqual("token-a", a.SessionToken);
            Assert.AreEqual("token-b", b.SessionToken);
            Assert.AreEqual("token-a", a2.SessionToken, "containerA's cache should be intact.");
            Assert.AreEqual("token-b", b2.SessionToken, "containerB's cache should be intact.");
            Assert.AreEqual(2, transport.Requests.Count, "Expected exactly one CreateSession per container.");
        }

        [Test]
        public async Task GetSession_ContainerNameIsCaseInsensitive()
        {
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionMockResponse("token"));

            await GetSessionAsync(cache, BlobUriFor("mycontainer"));
            await GetSessionAsync(cache, BlobUriFor("MyContainer"));

            Assert.AreEqual(1, transport.Requests.Count,
                "Container names should be compared case-insensitively by the cache.");
        }
        #endregion

        #region Invalidation
        [Test]
        public async Task InvalidateSession_ClearsOnlyMatchingContainer()
        {
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionMockResponse("token-a"),
                CreateSessionMockResponse("token-b"),
                CreateSessionMockResponse("token-a-refreshed"));

            SessionContext contextA = CreateContext(BlobUriFor("containera"));
            SessionCache.SessionTokenInfo a = await cache.GetSessionAsync(contextA, _async, CancellationToken.None);
            SessionCache.SessionTokenInfo b = await GetSessionAsync(cache, BlobUriFor("containerb"));
            Assert.AreEqual("token-a", a.SessionToken);
            Assert.AreEqual("token-b", b.SessionToken);

            cache.InvalidateSession(contextA, a);

            // containerB is untouched and must still be served from cache.
            SessionCache.SessionTokenInfo b2 = await GetSessionAsync(cache, BlobUriFor("containerb"));
            Assert.AreEqual("token-b", b2.SessionToken, "containerB must not be affected by containerA's invalidation.");
            Assert.AreEqual(2, transport.Requests.Count);

            // containerA re-acquires.
            SessionCache.SessionTokenInfo a2 = await GetSessionAsync(cache, BlobUriFor("containera"));
            Assert.AreEqual("token-a-refreshed", a2.SessionToken, "containerA should have re-acquired after invalidation.");
            Assert.AreEqual(3, transport.Requests.Count);
        }

        [Test]
        public async Task InvalidateSession_StaleValue_IsNoOp()
        {
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionMockResponse("current-token"));

            SessionContext context = CreateContext(BlobUri);
            await cache.GetSessionAsync(context, _async, CancellationToken.None);

            // Simulate a late 401 handler still holding a token that has since been
            // replaced: invalidation must not clobber the newer cached value.
            var stale = new SessionCache.SessionTokenInfo(
                sessionToken: "stale-token",
                sessionKey: s_sessionKey,
                expiresOn: DateTimeOffset.UtcNow.AddMinutes(30),
                refreshOn: DateTimeOffset.UtcNow.AddMinutes(29),
                isFallbackToBearer: false);
            cache.InvalidateSession(context, stale);

            SessionCache.SessionTokenInfo after = await GetSessionAsync(cache, BlobUri);
            Assert.AreEqual("current-token", after.SessionToken,
                "Invalidating with a stale value must leave the current cache entry intact.");
            Assert.AreEqual(1, transport.Requests.Count);
        }
        #endregion

        #region Fallback Cooldown
        /// <summary>
        /// Every fallback-eligible CreateSession failure (5xx, 403, or 400 FeatureNotEnabled)
        /// caches a fallback-to-bearer sentinel with a 5-minute cooldown.
        /// </summary>
        [TestCase(500, "InternalError")]
        [TestCase(503, "ServerBusy")]
        [TestCase(403, "AuthorizationFailure")]
        [TestCase(400, "FeatureNotEnabled")]
        public async Task AcquireFails_FallbackEligible_ReturnsFallbackAndCachesCooldown(int statusCode, string errorCode)
        {
            TimeSpan cooldown = TimeSpan.FromMinutes(5);

            // Only one CreateSession response is queued: a re-acquisition within the
            // cooldown window would underrun the transport and throw.
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionErrorResponse(statusCode, errorCode));

            DateTimeOffset before = DateTimeOffset.UtcNow;
            SessionCache.SessionTokenInfo first = await GetSessionAsync(cache, BlobUri);
            DateTimeOffset after = DateTimeOffset.UtcNow;

            Assert.IsTrue(first.IsFallbackToBearer, "A fallback-eligible failure must signal fallback to bearer.");
            Assert.GreaterOrEqual(first.ExpiresOn, before + cooldown);
            Assert.LessOrEqual(first.ExpiresOn, after + cooldown);

            // A second request within the cooldown is served from cache.
            SessionCache.SessionTokenInfo second = await GetSessionAsync(cache, BlobUri);
            Assert.IsTrue(second.IsFallbackToBearer);
            Assert.AreEqual(first.ExpiresOn, second.ExpiresOn, "The cached fallback sentinel should be returned.");
            Assert.AreEqual(1, transport.Requests.Count,
                "The cooldown should prevent re-acquisition; expected exactly one CreateSession call.");
        }

        [TestCase(400, "InvalidInput")]
        [TestCase(404, "ContainerNotFound")]
        [TestCase(409, "ContainerBeingDeleted")]
        public void AcquireFails_NotFallbackEligible_Propagates(int statusCode, string errorCode)
        {
            var (cache, _) = CreateCache(
                ServiceUri,
                CreateSessionErrorResponse(statusCode, errorCode));

            Assert.ThrowsAsync<RequestFailedException>(
                async () => await GetSessionAsync(cache, BlobUri));
        }
        #endregion

        #region Resource Resolution
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer/myblob")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer/dir/subdir/myblob")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer/myblob?snapshot=2023-01-01T00:00:00.0000000Z")]
        public async Task GetSessionAsync_EligibleUri_ReturnsSession(string uri)
        {
            var (cache, transport) = CreateCache(
                ServiceUri,
                CreateSessionMockResponse("token"));

            SessionCache.SessionTokenInfo session = await GetSessionAsync(cache, new Uri(uri));

            Assert.IsFalse(session.IsFallbackToBearer);
            Assert.AreEqual("token", session.SessionToken);
            Assert.AreEqual(1, transport.Requests.Count);
        }

        [TestCase("https://testaccount.blob.core.windows.net")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer")]
        [TestCase("https://testaccount.blob.core.windows.net/mycontainer/myblob")]
        public void InvalidateSession_NoCachedSession_IsNoOp(string uri)
        {
            var (cache, transport) = CreateCache(ServiceUri);
            var current = new SessionCache.SessionTokenInfo(
                sessionToken: "token",
                sessionKey: s_sessionKey,
                expiresOn: DateTimeOffset.UtcNow.AddMinutes(30),
                refreshOn: DateTimeOffset.UtcNow.AddMinutes(29),
                isFallbackToBearer: false);

            Assert.DoesNotThrow(() => cache.InvalidateSession(CreateContext(new Uri(uri)), current));
            Assert.AreEqual(0, transport.Requests.Count);
        }
        #endregion
    }
}
