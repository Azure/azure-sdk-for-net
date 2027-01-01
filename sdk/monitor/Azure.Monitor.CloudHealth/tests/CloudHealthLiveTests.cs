// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable SCME0002

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Core.TestFramework;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    [LiveOnly]
    public class CloudHealthLiveTests : RecordedTestBase<CloudHealthTestEnvironment>
    {
        public CloudHealthLiveTests(bool isAsync) : base(isAsync)
        {
            if (Mode != RecordedTestMode.Playback)
            {
                bool.TryParse(TestContext.Parameters["DisableBootstrapping"] ??
                    Environment.GetEnvironmentVariable("AZURE_DISABLE_BOOTSTRAPPING"), out bool disableBootstrapping);
                if (!disableBootstrapping)
                {
                    throw new InvalidOperationException(
                        "Set AZURE_DISABLE_BOOTSTRAPPING=true to keep these tests read-only against an already-provisioned health model.");
                }
            }
        }

        [Test]
        public async Task GetStatusWithCodeBasedClient()
        {
            CloudHealthClient client = InstrumentClient(new CloudHealthClient(
                TestEnvironment.Endpoint,
                TestEnvironment.Credential,
                InstrumentClientOptions(new CloudHealthClientOptions(
                    CloudHealthClientOptions.ServiceVersion.V2026_10_01_Preview))));

            await AssertProvisionedModelStatusAsync(client);
        }

        [Test]
        public async Task GetStatusWithConfigurationBasedClient()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["CloudHealth:Endpoint"] = TestEnvironment.Endpoint.ToString(),
                    ["CloudHealth:Options:Version"] = "2026-10-01-preview"
                })
                .Build();
            var settings = new CloudHealthClientSettings();
            settings.Bind(configuration.GetSection("CloudHealth"));
            settings.CredentialProvider = TestEnvironment.Credential;
            settings.Options = InstrumentClientOptions(settings.Options);
            CloudHealthClient client = InstrumentClient(new CloudHealthClient(settings));

            await AssertProvisionedModelStatusAsync(client);
        }

        private static async Task AssertProvisionedModelStatusAsync(CloudHealthClient client)
        {
            Response<HealthModelStatus> response = await client.GetStatusAsync();

            Assert.That(response.GetRawResponse().Status, Is.EqualTo(200));
            Assert.That(response.Value.HasHealthModel, Is.True,
                "CLOUDHEALTH_ENDPOINT must identify an already-provisioned health model.");
            Assert.That(response.Value.RootEntityName, Is.Not.Null.And.Not.Empty);
            Assert.That(response.Value.HealthModelState, Is.Not.Null);
        }
    }
}
