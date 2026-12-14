// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Data.Cosmos.Interop
{
    /// <summary>
    /// One in-flight operation. A <see cref="GCHandle"/> to this object is the <c>user_data</c>
    /// cookie that comes back on the completion (same model as the native driver POC).
    /// </summary>
    internal sealed class NativeAsyncOperation
    {
        private static long s_nextId;

        public NativeAsyncOperation()
        {
            Id = Interlocked.Increment(ref s_nextId);
            Completion = new TaskCompletionSource<NativeResponse>(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        public long Id { get; }

        public TaskCompletionSource<NativeResponse> Completion { get; }

        public IntPtr AllocateUserData() => GCHandle.ToIntPtr(GCHandle.Alloc(this, GCHandleType.Normal));

        public static NativeAsyncOperation FromUserData(IntPtr userData, out GCHandle handle)
        {
            handle = GCHandle.FromIntPtr(userData);
            return (NativeAsyncOperation)handle.Target;
        }
    }
}
