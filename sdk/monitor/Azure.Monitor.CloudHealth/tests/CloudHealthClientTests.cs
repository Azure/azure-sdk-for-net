// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    [System.Diagnostics.CodeAnalysis.Experimental("SCME0002")]
    public class CloudHealthClientTests
    {
        private static readonly Uri Endpoint = new Uri("https://cloudhealth.example.com");

        [TestCase(0)]
        [TestCase(2)]
        public void InvalidServiceVersionThrowsArgumentOutOfRangeException(int version)
        {
            ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => new CloudHealthClientOptions((CloudHealthClientOptions.ServiceVersion)version));

            Assert.That(exception.ParamName, Is.EqualTo("version"));
        }

        [Test]
        public void CanConstructWithCredential()
        {
            var client = new CloudHealthClient(Endpoint, new MockCredential());

            Assert.That(client.Pipeline, Is.Not.Null);
        }

        [Test]
        public void CanConstructFromConfiguration()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["CloudHealth:Endpoint"] = Endpoint.ToString()
                })
                .Build();
            var settings = new CloudHealthClientSettings();
            settings.Bind(configuration.GetSection("CloudHealth"));
            settings.CredentialProvider = new MockCredential();

            var client = new CloudHealthClient(settings);

            Assert.That(client.Pipeline, Is.Not.Null);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task CanQueryHealthModel(bool isAsync)
        {
            var transport = MockTransport.FromMessageCallback(_ =>
            {
                var response = new MockResponse(200);
                response.SetContent("{\"rootEntityName\":\"root\",\"healthModelExists\":true,\"healthModelState\":\"Healthy\"}");
                return response;
            });
            CloudHealthClient client = CreateClient(transport);

            QueryEchoResult result = isAsync
                ? (await client.GetHealthModelClient().StatusAsync()).Value
                : client.GetHealthModelClient().Status().Value;

            Assert.That(result.RootEntityName, Is.EqualTo("root"));
            Assert.That(result.HasHealthModel, Is.True);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task CanIngestHealthReport(bool isAsync)
        {
            var transport = MockTransport.FromMessageCallback(_ =>
            {
                var response = new MockResponse(200);
                response.SetContent("{\"accepted\":true}");
                return response;
            });
            CloudHealthClient client = CreateClient(transport);
            var report = new HealthReportPayload("signal", HealthState.Healthy);

            IngestHealthReportResult result = isAsync
                ? (await client.GetHealthReportIngestionClient().IngestHealthReportAsync("entity", report)).Value
                : client.GetHealthReportIngestionClient().IngestHealthReport("entity", report).Value;

            Assert.That(result.IsAccepted, Is.True);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task HistoryAndDiagnosisFollowMultiplePages(bool isAsync)
        {
            var historyTransport = CreatePagedTransport("/healthStateHistory", out Func<int> getHistoryRequestCount);
            CloudHealthClient historyClient = CreateClient(historyTransport);
            int historyPageCount = 0;

            if (isAsync)
            {
                await foreach (Page<EntityHealthStatePeriod> _ in historyClient
                    .GetEntityHealthStateHistoryClient()
                    .GetAllAsync("entity")
                    .AsPages())
                {
                    historyPageCount++;
                }
            }
            else
            {
                foreach (Page<EntityHealthStatePeriod> _ in historyClient
                    .GetEntityHealthStateHistoryClient()
                    .GetAll("entity")
                    .AsPages())
                {
                    historyPageCount++;
                }
            }

            var diagnosisTransport = CreatePagedTransport("/diagnosis", out Func<int> getDiagnosisRequestCount);
            CloudHealthClient diagnosisClient = CreateClient(diagnosisTransport);
            int diagnosisPageCount = 0;

            if (isAsync)
            {
                await foreach (Page<EntityDiagnosisFragment> _ in diagnosisClient
                    .GetHealthEntityClient()
                    .GetDiagnosisAsync("entity", maxDepth: 1)
                    .AsPages())
                {
                    diagnosisPageCount++;
                }
            }
            else
            {
                foreach (Page<EntityDiagnosisFragment> _ in diagnosisClient
                    .GetHealthEntityClient()
                    .GetDiagnosis("entity", maxDepth: 1)
                    .AsPages())
                {
                    diagnosisPageCount++;
                }
            }

            Assert.That(historyPageCount, Is.EqualTo(2));
            Assert.That(getHistoryRequestCount(), Is.EqualTo(2));
            Assert.That(diagnosisPageCount, Is.EqualTo(2));
            Assert.That(getDiagnosisRequestCount(), Is.EqualTo(2));
        }

        private static CloudHealthClient CreateClient(HttpPipelineTransport transport)
        {
            return new CloudHealthClient(Endpoint, new MockCredential(), new CloudHealthClientOptions
            {
                Transport = transport
            });
        }

        private static MockTransport CreatePagedTransport(string path, out Func<int> getRequestCount)
        {
            int requestCount = 0;
            getRequestCount = () => requestCount;

            return MockTransport.FromMessageCallback(_ =>
            {
                requestCount++;
                var response = new MockResponse(200);
                response.SetContent(requestCount == 1
                    ? $"{{\"value\":[],\"nextLink\":\"{Endpoint}/api/entities/entity{path}?api-version=2026-10-01-preview&nextMarker=next\"}}"
                    : "{\"value\":[]}");
                return response;
            });
        }
    }
}
