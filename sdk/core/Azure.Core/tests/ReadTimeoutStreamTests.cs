// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.Pipeline;
using NUnit.Framework;

namespace Azure.Core.Tests
{
    public class ReadTimeoutStreamTests
    {
        private readonly byte[] _buffer = new byte[1];
        private readonly TimeSpan _defaultTimeout = TimeSpan.FromSeconds(0.1);

        [Test]
        public void StreamIsDisposedForTimeoutInSyncRead()
        {
            var testStream = new TestStream();
            var timeoutStream = new ReadTimeoutStream(testStream, _defaultTimeout);

#pragma warning disable CA2022 // The return value of ReadAsync is not needed for this test
            Assert.Throws<TaskCanceledException>(() => timeoutStream.Read(_buffer, 0, 1));
#pragma warning restore CA2022
        }

        [Test]
        public void StreamIsDisposedForTimeoutInAsyncReadWhenTokenIsIgnored()
        {
            var testStream = new TestStream(true);
            var timeoutStream = new ReadTimeoutStream(testStream, _defaultTimeout);

            Assert.ThrowsAsync<TaskCanceledException>(() => timeoutStream.ReadAsync(_buffer, 0, 1));
        }

        [Test]
        public void ReadIsCancelledOnTimeout()
        {
            var testStream = new TestStream(true);
            var timeoutStream = new ReadTimeoutStream(testStream, _defaultTimeout);

            Assert.ThrowsAsync<TaskCanceledException>(() => timeoutStream.ReadAsync(_buffer, 0, 1));
        }

        [Test]
        public void ReadIsCancelledOnTimeoutWithAdditionalToken()
        {
            var testStream = new TestStream(true);
            var timeoutStream = new ReadTimeoutStream(testStream, _defaultTimeout);
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(1000000);

            var cancellationToken = cancellationTokenSource.Token;

            Assert.ThrowsAsync<TaskCanceledException>(() => timeoutStream.ReadAsync(_buffer, 0, 1, cancellationToken));
        }

        [Test]
        public void DisposeDisposesInnerStream()
        {
            var testStream = new TestStream(true);
            var timeoutStream = new ReadTimeoutStream(testStream, _defaultTimeout);
            timeoutStream.Dispose();

            Assert.True(testStream.IsDisposed);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task TimeoutBetweenReadsIsNotEof(bool isAsync)
        {
            using var inner = new EofOnDisposeStream(returnDataFirst: true);
            using var stream = new ReadTimeoutStream(inner, Timeout.InfiniteTimeSpan);
            Assert.AreEqual(1, await ReadAsync(stream, isAsync));

            await FireTimeoutBetweenReadsAsync(stream, inner);

            Assert.ThrowsAsync<TaskCanceledException>(async () => { _ = await ReadAsync(stream, isAsync); });
        }

        [TestCase(false, 0)]
        [TestCase(true, 0)]
        [TestCase(false, 1)]
        [TestCase(true, 1)]
        public void ReadResultIsRejectedWhenTimeoutFires(bool isAsync, int resultAfterDispose)
        {
            using var inner = new EofOnDisposeStream(resultAfterDispose: resultAfterDispose);
            using var stream = new ReadTimeoutStream(inner, _defaultTimeout);

            Assert.ThrowsAsync<TaskCanceledException>(async () => { _ = await ReadAsync(stream, isAsync); });
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task NormalEofIsNotATimeout(bool isAsync)
        {
            using var stream = new ReadTimeoutStream(new MemoryStream(new byte[] { 42 }), TimeSpan.FromSeconds(5));

            Assert.AreEqual(1, await ReadAsync(stream, isAsync));
            Assert.AreEqual(0, await ReadAsync(stream, isAsync));
        }

        [Test]
        public async Task CallerCancellationIsNotATimeout()
        {
            using var stream = new ReadTimeoutStream(new MemoryStream(new byte[] { 42 }), Timeout.InfiniteTimeSpan);
            using var caller = new CancellationTokenSource();
            caller.Cancel();

            var exception = Assert.ThrowsAsync<TaskCanceledException>(async () => { _ = await ReadAsync(stream, true, caller.Token); });
#if NETCOREAPP
            Assert.AreEqual(caller.Token, exception.CancellationToken);
#endif
            StringAssert.DoesNotContain("configured timeout", exception.Message);
            Assert.AreEqual(1, await ReadAsync(stream, true));
        }

        [Test]
        public async Task RetriableStreamResumesFromLastSuccessfulRead()
        {
            using var inner = new EofOnDisposeStream(returnDataFirst: true);
            var timeoutStream = new ReadTimeoutStream(inner, Timeout.InfiniteTimeSpan);
            using var stream = RetriableStream.Create(timeoutStream, null, offset =>
            {
                Assert.AreEqual(1, offset);
                return new ValueTask<Stream>(new MemoryStream(new byte[] { 2, 3 }));
            }, new ResponseClassifier(), maxRetries: 1);
            using var destination = new MemoryStream();

            Assert.AreEqual(1, await ReadAsync(stream, true));
            destination.WriteByte(_buffer[0]);
            await FireTimeoutBetweenReadsAsync(timeoutStream, inner);
            await stream.CopyToAsync(destination);

            CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, destination.ToArray());
        }

        private Task<int> ReadAsync(Stream stream, bool isAsync, CancellationToken cancellationToken = default)
            => isAsync ? stream.ReadAsync(_buffer, 0, _buffer.Length, cancellationToken) : Task.FromResult(stream.Read(_buffer, 0, _buffer.Length));

        private static async Task FireTimeoutBetweenReadsAsync(ReadTimeoutStream stream, EofOnDisposeStream inner)
        {
            // Schedule the timeout after the read to model a callback that StopTimeout could not recall.
            var source = (CancellationTokenSource)typeof(ReadTimeoutStream)
                .GetField("_cancellationTokenSource", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(stream);
            source.CancelAfter(0);
            await inner.WaitForDisposeAsync();
        }

        internal sealed class EofOnDisposeStream : ReadOnlyStream
        {
            private readonly TaskCompletionSource<bool> _disposed = new(TaskCreationOptions.RunContinuationsAsynchronously);
            private readonly int _resultAfterDispose;
            private bool _returnDataFirst;

            public EofOnDisposeStream(bool returnDataFirst = false, int resultAfterDispose = 0)
            {
                _returnDataFirst = returnDataFirst;
                _resultAfterDispose = resultAfterDispose;
            }

            public override bool CanRead => true;
            public override bool CanSeek => false;
            public override long Length => throw new NotSupportedException();
            public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
            public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

            public override int Read(byte[] buffer, int offset, int count) =>
                ReadAsync(buffer, offset, count, default).GetAwaiter().GetResult();

            public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            {
                if (_returnDataFirst && !_disposed.Task.IsCompleted)
                {
                    _returnDataFirst = false;
                    buffer[offset] = 1;
                    return 1;
                }

                await WaitForDisposeAsync().ConfigureAwait(false);
                return _resultAfterDispose;
            }

            internal async Task WaitForDisposeAsync()
            {
                if (await Task.WhenAny(_disposed.Task, Task.Delay(TimeSpan.FromSeconds(5))).ConfigureAwait(false) != _disposed.Task)
                {
                    throw new TimeoutException("The response stream was not disposed.");
                }
            }

            protected override void Dispose(bool disposing)
            {
                _disposed.TrySetResult(true);
                base.Dispose(disposing);
            }
        }

        private class TestStream : ReadOnlyStream
        {
            private readonly bool _ignoreToken;
            private TaskCompletionSource<object> _disposeTCS;

            public TestStream(bool ignoreToken = false)
            {
                _ignoreToken = ignoreToken;
                _disposeTCS = new TaskCompletionSource<object>(TaskCreationOptions.RunContinuationsAsynchronously);
            }

            public bool IsDisposed { get; set; }

            protected override void Dispose(bool disposing)
            {
                IsDisposed = true;
                _disposeTCS.SetException(new ObjectDisposedException(nameof(TestStream)));
                base.Dispose(disposing);
            }

            public override int Read(byte[] buffer, int offset, int count)
            {
                _disposeTCS.Task.GetAwaiter().GetResult();
                return 0;
            }

            public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
            {
                await _disposeTCS.Task.AwaitWithCancellation(_ignoreToken ? default : cancellationToken);
                return 0;
            }

            public override long Seek(long offset, SeekOrigin origin)
            {
                throw new System.NotImplementedException();
            }

            public override bool CanRead { get; }
            public override bool CanSeek { get; }
            public override long Length { get; }
            public override long Position { get; set; }
        }
    }
}
