// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Concurrent;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Threading.Tasks;
using Azure.Core.Diagnostics;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Storage.Files.DataLake.Tests
{
    public class DataLakeClientOptionsTests
    {
        [Test]
        public async Task RenameRedactsSourceSas(
            [Values] bool directory,
            [Values] bool useSasCredential,
            [Values] bool async)
        {
            const string signature = "SecretRenameSignature";
            const string sas = "sv=2025-01-05&sr=b&sp=rwdm&se=2030-01-01T00%3A00%3A00Z&sig=" + signature;
            var uri = new Uri("https://account.dfs.core.windows.net/filesystem/source" +
                (useSasCredential ? "" : "?" + sas));
            var transport = new MockTransport(new MockResponse(201));
            var options = new DataLakeClientOptions { Transport = transport };
            var messages = new ConcurrentQueue<string>();
            using var listener = new AzureEventSourceListener(
                (_, message) => messages.Enqueue(message),
                EventLevel.Informational);

            if (directory)
            {
                var client = useSasCredential
                    ? new DataLakeDirectoryClient(uri, new AzureSasCredential(sas), options)
                    : new DataLakeDirectoryClient(uri, options);
                if (async)
                {
                    await client.RenameAsync("destination");
                }
                else
                {
                    client.Rename("destination");
                }
            }
            else
            {
                var client = useSasCredential
                    ? new DataLakeFileClient(uri, new AzureSasCredential(sas), options)
                    : new DataLakeFileClient(uri, options);
                if (async)
                {
                    await client.RenameAsync("destination");
                }
                else
                {
                    client.Rename("destination");
                }
            }

            Assert.AreEqual(1, transport.Requests.Count);
            Assert.IsTrue(transport.Requests[0].Headers.TryGetValue("x-ms-rename-source", out string source));
            StringAssert.Contains("sig=" + signature, source);
            Assert.IsTrue(messages.Any(message => message.Contains("x-ms-rename-source:REDACTED")));
            Assert.IsTrue(messages.Any(message => message.Contains("https://account.dfs.core.windows.net/filesystem/destination?")));
            Assert.IsTrue(messages.Any(message => message.Contains("sig=REDACTED")));
            Assert.IsFalse(messages.Any(message => message.Contains(signature)));
        }

        [Test]
        public void TryGetServiceVersion_ParsesAllServiceVersions()
        {
            var serviceVersions = Enum.GetValues(typeof(DataLakeClientOptions.ServiceVersion))
                .Cast<DataLakeClientOptions.ServiceVersion>();

            foreach (DataLakeClientOptions.ServiceVersion expected in serviceVersions)
            {
                string versionString = expected.ToVersionString();

                bool parsed = DataLakeClientOptions.TryGetServiceVersion(versionString, out DataLakeClientOptions.ServiceVersion actual);

                Assert.IsTrue(parsed, $"TryGetServiceVersion failed to parse \"{versionString}\" for {expected}.");
                Assert.AreEqual(expected, actual, $"TryGetServiceVersion returned {actual} instead of {expected} for \"{versionString}\".");
            }
        }
    }
}
