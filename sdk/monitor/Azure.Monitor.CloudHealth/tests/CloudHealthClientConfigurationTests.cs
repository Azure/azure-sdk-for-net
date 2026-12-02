// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Azure.Core.TestFramework;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    [Experimental("SCME0002")]
    public class CloudHealthClientConfigurationTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public async Task BoundSettingsConfigureTheClientPipeline(bool isAsync)
        {
            const string endpoint = "https://example.data.cloudhealth.azure.com/healthmodels/configured-model";
            IConfigurationRoot configuration = new ConfigurationBuilder().AddInMemoryCollection(
                new Dictionary<string, string>
                {
                    ["CloudHealth:Endpoint"] = endpoint,
                    ["CloudHealth:Options:Diagnostics:ApplicationId"] = "cloudhealth-config-tests",
                    ["CloudHealth:Options:Retry:MaxRetries"] = "0"
                }).Build();
            var transport = new MockTransport(new MockResponse(200).SetContent(
                """{"rootEntityName":"configured-root","healthModelExists":true,"healthModelState":"Healthy"}"""));
            var settings = new CloudHealthClientSettings();
            settings.Bind(configuration.GetSection("CloudHealth"));
            settings.CredentialProvider = new MockCredential();
            settings.Options.Transport = transport;
            var client = new CloudHealthClient(settings);

            Response<QueryEchoResult> response = isAsync
                ? await client.GetHealthModelClient().StatusAsync()
                : client.GetHealthModelClient().Status();

            transport.SingleRequest.Headers.TryGetValue("User-Agent", out string userAgent);
            Assert.Multiple(() =>
            {
                Assert.That(response.Value.RootEntityName, Is.EqualTo("configured-root"));
                Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo(endpoint + "/api?api-version=2026-10-01-preview"));
                Assert.That(userAgent, Does.StartWith("cloudhealth-config-tests "));
            });
        }
    }
}
