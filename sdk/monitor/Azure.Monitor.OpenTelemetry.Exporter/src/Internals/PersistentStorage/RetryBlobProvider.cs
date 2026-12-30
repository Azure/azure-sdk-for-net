// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.Diagnostics;
using OpenTelemetry.PersistentStorage.Abstractions;
using OpenTelemetry.PersistentStorage.FileSystem;

namespace Azure.Monitor.OpenTelemetry.Exporter.Internals.PersistentStorage
{
    // FileBlobProvider starts a private timer that reopens the directory without checking it.
    // Keep FileBlob's atomic writes and leases, but run maintenance on the exporter's guarded drain.
    internal sealed class RetryBlobProvider : PersistentBlobProvider
    {
        internal const string TimestampFormat = "yyyy-MM-ddTHHmmss.fffffffZ";
        private readonly string _directory;
        private readonly long _maxSizeBytes;
        private long _sizeBytes;

        internal RetryBlobProvider(string directory, long maxSizeBytes)
        {
            _directory = Path.GetFullPath(directory);
            _maxSizeBytes = maxSizeBytes;
            StorageHelper.ValidateDirectory(_directory, StorageHelper.CreatePrivateDirectory);
            ScanDirectory(blobs: null);
        }

        internal bool IsUsable => StorageHelper.IsUsableDirectory(_directory);

        protected override IEnumerable<PersistentBlob> OnGetBlobs()
        {
            var blobs = new List<RetryBlob>();
            ScanDirectory(blobs);
            blobs.Sort((a, b) => string.CompareOrdinal(b.FullPath, a.FullPath));
            return blobs;
        }

        protected override bool OnTryGetBlob(out PersistentBlob blob)
        {
            blob = OnGetBlobs().FirstOrDefault()!;
            return blob != null;
        }

        protected override bool OnTryCreateBlob(byte[] buffer, out PersistentBlob blob)
            => OnTryCreateBlob(buffer.AsSpan(), 0, out blob);

        protected override bool OnTryCreateBlob(byte[] buffer, int leasePeriodMilliseconds, out PersistentBlob blob)
            => OnTryCreateBlob(buffer.AsSpan(), leasePeriodMilliseconds, out blob);

        protected override bool OnTryCreateBlob(ReadOnlySpan<byte> buffer, out PersistentBlob blob)
            => OnTryCreateBlob(buffer, 0, out blob);

        protected override bool OnTryCreateBlob(ReadOnlySpan<byte> buffer, int leasePeriodMilliseconds, out PersistentBlob blob)
        {
            blob = null!;
            if (Interlocked.Read(ref _sizeBytes) >= _maxSizeBytes)
            {
                return false;
            }

            var name = $"{DateTime.UtcNow.ToString(TimestampFormat, CultureInfo.InvariantCulture)}-{Guid.NewGuid():N}.blob";
            var file = new RetryBlob(this, Path.Combine(_directory, name));
            if (!file.TryWrite(buffer, leasePeriodMilliseconds))
            {
                return false;
            }

            blob = file;
            return true;
        }

        internal static bool TryGetCreationTime(string name, out DateTime created)
        {
            created = default;
            // Match the provider's exact timestamp, lowercase GUID and extension before
            // treating a file as telemetry, including when cleaning up expired files.
            int dash = name.LastIndexOf('-');
            return dash > 0 && name.EndsWith(".blob", StringComparison.Ordinal)
                && name.Length == dash + 1 + 32 + ".blob".Length
                && Guid.TryParseExact(name.Substring(dash + 1, 32), "N", out var id)
                && string.CompareOrdinal(name, dash + 1, id.ToString("N"), 0, 32) == 0
                && DateTime.TryParseExact(name.Substring(0, dash), TimestampFormat, CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out created);
        }

        private void ScanDirectory(List<RetryBlob>? blobs)
        {
            StorageHelper.ValidateDirectory(_directory);
            var now = DateTime.UtcNow;
            var retentionDeadline = now.AddDays(-2);
            var writeDeadline = now.AddMinutes(-1);
            long size = 0;
            foreach (var file in new DirectoryInfo(_directory).EnumerateFiles())
            {
                if ((file.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    continue;
                }

                bool temporary = file.Name.EndsWith(".tmp", StringComparison.Ordinal);
                var name = temporary ? Path.GetFileNameWithoutExtension(file.Name) : file.Name;
                if (blobs != null && TryGetCreationTime(name, out var created))
                {
                    if (created < (temporary ? writeDeadline : retentionDeadline))
                    {
                        StorageHelper.ValidateDirectory(_directory);
                        try
                        {
                            file.Delete();
                            continue;
                        }
                        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                        {
                            // One locked file must not prevent the rest of the backlog from draining.
                            AzureMonitorExporterEventSource.Log.DeletedFailed();
                        }
                    }
                    else if (!temporary)
                    {
                        blobs.Add(new RetryBlob(this, file.FullName));
                    }
                }

                size += file.Length;
            }

            Interlocked.Exchange(ref _sizeBytes, size);
        }

        private sealed class RetryBlob : FileBlob
        {
            private readonly RetryBlobProvider _owner;

            internal RetryBlob(RetryBlobProvider owner, string path) : base(path) => _owner = owner;

            private bool IsUsable => _owner.IsUsable && StorageHelper.IsRegularFile(FullPath);

            protected override bool OnTryWriteSpan(ReadOnlySpan<byte> buffer, int leasePeriodMilliseconds)
            {
                if (!_owner.IsUsable || !base.OnTryWriteSpan(buffer, leasePeriodMilliseconds))
                {
                    return false;
                }

                Interlocked.Add(ref _owner._sizeBytes, buffer.Length);
                return true;
            }

            protected override bool OnTryLease(int leasePeriodMilliseconds)
                => IsUsable && base.OnTryLease(leasePeriodMilliseconds);

            protected override bool OnTryRead(out byte[] buffer)
            {
                buffer = null!;
                return IsUsable && base.OnTryRead(out buffer!);
            }

            protected override bool OnTryDelete()
            {
                if (!_owner.IsUsable)
                {
                    return false;
                }

                var info = new FileInfo(FullPath);
                if (!info.Exists || (info.Attributes & FileAttributes.ReparsePoint) != 0)
                {
                    return false;
                }

                long size = info.Length;
                if (!base.OnTryDelete())
                {
                    return false;
                }

                Interlocked.Add(ref _owner._sizeBytes, -size);
                return true;
            }
        }
    }
}
