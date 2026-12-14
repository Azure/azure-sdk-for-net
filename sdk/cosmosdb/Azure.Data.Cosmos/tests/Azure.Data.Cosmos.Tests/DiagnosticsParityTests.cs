// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Data.Cosmos.Interop;
using NUnit.Framework;

namespace Azure.Data.Cosmos.Tests;

public class DiagnosticsParityTests
{
    [TestCase(19, "CreateItem")]
    [TestCase(20, "ReadItem")]
    [TestCase(21, "UpsertItem")]
    [TestCase(22, "ReplaceItem")]
    [TestCase(23, "DeleteItem")]
    [TestCase(24, "PatchItem")]
    public async Task DeliveredPointResultWinsCancellationAndReportsItsOwnStatus(int operation, string name)
    {
        var kind = (ItemKind)operation;
        var common = new CosmosOperationOptions { EndToEndTimeout = TimeSpan.FromSeconds(4) };
        var spec = new NativeItemRequest(kind, "id", CosmosPartitionKey.Null, kind == ItemKind.Patch
            ? new CosmosPatchItemOptions { Operation = common, Strategy = CosmosPatchStrategy.ClientSide, MaxAttempts = 3 }
            : new CosmosItemOptions { Operation = common });
        using var arena = new NativeArena();
        var request = spec.Build(arena, 42, kind is ItemKind.Read or ItemKind.Delete ? null : "{}"u8.ToArray(), 77);
        Assert.That(request.OptionsSnapshot, Is.EqualTo((nint)77));
        Assert.That(request.Options, Is.EqualTo(IntPtr.Zero)); // Do not re-marshal the captured layers at submit.
        if (kind == ItemKind.Patch) Assert.That(request.PatchMaxAttempts, Is.EqualTo(3));

        var slot = new NativeMethods.Completion { HttpStatusCode = 204, Diagnostics = 1 };
        var raw = NativeResponse.Copy(slot, null, _ => null, CosmosDiagnosticsVerbosity.Summary, CopyDiagnostics);
        var response = new CosmosItemResponse(new CosmosResponse(raw), kind != ItemKind.Delete);
        CosmosOperationDiagnostic observed = null;
        int calls = 0;
        var result = await CosmosContainer.WaitForItemAsync(Task.FromResult(response), default, new CancellationToken(true), spec, "db", "col", d =>
        {
            calls++;
            observed = d;
            throw new InvalidOperationException("An observer cannot change the operation result.");
        });
        Assert.That(result, Is.SameAs(response));
        Assert.That(result.Status, Is.EqualTo(204));
        Assert.That(result.AttemptCount, Is.EqualTo(3u));
        Assert.That(observed.DiagnosticsSnapshot, Is.SameAs(result.DiagnosticsSnapshot));
        Assert.That(observed.DiagnosticsSnapshot.Attempts, Has.Count.EqualTo(2));
        Assert.That(observed.Diagnostics, Is.SameAs(result.Diagnostics));
        Assert.That((calls, observed.Operation, observed.DatabaseId, observed.ContainerId), Is.EqualTo((1, name, "db", "col")));
        Assert.That(observed.Error, Is.Null);
    }

    [TestCase(CosmosDiagnosticsVerbosity.Detailed, NativeMethods.CompletionOutcomeOk)]
    [TestCase(CosmosDiagnosticsVerbosity.Summary, NativeMethods.CompletionOutcomeError)]
    [TestCase(CosmosDiagnosticsVerbosity.Detailed, NativeMethods.CompletionOutcomeCancelled)]
    public async Task PatchDeliveryPreservesVerbosityStatusAndEffectiveTrackingId(CosmosDiagnosticsVerbosity verbosity, int outcome)
    {
        Guid effective = Guid.NewGuid();
        var spec = new NativeItemRequest(ItemKind.Patch, "id", CosmosPartitionKey.None, new CosmosPatchItemOptions { TrackingId = Guid.NewGuid() });
        bool ok = outcome == NativeMethods.CompletionOutcomeOk;
        var slot = new NativeMethods.Completion { Outcome = outcome, HttpStatusCode = (ushort)(ok ? 200 : 0), Status = ok ? 0 : (412 << 16) | 42, Diagnostics = 1 };
        var delivery = NativeItemCompletion.Copy(slot, effective, _ => null, verbosity, CopyDiagnostics);
        CosmosOperationDiagnostic observed = null;
        var operation = CosmosContainer.WaitForItemAsync(PatchDelivery.ReceiveAsync(Task.FromResult(delivery)), default, default, spec, "db", "col", d => observed = d);
        if (ok)
        {
            Assert.That(await operation, Is.SameAs(delivery.Response));
        }
        else
        {
            var error = Assert.CatchAsync<Exception>(async () => await operation);
            Assert.That(error, Is.SameAs(delivery.Failure));
            Assert.That(error.Data[nameof(CosmosItemResponse.PatchTrackingId)], Is.EqualTo(effective));
            if (outcome == NativeMethods.CompletionOutcomeCancelled) Assert.That(error, Is.InstanceOf<OperationCanceledException>());
            else Assert.That(((CosmosException)error).ErrorCode, Is.EqualTo("PreconditionFailed"));
        }
        Assert.That(observed.Error, Is.SameAs(delivery.Failure));
        Assert.That(observed.DiagnosticsSnapshot, Is.SameAs(delivery.Response.DiagnosticsSnapshot));
        if (delivery.Failure != null)
        {
            var raw = (CosmosResponse)delivery.Failure.Data[nameof(CosmosResponse)];
            Assert.That(raw.DiagnosticsSnapshot, Is.SameAs(observed.DiagnosticsSnapshot));
            if (delivery.Failure is CosmosException failure) Assert.That(failure.DiagnosticsSnapshot, Is.SameAs(raw.DiagnosticsSnapshot));
        }
        Assert.That(observed.Diagnostics, Is.SameAs(delivery.Response.Diagnostics));
        Assert.That(delivery.Response.PatchTrackingId, Is.EqualTo(effective));
        using var json = JsonDocument.Parse(observed.Diagnostics.ToMemory());
        Assert.That(json.RootElement.GetProperty("statusCode").GetInt32(), Is.EqualTo(ok ? 200 : 412));
        Assert.That(json.RootElement.GetProperty("subStatus").GetInt32(), Is.EqualTo(ok ? 0 : 42));
        Assert.That(json.RootElement.TryGetProperty("attempts", out _), Is.EqualTo(verbosity == CosmosDiagnosticsVerbosity.Detailed));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task AbandonmentReturnsBeforeCleanupButNotificationWaitsForRelease(bool useDeadline)
    {
        using var cancel = new CancellationTokenSource();
        Guid requested = Guid.NewGuid();
        var spec = new NativeItemRequest(ItemKind.Patch, "id", CosmosPartitionKey.None, new CosmosPatchItemOptions { TrackingId = requested });
        var resolve = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var observed = new TaskCompletionSource<CosmosOperationDiagnostic>(TaskCreationOptions.RunContinuationsAsynchronously);
        // A runtime/environment timeout can exceed the BCL timer limit. It must still be cancellable.
        var deadline = new ItemDeadline(useDeadline ? 25 : long.MaxValue);
        bool released = false, submitted = false;
        int callbacks = 0;
        async Task<CosmosItemResponse> Work()
        {
            try
            {
                await resolve.Task;
                deadline.CheckAdmission(cancel.Token);
                submitted = true;
                throw new InvalidOperationException("A late resolve must not submit the patch.");
            }
            finally { released = true; }
        }

        var work = Work();
        var call = CosmosContainer.WaitForItemAsync(work, deadline, cancel.Token, spec, "db", "col", d =>
        {
            Interlocked.Increment(ref callbacks);
            if (!released) observed.TrySetException(new InvalidOperationException("Lease still held"));
            else observed.TrySetResult(d);
        });
        Exception error;
        try
        {
            if (!useDeadline) cancel.Cancel();
            Assert.That(await Task.WhenAny(call, Task.Delay(TimeSpan.FromSeconds(5))), Is.SameAs(call));
            error = Assert.CatchAsync<Exception>(async () => await call);
            if (useDeadline) Assert.That(error, Is.TypeOf<TimeoutException>());
            else Assert.That(((OperationCanceledException)error).CancellationToken, Is.EqualTo(cancel.Token));
            Assert.That(error.Data[nameof(CosmosItemResponse.PatchTrackingId)], Is.EqualTo(requested));
            Assert.That(released || work.IsCompleted || observed.Task.IsCompleted, Is.False);
        }
        finally { resolve.TrySetResult(); }
        var diagnostic = await observed.Task.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.That(diagnostic.Error, Is.SameAs(error));
        Assert.That(diagnostic.Diagnostics, Is.Null);
        Assert.That(diagnostic.DiagnosticsSnapshot, Is.Null);
        Assert.That(submitted, Is.False);
        Assert.That(callbacks, Is.EqualTo(1));
    }

    [Test]
    public void CapturedItemBudgetUsesNativeRuntimeClientAndRequestLayers()
    {
        try { Assert.That(NativeCosmosClient.NativeVersion, Is.EqualTo("0.4.0")); }
        catch (DllNotFoundException) { Assert.Ignore("Requires the optional azurecosmosdriver 0.4.0 library."); }
        using var runtime = new CosmosRuntime(new() { Operation = new() { EndToEndTimeout = TimeSpan.FromSeconds(8) } });
        using var lease = CosmosRuntime.Acquire(runtime, out nint handle);
        var client = new CosmosOperationOptions { EndToEndTimeout = TimeSpan.FromSeconds(4) };
        long Capture(CosmosOperationOptions defaults, CosmosItemOptions options)
        {
            var spec = new NativeItemRequest(ItemKind.Patch, "id", CosmosPartitionKey.None, options);
            nint snapshot = NativeItemCompletion.Capture(handle, defaults, spec, out long duration);
            try { return duration; }
            finally { NativeMethods.OperationOptionsSnapshotFree(snapshot); }
        }
        Assert.That(Capture(null, null), Is.EqualTo(8000));
        Assert.That(Capture(client, new CosmosPatchItemOptions { Strategy = CosmosPatchStrategy.ClientSide }), Is.EqualTo(4000));
        Assert.That(Capture(client, new CosmosPatchItemOptions { Strategy = CosmosPatchStrategy.ServerSide, Operation = new() { EndToEndTimeout = TimeSpan.Zero } }), Is.EqualTo(1000));
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task EmulatorItemHandlerCanDisposeItsOwnClient(bool preCancelled)
    {
        string endpoint = Environment.GetEnvironmentVariable("AZCOSMOS_ENDPOINT");
        string key = Environment.GetEnvironmentVariable("AZCOSMOS_KEY");
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("EMULATOR")) || string.IsNullOrEmpty(endpoint) || string.IsNullOrEmpty(key))
            Assert.Ignore("Requires EMULATOR, AZCOSMOS_ENDPOINT, AZCOSMOS_KEY and a pre-existing itemdb/items (or AZCOSMOS_DATABASE/CONTAINER).");

        CosmosClient client = null;
        CosmosOperationDiagnostic observed = null;
        int calls = 0;
        client = await CosmosClient.CreateAsync(new Uri(endpoint), new AzureKeyCredential(key), new CosmosClientOptions
        {
            DiagnosticsVerbosity = CosmosDiagnosticsVerbosity.Detailed,
            DiagnosticsHandler = d => { client.Dispose(); observed = d; Interlocked.Increment(ref calls); },
        });
        var container = await client.GetContainerAsync(Environment.GetEnvironmentVariable("AZCOSMOS_DATABASE") ?? "itemdb",
            Environment.GetEnvironmentVariable("AZCOSMOS_CONTAINER") ?? "items");
        // Run even the synchronous pre-cancelled path off the test thread, so a lease regression fails instead of hanging the test.
        var read = Task.Run(() => container.ReadItemAsync(Guid.NewGuid().ToString("N"), new CosmosPartitionKey("missing"),
            cancellationToken: new CancellationToken(preCancelled)));
        try
        {
            Assert.That(await Task.WhenAny(read, Task.Delay(TimeSpan.FromSeconds(30))), Is.SameAs(read));
            var error = Assert.CatchAsync<Exception>(async () => await read);
            Assert.That(observed.Error, Is.SameAs(error));
            if (preCancelled) Assert.That(error, Is.InstanceOf<OperationCanceledException>());
            else
            {
                var failure = (CosmosException)error;
                Assert.That(failure.Status, Is.EqualTo(404));
                using var json = JsonDocument.Parse(observed.Diagnostics.ToMemory());
                Assert.That(json.RootElement.GetProperty("attempts").ValueKind, Is.EqualTo(JsonValueKind.Array));
            }
            Assert.ThrowsAsync<ObjectDisposedException>(async () => await container.ReadItemAsync("closed", CosmosPartitionKey.Null));
            Assert.That(calls, Is.EqualTo(1));
        }
        finally { if (read.IsCompleted) client.Dispose(); }
    }

    [TestCase(CosmosDiagnosticsVerbosity.Default)]
    [TestCase(CosmosDiagnosticsVerbosity.Summary)]
    [TestCase(CosmosDiagnosticsVerbosity.Detailed)]
    public void OneOwnedSnapshotServesTypedAccessAndJson(CosmosDiagnosticsVerbosity verbosity)
    {
        int copies = 0;
        var slot = new NativeMethods.Completion { HttpStatusCode = 200, Diagnostics = 1 };
        var raw = new CosmosResponse(NativeResponse.Copy(slot, null, _ => null, verbosity, (ptr, status, sub, requested) =>
        {
            copies++;
            return CopyDiagnostics(ptr, status, sub, requested);
        }));
        var snapshot = raw.DiagnosticsSnapshot;
        Assert.That((snapshot.StatusCode, snapshot.SubStatusCode, snapshot.AttemptCount, snapshot.TotalRequestCharge, snapshot.Elapsed),
            Is.EqualTo((200, 0, 3u, 4.75, TimeSpan.FromMicroseconds(12345))));
        Assert.That((snapshot.Completed, snapshot.Failed, snapshot.Compacted), Is.EqualTo((true, false, true)));
        Assert.That(snapshot.RegionsContacted, Is.EqualTo(new[] { "west", "east" }));
        Assert.That(snapshot.Attempts, Has.Count.EqualTo(2));
        var a = snapshot.Attempts[0];
        Assert.That((a.Endpoint, a.Region, a.StatusCode, a.SubStatusCode, a.Latency, a.RequestCharge, a.ServerDurationMilliseconds),
            Is.EqualTo(("https://west/", "west", 429, 3200, TimeSpan.FromMilliseconds(9), 1.25, -1.0)));
        Assert.That((snapshot.Attempts[1].Region, snapshot.Attempts[1].SubStatusCode, snapshot.Attempts[1].ServerDurationMilliseconds), Is.EqualTo(("east", 0, 0.125)));
        Assert.Throws<NotSupportedException>(() => ((IList<string>)snapshot.RegionsContacted)[0] = "changed");
        Assert.Throws<NotSupportedException>(() => ((IList<CosmosDiagnosticAttempt>)snapshot.Attempts).Clear());

        Assert.That(new CosmosDatabaseResponse(raw).DiagnosticsSnapshot, Is.SameAs(snapshot));
        Assert.That(CosmosThroughputResponse.DecodeOffer(new(raw), null, pending: true).DiagnosticsSnapshot, Is.SameAs(snapshot));
        Assert.That(raw.Diagnostics, Is.SameAs(snapshot.Json));
        using var json = JsonDocument.Parse(raw.Diagnostics.ToMemory());
        Assert.That(json.RootElement.GetProperty("retainedAttemptCount").GetInt32(), Is.EqualTo(2));
        Assert.That(json.RootElement.TryGetProperty("attempts", out var attempts), Is.EqualTo(verbosity == CosmosDiagnosticsVerbosity.Detailed));
        if (verbosity == CosmosDiagnosticsVerbosity.Detailed) Assert.That(attempts[1].GetProperty("serverDurationMS").GetDouble(), Is.EqualTo(0.125));
        Assert.That(copies, Is.EqualTo(1));
    }

    [TestCase(NativeMethods.CompletionOutcomeOk, CosmosDiagnosticsVerbosity.Summary)]
    [TestCase(NativeMethods.CompletionOutcomeError, CosmosDiagnosticsVerbosity.Detailed)]
    [TestCase(NativeMethods.CompletionOutcomeCancelled, CosmosDiagnosticsVerbosity.Default)]
    public void FeedPageAndDeliveredFailurePreserveSnapshot(int outcome, CosmosDiagnosticsVerbosity verbosity)
    {
        using var arena = new NativeArena();
        bool ok = outcome == NativeMethods.CompletionOutcomeOk;
        var record = new NativeFeedAbi.CursorCompletion
        {
            Version = 1, Size = (uint)Marshal.SizeOf<NativeFeedAbi.CursorCompletion>(), Result = 2, BodyKind = 2,
            Common = new NativeMethods.Completion { Outcome = outcome, HttpStatusCode = (ushort)(ok ? 200 : 0), Status = ok ? 0 : (410 << 16) | 1002, IsFromWire = 1, Diagnostics = 42 },
        };
        nint p = arena.Alloc((int)record.Size);
        Marshal.StructureToPtr(record, p, false);
        int copies = 0;
        NativeFeedPage Read() => NativeFeedDecoder.Page(p, "Documents", false, verbosity, (ptr, status, sub, level) =>
        {
            copies++;
            return CopyDiagnostics(ptr, status, sub, level);
        });
        CosmosFeedMetadata metadata;
        if (ok)
        {
            var page = Read();
            metadata = page.Metadata;
            Assert.That(new CosmosFeedPage<BinaryData>(page.Items, metadata).DiagnosticsSnapshot, Is.SameAs(metadata.DiagnosticsSnapshot));
        }
        else
        {
            var error = Assert.Catch<Exception>(() => Read());
            metadata = (CosmosFeedMetadata)error.Data[nameof(CosmosFeedMetadata)];
            var raw = (CosmosResponse)error.Data[nameof(CosmosResponse)];
            Assert.That(metadata.DiagnosticsSnapshot, Is.SameAs(raw.DiagnosticsSnapshot));
            if (outcome == NativeMethods.CompletionOutcomeCancelled) Assert.That(error, Is.InstanceOf<OperationCanceledException>());
            else
            {
                var failure = (CosmosException)error;
                Assert.That(failure.ErrorCode, Is.EqualTo("PartitionKeyRangeGone"));
                Assert.That(failure.DiagnosticsSnapshot, Is.SameAs(metadata.DiagnosticsSnapshot));
            }
        }
        Assert.That((metadata.DiagnosticsSnapshot.StatusCode, metadata.DiagnosticsSnapshot.SubStatusCode, metadata.DiagnosticsSnapshot.Failed),
            Is.EqualTo((ok ? 200 : 410, ok ? 0 : 1002, !ok)));
        Assert.That(metadata.DiagnosticsSnapshot.Attempts, Has.Count.EqualTo(2));
        Assert.That(metadata.Diagnostics, Is.SameAs(metadata.DiagnosticsSnapshot.Json));
        using var json = JsonDocument.Parse(metadata.Diagnostics.ToMemory());
        Assert.That(json.RootElement.TryGetProperty("attempts", out _), Is.EqualTo(verbosity == CosmosDiagnosticsVerbosity.Detailed));
        Assert.That(copies, Is.EqualTo(1));
    }

    [TestCase(404, 1002, true, 250L, "SessionUnavailable")]
    [TestCase(503, 20310, false, long.MaxValue, "ServiceUnavailable")]
    [TestCase(0, -1, false, -1L, "ClientError")]
    public void RichBootstrapErrorOverridesPackedStatusAndOwnsItsStrings(int http, int sub, bool wire, long retryMs, string code)
    {
        using var arena = new NativeArena();
        var details = new NativeMethods.Error
        {
            HttpStatusCode = (ushort)http, SubStatus = sub, IsFromWire = (byte)(wire ? 1 : 0), RetryAfterMilliseconds = retryMs,
            Message = arena.Bytes("native message\0"u8), ActivityId = arena.Bytes("activity\0"u8), SessionToken = arena.Bytes("session\0"u8),
            ETag = arena.Bytes("etag\0"u8), Backtrace = arena.Bytes("backtrace\0"u8),
        };
        nint record = arena.Alloc(Marshal.SizeOf<NativeMethods.Error>());
        Marshal.StructureToPtr(details, record, false);
        int frees = 0;
        var error = Assert.Catch<CosmosException>(() => NativeCosmosClient.ThrowIfFailed((400 << 16) | 25, record, "bootstrap", ptr =>
        {
            Assert.That(ptr, Is.EqualTo(record));
            frees++;
            arena.Dispose();
        }));
        Assert.That((error.Status, error.SubStatusCode, error.FromWire, error.ErrorCode), Is.EqualTo((http, Math.Max(0, sub), wire, code)));
        Assert.That(error.RetryAfter, Is.EqualTo(retryMs < 0 ? TimeSpan.Zero : retryMs == long.MaxValue ? TimeSpan.MaxValue : TimeSpan.FromMilliseconds(retryMs)));
        Assert.That((error.ActivityId, error.SessionToken, error.ETag, error.Data["NativeBacktrace"]), Is.EqualTo(("activity", "session", "etag", "backtrace")));
        Assert.That(error.Message, Does.Contain("native message"));
        Assert.That(error.DiagnosticsSnapshot, Is.Null);
        Assert.That(frees, Is.EqualTo(1));
    }

    [Test]
    public void BootstrapReleasesErrorEvenWhenDecodingFailsOrStatusIsSuccess()
    {
        using var arena = new NativeArena();
        nint record = arena.Alloc(Marshal.SizeOf<NativeMethods.Error>());
        int frees = 0, decodes = 0;
        void Free(nint ptr) { Assert.That(ptr, Is.EqualTo(record)); frees++; }
        string Decode(nint ptr) { decodes++; throw new FormatException(); }
        Assert.Throws<FormatException>(() => NativeCosmosClient.ThrowIfFailed(1, record, "bootstrap", Free, Decode));
        Assert.That(frees, Is.EqualTo(1));
        NativeCosmosClient.ThrowIfFailed(0, record, "bootstrap", Free, Decode);
        var packed = Assert.Catch<CosmosException>(() => NativeCosmosClient.ThrowIfFailed((503 << 16) | 20010, 0, "bootstrap", Free, Decode));
        Assert.That((packed.Status, packed.SubStatusCode, packed.FromWire, packed.ErrorCode), Is.EqualTo((503, 20010, false, "TransportFailure")));
        Assert.That((frees, decodes), Is.EqualTo((2, 1)));
    }

    private static CosmosDiagnostics CopyDiagnostics(nint _, int status, int sub, CosmosDiagnosticsVerbosity verbosity)
    {
        using var arena = new NativeArena();
        nint west = arena.Bytes("west\0"u8), east = arena.Bytes("east\0"u8);
        var collector = new NativeDiagnostics();
        collector.AddRegion(west);
        collector.AddRegion(east);
        collector.AddAttempt(arena.Bytes("https://west/\0"u8), west, 429, 3200, 9, 1.25, -1);
        collector.AddAttempt(arena.Bytes("https://east/\0"u8), east, (ushort)status, -1, 3, 2.5, 0.125);
        return collector.Finish(status, sub, 3, 2, 4.75, 12345, true, status >= 400, true, verbosity);
    }
}