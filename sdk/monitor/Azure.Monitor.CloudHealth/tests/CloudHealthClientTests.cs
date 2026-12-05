// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    public class CloudHealthClientTests
    {
        private const string Endpoint = "https://cloudhealth.test";
        private const string ApiVersion = "2026-10-01-preview";

        [Test]
        public void DirectClientConstructionAuthenticatesAndDeserializesResponse()
        {
            var credential = new CapturingCredential();
            var transport = MockTransport.FromMessageCallback(message =>
            {
                Assert.That(message.Request.Uri.ToString(), Does.Contain($"api-version={ApiVersion}"));
                Assert.That(message.Request.Headers.TryGetValue("Authorization", out string authorization), Is.True);
                Assert.That(authorization, Does.StartWith("Bearer "));
                return JsonResponse("{\"rootEntityName\":\"root\",\"healthModelExists\":true,\"healthModelState\":\"Healthy\"}");
            });

            var client = new DataPlaneClient(new Uri(Endpoint), credential, new DataPlaneClientOptions { Transport = transport });
            Response<QueryEchoResult> response = client.GetHealthModelClient().Status();

            Assert.That(response.Value.RootEntityName, Is.EqualTo("root"));
            Assert.That(response.Value.HealthModelExists, Is.True);
            Assert.That(response.Value.HealthModelState.ToString(), Is.EqualTo("Healthy"));
            Assert.That(credential.Scopes, Is.EqualTo(new[] { "https://data.cloudhealth.azure.com/.default" }));
        }

#pragma warning disable SCME0002
        [Test]
        public void ConfigurationSettingsConstructClientWithConfiguredEndpointAndVersion()
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["CloudHealth:Endpoint"] = Endpoint,
                    ["CloudHealth:Options:Version"] = ApiVersion
                })
                .Build();
            var settings = new DataPlaneClientSettings();
            settings.Bind(configuration.GetSection("CloudHealth"));
            settings.CredentialProvider = new CapturingCredential();

            var transport = MockTransport.FromMessageCallback(message =>
            {
                Assert.That(message.Request.Uri.Host, Is.EqualTo("cloudhealth.test"));
                Assert.That(message.Request.Uri.ToString(), Does.Contain($"api-version={ApiVersion}"));
                return JsonResponse("{\"rootEntityName\":\"root\",\"healthModelExists\":false}");
            });
            settings.Options.Transport = transport;

            var client = new DataPlaneClient(settings);
            Response<QueryEchoResult> response = client.GetHealthModelClient().Status();

            Assert.That(response.Value.RootEntityName, Is.EqualTo("root"));
            Assert.That(response.Value.HealthModelExists, Is.False);
        }
#pragma warning restore SCME0002

        [Test]
        public async Task IngestHealthReportSerializesRequestAndDeserializesResponse()
        {
            string requestBody = null;
            var transport = MockTransport.FromMessageCallback(message =>
            {
                using var stream = new MemoryStream();
                message.Request.Content.WriteTo(stream, CancellationToken.None);
                requestBody = Encoding.UTF8.GetString(stream.ToArray());
                return JsonResponse("{\"accepted\":true}");
            });
            var client = new DataPlaneClient(new Uri(Endpoint), new CapturingCredential(), new DataPlaneClientOptions { Transport = transport });
            var body = new HealthReportPayload("cpu", HealthState.Healthy)
            {
                Value = 0.75,
                AdditionalContext = "unit test"
            };

            Response<IngestHealthReportResult> response = await client.GetHealthReportIngestionClient().IngestHealthReportAsync("server", body);

            Assert.That(requestBody, Does.Contain("\"signalName\":\"cpu\""));
            Assert.That(requestBody, Does.Contain("\"healthState\":\"Healthy\""));
            Assert.That(requestBody, Does.Contain("\"value\":0.75"));
            Assert.That(response.Value.Accepted, Is.True);
        }

        [Test]
        public void SyncHistoryAndDiagnosisResponsesFollowContinuationLinks()
        {
            int historyRequestCount = 0;
            var historyTransport = MockTransport.FromMessageCallback(_ =>
            {
                historyRequestCount++;
                return historyRequestCount == 1
                    ? JsonResponse($"{{\"value\":[{{\"occurredAt\":\"2026-01-01T00:00:00Z\",\"healthState\":\"Healthy\"}}],\"nextLink\":\"{Endpoint}/api/entities/node/signals/cpu/history?marker=next\"}}")
                    : JsonResponse("{\"value\":[{\"occurredAt\":\"2026-01-02T00:00:00Z\",\"healthState\":\"Degraded\"}]}");
            });
            var historyClient = new DataPlaneClient(new Uri(Endpoint), new CapturingCredential(), new DataPlaneClientOptions { Transport = historyTransport });

            List<SignalHistoryDataPoint> points = historyClient.GetSignalHistoryClient().GetAll("node", "cpu").ToList();

            Assert.That(historyRequestCount, Is.EqualTo(2));
            Assert.That(points.Select(point => point.HealthState.ToString()), Is.EqualTo(new[] { "Healthy", "Degraded" }));

            int diagnosisRequestCount = 0;
            var diagnosisTransport = MockTransport.FromMessageCallback(_ =>
            {
                diagnosisRequestCount++;
                return diagnosisRequestCount == 1
                    ? JsonResponse($"{{\"value\":[],\"nextLink\":\"{Endpoint}/api/entities/node/diagnosis?marker=next\"}}")
                    : JsonResponse("{\"value\":[]}");
            });
            var diagnosisClient = new DataPlaneClient(new Uri(Endpoint), new CapturingCredential(), new DataPlaneClientOptions { Transport = diagnosisTransport });

            var diagnosisPages = diagnosisClient.GetHealthEntityClient().GetDiagnosis("node").AsPages().ToList();

            Assert.That(diagnosisRequestCount, Is.EqualTo(2));
            Assert.That(diagnosisPages, Has.Count.EqualTo(2));
        }

        [Test]
        public async Task AsyncHistoryAndDiagnosisResponsesFollowContinuationLinks()
        {
            int historyRequestCount = 0;
            var historyTransport = MockTransport.FromMessageCallback(_ =>
            {
                historyRequestCount++;
                return historyRequestCount == 1
                    ? JsonResponse($"{{\"value\":[{{\"occurredAt\":\"2026-01-01T00:00:00Z\",\"healthState\":\"Healthy\"}}],\"nextLink\":\"{Endpoint}/api/entities/node/signals/cpu/history?marker=next\"}}")
                    : JsonResponse("{\"value\":[{\"occurredAt\":\"2026-01-02T00:00:00Z\",\"healthState\":\"Degraded\"}]}");
            });
            var historyClient = new DataPlaneClient(new Uri(Endpoint), new CapturingCredential(), new DataPlaneClientOptions { Transport = historyTransport });
            var points = new List<SignalHistoryDataPoint>();

            await foreach (SignalHistoryDataPoint point in historyClient.GetSignalHistoryClient().GetAllAsync("node", "cpu"))
            {
                points.Add(point);
            }

            Assert.That(historyRequestCount, Is.EqualTo(2));
            Assert.That(points.Select(point => point.HealthState.ToString()), Is.EqualTo(new[] { "Healthy", "Degraded" }));

            int diagnosisRequestCount = 0;
            var diagnosisTransport = MockTransport.FromMessageCallback(_ =>
            {
                diagnosisRequestCount++;
                return diagnosisRequestCount == 1
                    ? JsonResponse($"{{\"value\":[],\"nextLink\":\"{Endpoint}/api/entities/node/diagnosis?marker=next\"}}")
                    : JsonResponse("{\"value\":[]}");
            });
            var diagnosisClient = new DataPlaneClient(new Uri(Endpoint), new CapturingCredential(), new DataPlaneClientOptions { Transport = diagnosisTransport });
            var diagnosisPages = new List<Page<EntityDiagnosisFragment>>();

            await foreach (Page<EntityDiagnosisFragment> page in diagnosisClient.GetHealthEntityClient().GetDiagnosisAsync("node").AsPages())
            {
                diagnosisPages.Add(page);
            }

            Assert.That(diagnosisRequestCount, Is.EqualTo(2));
            Assert.That(diagnosisPages, Has.Count.EqualTo(2));
        }

        private static MockResponse JsonResponse(string content)
        {
            var response = new MockResponse(200);
            response.SetContent(content);
            return response;
        }

        private sealed class CapturingCredential : TokenCredential
        {
            public string[] Scopes { get; private set; }

            public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
            {
                Scopes = requestContext.Scopes.ToArray();
                return new AccessToken("unit-test-token", DateTimeOffset.UtcNow.AddHours(1));
            }

            public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken)
            {
                return new ValueTask<AccessToken>(GetToken(requestContext, cancellationToken));
            }
        }
    }
}
