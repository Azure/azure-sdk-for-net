// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Tracing;
using System.IO;
using System.Linq;
using System.Threading;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.ConnectionString;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.Diagnostics;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.NetworkSdkStats;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.PersistentStorage;
using OpenTelemetry;
using OpenTelemetry.PersistentStorage.Abstractions;
using OpenTelemetry.PersistentStorage.FileSystem;

namespace Azure.Monitor.OpenTelemetry.Exporter.Internals.MultiEndpoint
{
    /// <summary>
    /// Offline storage and back-off state, partitioned by route (ingestion endpoint and AAD flag). The
    /// directory is derived from the route, so a partition is only reopened when that route is used
    /// again. Instrumentation-key routes keep their existing directories, so older backlogs still drain.
    /// </summary>
    internal sealed class MultiEndpointStorage : IDisposable
    {
        /// <summary>Prefixed to an AAD route's endpoint before hashing it into a directory name.</summary>
        internal const string AadPartitionKeyPrefix = "aad|";
        /// <summary>
        /// Appended to the host's storage directory to form a sibling root with a separate quota.
        /// </summary>
        internal const string RootDirectorySuffix = ".endpoints";

        /// <summary>
        /// Bounds the number of endpoint partitions, each of which owns a directory, a drain timer,
        /// and a blob provider. A caller routing past this loses persistence for the excess
        /// endpoints rather than growing without limit.
        /// </summary>
        internal const int MaxEndpointPartitions = 64;

        /// <summary>
        /// One budget for every partition combined, not one each. A per-folder cap would multiply
        /// by the partition count and put the process's disk footprint at the mercy of how many
        /// regions it happens to route to.
        /// </summary>
        internal const long TotalStorageMaxSizeBytes = 104857600;

        /// <summary>
        /// How many blobs one write may consider evicting. Sized well above the largest batch the
        /// drain will re-persist, so a legitimate write is not refused for want of candidates.
        /// </summary>
        private const int MaxBlobsToEvict = 256;

        /// <summary>
        /// How stale the running size may get before it is re-derived from disk. Throttled for the
        /// whole store rather than per endpoint, so a fan-out across failing endpoints costs one
        /// walk instead of one each.
        /// </summary>
        private const long RecountIntervalMilliseconds = 30000;

        /// <summary>
        /// The staleness allowed before refusing a write or deleting anything. A drain removes blobs
        /// through the provider without telling this class, so the running total can read high by a
        /// whole backlog; refusing on that is a permanent drop and evicting on it takes another
        /// endpoint's telemetry to satisfy a shortfall that no longer exists.
        /// </summary>
        private const long EvictionRecountIntervalMilliseconds = 1000;

        private readonly ConcurrentDictionary<(string IngestionEndpoint, bool IsAad), EndpointStorage> _partitions = new();
        private readonly ApplicationInsightsRestClient _restClient;
        private readonly ApplicationInsightsRestClient? _aadRestClient;
        private readonly ConnectionVars _connectionVars;
        private readonly NetworkSdkStatsManager? _networkSdkStatsManager;
        private readonly string _rootDirectory;
        private readonly long _maxSizeBytes;
        private readonly object _createLock = new();
        private readonly object _evictLock = new();
        // Not disposed: a write in progress may still hold it when the store is disposed.
        private readonly ReaderWriterLockSlim _budgetLock = new();
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private long _currentSizeBytes;
        private long _lastRecountMilliseconds;
        private volatile bool _disposed;

        /// <remarks><paramref name="aadRestClient"/> is null without a credential; no AAD partition is then created.</remarks>
        internal MultiEndpointStorage(
            ApplicationInsightsRestClient restClient,
            ApplicationInsightsRestClient? aadRestClient,
            ConnectionVars connectionVars,
            string rootDirectory,
            long maxSizeBytes,
            NetworkSdkStatsManager? networkSdkStatsManager)
        {
            _restClient = restClient;
            _aadRestClient = aadRestClient;
            _connectionVars = connectionVars;
            _rootDirectory = Path.GetFullPath(rootDirectory);
            _maxSizeBytes = maxSizeBytes;
            _networkSdkStatsManager = networkSdkStatsManager;

            // A failure here only means the running total starts low; writes add to it and the next
            // successful recount corrects it.
            _currentSizeBytes = TryCalculateRootSize(out var size) ? size : 0;
        }

        internal IEnumerable<EndpointStorage> Partitions => _partitions.Values;

        internal ExportResult SaveTelemetry(EndpointStorage storage, byte[] content)
            => storage.BlobProvider.SaveTelemetry(content);

        /// <summary>
        /// Writes to the endpoint's partition, evicting oldest-first across every partition when the
        /// write does not fit.
        /// </summary>
        /// <remarks>
        /// Eviction only runs when the shared budget is what is in the way, and only after the
        /// candidates have been shown to cover the shortfall. A write can also fail for reasons
        /// eviction cannot help with - a removed directory, a full disk, a denied ACL - and deleting
        /// the backlog for those destroys other endpoints' telemetry without saving this batch.
        /// </remarks>
        internal bool TryCreateBlobWithinBudget(PersistentBlobProvider inner, byte[] buffer, int leasePeriodMilliseconds, string requestingEndpoint, out PersistentBlob? blob)
        {
            blob = null;

            // No amount of eviction makes room for a payload larger than the whole budget.
            if (buffer.Length > _maxSizeBytes)
            {
                return false;
            }

            RecountIfStale(RecountIntervalMilliseconds);

            // Writes share the gate through completion, so a recount cannot discard bytes reserved
            // for a file that has not reached disk yet. Different partitions still write concurrently.
            _budgetLock.EnterReadLock();
            try
            {
                if (TryReserve(buffer.Length))
                {
                    return TryCreateBlob(inner, buffer, leasePeriodMilliseconds, out blob);
                }
            }
            finally
            {
                _budgetLock.ExitReadLock();
            }

            // Being over budget is the one moment the total has to be trusted, so re-derive it on a
            // much shorter leash before anything is refused or deleted on the strength of it.
            RecountIfStale(EvictionRecountIntervalMilliseconds);

            _budgetLock.EnterReadLock();
            try
            {
                if (TryReserve(buffer.Length))
                {
                    return TryCreateBlob(inner, buffer, leasePeriodMilliseconds, out blob);
                }

                var reserved = false;

                // Serialized: two writers selecting the same blob would both measure it, both see their
                // delete succeed - File.Delete does not fail on a file that is already gone - and both
                // credit its bytes back, leaving the total below what is actually on disk.
                lock (_evictLock)
                {
                    // Inside the lock: computed outside, another writer could take the room this
                    // measured, leaving the eviction below paid for and the write still refused.
                    var shortfall = Interlocked.Read(ref _currentSizeBytes) + buffer.Length - _maxSizeBytes;
                    var candidates = SelectOldest(MaxBlobsToEvict);

                    long evictable = 0;
                    for (int i = 0; i < candidates.Count; i++)
                    {
                        evictable += FileLength(candidates[i].Path);
                    }

                    // Deleting everything on offer would still leave the write refused, so delete nothing.
                    if (evictable < shortfall)
                    {
                        return false;
                    }

                    for (int i = 0; i < candidates.Count && !reserved; i++)
                    {
                        // Checked before each delete, not after: room may have appeared while this writer
                        // waited for the lock, and evicting first would spend a blob to discover that.
                        reserved = TryReserve(buffer.Length);

                        if (!reserved)
                        {
                            TryEvict(candidates[i], requestingEndpoint);
                            reserved = TryReserve(buffer.Length);
                        }
                    }
                }

                // Outside the eviction lock: the write is the slow part, and holding it here would
                // serialize every partition's failure path behind one disk write.
                return reserved && TryCreateBlob(inner, buffer, leasePeriodMilliseconds, out blob);
            }
            finally
            {
                _budgetLock.ExitReadLock();
            }
        }

        /// <summary>
        /// Claims the bytes before the write, so two callers cannot both see the same room and take
        /// it. Checking and then incrementing separately let concurrent exports exceed the shared
        /// budget by one payload each.
        /// </summary>
        private bool TryReserve(long length)
        {
            while (true)
            {
                var current = Interlocked.Read(ref _currentSizeBytes);

                if (current + length > _maxSizeBytes)
                {
                    return false;
                }

                if (Interlocked.CompareExchange(ref _currentSizeBytes, current + length, current) == current)
                {
                    return true;
                }
            }
        }

        private bool TryCreateBlob(PersistentBlobProvider inner, byte[] buffer, int leasePeriodMilliseconds, out PersistentBlob? blob)
        {
            var created = false;
            try
            {
                created = leasePeriodMilliseconds > 0
                    ? inner.TryCreateBlob(new ReadOnlySpan<byte>(buffer), leasePeriodMilliseconds, out blob)
                    : inner.TryCreateBlob(new ReadOnlySpan<byte>(buffer), out blob);

                return created;
            }
            finally
            {
                if (!created)
                {
                    // Give the reservation back; nothing was written.
                    Interlocked.Add(ref _currentSizeBytes, -buffer.Length);
                }
            }
        }

        /// <summary>
        /// Re-derives the running total from disk at most once per <see cref="RecountIntervalMilliseconds"/>.
        /// </summary>
        /// <remarks>
        /// The total drifts between recounts: retention deletes bypass it, drains remove blobs, and
        /// another process may share the root. That is the same tolerance <c>DirectorySizeTracker</c>
        /// documents for itself - a false positive costs one refused write that is retried, a false
        /// negative costs one blob of overshoot. Re-deriving is what keeps the drift bounded, and it
        /// is why a failed measurement is no longer a permanent bypass of the cap.
        /// </remarks>
        private void RecountIfStale(long maxAgeMilliseconds)
        {
            var now = _clock.ElapsedMilliseconds;
            var last = Interlocked.Read(ref _lastRecountMilliseconds);

            if (now - last < maxAgeMilliseconds)
            {
                return;
            }

            if (Interlocked.CompareExchange(ref _lastRecountMilliseconds, now, last) != last)
            {
                return;
            }

            _budgetLock.EnterWriteLock();
            try
            {
                if (TryCalculateRootSize(out var size))
                {
                    Interlocked.Exchange(ref _currentSizeBytes, size);
                }
            }
            finally
            {
                _budgetLock.ExitWriteLock();
            }
        }

        private bool TryCalculateRootSize(out long size)
        {
            size = 0;

            try
            {
                // Only blobs: a leased or half-written file is named .lock or .tmp, which eviction
                // cannot select. Counting bytes that cannot be reclaimed is what let a restart pin
                // the budget at zero headroom.
                foreach (var file in EnumeratePartitionBlobs())
                {
                    size += file.Length;
                }

                return true;
            }
            catch (Exception)
            {
                // Keep whatever total we already had rather than replacing it with a guess.
                return false;
            }
        }

        private IEnumerable<FileInfo> EnumeratePartitionBlobs(HashSet<string>? excluded = null)
        {
            // The root is created lazily. Partitions are exactly one level deep.
            try
            {
                StorageHelper.ValidateDirectory(_rootDirectory);
            }
            catch (IOException ex) when (ex is DirectoryNotFoundException || ex is FileNotFoundException)
            {
                yield break;
            }

            foreach (var directory in new DirectoryInfo(_rootDirectory).EnumerateDirectories())
            {
                if (excluded?.Contains(directory.Name) == true || !StorageHelper.IsUsableDirectory(directory.FullName))
                {
                    continue;
                }

                foreach (var file in directory.EnumerateFiles("*.blob"))
                {
                    if ((file.Attributes & FileAttributes.ReparsePoint) == 0 && RetryBlobProvider.TryGetCreationTime(file.Name, out _))
                    {
                        yield return file;
                    }
                }
            }
        }

        private static long FileLength(string path)
        {
            if (!StorageHelper.IsUsableDirectory(Path.GetDirectoryName(path)!))
            {
                return 0;
            }

            try
            {
                var info = new FileInfo(path);

                return info.Exists && (info.Attributes & FileAttributes.ReparsePoint) == 0 ? info.Length : 0;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        /// <summary>
        /// The globally oldest blobs across the whole root, in ascending age order.
        /// </summary>
        /// <remarks>
        /// Blob names are timestamp-prefixed and sort lexicographically, so oldest-first is a
        /// comparison on the file name and works across directories. Oldest-first is the half of an
        /// existing policy that was never implemented: the drain sends newest-first, which leaves the
        /// tail of a backlog to be reclaimed here or by the ingestion age limit.
        /// <para/>
        /// Directories with no open partition are included. Restricting eviction to partitions routed
        /// in this process meant a restart could leave the root over budget with nothing it was
        /// allowed to delete, so it deleted the telemetry the current run had just written instead.
        /// Those directories have no provider and therefore no size tracker to desynchronize, which
        /// is why deleting the file directly is correct for them and not for the rest.
        /// </remarks>
        private List<EvictionCandidate> SelectOldest(int count)
        {
            var candidates = new List<EvictionCandidate>(count);
            var openDirectoryNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var partition in _partitions.Values)
            {
                openDirectoryNames.Add(Path.GetFileName(partition.Directory));

                try
                {
                    foreach (var blob in partition.Inner.GetBlobs())
                    {
                        if (blob is FileBlob fileBlob)
                        {
                            Offer(candidates, count, new EvictionCandidate(Path.GetFileName(fileBlob.FullPath), fileBlob, fileBlob.FullPath));
                        }
                    }
                }
                catch (Exception)
                {
                    // Selection is best effort; a partition that cannot be enumerated is skipped and
                    // the shortfall check below decides whether the write can proceed.
                }
            }

            try
            {
                foreach (var file in EnumeratePartitionBlobs(openDirectoryNames))
                {
                    Offer(candidates, count, new EvictionCandidate(file.Name, blob: null, file.FullName));
                }
            }
            catch (Exception)
            {
                // As above: an unreadable root yields fewer candidates, not a forced eviction.
            }

            return candidates;
        }

        /// <summary>
        /// Keeps the list to the oldest <paramref name="count"/> entries, ascending. Bounded so a
        /// full root does not materialize thousands of entries to discard all but a few.
        /// </summary>
        private static void Offer(List<EvictionCandidate> candidates, int count, EvictionCandidate candidate)
        {
            if (candidates.Count == count && string.CompareOrdinal(candidate.Name, candidates[count - 1].Name) >= 0)
            {
                return;
            }

            var index = candidates.Count;
            while (index > 0 && string.CompareOrdinal(candidate.Name, candidates[index - 1].Name) < 0)
            {
                index--;
            }

            candidates.Insert(index, candidate);

            if (candidates.Count > count)
            {
                candidates.RemoveAt(candidates.Count - 1);
            }
        }

        private bool TryEvict(EvictionCandidate candidate, string requestingEndpoint)
        {
            // Measured before deletion because the length is unreadable afterwards.
            var length = FileLength(candidate.Path);
            if (length == 0)
            {
                return false;
            }

            if (candidate.Blob != null)
            {
                // Goes through the blob so the owning provider's size tracker is decremented too.
                if (!candidate.Blob.TryDelete())
                {
                    return false;
                }
            }
            else
            {
                try
                {
                    File.Delete(candidate.Path);
                }
                catch (Exception)
                {
                    return false;
                }
            }

            Interlocked.Add(ref _currentSizeBytes, -length);

            // Resolving the owner walks the partitions, so it waits until something is listening.
            if (AzureMonitorExporterEventSource.Log.IsEnabled(EventLevel.Warning, EventKeywords.All))
            {
                AzureMonitorExporterEventSource.Log.RoutedTelemetryEvicted(DescribeOwner(candidate.Path), length, requestingEndpoint);
            }

            return true;
        }

        /// <summary>
        /// Names the route that owned an evicted blob. The directory is a one-way hash, so a
        /// partition left by an earlier run can only be reported by its directory name.
        /// </summary>
        private string DescribeOwner(string path)
        {
            var directory = Path.GetDirectoryName(path);

            foreach (var partition in _partitions)
            {
                if (string.Equals(partition.Value.Directory, directory, StringComparison.Ordinal))
                {
                    return EndpointRouting.DescribeRoute(partition.Key.IngestionEndpoint, partition.Key.IsAad);
                }
            }

            return Path.GetFileName(directory) ?? path;
        }

        private readonly struct EvictionCandidate
        {
            internal EvictionCandidate(string name, PersistentBlob? blob, string path)
            {
                Name = name;
                Blob = blob;
                Path = path;
            }

            /// <summary>File name only: the timestamp prefix orders blobs across directories.</summary>
            internal string Name { get; }

            /// <summary>Set only when an open partition owns the blob.</summary>
            internal PersistentBlob? Blob { get; }

            internal string Path { get; }
        }

        /// <summary>
        /// Returns the partition for a route, creating it on first use. Returns
        /// <see langword="null"/> when the partition cannot be created, in which case the caller
        /// transmits without a persistence fallback.
        /// </summary>
        internal EndpointStorage? TryGet(string ingestionEndpoint, bool isAad = false)
        {
            // Checked first: Dispose empties the dictionary before tearing partitions down, so a
            // hit after this point cannot be on one that is already disposed.
            if (_disposed)
            {
                return null;
            }

            // Nothing could drain an AAD partition without a token, so one is never created.
            var restClient = isAad ? _aadRestClient : _restClient;
            if (restClient == null)
            {
                return null;
            }

            var key = (ingestionEndpoint, isAad);

            if (_partitions.TryGetValue(key, out var existing))
            {
                return existing;
            }

            lock (_createLock)
            {
                if (_partitions.TryGetValue(key, out existing))
                {
                    return existing;
                }

                var route = EndpointRouting.DescribeRoute(ingestionEndpoint, isAad);

                if (_disposed || _partitions.Count >= MaxEndpointPartitions)
                {
                    if (!_disposed)
                    {
                        AzureMonitorExporterEventSource.Log.MultiEndpointPartitionCapReached(route, MaxEndpointPartitions);
                    }

                    return null;
                }

                try
                {
                    var directory = Path.Combine(_rootDirectory, HashHelper.GetSHA256Hash(isAad ? AadPartitionKeyPrefix + ingestionEndpoint : ingestionEndpoint));

                    // A backstop only. The shared budget is enforced by BudgetedBlobProvider, which is
                    // the only handle handed out, because this cap cannot see across partitions.
                    var innerProvider = new RetryBlobProvider(directory, _maxSizeBytes);
                    var blobProvider = new BudgetedBlobProvider(this, innerProvider, route);
                    var trackUri = ApplicationInsightsRestClient.CreateTrackUri(ingestionEndpoint);
                    var transmissionStateManager = new TransmissionStateManager(route);

                    var created = new EndpointStorage(
                        directory,
                        innerProvider,
                        blobProvider,
                        transmissionStateManager,
                        new TransmitFromStorageHandler(restClient, blobProvider, transmissionStateManager, _connectionVars, isAad, _networkSdkStatsManager, directory, trackUri, route));

                    _partitions[key] = created;

                    AzureMonitorExporterEventSource.Log.InitializedPersistentStorage(_connectionVars.InstrumentationKey, directory);

                    // The directory is a one-way hash, so without this there is no way to tell which
                    // route a partition on disk belongs to.
                    AzureMonitorExporterEventSource.Log.MultiEndpointPartitionCreated(route, directory);

                    return created;
                }
                catch (Exception ex)
                {
                    AzureMonitorExporterEventSource.Log.FailedToInitializePersistentStorage(_connectionVars.InstrumentationKey, ex);

                    return null;
                }
            }
        }

        public void Dispose()
        {
            EndpointStorage[] partitions;

            lock (_createLock)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;

                // Removed before being disposed, so a concurrent caller cannot be handed one.
                partitions = new List<EndpointStorage>(_partitions.Values).ToArray();
                _partitions.Clear();
            }

            foreach (var partition in partitions)
            {
                partition.Dispose();
            }
        }

        internal sealed class EndpointStorage : IDisposable
        {
            internal EndpointStorage(
                string directory,
                RetryBlobProvider inner,
                PersistentBlobProvider blobProvider,
                TransmissionStateManager transmissionStateManager,
                TransmitFromStorageHandler transmitFromStorageHandler)
            {
                Directory = directory;
                Inner = inner;
                BlobProvider = blobProvider;
                TransmissionStateManager = transmissionStateManager;
                TransmitFromStorageHandler = transmitFromStorageHandler;
            }

            internal string Directory { get; }

            /// <summary>Eviction only, so that deletes reach the provider's own size tracker.</summary>
            internal RetryBlobProvider Inner { get; }

            internal PersistentBlobProvider BlobProvider { get; }

            internal TransmissionStateManager TransmissionStateManager { get; }

            internal TransmitFromStorageHandler TransmitFromStorageHandler { get; }

            public void Dispose()
            {
                TransmitFromStorageHandler.Dispose();
                TransmissionStateManager.Dispose();
            }
        }
    }
}
