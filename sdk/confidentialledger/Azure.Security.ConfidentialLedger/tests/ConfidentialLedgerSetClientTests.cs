// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Diagnostics;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Azure.Security.ConfidentialLedger.Models;
using Moq;
using NUnit.Framework;

namespace Azure.Security.ConfidentialLedger.Tests
{
    public class ConfidentialLedgerSetClientTests : ClientTestBase
    {
        private const string First = "first.confidential-ledger.azure.com";
        private const string Second = "second.confidential-ledger.azure.com";
        private const string Collection = "orders:+ &/%#";
        private static readonly ConfidentialLedgerDestination A = ConfidentialLedgerDestination.ReadWrite(new Uri("https://" + First));
        private static readonly ConfidentialLedgerDestination B = ConfidentialLedgerDestination.ReadWrite(new Uri("https://" + Second));
        private static readonly ConfidentialLedgerDestination History = ConfidentialLedgerDestination.Read(new Uri("https://history.confidential-ledger.azure.com"));
        private TimeSpan _elapsed;

        public ConfidentialLedgerSetClientTests(bool isAsync) : base(isAsync) { }

#if NET8_0_OR_GREATER
        [Test]
        public Task ConcurrentRotationAndFailedIdentityLookup() =>
            Ledger.Tests.LedgerTlsScenarios.RefreshUnderLoadAsync(ConfidentialLedgerCertificateTrustStore.IsChainRootedIn);

        [Test]
        public Task MutualTlsExchange([Values] Ledger.Tests.LedgerTlsScenario scenario) =>
            Ledger.Tests.LedgerTlsScenarios.ExchangeAsync(scenario, IsAsync, true, ConfidentialLedgerCertificateTrustStore.IsChainRootedIn);
#endif

        private ConfidentialLedgerSetClient CreateClient(MockTransport transport, ConfidentialLedgerSetClientOptions options = null,
            ConfidentialLedgerDestination[] destinations = null, TokenCredential credential = null)
        {
            options ??= new ConfidentialLedgerSetClientOptions { MaxAdditionalPasses = 0 };
            options.Settings.TestTransport = _ => transport;
            options.Settings.Clock = () => _elapsed;
            options.Settings.TestDelay = delay => _elapsed += delay;
            return new ConfidentialLedgerSetClient(destinations ?? new[] { A, B, History }, credential ?? new MockCredential(), options);
        }

        private static MockResponse Accepted(string id = "7.42") =>
            new MockResponse(200).AddHeader("x-ms-ccf-transaction-id", id).SetContent("{\"collectionId\":\"subledger:0\"}");

        private static MockResponse Status(string state, string id = "7.42") =>
            new MockResponse(200).SetContent($"{{\"state\":\"{state}\",\"transactionId\":\"{id}\"}}");

        private async Task<ConfidentialLedgerWriteOperation> WriteAsync(ConfidentialLedgerSetClient client, WaitUntil wait = WaitUntil.Started,
            string name = null, CancellationToken cancellationToken = default)
        {
            var entry = new LedgerEntry("record");
            if (name != null)
            {
                return IsAsync ? await client.PostEntryToLedgerAsync(wait, name, entry, cancellationToken: cancellationToken)
                    : client.PostEntryToLedger(wait, name, entry, cancellationToken: cancellationToken);
            }
            return IsAsync ? await client.PostLedgerEntryAsync(wait, entry, cancellationToken: cancellationToken)
                : client.PostLedgerEntry(wait, entry, cancellationToken: cancellationToken);
        }

        [Test]
        public void RetryCapBelowInitialDelayIdentifiesInvalidOptions()
        {
            var options = new ConfidentialLedgerSetClientOptions { MaxRetryDelay = TimeSpan.Zero };
            var error = Assert.Throws<ArgumentOutOfRangeException>(() => CreateClient(new MockTransport(), options));
            Assert.AreEqual("options", error.ParamName);
            StringAssert.Contains(nameof(options.MaxRetryDelay), error.Message);
        }

        [Test]
        public async Task AuthenticatedPrimaryRedirectRetainsQueryAndBody()
        {
            var bodies = new List<byte[]>();
            var transport = new MockTransport(request =>
            {
                using var buffer = new MemoryStream();
                request.Content.WriteTo(buffer, default);
                bodies.Add(buffer.ToArray());
                return bodies.Count == 1
                    ? new MockResponse(307).AddHeader("Location", "https://node-1." + First + "/app/transactions")
                    : new MockResponse(200).AddHeader("x-ms-ccf-transaction-id", "3.9").SetContent($"{{\"collectionId\":\"{Collection}\"}}");
            });
            using var client = CreateClient(transport);
            var entry = new LedgerEntry("record");
            var operation = IsAsync ? await client.PostLedgerEntryAsync(WaitUntil.Started, entry, Collection, "a,b")
                : client.PostLedgerEntry(WaitUntil.Started, entry, Collection, "a,b");

            Assert.AreEqual("first", operation.Reference.LedgerName);
            Assert.AreEqual("3.9", operation.Reference.TransactionId);
            Assert.AreEqual(Collection, ConfidentialLedgerEntryReference.Parse(operation.Id).CollectionId);
            Assert.AreEqual(200, operation.GetRawResponse().Status);
            Assert.IsFalse(operation.HasCompleted);
            Assert.AreEqual(2, transport.Requests.Count);
            Assert.AreEqual("node-1." + First, transport.Requests[1].Uri.Host);
            Assert.AreEqual(bodies[0], bodies[1]);
            Assert.IsNotEmpty(bodies[0]);
            foreach (var request in transport.Requests)
            {
                Assert.AreEqual(RequestMethod.Post, request.Method);
                Assert.IsTrue(request.Headers.TryGetValue("Authorization", out var header));
                StringAssert.StartsWith("Bearer ", header);
                Assert.AreEqual("?api-version=2026-02-23&collectionId=" + Uri.EscapeDataString(Collection) + "&tags=a%2Cb", request.Uri.ToUri().Query);
                Assert.AreEqual(transport.Requests[0].ClientRequestId, request.ClientRequestId);
            }
        }

        [Test]
        [NonParallelizable]
        public async Task RoutingAndCompletionStayCorrelatedAcrossRequestIdScopes()
        {
            var transport = new MockTransport(new MockResponse(503),
                new MockResponse(307).AddHeader("Location", "https://node-1." + Second + "/app/transactions"),
                Accepted(), Status("Pending"), Status("Pending"), Status("Committed"));
            var options = new ConfidentialLedgerSetClientOptions();
            options.Diagnostics.IsLoggingEnabled = true;
            using var client = CreateClient(transport, options);
            Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client, name: "first"));

            var events = new ConcurrentQueue<EventWrittenEventArgs>();
            using var listener = new AzureEventSourceListener((data, _) =>
            {
                if (data.EventSource == Ledger.LedgerEventSource.Log)
                {
                    events.Enqueue(data);
                }
            }, EventLevel.Informational);
            ConfidentialLedgerWriteOperation operation;
            using (HttpPipeline.CreateClientRequestIdScope("submit-id"))
            {
                operation = await WriteAsync(client);
            }
            using (HttpPipeline.CreateClientRequestIdScope("poll-id"))
            {
                if (IsAsync)
                {
                    await operation.UpdateStatusAsync();
                    await operation.WaitForCompletionAsync();
                }
                else
                {
                    operation.UpdateStatus();
                    operation.WaitForCompletion();
                }
            }

            var actions = events.Where(e => e.EventName == "Routing").Select(e => e.Payload[1]);
            Assert.That(actions, Is.SupersetOf(new[] { "Cooling", "Automatic", "Primary redirect", "Poll", "Pending", "Completed" }));
            Assert.IsTrue(events.Any(e => e.EventName == "Delay"));
            Assert.That(events.Select(e => e.Payload[e.PayloadNames.IndexOf("correlationId")]).Distinct().Single(), Is.Not.Empty);
            var results = events.Where(e => e.EventName == "Result").ToArray();
            Assert.AreEqual(new[] { "submit-id", "poll-id", "poll-id", "poll-id" }, results.Select(e => e.Payload[e.PayloadNames.IndexOf("requestId")]));
            Assert.AreEqual(new[] { "Submit", "Poll", "Poll", "Poll" }, results.Select(e => e.Payload[e.PayloadNames.IndexOf("phase")]));
        }

        [Test]
        public async Task RetryOnRefusalButNotAfterUnknownExecution()
        {
            int n = 0;
            var transport = new MockTransport(_ => ++n == 1 ? throw new SocketException((int)SocketError.ConnectionRefused) : Accepted());
            using var client = CreateClient(transport);
            Assert.AreEqual("second", (await WriteAsync(client)).Reference.LedgerName);
            Assert.AreEqual(new[] { First, Second }, transport.Requests.Select(r => r.Uri.Host));

            var lost = new MockTransport(r => r.Uri.Host == First ? throw new IOException("Response lost") : Accepted());
            using var ordered = CreateClient(lost, new ConfidentialLedgerSetClientOptions { WriteStrategy = ConfidentialLedgerWriteStrategy.Ordered });
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(ordered));
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Uncertain, error.Outcome);
            Assert.AreEqual(new[] { "first" }, error.UncertainAttempts);
            Assert.AreEqual(1, lost.Requests.Count);
            Assert.AreEqual("second", (await WriteAsync(ordered)).Reference.LedgerName);
        }

        [Test]
        public void ClaimsChallengeAndApplicationRejectionNeverMoveTheWrite()
        {
            var transport = new MockTransport(new MockResponse(401)
                .AddHeader("WWW-Authenticate", "Bearer authorization_uri=\"https://login.microsoftonline.com/\", error=\"insufficient_claims\", claims=\"e30=\""), Accepted());
            var contexts = new List<TokenRequestContext>();
            var credential = new MockCredential { GetTokenCallback = (context, _) => contexts.Add(context) };
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions { IsAmbiguousWriteRetryEnabled = true }, credential: credential);
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client));
            Assert.AreEqual(401, error.Status);
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Rejected, error.Outcome);
            Assert.AreEqual(First, transport.SingleRequest.Uri.Host);
            Assert.IsFalse(contexts.Single().IsCaeEnabled);
        }

        [Test]
        public async Task ChildCanAnswerAClaimsChallengeWithoutEnablingCaeForResumedPolls()
        {
            static MockResponse Challenge() => new MockResponse(401)
                .AddHeader("WWW-Authenticate", "Bearer error=\"insufficient_claims\", claims=\"e30=\"");

            var transport = new MockTransport(Challenge(), Status("Committed"), Challenge());
            var contexts = new List<TokenRequestContext>();
            var credential = new MockCredential { GetTokenCallback = (context, _) => contexts.Add(context) };
            using var client = CreateClient(transport, credential: credential);
            var child = client.GetLedgerClient("first");
            var status = IsAsync ? await child.GetTransactionStatusAsync("7.42") : child.GetTransactionStatus("7.42");
            Assert.AreEqual(TransactionState.Committed, status.Value.State);

            var saved = new ConfidentialLedgerEntryReference("first", "7.42").ToString();
            var operation = new ConfidentialLedgerWriteOperation(client, saved);
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(async () =>
            {
                if (IsAsync)
                {
                    await operation.UpdateStatusAsync();
                }
                else
                {
                    operation.UpdateStatus();
                }
            });
            Assert.AreEqual(401, error.Status);
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Accepted, error.Outcome);
            Assert.AreEqual(new[] { false, true, false }, contexts.Select(c => c.IsCaeEnabled));
            Assert.AreEqual(new[] { null, "{}", null }, contexts.Select(c => c.Claims));
            Assert.AreEqual(3, transport.Requests.Count);
            Assert.That(transport.Requests.Select(r => r.Method), Is.All.EqualTo(RequestMethod.Get));
        }

        [Test]
        public void CredentialFailureIsNotClassifiedAsAConnectionFailure()
        {
            var credential = new MockCredential { GetTokenCallback = (_, _) => throw new IOException("Token unavailable") };
            var transport = new MockTransport(Accepted());
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions { IsAmbiguousWriteRetryEnabled = true }, credential: credential);
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client));
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.NotSubmitted, error.Outcome);
            Assert.AreEqual(ConfidentialLedgerWritePhase.Authenticate, error.Phase);
            Assert.AreEqual("first", error.LedgerName);
            Assert.IsEmpty(error.UncertainAttempts);
            Assert.IsEmpty(transport.Requests);
        }

        [Test]
        public void AttemptTimeoutDuringSendPreservesUncertaintyWithoutOverlappingAnotherSend()
        {
            var transport = MockTransport.FromMessageCallback(message =>
            {
                if (!message.CancellationToken.WaitHandle.WaitOne(TimeSpan.FromSeconds(5)))
                {
                    throw new InvalidOperationException("The attempt did not receive cancellation.");
                }
                throw new OperationCanceledException(message.CancellationToken);
            });
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions { AttemptTimeout = TimeSpan.FromMilliseconds(200) });
            var elapsed = Stopwatch.StartNew();
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client));
            Assert.IsInstanceOf<TimeoutException>(error.InnerException);
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Uncertain, error.Outcome);
            Assert.AreEqual(new[] { "first" }, error.UncertainAttempts);
            Assert.AreEqual(First, transport.SingleRequest.Uri.Host);
            Assert.Less(elapsed.Elapsed, TimeSpan.FromSeconds(5));
        }

        [Test]
        public async Task ChildRetainsNativeRetriesAndNeverUsesAnotherLedger()
        {
            var transport = new MockTransport(new MockResponse(503), Accepted());
            using var client = CreateClient(transport);
            var child = client.GetLedgerClient("first");
            var entry = new LedgerEntry("record");
            var result = IsAsync ? await child.CreateLedgerEntryAsync(entry) : child.CreateLedgerEntry(entry);
            Assert.AreEqual("7.42", result.Value.TransactionId);
            Assert.AreEqual(new[] { First, First }, transport.Requests.Select(r => r.Uri.Host));
        }

        [Test]
        public async Task ChildRequestPoliciesRunOnTheAuthenticatedPrimaryHop()
        {
            var transport = new MockTransport(new MockResponse(307).AddHeader("Location", "https://node." + First + "/app/transactions"), Accepted());
            using var client = CreateClient(transport);
            var child = client.GetLedgerClient("first");
            var context = new RequestContext();
            context.AddPolicy(new StampHostPolicy(), HttpPipelinePosition.PerRetry);
            using var content = RequestContent.Create("{}");
            using var response = IsAsync ? await child.CreateLedgerEntryAsync(content, context: context) : child.CreateLedgerEntry(content, context: context);
            Assert.AreEqual(2, transport.Requests.Count);
            var primary = transport.Requests.Last();
            Assert.IsTrue(primary.Headers.Contains("Authorization"));
            Assert.IsTrue(primary.Headers.TryGetValue("x-test-host", out string host));
            Assert.AreEqual("node." + First, host);
        }

        private sealed class StampHostPolicy : HttpPipelineSynchronousPolicy
        {
            public override void OnSendingRequest(HttpMessage message) =>
                message.Request.Headers.SetValue("x-test-host", message.Request.Uri.Host);
        }

        [TestCase(null, "subledger:0")]
        [TestCase("other", null)]
        public void CancellationStillReconcilesTheReturnedCollection(string collection, string expected)
        {
            using var source = new CancellationTokenSource();
            var transport = new MockTransport(_ =>
            {
                source.Cancel();
                return Accepted();
            });
            using var client = CreateClient(transport);
            var entry = new LedgerEntry("event");
            var error = Assert.CatchAsync<OperationCanceledException>(async () =>
            {
                if (IsAsync)
                {
                    await client.PostLedgerEntryAsync(WaitUntil.Completed, entry, collection, cancellationToken: source.Token);
                }
                else
                {
                    client.PostLedgerEntry(WaitUntil.Completed, entry, collection, cancellationToken: source.Token);
                }
            });
            var context = (ConfidentialLedgerWriteException)error.InnerException;
            Assert.AreEqual("7.42", context.TransactionId);
            Assert.AreEqual(expected == null, context.Reference == null);
            Assert.AreEqual(expected, context.Reference?.CollectionId);
            Assert.AreEqual(First, transport.SingleRequest.Uri.Host);
        }

        [Test]
        public async Task EarlierUncertaintySurvivesDefinitiveInvalidation([Values] WaitUntil wait)
        {
            var transport = new MockTransport(new MockResponse(503), Accepted(),
                new MockResponse(404).SetContent("{\"error\":{\"code\":\"InvalidTransactionId\"}}"), Accepted());
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            ConfidentialLedgerWriteException error;
            if (wait == WaitUntil.Completed)
            {
                error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client, wait));
            }
            else
            {
                var operation = await WriteAsync(client, wait);
                Assert.Throws<InvalidOperationException>(() => _ = operation.Value);
                error = IsAsync
                    ? Assert.ThrowsAsync<ConfidentialLedgerWriteException>(async () => await operation.UpdateStatusAsync())
                    : Assert.Throws<ConfidentialLedgerWriteException>(() => operation.UpdateStatus());
                Assert.IsTrue(operation.HasCompleted);
                Assert.IsFalse(operation.HasValue);
                Assert.AreSame(error.ServiceResponse, operation.GetRawResponse());
                Assert.AreSame(error, Assert.Throws<ConfidentialLedgerWriteException>(() => _ = operation.Value));
                Assert.AreSame(error, Assert.Throws<ConfidentialLedgerWriteException>(() => operation.WaitForCompletion()));
                var canceled = Assert.Throws<OperationCanceledException>(() => operation.UpdateStatus(new CancellationToken(true)));
                Assert.AreSame(error, canceled.InnerException);
            }
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Invalidated, error.Outcome);
            Assert.AreEqual(ConfidentialLedgerWritePhase.Poll, error.Phase);
            Assert.AreEqual("second", error.Reference.LedgerName);
            Assert.AreEqual("7.42", error.TransactionId);
            Assert.AreEqual("InvalidTransactionId", error.ErrorCode);
            Assert.AreEqual(new[] { "first" }, error.UncertainAttempts);
            Assert.AreEqual(new[] { First, Second, Second }, transport.Requests.Select(r => r.Uri.Host));
            Assert.AreEqual(RequestMethod.Get, transport.Requests.Last().Method);
        }

        [Test]
        public void MockedFailureRejectsUndefinedOutcome()
        {
            var failure = new RequestFailedException(503, "Unavailable");
            var error = Assert.Throws<ArgumentException>(() => new ConfidentialLedgerWriteException(
                failure, (ConfidentialLedgerWriteOutcome)(-1), ConfidentialLedgerWritePhase.Submit));
            Assert.AreEqual("outcome", error.ParamName);
        }

        [Test]
        public void MockedAcceptedFailureCanBeCheckpointedByTheApplication()
        {
            var reference = new ConfidentialLedgerEntryReference("first", "7.42", "orders");
            var failure = new RequestFailedException(new MockResponse(503));
            var error = new ConfidentialLedgerWriteException(failure, ConfidentialLedgerWriteOutcome.Accepted, ConfidentialLedgerWritePhase.Poll, reference);
            var client = new Mock<ConfidentialLedgerSetClient>();
            client.Setup(c => c.PostLedgerEntryAsync(WaitUntil.Started, It.IsAny<LedgerEntry>(), "orders", null, default))
                .ThrowsAsync(error);

            ConfidentialLedgerWriteException recorded = null;
            Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => samples.LedgerSetSamples.AppendAsync(
                client.Object, "order-1", (_, _) => throw new InvalidOperationException(), ex => recorded = ex, default));
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Accepted, recorded.Outcome);
            Assert.AreEqual(ConfidentialLedgerWritePhase.Poll, recorded.Phase);
            Assert.AreEqual("first", recorded.LedgerName);
            Assert.AreEqual("7.42", recorded.TransactionId);
            Assert.AreEqual(reference.ToString(), recorded.Reference.ToString());
            Assert.AreSame(failure.GetRawResponse(), recorded.ServiceResponse);
            Assert.IsEmpty(recorded.UncertainAttempts);
        }

        [Test]
        public async Task SampleCheckpointsBeforeWaitingAndReadsTheOriginalCollectionAfterRestart()
        {
            string saved = null;
            var transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Post)
                {
                    return Accepted().SetContent("{\"collectionId\":\"orders\"}");
                }
                if (saved == null)
                {
                    throw new InvalidOperationException("No checkpoint before the first poll.");
                }
                return request.Uri.Path.EndsWith("/status", StringComparison.Ordinal)
                    ? Status("Committed")
                    : new MockResponse(200).SetContent("{\"state\":\"Ready\",\"entry\":{\"contents\":\"order-1\"}}");
            });
            using (var client = CreateClient(transport))
            {
                await samples.LedgerSetSamples.AppendAsync(client, "order-1", (id, _) =>
                {
                    saved = id;
                    return Task.CompletedTask;
                }, error => Assert.Fail(error.Message), default);
            }
            using var replacement = CreateClient(transport, destinations: new[] { B, ConfidentialLedgerDestination.Read(A.Endpoint) });
            var result = await samples.LedgerSetSamples.ResumeAndReadAsync(replacement, saved, default);
            Assert.AreEqual("order-1", result.Entry.Contents);
            Assert.AreEqual(1, transport.Requests.Count(r => r.Method == RequestMethod.Post));
            Assert.That(transport.Requests.Select(r => r.Uri.Host), Is.All.EqualTo(First));
            StringAssert.Contains("collectionId=orders", transport.Requests.Last().Uri.ToUri().Query);
        }

        [Test]
        public async Task ReceiptSampleChecksTheImplicitDefaultAfterRecoveringAnAcceptedWrite()
        {
            static MockResponse Receipt(string collection) => new MockResponse(200).SetContent(
                "{\"state\":\"Ready\",\"transactionId\":\"7.42\",\"receipt\":{},\"applicationClaims\":[" +
                "{\"kind\":\"LedgerEntry\",\"ledgerEntry\":{\"collectionId\":\"" + collection + "\",\"contents\":\"order-1\"}}]}");

            var transport = new MockTransport(new MockResponse(500).AddHeader("x-ms-ccf-transaction-id", "7.42"),
                Status("Committed"), Receipt("subledger:0"), Receipt("other"));
            using var client = CreateClient(transport);
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client));
            Assert.IsNull(error.Reference.CollectionId);
            var operation = new ConfidentialLedgerWriteOperation(client, error.Reference.ToString());
            await operation.WaitForCompletionAsync();

            var receipt = samples.LedgerSetSamples.GetReceiptWithExpectedClaim(client, operation.Id, "order-1");
            Assert.AreEqual("7.42", receipt.TransactionId);
            Assert.Throws<InvalidOperationException>(() => samples.LedgerSetSamples.GetReceiptWithExpectedClaim(client, operation.Id, "order-1"));
            Assert.AreEqual(1, transport.Requests.Count(r => r.Method == RequestMethod.Post));
        }

        [Test]
        public async Task ResumeUsesOriginalLedgerAfterMembershipChange()
        {
            var transport = new MockTransport(Accepted(), new MockResponse(406),
                new MockResponse(404).SetContent("{\"error\":{\"code\":\"UnknownLedgerEntry\"}}"),
                Status("Pending"), Status("Committed").AddHeader("x-ms-ccf-transaction-id", "9.99"));
            string saved;
            using (var first = CreateClient(transport))
            {
                var operation = await WriteAsync(first);
                saved = operation.Id;
                Assert.AreEqual("subledger:0", operation.Reference.CollectionId);
                Assert.AreEqual(1, transport.Requests.Count);
            }
            using var replacement = CreateClient(transport, destinations: new[] { B, ConfidentialLedgerDestination.Read(A.Endpoint) });
            var resumed = new ConfidentialLedgerWriteOperation(replacement, saved);
            Assert.Throws<InvalidOperationException>(() => resumed.GetRawResponse());
            var response = IsAsync ? await resumed.WaitForCompletionAsync() : resumed.WaitForCompletion();
            Assert.IsTrue(resumed.HasValue);
            Assert.AreEqual("7.42", response.Value.WriteResult.TransactionId);
            Assert.AreEqual("subledger:0", response.Value.WriteResult.CollectionId);
            Assert.AreEqual(saved, resumed.Id);
            Assert.AreEqual(5, transport.Requests.Count);
            foreach (var request in transport.Requests.Skip(1))
            {
                Assert.AreEqual(RequestMethod.Get, request.Method);
                Assert.AreEqual(First, request.Uri.Host);
                Assert.AreEqual("/app/transactions/7.42/status", request.Uri.Path);
            }
        }

        [TestCase("Unexpected", "7.42")]
        [TestCase("Committ\\u0000ed", "7.42")]
        [TestCase("Committed", "7.43")]
        public void UnexpectedStatusIsNotCommitment(string state, string id)
        {
            var transport = new MockTransport(Accepted(), Status(state, id));
            using var client = CreateClient(transport);
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client, WaitUntil.Completed));
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Accepted, error.Outcome);
            Assert.AreEqual("7.42", error.Reference.TransactionId);
            Assert.AreEqual(2, transport.Requests.Count);
        }

        [TestCase(404, "{\"error\":{\"code\":\"UnknownLedgerEntry\",\"code\":\"InvalidTransactionId\"}}")]
        [TestCase(200, "{\"transactionId\":\"7.42\",\"state\":\"Pending\",\"state\":\"Committed\"}")]
        public async Task ContradictoryStatusCannotFinalizeTheOperation(int status, string content)
        {
            var transport = new MockTransport(Accepted(), new MockResponse(status).SetContent(content), Status("Committed"));
            using var client = CreateClient(transport);
            var operation = await WriteAsync(client);
            if (status == 404)
            {
                await operation.UpdateStatusAsync();
            }
            else
            {
                var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(async () => await operation.UpdateStatusAsync());
                Assert.AreEqual(ConfidentialLedgerWriteOutcome.Accepted, error.Outcome);
            }
            Assert.IsFalse(operation.HasCompleted);
            Assert.Throws<InvalidOperationException>(() => _ = operation.Value);
            Assert.AreEqual("7.42", (await operation.WaitForCompletionAsync()).Value.Reference.TransactionId);
            Assert.AreEqual(1, transport.Requests.Count(r => r.Method == RequestMethod.Post));
        }

        [Test]
        public void PollingNotFoundIsBoundedAndNeverImpliesRollback()
        {
            var transport = new MockTransport(Accepted(), new MockResponse(404), new MockResponse(404), new MockResponse(404), new MockResponse(404));
            using var client = CreateClient(transport);
            TimeSpan start = _elapsed;
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client, WaitUntil.Completed));
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Accepted, error.Outcome);
            Assert.AreEqual(404, error.Status);
            Assert.AreEqual(5, transport.Requests.Count);
            Assert.AreEqual(TimeSpan.FromSeconds(3), _elapsed - start);
        }

        [TestCase("FrontendNotOpen", "second")]
        [TestCase("UnknownLedgerEntry", "first")]
        public async Task ClosedFrontendDuringPollingOnlyMovesLaterWrites(string code, string next)
        {
            var failure = new MockResponse(404).SetContent($"{{\"error\":{{\"code\":\"{code}\"}}}}");
            var transport = new MockTransport(Accepted(), failure, Accepted(), Status("Committed"));
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions { WriteStrategy = ConfidentialLedgerWriteStrategy.Ordered });
            var operation = await WriteAsync(client, name: "first");
            var response = IsAsync ? await operation.UpdateStatusAsync() : operation.UpdateStatus();
            Assert.AreEqual(404, response.Status);
            Assert.IsFalse(operation.HasCompleted);
            Assert.AreEqual(next, (await WriteAsync(client)).Reference.LedgerName);
            var result = IsAsync ? await operation.WaitForCompletionAsync() : operation.WaitForCompletion();
            Assert.AreEqual("first", result.Value.Reference.LedgerName);
            Assert.AreEqual(First, transport.Requests.Last().Uri.Host);
        }

        [Test]
        public async Task TransientFailureBreaksTheSequenceOfNotFoundResponses()
        {
            var transport = new MockTransport(Accepted(), new MockResponse(404), new MockResponse(404), new MockResponse(503),
                new MockResponse(404), new MockResponse(404), Status("Committed"));
            using var client = CreateClient(transport);
            var operation = await WriteAsync(client, WaitUntil.Completed);
            Assert.AreEqual("7.42", operation.Value.Reference.TransactionId);
            Assert.AreEqual(1, transport.Requests.Count(r => r.Method == RequestMethod.Post));
            Assert.That(transport.Requests.Select(r => r.Uri.Host), Is.All.EqualTo(First));
        }

        [TestCase(null, First)]
        [TestCase("FrontendNotOpen", First)]
        [TestCase("NotFound", "node-1." + First)]
        public async Task PrimaryCacheIsPerLedgerAndClearedWhenTheNodeIsUnavailable(string code, string nextHost)
        {
            int request = 0;
            var transport = new MockTransport(_ => ++request switch
            {
                1 => new MockResponse(308).AddHeader("Location", "https://node-1." + First + "/app/transactions"),
                4 when code == null => throw new SocketException((int)SocketError.ConnectionRefused),
                4 => new MockResponse(404).SetContent($"{{\"error\":{{\"code\":\"{code}\"}}}}"),
                _ => Accepted()
            });
            using var client = CreateClient(transport);
            await WriteAsync(client, name: "first");
            await WriteAsync(client, name: "second");
            Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client, name: "first"));
            await WriteAsync(client, name: "first");
            Assert.AreEqual(new[] { First, "node-1." + First, Second, "node-1." + First, nextHost }, transport.Requests.Select(r => r.Uri.Host));
        }

        [Test]
        public async Task ClosedFrontendAfterRedirectClearsThePreviouslyCachedPrimary()
        {
            const string previous = "node-1." + First;
            const string current = "node-2." + First;
            var transport = new MockTransport(
                new MockResponse(307).AddHeader("Location", "https://" + previous + "/app/transactions"),
                Accepted(),
                new MockResponse(307).AddHeader("Location", "https://" + current + "/app/transactions"),
                new MockResponse(404).SetContent("{\"error\":{\"code\":\"FrontendNotOpen\"}}"),
                Accepted());
            using var client = CreateClient(transport);
            await WriteAsync(client, name: "first");
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client, name: "first"));
            Assert.AreEqual("FrontendNotOpen", error.ErrorCode);
            await WriteAsync(client, name: "first");
            Assert.AreEqual(new[] { First, previous, previous, current, First }, transport.Requests.Select(r => r.Uri.Host));
        }

        [TestCase(200, null, "{}")]
        [TestCase(200, "not-an-id", "{}")]
        [TestCase(200, "7.42", "{\"collectionId\":\"other\"}")]
        [TestCase(200, "7.42", "{\"collectionId\":\"orders\",\"collectionId\":\"other\"}")]
        [TestCase(500, "7.42", "{}")]
        public void AcceptancePreventsReplayEvenWithMalformedOrFailedResponse(int status, string id, string body)
        {
            var response = new MockResponse(status).SetContent(body);
            if (id != null)
            {
                response.AddHeader("x-ms-ccf-transaction-id", id);
            }
            var transport = new MockTransport(response, Accepted());
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client));
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Accepted, error.Outcome);
            Assert.AreEqual(id == "7.42" ? id : null, error.TransactionId);
            Assert.AreEqual(status == 500 ? id : null, error.Reference?.TransactionId);
            Assert.AreEqual(1, transport.Requests.Count);
        }

        [Test]
        public async Task TransientPollFailureDoesNotErasePendingResponsesForCooldown()
        {
            var transport = new MockTransport(Accepted(), Status("Pending"), new MockResponse(503), Status("Pending"),
                Accepted(), Status("Committed"));
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions
            {
                WriteStrategy = ConfidentialLedgerWriteStrategy.Ordered,
                OperationTimeout = TimeSpan.FromSeconds(3)
            });
            var operation = await WriteAsync(client, name: "first");
            TimeSpan interval = TimeSpan.FromSeconds(1);
            var error = IsAsync
                ? Assert.ThrowsAsync<ConfidentialLedgerWriteException>(async () => await operation.WaitForCompletionAsync(interval))
                : Assert.Throws<ConfidentialLedgerWriteException>(() => operation.WaitForCompletion(interval));
            Assert.IsInstanceOf<TimeoutException>(error.InnerException);
            Assert.AreEqual(ConfidentialLedgerWriteOutcome.Accepted, error.Outcome);
            Assert.AreEqual("second", (await WriteAsync(client)).Reference.LedgerName);

            var resumed = new ConfidentialLedgerWriteOperation(client, error.Reference.ToString());
            var result = IsAsync ? await resumed.WaitForCompletionAsync() : resumed.WaitForCompletion();
            Assert.AreEqual(operation.Id, result.Value.Reference.ToString());
            Assert.AreEqual(new[] { First, Second }, transport.Requests.Where(r => r.Method == RequestMethod.Post).Select(r => r.Uri.Host));
            Assert.That(transport.Requests.Where(r => r.Method == RequestMethod.Get).Select(r => r.Uri.Host), Is.All.EqualTo(First));
        }

        [Test]
        public async Task NamedCompletionOutageChangesOnlySubsequentAutomaticPlacement()
        {
            var transport = new MockTransport(Accepted(), new MockResponse(503).AddHeader("Retry-After", "120"), Accepted());
            using var client = CreateClient(transport, new ConfidentialLedgerSetClientOptions { WriteStrategy = ConfidentialLedgerWriteStrategy.Ordered });
            var error = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(() => WriteAsync(client, WaitUntil.Completed, "first"));
            Assert.AreEqual("first", error.Reference.LedgerName);
            var resumed = new ConfidentialLedgerWriteOperation(client, error.Reference.ToString());
            var blocked = Assert.ThrowsAsync<ConfidentialLedgerWriteException>(async () => await resumed.UpdateStatusAsync());
            Assert.IsInstanceOf<TimeoutException>(blocked.InnerException);
            Assert.AreEqual(error.Reference.ToString(), blocked.Reference.ToString());
            Assert.AreEqual("second", (await WriteAsync(client)).Reference.LedgerName);
            Assert.AreEqual(new[] { First, First, Second }, transport.Requests.Select(r => r.Uri.Host));
        }

        [Test]
        public async Task ReadsDoNotConsultOtherLedgersAndPagesCannotEscape()
        {
            var transport = new MockTransport(r => new MockResponse(200).SetContent(
                $"{{\"state\":\"Ready\",\"entry\":{{\"contents\":\"{r.Uri.Host}\",\"transactionId\":\"7.42\"}}}}"));
            using var client = CreateClient(transport);
            foreach (var destination in new[] { A, B })
            {
                var reference = new ConfidentialLedgerEntryReference(destination.LedgerName, "7.42", Collection);
                var response = IsAsync ? await client.GetLedgerEntryAsync(reference) : client.GetLedgerEntry(reference);
                Assert.AreEqual(destination.Endpoint.Host, response.Value.Entry.Contents);
                StringAssert.Contains(Uri.EscapeDataString(Collection), transport.Requests.Last().Uri.ToUri().Query);
            }
            var first = client.GetLedgerClient("first");
            Assert.Throws<InvalidDataException>(() => first.GetLedgerEntries().AsPages(B.Endpoint + "app/transactions").First());
            Assert.AreEqual(2, transport.Requests.Count);
        }

        [Test]
        public void RejectUnknownDestinationAndHooksBeforeSending()
        {
            var transport = new MockTransport(Accepted());
            using var client = CreateClient(transport);
            Assert.Throws<ArgumentNullException>(() => client.PostEntryToLedger(WaitUntil.Started, null, new LedgerEntry("x")));
            Assert.Throws<ArgumentException>(() => client.PostEntryToLedger(WaitUntil.Started, "missing", new LedgerEntry("x")));
            var reference = new ConfidentialLedgerEntryReference("missing", "7.42");
            var error = IsAsync ? Assert.ThrowsAsync<ArgumentException>(() => client.GetLedgerEntryAsync(reference))
                : Assert.Throws<ArgumentException>(() => client.GetLedgerEntry(reference));
            Assert.AreEqual("reference", error.ParamName);
            Assert.Throws<ArgumentException>(() => client.PostLedgerEntry(WaitUntil.Started,
                new LedgerEntry("x") { PostHooks = { new UserDefinedFunctionHook("example") } }));
            Assert.Throws<FormatException>(() => ConfidentialLedgerEntryReference.Parse("7.42"));
            Assert.Throws<FormatException>(() => ConfidentialLedgerEntryReference.Parse(
                "{\"v\":1,\"product\":\"MST\",\"ledger\":\"first\",\"entryId\":\"7.42\"}"));
            Assert.IsEmpty(transport.Requests);
        }
    }
}
