// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.Core.Extensions;
using Azure.Core.TestFramework;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace Azure.Data.AppConfiguration.Tests
{
    public class FeatureFlagClientBuilderExtensionsTests
    {
        [Test]
        public void AddFeatureFlagClientWithConnectionString()
        {
            var transport = new MockTransport(new MockResponse(404));
            var options = new FeatureFlagClientOptions { Transport = transport };
            var registration = Mock.Of<IAzureClientBuilder<FeatureFlagClient, FeatureFlagClientOptions>>();
            var builder = new Mock<IAzureClientFactoryBuilder>(MockBehavior.Strict);
            FeatureFlagClient client = null;
            builder.Setup(b => b.RegisterClientFactory(It.IsAny<Func<FeatureFlagClientOptions, FeatureFlagClient>>()))
                .Returns((Func<FeatureFlagClientOptions, FeatureFlagClient> factory) =>
                {
                    client = factory(options);
                    return registration;
                });

            var result = builder.Object.AddFeatureFlagClient("Endpoint=https://contoso.azconfig.io;Id=test;Secret=aabbccdd");

            Assert.That(result, Is.SameAs(registration));
            Assert.Throws<RequestFailedException>(() => client.GetFeatureFlag("test-flag"));
            Assert.That(transport.SingleRequest.Uri.Host, Is.EqualTo("contoso.azconfig.io"));
            Assert.That(transport.SingleRequest.Headers.TryGetValue("Authorization", out string authorization), Is.True);
            Assert.That(authorization, Does.StartWith("HMAC-SHA256 "));
        }

        [Test]
        public void AddFeatureFlagClientWithEndpoint()
        {
            var transport = new MockTransport(new MockResponse(404));
            var options = new FeatureFlagClientOptions { Transport = transport };
            bool tokenRequested = false;
            var credential = new MockCredential { GetTokenCallback = (_, _) => tokenRequested = true };
            var registration = Mock.Of<IAzureClientBuilder<FeatureFlagClient, FeatureFlagClientOptions>>();
            var builder = new Mock<IAzureClientFactoryBuilderWithCredential>(MockBehavior.Strict);
            FeatureFlagClient client = null;
            builder.Setup(b => b.RegisterClientFactory(It.IsAny<Func<FeatureFlagClientOptions, TokenCredential, FeatureFlagClient>>(), true))
                .Returns((Func<FeatureFlagClientOptions, TokenCredential, FeatureFlagClient> factory, bool requiresCredential) =>
                {
                    client = factory(options, credential);
                    return registration;
                });

            var result = builder.Object.AddFeatureFlagClient(new Uri("https://contoso.azconfig.io"));

            Assert.That(result, Is.SameAs(registration));
            Assert.Throws<RequestFailedException>(() => client.GetFeatureFlag("test-flag"));
            Assert.That(transport.SingleRequest.Uri.Host, Is.EqualTo("contoso.azconfig.io"));
            Assert.That(tokenRequested, Is.True);
        }

        [Test]
        public void AddFeatureFlagClientWithConfiguration()
        {
            IConfiguration configuration = new ConfigurationBuilder().Build();
            var registration = Mock.Of<IAzureClientBuilder<FeatureFlagClient, FeatureFlagClientOptions>>();
            var builder = new Mock<IAzureClientFactoryBuilderWithConfiguration<IConfiguration>>(MockBehavior.Strict);
            builder.Setup(b => b.RegisterClientFactory<FeatureFlagClient, FeatureFlagClientOptions>(configuration))
                .Returns(registration);

            var result = builder.Object.AddFeatureFlagClient(configuration);

            Assert.That(result, Is.SameAs(registration));
            builder.Verify(b => b.RegisterClientFactory<FeatureFlagClient, FeatureFlagClientOptions>(configuration), Times.Once);
        }
    }
}
