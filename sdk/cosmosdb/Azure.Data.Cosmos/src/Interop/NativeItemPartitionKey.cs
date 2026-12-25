// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Azure.Data.Cosmos.Interop;

internal sealed unsafe partial class NativeArena
{
    // Both singleton and feed requests borrow the same inline array until submit returns.
    internal void SetPartitionKey(ref NativeMethods.OperationRequest request, CosmosPartitionKey value)
    {
        request.PartitionKey = IntPtr.Zero;
        request.PartitionKeyComponents = IntPtr.Zero;
        request.PartitionKeyLength = 0;
        if (value == null || value.Count == 0) return;

        var dest = (NativeMethods.PartitionKeyComponent*)Alloc(checked(value.Count * sizeof(NativeMethods.PartitionKeyComponent)));
        int i = 0;
        foreach (var component in value.Components)
        {
            var native = new NativeMethods.PartitionKeyComponent { Kind = (byte)component.Kind };
            switch (component.Kind)
            {
                case CosmosPartitionKey.Kind.String:
                    native.Value.StringValue = PartitionKeyString(component.Text);
                    break;
                case CosmosPartitionKey.Kind.Number: native.Value.NumberValue = component.Number; break;
                case CosmosPartitionKey.Kind.Boolean: native.Value.BoolValue = component.Boolean ? (byte)1 : (byte)0; break;
            }
            dest[i++] = native;
        }
        request.PartitionKeyComponents = (IntPtr)dest;
        request.PartitionKeyLength = (nuint)value.Count;
    }

    private NativeMethods.StringView PartitionKeyString(string text)
    {
        // Unlike item IDs, partition-key strings may contain NUL. Encode the entire string
        // into the arena; neither the encoded length nor the driver depends on a terminator.
        int length = CosmosItemJson.Utf8.GetByteCount(text);
        nint data = (nint)Alloc(Math.Max(1, length));
        CosmosItemJson.Utf8.GetBytes(text.AsSpan(), new Span<byte>((void*)data, length));
        return new NativeMethods.StringView { Data = data, Length = (nuint)length };
    }
}