// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Formats.Cbor;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Moq;
using NUnit.Framework;

namespace Azure.Security.CodeTransparency.Tests
{
    public class CodeTransparencySetClientTests : ClientTestBase
    {
        private const string A = "one.confidential-ledger.azure.com";
        private const string B = "two.confidential-ledger.azure.com";
        private static readonly CodeTransparencyDestination First = CodeTransparencyDestination.ReadWrite(new Uri("https://" + A));
        private static readonly CodeTransparencyDestination Second = CodeTransparencyDestination.ReadWrite(new Uri("https://" + B));
        private static readonly CodeTransparencyDestination History = CodeTransparencyDestination.Read(new Uri("https://old.confidential-ledger.azure.com"));
        private static readonly BinaryData Statement = BinaryData.FromString("signed bytes");
        private TimeSpan _now;

        public CodeTransparencySetClientTests(bool isAsync) : base(isAsync) { }

#if NET8_0_OR_GREATER
        [Test]
        public Task ConcurrentRotationAndFailedIdentityLookup() =>
            Ledger.Tests.LedgerTlsScenarios.RefreshUnderLoadAsync((cert, pin) => CodeTransparencyClient.IsChainRootedIn(cert, pin, static () => DateTime.Now));

        [Test]
        public Task TlsExchange([Values] Ledger.Tests.LedgerTlsScenario scenario) =>
            Ledger.Tests.LedgerTlsScenarios.ExchangeAsync(scenario, IsAsync, false, (cert, pin) => CodeTransparencyClient.IsChainRootedIn(cert, pin, static () => DateTime.Now));
#endif

        private CodeTransparencySetClient CreateClient(MockTransport transport, CodeTransparencySetClientOptions options = null,
            AzureKeyCredential credential = null, CodeTransparencyDestination[] destinations = null)
        {
            options ??= new CodeTransparencySetClientOptions { MaxAdditionalPasses = 0 };
            options.Settings.TestTransport = _ => transport;
            options.Settings.Clock = () => _now;
            options.Settings.TestDelay = delay => _now += delay;
            destinations ??= new[] { First, Second, History };
            return credential == null ? new CodeTransparencySetClient(destinations, options) : new CodeTransparencySetClient(destinations, credential, options);
        }

        private static MockResponse Accepted(string id = "8.198") =>
            new MockResponse(303).AddHeader("Location", "/entries/" + id).AddHeader("x-ms-ccf-transaction-id", id);

        private static byte[] ReadReceipt()
        {
            var assembly = typeof(CodeTransparencySetClientTests).Assembly;
            using Stream stream = assembly.GetManifestResourceStream(assembly.GetManifestResourceNames().Single(n => n.EndsWith(".receipt.cose", StringComparison.Ordinal)));
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            return buffer.ToArray();
        }

        private async Task<CodeTransparencyRegistrationOperation> RegisterAsync(CodeTransparencySetClient client, WaitUntil wait = WaitUntil.Started,
            string ledger = null, CancellationToken cancellationToken = default)
        {
            if (ledger != null)
            {
                return IsAsync ? await client.CreateEntryOnLedgerAsync(wait, ledger, Statement, cancellationToken)
                    : client.CreateEntryOnLedger(wait, ledger, Statement, cancellationToken);
            }
            return IsAsync ? await client.CreateEntryAsync(wait, Statement, cancellationToken) : client.CreateEntry(wait, Statement, cancellationToken);
        }

        [Test]
        public void UnsupportedRetryModeIdentifiesInvalidOptions()
        {
            var options = new CodeTransparencySetClientOptions { RetryMode = (RetryMode)(-1) };
            var error = Assert.Throws<ArgumentOutOfRangeException>(() => CreateClient(new MockTransport(), options));
            Assert.AreEqual("options", error.ParamName);
            StringAssert.Contains(nameof(options.RetryMode), error.Message);
        }

        [TestCase(307)]
        [TestCase(308)]
        public async Task PrimaryRedirectThenDeferredRegistrationPollsWithFreshBodylessGets(int redirect)
        {
            var jwt = new AzureKeyCredential(Guid.NewGuid().ToString());
            var receipt = ReadReceipt();
            var completed = new MockResponse(200);
            completed.SetContent(receipt);
            var bodies = new List<byte[]>();
            var transport = new MockTransport(request =>
            {
                using var buffer = new MemoryStream();
                request.Content?.WriteTo(buffer, default);
                bodies.Add(request.Content == null ? null : buffer.ToArray());
                return bodies.Count switch
                {
                    1 => new MockResponse(redirect).AddHeader("Location", "https://primary." + A + "/entries"),
                    2 => Accepted(),
                    3 => new MockResponse(302),
                    _ => completed
                };
            });
            using var client = CreateClient(transport, credential: jwt);
            var operation = await RegisterAsync(client);
            Assert.IsFalse(operation.HasCompleted);
            Assert.AreEqual("one", operation.Reference.LedgerName);
            Assert.AreEqual(303, operation.GetRawResponse().Status);
            Assert.AreEqual(2, transport.Requests.Count);

            string firstToken = jwt.Key;
            jwt.Update(Guid.NewGuid().ToString());
            var response = IsAsync ? await operation.WaitForCompletionAsync() : operation.WaitForCompletion();
            Assert.AreEqual(receipt, response.Value.Receipt.ToArray());
            Assert.AreEqual("8.198", response.Value.Reference.EntryId);
            Assert.AreEqual(200, response.GetRawResponse().Status);
            Assert.AreEqual(new[] { A, "primary." + A, A, A }, transport.Requests.Select(r => r.Uri.Host));
            Assert.AreEqual(new[] { Statement.ToArray(), Statement.ToArray(), null, null }, bodies);
            foreach (var request in transport.Requests)
            {
                bool post = request.Method == RequestMethod.Post;
                Assert.AreEqual(post ? "/entries" : "/entries/8.198", request.Uri.Path);
                Assert.AreEqual("?api-version=2026-03-26", request.Uri.ToUri().Query);
                Assert.IsTrue(request.Headers.TryGetValue("Authorization", out string authorization));
                Assert.AreEqual("Bearer " + (post ? firstToken : jwt.Key), authorization);
            }
        }

        [Test]
        public void MockedFailureRejectsUndefinedOutcome()
        {
            var failure = new RequestFailedException(503, "Unavailable");
            var error = Assert.Throws<ArgumentException>(() => new CodeTransparencyRegistrationException(
                failure, (CodeTransparencyRegistrationOutcome)(-1), CodeTransparencyRegistrationPhase.Submit));
            Assert.AreEqual("outcome", error.ParamName);
        }

        [Test]
        public void MockedUncertainFailurePreservesEveryAttemptForReconciliation()
        {
            var attempts = new[] { "one", "two", "one" };
            var error = new CodeTransparencyRegistrationException(new RequestFailedException(503, "Unavailable"),
                CodeTransparencyRegistrationOutcome.Uncertain, CodeTransparencyRegistrationPhase.Submit, ledgerName: "one", uncertainAttempts: attempts);
            attempts[0] = "changed";
            var client = new Mock<CodeTransparencySetClient>();
            client.Setup(c => c.CreateEntryAsync(WaitUntil.Started, Statement, default)).ThrowsAsync(error);

            CodeTransparencyRegistrationException recorded = null;
            Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => Samples.LedgerSetSamples.RegisterAndVerifyAsync(
                client.Object, Statement, (_, _) => throw new InvalidOperationException(), ex => recorded = ex, default));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Uncertain, recorded.Outcome);
            Assert.AreEqual(CodeTransparencyRegistrationPhase.Submit, recorded.Phase);
            Assert.AreEqual(503, recorded.Status);
            Assert.AreEqual("one", recorded.LedgerName);
            Assert.IsNull(recorded.Reference);
            Assert.AreEqual(new[] { "one", "two", "one" }, recorded.UncertainAttempts);
        }

        [Test]
        public async Task ReceiptAndIdCanAlsoArriveInInitialResponse()
        {
            var response = new MockResponse(201);
            response.SetContent(ReadReceipt());
            var transport = new MockTransport(response);
            using var client = CreateClient(transport);
            var operation = await RegisterAsync(client, WaitUntil.Completed);
            Assert.IsTrue(operation.HasValue);
            Assert.AreEqual("8.198", operation.Reference.EntryId);
            Assert.AreEqual(1, transport.Requests.Count);
            Assert.IsFalse(transport.SingleRequest.Headers.Contains("Authorization"));
        }

        [Test]
        public async Task InterruptedInlineReceiptRetainsLocationAndCoolsOnlyFutureWrites()
        {
            var partial = new MockResponse(201).AddHeader("Location", "/entries/8.198");
            partial.ContentStream = new Ledger.Tests.LedgerConnectionTests.BrokenStream();
            var transport = new MockTransport(partial, Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions
            {
                IsAmbiguousWriteRetryEnabled = true,
                WriteStrategy = CodeTransparencyWriteStrategy.Ordered
            });
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, WaitUntil.Completed));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.AreEqual(CodeTransparencyRegistrationPhase.Submit, error.Phase);
            Assert.AreEqual("8.198", error.Reference.EntryId);
            Assert.IsInstanceOf<IOException>(error.InnerException);
            Assert.AreEqual(A, transport.SingleRequest.Uri.Host);
            Assert.AreEqual("two", (await RegisterAsync(client)).Reference.LedgerName);
        }

        [Test]
        public void MismatchedPollReceiptDoesNotEraseTheAcceptedReference()
        {
            var receipt = new MockResponse(200);
            receipt.SetContent(ReadReceipt());
            var transport = new MockTransport(Accepted("7.42"), receipt);
            using var client = CreateClient(transport);
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, WaitUntil.Completed));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.AreEqual("7.42", error.Reference.EntryId);
            Assert.AreEqual(2, transport.Requests.Count);
        }

        [Test]
        public void PointReadRedirectCannotChangeTheRequestedEntry()
        {
            var transport = new MockTransport(new MockResponse(307).AddHeader("Location", "https://primary." + A + "/entries/8.199/statement"),
                new MockResponse(200).SetContent("other entry"));
            using var client = CreateClient(transport);
            var reference = new CodeTransparencyEntryReference("one", "8.198");
            if (IsAsync)
            {
                Assert.ThrowsAsync<InvalidDataException>(() => client.GetEntryStatementAsync(reference));
            }
            else
            {
                Assert.Throws<InvalidDataException>(() => client.GetEntryStatement(reference));
            }
            Assert.AreEqual(A, transport.SingleRequest.Uri.Host);
        }

        [Test]
        public async Task NativeChildStillFollowsSeeOtherAndRetriesPendingReceipts()
        {
            var receipt = new MockResponse(200);
            receipt.SetContent(ReadReceipt());
            var methods = new List<RequestMethod>();
            var transport = new MockTransport(request =>
            {
                methods.Add(request.Method);
                return methods.Count switch { 1 => Accepted(), 2 => new MockResponse(302), _ => receipt };
            });
            using var client = CreateClient(transport);
            var child = client.GetLedgerClient("one");
            var response = IsAsync ? await child.CreateEntryAsync(Statement) : child.CreateEntry(Statement);
            Assert.AreEqual(ReadReceipt(), response.Value.ToArray());
            Assert.AreEqual(new[] { RequestMethod.Post, RequestMethod.Get, RequestMethod.Get }, methods);
            Assert.That(transport.Requests.Select(r => r.Uri.Host), Is.All.EqualTo(A));
        }

        [Test]
        public void LocationAloneIsNotASupportedDeferredRegistration()
        {
            var transport = new MockTransport(new MockResponse(303).AddHeader("Location", "/entries/8.198"), Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, WaitUntil.Completed));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.IsNull(error.Reference);
            Assert.AreEqual(A, transport.SingleRequest.Uri.Host);
        }

        [TestCase(null)]
        [TestCase("/operations/8.198")]
        [TestCase("https://two.confidential-ledger.azure.com/entries/8.198")]
        [TestCase("/entries/8.199")]
        [TestCase("/entries/8.198?api-version=other")]
        public void Unusable303DoesNotAuthorizeAnotherRequest(string location)
        {
            var response = new MockResponse(303).AddHeader("x-ms-ccf-transaction-id", "8.198");
            if (location != null)
            {
                response.AddHeader("Location", location);
            }
            var transport = new MockTransport(response, Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, WaitUntil.Completed));
            Assert.AreEqual("8.198", error.EntryId);
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.AreEqual(location == "/entries/8.199", error.Reference == null);
            Assert.AreEqual(1, transport.Requests.Count);
        }

        [TestCase(408)]
        [TestCase(503)]
        public void AmbiguousResponseOnlyMovesWithExplicitOptIn(int status)
        {
            var transport = new MockTransport(new MockResponse(status), Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions());
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Uncertain, error.Outcome);
            Assert.AreEqual(new[] { "one" }, error.UncertainAttempts);
            Assert.AreEqual(1, transport.Requests.Count);
        }

        [TestCase("FrontendNotOpen", "two")]
        [TestCase("NotFound", "one")]
        public async Task ClosedFrontendAffectsOnlyLaterAutomaticRegistrations(string code, string next)
        {
            var failure = new MockResponse(404).AddHeader("Content-Type", "application/json")
                .SetContent($"{{\"error\":{{\"code\":\"{code}\"}}}}");
            var transport = new MockTransport(failure, Accepted(), Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions
            {
                WriteStrategy = CodeTransparencyWriteStrategy.Ordered,
                IsAmbiguousWriteRetryEnabled = true
            });
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Rejected, error.Outcome);
            Assert.AreEqual(code, error.ErrorCode);
            Assert.AreEqual(A, transport.SingleRequest.Uri.Host);
            Assert.AreEqual(next, (await RegisterAsync(client)).Reference.LedgerName);
            Assert.AreEqual("one", (await RegisterAsync(client, ledger: "one")).Reference.LedgerName);
        }

        [TestCase(201)]
        [TestCase(503)]
        [TestCase(202)]
        public void ObservedIdAlwaysStopsRegistration(int status)
        {
            var transport = new MockTransport(new MockResponse(status).AddHeader("x-ms-ccf-transaction-id", "8.198").SetContent("invalid"), Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.AreEqual("8.198", error.EntryId);
            Assert.AreEqual(1, transport.Requests.Count);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task LostResponsePreservesUncertaintyOnLaterSuccessOrFailure(bool success)
        {
            byte[] bytes = { 1, 2, 3 };
            var copies = new List<byte[]>();
            var transport = new MockTransport(request =>
            {
                using var buffer = new MemoryStream();
                request.Content.WriteTo(buffer, default);
                copies.Add(buffer.ToArray());
                if (copies.Count == 1)
                {
                    bytes[0] = 0;
                    throw new IOException("Lost response");
                }
                return success ? Accepted() : new MockResponse(403);
            });
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            var input = BinaryData.FromBytes(bytes);
            async Task<CodeTransparencyRegistrationOperation> Submit() => IsAsync ? await client.CreateEntryAsync(WaitUntil.Started, input)
                : client.CreateEntry(WaitUntil.Started, input);
            if (success)
            {
                var result = await Submit();
                Assert.AreEqual("two", result.Reference.LedgerName);
                Assert.AreEqual(new[] { "one" }, result.UncertainAttempts);
            }
            else
            {
                var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => Submit());
                Assert.AreEqual("two", error.LedgerName);
                Assert.AreEqual(403, error.Status);
                Assert.AreEqual(new[] { "one" }, error.UncertainAttempts);
            }
            Assert.AreEqual(2, copies.Count);
            Assert.AreEqual(new byte[] { 1, 2, 3 }, copies[0]);
            Assert.AreEqual(copies[0], copies[1]);
        }

        [Test]
        public void InlineReceiptDoesNotOverrideAMalformedTransactionHeader()
        {
            var response = new MockResponse(201).AddHeader("x-ms-ccf-transaction-id", "invalid");
            response.SetContent(ReadReceipt());
            var transport = new MockTransport(response, Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.IsNull(error.Reference);
            Assert.AreEqual(A, transport.SingleRequest.Uri.Host);
        }

        [Test]
        public void OnlyTheConciseProblemTitleIndicatesInvalidation()
        {
            var response = new MockResponse(404).AddHeader("Content-Type", "application/json")
                .SetContent("{\"error\":{\"code\":\"TransactionInvalid\"}}");
            var transport = new MockTransport(Accepted(), response);
            using var client = CreateClient(transport);
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, WaitUntil.Completed));
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.AreEqual("8.198", error.Reference.EntryId);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void CancellationDuringSubmissionPreservesObservedEvidence(bool accepted)
        {
            using var source = new CancellationTokenSource();
            var transport = new MockTransport(_ =>
            {
                source.Cancel();
                return accepted ? Accepted() : throw new OperationCanceledException(source.Token);
            });
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            var error = Assert.CatchAsync<OperationCanceledException>(() => RegisterAsync(client, cancellationToken: source.Token));
            var context = (CodeTransparencyRegistrationException)error.InnerException;
            Assert.AreEqual(accepted ? CodeTransparencyRegistrationOutcome.Accepted : CodeTransparencyRegistrationOutcome.Uncertain, context.Outcome);
            Assert.AreEqual(accepted ? "8.198" : null, context.Reference?.EntryId);
            Assert.AreEqual(accepted ? 0 : 1, context.UncertainAttempts.Count);
            Assert.AreEqual(A, transport.SingleRequest.Uri.Host);
        }

        [TestCase(201)]
        [TestCase(303)]
        public void CancellationStillReconcilesInlineReceiptOrConflictingHeaders(int status)
        {
            var response = new MockResponse(status);
            if (status == 201)
            {
                response.SetContent(ReadReceipt());
            }
            else
            {
                response.AddHeader("x-ms-ccf-transaction-id", "8.198").AddHeader("Location", "/entries/8.199");
            }
            using var source = new CancellationTokenSource();
            var transport = new MockTransport(_ =>
            {
                source.Cancel();
                return response;
            });
            using var client = CreateClient(transport);
            var error = Assert.CatchAsync<OperationCanceledException>(() => RegisterAsync(client, WaitUntil.Completed, cancellationToken: source.Token));
            var context = (CodeTransparencyRegistrationException)error.InnerException;
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, context.Outcome);
            Assert.AreEqual("8.198", context.EntryId);
            Assert.AreEqual(status == 201 ? "8.198" : null, context.Reference?.EntryId);
            Assert.AreEqual(A, transport.SingleRequest.Uri.Host);
        }

        [TestCase(true, false)]
        [TestCase(true, true)]
        [TestCase(false, false)]
        public async Task DuplicateOrTruncatedProblemIsNotDefinitiveInvalidation(bool duplicate, bool alternateEncoding)
        {
            var writer = new CborWriter(CborConformanceMode.Lax);
            writer.WriteStartMap(2);
            writer.WriteInt32(-1);
            writer.WriteTextString("TransactionInvalid");
            if (alternateEncoding)
            {
                writer.WriteEncodedValue(new byte[] { 0x38, 0x00 }); // -1 encoded in two bytes instead of one.
            }
            else
            {
                writer.WriteInt32(duplicate ? -1 : -2);
            }
            writer.WriteTextString("Other");
            writer.WriteEndMap();
            byte[] bytes = writer.Encode();
            var problem = new MockResponse(404).AddHeader("Content-Type", "application/concise-problem-details+cbor");
            problem.SetContent(duplicate ? bytes : bytes.Take(bytes.Length - 1).ToArray());
            var transport = new MockTransport(Accepted(), problem);
            using var client = CreateClient(transport);
            var operation = await RegisterAsync(client);
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(async () => await operation.UpdateStatusAsync());
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.AreEqual(operation.Id, error.Reference.ToString());
            Assert.IsFalse(operation.HasCompleted);
            Assert.Throws<InvalidOperationException>(() => _ = operation.Value);
        }

        [Test]
        public async Task InvalidatedRegistrationIsTerminalAndDoesNotReplay([Values] WaitUntil wait)
        {
            var writer = new CborWriter();
            writer.WriteStartMap(1);
            writer.WriteInt32(-1);
            writer.WriteTextString("TransactionInvalid");
            writer.WriteEndMap();
            var invalid = new MockResponse(404).AddHeader("Content-Type", "application/concise-problem-details+cbor");
            invalid.SetContent(writer.Encode());
            var transport = new MockTransport(Accepted(), invalid, Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { IsAmbiguousWriteRetryEnabled = true });
            CodeTransparencyRegistrationException error;
            if (wait == WaitUntil.Completed)
            {
                error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, wait));
            }
            else
            {
                var operation = await RegisterAsync(client, wait);
                Assert.Throws<InvalidOperationException>(() => _ = operation.Value);
                error = IsAsync
                    ? Assert.ThrowsAsync<CodeTransparencyRegistrationException>(async () => await operation.WaitForCompletionAsync())
                    : Assert.Throws<CodeTransparencyRegistrationException>(() => operation.WaitForCompletion());
                Assert.IsTrue(operation.HasCompleted);
                Assert.IsFalse(operation.HasValue);
                Assert.AreSame(error.ServiceResponse, operation.GetRawResponse());
                Assert.AreSame(error, Assert.Throws<CodeTransparencyRegistrationException>(() => _ = operation.Value));
                Assert.AreSame(error, Assert.ThrowsAsync<CodeTransparencyRegistrationException>(async () => await operation.UpdateStatusAsync()));
            }
            Assert.AreEqual("8.198", error.Reference.EntryId);
            Assert.AreEqual("TransactionInvalid", error.ErrorCode);
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Invalidated, error.Outcome);
            Assert.AreEqual(CodeTransparencyRegistrationPhase.Poll, error.Phase);
            Assert.AreEqual(2, transport.Requests.Count);
        }

        [TestCase(302)]
        [TestCase(408)]
        [TestCase(503)]
        public async Task CompletionDeadlineAffectsOnlyFutureAutomaticWrites(int status)
        {
            var transport = new MockTransport(request => request.Method == RequestMethod.Post ? Accepted() : new MockResponse(status));
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions
            {
                IsAmbiguousWriteRetryEnabled = true,
                WriteStrategy = CodeTransparencyWriteStrategy.Ordered,
                OperationTimeout = TimeSpan.FromSeconds(1)
            });
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, WaitUntil.Completed, "one"));
            Assert.AreEqual("one", error.Reference.LedgerName);
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.Accepted, error.Outcome);
            Assert.GreaterOrEqual(transport.Requests.Count, 3);
            Assert.AreEqual(1, transport.Requests.Count(r => r.Method == RequestMethod.Post));
            Assert.That(transport.Requests.Select(r => r.Uri.Host), Is.All.EqualTo(A));
            Assert.AreEqual("two", (await RegisterAsync(client)).Reference.LedgerName);
            Assert.AreEqual("one", (await RegisterAsync(client, ledger: "one")).Reference.LedgerName);
            _now += TimeSpan.FromSeconds(30);
            Assert.AreEqual("one", (await RegisterAsync(client)).Reference.LedgerName);
        }

        [TestCase(307)]
        [TestCase(303)]
        [TestCase(302)]
        [TestCase(503)]
        public async Task RetryAfterDateDoesNotRestartAfterBuffering(int status)
        {
            var body = new Mock<Stream>();
            Action buffer = () => _now += TimeSpan.FromSeconds(90);
            body.Setup(s => s.Read(It.IsAny<byte[]>(), 0, It.IsAny<int>())).Callback(buffer).Returns(0);
            body.Setup(s => s.ReadAsync(It.IsAny<byte[]>(), 0, It.IsAny<int>(), It.IsAny<CancellationToken>())).Callback(buffer).ReturnsAsync(0);
            var delayed = status == 303 ? Accepted() : new MockResponse(status);
            delayed.ContentStream = body.Object;
            delayed.AddHeader("Retry-After", DateTimeOffset.UtcNow.AddMinutes(2).ToString("R", CultureInfo.InvariantCulture));
            var completed = new MockResponse(200);
            completed.SetContent(ReadReceipt());
            var transport = status switch
            {
                307 => new MockTransport(delayed.AddHeader("Location", "https://primary." + A + "/entries"), Accepted(), completed),
                303 => new MockTransport(delayed, completed),
                _ => new MockTransport(Accepted(), delayed, completed)
            };
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions
            {
                AttemptTimeout = TimeSpan.FromSeconds(150),
                OperationTimeout = TimeSpan.FromSeconds(150)
            });

            TimeSpan start = _now;
            Assert.IsTrue((await RegisterAsync(client, WaitUntil.Completed)).HasValue);
            Assert.That((_now - start).TotalSeconds, Is.InRange(115, 120));
        }

        [Test]
        public async Task OnePendingResponseDoesNotSuppressTheWriter()
        {
            var transport = new MockTransport(Accepted(), new MockResponse(302).AddHeader("Retry-After", "90"), Accepted());
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { WriteStrategy = CodeTransparencyWriteStrategy.Ordered });
            Operation operation = await RegisterAsync(client);
            if (IsAsync)
            {
                Assert.ThrowsAsync<CodeTransparencyRegistrationException>(async () => await operation.WaitForCompletionResponseAsync());
            }
            else
            {
                Assert.Throws<CodeTransparencyRegistrationException>(() => operation.WaitForCompletionResponse());
            }
            Assert.IsFalse(operation.HasCompleted);
            Assert.AreEqual("one", (await RegisterAsync(client)).Reference.LedgerName);
            Assert.AreEqual(3, transport.Requests.Count);
        }

        [Test]
        public async Task ServerDelaySurvivesCanceledPollAndAppliesToNamedSubmissions()
        {
            using var source = new CancellationTokenSource();
            var transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Post)
                {
                    return Accepted();
                }
                source.Cancel();
                return new MockResponse(503).AddHeader("Retry-After", "90");
            });
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { WriteStrategy = CodeTransparencyWriteStrategy.Ordered });
            Assert.CatchAsync<OperationCanceledException>(() => RegisterAsync(client, WaitUntil.Completed, cancellationToken: source.Token));
            var error = Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(client, ledger: "one"));
            Assert.AreEqual("one", error.LedgerName);
            Assert.AreEqual(CodeTransparencyRegistrationOutcome.NotSubmitted, error.Outcome);
            Assert.AreEqual(CodeTransparencyRegistrationPhase.Select, error.Phase);
            Assert.AreEqual("two", (await RegisterAsync(client)).Reference.LedgerName);
            Assert.AreEqual(new[] { A, A, B }, transport.Requests.Select(r => r.Uri.Host));
        }

        [Test]
        public async Task CancellationAfterAcceptanceRetainsTheReferenceWithoutSuppressingTheLedger()
        {
            using var cts = new CancellationTokenSource();
            var transport = new MockTransport(request =>
            {
                if (request.Method == RequestMethod.Post)
                {
                    return Accepted();
                }
                cts.Cancel();
                throw new OperationCanceledException(cts.Token);
            });
            using var client = CreateClient(transport, new CodeTransparencySetClientOptions { WriteStrategy = CodeTransparencyWriteStrategy.Ordered });
            var error = Assert.CatchAsync<OperationCanceledException>(() => RegisterAsync(client, WaitUntil.Completed, cancellationToken: cts.Token));
            Assert.AreEqual(cts.Token, error.CancellationToken);
            var context = (CodeTransparencyRegistrationException)error.InnerException;
            Assert.AreEqual("8.198", context.Reference.EntryId);
            Assert.AreEqual("one", (await RegisterAsync(client)).Reference.LedgerName);
            Assert.AreEqual(3, transport.Requests.Count);
        }

        [Test]
        public async Task HistoricalSetAllowsReadsResumptionAndNamedWritesOnly()
        {
            var receipt = new MockResponse(200);
            receipt.SetContent(ReadReceipt());
            var transport = new MockTransport(_ => throw new SocketException((int)SocketError.ConnectionRefused));
            using var original = CreateClient(transport, destinations: new[] { History });
            Assert.ThrowsAsync<InvalidOperationException>(() => RegisterAsync(original));
            Assert.IsEmpty(transport.Requests);
            Assert.ThrowsAsync<CodeTransparencyRegistrationException>(() => RegisterAsync(original, ledger: "old"));
            Assert.AreEqual(History.Endpoint.Host, transport.SingleRequest.Uri.Host);
            var working = new MockTransport(Accepted(), receipt, new MockResponse(200).SetContent("transparent statement"));
            using var client = CreateClient(working, destinations: new[] { History });
            var accepted = await RegisterAsync(client, ledger: "old");
            var resumed = new CodeTransparencyRegistrationOperation(client, accepted.Id);
            Assert.AreEqual(1, working.Requests.Count);
            var completed = IsAsync ? await resumed.WaitForCompletionAsync() : resumed.WaitForCompletion();
            var reference = CodeTransparencyEntryReference.Parse(completed.Value.Reference.ToString());
            var statement = IsAsync ? await client.GetEntryStatementAsync(reference) : client.GetEntryStatement(reference);
            Assert.AreEqual("transparent statement", statement.Value.ToString());
            Assert.AreEqual("/entries/8.198/statement", working.Requests.Last().Uri.Path);
            Assert.That(working.Requests.Select(r => r.Uri.Host), Is.All.EqualTo(History.Endpoint.Host));
            using var removed = CreateClient(working, destinations: new[] { First });
            Assert.AreEqual("id", Assert.Throws<ArgumentNullException>(() => new CodeTransparencyRegistrationOperation(removed, null)).ParamName);
            Assert.AreEqual("id", Assert.Throws<ArgumentException>(() => new CodeTransparencyRegistrationOperation(removed, accepted.Id)).ParamName);
            var error = IsAsync ? Assert.ThrowsAsync<ArgumentException>(() => removed.GetEntryStatementAsync(reference))
                : Assert.Throws<ArgumentException>(() => removed.GetEntryStatement(reference));
            Assert.AreEqual("reference", error.ParamName);
            Assert.AreEqual(3, working.Requests.Count);
        }
    }
}
