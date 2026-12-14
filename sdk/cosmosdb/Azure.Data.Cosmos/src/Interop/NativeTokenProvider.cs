// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.Data.Cosmos.Interop;

internal sealed class NativeTokenProvider
{
    // Opaque cookies, not GCHandle addresses: a late get/free must never target a recycled handle.
    private static readonly ConcurrentDictionary<nint, NativeTokenProvider> s_providers = new();
    private static long s_nextId;
    private readonly TokenCredential _credential;
    private readonly NativeTokenAbi.Complete _complete;
    private readonly TimeProvider _clock;
    private readonly CancellationTokenSource _shutdown = new();
    private readonly CancellationToken _stopping;

    private NativeTokenProvider(TokenCredential credential, NativeTokenAbi.Complete complete, TimeProvider clock)
    {
        _credential = credential;
        _complete = complete;
        _clock = clock;
        _stopping = _shutdown.Token;
    }

    internal static unsafe int CreateAccount(NativeMethods.StringView endpoint, TokenCredential credential,
        out nint account, out nint error, NativeTokenAbi.CreateAccount create = null,
        NativeTokenAbi.Complete complete = null, TimeProvider clock = null)
    {
        ArgumentNullException.ThrowIfNull(credential);
        create ??= NativeTokenAbi.AccountRefWithCredential;
        var callbacks = new NativeTokenAbi.Provider
        {
            GetToken = (nint)(delegate* unmanaged[Cdecl]<nint, NativeTokenAbi.Request*, int>)&GetToken,
            UserDataFree = (nint)(delegate* unmanaged[Cdecl]<nint, void>)&Free,
        };
        nint cookie = checked((nint)Interlocked.Increment(ref s_nextId));
        var state = new NativeTokenProvider(credential, complete ?? NativeTokenAbi.TokenRequestComplete,
            clock ?? TimeProvider.System);
        if (!s_providers.TryAdd(cookie, state))
        {
            state._shutdown.Dispose();
            throw new InvalidOperationException("Token provider cookie already in use.");
        }

        bool transferred = false;
        try
        {
            int status = create(endpoint, callbacks, cookie, out account, out error);
            transferred = status == NativeMethods.StatusSuccess;
            return status;
        }
        finally
        {
            // Only a successful call transfers the cookie to Rust's final credential reference.
            if (!transferred)
            {
                Release(cookie);
            }
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static unsafe int GetToken(nint cookie, NativeTokenAbi.Request* request)
    {
        try
        {
            if (request == null || (request->Scope == 0 && request->ScopeLength != 0) ||
                !s_providers.TryGetValue(cookie, out NativeTokenProvider state))
            {
                return 1;
            }

            // Neither request nor scope remains readable after this callback returns.
            string scope = request->ScopeLength == 0 ? string.Empty :
                Marshal.PtrToStringUTF8(request->Scope, checked((int)request->ScopeLength));
            _ = state.RespondAsync(request->RequestId, scope);
            return 0;
        }
        catch (Exception)
        {
            // Rejection is synchronous: no completion is owed and no exception may cross the ABI.
            return 1;
        }
    }

    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
    private static void Free(nint cookie) => Release(cookie);

    private static void Release(nint cookie)
    {
        if (s_providers.TryRemove(cookie, out NativeTokenProvider state))
        {
            // Don't execute cancellation callbacks (or wait for user code) on a native thread.
            _ = CancelAndDisposeAsync(state._shutdown, Task.CompletedTask);
        }
    }

    private static async Task CancelAndDisposeAsync(CancellationTokenSource source, Task pending)
    {
        // A credential can throw during cancellation or finish after our reply. Observe both;
        // leave its token usable until it actually returns, without keeping any native pointer.
        await Task.WhenAll(source.CancelAsync(), pending).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        source.Dispose();
    }

    private static async Task<AccessToken> AcquireAsync(TokenCredential credential, string scope, CancellationToken token)
    {
        // Even the synchronous prefix of an arbitrary GetTokenAsync must run off the Rust thread.
        await Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
        token.ThrowIfCancellationRequested();
        return await credential.GetTokenAsync(new TokenRequestContext(new[] { scope }), token).ConfigureAwait(false);
    }

    private async Task RespondAsync(ulong id, string scope)
    {
        var cancellation = new CancellationTokenSource();
        Task<AccessToken> acquisition = AcquireAsync(_credential, scope, cancellation.Token);
        byte[] token = null;
        long expiry = 0;
        byte[] error = null;
        try
        {
            // Bound the *reply*, not just the credential. A credential may ignore cancellation.
            AccessToken result = await acquisition.WaitAsync(TimeSpan.FromMinutes(1), _clock, _stopping)
                .ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
            if (string.IsNullOrEmpty(result.Token))
            {
                throw new InvalidOperationException("The token credential returned an empty token.");
            }
            expiry = result.ExpiresOn.ToUnixTimeSeconds();
            token = Encoding.UTF8.GetBytes(result.Token);
        }
        catch (TimeoutException)
        {
            error = "Token acquisition timed out."u8.ToArray();
        }
        catch (OperationCanceledException)
        {
            error = "Token acquisition was cancelled."u8.ToArray();
        }
        catch (Exception)
        {
            // A credential's exception can contain sensitive data; don't copy it into diagnostics.
            error = "Token acquisition failed."u8.ToArray();
        }
        finally
        {
            if (acquisition.IsCompleted)
            {
                _ = acquisition.Exception;
                cancellation.Dispose();
            }
            else
            {
                _ = CancelAndDisposeAsync(cancellation, acquisition);
            }
        }

        // Only this continuation replies. A late/cancelled ID can be rejected by Rust; never retry it.
        Reply(id, token, expiry, error);
    }

    private unsafe void Reply(ulong id, byte[] token, long expiry, byte[] error)
    {
        try
        {
            fixed (byte* value = token)
            fixed (byte* message = error)
            {
                _ = _complete(id, error == null ? 0 : 1, (nint)value, (nuint)(token?.Length ?? 0),
                    error == null ? expiry : 0, (nint)message, (nuint)(error?.Length ?? 0));
            }
        }
        finally
        {
            // Rust copies both borrowed buffers during the call.
            CryptographicOperations.ZeroMemory(token);
        }
    }
}