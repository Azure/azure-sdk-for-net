// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Azure.Compute.Batch.Tests.Infrastructure;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Compute.Batch.Tests.Integration
{
    public class BatchSharedKeyIntegrationTests : BatchLiveTestBase
    {
        public BatchSharedKeyIntegrationTests(bool isAsync) : base(isAsync)
        {
            SanitizedHeaders.Add("ocp-date");
        }

        [RecordedTest]
        public async Task SharedKeyPostWithBodyCreatesPool()
        {
            BatchClient client = CreateBatchClient(TestAuthMethods.NamedKey);
            string poolId = Recording.GenerateId("shared-key-body-", 64);
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            bool created = false;
            try
            {
                BatchPoolCreateOptions options = PoolOptions(poolId);
                options.Metadata.Add(new BatchMetadataItem("authentication-test", "shared-key-post-body"));
                Response response = await client.CreatePoolAsync(options, cancellationToken: timeout.Token);
                created = true;
                Assert.AreEqual(201, response.Status);

                BatchPool pool = (await client.GetPoolAsync(poolId, cancellationToken: timeout.Token)).Value;
                Assert.AreEqual(poolId, pool.Id);
                Assert.AreEqual("shared-key-post-body", pool.Metadata.Single(item => item.Name == "authentication-test").Value);
                Assert.AreEqual(0, pool.CurrentDedicatedNodes);
                Assert.AreEqual(0, pool.CurrentLowPriorityNodes);
            }
            finally
            {
                if (created)
                {
                    using var cleanupTimeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
                    await client.DeletePoolAsync(WaitUntil.Completed, poolId, cancellationToken: cleanupTimeout.Token);
                }
            }
        }

        [RecordedTest]
        public async Task SharedKeyEmptyPostEnablesJob()
        {
            BatchClient client = CreateBatchClient(TestAuthMethods.NamedKey);
            string poolId = Recording.GenerateId("shared-key-empty-pool-", 64);
            string jobId = Recording.GenerateId("shared-key-empty-job-", 64);
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            bool poolCreated = false;
            bool jobCreated = false;
            try
            {
                await client.CreatePoolAsync(PoolOptions(poolId), cancellationToken: timeout.Token);
                poolCreated = true;
                Response response = await client.CreateJobAsync(
                    new BatchJobCreateOptions(jobId, new BatchPoolInfo { PoolId = poolId }),
                    cancellationToken: timeout.Token);
                jobCreated = true;
                Assert.AreEqual(201, response.Status);

                DisableJobOperation disabled = await client.DisableJobAsync(
                    WaitUntil.Completed, jobId, new BatchJobDisableOptions(DisableBatchJobOption.Requeue),
                    cancellationToken: timeout.Token);
                Assert.AreEqual(BatchJobState.Disabled, disabled.Value.State);

                EnableJobOperation enabled = await client.EnableJobAsync(
                    WaitUntil.Completed, jobId, cancellationToken: timeout.Token);
                Assert.IsTrue(enabled.HasCompleted);
                Assert.IsFalse(enabled.GetRawResponse().IsError);
                Assert.AreEqual(BatchJobState.Active, enabled.Value.State);
                Assert.AreEqual(BatchJobState.Active, (await client.GetJobAsync(jobId, cancellationToken: timeout.Token)).Value.State);
            }
            finally
            {
                try
                {
                    if (jobCreated)
                    {
                        using var cleanupTimeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
                        await client.DeleteJobAsync(WaitUntil.Completed, jobId, force: true, cancellationToken: cleanupTimeout.Token);
                    }
                }
                finally
                {
                    if (poolCreated)
                    {
                        using var cleanupTimeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
                        await client.DeletePoolAsync(WaitUntil.Completed, poolId, cancellationToken: cleanupTimeout.Token);
                    }
                }
            }
        }

        [RecordedTest]
        public async Task SharedKeyEmptyDeleteDeletesJobAndPool([Values(false, true)] bool useHttpClientTransport)
        {
            // HttpClientTransport is exercised explicitly because HttpClient on .NET Framework sends
            // "Content-Length: 0" for bodyless DELETE requests while the default HttpWebRequestTransport omits it.
            BatchClient client = CreateSharedKeyClient(useHttpClientTransport);
            string poolId = Recording.GenerateId("shared-key-delete-pool-", 64);
            string jobId = Recording.GenerateId("shared-key-delete-job-", 64);
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(10));
            bool poolCreated = false;
            bool jobCreated = false;
            try
            {
                await client.CreatePoolAsync(PoolOptions(poolId), cancellationToken: timeout.Token);
                poolCreated = true;
                await client.CreateJobAsync(
                    new BatchJobCreateOptions(jobId, new BatchPoolInfo { PoolId = poolId }),
                    cancellationToken: timeout.Token);
                jobCreated = true;

                DeleteJobOperation deleteJob = await client.DeleteJobAsync(WaitUntil.Started, jobId, cancellationToken: timeout.Token);
                Assert.AreEqual(202, deleteJob.GetRawResponse().Status);
                Assert.IsTrue((await deleteJob.WaitForCompletionAsync(timeout.Token)).Value);
                jobCreated = false;

                DeletePoolOperation deletePool = await client.DeletePoolAsync(WaitUntil.Started, poolId, cancellationToken: timeout.Token);
                Assert.AreEqual(202, deletePool.GetRawResponse().Status);
                Assert.IsTrue((await deletePool.WaitForCompletionAsync(timeout.Token)).Value);
                poolCreated = false;
            }
            finally
            {
                if (jobCreated || poolCreated)
                {
                    // Use Microsoft Entra ID so cleanup still succeeds if shared-key DELETE signing regresses.
                    BatchClient cleanupClient = CreateBatchClient();
                    using var cleanupTimeout = new CancellationTokenSource(TimeSpan.FromMinutes(10));
                    try
                    {
                        if (jobCreated)
                        {
                            await cleanupClient.DeleteJobAsync(WaitUntil.Completed, jobId, force: true, cancellationToken: cleanupTimeout.Token);
                        }
                    }
                    finally
                    {
                        if (poolCreated)
                        {
                            await cleanupClient.DeletePoolAsync(WaitUntil.Completed, poolId, cancellationToken: cleanupTimeout.Token);
                        }
                    }
                }
            }
        }

        private BatchClient CreateSharedKeyClient(bool useHttpClientTransport)
        {
            var options = new BatchClientOptions();
            if (useHttpClientTransport)
            {
                options.Transport = new HttpClientTransport();
            }

            var credential = new AzureNamedKeyCredential(TestEnvironment.BatchAccountName, TestEnvironment.BatchAccountKey);
            return InstrumentClient(new BatchClient(new Uri("https://" + TestEnvironment.BatchAccountURI), credential, InstrumentClientOptions(options)));
        }

        private static BatchPoolCreateOptions PoolOptions(string id) => new BatchPoolCreateOptions(id, "Standard_D2_v2")
        {
            VirtualMachineConfiguration = Batch2026FeatureTestData.Configuration(),
            TargetDedicatedNodes = 0,
            TargetLowPriorityNodes = 0
        };
    }
}
