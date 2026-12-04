// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Compute.Batch.Tests.UnitTests
{
    public class BatchCompatibilityTests
    {
        [TestCase("9223372036854775807", "J")]
        [TestCase("\"9223372036854775807\"", "J")]
        [TestCase("9223372036854775807", "W")]
        [TestCase("\"9223372036854775807\"", "W")]
        public void DiskIopsAcceptsBothEncodings(string token, string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var statistics = ModelReaderWriter.Read<BatchPoolResourceStatistics>(
                BinaryData.FromString($"{{\"diskReadIOps\":{token},\"diskWriteIOps\":{token}}}"), options);
            Assert.AreEqual(long.MaxValue, statistics.DiskReadIops);
            Assert.AreEqual(long.MaxValue, statistics.DiskWriteIops);
            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(statistics, options));
            Assert.AreEqual(JsonValueKind.Number, document.RootElement.GetProperty("diskReadIOps").ValueKind);
            Assert.AreEqual(long.MaxValue, document.RootElement.GetProperty("diskWriteIOps").GetInt64());
        }

        [TestCase("\"not-a-number\"", typeof(FormatException))]
        [TestCase("\"9223372036854775808\"", typeof(OverflowException))]
        [TestCase("true", typeof(InvalidOperationException))]
        public void DiskIopsRejectsInvalidValues(string token, Type exceptionType)
        {
            Assert.That(() => ModelReaderWriter.Read<BatchPoolResourceStatistics>(
                BinaryData.FromString($"{{\"diskReadIOps\":{token}}}")), Throws.TypeOf(exceptionType));
        }

        [TestCase("J")]
        [TestCase("W")]
        public void LegacyStatisticsRoundTrips(string format)
        {
            var time = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
            BatchPoolUsageStatistics usage = ComputeBatchModelFactory.BatchPoolUsageStatistics(time, time.AddHours(1), TimeSpan.FromHours(2));
            BatchPoolStatistics statistics = ComputeBatchModelFactory.BatchPoolStatistics(
                new Uri("https://example.com/stats"), time, time.AddHours(1), usage, null);
            var options = new ModelReaderWriterOptions(format);
            BinaryData data = ModelReaderWriter.Write(statistics, options);
            using JsonDocument document = JsonDocument.Parse(data);
            Assert.AreEqual("PT2H", document.RootElement.GetProperty("usageStats").GetProperty("dedicatedCoreTime").GetString());
            BatchPoolStatistics restored = ModelReaderWriter.Read<BatchPoolStatistics>(data, options);
            Assert.AreEqual(TimeSpan.FromHours(2), restored.UsageStatistics.DedicatedCoreTime);
            Assert.AreEqual(time, restored.UsageStatistics.StartTime);
            Assert.IsNull(restored.ResourceStatistics);
            Assert.IsNull(ModelReaderWriter.Read<BatchPoolStatistics>(BinaryData.FromString("{}"), options).UsageStatistics);
            Assert.AreEqual(TimeSpan.FromHours(2), ModelReaderWriter.Read<BatchPoolUsageStatistics>(
                ModelReaderWriter.Write(usage, options, AzureComputeBatchContext.Default), options, AzureComputeBatchContext.Default).DedicatedCoreTime);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task LegacyUsageMetricsPagesAndForwardsParameters(bool isAsync, bool protocol)
        {
            const string first = """
                {"value":[{"poolId":"first","startTime":"2026-01-01T00:00:00Z","endTime":"2026-01-01T01:00:00Z","vmSize":"Standard_D2","totalCoreHours":2}],"odata.nextLink":"/poolusagemetrics?skiptoken=next&api-version=2025-06-01"}
                """;
            const string second = """
                {"value":[{"poolId":"second","startTime":"2026-01-01T00:00:00Z","endTime":"2026-01-01T01:00:00Z","vmSize":"Standard_D2","totalCoreHours":3}]}
                """;
            var transport = new MockTransport(new MockResponse(200).SetContent(first), new MockResponse(200).SetContent(second));
            var client = Client(transport);
            var time = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
            var ids = new List<string>();
            if (protocol)
            {
                var context = new RequestContext();
                if (isAsync)
                {
                    await foreach (BinaryData item in client.GetPoolUsageMetricsAsync(TimeSpan.FromSeconds(20), time, 2, time, time.AddHours(1), "poolId eq 'first'", context))
                    {
                        ids.Add(ModelReaderWriter.Read<BatchPoolUsageMetrics>(item).PoolId);
                    }
                }
                else
                {
                    foreach (BinaryData item in client.GetPoolUsageMetrics(TimeSpan.FromSeconds(20), time, 2, time, time.AddHours(1), "poolId eq 'first'", context))
                    {
                        ids.Add(ModelReaderWriter.Read<BatchPoolUsageMetrics>(item).PoolId);
                    }
                }
            }
            else if (isAsync)
            {
                await foreach (BatchPoolUsageMetrics item in client.GetPoolUsageMetricsAsync(TimeSpan.FromSeconds(20), time, 2, time, time.AddHours(1), "poolId eq 'first'"))
                {
                    ids.Add(item.PoolId);
                }
            }
            else
            {
                ids.AddRange(client.GetPoolUsageMetrics(TimeSpan.FromSeconds(20), time, 2, time, time.AddHours(1), "poolId eq 'first'").Select(item => item.PoolId));
            }
            CollectionAssert.AreEqual(new[] { "first", "second" }, ids);
            Assert.AreEqual(2, transport.Requests.Count);
            string query = Uri.UnescapeDataString(transport.Requests[0].Uri.ToUri().Query);
            StringAssert.Contains("api-version=2025-06-01", query);
            StringAssert.Contains("timeOut=20", query);
            StringAssert.Contains("maxresults=2", query);
            StringAssert.Contains("startTime=2026-01-01T00:00:00", query);
            StringAssert.Contains("endtime=2026-01-01T01:00:00", query);
            StringAssert.Contains("$filter=poolId eq 'first'", query);
            Assert.IsTrue(transport.Requests[0].Headers.TryGetValue("ocp-date", out _));
            StringAssert.Contains("skiptoken=next", transport.Requests[1].Uri.ToUri().Query);
        }

        [Test]
        public void UsageMetricsRejectsUnsupportedServiceVersionWithoutRequests()
        {
            var transport = new MockTransport();
            var client = Client(transport, BatchClientOptions.ServiceVersion.V2026_10_01);
            Assert.Throws<NotSupportedException>(() => client.GetPoolUsageMetrics());
            Assert.Throws<NotSupportedException>(() => client.GetPoolUsageMetricsAsync());
            Assert.Throws<NotSupportedException>(() => client.GetPoolUsageMetrics(null, null, null, null, null, null, new RequestContext()));
            Assert.Throws<NotSupportedException>(() => client.GetPoolUsageMetricsAsync(null, null, null, null, null, null, new RequestContext()));
            Assert.IsEmpty(transport.Requests);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void UsageMetricsPreservesErrors(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(403).SetContent("""{"code":"Forbidden","message":{"value":"denied"}}"""));
            BatchClient client = Client(transport);
            if (isAsync)
            {
                Assert.ThrowsAsync<RequestFailedException>(async () =>
                {
                    await foreach (BatchPoolUsageMetrics item in client.GetPoolUsageMetricsAsync())
                    {
                        Assert.Fail("Unexpected result");
                    }
                });
            }
            else
            {
                Assert.Throws<RequestFailedException>(() => client.GetPoolUsageMetrics().ToArray());
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void UsageMetricsHonorsCancellation(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent("""{"value":[]}"""));
            using var source = new CancellationTokenSource();
            source.Cancel();
            if (isAsync)
            {
                Assert.ThrowsAsync<OperationCanceledException>(async () =>
                {
                    await foreach (BatchPoolUsageMetrics item in Client(transport).GetPoolUsageMetricsAsync(cancellationToken: source.Token))
                    {
                        Assert.Fail("Unexpected result");
                    }
                });
            }
            else
            {
                Assert.That(() => Client(transport).GetPoolUsageMetrics(cancellationToken: source.Token).ToArray(),
                    Throws.InstanceOf<OperationCanceledException>());
            }
            Assert.IsEmpty(transport.Requests);
        }

        private static BatchClient Client(MockTransport transport, BatchClientOptions.ServiceVersion version = BatchClientOptions.ServiceVersion.V2025_06_01)
        {
            var options = new BatchClientOptions(version) { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new BatchClient(new Uri("https://example.com"), new AzureNamedKeyCredential("account", Convert.ToBase64String(new byte[32])), options);
        }
    }
}
