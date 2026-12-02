// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    public class CloudHealthClientTests
    {
        private static readonly Uri s_endpoint = new Uri("https://example.data.cloudhealth.azure.com/healthmodels/test-model");

        [TestCase(0)]
        [TestCase(123)]
        public void UnsupportedServiceVersionsAreArgumentErrors(int version)
        {
            var serviceVersion = (CloudHealthClientOptions.ServiceVersion)version;

            ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
                () => new CloudHealthClientOptions(serviceVersion));

            Assert.Multiple(() =>
            {
                Assert.That(exception.ParamName, Is.EqualTo("version"));
                Assert.That(exception.ActualValue, Is.EqualTo(serviceVersion));
            });
        }

        [Test]
        public void ExplicitServiceVersionSelectsTheSupportedApiVersion()
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(
                """{"rootEntityName":"actual-root","healthModelExists":true,"healthModelState":"Healthy"}"""));
            var options = new CloudHealthClientOptions(CloudHealthClientOptions.ServiceVersion.V2026_10_01_Preview)
            {
                Transport = transport
            };
            var client = new CloudHealthClient(s_endpoint, new MockCredential(), options);

            Response<QueryEchoResult> response = client.GetHealthModelClient().Status();

            Assert.Multiple(() =>
            {
                Assert.That(response.GetRawResponse().Status, Is.EqualTo(200));
                Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo(
                    s_endpoint.AbsoluteUri + "/api?api-version=2026-10-01-preview"));
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task StatusUsesModelEndpointAndAuthenticationScope(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(200).SetContent(
                """{"rootEntityName":"actual-root","healthModelExists":true,"healthModelState":"Recovering"}"""));
            string[] requestedScopes = null;
            var credential = new MockCredential
            {
                GetTokenCallback = (context, _) => requestedScopes = context.Scopes
            };
            var client = CreateClient(transport, credential);

            Response<QueryEchoResult> response = isAsync
                ? await client.GetHealthModelClient().StatusAsync()
                : client.GetHealthModelClient().Status();

            transport.SingleRequest.Headers.TryGetValue("Authorization", out string authorization);
            Assert.Multiple(() =>
            {
                Assert.That(response.Value.RootEntityName, Is.EqualTo("actual-root"));
                Assert.That(response.Value.HealthModelExists, Is.True);
                Assert.That(response.Value.HealthModelState?.ToString(), Is.EqualTo("Recovering"));
                Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
                Assert.That(transport.SingleRequest.Uri.ToString(), Is.EqualTo(
                    s_endpoint.AbsoluteUri + "/api?api-version=2026-10-01-preview"));
                Assert.That(requestedScopes, Is.EqualTo(new[] { "https://data.cloudhealth.azure.com/.default" }));
                Assert.That(authorization, Does.StartWith("Bearer "));
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task HealthReportSerializesTheSubmittedObservation(bool isAsync)
        {
            byte[] requestBody = null;
            var transport = new MockTransport(request =>
            {
                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, CancellationToken.None);
                requestBody = stream.ToArray();
                return new MockResponse(200).SetContent("""{"accepted":true}""");
            });
            var client = CreateClient(transport);
            var observation = new HealthReportPayload("external-check", new HealthState("Maintenance"))
            {
                Value = 1.5,
                ExpiresInMinutes = 15,
                AdditionalContext = "Scheduled maintenance"
            };

            Response<IngestHealthReportResult> response = isAsync
                ? await client.GetHealthReportIngestionClient().IngestHealthReportAsync("root-entity", observation)
                : client.GetHealthReportIngestionClient().IngestHealthReport("root-entity", observation);

            using JsonDocument document = JsonDocument.Parse(requestBody);
            JsonElement body = document.RootElement;
            Assert.Multiple(() =>
            {
                Assert.That(response.Value.Accepted, Is.True);
                Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Post));
                Assert.That(new Uri(transport.SingleRequest.Uri.ToString()).AbsolutePath,
                    Is.EqualTo("/healthmodels/test-model/api/entities/root-entity/healthReports"));
                Assert.That(body.GetProperty("signalName").GetString(), Is.EqualTo("external-check"));
                Assert.That(body.GetProperty("healthState").GetString(), Is.EqualTo("Maintenance"));
                Assert.That(body.GetProperty("value").GetDouble(), Is.EqualTo(1.5));
                Assert.That(body.GetProperty("expiresInMinutes").GetInt32(), Is.EqualTo(15));
                Assert.That(body.GetProperty("additionalContext").GetString(), Is.EqualTo("Scheduled maintenance"));
            });
        }

        [TestCase(false, 400, "InvalidRequest")]
        [TestCase(true, 400, "InvalidRequest")]
        [TestCase(false, 403, "AuthorizationFailed")]
        [TestCase(true, 403, "AuthorizationFailed")]
        public void ServiceErrorsRetainStatusAndErrorCode(bool isAsync, int status, string errorCode)
        {
            var transport = new MockTransport(new MockResponse(status).SetContent(
                $$$"""{"error":{"code":"{{{errorCode}}}","message":"The request could not be completed."}}"""));
            var client = CreateClient(transport);

            RequestFailedException exception = isAsync
                ? Assert.ThrowsAsync<RequestFailedException>(async () => await client.GetHealthModelClient().StatusAsync())
                : Assert.Throws<RequestFailedException>(() => client.GetHealthModelClient().Status());

            Assert.Multiple(() =>
            {
                Assert.That(exception.Status, Is.EqualTo(status));
                Assert.That(exception.ErrorCode, Is.EqualTo(errorCode));
            });
        }

        private static CloudHealthClient CreateClient(MockTransport transport, TokenCredential credential = null)
        {
            var options = new CloudHealthClientOptions
            {
                Transport = transport
            };
            options.Retry.MaxRetries = 0;
            return new CloudHealthClient(s_endpoint, credential ?? new MockCredential(), options);
        }
    }
}
