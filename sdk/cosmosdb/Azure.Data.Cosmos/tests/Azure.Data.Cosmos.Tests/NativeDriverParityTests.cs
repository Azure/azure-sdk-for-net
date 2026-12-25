// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;
using NUnit.Framework;
using static Azure.Data.Cosmos.Interop.NativeMethods;

namespace Azure.Data.Cosmos.Tests;

// Deliberately independent of native availability. These are sizeof/offsetof from compiling
// the Go 671be5bf azurecosmosdriver.h (0.4.0) as C17 on x64, not sizes inferred from C#.
public class NativeDriverLayoutTests
{
    [Test]
    public void ManagedRecordsMatchPinned64BitCHeader()
    {
        if (IntPtr.Size != 8) Assert.Ignore("The pinned layouts describe the 64-bit ABI.");
        CheckLayouts();
    }

    internal static void CheckLayouts()
    {
        Layout<StringView>(16, (nameof(StringView.Length), 8));
        Layout<PartitionKeyComponentValue>(16, (nameof(PartitionKeyComponentValue.StringValue), 0),
            (nameof(PartitionKeyComponentValue.NumberValue), 0), (nameof(PartitionKeyComponentValue.BoolValue), 0));
        Layout<PartitionKeyComponent>(24, (nameof(PartitionKeyComponent.Kind), 0), (nameof(PartitionKeyComponent.Value), 8));
        Layout<Error>(64, (nameof(Error.SubStatus), 8), (nameof(Error.RetryAfterMilliseconds), 16), (nameof(Error.Backtrace), 56));
        Layout<Completion>(112, (nameof(Completion.UserData), 8), (nameof(Completion.HttpStatusCode), 16),
            (nameof(Completion.IsFromWire), 18), (nameof(Completion.Headers), 48), (nameof(Completion.Backing), 104));
        CheckLayout(typeof(CompletionQueueLoop).GetNestedType("QueueOptions", BindingFlags.NonPublic), 12,
            ("CapacityHint", 0), ("MaxCapacity", 4), ("IncludeErrorDetails", 8));
        Layout<RuntimeOptions>(72, (nameof(RuntimeOptions.CorrelationId), 8), (nameof(RuntimeOptions.UserAgentSuffix), 24),
            (nameof(RuntimeOptions.WrappingSdkIdentifier), 40), (nameof(RuntimeOptions.OperationOptions), 64));
        Layout<OptionHeader>(32, (nameof(OptionHeader.Value), 16));
        Layout<OperationOptions>(136, (nameof(OperationOptions.SessionCapturingDisabled), 12),
            (nameof(OperationOptions.EndToEndTimeoutMilliseconds), 32), (nameof(OperationOptions.CustomHeaders), 64),
            (nameof(OperationOptions.BinaryEncodingRequestTextResponse), 81), (nameof(OperationOptions.QueryPlanMode), 84),
            (nameof(OperationOptions.HedgingEnabled), 120), (nameof(OperationOptions.HedgeThresholdMilliseconds), 128));
        Layout<FaultInjectionRecordHeader>(16, (nameof(FaultInjectionRecordHeader.Version), 8));
        Layout<DriverOptionsConfigV2>(72, (nameof(DriverOptionsConfigV2.OperationOptions), 32),
            (nameof(DriverOptionsConfigV2.ResourceNameValidationEnabled), 64));
        Layout<OperationRequest>(232, (nameof(OperationRequest.PartitionKeyComponents), 72), (nameof(OperationRequest.FeedRange), 88),
            (nameof(OperationRequest.MaxItemCount), 160), (nameof(OperationRequest.PreconditionKind), 172), (nameof(OperationRequest.OptionsSnapshot), 224));
        Layout<NativeFeedAbi.CursorRequest>(280, ("Version", 4), ("Operation", 8), ("ChangeMode", 240), ("StartTime", 248), ("_reserved", 264));
        Layout<NativeFeedAbi.ReadManyRequest>(312, ("Version", 4), ("Operation", 8), ("Selection", 240), ("Identities", 248), ("_reserved", 296));
        Layout<NativeFeedAbi.CursorCompletion>(176, ("Common", 8), ("Result", 120), ("Items", 128), ("Checkpoint", 144), ("Backing", 168));
        Layout<NativeFeedAbi.Range>(32, ("Max", 16));
        Layout<NativeFeedAbi.RangeList>(16, ("Count", 8));
        Layout<NativeFeedAbi.OwnedRange>(48, ("Storage", 32));
        Layout<NativeFeedAbi.Identity>(32, ("Id", 16));
        Layout<NativeFeedAbi.Parameter>(32, ("Value", 16));
        Layout<NativeFeedAbi.Payload>(8, ("Text", 0), ("Signed", 0), ("Unsigned", 0), ("Float", 0));
        Layout<NativeFeedAbi.Value>(16, ("Kind", 0), ("Payload", 8));
        Layout<NativeFeedAbi.Header>(24, ("Value", 8));
        Layout<NativeManagementAbi.ThroughputOptions>(40, ("Kind", 8), ("Manual", 16), ("Maximum", 24), ("IncrementPercent", 36));
        Layout<NativeTokenAbi.Request>(24, ("RequestId", 0), ("Scope", 8), ("ScopeLength", 16));
        Layout<NativeTokenAbi.Provider>(16, ("GetToken", 0), ("UserDataFree", 8));
    }

    private static void Layout<T>(int size, params (string Field, int Offset)[] offsets) where T : struct =>
        CheckLayout(typeof(T), size, offsets);

    private static void CheckLayout(Type type, int size, params (string Field, int Offset)[] offsets)
    {
        Assert.That(type, Is.Not.Null);
        Assert.That(Marshal.SizeOf(type), Is.EqualTo(size), type.FullName);
        foreach (var (field, offset) in offsets)
            Assert.That(Marshal.OffsetOf(type, field).ToInt32(), Is.EqualTo(offset), $"{type.Name}.{field}");
    }
}

[NonParallelizable]
public class NativeDriverParityTests
{
    private const string Pin = "0.4.0";
    private static readonly Assembly Sdk = typeof(NativeMethods).Assembly;
    private nint _library;
    private string _driverPath;
    private Func<Assembly, string, nint> _fallback;

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate nint VersionExport();

    [OneTimeSetUp]
    public void LoadPinnedDriver()
    {
        string directory = Environment.GetEnvironmentVariable("COSMOS_NATIVE_DRIVER_DIR");
        string filename = OperatingSystem.IsWindows() ? "azurecosmosdriver.dll" : OperatingSystem.IsMacOS() ? "libazurecosmosdriver.dylib" : "libazurecosmosdriver.so";
        string path = Path.Combine(directory ?? AppContext.BaseDirectory, filename);
        if (directory != null || File.Exists(path))
        {
            // An explicitly requested path is authoritative, even if a different binary is on PATH.
            path = Path.GetFullPath(path);
            _library = NativeLibrary.Load(path);
            _driverPath = path;
            // The CLR caches P/Invoke targets beyond this fixture. Give it a separate module
            // reference if normal probing cannot load the SDK's imports; remove our handler later.
            var binding = new Lazy<nint>(() => NativeLibrary.Load(path));
            _fallback = (assembly, name) => assembly == Sdk && name == LibraryName ? binding.Value : 0;
            AssemblyLoadContext.GetLoadContext(Sdk).ResolvingUnmanagedDll += _fallback;
        }
        else if (!NativeLibrary.TryLoad(LibraryName, Sdk, null, out _library))
        {
            Assert.Ignore($"No native driver found. Set COSMOS_NATIVE_DRIVER_DIR to the directory containing {filename} {Pin}.");
        }

        // Check the tag and identity before writing ANY records or calling a by-value struct export.
        nint tag = Marshal.GetDelegateForFunctionPointer<VersionExport>(NativeLibrary.GetExport(_library, "cosmos_version"))();
        Assert.That(Marshal.PtrToStringUTF8(tag), Is.EqualTo(Pin), path);
        Assert.That(ExpectedVersion, Is.EqualTo(Pin));
        Assert.That(Version(), Is.EqualTo(tag), "SDK imports resolved to a different DLL than the one under test.");
        Assert.That(IntPtr.Size, Is.EqualTo(8));
        NativeDriverLayoutTests.CheckLayouts();
    }

    [OneTimeTearDown]
    public void UnloadProbe()
    {
        if (_fallback != null) AssemblyLoadContext.GetLoadContext(Sdk).ResolvingUnmanagedDll -= _fallback;
        if (_library != 0) NativeLibrary.Free(_library);
    }

    [Test]
    public void EveryDeclaredDriverImportIsExported()
    {
        var imports = Sdk.GetTypes().SelectMany(t => t.GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Static |
            BindingFlags.Public | BindingFlags.NonPublic)).Select(m => (Method: m, Import: m.GetCustomAttribute<LibraryImportAttribute>()))
            .Where(x => x.Import?.LibraryName == LibraryName).Select(x => x.Import.EntryPoint ?? x.Method.Name).Distinct().ToArray();
        Assert.That(imports, Does.Contain("cosmos_version"), "No SDK import metadata found.");
        Assert.That(imports.Where(name => !NativeLibrary.TryGetExport(_library, name, out _)), Is.Empty, "Missing native exports");
    }

    [Test]
    public void NativeDefaultsPreserveInheritSentinelsAndRecordTags()
    {
        Assert.That(RuntimeOptionsDefault(), Is.EqualTo(default(RuntimeOptions)));
        Assert.That(OperationOptionsDefault(), Is.EqualTo(new OperationOptions
        {
            MaxFailoverRetryCount = -1, MaxSessionRetryCount = -1, EndToEndTimeoutMilliseconds = -1,
            EndpointUnavailabilityTtlMilliseconds = -1, ThroughputBucket = -1, MaxThrottleRetryCount = -1,
            MaxThrottleRetryWaitTimeMilliseconds = -1, HedgeThresholdMilliseconds = -1,
        }));
        Assert.That(DriverOptionsConfigV2Default(), Is.EqualTo(new DriverOptionsConfigV2
        {
            Header = new FaultInjectionRecordHeader { StructSize = 72, Version = 1 }, FaultInjectionRuleStride = 72,
        }));

        var emptyOperation = new OperationRequest { MaxItemCount = -1 };
        NativeFeedAbi.InitCursor(out var cursor);
        Assert.That(cursor.Size, Is.EqualTo(280));
        Assert.That(cursor.Version, Is.EqualTo(2));
        Assert.That(cursor.Operation, Is.EqualTo(emptyOperation));
        Assert.That(cursor.ChangeMode, Is.Zero);
        Assert.That(cursor.StartFrom, Is.Zero);
        Assert.That(cursor.StartTime, Is.EqualTo(default(StringView)));
        NativeFeedAbi.InitReadMany(out var many);
        Assert.That(many.Size, Is.EqualTo(312));
        Assert.That(many.Version, Is.EqualTo(1));
        Assert.That(many.Operation, Is.EqualTo(emptyOperation));
        Assert.That(many.Selection, Is.Zero);
        Assert.That(many.Identities, Is.EqualTo(nint.Zero));
        Assert.That(many.IdentityCount, Is.EqualTo((nuint)0));
        Assert.That(many.Filter, Is.EqualTo(default(StringView)));
        Assert.That(many.Parameters, Is.EqualTo(nint.Zero));
        Assert.That(many.ParameterCount, Is.EqualTo((nuint)0));
    }

    [Test]
    public void LeasedRuntimeCanStillBuildNativeSnapshotsAfterOwnerDisposal()
    {
        using var owner = new CosmosRuntime(new() { Operation = new() { EndToEndTimeout = TimeSpan.FromMilliseconds(2468) } });
        using var lease = CosmosRuntime.Acquire(owner, out nint runtime);
        owner.Dispose();
        Assert.Throws<ObjectDisposedException>(() => CosmosRuntime.Acquire(owner, out _));
        nint snapshot = 0;
        try
        {
            Assert.That(OperationOptionsSnapshotCreate(runtime, 0, 0, out snapshot, out long timeout), Is.Zero);
            Assert.That(snapshot, Is.Not.EqualTo(nint.Zero));
            Assert.That(timeout, Is.EqualTo(2468));
        }
        finally { OperationOptionsSnapshotFree(snapshot); }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void EmptyQueuePollsAndDrainsOnShutdown(bool cursor)
    {
        using var owner = new CosmosRuntime();
        using var lease = CosmosRuntime.Acquire(owner, out nint runtime);
        nint queue = cursor ? NativeFeedAbi.CreateQueue(runtime, 0) : CompletionQueueCreate(runtime, 0);
        Assert.That(queue, Is.Not.EqualTo(nint.Zero));
        try
        {
            Assert.That(CompletionQueueState(queue), Is.EqualTo(CompletionQueueStateRunning));
            int status = NativeFeedAbi.Wait(queue, out nint delivery, 1, 0, out nuint count);
            try
            {
                // A singleton queue rejects cursor-format reads; an empty cursor queue accepts them.
                Assert.That(status, Is.EqualTo(cursor ? 0 : ((400 << 16) | 20364)));
                Assert.That(count, Is.EqualTo((nuint)0));
            }
            finally { if (count != 0) NativeFeedAbi.FreeCompletion(delivery); }
            if (!cursor)
            {
                Completion slot = default;
                nuint drained = CompletionQueueWait(queue, ref slot, 1, 0);
                try { Assert.That(drained, Is.EqualTo((nuint)0)); }
                finally { CompletionQueueFreeCompletions(ref slot, drained); }
            }
            CompletionQueueShutdown(queue);
            Assert.That(CompletionQueueState(queue), Is.EqualTo(2), "DRAINED");
        }
        finally { CompletionQueueFree(queue); }
    }

    [Test]
    public void KeyAccountBuildsOwnedDriverOptionsWithoutInitializingADriver()
    {
        using var arena = new NativeArena();
        nint account = 0, error = 0, options = 0;
        try
        {
            Assert.That(AccountRefWithMasterKey(arena.String("https://127.0.0.1/"),
                arena.String(Convert.ToBase64String(new byte[32])), out account, out error), Is.Zero);
            Assert.That(account, Is.Not.EqualTo(nint.Zero));
            Assert.That(error, Is.EqualTo(nint.Zero));
            var config = DriverOptionsConfigV2Default();
            Assert.That(DriverOptionsBuildV2(account, ref config, out options), Is.Zero);
            Assert.That(options, Is.Not.EqualTo(nint.Zero));
        }
        finally { DriverOptionsFree(options); AccountRefFree(account); ErrorFree(error); }
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate int GetToken(nint cookie, nint request);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void FreeCookie(nint cookie);

    [Test]
    public void CredentialCookieIsReleasedByRustOnlyAfterTheLastReference()
    {
        const int cookie = 4711;
        int gets = 0, frees = 0;
        nint released = 0;
        GetToken get = (_, _) => { gets++; return 1; };
        FreeCookie free = value => { released = value; frees++; };
        var provider = new NativeTokenAbi.Provider
        {
            GetToken = Marshal.GetFunctionPointerForDelegate(get), UserDataFree = Marshal.GetFunctionPointerForDelegate(free),
        };
        using var arena = new NativeArena();
        nint account = 0, database = 0, error = 0;
        try
        {
            Assert.That(NativeTokenAbi.AccountRefWithCredential(arena.String("https://127.0.0.1/"), provider, cookie, out account, out error), Is.Zero);
            Assert.That(account, Is.Not.EqualTo(nint.Zero));
            Assert.That(error, Is.EqualTo(nint.Zero));
            Assert.That(DatabaseRefCreate(account, arena.String("offline"), out database), Is.Zero);
            Assert.That(database, Is.Not.EqualTo(nint.Zero));
            AccountRefFree(account);
            account = 0;
            Assert.That(frees, Is.Zero);
        }
        finally
        {
            DatabaseRefFree(database);
            AccountRefFree(account);
            ErrorFree(error);
            GC.KeepAlive(get);
            GC.KeepAlive(free);
        }
        Assert.That(frees, Is.EqualTo(1));
        Assert.That(released, Is.EqualTo((nint)cookie));
        Assert.That(gets, Is.Zero, "Reference construction is not a token or HTTP request.");
    }

    [TestCase("eager")]
    [TestCase("constructor")]
    [TestCase("dispose")]
    [TestCase("retry")]
    public async Task TokenBootstrapSendsAnAuthenticatedGetOverLoopbackTls(string scenario)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var endpoint = new Uri($"https://127.0.0.1:{port}/");
        using var rsa = RSA.Create(2048);
        var request = new CertificateRequest("CN=localhost", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var san = new SubjectAlternativeNameBuilder();
        san.AddIpAddress(IPAddress.Loopback);
        request.CertificateExtensions.Add(san.Build());
        request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(new OidCollection { new Oid("1.3.6.1.5.5.7.3.1") }, false));
        using var cert = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow.AddHours(1));
        // Schannel needs a named private key. Import into a temporary user key container, not a trust store.
        using var schannelCert = OperatingSystem.IsWindows()
            ? X509CertificateLoader.LoadPkcs12(cert.Export(X509ContentType.Pkcs12), null, X509KeyStorageFlags.UserKeySet) : null;
        using var stop = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var serve = ServeDiscoveryAsync(listener, endpoint, schannelCert ?? cert, stop.Token);
        var bootstrap = TokenBootstrapProbe.RunAsync(port, scenario, _driverPath, stop.Token);
        try
        {
            // Report the first failing side (including server-side TLS errors), without waiting for its peer to time out.
            Task first = await Task.WhenAny(serve, bootstrap).ConfigureAwait(false);
            await first.ConfigureAwait(false);
            await bootstrap.ConfigureAwait(false);
            var observed = await serve.ConfigureAwait(false);
            Assert.That(observed.RequestLine, Is.EqualTo("GET / HTTP/1.1"));
            Assert.That(observed.HasToken, Is.True, "Native discovery did not send the synthetic token.");
        }
        finally
        {
            stop.Cancel();
            await Task.WhenAll(serve, bootstrap).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }

    private static async Task<(string RequestLine, bool HasToken)> ServeDiscoveryAsync(TcpListener listener, Uri endpoint,
        X509Certificate2 certificate, CancellationToken token)
    {
        using var socket = await listener.AcceptTcpClientAsync(token).ConfigureAwait(false);
        using var tls = new SslStream(socket.GetStream());
        await tls.AuthenticateAsServerAsync(new SslServerAuthenticationOptions
        {
            ServerCertificate = certificate, ApplicationProtocols = [SslApplicationProtocol.Http11],
        }, token).ConfigureAwait(false);
        using var reader = new StreamReader(tls, Encoding.ASCII, false, 1024, true);
        string requestLine = await reader.ReadLineAsync(token).ConfigureAwait(false);
        bool hasToken = false;
        while (await reader.ReadLineAsync(token).ConfigureAwait(false) is { Length: > 0 } header)
        {
            if (header.StartsWith("Authorization:", StringComparison.OrdinalIgnoreCase))
                hasToken = Uri.UnescapeDataString(header["Authorization:".Length..].Trim()) == "type=aad&ver=1.0&sig=" + TokenBootstrapProbe.Marker;
        }
        // All advertised topology is ours, not a cloud endpoint. No redirects, repeated polls or item I/O.
        string region = $$"""[{"name":"West US","databaseAccountEndpoint":"{{endpoint.AbsoluteUri}}"}]""";
        string body = $$"""{"_self":"","id":"offline","_rid":"offline","readableLocations":{{region}},"writableLocations":{{region}}}""";
        byte[] response = Encoding.ASCII.GetBytes($"HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nContent-Length: {body.Length}\r\nConnection: close\r\n\r\n{body}");
        await tls.WriteAsync(response, token).ConfigureAwait(false);
        return (requestLine, hasToken);
    }
}