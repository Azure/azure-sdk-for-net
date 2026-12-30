// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Moq;
using Npgsql;
using NUnit.Framework;

namespace Microsoft.Azure.PostgreSQL.Auth;

/// <summary>
/// Tests for Entra ID authentication with PostgreSQL.
/// These tests demonstrate token-based authentication and username extraction.
/// </summary>
[TestFixture]
public class NpgsqlEntraIdExtensionTests
{
    private const string MockConnectionString = "Host=localhost;Port=5432;Database=testdb;SSL Mode=VerifyFull";

    [Test]
    public void ConnectWithEntraUser()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser);
        var credential = new TestTokenCredential(testToken);

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);
        builder.UseEntraAuthentication(credential);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public async Task ConnectWithEntraUser_Async()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser);
        var credential = new TestTokenCredential(testToken);

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);
        await builder.UseEntraAuthenticationAsync(credential);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public void ConnectWithManagedIdentity()
    {
        var miToken = PostgreSqlTestEnvironment.CreateJwtTokenWithXmsMirid(PostgreSqlTestEnvironment.ManagedIdentityPath);
        var credential = new TestTokenCredential(miToken);

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);
        builder.UseEntraAuthentication(credential);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.ManagedIdentityName));
    }

    [Test]
    public async Task ConnectWithManagedIdentity_Async()
    {
        var miToken = PostgreSqlTestEnvironment.CreateJwtTokenWithXmsMirid(PostgreSqlTestEnvironment.ManagedIdentityPath);
        var credential = new TestTokenCredential(miToken);

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);
        await builder.UseEntraAuthenticationAsync(credential);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.ManagedIdentityName));
    }

    [Test]
    public void ThrowMeaningfulErrorForInvalidJwtTokenFormat()
    {
        var invalidToken = "not.a.valid.token";
        var credential = new TestTokenCredential(invalidToken);

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);

        Assert.Throws<InvalidOperationException>(() => builder.UseEntraAuthentication(credential));
    }

    [Test]
    public void ThrowMeaningfulErrorForInvalidJwtTokenFormat_Async()
    {
        var invalidToken = "not.a.valid.token";
        var credential = new TestTokenCredential(invalidToken);

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);

        Assert.ThrowsAsync<InvalidOperationException>(async () => await builder.UseEntraAuthenticationAsync(credential));
    }

    [Test]
    public void HandleConnectionFailureWithClearError()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser);
        var credential = new TestTokenCredential(testToken);

        var invalidConnectionString = "Host=invalid-host;Port=9999;Database=testdb;SSL Mode=VerifyFull";
        var builder = new NpgsqlDataSourceBuilder(invalidConnectionString);
        builder.UseEntraAuthentication(credential);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public async Task HandleConnectionFailureWithClearError_Async()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser);
        var credential = new TestTokenCredential(testToken);

        var invalidConnectionString = "Host=invalid-host;Port=9999;Database=testdb;SSL Mode=VerifyFull";
        var builder = new NpgsqlDataSourceBuilder(invalidConnectionString);
        await builder.UseEntraAuthenticationAsync(credential);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public void TokenCachingBehavior()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser);
        var mockCredential = new Mock<TokenCredential>();
        mockCredential
            .Setup(c => c.GetToken(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>()))
            .Returns(new AccessToken(testToken, DateTimeOffset.UtcNow.AddHours(1)));

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);
        builder.UseEntraAuthentication(mockCredential.Object);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public async Task TokenCachingBehavior_Async()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser);
        var mockCredential = new Mock<TokenCredential>();
        mockCredential
            .Setup(c => c.GetTokenAsync(It.IsAny<TokenRequestContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AccessToken(testToken, DateTimeOffset.UtcNow.AddHours(1)));

        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);
        await builder.UseEntraAuthenticationAsync(mockCredential.Object);

        Assert.That(builder.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public void MultipleJwtClaimTypes()
    {
        var preferredUsernameToken = PostgreSqlTestEnvironment.CreateBase64UrlString("{\"alg\":\"RS256\",\"typ\":\"JWT\"}") + "." +
                                    PostgreSqlTestEnvironment.CreateBase64UrlString($"{{\"preferred_username\":\"{PostgreSqlTestEnvironment.EntraUser}\",\"iat\":1234567890,\"exp\":9999999999}}") + "." +
                                    "fake-signature";

        var builder1 = new NpgsqlDataSourceBuilder(MockConnectionString);
        var credential1 = new TestTokenCredential(preferredUsernameToken);
        builder1.UseEntraAuthentication(credential1);

        Assert.That(builder1.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));

        var uniqueNameToken = PostgreSqlTestEnvironment.CreateBase64UrlString("{\"alg\":\"RS256\",\"typ\":\"JWT\"}") + "." +
                             PostgreSqlTestEnvironment.CreateBase64UrlString($"{{\"unique_name\":\"{PostgreSqlTestEnvironment.EntraUser}\",\"iat\":1234567890,\"exp\":9999999999}}") + "." +
                             "fake-signature";

        var builder2 = new NpgsqlDataSourceBuilder(MockConnectionString);
        var credential2 = new TestTokenCredential(uniqueNameToken);
        builder2.UseEntraAuthentication(credential2);

        Assert.That(builder2.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public async Task MultipleJwtClaimTypes_Async()
    {
        var preferredUsernameToken = PostgreSqlTestEnvironment.CreateBase64UrlString("{\"alg\":\"RS256\",\"typ\":\"JWT\"}") + "." +
                                    PostgreSqlTestEnvironment.CreateBase64UrlString($"{{\"preferred_username\":\"{PostgreSqlTestEnvironment.EntraUser}\",\"iat\":1234567890,\"exp\":9999999999}}") + "." +
                                    "fake-signature";

        var builder1 = new NpgsqlDataSourceBuilder(MockConnectionString);
        var credential1 = new TestTokenCredential(preferredUsernameToken);
        await builder1.UseEntraAuthenticationAsync(credential1);

        Assert.That(builder1.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));

        var uniqueNameToken = PostgreSqlTestEnvironment.CreateBase64UrlString("{\"alg\":\"RS256\",\"typ\":\"JWT\"}") + "." +
                             PostgreSqlTestEnvironment.CreateBase64UrlString($"{{\"unique_name\":\"{PostgreSqlTestEnvironment.EntraUser}\",\"iat\":1234567890,\"exp\":9999999999}}") + "." +
                             "fake-signature";

        var builder2 = new NpgsqlDataSourceBuilder(MockConnectionString);
        var credential2 = new TestTokenCredential(uniqueNameToken);
        await builder2.UseEntraAuthenticationAsync(credential2);

        Assert.That(builder2.ConnectionStringBuilder.Username, Is.EqualTo(PostgreSqlTestEnvironment.EntraUser));
    }

    [Test]
    public void PreserveExistingCredentials()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken("test@contoso.com");
        var credential = new TestTokenCredential(testToken);

        var connectionStringWithCreds = "Host=localhost;Port=5432;Database=testdb;Username=testuser;Password=testpass;SSL Mode=VerifyFull";

        var builder = new NpgsqlDataSourceBuilder(connectionStringWithCreds);
        builder.UseEntraAuthentication(credential);

        Assert.Throws<NotSupportedException>(() => builder.Build());
    }

    [Test]
    public async Task PreserveExistingCredentials_Async()
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken("test@contoso.com");
        var credential = new TestTokenCredential(testToken);

        var connectionStringWithCreds = "Host=localhost;Port=5432;Database=testdb;Username=testuser;Password=testpass;SSL Mode=VerifyFull";

        var builder = new NpgsqlDataSourceBuilder(connectionStringWithCreds);
        await builder.UseEntraAuthenticationAsync(credential);

        Assert.Throws<NotSupportedException>(() => builder.Build());
    }

    [Test]
    public void NullDataSourceBuilderThrowsArgumentNullException()
    {
        var credential = new TestTokenCredential(PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser));

        Assert.Throws<ArgumentNullException>(() => EntraIdExtension.UseEntraAuthentication(null!, credential));
    }

    [Test]
    public void NullCredentialThrowsArgumentNullException()
    {
        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);

        Assert.Throws<ArgumentNullException>(() => builder.UseEntraAuthentication(null!));
    }

    [Test]
    public void NullDataSourceBuilderThrowsArgumentNullException_Async()
    {
        var credential = new TestTokenCredential(PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser));

        Assert.ThrowsAsync<ArgumentNullException>(async () => await EntraIdExtension.UseEntraAuthenticationAsync(null!, credential));
    }

    [Test]
    public void NullCredentialThrowsArgumentNullException_Async()
    {
        var builder = new NpgsqlDataSourceBuilder(MockConnectionString);

        Assert.ThrowsAsync<ArgumentNullException>(async () => await builder.UseEntraAuthenticationAsync(null!));
    }

    private static readonly SslMode[] s_unverifiedSslModes = [SslMode.Disable, SslMode.Allow, SslMode.Prefer, SslMode.Require, SslMode.VerifyCA];

    [TestCaseSource(nameof(s_unverifiedSslModes))]
    public void RejectsUnverifiedSslModeWithoutAcquiringToken(SslMode sslMode)
    {
        var mockCredential = new Mock<TokenCredential>(MockBehavior.Strict);
        var builder = new NpgsqlDataSourceBuilder($"Host=localhost;Database=testdb;SSL Mode={sslMode}");

        Assert.Throws<InvalidOperationException>(() => builder.UseEntraAuthentication(mockCredential.Object));
        Assert.ThrowsAsync<InvalidOperationException>(async () => await builder.UseEntraAuthenticationAsync(mockCredential.Object));
        mockCredential.VerifyNoOtherCalls();
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task DoesNotSendTokenWhenSslModeDowngradedAfterConfiguration(bool isAsync)
    {
        var testToken = PostgreSqlTestEnvironment.CreateValidJwtToken(PostgreSqlTestEnvironment.EntraUser);
        using var server = new CleartextPasswordServer();

        var builder = new NpgsqlDataSourceBuilder($"Host=127.0.0.1;Port={server.Port};Database=testdb;SSL Mode=VerifyFull;Timeout=5");
        builder.UseEntraAuthentication(new TestTokenCredential(testToken));
        builder.ConnectionStringBuilder.SslMode = SslMode.Disable;
        await using var dataSource = builder.Build();

        var ex = isAsync
            ? Assert.CatchAsync(async () => await dataSource.OpenConnectionAsync())
            : Assert.Catch(() => dataSource.OpenConnection());

        Assert.That(ex, Is.InstanceOf<InvalidOperationException>().Or.InnerException.InstanceOf<InvalidOperationException>());
        var received = await server.GetReceivedAsync();
        Assert.That(received, Does.Not.Contain(testToken));
    }

    /// <summary>
    /// Minimal plaintext PostgreSQL server that requests a cleartext password and records everything the client sends.
    /// </summary>
    private sealed class CleartextPasswordServer : IDisposable
    {
        private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
        private readonly Task<string> _received;

        public CleartextPasswordServer()
        {
            _listener.Start();
            _received = Task.Run(RunAsync);
        }

        public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

        public async Task<string> GetReceivedAsync()
        {
            var completed = await Task.WhenAny(_received, Task.Delay(TimeSpan.FromSeconds(10)));
            Assert.That(completed, Is.SameAs(_received), "Fake server did not complete.");
            return await _received;
        }

        private async Task<string> RunAsync()
        {
            using var client = await _listener.AcceptTcpClientAsync();
            var stream = client.GetStream();
            using var captured = new MemoryStream();
            var buffer = new byte[4096];

            // Read the startup message: Int32 length (inclusive) followed by the payload.
            var header = await ReadExactlyAsync(stream, 4, captured);
            var length = (header[0] << 24) | (header[1] << 16) | (header[2] << 8) | header[3];
            await ReadExactlyAsync(stream, length - 4, captured);

            // AuthenticationCleartextPassword: 'R', Int32 length 8, Int32 code 3.
            byte[] authRequest = [(byte)'R', 0, 0, 0, 8, 0, 0, 0, 3];
            await stream.WriteAsync(authRequest, 0, authRequest.Length);

            int read;
            try
            {
                while ((read = await stream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                {
                    captured.Write(buffer, 0, read);
                }
            }
            catch (IOException)
            {
                // Client aborted the connection.
            }

            return Encoding.UTF8.GetString(captured.ToArray());
        }

        private static async Task<byte[]> ReadExactlyAsync(NetworkStream stream, int count, MemoryStream captured)
        {
            var data = new byte[count];
            var offset = 0;
            while (offset < count)
            {
                var read = await stream.ReadAsync(data, offset, count - offset);
                if (read == 0)
                {
                    throw new EndOfStreamException();
                }
                offset += read;
            }
            captured.Write(data, 0, count);
            return data;
        }

        public void Dispose() => _listener.Stop();
    }
}
