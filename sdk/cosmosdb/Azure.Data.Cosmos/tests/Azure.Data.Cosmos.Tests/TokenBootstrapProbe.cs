// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Data.Cosmos.Interop;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

internal static class TokenBootstrapProbe
{
    internal const string Marker = "offline-parity-token";

    internal static async Task RunAsync(int port, string scenario, string driverPath, CancellationToken cancellationToken)
    {
        var start = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            UseShellExecute = false,
            RedirectStandardError = true,
            ArgumentList = { typeof(TokenBootstrapProbe).Assembly.Location, port.ToString(CultureInfo.InvariantCulture), scenario },
        };
        if (driverPath != null) start.ArgumentList.Add(driverPath);

        // Rust reads native process configuration. Do not inherit unrelated Cosmos overrides or change the testhost.
        foreach (string key in start.Environment.Keys.Where(k => k.StartsWith("AZURE_COSMOS_", StringComparison.OrdinalIgnoreCase)).ToArray())
            start.Environment.Remove(key);
        start.Environment["COSMOS_DISABLE_IMDS"] = "true"; // Runtime initialization must not probe VM metadata.
        start.Environment["AZURE_COSMOS_EMULATOR_SERVER_CERT_VALIDATION_DISABLED"] = "true";
        start.Environment["AZURE_COSMOS_CONNECTION_POOL_IS_PROXY_ALLOWED"] = "false";
        start.Environment["AZURE_COSMOS_CONNECTION_POOL_IS_HTTP2_ALLOWED"] = "false";
        start.Environment["AZURE_COSMOS_CONNECTION_POOL_MAX_METADATA_REQUEST_TIMEOUT_MS"] = "3000";

        using var process = Process.Start(start);
        Task<string> error = process.StandardError.ReadToEndAsync();
        try
        {
            await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            Assert.That(process.ExitCode, Is.Zero, await error.ConfigureAwait(false));
        }
        finally
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync().ConfigureAwait(false);
        }
    }

    // Executed directly with dotnet, not via a nested test runner. Only a loopback port is accepted.
    private static async Task<int> Main(string[] args)
    {
        if (args.Length is not (2 or 3) || !ushort.TryParse(args[0], NumberStyles.None, CultureInfo.InvariantCulture, out ushort port) || port == 0 ||
            args[1] is not ("eager" or "constructor" or "dispose" or "retry"))
            return 2;
        try
        {
            if (args.Length == 3)
            {
                nint driver = NativeLibrary.Load(args[2]);
                NativeLibrary.SetDllImportResolver(typeof(CosmosClient).Assembly, (name, _, _) => name == NativeMethods.LibraryName ? driver : 0);
            }
            var endpoint = new Uri($"https://127.0.0.1:{port}/");
            var credential = new OfflineCredential();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            if (args[1] == "eager")
            {
                credential.Release.TrySetResult();
                using var ready = await CosmosClient.CreateAsync(endpoint, credential, cancellationToken: timeout.Token).ConfigureAwait(false);
            }
            else
            {
                using var runtime = new CosmosRuntime();
                using var client = new CosmosClient(endpoint, credential, new CosmosClientOptions { Runtime = runtime });
                runtime.Dispose(); // The client must retain its own attachment, even before first use.
                Assert.That(credential.Entered.Task.IsCompleted, Is.False);
                try
                {
                    if (args[1] == "retry")
                    {
                        credential.Fail = true;
                        credential.Release.TrySetResult();
                        await AssertFailureAsync(client, timeout.Token).ConfigureAwait(false);
                        credential.Fail = false;
                        using var lease = await client.AcquireLeaseAsync(timeout.Token).ConfigureAwait(false);
                    }
                    else
                    {
                        using var abandon = new CancellationTokenSource();
                        Task<CosmosContainer> cancelled = client.GetContainerAsync("db", "container", abandon.Token);
                        await credential.Entered.Task.WaitAsync(timeout.Token).ConfigureAwait(false);
                        abandon.Cancel();
                        try { await cancelled.ConfigureAwait(false); Assert.Fail("Cancellation must not wait for account discovery."); }
                        catch (OperationCanceledException ex) { Assert.That(ex.CancellationToken, Is.EqualTo(abandon.Token)); }
                        if (args[1] == "dispose")
                        {
                            var closing = Task.Run(client.Dispose);
                            credential.Release.TrySetResult();
                            await closing.WaitAsync(timeout.Token).ConfigureAwait(false);
                            Assert.ThrowsAsync<ObjectDisposedException>(async () => await client.GetContainerAsync("db", "container"));
                        }
                        else
                        {
                            Task<NativeClientLease> first = client.AcquireLeaseAsync(timeout.Token).AsTask();
                            Task<NativeClientLease> second = client.AcquireLeaseAsync(timeout.Token).AsTask();
                            credential.Release.TrySetResult();
                            using var a = await first.ConfigureAwait(false);
                            using var b = await second.ConfigureAwait(false);
                            Assert.That(a.Native, Is.SameAs(b.Native));
                        }
                    }
                }
                finally { credential.Release.TrySetResult(); }
            }
            Assert.That(credential.Scope, Is.EqualTo("https://cosmos.azure.com/.default"));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static async Task AssertFailureAsync(CosmosClient client, CancellationToken token)
    {
        try { using var lease = await client.AcquireLeaseAsync(token).ConfigureAwait(false); Assert.Fail("Expected a credential failure."); }
        catch (CosmosException) { }
    }

    private sealed class OfflineCredential : TokenCredential
    {
        internal string Scope;
        internal readonly TaskCompletionSource Entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal readonly TaskCompletionSource Release = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal volatile bool Fail;
        public override AccessToken GetToken(TokenRequestContext context, CancellationToken cancellationToken) =>
            throw new NotSupportedException("The production bridge uses asynchronous acquisition.");
        public override async ValueTask<AccessToken> GetTokenAsync(TokenRequestContext context, CancellationToken cancellationToken)
        {
            Scope = context.Scopes.Single();
            Entered.TrySetResult();
            await Release.Task.WaitAsync(cancellationToken).ConfigureAwait(false);
            if (Fail) throw new InvalidOperationException("synthetic credential failure");
            return new AccessToken(Marker, DateTimeOffset.UtcNow.AddHours(1));
        }
    }
}