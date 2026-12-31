// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Threading;
using System.Threading.Tasks;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.Configuration;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.Diagnostics;
using Azure.Monitor.OpenTelemetry.Exporter.Tests.CommonTestFramework;
using Xunit;

namespace Azure.Monitor.OpenTelemetry.Exporter.Tests
{
    public class OneSettingsConfigurationManagerTests
    {
        [Fact]
        public void InstanceIsProcessWide()
        {
            Assert.Same(OneSettingsConfigurationManager.Instance, OneSettingsConfigurationManager.Instance);
        }

        [Fact]
        public void InitializeIsIdempotent()
        {
            var manager = new OneSettingsConfigurationManager();
            Assert.False(manager.IsInitialized);

            manager.Initialize();
            manager.Initialize();

            Assert.True(manager.IsInitialized);
        }

        [Fact]
        public async Task PollingStubReturnsDefaultRefreshInterval()
        {
            var manager = new OneSettingsConfigurationManager();
            TimeSpan result = await manager.GetConfigurationAndRefreshIntervalAsync();

            Assert.Equal(OneSettingsConstants.DefaultRefreshInterval, result);
        }

        [Theory]
        [InlineData("faulted task", "Test exception")]
        [InlineData("synchronous throw", "Test exception")]
        [InlineData("null task", "returned a null task")]
        public async Task CallbackFailuresAreLoggedAndIsolated(string failure, string expectedMessage)
        {
            var manager = new OneSettingsConfigurationManager();
            var settings = new Dictionary<string, string>();
            var successfulCallbackInvoked = false;
            using var listener = new TestEventListener();
            listener.EnableEvents(AzureMonitorExporterEventSource.Log, EventLevel.Warning, EventKeywords.All);
            using IDisposable failedRegistration = manager.RegisterCallback(
                _ => failure switch
                {
                    "faulted task" => Task.FromException(new InvalidOperationException("Test exception")),
                    "synchronous throw" => throw new InvalidOperationException("Test exception"),
                    "null task" => null!, // Deliberately violate the callback contract to exercise failure reporting.
                    _ => throw new ArgumentOutOfRangeException(nameof(failure))
                });
            using IDisposable successfulRegistration = manager.RegisterCallback(
                _ =>
                {
                    successfulCallbackInvoked = true;
                    return Task.CompletedTask;
                });

            await manager.NotifyCallbacksAsync(settings);

            Assert.True(successfulCallbackInvoked);
            EventWrittenEventArgs diagnostic = Assert.Single(listener.Messages, e => e.EventName == "OneSettingsCallbackFailed");
            Assert.Equal(EventLevel.Warning, diagnostic.Level);
            Assert.Contains(expectedMessage, Assert.IsType<string>(Assert.Single(diagnostic.Payload!)));
        }

        [Fact]
        public async Task CallbacksAreAwaitedInRegistrationOrder()
        {
            var manager = new OneSettingsConfigurationManager();
            var releaseFirstCallback = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var calls = new List<string>();
            using IDisposable first = manager.RegisterCallback(async _ =>
            {
                calls.Add("first started");
                await releaseFirstCallback.Task.ConfigureAwait(false);
                calls.Add("first completed");
            });
            using IDisposable second = manager.RegisterCallback(_ =>
            {
                calls.Add("second");
                return Task.CompletedTask;
            });

            Task notification = manager.NotifyCallbacksAsync(new Dictionary<string, string>());
            try
            {
                Assert.Equal(new[] { "first started" }, calls);
                Assert.False(notification.IsCompleted);
            }
            finally
            {
                releaseFirstCallback.SetResult(true);
                await notification;
            }

            Assert.Equal(new[] { "first started", "first completed", "second" }, calls);
        }

        [Fact]
        public async Task DisposedRegistrationIsNotInvoked()
        {
            var manager = new OneSettingsConfigurationManager();
            var settings = new Dictionary<string, string>();
            var callbackInvoked = false;
            IDisposable registration = manager.RegisterCallback(
                _ =>
                {
                    callbackInvoked = true;
                    return Task.CompletedTask;
                });

            registration.Dispose();
            await manager.NotifyCallbacksAsync(settings);

            Assert.False(callbackInvoked);
        }

        [Fact]
        public async Task ConcurrentRegistrationsAndDisposalsDoNotLoseUpdates()
        {
            var manager = new OneSettingsConfigurationManager();
            const int RegistrationCount = 32;
            int callbackInvocations = 0;
            var registrationTasks = new Task<IDisposable>[RegistrationCount];

            for (int i = 0; i < registrationTasks.Length; i++)
            {
                registrationTasks[i] = Task.Run(() =>
                    manager.RegisterCallback(
                        _ =>
                        {
                            Interlocked.Increment(ref callbackInvocations);
                            return Task.CompletedTask;
                        }));
            }

            IDisposable[] registrations = await Task.WhenAll(registrationTasks);
            await manager.NotifyCallbacksAsync(new Dictionary<string, string>());

            Assert.Equal(RegistrationCount, callbackInvocations);

            var disposalTasks = new Task[RegistrationCount];
            for (int i = 0; i < disposalTasks.Length; i++)
            {
                IDisposable registration = registrations[i];
                disposalTasks[i] = Task.Run(registration.Dispose);
            }

            await Task.WhenAll(disposalTasks);
            await manager.NotifyCallbacksAsync(new Dictionary<string, string>());

            Assert.Equal(RegistrationCount, callbackInvocations);
        }
    }
}
