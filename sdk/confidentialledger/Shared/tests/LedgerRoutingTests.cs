// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Diagnostics;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Moq;
using NUnit.Framework;

namespace Azure.Security.Ledger.Tests
{
    public class LedgerRoutingTests : ClientTestBase
    {
        private static readonly Uri A = new("https://one.confidential-ledger.azure.com");
        private static readonly Uri B = new("https://two.confidential-ledger.azure.com");
        private static readonly Uri C = new("https://three.confidential-ledger.azure.com");
        private TimeSpan _now;
        private LedgerSetOptions _options;
        private LedgerIdentity _firstIdentity;
        private readonly List<TimeSpan> _delays = new();

        public LedgerRoutingTests(bool isAsync) : base(isAsync) { }

        [SetUp]
        public void Initialize()
        {
            _now = TimeSpan.Zero;
            _delays.Clear();
            _firstIdentity = null;
            _options = new LedgerSetOptions
            {
                Clock = () => _now,
                TestDelay = delay =>
                {
                    _delays.Add(delay);
                    _now += delay;
                }
            };
        }

        private static MockResponse Accepted() => new MockResponse(200).AddHeader(LedgerRequest.IdHeader, "3.42");

        private LedgerSet<LedgerConnection> Create(MockTransport transport, params (Uri, bool)[] destinations)
        {
            _options.TestTransport = _ => transport;
            return new LedgerSet<LedgerConnection>(destinations, _options.Snapshot(),
                (uri, settings) => new LedgerConnection(uri, settings, uri == A ? _firstIdentity : null, null), member => member,
                (write, e) => new RequestFailedException(write.Status, write.Message, e), LedgerWrite.ReadJsonError);
        }

        private async Task<string> SubmitAsync(LedgerSet<LedgerConnection> set, string name = null, CancellationToken ct = default)
        {
            using var budget = new LedgerBudget(set.Options, ct);
            var write = await set.SubmitAsync(IsAsync, name, null, member =>
            {
                HttpMessage message = member.Pipeline.CreateMessage();
                message.Request.Method = RequestMethod.Post;
                message.Request.Uri.Reset(new Uri(member.Endpoint, "/entries"));
                message.Request.Content = RequestContent.Create("statement");
                return message;
            }, budget);
            return write.Ledger.Name;
        }

        [TestCase("http://one.confidential-ledger.azure.com")]
        [TestCase("https://ab.confidential-ledger.azure.com")]
        [TestCase("https://1ab.confidential-ledger.azure.com")]
        [TestCase("https://end-.confidential-ledger.azure.com")]
        [TestCase("https://abcdefghijklmnopqrstuvwxyz1234567890.confidential-ledger.azure.com")]
        [TestCase("https://one.confidential-ledger.azure.com:444")]
        [TestCase("https://node.one.confidential-ledger.azure.com")]
        [TestCase("https://one.confidential-ledger.azure.com/path")]
        [TestCase("https://one.confidential-ledger.azure.com?query=x")]
        [TestCase("https://one.confidential-ledger.azure.com#fragment")]
        [TestCase("https://user@one.confidential-ledger.azure.com")]
        [TestCase("https://one.confidential-ledger.azure.com.example.com")]
        [TestCase("https://127.0.0.1")]
        public void RejectInvalidEndpoints(string endpoint)
        {
            Assert.Throws<ArgumentException>(() => LedgerEndpoint.GetName(new Uri(endpoint)));
        }

        [Test]
        public void BoundAndValidateMembershipBeforeSending()
        {
            var transport = new MockTransport(Accepted());
            var members = Enumerable.Range(1, 11).Select(i => (new Uri($"https://ledger-{i}.confidential-ledger.azure.com"), true)).ToArray();
            Assert.Throws<ArgumentException>(() => Create(transport));
            Assert.Throws<ArgumentException>(() => Create(transport, (A, true), (new Uri(A.ToString().ToUpperInvariant()), false)));
            Assert.Throws<ArgumentException>(() => Create(transport, members));
            using var set = Create(transport, members.Take(10).ToArray());
            Assert.Throws<ArgumentException>(() => set.Get("unknown"));
            Assert.IsEmpty(transport.Requests);
        }

        [Test]
        public void EventSourceManifestMatchesTheEmittingPackage()
        {
            Type type = typeof(LedgerEventSource);
            string packageName = type.Assembly.GetName().Name.Replace('.', '-');
            Assert.AreEqual(packageName, EventSource.GetName(type));
            Assert.AreEqual(packageName, LedgerEventSource.Log.Name);
            Assert.AreEqual(EventSource.GetGuid(type), LedgerEventSource.Log.Guid);
            Assert.IsNotEmpty(EventSource.GenerateManifest(type, type.Assembly.Location));
        }

        [TestCase(false)]
        [TestCase(true)]
        [NonParallelizable]
        public async Task DiagnosticsCorrelateUncertainAndAcceptedAttemptsWithoutPayloadOrId(bool scoped)
        {
            using var scope = scoped ? HttpPipeline.CreateClientRequestIdScope(Guid.NewGuid().ToString()) : null;
            var events = new ConcurrentQueue<string>();
            using var listener = new AzureEventSourceListener((data, message) =>
            {
                if (data.EventSource == LedgerEventSource.Log)
                {
                    events.Enqueue(message);
                }
            }, EventLevel.Informational);
            _options.RetryAmbiguousWrites = true;
            var transport = new MockTransport(new MockResponse(503).SetContent("response-body"), Accepted());
            using var set = Create(transport, (A, true), (B, true));
            Assert.AreEqual("two", await SubmitAsync(set));
            string requestId = transport.Requests.First().ClientRequestId;
            Assert.IsTrue(events.Any(e => e.Contains("one Submit: Uncertain") && e.Contains(requestId)));
            Assert.IsTrue(events.Any(e => e.Contains("two Submit: Accepted") && e.Contains(requestId)));
            Assert.IsFalse(events.Any(e => e.Contains("statement") || e.Contains("response-body") || e.Contains("3.42")));
        }

        [Test]
        [NonParallelizable]
        public async Task DiagnosticsSnapshotKeepsUserAgentAndLoggingSettingsLocalToTheSet()
        {
            var defaults = ClientOptions.Default.Diagnostics;
            bool previous = defaults.IsLoggingContentEnabled;
            try
            {
                defaults.IsLoggingContentEnabled = true;
                defaults.LoggedHeaderNames.Add("x-test-global");
                defaults.LoggedQueryParameters.Add("global-test");
                _options = new LedgerSetOptions();
                var diagnostics = _options.Diagnostics;
                diagnostics.ApplicationId = "ledger-test";
                diagnostics.IsTelemetryEnabled = true;
                diagnostics.IsLoggingEnabled = false;
                diagnostics.LoggedHeaderNames.Add("x-test-local");
                diagnostics.LoggedQueryParameters.Add("local-test");

                var transport = new MockTransport(Accepted());
                using var set = Create(transport, (A, true));
                diagnostics.ApplicationId = "changed";
                diagnostics.IsLoggingEnabled = true;
                diagnostics.LoggedHeaderNames.Clear();
                diagnostics.LoggedQueryParameters.Clear();

                var events = new ConcurrentQueue<string>();
                using var listener = new AzureEventSourceListener((data, message) =>
                {
                    if (data.EventSource == LedgerEventSource.Log)
                    {
                        events.Enqueue(message);
                    }
                }, EventLevel.Informational);
                await SubmitAsync(set);
                Assert.IsEmpty(events);
                Assert.IsTrue(transport.SingleRequest.Headers.TryGetValue("User-Agent", out string userAgent));
                StringAssert.StartsWith("ledger-test ", userAgent);
                var applied = set.Get("one").Connection.Options.Diagnostics;
                Assert.IsFalse(applied.IsLoggingContentEnabled);
                Assert.That(applied.LoggedHeaderNames, Does.Contain("x-test-local").And.Not.Contain("x-test-global"));
                Assert.That(applied.LoggedQueryParameters, Does.Contain("local-test").And.Not.Contain("global-test"));
            }
            finally
            {
                defaults.IsLoggingContentEnabled = previous;
                defaults.LoggedHeaderNames.Remove("x-test-global");
                defaults.LoggedQueryParameters.Remove("global-test");
            }
        }

        [Test]
        [NonParallelizable]
        public async Task AmbientRetryPolicyCannotReplayControlledSubmissions()
        {
            HttpPipelinePolicy previous = ClientOptions.Default.RetryPolicy;
            try
            {
                ClientOptions.Default.RetryPolicy = new Mock<HttpPipelinePolicy>(MockBehavior.Strict).Object;
                var transport = new MockTransport(new MockResponse(503), Accepted());
                using var set = Create(transport, (A, true), (B, true));
                Assert.AreEqual(503, Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set)).Status);
                Assert.AreEqual(A.Host, transport.SingleRequest.Uri.Host);
                Assert.AreEqual("two", await SubmitAsync(set));
            }
            finally
            {
                ClientOptions.Default.RetryPolicy = previous;
            }
        }

        [TestCase(404)]
        [TestCase(429)]
        [TestCase(503)]
        public async Task IdentityFailureIsNotASubmissionAndOnlyMissingMembersCoolDown(int status)
        {
            _options.Ordered = true;
            _options.MaxAdditionalPasses = 0;
            int lookups = 0;
            _firstIdentity = new LedgerIdentity("one", _options, (_, _, _) =>
            {
                lookups++;
                var response = new MockResponse(status);
                if (status == 429)
                {
                    response.AddHeader("Retry-After", "7");
                }
                return new ValueTask<Response>(response);
            }, (_, _) => throw new InvalidOperationException());
            var transport = new MockTransport(Accepted(), Accepted());
            using var set = Create(transport, (A, true), (B, true));
            Assert.Zero(lookups);
            Assert.AreEqual("two", await SubmitAsync(set));
            var error = Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set, "one"));
            Assert.AreEqual(status, ((RequestFailedException)error.InnerException).Status);
            Assert.AreEqual(1, lookups);
            _now += TimeSpan.FromSeconds(2);
            Assert.AreEqual("two", await SubmitAsync(set));
            Assert.AreEqual(status == 503 ? 2 : 1, lookups);
            Assert.That(transport.Requests.Select(r => r.Uri.Host), Is.All.EqualTo(B.Host));
        }

        [TestCase(null, 503, 1)]
        [TestCase("one", 429, 7)]
        public void ExtraPassWaitsForANewIdentityLookup(string name, int status, int seconds)
        {
            int lookups = 0;
            var failure = new MockResponse(status);
            if (status == 429)
            {
                failure.AddHeader("Retry-After", "7");
            }
            _firstIdentity = new LedgerIdentity("one", _options, (_, _, _) =>
                new ValueTask<Response>(++lookups == 1 ? failure : new MockResponse(403)), (_, _) => throw new InvalidOperationException());
            var transport = new MockTransport(Accepted());
            using var set = Create(transport, (A, true));

            var error = Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set, name));
            Assert.AreEqual(403, error.Status);
            Assert.AreEqual(2, lookups);
            Assert.AreEqual(TimeSpan.FromSeconds(seconds), _now);
            Assert.IsEmpty(transport.Requests);
        }

        [TestCase(404)]
        [TestCase(503)]
        public void ResumedPollRetriesAnIdentityOutageButOnlyCoolsAMissingMember(int status)
        {
            int lookups = 0;
            _firstIdentity = new LedgerIdentity("one", _options, (_, _, _) =>
            {
                lookups++;
                return new ValueTask<Response>(new MockResponse(status).AddHeader("Retry-After", "20"));
            }, (_, _) => throw new InvalidOperationException());
            var transport = new MockTransport();
            using var set = Create(transport, (A, true), (B, true));
            if (status == 503)
            {
                Assert.ThrowsAsync<RequestFailedException>(async () => await _firstIdentity.EnsureAsync(IsAsync, default));
                _now += TimeSpan.FromSeconds(10);
            }
            var write = set.Resume("one", "7.42");
            var poller = new LedgerPoller<string>(write, () =>
            {
                HttpMessage message = write.Ledger.Pipeline.CreateMessage();
                message.Request.Method = RequestMethod.Get;
                message.Request.Uri.Reset(new Uri(A, "/entries/7.42"));
                return message;
            }, _ => null, set.Diagnostics, "Test");

            var error = Assert.ThrowsAsync<RequestFailedException>(async () => await poller.WaitAsync(IsAsync, default));
            Assert.AreEqual(status, error.Status);
            Assert.AreEqual(status == 404 ? TimeSpan.Zero : TimeSpan.FromSeconds(20), _now);
            Assert.AreEqual(status == 404 ? 1 : 2, lookups);
            Assert.AreEqual(status == 404, write.Ledger.LastFailure >= TimeSpan.Zero);
            Assert.IsFalse(poller.HasCompleted);
            Assert.IsEmpty(transport.Requests);
        }

        [Test]
        public void CancellationDuringIdentityLookupStopsBeforeTransport()
        {
            using var source = new CancellationTokenSource();
            _firstIdentity = new LedgerIdentity("one", _options, (_, _, token) =>
            {
                source.Cancel();
                token.ThrowIfCancellationRequested();
                return new ValueTask<Response>(new MockResponse(404));
            }, (_, _) => throw new InvalidOperationException());
            var transport = new MockTransport(Accepted());
            using var set = Create(transport, (A, true), (B, true));
            Assert.CatchAsync<OperationCanceledException>(() => SubmitAsync(set, ct: source.Token));
            Assert.IsEmpty(transport.Requests);
        }

#if NET8_0_OR_GREATER
        [Test]
        public async Task DisposedIdentityRejectsLateTlsRefresh()
        {
            using var root = LedgerTlsScenarios.CreateRoot();
            int lookups = 0;
            _firstIdentity = new LedgerIdentity("one", _options, (_, _, _) =>
            {
                if (++lookups == 2)
                {
                    // A canceled send can return and its owner dispose the client before the TLS lookup returns.
                    _firstIdentity.Dispose();
                }
                return new ValueTask<Response>(LedgerTlsScenarios.IdentityResponse(root));
            }, (presented, pin) => presented.Equals(pin), TimeSpan.FromMinutes(5));

            using var identity = _firstIdentity;
            await identity.EnsureAsync(IsAsync, default);
            Assert.IsTrue(identity.Validate(root));
            _now += TimeSpan.FromMinutes(6);
            Assert.IsFalse(identity.Validate(root));
            Assert.IsFalse(identity.Validate(root));
            Assert.AreEqual(2, lookups);
        }

        [Test]
        public void NetworkUnreachableOnlyFailsOverWithConnectionEvidence()
        {
            _options.MaxAdditionalPasses = 0;
            var transport = new MockTransport(request =>
            {
                if (request.Uri.Host == C.Host)
                {
                    return Accepted();
                }
                var kind = request.Uri.Host == A.Host ? HttpRequestError.ConnectionError : HttpRequestError.Unknown;
                var error = new HttpRequestException(kind, "Network unreachable.", new SocketException((int)SocketError.NetworkUnreachable));
                throw new RequestFailedException(error.Message, error);
            });
            using var set = Create(transport, (A, true), (B, true), (C, true));
            Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set));
            Assert.AreEqual(new[] { A.Host, B.Host }, transport.Requests.Select(r => r.Uri.Host));
        }
#endif

        [Test]
        public async Task RoundRobinRotatesOnlyOverEligibleWriters()
        {
            int attempts = 0;
            var transport = new MockTransport(_ => ++attempts == 1 ? throw new SocketException((int)SocketError.ConnectionRefused) : Accepted());
            using var set = Create(transport, (A, true), (B, true), (C, true));
            Assert.AreEqual("two", await SubmitAsync(set));
            Assert.AreEqual("one", await SubmitAsync(set, "ONE"));
            string[] expected = { "three", "two", "three", "two" };
            foreach (string name in expected)
            {
                Assert.AreEqual(name, await SubmitAsync(set));
            }
            Assert.AreEqual(7, transport.Requests.Count);
        }

        [Test]
        public async Task ParallelWritesReserveSeparateStartsAndNeverUseReaders()
        {
            var counts = new ConcurrentDictionary<string, int>();
            var transport = new MockTransport(r =>
            {
                counts.AddOrUpdate(r.Uri.Host, 1, (_, n) => n + 1);
                return Accepted();
            });
            var destinations = new[] { (A, true), (B, false), (C, true) };
            using var set = Create(transport, destinations);
            destinations[1] = (B, true);
            _options.Ordered = true;
            await Task.WhenAll(Enumerable.Range(0, 100).Select(_ => Task.Run(() => SubmitAsync(set))));
            Assert.AreEqual(50, counts[A.Host]);
            Assert.AreEqual(50, counts[C.Host]);
            Assert.IsFalse(counts.ContainsKey(B.Host));
        }

        [TestCase(true, false)]
        [TestCase(false, false)]
        [TestCase(true, true)]
        public async Task OnlyOneAutomaticWriteChecksRecoveryWhileAnotherWriterIsAvailable(bool ordered, bool newerFailure)
        {
            _options.Ordered = ordered;
            using var started = new ManualResetEventSlim();
            using var release = new ManualResetEventSlim();
            int attempts = 0;
            var transport = new MockTransport(request =>
            {
                if (request.Uri.Host == A.Host)
                {
                    switch (Interlocked.Increment(ref attempts))
                    {
                        case 1:
                        case 3 when newerFailure:
                            return new MockResponse(503);
                        case 2:
                            started.Set();
                            if (!release.Wait(TimeSpan.FromSeconds(5)))
                            {
                                throw new TimeoutException("The recovery attempt was not released.");
                            }
                            break;
                    }
                }
                return Accepted();
            });
            using var set = Create(transport, (A, true), (B, true));
            Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set, "one"));
            _now += _options.FailedLedgerSkipDuration;

            Task<string> recovery = Task.Run(() => SubmitAsync(set));
            try
            {
                Assert.IsTrue(started.Wait(TimeSpan.FromSeconds(5)));
                if (newerFailure)
                {
                    Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set, "one"));
                }
                else
                {
                    Assert.AreEqual("one", await SubmitAsync(set, "one"));
                }
                for (int i = 0; i < 3; i++)
                {
                    Assert.AreEqual("two", await SubmitAsync(set));
                }
            }
            finally
            {
                release.Set();
            }
            Assert.AreEqual("one", await recovery);
            Assert.AreEqual(newerFailure ? "two" : "one", await SubmitAsync(set));
        }

        [TestCase(0, 2)]
        [TestCase(1, 3)]
        public void ExtraPassTriesOnlyOldestFailureWhenAllCooling(int passes, int count)
        {
            var transport = new MockTransport(_ =>
            {
                _now += TimeSpan.FromMilliseconds(1);
                throw new SocketException((int)SocketError.ConnectionRefused);
            });
            _options.MaxAdditionalPasses = passes;
            using var set = Create(transport, (A, true), (B, true), (C, false));
            Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set));
            Assert.AreEqual(new[] { A.Host, B.Host, A.Host }.Take(count), transport.Requests.Select(r => r.Uri.Host));
            Assert.AreEqual(passes, _delays.Count);
        }

        [Test]
        public async Task NamedWriteCanRetryOnlyItsOwnLedgerWithBackoff()
        {
            int attempts = 0;
            var transport = new MockTransport(_ => ++attempts == 1 ? throw new SocketException((int)SocketError.ConnectionRefused) : Accepted());
            using var set = Create(transport, (A, true), (B, false));
            Assert.AreEqual("two", await SubmitAsync(set, "two"));
            Assert.AreEqual(new[] { B.Host, B.Host }, transport.Requests.Select(r => r.Uri.Host));
            Assert.That(_delays.Single().TotalMilliseconds, Is.InRange(159, 241));
            Assert.AreEqual("one", await SubmitAsync(set));
        }

        [Test]
        public void ExtendedBackoffStaysCappedPastThirtyTwoPasses()
        {
            _options.MaxAdditionalPasses = 50;
            _options.RetryDelay = TimeSpan.FromMilliseconds(10);
            _options.MaxRetryDelay = TimeSpan.FromMilliseconds(100);
            var transport = new MockTransport(_ => throw new SocketException((int)SocketError.HostNotFound));
            using var set = Create(transport, (A, true));
            Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set));
            Assert.AreEqual(51, transport.Requests.Count);
            Assert.AreEqual(50, _delays.Count);
            Assert.That(_delays.Skip(4).Select(d => d.TotalMilliseconds), Is.All.InRange(79, 100));
        }

        [TestCase(408)]
        [TestCase(429)]
        public async Task EachThrottledWriterHasItsOwnHardNotBeforeTime(int firstStatus)
        {
            _options.RetryAmbiguousWrites = true;
            _options.MaxRetryDelay = TimeSpan.FromSeconds(1);
            var transport = new MockTransport(new MockResponse(firstStatus).AddHeader("Retry-After", "7"),
                new MockResponse(429).AddHeader("Retry-After", "3"), Accepted(), Accepted());
            using var set = Create(transport, (A, true), (B, true));
            Assert.AreEqual("two", await SubmitAsync(set));
            Assert.AreEqual(new[] { A.Host, B.Host, B.Host }, transport.Requests.Select(r => r.Uri.Host));
            Assert.AreEqual(TimeSpan.FromSeconds(3), _now);
            Assert.AreEqual("one", await SubmitAsync(set, "one"));
            Assert.AreEqual(TimeSpan.FromSeconds(7), _now);
        }

        [TestCase(408, false)]
        [TestCase(429, false)]
        [TestCase(429, true)]
        [SetCulture("th-TH")]
        public void UnconfirmedThrottlingAndDelaysBeyondDeadlineFailClosed(int status, bool useDate)
        {
            string retryAfter = useDate ? DateTimeOffset.UtcNow.AddMinutes(2).ToString("R", CultureInfo.InvariantCulture) : "120";
            var transport = new MockTransport(new MockResponse(status).AddHeader("Retry-After", retryAfter), Accepted());
            using var set = Create(transport, (A, true), (B, true));
            Assert.AreEqual(status, Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set)).Status);
            Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set, "one"));
            Assert.IsEmpty(_delays);
            Assert.AreEqual(1, transport.Requests.Count);
        }

        [TestCase(2)]
        [TestCase(6)]
        public async Task PrimaryRedirectDelayMustFitTheOriginalAttempt(int seconds)
        {
            var redirect = new MockResponse(307).AddHeader("Location", "https://node.one.confidential-ledger.azure.com/entries")
                .AddHeader("Retry-After", seconds.ToString(CultureInfo.InvariantCulture));
            var transport = new MockTransport(redirect, Accepted());
            using var set = Create(transport, (A, true), (B, true));
            if (seconds == 2)
            {
                Assert.AreEqual("one", await SubmitAsync(set));
                Assert.AreEqual(TimeSpan.FromSeconds(2), _delays.Single());
                Assert.AreEqual("node." + A.Host, transport.Requests.Last().Uri.Host);
            }
            else
            {
                var error = Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set));
                Assert.IsInstanceOf<TimeoutException>(error.InnerException);
                Assert.IsEmpty(_delays);
                Assert.AreEqual(A.Host, transport.SingleRequest.Uri.Host);
            }
        }

        [Test]
        public async Task RelativeRedirectUsesTheNodeThatReturnedIt()
        {
            var transport = new MockTransport(
                new MockResponse(307).AddHeader("Location", "https://node.one.confidential-ledger.azure.com/entries"),
                new MockResponse(308).AddHeader("Location", "/entries"), Accepted());
            using var set = Create(transport, (A, true), (B, true));

            Assert.AreEqual("one", await SubmitAsync(set));
            Assert.AreEqual(new[] { A.Host, "node." + A.Host, "node." + A.Host }, transport.Requests.Select(r => r.Uri.Host));
        }

        [TestCase("https://two.confidential-ledger.azure.com/entries")]
        [TestCase("http://one.confidential-ledger.azure.com/entries")]
        [TestCase("https://primary.one.confidential-ledger.azure.com/admin")]
        [TestCase("/entries?waitForCommit=true")]
        public void InvalidPrimaryRedirectNeverChangesDestination(string location)
        {
            _options.RetryAmbiguousWrites = true;
            var transport = new MockTransport(new MockResponse(307).AddHeader("Location", location), Accepted());
            using var set = Create(transport, (A, true), (B, true));
            var error = Assert.ThrowsAsync<RequestFailedException>(() => SubmitAsync(set));
            Assert.IsInstanceOf<InvalidDataException>(error.InnerException);
            Assert.AreEqual(A.Host, transport.SingleRequest.Uri.Host);
        }

        [Test]
        public void CancellationDuringBackoffStopsFurtherSubmissions()
        {
            using var source = new CancellationTokenSource();
            _options.TestDelay = _ => source.Cancel();
            var transport = new MockTransport(_ => throw new SocketException((int)SocketError.ConnectionRefused));
            using var set = Create(transport, (A, true));
            Assert.CatchAsync<OperationCanceledException>(() => SubmitAsync(set, ct: source.Token));
            Assert.AreEqual(1, transport.Requests.Count);
        }
    }
}
