// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Runtime.InteropServices;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.Diagnostics;
using Azure.Monitor.OpenTelemetry.Exporter.Internals.Platform;

namespace Azure.Monitor.OpenTelemetry.Exporter.Internals.PersistentStorage
{
    internal static class StorageHelper
    {
        internal static string GetStorageDirectory(IPlatform platform, string? configuredStorageDirectory, string instrumentationKey)
            => GetStorageDirectory(platform, configuredStorageDirectory, instrumentationKey, omitInstrumentationKey: false);

        internal static string GetStorageDirectory(IPlatform platform, string? configuredStorageDirectory, string instrumentationKey, bool omitInstrumentationKey, string? subDirectoryOverride = null)
        {
            // get root directory
            var rootDirectory = configuredStorageDirectory
                ?? GetDefaultStorageDirectory(platform)
                ?? throw new InvalidOperationException("Unable to determine offline storage directory.");

            // get unique sub directory
            var userName = platform.GetEnvironmentUserName();

            // The override stands in for the application identity only. User name and
            // instrumentation key stay in the seed so that sharing is opt-in per application,
            // never across users or resources.
            var applicationIdentity = string.IsNullOrWhiteSpace(subDirectoryOverride)
                ? $"{platform.GetCurrentProcessName()};{platform.GetApplicationBaseDirectory()}"
                : subDirectoryOverride;

            // The caller decides, never the value: a configured connection string can legitimately
            // trim to an empty key, and inferring from that would move an existing directory and
            // strand the backlog inside it.
            string seed = omitInstrumentationKey
                ? $"{userName};{applicationIdentity}"
                : $"{instrumentationKey};{userName};{applicationIdentity}";

            string subDirectory = HashHelper.GetSHA256Hash(seed);

            return Path.Combine(rootDirectory, subDirectory);
        }

        internal static string? GetDefaultStorageDirectory(IPlatform platform)
        {
            string? dirPath;

            if (platform.IsOSPlatform(OSPlatform.Windows))
            {
                if (TryCreateTelemetryDirectory(platform: platform, path: platform.GetEnvironmentVariable(EnvironmentVariableConstants.LOCALAPPDATA), createdDirectoryPath: out dirPath)
                    || TryCreateTelemetryDirectory(platform: platform, path: platform.GetEnvironmentVariable(EnvironmentVariableConstants.TEMP), createdDirectoryPath: out dirPath))
                {
                    return dirPath;
                }
            }
            else
            {
                if (TryCreateTelemetryDirectory(platform: platform, path: platform.GetEnvironmentVariable(EnvironmentVariableConstants.TMPDIR), createdDirectoryPath: out dirPath)
                    || TryCreateTelemetryDirectory(platform: platform, path: "/var/tmp/", createdDirectoryPath: out dirPath)
                    || TryCreateTelemetryDirectory(platform: platform, path: "/tmp/", createdDirectoryPath: out dirPath))
                {
                    return dirPath;
                }
            }

            return null;
        }

        // Check parents first. Inspecting just the leaf would already have followed any
        // redirected parent, even if the leaf does not yet exist.
        internal static void ValidateDirectory(string path, Action<string>? createDirectory = null)
        {
            var fullPath = Path.GetFullPath(path);
            var root = Path.GetPathRoot(fullPath)!;
            int end = root.Length;
            while (true)
            {
                string current = fullPath.Substring(0, end);
                FileAttributes attributes;
                try
                {
                    attributes = File.GetAttributes(current);
                }
                catch (IOException ex) when (createDirectory != null && end > root.Length && (ex is FileNotFoundException || ex is DirectoryNotFoundException))
                {
                    createDirectory(current);
                    attributes = File.GetAttributes(current);
                }

                if ((attributes & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.Directory)
                {
                    throw new IOException("Offline storage requires a directory without symbolic links or reparse points.");
                }

                if (end == fullPath.Length)
                {
                    return;
                }

                end = fullPath.IndexOf(Path.DirectorySeparatorChar, end + 1);
                if (end < 0)
                {
                    end = fullPath.Length;
                }
            }
        }

        internal static void CreatePrivateDirectory(string path)
        {
#if NET
            if (!OperatingSystem.IsWindows())
            {
                Directory.CreateDirectory(path, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
                return;
            }
#endif
            Directory.CreateDirectory(path);
        }

        internal static bool IsUsableDirectory(string path)
        {
            try
            {
                ValidateDirectory(path);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is System.Security.SecurityException)
            {
                AzureMonitorExporterEventSource.Log.ErrorCreatingStorageFolder(path, ex);
                return false;
            }
        }

        internal static bool IsRegularFile(string path)
        {
            var info = new FileInfo(path);
            return info.Exists && (info.Attributes & FileAttributes.ReparsePoint) == 0;
        }

        /// <summary>
        /// Creates directory for storing telemetry.
        /// </summary>
        /// <param name="platform">Platform abstraction.</param>
        /// <param name="path">Base directory.</param>
        /// <param name="createdDirectoryPath">Full directory.</param>
        /// <returns><see langword= "true"/> if directory is created.</returns>
        private static bool TryCreateTelemetryDirectory(IPlatform platform, string? path, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? createdDirectoryPath)
        {
            createdDirectoryPath = null;
            if (path == null)
            {
                return false;
            }

            // these names need to be separate to use the correct OS specific DirectorySeparatorChar.
            try
            {
                createdDirectoryPath = Path.Combine(path, "Microsoft", "AzureMonitor");
                platform.CreateDirectory(createdDirectoryPath);
                return true;
            }
            catch (Exception ex)
            {
                AzureMonitorExporterEventSource.Log.ErrorCreatingStorageFolder(path, ex);
                return false;
            }
        }
    }
}
