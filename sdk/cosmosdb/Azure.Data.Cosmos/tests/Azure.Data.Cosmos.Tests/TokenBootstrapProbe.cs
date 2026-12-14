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

    internal static async Task RunAsync(int port, string driverPath, CancellationToken cancellationToken)
    {
        var start = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
        {
            UseShellExecute = false,
            RedirectStandardError = true,
            ArgumentList = { typeof(TokenBootstrapProbe).Assembly.Location, port.ToString(CultureInfo.InvariantCulture) },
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
        if (args.Length is not (1 or 2) || !ushort.TryParse(args[0], NumberStyles.None, CultureInfo.InvariantCulture, out ushort port) || port == 0)
            return 2;
        try
        {
            if (args.Length == 2)
            {
                nint driver = NativeLibrary.Load(args[1]);
                NativeLibrary.SetDllImportResolver(typeof(CosmosClient).Assembly, (name, _, _) => name == NativeMethods.LibraryName ? driver : 0);
            }
            var credential = new OfflineCredential();
            using var client = await CosmosClient.CreateAsync(new Uri($"https://127.0.0.1:{port}/"), credential).ConfigureAwait(false);
            Assert.That(credential.Scope, Is.EqualTo("https://cosmos.azure.com/.default"));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private sealed class OfflineCredential : TokenCredential
    {
        internal string Scope;
        public override AccessToken GetToken(TokenRequestContext context, CancellationToken cancellationToken) =>
            throw new NotSupportedException("The production bridge uses asynchronous acquisition.");
        public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext context, CancellationToken cancellationToken)
        {
            Scope = context.Scopes.Single();
            return ValueTask.FromResult(new AccessToken(Marker, DateTimeOffset.UtcNow.AddHours(1)));
        }
    }
}