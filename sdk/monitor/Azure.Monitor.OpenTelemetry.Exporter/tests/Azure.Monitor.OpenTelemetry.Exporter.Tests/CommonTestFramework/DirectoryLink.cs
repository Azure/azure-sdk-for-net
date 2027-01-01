// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Azure.Monitor.OpenTelemetry.Exporter.Tests.CommonTestFramework
{
    internal sealed class DirectoryLink : IDisposable
    {
        private readonly string _path;

        internal DirectoryLink(string path, string target)
        {
            _path = path;
            Directory.CreateDirectory(target);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
#if NET
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Directory.CreateSymbolicLink(path, target);
                return;
            }
#endif
            // Junctions, unlike Windows symbolic links, do not require developer mode or elevation.
            var start = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "cmd.exe"), "/d /c mklink /J \"%LINK_PATH%\" \"%LINK_TARGET%\"")
            {
                UseShellExecute = false,
                CreateNoWindow = true
            };
            start.EnvironmentVariables["LINK_PATH"] = path;
            start.EnvironmentVariables["LINK_TARGET"] = target;
            using var process = Process.Start(start)!;
            process.WaitForExit();
            if (process.ExitCode != 0)
            {
                throw new IOException($"Could not create test junction, exit code {process.ExitCode}.");
            }
        }

        public void Dispose() => Directory.Delete(_path);
    }
}
