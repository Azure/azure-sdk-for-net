// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Data.Cosmos.Interop;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class TokenParityTests
{
    private static readonly TimeSpan Guard = TimeSpan.FromSeconds(10);

    [Test]
    public async Task EachNativeRequestUsesItsOwnScopeTokenAndUnixExpiry()
    {
        var first = new TaskCompletionSource<AccessToken>(TaskCreationOptions.RunContinuationsAsynchronously);
        var firstExpiry = new DateTimeOffset(2030, 1, 2, 3, 4, 5, 678, TimeSpan.FromHours(-7));
        var scopes = new ConcurrentQueue<string>();
        int firstScopeCalls = 0;
        var credential = new Credential((context, _) =>
        {
            Assert.That(Host.InGetCallback, Is.False, "Credential code ran inline on the native thread");
            Assert.That(context.Scopes, Has.Length.EqualTo(1));
            scopes.Enqueue(context.Scopes[0]);
            return context.Scopes[0] == "first/é" && Interlocked.Increment(ref firstScopeCalls) == 1
                ? new ValueTask<AccessToken>(first.Task)
                : ValueTask.FromResult(new AccessToken("renewed-β", firstExpiry.AddHours(2)));
        });
        using var host = new Host();
        host.Open(credential);

        // The native scope buffers are overwritten and freed as each get callback returns.
        Assert.That(host.Get(ulong.MaxValue, "first/é"), Is.Zero);
        Assert.That(host.Get(2, "second/scope"), Is.Zero);
        Assert.That(await host.Reply(2), Is.EqualTo(new Reply(0, "renewed-β", firstExpiry.AddHours(2).ToUnixTimeSeconds(), null)));
        first.SetResult(new AccessToken("first-token", firstExpiry));
        Assert.That(await host.Reply(ulong.MaxValue), Is.EqualTo(new Reply(0, "first-token", firstExpiry.ToUnixTimeSeconds(), null)));
        Assert.That(host.Get(3, "first/é"), Is.Zero, "Rust requested renewal for the original scope");
        Assert.That(await host.Reply(3), Is.EqualTo(new Reply(0, "renewed-β", firstExpiry.AddHours(2).ToUnixTimeSeconds(), null)));
        Assert.That(scopes, Is.EquivalentTo(new[] { "first/é", "second/scope", "first/é" }));
        Assert.That(host.Completions, Is.EqualTo(3));
    }

    [Test]
    public async Task AcquisitionFailureCompletesOnceWithoutDisclosingCredentialDetails()
    {
        using var host = new Host();
        host.Open(new Credential((_, _) => throw new InvalidOperationException("private credential details")));
        Assert.That(host.Get(1, "scope"), Is.Zero);
        Reply reply = await host.Reply(1);
        Assert.That(reply.Status, Is.Not.Zero);
        Assert.That(reply.Token, Is.Null);
        Assert.That(reply.Expiry, Is.Zero);
        Assert.That(reply.Error, Does.Contain("failed").And.Not.Contain("private"));
        Assert.That(host.Completions, Is.EqualTo(1));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task TimeoutOrFinalReleaseAnswersEvenWhenCredentialIgnoresCancellation(bool release)
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var late = new TaskCompletionSource<AccessToken>(TaskCreationOptions.RunContinuationsAsynchronously);
        Action expire = null;
        var clock = new Mock<TimeProvider>(MockBehavior.Strict);
        clock.Setup(c => c.CreateTimer(It.IsAny<TimerCallback>(), It.IsAny<object>(), TimeSpan.FromMinutes(1), Timeout.InfiniteTimeSpan))
            .Returns((TimerCallback callback, object state, TimeSpan _, TimeSpan _) =>
            {
                expire = () => callback(state);
                return Mock.Of<ITimer>();
            });
        using var host = new Host();
        host.Open(new Credential((context, token) =>
        {
            if (context.Scopes[0] == "next")
            {
                token.ThrowIfCancellationRequested();
                return ValueTask.FromResult(new AccessToken("fresh", DateTimeOffset.UtcNow.AddHours(1)));
            }
            token.Register(() => cancelled.TrySetResult());
            started.TrySetResult();
            return new ValueTask<AccessToken>(late.Task);
        }), clock: clock.Object);

        try
        {
            Assert.That(host.Get(10, "pending"), Is.Zero);
            await started.Task.WaitAsync(Guard);
            if (release)
            {
                host.Dispose(); // Rust dropped the last reference, not necessarily on a managed thread.
                Assert.That(host.Get(11, "stale"), Is.Not.Zero);
            }
            else
            {
                expire(); // Advance only this request's one-minute timer, without a wall-clock delay.
            }
            Reply reply = await host.Reply(10);
            Assert.That(reply.Status, Is.Not.Zero);
            Assert.That(reply.Error, Does.Contain(release ? "cancelled" : "timed out"));
            await cancelled.Task.WaitAsync(Guard);
        }
        finally
        {
            late.TrySetResult(new AccessToken("too late", DateTimeOffset.UtcNow.AddHours(1)));
        }

        if (!release)
        {
            Assert.That(host.Get(11, "next"), Is.Zero, "One timeout must not cancel the provider");
            Assert.That((await host.Reply(11)).Token, Is.EqualTo("fresh"));
        }
        Assert.That(host.Completions, Is.EqualTo(release ? 1 : 2));
    }

    [Test]
    public void RejectedCallbacksAndFailedAccountConstructionNeverAcquireOrComplete()
    {
        using var host = new Host();
        var credential = new Credential((_, _) => throw new AssertionException("Unexpected token acquisition"));
        Assert.That(host.Open(credential, createStatus: 1), Is.EqualTo(1));
        Assert.That(host.Get(1, "stale"), Is.Not.Zero, "The host owns the cookie when construction fails");
        host.Dispose(); // Even a duplicate release is harmless.

        Assert.That(host.Open(credential), Is.Zero);
        Assert.That(host.GetRaw(0), Is.Not.Zero);
        Assert.That(host.Get(2, null, length: 1), Is.Not.Zero);
        Assert.That(host.Get(3, "short", length: nuint.MaxValue), Is.Not.Zero);
        Assert.That(host.Completions, Is.Zero);
    }

    [Test]
    public void ConstructorsRequireExactlyOneCredentialBeforeLoadingNativeCode()
    {
        var endpoint = new Uri("https://example.invalid/");
        var credential = new Credential((_, _) => throw new AssertionException("Unexpected token acquisition"));
        Assert.Throws<ArgumentNullException>(() => new NativeCosmosClient(endpoint, null, default));
        Assert.Throws<ArgumentException>(() => new NativeCosmosClient(endpoint, "", null, default, null));
        Assert.Throws<ArgumentException>(() => new NativeCosmosClient(endpoint, "key", credential, default, null));
    }

    [Test]
    public void CallbackStructsMatchThe64BitGoHeader()
    {
        Assert.That(Marshal.SizeOf<NativeTokenAbi.Request>(), Is.EqualTo(24));
        Assert.That(Marshal.OffsetOf<NativeTokenAbi.Request>(nameof(NativeTokenAbi.Request.Scope)), Is.EqualTo((nint)8));
        Assert.That(Marshal.OffsetOf<NativeTokenAbi.Request>(nameof(NativeTokenAbi.Request.ScopeLength)), Is.EqualTo((nint)16));
        Assert.That(Marshal.SizeOf<NativeTokenAbi.Provider>(), Is.EqualTo(16));
        Assert.That(Marshal.OffsetOf<NativeTokenAbi.Provider>(nameof(NativeTokenAbi.Provider.UserDataFree)), Is.EqualTo((nint)8));
    }

    [Test]
    public async Task PrototypeItemWriteUsesTheResolvedTokenCredentialAndNeverTheKeyFactory()
    {
#pragma warning disable SCME0002 // Prototype DI settings
        var settings = new GatewayPrototypeClientSettings { Endpoint = new Uri("https://example.invalid/") };
        using var config = new ConfigurationManager();
        settings.Bind(config.GetSection("Cosmos"));
        var credential = new Credential((_, _) => throw new AssertionException("Credential acquired before native request"));
        settings.CredentialProvider = credential;
        var transport = new Mock<INativeOperationTransport>();
        transport.Setup(t => t.CreateItemAsync("db", "c", "pk", It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<GatewaySettings>()))
            .ReturnsAsync(new NativeResponse(0, 201, Array.Empty<byte>(), null));
        int opens = 0;
        using var client = new GatewayPrototypeClient(settings, (_, _, _) => throw new AssertionException("Unexpected key"),
            (endpoint, resolved, _) =>
            {
                Assert.That(resolved, Is.SameAs(credential));
                Assert.That(endpoint, Is.EqualTo(settings.Endpoint));
                opens++;
                return transport.Object;
            });
        Assert.That(client.IsNativeTransportCreated, Is.False);
        for (int i = 0; i < 2; i++)
        {
            Assert.That((await client.CreateItemAsync("db", "c", "pk", "{}"u8.ToArray())).HttpStatusCode, Is.EqualTo(201));
        }
        Assert.Throws<NotSupportedException>(() => client.CreateDatabaseAsync("db"));
        Assert.Throws<NotSupportedException>(() => client.CreateContainerAsync("db", "c", "/pk"));
        Assert.That(opens, Is.EqualTo(1));
#pragma warning restore SCME0002
    }

    private sealed class Credential(Func<TokenRequestContext, CancellationToken, ValueTask<AccessToken>> acquire) : TokenCredential
    {
        public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            throw new AssertionException("Unexpected synchronous acquisition");

        public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken) =>
            acquire(requestContext, cancellationToken);
    }

    private sealed record Reply(int Status, string Token, long Expiry, string Error);

    // Stand-in for Rust: call the actual unmanaged callback pointers and copy reply bytes while pinned.
    // No unsafe test-project setting, native library, Azure endpoint, or login is required.
    private sealed class Host : IDisposable
    {
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int GetCallback(nint cookie, nint request);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void FreeCallback(nint cookie);

        private readonly ConcurrentDictionary<ulong, TaskCompletionSource<Reply>> _replies = new();
        private nint _cookie;
        private GetCallback _get;
        private FreeCallback _free;
        private int _completions;
        [ThreadStatic] internal static bool InGetCallback;
        internal int Completions => Volatile.Read(ref _completions);

        internal int Open(TokenCredential credential, int createStatus = 0, TimeProvider clock = null)
        {
            return NativeTokenProvider.CreateAccount(default, credential, out _, out _, Create, Complete, clock);

            int Create(NativeMethods.StringView endpoint, NativeTokenAbi.Provider provider, nint cookie, out nint account, out nint error)
            {
                _get = Marshal.GetDelegateForFunctionPointer<GetCallback>(provider.GetToken);
                _free = Marshal.GetDelegateForFunctionPointer<FreeCallback>(provider.UserDataFree);
                _cookie = cookie;
                account = createStatus == 0 ? 1 : 0;
                error = 0;
                return createStatus;
            }
        }

        internal int Get(ulong id, string scope, nuint? length = null)
        {
            nint bytes = Marshal.StringToCoTaskMemUTF8(scope);
            nint request = Marshal.AllocHGlobal(Marshal.SizeOf<NativeTokenAbi.Request>());
            try
            {
                Marshal.StructureToPtr(new NativeTokenAbi.Request { RequestId = id, Scope = bytes,
                    ScopeLength = length ?? (nuint)Encoding.UTF8.GetByteCount(scope) }, request, false);
                return GetRaw(request);
            }
            finally
            {
                if (bytes != 0) Marshal.WriteByte(bytes, 0);
                Marshal.FreeCoTaskMem(bytes);
                Marshal.FreeHGlobal(request);
            }
        }

        internal int GetRaw(nint request)
        {
            InGetCallback = true;
            try { return _get(_cookie, request); }
            finally { InGetCallback = false; }
        }

        internal Task<Reply> Reply(ulong id) => Slot(id).Task.WaitAsync(Guard);

        private TaskCompletionSource<Reply> Slot(ulong id) =>
            _replies.GetOrAdd(id, static _ => new(TaskCreationOptions.RunContinuationsAsynchronously));

        private int Complete(ulong id, int status, nint token, nuint length, long expiry, nint error, nuint errorLength)
        {
            Interlocked.Increment(ref _completions);
            Slot(id).TrySetResult(new Reply(status, Text(token, length), expiry, Text(error, errorLength)));
            return 1; // Even if Rust reports an unknown/late ID, the host must not reply twice.
        }

        private static string Text(nint pointer, nuint length) =>
            pointer == 0 && length == 0 ? null : Marshal.PtrToStringUTF8(pointer, checked((int)length));

        public void Dispose() => _free?.Invoke(_cookie);
    }
}