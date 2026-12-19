// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Azure.Data.Cosmos.Interop;

// azurecosmosdriver 0.4.0. Both structs are passed without marshalling; Provider is passed by value.
internal static partial class NativeTokenAbi
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct Request
    {
        internal ulong RequestId;
        internal nint Scope;
        internal nuint ScopeLength;
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct Provider
    {
        internal nint GetToken;
        internal nint UserDataFree;
    }

    internal delegate int CreateAccount(NativeMethods.StringView endpoint, Provider provider, nint userData,
        out nint account, out nint error);

    internal delegate int Complete(ulong requestId, int status, nint token, nuint tokenLength,
        long expiresOnUnixSeconds, nint errorMessage, nuint errorMessageLength);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_account_ref_with_credential")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int AccountRefWithCredential(NativeMethods.StringView endpoint, Provider provider,
        nint userData, out nint account, out nint error);

    [LibraryImport(NativeMethods.LibraryName, EntryPoint = "cosmos_token_request_complete")]
    [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
    internal static partial int TokenRequestComplete(ulong requestId, int status, nint token, nuint tokenLength,
        long expiresOnUnixSeconds, nint errorMessage, nuint errorMessageLength);
}