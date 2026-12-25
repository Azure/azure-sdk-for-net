// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace Azure.Data.Cosmos.Interop
{
    /// <summary>
    /// Owns one native completion queue and the background thread that drains it, settling each
    /// operation's task (same model as the native driver POC's <c>CompletionQueueLoop</c>).
    /// </summary>
    internal sealed class CompletionQueueLoop : IDisposable
    {
        private const uint WaitTimeoutMilliseconds = 200;
        private const int CompletionQueueStateDrained = 2;
        [StructLayout(LayoutKind.Sequential)]
        private struct QueueOptions
        {
            internal uint CapacityHint, MaxCapacity;
            internal byte IncludeErrorDetails;
        }

        private readonly IntPtr _queue;
        private readonly Thread _pumpThread;
        private int _disposed;

        internal CosmosDiagnosticsVerbosity Verbosity { get; }

        public unsafe CompletionQueueLoop(IntPtr runtime, CosmosDiagnosticsVerbosity verbosity = default)
        {
            Verbosity = verbosity;
            var options = new QueueOptions { CapacityHint = 64, MaxCapacity = 0, IncludeErrorDetails = 1 };
            _queue = NativeMethods.CompletionQueueCreate(runtime, (nint)(&options));
            if (_queue == IntPtr.Zero)
            {
                throw new InvalidOperationException("cosmos_completion_queue_create returned NULL.");
            }

            try
            {
                _pumpThread = new Thread(Pump) { IsBackground = true, Name = "cosmos-native-completion-pump" };
                _pumpThread.Start();
            }
            catch
            {
                NativeMethods.CompletionQueueFree(_queue);
                throw;
            }
        }

        public IntPtr Handle => _queue;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
            {
                return;
            }

            _pumpThread.Join();
            NativeMethods.CompletionQueueFree(_queue);
        }

        private void Pump()
        {
            while (Volatile.Read(ref _disposed) == 0)
            {
                if (!DrainOne(WaitTimeoutMilliseconds) && NativeMethods.CompletionQueueState(_queue) != NativeMethods.CompletionQueueStateRunning)
                {
                    return;
                }
            }

            // Rust posts a completion for every in-flight operation after shutdown; settle them all.
            NativeMethods.CompletionQueueShutdown(_queue);
            // A timeout here would orphan both a caller's Task and its user_data GCHandle.
            while (true)
            {
                if (!DrainOne(50) && NativeMethods.CompletionQueueState(_queue) == CompletionQueueStateDrained)
                {
                    return;
                }
            }
        }

        private bool DrainOne(uint timeoutMilliseconds)
        {
            NativeMethods.Completion slot = default;
            UIntPtr drained = NativeMethods.CompletionQueueWait(_queue, ref slot, (UIntPtr)1, timeoutMilliseconds);
            if (drained == UIntPtr.Zero)
            {
                return false;
            }

            try
            {
                Dispatch(ref slot);
            }
            finally
            {
                NativeMethods.CompletionQueueFreeCompletions(ref slot, drained);
            }

            return true;
        }

        private void Dispatch(ref NativeMethods.Completion slot)
        {
            if (slot.UserData == IntPtr.Zero)
            {
                return;
            }

            NativeAsyncOperation operation = NativeAsyncOperation.FromUserData(slot.UserData, out GCHandle handle);
            try
            {
                Settle(operation, ref slot, Verbosity);
            }
            catch (Exception ex)
            {
                operation.Completion.TrySetException(ex);
            }
            finally
            {
                handle.Free();
            }
        }

        private static void Settle(NativeAsyncOperation operation, ref NativeMethods.Completion slot, CosmosDiagnosticsVerbosity verbosity)
        {
            var result = NativeResponse.Copy(slot, NativeItemCompletion.TrackingId(in slot), NativeItemCompletion.HeaderName, verbosity);
            if (slot.Outcome == NativeMethods.CompletionOutcomeOk)
            {
                operation.Completion.TrySetResult(result);
            }
            else
            {
                // Preserve cancellation metadata instead of replacing it with a bare TaskCanceledException.
                // Unknown future outcomes also take the rich failure path.
                operation.Completion.TrySetException(NativeOperationException.Failure($"Operation #{operation.Id}",
                    new CosmosResponse(result), slot.Outcome == NativeMethods.CompletionOutcomeCancelled));
            }
        }
    }
}
