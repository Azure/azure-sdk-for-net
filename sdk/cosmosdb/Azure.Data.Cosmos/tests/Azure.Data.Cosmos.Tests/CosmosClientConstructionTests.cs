// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class CosmosClientConstructionTests
{
    private static readonly Uri Endpoint = new("https://example.invalid/");
    private static readonly AzureKeyCredential Key = new("test-key");

    [TestCase(true)]
    [TestCase(false)]
    public void ConstructorsValidateAndCaptureOptionsWithoutConnecting(bool useToken)
    {
        var credential = new NeverCalledCredential();
        var options = new CosmosClientOptions { DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed };
        using var client = useToken ? new CosmosClient(Endpoint, credential, options) : new CosmosClient(Endpoint, Key, options);
        Assert.That(client.Endpoint, Is.EqualTo(Endpoint));
        Assert.That(client.Options, Is.Not.SameAs(options));
        Assert.That(client.Options.DiagnosticsVerbosity, Is.EqualTo(CosmosDiagnosticsVerbosity.Detailed));
        var db = client.GetDatabase("db");
        Assert.That(db.Id, Is.EqualTo("db"));
        using var pager = db.CreateQueryContainersPager(new CosmosQuery("SELECT * FROM c"));
        Assert.That(pager.HasMoreResults, Is.True);
        Assert.That(credential.Calls, Is.Zero);
        var cancelled = new CancellationToken(true);
        Assert.CatchAsync<OperationCanceledException>(async () => await client.GetContainerAsync("db", "items", cancelled));
        Assert.CatchAsync<OperationCanceledException>(async () => await pager.ReadNextAsync(cancelled));
        client.Dispose();
        Assert.ThrowsAsync<ObjectDisposedException>(async () => await db.ReadAsync());
        Assert.That(credential.Calls, Is.Zero);
    }

    [Test]
    public void BothCredentialTypesRejectInvalidArgumentsAtConstruction()
    {
        var token = new NeverCalledCredential();
        Assert.Throws<ArgumentNullException>(() => new CosmosClient(Endpoint, (TokenCredential)null));
        Assert.Throws<ArgumentNullException>(() => new CosmosClient(Endpoint, (AzureKeyCredential)null));
        Assert.Throws<ArgumentNullException>(() => new CosmosClient(null, token));
        Assert.Throws<ArgumentException>(() => new CosmosClient(new Uri("relative", UriKind.Relative), Key));
        Assert.Throws<ArgumentException>(() => new CosmosClient(new Uri("ftp://example.invalid"), token));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmosClient(Endpoint, Key, new() { DiagnosticsVerbosity = (CosmosDiagnosticsVerbosity)42 }));
        using var one = new CosmosClient(Endpoint, token);
        using var two = new CosmosClient(Endpoint, Key);
        Assert.That(token.Calls, Is.Zero);
    }

    [Test]
    public void RejectedItemCallOnDisposedClientDoesNotRunObserver()
    {
        int observations = 0;
        using var client = new CosmosClient(Endpoint, Key, new() { DiagnosticsHandler = _ => observations++ });
        var container = new CosmosContainer(client.GetDatabase("db"), "items");
        client.Dispose();
        Assert.ThrowsAsync<ObjectDisposedException>(async () => await container.ReadItemAsync("id", CosmosPartitionKey.Null));
        Assert.That(observations, Is.Zero);
    }

    [Test]
    public void EagerFactoriesStillRespectPreCancelledBootstrap()
    {
        var token = new NeverCalledCredential();
        var cancelled = new CancellationToken(true);
        Assert.CatchAsync<OperationCanceledException>(async () => await CosmosClient.CreateAsync(Endpoint, token, cancellationToken: cancelled));
        Assert.CatchAsync<OperationCanceledException>(async () => await CosmosClient.CreateAsync(Endpoint, Key, cancellationToken: cancelled));
        Assert.That(token.Calls, Is.Zero);
    }

    private sealed class NeverCalledCredential : TokenCredential
    {
        internal int Calls;
        public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
        {
            Interlocked.Increment(ref Calls);
            throw new InvalidOperationException("Construction must not acquire a token.");
        }
        public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            ValueTask.FromResult(GetToken(requestContext, cancellationToken));
    }
}