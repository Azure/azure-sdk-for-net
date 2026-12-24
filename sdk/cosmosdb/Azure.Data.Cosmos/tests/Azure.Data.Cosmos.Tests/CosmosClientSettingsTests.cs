// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable SCME0002 // Experimental Azure client configuration APIs.

using System;
using System.Collections.Generic;
using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class CosmosClientSettingsTests
{
    private static readonly Uri Endpoint = new("https://example.invalid/");

    private static HostApplicationBuilder CreateHost()
    {
        HostApplicationBuilder host = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
        host.Configuration.AddInMemoryCollection(new Dictionary<string, string>
        {
            ["Cosmos:Endpoint"] = Endpoint.AbsoluteUri,
            ["Cosmos:Credential:CredentialSource"] = "ApiKeyCredential",
            ["Cosmos:Credential:Key"] = "test-key",
            ["Cosmos:Options:DiagnosticsVerbosity"] = "detailed",
            ["Cosmos:Options:ResourceNameValidation"] = "false",
            ["Cosmos:Options:Routing:PreferredRegions:0"] = "westus",
            ["Cosmos:Options:Routing:PreferredRegions:1"] = "eastus",
            ["Cosmos:Options:Operation:EndToEndTimeout"] = "00:00:08",
            ["Cosmos:Options:Operation:ThrottlingRetry:MaxRetryCount"] = "0",
            ["Cosmos:Options:Operation:ThrottlingRetry:MaxRetryWaitTime"] = "00:00:02",
            ["Cosmos:Options:Operation:CustomHeaders:x-test"] = "original",
            ["Cosmos:Options:Operation:ExcludedRegions:0"] = "southcentralus",
            ["Cosmos:Options:Operation:ConsistencyStrategy"] = "Session",
            ["Cosmos:Options:Operation:ThroughputControl:ThroughputBucket"] = "0",
            ["Cosmos:Options:Operation:BinaryEncoding:Disabled"] = "false",
            ["Cosmos:Options:Operation:AvailabilityStrategy:HedgeThreshold"] = "00:00:00.250",
            ["Other:Endpoint"] = "https://other.invalid/",
            ["Other:Credential:CredentialSource"] = "ManagedIdentityCredential",
        });
        return host;
    }

    [Test]
    public void DirectAndHostConstructionUseTheSameLazyClientSettings()
    {
        HostApplicationBuilder host = CreateHost();
        CosmosClientSettings settings = host.Configuration.GetAzureClientSettings<CosmosClientSettings>("Cosmos");
        using var direct = new CosmosClient(settings);
        host.AddCosmosClient("Cosmos");
        host.AddKeyedCosmosClient("secondary", "Other");
        using ServiceProvider provider = host.Services.BuildServiceProvider();
        CosmosClient primary = provider.GetRequiredService<CosmosClient>();
        CosmosClient secondary = provider.GetRequiredKeyedService<CosmosClient>("secondary");
        Assert.That(provider.GetRequiredService<CosmosClient>(), Is.SameAs(primary));
        Assert.That(provider.GetRequiredKeyedService<CosmosClient>("secondary"), Is.SameAs(secondary));
        Assert.That(secondary, Is.Not.SameAs(primary));
        Assert.That(secondary.Endpoint.Host, Is.EqualTo("other.invalid"));
        Assert.That(secondary.Options.Operation, Is.Null);
        Assert.Throws<InvalidOperationException>(secondary.RequireKey);

        host.Configuration["Cosmos:Options:Operation:CustomHeaders:x-test"] = "changed";
        settings.Options = new CosmosClientOptions();
        foreach (CosmosClient client in new[] { direct, primary })
        {
            Assert.DoesNotThrow(client.RequireKey);
            Assert.That(client.Endpoint, Is.EqualTo(Endpoint));
            Assert.That(client.GetContainer("db", "items").Id, Is.EqualTo("items"));
            Assert.That(client.Options.ResourceNameValidation, Is.False);
            Assert.That(client.Options.DiagnosticsVerbosity, Is.EqualTo(CosmosDiagnosticsVerbosity.Detailed));
            Assert.That(client.Options.Routing.RegionOrder, Is.EqualTo(new[] { "westus", "eastus" }));
            CosmosOperationOptions operation = client.Options.Operation;
            Assert.That(operation.EndToEndTimeout, Is.EqualTo(TimeSpan.FromSeconds(8)));
            Assert.That(operation.ThrottlingRetry.MaxRetryCount, Is.Zero);
            Assert.That(operation.ThrottlingRetry.MaxRetryWaitTime, Is.EqualTo(TimeSpan.FromSeconds(2)));
            Assert.That(operation.MaxSessionRetryCount, Is.Null);
            Assert.That(operation.CustomHeaders["X-Test"], Is.EqualTo("original"));
            Assert.That(operation.ExcludedRegions, Is.EqualTo(new[] { "southcentralus" }));
            Assert.That(operation.ConsistencyStrategy, Is.EqualTo(CosmosReadConsistencyStrategy.Session));
            Assert.That(operation.ThroughputControl.ThroughputBucket, Is.Zero);
            Assert.That(operation.BinaryEncoding.Disabled, Is.False);
            Assert.That(operation.AvailabilityStrategy.Threshold, Is.EqualTo(TimeSpan.FromMilliseconds(250)));
        }
    }

    [Test]
    public void CallbacksConfigureIndependentSingletonsWithoutAcquiringTokens()
    {
        HostApplicationBuilder host = CreateHost();
        var credential = new Mock<TokenCredential>(MockBehavior.Strict);
        host.AddCosmosClient("Other", s => s.CredentialProvider = credential.Object);
        host.AddKeyedCosmosClient("one", "Cosmos", s => s.Options = new CosmosClientOptions { ResourceNameValidation = true });
        host.AddKeyedCosmosClient("two", "Cosmos", s => s.Endpoint = new Uri("https://second.invalid/"));
        using ServiceProvider provider = host.Services.BuildServiceProvider();
        CosmosClient client = provider.GetRequiredService<CosmosClient>();
        Assert.Throws<InvalidOperationException>(client.RequireKey);
        CosmosClient first = provider.GetRequiredKeyedService<CosmosClient>("one");
        CosmosClient second = provider.GetRequiredKeyedService<CosmosClient>("two");
        Assert.That(first.Options.ResourceNameValidation, Is.True);
        Assert.That(first.Endpoint, Is.EqualTo(Endpoint));
        Assert.That(second.Options.ResourceNameValidation, Is.False);
        Assert.That(second.Endpoint.Host, Is.EqualTo("second.invalid"));
        provider.Dispose();
        Assert.ThrowsAsync<ObjectDisposedException>(async () => await client.GetDatabase("db").ReadAsync());
        Assert.ThrowsAsync<ObjectDisposedException>(async () => await first.GetDatabase("db").ReadAsync());
        credential.VerifyNoOtherCalls();
    }

    [Test]
    public void SettingsRequireExactlyOneSupportedCredential()
    {
        Assert.Throws<ArgumentNullException>(() => new CosmosClient((CosmosClientSettings)null));
        var settings = new CosmosClientSettings { Endpoint = Endpoint };
        Assert.Throws<InvalidOperationException>(() => new CosmosClient(settings));
        settings.CredentialProvider = Mock.Of<TokenCredential>();
        using var tokenClient = new CosmosClient(settings);
        Assert.Throws<InvalidOperationException>(tokenClient.RequireKey);
        settings.Credential.Key = "test-key";
        Assert.Throws<InvalidOperationException>(() => new CosmosClient(settings));
        settings.CredentialProvider = null;
        settings.Credential.CredentialSource = "Unsupported";
        Assert.Throws<InvalidOperationException>(() => new CosmosClient(settings));
    }

    [TestCase("Endpoint", "relative")]
    [TestCase("Options:Transport", "ignored")]
    [TestCase("Options:Retry:MaxRetries", "3")]
    [TestCase("Options:Routing:ProximityTo", "eastus")]
    [TestCase("Options:DiagnosticsVerbosity", "invalid")]
    [TestCase("Options:Operation:EndToEndTimeout", "not-a-time")]
    [TestCase("Options:Operation:ThrottlingRetry:MaxRetryCount", "-1")]
    public void InvalidConfigurationFailsBeforeDiscovery(string path, string value)
    {
        HostApplicationBuilder host = CreateHost();
        host.Configuration["Cosmos:" + path] = value;
        host.AddCosmosClient("Cosmos");
        using ServiceProvider provider = host.Services.BuildServiceProvider();
        var error = Assert.Throws<InvalidOperationException>(() => provider.GetRequiredService<CosmosClient>());
        Assert.That(error.Message, Does.Contain("Cosmos:"));
        Assert.That(error.Message, Does.Not.Contain("test-key"));
    }
}