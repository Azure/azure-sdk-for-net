// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the MIT License. See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.TestFramework;
using Azure.Messaging.ServiceBus;
using Microsoft.Azure.WebJobs.Extensions.ServiceBus.Config;
using Microsoft.Azure.WebJobs.Host;
using Microsoft.Azure.WebJobs.Host.Executors;
using Microsoft.Azure.WebJobs.Host.Scale;
using Microsoft.Azure.WebJobs.Host.TestCommon;
using Microsoft.Azure.WebJobs.ServiceBus.Listeners;
using Microsoft.Azure.WebJobs.ServiceBus.Tests;
using Microsoft.Extensions.Azure;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;

namespace Microsoft.Azure.WebJobs.ServiceBus.UnitTests.Listeners
{
    public class ServiceBusListenerTests
    {
        private readonly ServiceBusListener _listener;
        private readonly Mock<ITriggeredFunctionExecutor> _mockExecutor;
        private readonly Mock<MessagingProvider> _mockMessagingProvider;
        private readonly Mock<ServiceBusClientFactory> _mockClientFactory;
        private readonly Mock<MessageProcessor> _mockMessageProcessor;
        private readonly TestLoggerProvider _loggerProvider;
        private readonly LoggerFactory _loggerFactory;
        private readonly string _functionId = "test-functionid";
        private readonly string _entityPath = "test-entity-path";
        private readonly string _connection = "connection";
        private readonly string _testConnection = "Endpoint=sb://test.servicebus.windows.net/;SharedAccessKeyName=RootManageSharedAccessKey;SharedAccessKey=abc123=";
        private readonly Mock<IConcurrencyThrottleManager> _mockConcurrencyThrottleManager;
        private readonly ServiceBusClient _client;
        private readonly ConcurrencyManager _concurrencyManager;
        private readonly Mock<IDrainModeManager> _mockDrainModeManager;

        public ServiceBusListenerTests()
        {
            _mockExecutor = new Mock<ITriggeredFunctionExecutor>(MockBehavior.Strict);

            _client = new ServiceBusClient(_testConnection);
            ServiceBusProcessor processor = _client.CreateProcessor(_entityPath);
            ServiceBusReceiver receiver = _client.CreateReceiver(_entityPath);
            var configuration = ConfigurationUtilities.CreateConfiguration(new KeyValuePair<string, string>(_connection, _testConnection));

            ServiceBusOptions config = new ServiceBusOptions
            {
                ProcessErrorAsync = ExceptionReceivedHandler
            };
            _mockMessageProcessor = new Mock<MessageProcessor>(MockBehavior.Strict, processor);

            _mockMessagingProvider = new Mock<MessagingProvider>(new OptionsWrapper<ServiceBusOptions>(config));
            _mockClientFactory = new Mock<ServiceBusClientFactory>(configuration, Mock.Of<AzureComponentFactory>(), _mockMessagingProvider.Object, new AzureEventSourceLogForwarder(new NullLoggerFactory()), new OptionsWrapper<ServiceBusOptions>(new ServiceBusOptions()));

            _mockDrainModeManager = new Mock<IDrainModeManager>();
            _mockDrainModeManager.Setup(p => p.IsDrainModeEnabled).Returns(true);

            _mockMessagingProvider
                .Setup(p => p.CreateMessageProcessor(It.IsAny<ServiceBusClient>(), _entityPath, It.IsAny<ServiceBusProcessorOptions>()))
                .Returns(_mockMessageProcessor.Object);

            _mockMessagingProvider
                    .Setup(p => p.CreateBatchMessageReceiver(It.IsAny<ServiceBusClient>(), _entityPath, default))
                    .Returns(receiver);

            _loggerFactory = new LoggerFactory();
            _loggerProvider = new TestLoggerProvider();
            _loggerFactory.AddProvider(_loggerProvider);

            var concurrencyOptions = new OptionsWrapper<ConcurrencyOptions>(new ConcurrencyOptions());
            _mockConcurrencyThrottleManager = new Mock<IConcurrencyThrottleManager>(MockBehavior.Strict);
            _concurrencyManager = new ConcurrencyManager(concurrencyOptions, _loggerFactory, _mockConcurrencyThrottleManager.Object);

            _listener = new ServiceBusListener(
                _functionId,
                ServiceBusEntityType.Queue,
                _entityPath,
                false,
                config.AutoCompleteMessages,
                config.MaxMessageBatchSize,
                _mockExecutor.Object,
                config,
                "connection",
                _mockMessagingProvider.Object,
                _loggerFactory,
                false,
                _mockClientFactory.Object,
                _concurrencyManager,
                _mockDrainModeManager.Object);
        }

        [SetUp]
        public void Setup()
        {
            _loggerProvider.ClearAllLogMessages();
            _listener.Started = true;
            _listener.Disposed = false;
        }

        [Test]
        [Category("DynamicConcurrency")]
        public void ConcurrencyUpdateManager_UpdatesProcessorConcurrency()
        {
            var concurrencyOptions = new OptionsWrapper<ConcurrencyOptions>(new ConcurrencyOptions { DynamicConcurrencyEnabled = true });
            var concurrencyManager = new ConcurrencyManager(concurrencyOptions, _loggerFactory, _mockConcurrencyThrottleManager.Object);
            _mockConcurrencyThrottleManager.Setup(p => p.GetStatus()).Returns(new ConcurrencyThrottleAggregateStatus { State = ThrottleState.Disabled });
            ServiceBusProcessor processor = _client.CreateProcessor(_entityPath);
            Lazy<MessageProcessor> messageProcessor = new Lazy<MessageProcessor>(() => new MessageProcessor(processor));
            ILogger logger = _loggerFactory.CreateLogger("test");
            ServiceBusListener.ConcurrencyUpdateManager concurrencyUpdateManager = new ServiceBusListener.ConcurrencyUpdateManager(concurrencyManager, messageProcessor, null, false, _functionId, logger);

            // when no messages are being processed, concurrency is not adjusted
            Assert.AreEqual(1, processor.MaxConcurrentCalls);
            SetFunctionCurrentConcurrency(concurrencyManager, _functionId, 10);
            concurrencyUpdateManager.UpdateConcurrency();
            Assert.AreEqual(1, processor.MaxConcurrentCalls);

            // ensure processor concurrency is adjusted up
            concurrencyUpdateManager.MessageProcessed();
            concurrencyUpdateManager.UpdateConcurrency();
            Assert.AreEqual(10, processor.MaxConcurrentCalls);

            // ensure processor concurrency is adjusted down
            SetFunctionCurrentConcurrency(concurrencyManager, _functionId, 5);
            concurrencyUpdateManager.MessageProcessed();
            concurrencyUpdateManager.UpdateConcurrency();
            Assert.AreEqual(5, processor.MaxConcurrentCalls);
        }

        [Test]
        [Category("DynamicConcurrency")]
        public void ConcurrencyUpdateManager_Sessions_UpdatesProcessorConcurrency()
        {
            var concurrencyOptions = new OptionsWrapper<ConcurrencyOptions>(new ConcurrencyOptions { DynamicConcurrencyEnabled = true });
            var concurrencyManager = new ConcurrencyManager(concurrencyOptions, _loggerFactory, _mockConcurrencyThrottleManager.Object);
            _mockConcurrencyThrottleManager.Setup(p => p.GetStatus()).Returns(new ConcurrencyThrottleAggregateStatus { State = ThrottleState.Disabled });
            ServiceBusSessionProcessor sessionProcessor = _client.CreateSessionProcessor(_entityPath, new ServiceBusSessionProcessorOptions { MaxConcurrentSessions = 1, MaxConcurrentCallsPerSession = 1 });
            Lazy<SessionMessageProcessor> sessionMessageProcessor = new Lazy<SessionMessageProcessor>(() => new SessionMessageProcessor(sessionProcessor));
            ILogger logger = _loggerFactory.CreateLogger("test");
            ServiceBusListener.ConcurrencyUpdateManager concurrencyUpdateManager = new ServiceBusListener.ConcurrencyUpdateManager(concurrencyManager, null, sessionMessageProcessor, true, _functionId, logger);

            // when no messages are being processed, concurrency is not adjusted
            Assert.AreEqual(1, sessionProcessor.MaxConcurrentSessions);
            Assert.AreEqual(1, sessionProcessor.MaxConcurrentCallsPerSession);
            SetFunctionCurrentConcurrency(concurrencyManager, _functionId, 10);
            concurrencyUpdateManager.UpdateConcurrency();
            Assert.AreEqual(1, sessionProcessor.MaxConcurrentSessions);
            Assert.AreEqual(1, sessionProcessor.MaxConcurrentCallsPerSession);

            // ensure processor concurrency is adjusted up
            concurrencyUpdateManager.MessageProcessed();
            concurrencyUpdateManager.UpdateConcurrency();
            Assert.AreEqual(10, sessionProcessor.MaxConcurrentSessions);
            Assert.AreEqual(1, sessionProcessor.MaxConcurrentCallsPerSession);

            // ensure processor concurrency is adjusted down
            SetFunctionCurrentConcurrency(concurrencyManager, _functionId, 5);
            concurrencyUpdateManager.MessageProcessed();
            concurrencyUpdateManager.UpdateConcurrency();
            Assert.AreEqual(5, sessionProcessor.MaxConcurrentSessions);
            Assert.AreEqual(1, sessionProcessor.MaxConcurrentCallsPerSession);
        }

        [Test]
        public async Task ProcessMessageAsync_Success()
        {
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
                messageId: Guid.NewGuid().ToString(),
                sequenceNumber: 1,
                deliveryCount: 55,
                enqueuedTime: DateTimeOffset.Now,
                lockedUntil: DateTimeOffset.Now);
            var receiver = new Mock<ServiceBusReceiver>().Object;
            var args = new ProcessMessageEventArgs(message, receiver, CancellationToken.None);
            _mockMessageProcessor.Setup(p => p.BeginProcessingMessageAsync(It.IsAny<ServiceBusMessageActions>(), message, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            FunctionResult result = new FunctionResult(true);
            _mockExecutor.Setup(p => p.TryExecuteAsync(It.Is<TriggeredFunctionData>(q => ((ServiceBusTriggerInput)q.TriggerValue).Messages[0] == message), It.IsAny<CancellationToken>())).ReturnsAsync(result);

            _mockMessageProcessor.Setup(p => p.CompleteProcessingMessageAsync(It.IsAny<ServiceBusMessageActions>(), message, result, It.IsAny<CancellationToken>())).Returns(Task.FromResult(0));

            await _listener.ProcessMessageAsync(args);

            _mockMessageProcessor.VerifyAll();
            _mockExecutor.VerifyAll();
            _mockMessageProcessor.VerifyAll();
        }

        [Test]
        public async Task ProcessMessageAsync_BeginProcessingReturnsFalse_MessageNotProcessed()
        {
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(messageId: Guid.NewGuid().ToString());
            var receiver = new Mock<ServiceBusReceiver>().Object;

            _mockMessageProcessor.Setup(p => p.BeginProcessingMessageAsync(
                It.IsAny<ServiceBusMessageActions>(),
                message,
                It.IsAny<CancellationToken>())).ReturnsAsync(false);
            var args = new ProcessMessageEventArgs(message, receiver, CancellationToken.None);

            await _listener.ProcessMessageAsync(args);

            _mockMessageProcessor.VerifyAll();
        }

        [Test]
        public async Task SessionIdleTimeoutRespected()
        {
            var mockClient = new Mock<ServiceBusClient>();
            var mockSessionReceiver = new Mock<ServiceBusSessionReceiver>();

            var options = new ServiceBusOptions
            {
                ProcessErrorAsync = ExceptionReceivedHandler,
                SessionIdleTimeout = TimeSpan.FromSeconds(5)
            };

            _mockMessagingProvider
                .Setup(p => p.CreateClient(_testConnection, It.IsAny<ServiceBusClientOptions>()))
                .Returns(mockClient.Object);

            mockClient
                .Setup(c => c.AcceptNextSessionAsync(_entityPath, It.IsAny<ServiceBusSessionReceiverOptions>(), It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(mockSessionReceiver.Object));

            mockSessionReceiver
                .Setup(r => r.ReceiveMessagesAsync(options.MaxMessageBatchSize, options.SessionIdleTimeout, It.IsAny<CancellationToken>()))
                .Returns(async () =>
                {
                    // need to simulate IO otherwise listener loop just spins
                    await Task.Delay(1);
                    return await Task.FromResult<IReadOnlyList<ServiceBusReceivedMessage>>(new List<ServiceBusReceivedMessage>(0));
                });

            var listener = new ServiceBusListener(
                _functionId,
                ServiceBusEntityType.Queue,
                _entityPath,
                true,
                true,
                options.MaxMessageBatchSize,
                _mockExecutor.Object,
                options,
                _connection,
                _mockMessagingProvider.Object,
                _loggerFactory,
                false,
                _mockClientFactory.Object,
                _concurrencyManager,
                _mockDrainModeManager.Object);

            await listener.StartAsync(CancellationToken.None);
            await listener.StopAsync(CancellationToken.None);
            mockSessionReceiver.VerifyAll();
        }

        [Test]
        public async Task SessionIdleTimeoutIgnoredWhenNotUsingSessions()
        {
            var mockReceiver = new Mock<ServiceBusReceiver>();

            var options = new ServiceBusOptions
            {
                ProcessErrorAsync = ExceptionReceivedHandler,
                SessionIdleTimeout = TimeSpan.FromSeconds(5)
            };

            _mockMessagingProvider
                .Setup(p => p.CreateBatchMessageReceiver(It.IsAny<ServiceBusClient>(), _entityPath, It.IsAny<ServiceBusReceiverOptions>()))
                .Returns(mockReceiver.Object);

            mockReceiver
                .Setup(r => r.ReceiveMessagesAsync(options.MaxMessageBatchSize, null, It.IsAny<CancellationToken>()))
                .Returns(async () =>
                {
                    // need to simulate IO otherwise listener loop just spins
                    await Task.Delay(1);
                    return await Task.FromResult<IReadOnlyList<ServiceBusReceivedMessage>>(new List<ServiceBusReceivedMessage>(0));
                });

            var listener = new ServiceBusListener(
                _functionId,
                ServiceBusEntityType.Queue,
                _entityPath,
                false,
                true,
                options.MaxMessageBatchSize,
                _mockExecutor.Object,
                options,
                _connection,
                _mockMessagingProvider.Object,
                _loggerFactory,
                false,
                _mockClientFactory.Object,
                _concurrencyManager,
                _mockDrainModeManager.Object);

            await listener.StartAsync(CancellationToken.None);
            await listener.StopAsync(CancellationToken.None);
            mockReceiver.VerifyAll();
        }

        [Test]
        public void GetMonitor_ReturnsExpectedValue()
        {
            IScaleMonitor scaleMonitor = _listener.GetMonitor();

            Assert.AreEqual(typeof(ServiceBusScaleMonitor), scaleMonitor.GetType());
            Assert.AreEqual(scaleMonitor.Descriptor.Id, $"{_functionId}-ServiceBusTrigger-{_entityPath}".ToLower());

            var scaleMonitor2 = _listener.GetMonitor();

            Assert.AreSame(scaleMonitor, scaleMonitor2);
        }

        [TestCase("success", false)]
        [TestCase("failure", false)]
        [TestCase("throw", false)]
        [TestCase("cancel", false)]
        [TestCase("success", true)]
        public async Task BatchRenewalCoversWaitingAndDrainAndStopsAfterInvocation(string outcome, bool waitForBatch)
        {
            var receiver = new Mock<ServiceBusReceiver>();
            receiver.SetupGet(r => r.FullyQualifiedNamespace).Returns("test.servicebus.windows.net");
            receiver.SetupGet(r => r.EntityPath).Returns(_entityPath);
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(lockedUntil: DateTimeOffset.UtcNow);
            var renewed = new TaskCompletionSource<CancellationToken>(TaskCreationOptions.RunContinuationsAsynchronously);
            var invoked = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var release = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            receiver.Setup(r => r.RenewMessageLockAsync(message, It.IsAny<CancellationToken>()))
                .Returns(async (ServiceBusReceivedMessage _, CancellationToken token) =>
                {
                    renewed.TrySetResult(token);
                    await Task.Delay(Timeout.Infinite, token);
                });
            int receives = 0;
            receiver.Setup(r => r.ReceiveMessagesAsync(It.IsAny<int>(), null, It.IsAny<CancellationToken>()))
                .Returns(async (int _, TimeSpan? wait, CancellationToken token) =>
                {
                    if (Interlocked.Increment(ref receives) == 1)
                    {
                        return new[] { message };
                    }

                    await Task.Delay(Timeout.Infinite, token);
                    return Array.Empty<ServiceBusReceivedMessage>();
                });
            var executor = new Mock<ITriggeredFunctionExecutor>();
            executor.Setup(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .Returns(async (TriggeredFunctionData _, CancellationToken token) =>
                {
                    invoked.TrySetResult(true);
                    var cancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    using (token.Register(() => cancelled.TrySetCanceled()))
                    {
                        Task completed = outcome == "cancel"
                            ? cancelled.Task
                            : await Task.WhenAny(release.Task, cancelled.Task);
                        await completed;
                    }
                    if (outcome == "throw")
                    {
                        throw new InvalidOperationException("Handler failure");
                    }

                    return new FunctionResult(outcome == "success");
                });
            _mockMessagingProvider.Setup(p => p.CreateBatchMessageReceiver(
                It.IsAny<ServiceBusClient>(), _entityPath, It.IsAny<ServiceBusReceiverOptions>())).Returns(receiver.Object);
            var options = new ServiceBusOptions
            {
                MaxMessageBatchSize = 2,
                MinMessageBatchSize = waitForBatch ? 2 : 1,
                MaxBatchWaitTime = TimeSpan.FromSeconds(10)
            };
            var drainManager = new Mock<IDrainModeManager>();
            drainManager.SetupGet(d => d.IsDrainModeEnabled).Returns(outcome != "cancel");
            using var listener = new ServiceBusListener(
                _functionId, ServiceBusEntityType.Queue, _entityPath, false, true, options.MaxMessageBatchSize,
                executor.Object, options, _connection, _mockMessagingProvider.Object, _loggerFactory, false,
                _mockClientFactory.Object, _concurrencyManager, drainManager.Object);
            Task stopping = null;
            await listener.StartAsync(CancellationToken.None);
            try
            {
                var renewalToken = await renewed.Task.TimeoutAfterDefault();
                if (waitForBatch)
                {
                    Assert.IsFalse(invoked.Task.IsCompleted, "Renewal must start before the partial batch is dispatched.");
                }
                else
                {
                    await invoked.Task.TimeoutAfterDefault();
                }

                stopping = listener.StopAsync(CancellationToken.None);
                await invoked.Task.TimeoutAfterDefault();
                Assert.AreEqual(outcome == "cancel", renewalToken.IsCancellationRequested,
                    "Only non-drain shutdown should cancel renewal before the invocation finishes.");
                release.TrySetResult(true);
                await stopping.TimeoutAfterDefault();
                Assert.IsTrue(renewalToken.IsCancellationRequested);
                receiver.Verify(r => r.CompleteMessageAsync(message, It.IsAny<CancellationToken>()),
                    outcome == "success" ? Times.Once() : Times.Never());
                receiver.Verify(r => r.AbandonMessageAsync(message, It.IsAny<IDictionary<string, object>>(), It.IsAny<CancellationToken>()),
                    outcome == "failure" ? Times.Once() : Times.Never());
            }
            finally
            {
                release.TrySetResult(true);
                await (stopping ?? listener.StopAsync(CancellationToken.None));
            }
        }

        [Test]
        public async Task SparseBatchDispatchContinuesAfterSettlementFailure()
        {
            var first = ServiceBusModelFactory.ServiceBusReceivedMessage(lockTokenGuid: Guid.NewGuid());
            var second = ServiceBusModelFactory.ServiceBusReceivedMessage(lockTokenGuid: Guid.NewGuid());
            var failure = new ServiceBusException("Settlement failed", ServiceBusFailureReason.MessageLockLost);
            var firstSettlement = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var secondSettlement = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var receiver = new Mock<ServiceBusReceiver>();
            receiver.SetupGet(r => r.FullyQualifiedNamespace).Returns("test.servicebus.windows.net");
            receiver.SetupGet(r => r.EntityPath).Returns(_entityPath);
            receiver.Setup(r => r.CompleteMessageAsync(first, It.IsAny<CancellationToken>()))
                .Returns(() =>
                {
                    firstSettlement.TrySetResult(true);
                    return Task.FromException(failure);
                });
            receiver.Setup(r => r.CompleteMessageAsync(second, It.IsAny<CancellationToken>()))
                .Returns(() =>
                {
                    secondSettlement.TrySetResult(true);
                    return Task.CompletedTask;
                });

            int receives = 0;
            receiver.Setup(r => r.ReceiveMessagesAsync(It.IsAny<int>(), null, It.IsAny<CancellationToken>()))
                .Returns(async (int _, TimeSpan? wait, CancellationToken token) =>
                {
                    switch (Interlocked.Increment(ref receives))
                    {
                        case 1:
                            return new[] { first };
                        case 2:
                            using (token.Register(() => firstSettlement.TrySetCanceled()))
                            {
                                await firstSettlement.Task.ConfigureAwait(false);
                            }
                            return new[] { second };
                        default:
                            await Task.Delay(Timeout.Infinite, token);
                            return Array.Empty<ServiceBusReceivedMessage>();
                    }
                });
            var executor = new Mock<ITriggeredFunctionExecutor>(MockBehavior.Strict);
            executor.Setup(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FunctionResult(true));
            _mockMessagingProvider.Setup(p => p.CreateBatchMessageReceiver(
                It.IsAny<ServiceBusClient>(), _entityPath, It.IsAny<ServiceBusReceiverOptions>())).Returns(receiver.Object);
            var options = new ServiceBusOptions
            {
                MaxMessageBatchSize = 2,
                MinMessageBatchSize = 2,
                MaxBatchWaitTime = TimeSpan.FromMilliseconds(250),
                MaxAutoLockRenewalDuration = TimeSpan.Zero
            };
            using var listener = new ServiceBusListener(
                _functionId, ServiceBusEntityType.Queue, _entityPath, false, true, options.MaxMessageBatchSize,
                executor.Object, options, _connection, _mockMessagingProvider.Object, _loggerFactory, false,
                _mockClientFactory.Object, _concurrencyManager, _mockDrainModeManager.Object);

            await listener.StartAsync(CancellationToken.None);
            try
            {
                await firstSettlement.Task.TimeoutAfterDefault();
                var completed = await Task.WhenAny(
                    secondSettlement.Task, Task.Delay(options.MaxBatchWaitTime + TimeSpan.FromSeconds(2)));

                Assert.AreSame(secondSettlement.Task, completed, "The second sparse batch did not dispatch on its own timer.");
            }
            finally
            {
                try
                {
                    await listener.StopAsync(CancellationToken.None).TimeoutAfterDefault();
                }
                catch (ServiceBusException ex) when (ReferenceEquals(ex, failure) && !secondSettlement.Task.IsCompleted)
                {
                    // Do not mask the dispatch assertion with the original monitor fault during cleanup.
                }
            }

            executor.Verify(e => e.TryExecuteAsync(It.IsAny<TriggeredFunctionData>(), It.IsAny<CancellationToken>()), Times.Exactly(2));
            Assert.IsTrue(_loggerProvider.GetAllLogMessages().Any(entry => entry.Level == LogLevel.Error &&
                entry.FormattedMessage.Contains("message batch cache monitor")));
        }

        [Test]
        public void StopAsync_LogListenerDetails()
        {
            Assert.DoesNotThrow(() => _listener.StopAsync(CancellationToken.None));
            Assert.NotNull(_loggerProvider.GetAllLogMessages()
                .SingleOrDefault(x => x.FormattedMessage.StartsWith("Attempting to stop ServiceBus listener")));
            Assert.NotNull(_loggerProvider.GetAllLogMessages()
                .SingleOrDefault(x => x.FormattedMessage.StartsWith("ServiceBus listener stopped")));
        }

        [Test]
        public async Task StopAsync_SessionDrain_ClosesProcessor()
        {
            var processor = new Mock<ServiceBusSessionProcessor>(MockBehavior.Strict);
            processor
                .Setup(p => p.CloseAsync(CancellationToken.None))
                .Returns(Task.CompletedTask);
            ServiceBusListener listener = CreateSessionListener(processor.Object, isDrainModeEnabled: true);

            await listener.StopAsync(CancellationToken.None);

            processor.Verify(p => p.CloseAsync(CancellationToken.None), Times.Once);
            processor.Verify(p => p.StopProcessingAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Test]
        public async Task StopAsync_SessionWithoutDrain_PreservesRestartableProcessor()
        {
            var processor = new RestartableSessionProcessor();
            ServiceBusListener listener = CreateSessionListener(processor, isDrainModeEnabled: false);

            await listener.StopAsync(CancellationToken.None);
            await processor.StartProcessingAsync(CancellationToken.None);

            Assert.AreEqual(1, processor.StopCount);
            Assert.AreEqual(1, processor.StartCount);
            Assert.AreEqual(0, processor.CloseCount);
        }

        [Test]
        public async Task StopAsync_SessionDrain_AwaitsProcessorClose()
        {
            var closeStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var inFlightHandlerCompleted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            bool receiverClosed = false;
            var processor = new Mock<ServiceBusSessionProcessor>(MockBehavior.Strict);
            processor
                .Setup(p => p.CloseAsync(CancellationToken.None))
                .Returns(async () =>
                {
                    closeStarted.SetResult(true);
                    await inFlightHandlerCompleted.Task;
                    receiverClosed = true;
                });
            ServiceBusListener listener = CreateSessionListener(processor.Object, isDrainModeEnabled: true);

            Task stopTask = listener.StopAsync(CancellationToken.None);
            await closeStarted.Task;

            Assert.IsFalse(stopTask.IsCompleted);
            Assert.IsFalse(receiverClosed);

            inFlightHandlerCompleted.SetResult(true);
            await stopTask;

            Assert.IsTrue(receiverClosed);
        }

        [Test]
        public async Task Dispose_AfterSessionDrainClose_IsIdempotent()
        {
            var processor = new Mock<ServiceBusSessionProcessor>(MockBehavior.Strict);
            processor
                .Setup(p => p.CloseAsync(CancellationToken.None))
                .Returns(Task.CompletedTask);
            ServiceBusListener listener = CreateSessionListener(processor.Object, isDrainModeEnabled: true);

            await listener.StopAsync(CancellationToken.None);

            Assert.DoesNotThrow(listener.Dispose);
            Assert.DoesNotThrow(listener.Dispose);
            processor.Verify(p => p.CloseAsync(CancellationToken.None), Times.Exactly(2));
        }

        [Test]
        public void StopAsync_ThrowsIfStopped()
        {
            try
            {
                _listener.Started = false;
                Assert.ThrowsAsync<InvalidOperationException>(() => _listener.StopAsync(CancellationToken.None));
                Assert.NotNull(_loggerProvider.GetAllLogMessages()
                    .SingleOrDefault(x => x.FormattedMessage.StartsWith("Attempting to stop ServiceBus listener")));
                Assert.NotNull(_loggerProvider.GetAllLogMessages()
                    .SingleOrDefault(x => x.FormattedMessage.StartsWith("ServiceBus listener stopped")));
            }
            finally
            {
                _listener.Started = true;
            }
        }

        [Test]
        public void ProcessMessageAsync_LogsWarning_Stopped()
        {
            _listener.Started = false;
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
                messageId: Guid.NewGuid().ToString(),
                sequenceNumber: 1,
                deliveryCount: 55,
                enqueuedTime: DateTimeOffset.Now,
                lockedUntil: DateTimeOffset.Now);
            var receiver = new Mock<ServiceBusReceiver>().Object;
            var args = new ProcessMessageEventArgs(message, receiver, CancellationToken.None);

            Assert.That(
                async () => await _listener.ProcessMessageAsync(args),
                Throws.InstanceOf<InvalidOperationException>());

            Assert.NotNull(_loggerProvider.GetAllLogMessages()
                .SingleOrDefault(
                    x => x.FormattedMessage.StartsWith("Message received for a listener that is not in a running state. The message will not be delivered to the function, " +
                                                       "and instead will be abandoned. (Listener started = False, Listener disposed = False") && x.Level == LogLevel.Warning));
        }

        [Test]
        public void ProcessMessageAsync_LogsWarning_Disposed()
        {
            _listener.Disposed = true;
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
                messageId: Guid.NewGuid().ToString(),
                sequenceNumber: 1,
                deliveryCount: 55,
                enqueuedTime: DateTimeOffset.Now,
                lockedUntil: DateTimeOffset.Now);
            var receiver = new Mock<ServiceBusReceiver>().Object;
            var args = new ProcessMessageEventArgs(message, receiver, CancellationToken.None);

            Assert.That(
                async () => await _listener.ProcessMessageAsync(args),
                Throws.InstanceOf<InvalidOperationException>());

            Assert.NotNull(_loggerProvider.GetAllLogMessages()
                .SingleOrDefault(
                    x => x.FormattedMessage.StartsWith("Message received for a listener that is not in a running state. The message will not be delivered to the function, " +
                                                       "and instead will be abandoned. (Listener started = True, Listener disposed = True") && x.Level == LogLevel.Warning));
        }

        [Test]
        public void ProcessMessageAsync_LogsWarning_Stopped_Session()
        {
            _listener.Started = false;
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
                messageId: Guid.NewGuid().ToString(),
                sessionId: Guid.NewGuid().ToString(),
                sequenceNumber: 1,
                deliveryCount: 55,
                enqueuedTime: DateTimeOffset.Now,
                lockedUntil: DateTimeOffset.Now);
            var receiver = new Mock<ServiceBusSessionReceiver>().Object;
            var args = new ProcessSessionMessageEventArgs(message, receiver, CancellationToken.None);

            Assert.That(
                async () => await _listener.ProcessSessionMessageAsync(args),
                Throws.InstanceOf<InvalidOperationException>());

            Assert.NotNull(_loggerProvider.GetAllLogMessages()
                .SingleOrDefault(
                    x => x.FormattedMessage.StartsWith("Message received for a listener that is not in a running state. The message will not be delivered to the function, " +
                                                       "and instead will be abandoned. (Listener started = False, Listener disposed = False") && x.Level == LogLevel.Warning));
        }

        [Test]
        public void ProcessMessageAsync_LogsWarning_Disposed_Session()
        {
            _listener.Disposed = true;
            var message = ServiceBusModelFactory.ServiceBusReceivedMessage(
                messageId: Guid.NewGuid().ToString(),
                sessionId: Guid.NewGuid().ToString(),
                sequenceNumber: 1,
                deliveryCount: 55,
                enqueuedTime: DateTimeOffset.Now,
                lockedUntil: DateTimeOffset.Now);
            var receiver = new Mock<ServiceBusSessionReceiver>().Object;
            var args = new ProcessSessionMessageEventArgs(message, receiver, CancellationToken.None);

            Assert.That(
                async () => await _listener.ProcessSessionMessageAsync(args),
                Throws.InstanceOf<InvalidOperationException>());

            Assert.NotNull(_loggerProvider.GetAllLogMessages()
                .SingleOrDefault(
                    x => x.FormattedMessage.StartsWith("Message received for a listener that is not in a running state. The message will not be delivered to the function, " +
                                                       "and instead will be abandoned. (Listener started = True, Listener disposed = True") && x.Level == LogLevel.Warning));
        }

        private ServiceBusListener CreateSessionListener(
            ServiceBusSessionProcessor processor,
            bool isDrainModeEnabled)
        {
            var drainModeManager = new Mock<IDrainModeManager>();
            drainModeManager
                .Setup(p => p.IsDrainModeEnabled)
                .Returns(isDrainModeEnabled);
            _mockMessagingProvider
                .Setup(p => p.CreateSessionMessageProcessor(
                    It.IsAny<ServiceBusClient>(),
                    _entityPath,
                    It.IsAny<ServiceBusSessionProcessorOptions>()))
                .Returns(new SessionMessageProcessor(processor));

            var listener = new ServiceBusListener(
                _functionId,
                ServiceBusEntityType.Queue,
                _entityPath,
                true,
                true,
                1,
                _mockExecutor.Object,
                new ServiceBusOptions { ProcessErrorAsync = ExceptionReceivedHandler },
                _connection,
                _mockMessagingProvider.Object,
                _loggerFactory,
                true,
                _mockClientFactory.Object,
                _concurrencyManager,
                drainModeManager.Object);
            listener.Started = true;
            return listener;
        }

        private sealed class RestartableSessionProcessor : ServiceBusSessionProcessor
        {
            public int StartCount { get; private set; }
            public int StopCount { get; private set; }
            public int CloseCount { get; private set; }

            public override Task StartProcessingAsync(CancellationToken cancellationToken = default)
            {
                StartCount++;
                return Task.CompletedTask;
            }

            public override Task StopProcessingAsync(CancellationToken cancellationToken = default)
            {
                StopCount++;
                return Task.CompletedTask;
            }

            public override Task CloseAsync(CancellationToken cancellationToken = default)
            {
                CloseCount++;
                return Task.CompletedTask;
            }
        }

        private Task ExceptionReceivedHandler(ProcessErrorEventArgs eventArgs)
        {
            return Task.CompletedTask;
        }

        private void SetFunctionCurrentConcurrency(ConcurrencyManager concurrencyManager, string functionId, int concurrency)
        {
            var concurrencyStatus = concurrencyManager.GetStatus(functionId);
            var propertyInfo = typeof(ConcurrencyStatus).GetProperty("CurrentConcurrency", BindingFlags.Instance | BindingFlags.Public);
            propertyInfo.SetValue(concurrencyStatus, concurrency);
        }
    }
}
