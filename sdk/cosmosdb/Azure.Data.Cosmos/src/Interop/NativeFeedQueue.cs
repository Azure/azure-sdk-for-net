// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop;

internal delegate nint FeedSubmit(nint queue, nint cookie, out int preError);

/// <summary>One shared drainer per completion format, not a blocking thread per cursor or per page.</summary>
internal sealed unsafe class NativeFeedQueue : IDisposable
{
    private readonly nint _handle;
    private readonly bool _cursorFormat;
    private readonly Thread _thread;
    private readonly object _lock = new();
    private readonly Dictionary<nint, IWaiter> _pending = new();
    private nint _sequence;
    private Exception _failure;
    private bool _closing;

    internal NativeFeedQueue(nint runtime, bool cursorFormat)
    {
        _cursorFormat = cursorFormat;
        _handle = cursorFormat ? NativeFeedAbi.CreateQueue(runtime, 0) : NativeMethods.CompletionQueueCreate(runtime, 0);
        if (_handle == 0) throw new InvalidOperationException("Could not create native feed completion queue.");
        try
        {
            _thread = new Thread(Pump) { IsBackground = true, Name = cursorFormat ? "cosmos-cursor" : "cosmos-feed-setup" };
            _thread.Start();
        }
        catch
        {
            NativeMethods.CompletionQueueFree(_handle);
            throw;
        }
    }

    internal Task<T> Submit<T>(FeedSubmit submit, Func<nint, T> copy)
    {
        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_closing, this);
            if (_failure != null) throw new InvalidOperationException("Feed queue failed.", _failure);
            var waiter = new Waiter<T>(copy);
            nint cookie = checked(++_sequence);
            _pending.Add(cookie, waiter);
            try
            {
                nint handle = submit(_handle, cookie, out int status);
                if (handle == 0)
                {
                    NativeFeedDecoder.ThrowStatus(status, "submitting feed operation");
                    throw new InvalidOperationException("Native submit returned neither an operation nor an error.");
                }
                // This drops only our Arc; admitted work and delivery are independent of this handle.
                NativeMethods.OperationHandleFree(handle);
            }
            catch
            {
                _pending.Remove(cookie);
                throw;
            }
            return waiter.Source.Task;
        }
    }

    private void Pump()
    {
        try
        {
            while (true)
            {
                lock (_lock)
                    if (_closing && _pending.Count == 0) return;
                if (_cursorFormat)
                {
                    int status = NativeFeedAbi.Wait(_handle, out nint record, 1, 200, out nuint count);
                    NativeFeedDecoder.ThrowStatus(status, "waiting for cursor completions");
                    if (count == 0) continue;
                    if (record == 0) throw new InvalidOperationException("Missing cursor completion.");
                    try
                    {
                        NativeFeedDecoder.CheckLayout(record);
                        Dispatch(((NativeFeedAbi.CursorCompletion*)record)->Common.UserData, record);
                    }
                    finally { NativeFeedAbi.FreeCompletion(record); }
                }
                else
                {
                    NativeMethods.Completion record = default;
                    if (NativeMethods.CompletionQueueWait(_handle, ref record, 1, 200) == 0) continue;
                    try { Dispatch(record.UserData, (nint)(&record)); }
                    finally { NativeMethods.CompletionQueueFreeCompletions(ref record, 1); }
                }
            }
        }
        catch (Exception ex)
        {
            lock (_lock)
            {
                _failure = ex;
                foreach (IWaiter waiter in _pending.Values) waiter.Fail(ex);
                _pending.Clear();
            }
        }
    }

    private void Dispatch(nint cookie, nint record)
    {
        IWaiter waiter;
        lock (_lock)
            if (!_pending.Remove(cookie, out waiter)) throw new InvalidOperationException("Unmatched feed completion cookie.");
        waiter.Deliver(record);
    }

    public void Dispose()
    {
        lock (_lock)
        {
            if (_closing) return;
            _closing = true;
            NativeMethods.CompletionQueueShutdown(_handle);
        }
        _thread.Join();
        NativeMethods.CompletionQueueFree(_handle);
    }

    private interface IWaiter
    {
        void Deliver(nint record);
        void Fail(Exception error);
    }

    private sealed class Waiter<T>(Func<nint, T> copy) : IWaiter
    {
        internal TaskCompletionSource<T> Source { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public void Deliver(nint record)
        {
            try { Source.SetResult(copy(record)); }
            // SetCanceled would replace a delivered native cancellation and discard its response metadata.
            catch (Exception ex) { Fail(ex); }
        }
        public void Fail(Exception error) => Source.SetException(error);
    }
}