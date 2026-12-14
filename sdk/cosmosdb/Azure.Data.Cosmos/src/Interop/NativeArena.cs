// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Azure.Data.Cosmos.Interop;

// Owns temporary, zero-initialized C buffers until synchronous submission has copied the request.
internal sealed unsafe partial class NativeArena : IDisposable
{
    private readonly List<nint> _blocks = new();

    internal nint Alloc(int bytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(bytes);
        _blocks.EnsureCapacity(checked(_blocks.Count + 1));
        nint pointer = (nint)NativeMemory.AllocZeroed((nuint)Math.Max(1, bytes));
        _blocks.Add(pointer);
        return pointer;
    }

    internal NativeMethods.StringView String(string value)
    {
        if (value == null) return default;
        int length = CosmosItemJson.Utf8.GetByteCount(value);
        nint buffer = Alloc(length);
        CosmosItemJson.Utf8.GetBytes(value.AsSpan(), new Span<byte>((void*)buffer, length));
        return new NativeMethods.StringView { Data = buffer, Length = (nuint)length };
    }

    internal nint Bytes(ReadOnlySpan<byte> bytes)
    {
        if (bytes.IsEmpty) return 0;
        nint buffer = Alloc(bytes.Length);
        bytes.CopyTo(new Span<byte>((void*)buffer, bytes.Length));
        return buffer;
    }

    public void Dispose()
    {
        foreach (nint block in _blocks) NativeMemory.Free((void*)block);
        _blocks.Clear();
    }
}