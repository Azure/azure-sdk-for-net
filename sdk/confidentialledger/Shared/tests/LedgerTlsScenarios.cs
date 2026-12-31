// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#if NET8_0_OR_GREATER
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Security.Ledger.Tests
{
    public enum LedgerTlsScenario
    {
        PrimaryRedirect,
        ReissuedLeaf,
        TruncatedResponseAfterRootRotation,
        LostResponse
    }

    internal static class LedgerTlsScenarios
    {
        private enum Reply { Success, Redirect, Truncated, Lost }

        internal static X509Certificate2 CreateRoot()
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            var request = new CertificateRequest("CN=Test Ledger", key, HashAlgorithmName.SHA256);
            request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
            request.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(request.PublicKey, false));
            return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(3));
        }

        private static X509Certificate2 CreateNode(X509Certificate2 root)
        {
            using var key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
            var request = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256);
            var names = new SubjectAlternativeNameBuilder();
            names.AddIpAddress(IPAddress.Loopback);
            request.CertificateExtensions.Add(names.Build());
            using var leaf = request.Create(root, DateTimeOffset.UtcNow.AddHours(-1), DateTimeOffset.UtcNow.AddDays(1), Guid.NewGuid().ToByteArray());
            if (!OperatingSystem.IsWindows())
            {
                return leaf.CopyWithPrivateKey(key);
            }

            // Schannel needs an imported key rather than the ephemeral key from CopyWithPrivateKey.
            using var withKey = leaf.CopyWithPrivateKey(key);
#if NET9_0_OR_GREATER
            return X509CertificateLoader.LoadPkcs12(withKey.Export(X509ContentType.Pfx), null);
#else
            return new X509Certificate2(withKey.Export(X509ContentType.Pfx));
#endif
        }

        internal static Response IdentityResponse(X509Certificate2 pin) =>
            new MockResponse(200).SetContent(JsonSerializer.Serialize(new { ledgerId = "one", ledgerTlsCertificate = pin.ExportCertificatePem() }));

        internal static async Task RefreshUnderLoadAsync(Func<X509Certificate2, X509Certificate2, bool> validate)
        {
            using var first = CreateRoot();
            using var second = CreateRoot();
            using var current = CreateNode(first);
            using var rotated = CreateNode(second);
            int lookups = 0;
            TimeSpan now = TimeSpan.Zero;
            bool available = true;
            var settings = new LedgerSetOptions { Clock = () => now }.Snapshot();
            using var identity = new LedgerIdentity("one", settings, (_, _, _) =>
            {
                int n = Interlocked.Increment(ref lookups);
                if (n == 3)
                {
                    throw new OperationCanceledException("Handshake refresh timed out.");
                }
                return new ValueTask<Response>(available ? IdentityResponse(n == 1 ? first : second) : new MockResponse(503));
            }, validate, TimeSpan.FromMinutes(5));
            await identity.EnsureAsync(true, default);
            Assert.IsTrue(identity.Validate(current));
            available = false;
            Assert.That(await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Task.Run(() => identity.Validate(rotated)))), Is.All.False);
            Assert.AreEqual(2, lookups);
            Assert.IsTrue(identity.Validate(current));
            now += TimeSpan.FromMinutes(6);
            await identity.EnsureAsync(true, default);
            Assert.AreEqual(2, lookups, "A request on a pooled connection should not need a fresh identity.");
            Assert.IsFalse(identity.Validate(current), "A failed refresh must not extend an expired pin.");
            Assert.IsFalse(identity.Validate(current));
            Assert.AreEqual(3, lookups, "A timed-out handshake refresh must also be throttled.");
            available = true;
            now += TimeSpan.FromSeconds(31);
            Assert.That(await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => Task.Run(() => identity.Validate(rotated)))), Is.All.True);
            Assert.AreEqual(4, lookups);
            Assert.IsFalse(identity.Validate(current));
        }

        internal static async Task ExchangeAsync(LedgerTlsScenario scenario, bool isAsync, bool mutualTls, Func<X509Certificate2, X509Certificate2, bool> validate)
        {
            using var first = CreateRoot();
            using var rotated = scenario == LedgerTlsScenario.TruncatedResponseAfterRootRotation ? CreateRoot() : null;
            using var clientCertificate = mutualTls ? CreateNode(first) : null;
            using var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            var endpoint = new Uri($"https://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}");
            int lookups = 0;
            var settings = new LedgerSetOptions().Snapshot();
            var identity = new LedgerIdentity("one", settings, (_, _, _) =>
                new ValueTask<Response>(IdentityResponse(Interlocked.Increment(ref lookups) == 1 ? first : rotated ?? first)), validate);
            using var connection = new LedgerConnection(endpoint, settings, identity, null, clientCertificate);

            switch (scenario)
            {
                case LedgerTlsScenario.PrimaryRedirect:
                    await SendAsync(first, Reply.Redirect);
                    break;
                case LedgerTlsScenario.ReissuedLeaf:
                    await SendAsync(first, Reply.Success);
                    await SendAsync(first, Reply.Success);
                    break;
                case LedgerTlsScenario.TruncatedResponseAfterRootRotation:
                    await SendAsync(first, Reply.Success);
                    await SendAsync(rotated, Reply.Truncated);
                    break;
                case LedgerTlsScenario.LostResponse:
                    await SendAsync(first, Reply.Lost);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(scenario));
            }

            async Task SendAsync(X509Certificate2 root, Reply reply)
            {
                // Each response closes the connection, so a new leaf forces a fresh handshake against the cached pin.
                using var node = CreateNode(root);
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
                Task<string> server = ServeAsync(listener, node, clientCertificate, reply, timeout.Token);
                using HttpMessage message = connection.Pipeline.CreateMessage();
                message.Request.Method = RequestMethod.Post;
                message.Request.Uri.Reset(new Uri(endpoint, "/entries"));
                message.Request.Content = RequestContent.Create("statement");
                var state = new LedgerRequest();
                if (reply is Reply.Success or Reply.Redirect)
                {
                    await state.SendAsync(connection, message, isAsync, timeout.Token);
                    state.Response.Dispose();
                }
                else
                {
                    var failure = Assert.CatchAsync(async () => await state.SendAsync(connection, message, isAsync, timeout.Token));
                    Assert.IsFalse(timeout.IsCancellationRequested, $"TLS exchange timed out: {failure}");
                    Assert.IsTrue(failure is not (OperationCanceledException or TimeoutException) && LedgerWrite.IsTransportFailure(failure), failure.ToString());
                }
                Assert.AreEqual("statement", await server);
                Assert.AreEqual(reply != Reply.Lost, state.Accepted);
                Assert.AreEqual(reply == Reply.Lost ? null : "7.42", state.TransactionId);
                Assert.AreEqual(root == first ? 1 : 2, lookups);
            }
        }

        private static async Task<string> ServeAsync(TcpListener listener, X509Certificate2 node, X509Certificate2 clientCertificate,
            Reply reply, CancellationToken cancellationToken)
        {
            using TcpClient socket = await listener.AcceptTcpClientAsync(cancellationToken);
            using var stream = new SslStream(socket.GetStream());
            await stream.AuthenticateAsServerAsync(new SslServerAuthenticationOptions
            {
                ServerCertificate = node,
                ClientCertificateRequired = clientCertificate != null,
                RemoteCertificateValidationCallback = clientCertificate == null ? null :
                    (_, presented, _, _) => presented != null && presented.Equals(clientCertificate)
            }, cancellationToken);
            using var reader = new StreamReader(stream, Encoding.ASCII, false, 1024, leaveOpen: true);
            Assert.AreEqual("POST /entries HTTP/1.1", await reader.ReadLineAsync(cancellationToken));
            while (await reader.ReadLineAsync(cancellationToken) is { Length: > 0 }) { }
            var body = new char["statement".Length];
            Assert.AreEqual(body.Length, await reader.ReadBlockAsync(body, cancellationToken));
            if (reply == Reply.Redirect)
            {
                Assert.AreEqual("statement", new string(body));
                await stream.WriteAsync(Encoding.ASCII.GetBytes(
                    "HTTP/1.1 307 Temporary Redirect\r\nLocation: /entries\r\nContent-Length: 0\r\nConnection: close\r\n\r\n"), cancellationToken);
                return await ServeAsync(listener, node, clientCertificate, Reply.Success, cancellationToken);
            }
            if (reply != Reply.Lost)
            {
                string content = reply == Reply.Truncated ? "{" : "{}";
                byte[] wire = Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nx-ms-ccf-transaction-id: 7.42\r\nContent-Length: 2\r\nConnection: close\r\n\r\n" + content);
                await stream.WriteAsync(wire, cancellationToken);
            }
            return new string(body);
        }
    }
}
#endif
