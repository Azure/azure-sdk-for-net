// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using View = Azure.Data.Cosmos.Interop.NativeMethods.StringView;

namespace Azure.Data.Cosmos.Interop;

internal enum FeedKind { Change = 0, Databases = 3, Offers = 4, Containers = 11, Items = 17, ReadMany = -1 }

internal sealed class FeedRequest
{
    internal FeedKind Kind { get; init; }
    internal string Database { get; init; }
    internal string Container { get; init; }
    internal CosmosFeedScope Scope { get; init; }
    internal CosmosQuery Query { get; init; }
    internal CosmosReadManySelection Selection { get; init; }
    internal CosmosChangeFeedStartFrom Start { get; init; }
    internal CosmosChangeFeedMode Mode { get; init; }
    internal CosmosOperationOptions Operation { get; init; }
    internal int Size { get; init; }
    internal uint FanOut { get; init; }
    internal string Token { get; init; }
    internal string Session { get; init; }
    internal CosmosQueryPlanMode Plan { get; init; }
    internal bool? IndexMetrics { get; init; }
    internal bool? QueryMetrics { get; init; }
    internal bool Management => Kind is FeedKind.Databases or FeedKind.Containers or FeedKind.Offers;
    internal string Envelope => Kind switch { FeedKind.Databases => "Databases", FeedKind.Containers => "DocumentCollections", FeedKind.Offers => "Offers", _ => "Documents" };

    internal byte[] Validate()
    {
        ArgumentOutOfRangeException.ThrowIfNegative(Size);
        CosmosFeedSettings.ValidateToken(Token, nameof(Token));
        CosmosFeedSettings.ValidateToken(Session, nameof(Session));
        Operation?.Validate();
        if (Kind == FeedKind.ReadMany)
        {
            ArgumentNullException.ThrowIfNull(Selection);
            Selection.Validate();
            foreach (CosmosItemIdentity item in Selection.Identities) NativeCosmosClient.ValidateFeedKey(item.PartitionKey);
            return null;
        }
        if (!Management) ArgumentNullException.ThrowIfNull(Scope);
        if (Scope?.IsKey == true) NativeCosmosClient.ValidateFeedKey(Scope.Key);
        if (Kind == FeedKind.Change)
        {
            ArgumentNullException.ThrowIfNull(Start);
            if (!Enum.IsDefined(Mode)) throw new ArgumentOutOfRangeException(nameof(Mode));
            return null;
        }
        if (!Enum.IsDefined(Plan)) throw new ArgumentOutOfRangeException(nameof(Plan));
        ArgumentNullException.ThrowIfNull(Query);
        return Query.Encode();
    }
}

internal interface IFeedCursor : IDisposable
{
    Task<NativeFeedPage> NextAsync();
    Task<string> CheckpointAsync();

    Task<NativeFeedPage> NextAsync(NativeFeedBudget budget) { budget.Admit(); return NextAsync(); }
    Task<string> CheckpointAsync(NativeFeedBudget budget) { budget.Admit(); return CheckpointAsync(); }
}

internal sealed unsafe partial class NativeCosmosClient
{
    internal const uint FeedCursorRequestVersion = 2;
    internal const uint FeedReadManyRequestVersion = 1;
    private readonly object _feedLock = new();
    private readonly HashSet<NativeFeedCursor> _feedCursors = new();
    private NativeFeedQueue _feedQueue, _feedSetupQueue;
    private bool _feedsClosed;

    private NativeFeedQueue FeedQueue(bool cursor)
    {
        lock (_feedLock)
        {
            ObjectDisposedException.ThrowIf(_feedsClosed, this);
            if (cursor) return _feedQueue ??= new NativeFeedQueue(_runtime, true);
            return _feedSetupQueue ??= new NativeFeedQueue(_runtime, false);
        }
    }

    // Called after the public client's leases have drained and before freeing the runtime.
    internal void DisposeFeeds()
    {
        lock (_feedLock)
        {
            if (_feedsClosed) return;
            _feedsClosed = true;
            foreach (NativeFeedCursor cursor in _feedCursors) cursor.FreeHandle();
            _feedCursors.Clear();
        }
        _feedQueue?.Dispose();
        _feedSetupQueue?.Dispose();
    }

    internal Task<nint> ResolveFeedContainerAsync(string database, string container, NativeFeedBudget budget = null)
    {
        // Resolve through Rust's cache per open. A lifetime-cached managed reference can pin a deleted container RID.
        using var arena = new NativeArena();
        View db = arena.String(database), id = arena.String(container);
        FeedSubmit resolve = (nint q, nint cookie, out int status) => NativeFeedAbi.Resolve(_driver, db, id, q, cookie, out status);
        return FeedQueue(false).Submit(budget?.Guard(resolve) ?? resolve, p =>
        {
            NativeFeedDecoder.Metadata(*(NativeMethods.Completion*)p, _queue.Verbosity);
            nint owned = NativeFeedAbi.TakeContainer(p);
            return owned != 0 ? owned : throw new FormatException("Missing resolved container handle.");
        });
    }

    internal Task<(BinaryData Body, CosmosFeedMetadata Metadata)> ReadFeedDefinitionAsync(nint container, NativeFeedBudget budget)
    {
        NativeMethods.OperationRequest r = new() { Kind = 12, Container = container, MaxItemCount = -1, OptionsSnapshot = budget.Snapshot };
        return FeedQueue(false).Submit(budget.Guard((nint q, nint cookie, out int status) => NativeMethods.SubmitSingletonOperation(_driver, ref r, q, cookie, out status)),
            p => NativeFeedDecoder.ContainerMetadata(p, _queue.Verbosity));
    }

    internal Task<CosmosFeedPage<CosmosFeedRange>> DiscoverFeedRangesAsync(nint container, bool refresh) => FeedQueue(false).Submit(
        (nint q, nint cookie, out int status) => NativeFeedAbi.Discover(_driver, container, refresh ? (byte)1 : (byte)0, q, cookie, out status),
        p => NativeFeedDecoder.Discovery(p, _queue.Verbosity));

    internal static CosmosFeedRange FeedRangeForKey(nint container, CosmosPartitionKey key)
    {
        using var arena = new NativeArena();
        NativeMethods.OperationRequest r = default;
        SetFeedKey(arena, ref r, key);
        NativeFeedDecoder.ThrowStatus(NativeFeedAbi.CreateKey(r.PartitionKeyComponents, r.PartitionKeyLength, out nint pk), "creating partition key");
        try
        {
            NativeFeedDecoder.ThrowStatus(NativeFeedAbi.RangeForKey(container, pk, out var owned), "constructing feed range");
            try { return NativeFeedDecoder.Range(owned.Range); }
            finally { NativeFeedAbi.FreeBytes(owned.Storage); }
        }
        finally { NativeFeedAbi.FreeKey(pk); }
    }

    internal Task<IFeedCursor> OpenFeedAsync(FeedRequest spec, byte[] body, nint container, int pathCount, NativeFeedBudget budget)
    {
        using var arena = new NativeArena();
        // Do not set OptionsSnapshot here (also applies to read-many): 0.4.0 retains it in
        // CursorInner and would apply the *first* call's absolute deadline to every future page.
        var op = BuildFeedOperation(arena, spec, body, _account, spec.Kind == FeedKind.Containers ? GetDatabase(spec.Database) : 0, container, pathCount);
        FeedSubmit submit;
        if (spec.Kind == FeedKind.ReadMany)
        {
            NativeFeedAbi.InitReadMany(out var request);
            if (request.Size != sizeof(NativeFeedAbi.ReadManyRequest) || request.Version != FeedReadManyRequestVersion) throw new InvalidOperationException("Incompatible read-many request ABI.");
            request.Operation = op;
            SetSelection(arena, ref request, spec.Selection);
            submit = (nint q, nint c, out int s) => NativeFeedAbi.OpenReadMany(_driver, ref request, q, c, out s);
        }
        else
        {
            NativeFeedAbi.InitCursor(out var request);
            if (request.Size != sizeof(NativeFeedAbi.CursorRequest) || request.Version != FeedCursorRequestVersion) throw new InvalidOperationException("Incompatible cursor request ABI.");
            request.Operation = op;
            if (spec.Kind == FeedKind.Change)
            {
                request.ChangeMode = (uint)spec.Mode;
                request.StartFrom = spec.Start.Kind;
                request.StartTime = Optional(arena, spec.Start.Timestamp);
            }
            submit = (nint q, nint c, out int s) => NativeFeedAbi.Open(_driver, ref request, q, c, out s);
        }
        var queue = FeedQueue(true);
        return queue.Submit<IFeedCursor>(budget.Guard(submit), p =>
        {
            var completion = (NativeFeedAbi.CursorCompletion*)p;
            NativeFeedDecoder.Metadata(completion->Common, _queue.Verbosity);
            if (completion->Result != 1) throw new FormatException("Expected opened cursor.");
            var cursor = new NativeFeedCursor(this, queue, spec);
            lock (_feedLock)
            {
                ObjectDisposedException.ThrowIf(_feedsClosed, this);
                cursor.Handle = NativeFeedAbi.TakeCursor(p);
                if (cursor.Handle == 0) throw new FormatException("Opened completion has no cursor.");
                try { _feedCursors.Add(cursor); }
                catch { cursor.FreeHandle(); throw; }
            }
            return cursor;
        });
    }

    internal static NativeMethods.OperationRequest BuildFeedOperation(NativeArena arena, FeedRequest spec, byte[] body, nint account, nint database, nint container, int pathCount)
    {
        var op = new NativeMethods.OperationRequest
        {
            Kind = spec.Kind == FeedKind.ReadMany ? 0 : (int)spec.Kind,
            Container = spec.Management ? 0 : container,
            Account = spec.Kind is FeedKind.Databases or FeedKind.Offers ? account : 0,
            Database = spec.Kind == FeedKind.Containers ? database : 0,
            MaxItemCount = spec.Size == 0 ? -1 : spec.Size,
            MaxFanOut = spec.FanOut,
            SessionToken = Optional(arena, spec.Session),
            ContinuationToken = Optional(arena, spec.Token),
            PopulateIndexMetrics = Flag(spec.IndexMetrics),
            PopulateQueryMetrics = Flag(spec.QueryMetrics),
        };
        if (body != null)
        {
            op.Body = (nint)arena.Bytes(body);
            op.BodyLength = (nuint)body.Length;
        }
        if (spec.Scope?.IsKey == true)
        {
            SetFeedKey(arena, ref op, spec.Scope.Key);
            if (op.PartitionKeyLength > (nuint)pathCount) throw new ArgumentException("Feed scope exceeds the container's partition key path count.");
        }
        else if (spec.Scope?.Range is CosmosFeedRange range)
        {
            var bounds = (NativeFeedAbi.Range*)arena.Alloc(sizeof(NativeFeedAbi.Range));
            bounds->Min = Bound(arena, range.MinInclusive);
            bounds->Max = Bound(arena, range.MaxExclusive);
            op.FeedRange = (nint)bounds;
        }
        arena.SetOptions(ref op, spec.Operation);
        if (spec.Plan != CosmosQueryPlanMode.Default)
        {
            if (op.Options == 0)
            {
                var options = (NativeMethods.OperationOptions*)arena.Alloc(sizeof(NativeMethods.OperationOptions));
                *options = NativeMethods.OperationOptionsDefault();
                op.Options = (nint)options;
            }
            ((NativeMethods.OperationOptions*)op.Options)->QueryPlanMode = (int)spec.Plan;
        }
        return op;
    }

    private static View Optional(NativeArena arena, string text) => string.IsNullOrEmpty(text) ? default : arena.String(text);
    private static View Bound(NativeArena arena, string text) => text.Length == 0 ? new View { Data = (nint)arena.Alloc(1) } : arena.String(text);
    private static sbyte Flag(bool? value) => (sbyte)(value == null ? 0 : value.Value ? 2 : 1);

    internal static void ValidateFeedKey(CosmosPartitionKey key)
    {
        using var arena = new NativeArena();
        NativeMethods.OperationRequest request = default;
        SetFeedKey(arena, ref request, key);
    }

    private static void SetFeedKey(NativeArena arena, ref NativeMethods.OperationRequest op, CosmosPartitionKey key)
    {
        ArgumentNullException.ThrowIfNull(key);
        arena.SetPartitionKey(ref op, key);
        if (op.PartitionKeyComponents == 0 || op.PartitionKeyLength is < 1 or > 3)
            throw new ArgumentException("A feed partition key must have one to three components.", nameof(key));
    }

    private static void SetSelection(NativeArena arena, ref NativeFeedAbi.ReadManyRequest request, CosmosReadManySelection selection)
    {
        request.Selection = selection.Partitions ? 2u : 1u;
        request.Filter = Optional(arena, selection.Filter);
        var ids = (NativeFeedAbi.Identity*)arena.Alloc(checked(sizeof(NativeFeedAbi.Identity) * selection.Identities.Length));
        for (int i = 0; i < selection.Identities.Length; i++)
        {
            CosmosItemIdentity item = selection.Identities[i];
            NativeMethods.OperationRequest key = default;
            SetFeedKey(arena, ref key, item.PartitionKey);
            ids[i] = new NativeFeedAbi.Identity { Components = key.PartitionKeyComponents, Count = key.PartitionKeyLength, Id = Optional(arena, item.Id) };
        }
        request.Identities = (nint)ids;
        request.IdentityCount = (nuint)selection.Identities.Length;
        if (selection.Parameters.Length == 0) return;
        var parameters = (NativeFeedAbi.Parameter*)arena.Alloc(checked(sizeof(NativeFeedAbi.Parameter) * selection.Parameters.Length));
        for (int i = 0; i < selection.Parameters.Length; i++)
        {
            CosmosQuery.Parameter p = selection.Parameters[i];
            parameters[i] = new NativeFeedAbi.Parameter { Name = arena.String(p.Name), Value = arena.String(p.Value.GetRawText()) };
        }
        request.Parameters = (nint)parameters;
        request.ParameterCount = (nuint)selection.Parameters.Length;
    }

    private sealed class NativeFeedCursor(NativeCosmosClient owner, NativeFeedQueue queue, FeedRequest spec) : IFeedCursor
    {
        internal nint Handle;
        private string _continuation;

        public Task<NativeFeedPage> NextAsync() => NextAsync(null);
        public Task<NativeFeedPage> NextAsync(NativeFeedBudget budget)
        {
            FeedSubmit next = (nint _, nint cookie, out int status) => NativeFeedAbi.Next(Handle, cookie, out status);
            return queue.Submit(budget?.Guard(next) ?? next, CopyPage);
        }

        private NativeFeedPage CopyPage(nint p)
        {
            var page = NativeFeedDecoder.Page(p, spec.Envelope, spec.Kind == FeedKind.Change, owner._queue.Verbosity);
            _continuation = page.Metadata.ServiceContinuation;
            return page;
        }

        public Task<string> CheckpointAsync() => CheckpointAsync(null);
        public Task<string> CheckpointAsync(NativeFeedBudget budget)
        {
            if (spec.Management) return Task.FromResult(_continuation ?? string.Empty);
            FeedSubmit checkpoint = (nint _, nint cookie, out int status) => NativeFeedAbi.Checkpoint(Handle, cookie, out status);
            return queue.Submit(budget?.Guard(checkpoint) ?? checkpoint, p =>
            {
                var c = (NativeFeedAbi.CursorCompletion*)p;
                NativeFeedDecoder.Metadata(c->Common, owner._queue.Verbosity);
                return c->Result == 3 ? NativeFeedDecoder.Text(c->Checkpoint) : throw new FormatException("Expected cursor checkpoint.");
            });
        }

        internal void FreeHandle()
        {
            nint handle = Interlocked.Exchange(ref Handle, 0);
            if (handle != 0) NativeFeedAbi.FreeCursor(handle);
        }

        public void Dispose()
        {
            lock (owner._feedLock)
            {
                owner._feedCursors.Remove(this);
                FreeHandle();
            }
        }
    }
}

internal static class NativeFeedScope
{
    internal static int PathCount(BinaryData definition)
    {
        using JsonDocument doc = JsonDocument.Parse(definition.ToMemory());
        JsonElement pk = doc.RootElement.GetProperty("partitionKey");
        int count = pk.GetProperty("paths").GetArrayLength();
        string kind = pk.GetProperty("kind").GetString();
        int version = pk.TryGetProperty("version", out JsonElement v) ? v.GetInt32() : 1;
        if (count < 1 || version is not (1 or 2) || !(kind == "Hash" && count == 1 || kind == "MultiHash" && version == 2))
            throw new FormatException("Unsupported feed partition key definition.");
        return count;
    }

    // Throughput discovery supplies its own outer budget for a management (offer) cursor.
    internal static Task<(IFeedCursor Cursor, CosmosFeedMetadata Setup)> OpenAsync(NativeCosmosClient client, FeedRequest spec, byte[] body, CancellationToken token) =>
        OpenAsync(client, spec, body, new NativeFeedBudget(token));

    internal static async Task<(IFeedCursor Cursor, CosmosFeedMetadata Setup)> OpenAsync(NativeCosmosClient client, FeedRequest spec, byte[] body, NativeFeedBudget budget)
    {
        nint container = 0;
        CosmosFeedMetadata setup = null;
        try
        {
            int paths = 0;
            if (!spec.Management)
            {
                container = await client.ResolveFeedContainerAsync(spec.Database, spec.Container, budget).ConfigureAwait(false);
                budget.Check();
                if (spec.Scope?.IsKey == true)
                {
                    var result = await client.ReadFeedDefinitionAsync(container, budget).ConfigureAwait(false);
                    setup = result.Metadata;
                    budget.Check();
                    paths = PathCount(result.Body);
                }
            }
            budget.Check();
            return (await client.OpenFeedAsync(spec, body, container, paths, budget).ConfigureAwait(false), setup);
        }
        catch (Exception ex)
        {
            IncludeSetup(ex, setup);
            throw;
        }
        finally { if (container != 0) NativeMethods.ContainerRefFree(container); }
    }

    internal static void IncludeSetup(Exception ex, CosmosFeedMetadata setup)
    {
        if (setup == null) return;
        if (ex.Data[nameof(CosmosFeedMetadata)] is CosmosFeedMetadata m) m.IncludeSetup(setup);
        else ex.Data[nameof(CosmosFeedMetadata)] = setup;
    }
}