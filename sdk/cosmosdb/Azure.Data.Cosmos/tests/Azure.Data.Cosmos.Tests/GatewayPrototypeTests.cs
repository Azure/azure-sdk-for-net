// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable SCME0002 // Type is for evaluation purposes only

using System;
using System.ClientModel;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Data.Cosmos.Interop;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests
{
    public class GatewayPrototypeTests
    {
        [Test]
        public void DependencyInjectionBindsClientWithoutCreatingTheNativePipeline()
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder();
            builder.Configuration.AddInMemoryCollection(ClientConfiguration());
            builder.AddCosmosPrototypeClient("Cosmos");

            using ServiceProvider provider = builder.Services.BuildServiceProvider();
            GatewayPrototypeClient client = provider.GetRequiredService<GatewayPrototypeClient>();

            Assert.Multiple(() =>
            {
                Assert.That(client.Endpoint, Is.EqualTo(new Uri("https://prototype.documents.azure.com/")));
                Assert.That(client.ClientOptions.MaxThrottleRetries, Is.EqualTo(2));
                Assert.That(client.ClientOptions.MaxThrottleRetryWaitTimeMilliseconds, Is.EqualTo(5000));
                Assert.That(client.ClientOptions.OperationTimeoutMilliseconds, Is.EqualTo(10000));
                Assert.That(client.IsNativeTransportCreated, Is.False);
            });
        }

        [Test]
        public async Task OperationOverridesAreCapturedAndSubmittedOnceToNative()
        {
            GatewayPrototypeClientSettings settings = ReadSettings();
            var transport = new RecordingTransport();
            GatewaySettings transportDefaults = default;
            int transportCreations = 0;
            using var client = new GatewayPrototypeClient(
                settings,
                (_, _, options) =>
                {
                    transportCreations++;
                    transportDefaults = options;
                    return transport;
                });

            settings.Options.MaxThrottleRetries = 9;
            var zeroRetries = new GatewayPrototypeOptions { MaxThrottleRetries = 0 };

            await client.CreateItemAsync("db", "container", "pk", new byte[] { 1 });
            await client.CreateItemAsync("db", "container", "pk", new byte[] { 2 }, zeroRetries);
            await client.CreateItemAsync("db", "container", "pk", new byte[] { 3 });

            Assert.Multiple(() =>
            {
                Assert.That(transportDefaults.MaxThrottleRetries, Is.EqualTo(2));
                Assert.That(
                    transport.ItemOptions.Select(options =>
                        options.MaxThrottleRetries ?? transportDefaults.MaxThrottleRetries),
                    Is.EqualTo(new[] { 2, 0, 2 }));
                Assert.That(transportCreations, Is.EqualTo(1));
                Assert.That(transport.ItemOptions, Has.Count.EqualTo(3));
                Assert.That(client.ClientOptions.MaxThrottleRetries, Is.EqualTo(2));
            });
        }

        [Test]
        public void CaptureDistinguishesUnsetZeroAndPositiveValues()
        {
            GatewaySettings empty = GatewaySettings.Capture(null);
            GatewaySettings zero = GatewaySettings.Capture(new GatewayPrototypeOptions
            {
                MaxThrottleRetries = 0,
                MaxThrottleRetryWaitTime = TimeSpan.Zero,
                OperationTimeout = TimeSpan.FromSeconds(1),
            });
            GatewaySettings positive = GatewaySettings.Capture(new GatewayPrototypeOptions
            {
                MaxThrottleRetries = 2,
                MaxThrottleRetryWaitTime = TimeSpan.FromSeconds(5),
                OperationTimeout = TimeSpan.FromSeconds(10),
            });

            Assert.Multiple(() =>
            {
                Assert.That(empty.IsEmpty, Is.True);
                Assert.That(zero.MaxThrottleRetries, Is.EqualTo(0));
                Assert.That(zero.MaxThrottleRetryWaitTimeMilliseconds, Is.EqualTo(0));
                Assert.That(zero.OperationTimeoutMilliseconds, Is.EqualTo(1000));
                Assert.That(positive.MaxThrottleRetries, Is.EqualTo(2));
                Assert.That(positive.MaxThrottleRetryWaitTimeMilliseconds, Is.EqualTo(5000));
                Assert.That(positive.OperationTimeoutMilliseconds, Is.EqualTo(10000));
            });
        }

        [Test]
        public void CaptureRejectsValuesThatDoNotMatchTheNativeContract()
        {
            Assert.Multiple(() =>
            {
                Assert.Throws<ArgumentOutOfRangeException>(() =>
                    GatewaySettings.Capture(new GatewayPrototypeOptions { MaxThrottleRetries = -1 }));
                Assert.Throws<ArgumentOutOfRangeException>(() =>
                    GatewaySettings.Capture(new GatewayPrototypeOptions
                    {
                        MaxThrottleRetryWaitTime = TimeSpan.FromMilliseconds(-1),
                    }));
                Assert.Throws<ArgumentOutOfRangeException>(() =>
                    GatewaySettings.Capture(new GatewayPrototypeOptions
                    {
                        OperationTimeout = TimeSpan.FromTicks(-1),
                    }));
            });
        }

        [TestCase(0L, 0L, 1000L)]
        [TestCase(1L, 1L, 1000L)]
        [TestCase(25000L, 2L, 1000L)]
        [TestCase(9999999L, 999L, 1000L)]
        [TestCase(10000001L, 1000L, 1000L)]
        [TestCase(long.MaxValue, 922337203685477L, 922337203685477L)]
        public void CaptureClampsAndTruncatesNativeMilliseconds(long ticks, long wait, long timeout)
        {
            var duration = TimeSpan.FromTicks(ticks);
            GatewaySettings settings = GatewaySettings.Capture(new GatewayPrototypeOptions
            {
                MaxThrottleRetryWaitTime = duration,
                OperationTimeout = duration,
            });
            Assert.That(settings.MaxThrottleRetryWaitTimeMilliseconds, Is.EqualTo(wait));
            Assert.That(settings.OperationTimeoutMilliseconds, Is.EqualTo(timeout));
        }

        [Test]
        public void OnlyConfiguredNativeFieldsAreOverlaid()
        {
            var nativeOptions = new NativeMethods.OperationOptions
            {
                MaxFailoverRetryCount = 17,
                EndToEndTimeoutMilliseconds = -1,
                MaxThrottleRetryCount = -1,
                MaxThrottleRetryWaitTimeMilliseconds = -1,
            };

            GatewaySettings.Capture(new GatewayPrototypeOptions
            {
                MaxThrottleRetries = 0,
                OperationTimeout = TimeSpan.FromSeconds(3),
            }).ApplyTo(ref nativeOptions);

            Assert.Multiple(() =>
            {
                Assert.That(nativeOptions.MaxThrottleRetryCount, Is.EqualTo(0));
                Assert.That(nativeOptions.MaxThrottleRetryWaitTimeMilliseconds, Is.EqualTo(-1));
                Assert.That(nativeOptions.EndToEndTimeoutMilliseconds, Is.EqualTo(3000));
                Assert.That(nativeOptions.MaxFailoverRetryCount, Is.EqualTo(17));
            });
        }

        [Test]
        public void ManagedStructsMatchThePinnedNativeAbi()
        {
            Assert.Multiple(() =>
            {
                Assert.That(IntPtr.Size, Is.EqualTo(8));
                Assert.That(Marshal.SizeOf<NativeMethods.OperationOptions>(), Is.EqualTo(136));
                Assert.That(
                    Marshal.OffsetOf<NativeMethods.OperationOptions>(
                        nameof(NativeMethods.OperationOptions.MaxThrottleRetryCount)).ToInt32(),
                    Is.EqualTo(104));
                Assert.That(
                    Marshal.OffsetOf<NativeMethods.OperationOptions>(
                        nameof(NativeMethods.OperationOptions.HedgeThresholdMilliseconds)).ToInt32(),
                    Is.EqualTo(128));
                Assert.That(Marshal.SizeOf<NativeMethods.DriverOptionsConfigV2>(), Is.EqualTo(72));
                Assert.That(Marshal.OffsetOf<NativeMethods.DriverOptionsConfigV2>(nameof(NativeMethods.DriverOptionsConfigV2.ResourceNameValidationEnabled)).ToInt32(), Is.EqualTo(64));
                Assert.That(
                    Marshal.OffsetOf<NativeMethods.DriverOptionsConfigV2>(
                        nameof(NativeMethods.DriverOptionsConfigV2.OperationOptions)).ToInt32(),
                    Is.EqualTo(32));
            });
        }

        [Test]
        public void TokenCredentialFromDependencyInjectionRequiresAKeyForManagementWritesOnly()
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder();
            builder.Configuration.AddInMemoryCollection(ClientConfiguration());
            builder.AddCosmosPrototypeClient("Cosmos", settings =>
            {
                settings.Credential.Key = null;
                settings.CredentialProvider = new ThrowingTokenCredential();
            });

            using ServiceProvider provider = builder.Services.BuildServiceProvider();
            GatewayPrototypeClient client = provider.GetRequiredService<GatewayPrototypeClient>();

            Assert.That(Assert.Throws<NotSupportedException>(() => client.CreateDatabaseAsync("db")).Message,
                Does.Contain("account key"));
            Assert.That(Assert.Throws<NotSupportedException>(() => client.CreateContainerAsync("db", "c", "/pk")).Message,
                Does.Contain("account key"));
            Assert.That(client.IsNativeTransportCreated, Is.False);
        }

        private static GatewayPrototypeClientSettings ReadSettings()
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(ClientConfiguration())
                .Build();
            return configuration.GetAzureClientSettings<GatewayPrototypeClientSettings>("Cosmos");
        }

        private static Dictionary<string, string> ClientConfiguration() =>
            new Dictionary<string, string>
            {
                ["Cosmos:Endpoint"] = "https://prototype.documents.azure.com/",
                ["Cosmos:Credential:CredentialSource"] = "ApiKeyCredential",
                ["Cosmos:Credential:Key"] = "prototype-key",
                ["Cosmos:Options:MaxThrottleRetries"] = "2",
                ["Cosmos:Options:MaxThrottleRetryWaitTime"] = "00:00:05",
                ["Cosmos:Options:OperationTimeout"] = "00:00:10",
            };

        private sealed class RecordingTransport : INativeOperationTransport
        {
            internal List<GatewaySettings> ItemOptions { get; } = new List<GatewaySettings>();

            public Task<NativeResponse> CreateDatabaseAsync(string databaseId, GatewaySettings operationOptions) =>
                Task.FromResult(new NativeResponse(0, 201, Array.Empty<byte>(), null));

            public Task<NativeResponse> CreateContainerAsync(
                string databaseId,
                string containerId,
                string partitionKeyPath,
                GatewaySettings operationOptions) =>
                Task.FromResult(new NativeResponse(0, 201, Array.Empty<byte>(), null));

            public Task<NativeResponse> CreateItemAsync(
                string databaseId,
                string containerId,
                string partitionKeyValue,
                ReadOnlyMemory<byte> itemJson,
                GatewaySettings operationOptions)
            {
                ItemOptions.Add(operationOptions);
                return Task.FromResult(new NativeResponse(0, 201, Array.Empty<byte>(), null));
            }

            public void Dispose()
            {
            }
        }

        private sealed class ThrowingTokenCredential : TokenCredential
        {
            public override AccessToken GetToken(
                TokenRequestContext requestContext,
                CancellationToken cancellationToken) =>
                throw new NotSupportedException();

            public override ValueTask<AccessToken> GetTokenAsync(
                TokenRequestContext requestContext,
                CancellationToken cancellationToken) =>
                throw new NotSupportedException();
        }
    }
}
