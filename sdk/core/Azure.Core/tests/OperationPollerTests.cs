// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Pipeline;
using Azure.Core.Shared;
using Azure.Core.TestFramework;
using Moq;
using NUnit.Framework;

namespace Azure.Core.Tests.DelayStrategies
{
    internal class OperationPollerTests
    {
        [Test]
        public void ShouldDefaultToConstantFallback()
        {
            OperationPoller poller = new OperationPoller();
            var delayStrategy = poller.GetType().GetField("_delayStrategy", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(poller);

            Assert.IsNotNull(delayStrategy);
            Assert.AreEqual(typeof(FixedDelayWithNoJitterStrategy), delayStrategy.GetType());
        }

        [Test]
        public void CanOverrideFallbackStrategy()
        {
            SequentialDelayStrategy sequentialDelay = new SequentialDelayStrategy();
            OperationPoller poller = new OperationPoller(sequentialDelay);
            var delayStrategy = poller.GetType().GetField("_delayStrategy", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(poller);

            Assert.IsNotNull(delayStrategy);
            Assert.AreEqual(typeof(SequentialDelayStrategy), delayStrategy.GetType());
        }

        [Test]
        public void WaitForCompletionResponseAsyncCancelled()
        {
            var cts = new CancellationTokenSource();
            var poller = new OperationPoller(new TestDelayStrategy(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(1), cts));
            var operation = new OperationInternal(new EndlessOperation(), new ClientDiagnostics(ClientOptions.Default), new MockResponse(200));
            Assert.CatchAsync<OperationCanceledException>(async () => await poller.WaitForCompletionResponseAsync(operation, null, cts.Token));
        }

        [Test]
        public void WaitForCompletionResponseCancelled()
        {
            var cts = new CancellationTokenSource();
            var poller = new OperationPoller(new TestDelayStrategy(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(1), cts));
            var operation = new OperationInternal(new EndlessOperation(), new ClientDiagnostics(ClientOptions.Default), new MockResponse(200));
            Assert.Catch<OperationCanceledException>(() => poller.WaitForCompletionResponse(operation, null, cts.Token));
        }

        [Test]
        public async Task CompletionBeforeCustomDelayDoesNotOrphanUnobservedResponse([Values(false, true)] bool isAsync)
        {
            using var pendingResponse = new DisposalSensitiveResponse();
            using var completedResponse = new MockResponse(200);
            using var checkEntered = new ManualResetEventSlim();
            using var resumeCheck = new ManualResetEventSlim();
            int calls = 0;
            var implementation = new Mock<IOperation>();
            implementation.Setup(value => value.UpdateStateAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .Returns(() => new ValueTask<OperationState>(Interlocked.Increment(ref calls) == 1
                    ? OperationState.Pending(pendingResponse)
                    : OperationState.Success(completedResponse)));
            var operation = new CompletionCheckOperation(implementation.Object, checkEntered, resumeCheck);
            var strategy = new RetainingDelayStrategy();
            var poller = new OperationPoller(strategy);

            var wait = Task.Run(async () => isAsync
                ? await poller.WaitForCompletionResponseAsync(operation, null, default)
                : poller.WaitForCompletionResponse(operation, null, default));
            try
            {
                Assert.IsTrue(checkEntered.Wait(TimeSpan.FromSeconds(10)));
                var response = isAsync ? await operation.UpdateStatusAsync(default) : operation.UpdateStatus(default);
                Assert.AreSame(completedResponse, response);
                Assert.IsFalse(pendingResponse.IsDisposed);
            }
            finally
            {
                resumeCheck.Set();
            }

            Assert.AreSame(completedResponse, await wait);
            Assert.IsEmpty(strategy.Responses);
            Assert.AreEqual(1, pendingResponse.DisposeCount);
            Assert.IsFalse(completedResponse.IsDisposed);
        }

        [Test]
        public async Task ConcurrentStatusUpdateDoesNotDisposeResponseUsedByDelay(
            [Values(false, true)] bool isAsync,
            [Values(false, true)] bool builtInStrategy)
        {
            using var pendingResponse = new DisposalSensitiveResponse();
            using var completedResponse = new MockResponse(200);
            using var delayEntered = new ManualResetEventSlim();
            using var resumeDelay = new ManualResetEventSlim();
            int calls = 0;
            var implementation = new Mock<IOperation>();
            implementation.Setup(value => value.UpdateStateAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .Returns(() => new ValueTask<OperationState>(Interlocked.Increment(ref calls) == 1
                    ? OperationState.Pending(pendingResponse)
                    : OperationState.Success(completedResponse)));
            var operation = new OperationInternal(implementation.Object, new ClientDiagnostics(ClientOptions.Default), new MockResponse(200));
            if (builtInStrategy)
            {
                pendingResponse.BeforeHeaderRead = () =>
                {
                    delayEntered.Set();
                    if (!resumeDelay.Wait(TimeSpan.FromSeconds(10)))
                    {
                        throw new TimeoutException("Concurrent status update did not finish.");
                    }
                };
            }
            var poller = new OperationPoller(builtInStrategy
                ? DelayStrategy.CreateFixedDelayStrategy(TimeSpan.Zero)
                : new BlockingDelayStrategy(delayEntered, resumeDelay));

            var wait = Task.Run(async () => isAsync
                ? await poller.WaitForCompletionResponseAsync(operation, null, default)
                : poller.WaitForCompletionResponse(operation, null, default));
            try
            {
                Assert.IsTrue(delayEntered.Wait(TimeSpan.FromSeconds(10)));
                var response = isAsync ? await operation.UpdateStatusAsync(default) : operation.UpdateStatus(default);
                Assert.AreSame(completedResponse, response);
                Assert.IsFalse(pendingResponse.IsDisposed);
            }
            finally
            {
                resumeDelay.Set();
            }

            Assert.AreSame(completedResponse, await wait);
            Assert.AreEqual(builtInStrategy ? 1 : 0, pendingResponse.DisposeCount);
            Assert.IsFalse(completedResponse.IsDisposed);
        }

        [Test]
        public async Task CustomStrategyCanRetainResponsesAcrossCallbacks([Values(false, true)] bool isAsync)
        {
            using var firstResponse = new DisposalSensitiveResponse();
            using var secondResponse = new DisposalSensitiveResponse();
            using var completedResponse = new MockResponse(200);
            var states = new Queue<OperationState>(new[]
            {
                OperationState.Pending(firstResponse),
                OperationState.Pending(secondResponse),
                OperationState.Success(completedResponse)
            });
            var implementation = new Mock<IOperation>();
            implementation.Setup(value => value.UpdateStateAsync(It.IsAny<bool>(), It.IsAny<CancellationToken>()))
                .Returns(() => new ValueTask<OperationState>(states.Dequeue()));
            var operation = new OperationInternal(implementation.Object, new ClientDiagnostics(ClientOptions.Default), new MockResponse(200));
            var strategy = new RetainingDelayStrategy();
            var poller = new OperationPoller(strategy);

            var response = isAsync
                ? await poller.WaitForCompletionResponseAsync(operation, null, default)
                : poller.WaitForCompletionResponse(operation, null, default);

            Assert.AreSame(completedResponse, response);
            Assert.AreEqual(2, strategy.Responses.Count);
            Assert.AreSame(firstResponse, strategy.Responses[0]);
            Assert.AreSame(secondResponse, strategy.Responses[1]);
            foreach (var retained in strategy.Responses)
            {
                Assert.DoesNotThrow(() => retained.Headers.TryGetValue("Retry-After", out _));
                Assert.AreEqual(0, retained.DisposeCount);
            }
            Assert.IsFalse(completedResponse.IsDisposed);
        }

        [Test]
        public async Task ExternalOperationResponsesRemainCallerOwned([Values(false, true)] bool isAsync)
        {
            using var pendingResponse = new DisposalSensitiveResponse();
            using var finalResponse = new MockResponse(200);
            int calls = 0;
            var operation = new Mock<Operation>();
            operation.SetupGet(value => value.HasCompleted).Returns(() => calls == 3);
            operation.Setup(value => value.GetRawResponse()).Returns(finalResponse);
            Response Update() => ++calls < 3 ? pendingResponse : finalResponse;
            operation.Setup(value => value.UpdateStatus(It.IsAny<CancellationToken>())).Returns(Update);
            operation.Setup(value => value.UpdateStatusAsync(It.IsAny<CancellationToken>())).Returns(() => new ValueTask<Response>(Update()));
            var poller = new OperationPoller();

            var response = isAsync
                ? await poller.WaitForCompletionResponseAsync(operation.Object, TimeSpan.Zero, default)
                : poller.WaitForCompletionResponse(operation.Object, TimeSpan.Zero, default);

            Assert.AreSame(finalResponse, response);
            Assert.IsFalse(pendingResponse.IsDisposed);
            Assert.IsFalse(finalResponse.IsDisposed);
        }

        private sealed class CompletionCheckOperation : OperationInternal
        {
            private readonly ManualResetEventSlim _entered;
            private readonly ManualResetEventSlim _resume;

            public CompletionCheckOperation(IOperation implementation, ManualResetEventSlim entered, ManualResetEventSlim resume)
                : base(implementation, new ClientDiagnostics(ClientOptions.Default), new MockResponse(200))
            {
                _entered = entered;
                _resume = resume;
            }

            public override bool HasCompleted
            {
                get
                {
                    _entered.Set();
                    if (!_resume.Wait(TimeSpan.FromSeconds(10)))
                    {
                        throw new TimeoutException("Concurrent completion did not finish.");
                    }
                    return base.HasCompleted;
                }
            }
        }

        private sealed class RetainingDelayStrategy : DelayStrategy
        {
            public List<DisposalSensitiveResponse> Responses { get; } = new();

            protected override TimeSpan GetNextDelayCore(Response response, int retryNumber)
            {
                foreach (var previous in Responses)
                {
                    _ = previous.Headers.TryGetValue("Retry-After", out _);
                }
                Responses.Add((DisposalSensitiveResponse)response);
                return TimeSpan.Zero;
            }
        }

        private sealed class BlockingDelayStrategy : DelayStrategy
        {
            private readonly ManualResetEventSlim _entered;
            private readonly ManualResetEventSlim _resume;

            public BlockingDelayStrategy(ManualResetEventSlim entered, ManualResetEventSlim resume)
            {
                _entered = entered;
                _resume = resume;
            }

            protected override TimeSpan GetNextDelayCore(Response response, int retryNumber)
            {
                _entered.Set();
                if (!_resume.Wait(TimeSpan.FromSeconds(10)))
                {
                    throw new TimeoutException("Concurrent status update did not finish.");
                }
                _ = response.Headers.TryGetValue("Retry-After", out _);
                return TimeSpan.Zero;
            }
        }

        private sealed class DisposalSensitiveResponse : MockResponse
        {
            public int DisposeCount { get; private set; }
            public Action BeforeHeaderRead { get; set; }

            public DisposalSensitiveResponse() : base(200) { }

            protected override bool TryGetHeader(string name, out string value)
            {
                var beforeRead = BeforeHeaderRead;
                BeforeHeaderRead = null;
                beforeRead?.Invoke();
                if (IsDisposed)
                {
                    throw new ObjectDisposedException(nameof(DisposalSensitiveResponse));
                }
                return base.TryGetHeader(name, out value);
            }

            public override void Dispose()
            {
                DisposeCount++;
                base.Dispose();
            }
        }

        private class EndlessOperation : IOperation
        {
            public ValueTask<OperationState> UpdateStateAsync(bool async, CancellationToken cancellationToken) => new(OperationState.Pending(new MockResponse(200)));

            public RehydrationToken GetRehydrationToken() =>
                throw new NotImplementedException();
        }

        private class TestDelayStrategy : DelayStrategy
        {
            private readonly TimeSpan _delay;
            private readonly TimeSpan _cancelAfter;
            private readonly CancellationTokenSource _cts;

            public TestDelayStrategy(TimeSpan delay, TimeSpan cancelAfter, CancellationTokenSource cts)
            {
                _delay = delay;
                _cancelAfter = cancelAfter;
                _cts = cts;
            }

            protected override TimeSpan GetNextDelayCore(Response response, int retryNumber)
            {
                _cts.CancelAfter(_cancelAfter);
                return _delay;
            }
        }
    }
}
