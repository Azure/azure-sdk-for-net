// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable SCME0002

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Core.TestFramework;
using Azure.Core.Tests;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests
{
    public class CloudHealthClientTests
    {
        private static readonly Uri Endpoint = new Uri("https://cloudhealth.example.com");
        private static readonly DateTimeOffset StartsOn = new DateTimeOffset(2026, 10, 1, 0, 0, 0, TimeSpan.Zero);
        private static readonly DateTimeOffset EndsOn = StartsOn.AddDays(1);
        private const string ApiVersion = "2026-10-01-preview";
        private const string ApplicationId = "cloudhealth-tests";

        [TestCase(0)]
        [TestCase(2)]
        public void UnsupportedServiceVersionThrows(int version)
        {
            Assert.Throws<NotSupportedException>(
                () => new CloudHealthClientOptions((CloudHealthClientOptions.ServiceVersion)version));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task CanQueryHealthModel(bool isAsync)
        {
            using var listener = new ClientDiagnosticListener(typeof(CloudHealthClient).Namespace, asyncLocal: true);
            var transport = new MockTransport(CreateResponse(
                """{"rootEntityName":"root","healthModelExists":true,"healthModelState":"Healthy"}"""));
            CloudHealthClient client = CreateClient(transport);

            HealthModelStatus result = isAsync
                ? (await client.GetStatusAsync()).Value
                : client.GetStatus().Value;

            listener.AssertScope("CloudHealthClient.GetStatus",
                new KeyValuePair<string, string>("az.namespace", "Microsoft.CloudHealth"));
            Assert.That(result.RootEntityName, Is.EqualTo("root"));
            Assert.That(result.HasHealthModel, Is.True);
            Assert.That(result.HealthModelState, Is.EqualTo(CloudHealthState.Healthy));
            Assert.That(transport.SingleRequest.Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.SingleRequest.Uri.ToUri(), Is.EqualTo(new Uri(Endpoint, $"/api?api-version={ApiVersion}")));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task HealthAnalysisReadsResultsFromValue(bool isAsync)
        {
            var transport = new MockTransport(CreateResponse(
                """{"value":[{"lookback":"PT1H"},{"lookback":"P1D"}]}"""));
            CloudHealthClient client = CreateClient(transport);
            string[] lookbacks = { "PT1H", "P1D" };

            EntityHealthAnalysisQueryResult analysis = isAsync
                ? (await client.GetHealthAnalysisAsync("entity", lookbacks)).Value
                : client.GetHealthAnalysis("entity", lookbacks).Value;

            Assert.That(analysis.Results.Select(result => result.Lookback),
                Is.EqualTo(new[] { TimeSpan.FromHours(1), TimeSpan.FromDays(1) }));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task HealthStateHistoryFollowsContinuationLinks(bool isAsync, bool relativeLink)
        {
            const string path = "/api/entities/entity/healthStateHistory";
            string nextLink = CreateNextLink(path, relativeLink);
            var transport = new MockTransport(
                CreatePageResponse(
                    """[{"healthState":"Healthy","startAt":"2026-10-01T00:00:00Z","endAt":"2026-10-02T00:00:00Z"}]""",
                    nextLink),
                CreatePageResponse("""[{"healthState":"Unhealthy","startAt":"2026-10-02T00:00:00Z"}]"""));
            CloudHealthClient client = CreateClient(transport);
            Pageable<EntityHealthStatePeriod> history = client.GetHealthStateHistory(
                "entity", startsOn: StartsOn, endsOn: EndsOn, maxPageSize: 1);
            AsyncPageable<EntityHealthStatePeriod> asyncHistory = client.GetHealthStateHistoryAsync(
                "entity", startsOn: StartsOn, endsOn: EndsOn, maxPageSize: 1);

            Assert.That(transport.Requests, Is.Empty);
            List<Page<EntityHealthStatePeriod>> pages = await ReadPagesAsync(isAsync, history, asyncHistory);

            Assert.That(pages, Has.Count.EqualTo(2));
            Assert.That(pages[0].Values.Single().HealthState, Is.EqualTo(CloudHealthState.Healthy));
            Assert.That(pages[0].Values.Single().StartsOn, Is.EqualTo(StartsOn));
            Assert.That(pages[0].Values.Single().EndsOn, Is.EqualTo(EndsOn));
            Assert.That(pages[1].Values.Single().HealthState, Is.EqualTo(CloudHealthState.Unhealthy));
            Assert.That(pages[1].Values.Single().EndsOn, Is.Null);
            Assert.That(pages[0].ContinuationToken, Is.EqualTo(nextLink));
            Assert.That(pages[1].ContinuationToken, Is.Null);
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(path));
            Assert.That(transport.Requests[0].Uri.ToUri().Query, Does.Contain("maxpagesize=1"));
            Assert.That(transport.Requests[0].Uri.ToUri().Query, Does.Contain("startAt=").And.Contain("endAt="));
            Assert.That(transport.Requests[1].Uri.ToUri(), Is.EqualTo(new Uri(Endpoint, nextLink)));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task HealthStateHistoryFollowsAnEmptyPage(bool isAsync)
        {
            string nextLink = CreateNextLink("/api/entities/entity/healthStateHistory", relativeLink: true);
            var transport = new MockTransport(
                CreatePageResponse("[]", nextLink),
                CreatePageResponse("""[{"healthState":"Healthy"}]"""));
            CloudHealthClient client = CreateClient(transport);

            List<Page<EntityHealthStatePeriod>> pages = await ReadPagesAsync(
                isAsync, client.GetHealthStateHistory("entity"), client.GetHealthStateHistoryAsync("entity"));

            Assert.That(pages, Has.Count.EqualTo(2));
            Assert.That(pages[0].Values, Is.Empty);
            Assert.That(pages[1].Values.Single().HealthState, Is.EqualTo(CloudHealthState.Healthy));
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[1].Uri.ToUri(), Is.EqualTo(new Uri(Endpoint, nextLink)));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task DiagnosisFollowsContinuationLinks(bool isAsync)
        {
            string nextLink = CreateNextLink("/api/entities/entity/diagnosis", relativeLink: false) + "&maxDepth=1";
            var transport = new MockTransport(
                CreatePageResponse(
                    """
                    [{
                        "entityName":"entity",
                        "evidence":{
                            "healthState":"Unhealthy",
                            "outcome":"ContributingInputsAndAggregation",
                            "signals":[{
                                "kind":"Signal",
                                "healthState":"Healthy",
                                "history":{
                                    "status":"Available",
                                    "truncated":false,
                                    "value":[{"occurredAt":"2026-10-01T00:00:00Z","healthState":"Healthy","value":180.5}]
                                }
                            }]
                        }
                    }]
                    """,
                    nextLink),
                CreatePageResponse(
                    """[{"entityName":"dependency","parentEntityName":"entity","evidence":{"healthState":"Degraded","outcome":"ContributingInputsAndAggregation"}}]"""));
            CloudHealthClient client = CreateClient(transport);

            List<Page<EntityDiagnosisFragment>> pages = await ReadPagesAsync(
                isAsync,
                client.GetEntityDiagnosis("entity", maxDepth: 1, timestamp: EndsOn),
                client.GetEntityDiagnosisAsync("entity", maxDepth: 1, timestamp: EndsOn));

            Assert.That(pages, Has.Count.EqualTo(2));
            Assert.That(pages[0].Values.Single().EntityName, Is.EqualTo("entity"));
            Assert.That(pages[0].Values.Single().Evidence.HealthState, Is.EqualTo(CloudHealthState.Unhealthy));
            Assert.That(pages[0].Values.Single().Evidence.Outcome, Is.EqualTo(EntityDiagnosisOutcome.ContributingInputsAndAggregation));
            EntityDiagnosisSignalHistoryPoint entry = pages[0].Values.Single().Evidence.Signals.Single().History.Entries.Single();
            Assert.That(entry.OccurredOn, Is.EqualTo(StartsOn));
            Assert.That(entry.HealthState, Is.EqualTo(CloudHealthState.Healthy));
            Assert.That(entry.Value, Is.EqualTo(180.5));
            Assert.That(pages[1].Values.Single().EntityName, Is.EqualTo("dependency"));
            Assert.That(pages[1].Values.Single().ParentEntityName, Is.EqualTo("entity"));
            Assert.That(pages[1].Values.Single().Evidence.HealthState, Is.EqualTo(CloudHealthState.Degraded));
            Assert.That(pages[0].ContinuationToken, Is.EqualTo(nextLink));
            Assert.That(pages[1].ContinuationToken, Is.Null);
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Uri.ToUri().Query, Does.Contain("maxDepth=1").And.Contain("timestamp="));
            Assert.That(transport.Requests[1].Uri.ToUri(), Is.EqualTo(new Uri(nextLink)));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task SignalHistoryCanResumeFromContinuationToken(bool isAsync, bool relativeLink)
        {
            string nextLink = CreateNextLink("/api/entities/entity/signals/signal/history", relativeLink);
            var firstTransport = new MockTransport(CreatePageResponse(
                """[{"occurredAt":"2026-10-02T00:00:00Z","healthState":"Healthy","value":180.5}]""",
                nextLink));
            CloudHealthClient firstClient = CreateClient(firstTransport);
            Page<SignalHistoryDataPoint> firstPage = await ReadFirstPageAsync(
                isAsync,
                firstClient.GetSignalHistory("entity", "signal", StartsOn, EndsOn, maxPageSize: 1),
                firstClient.GetSignalHistoryAsync("entity", "signal", StartsOn, EndsOn, maxPageSize: 1));

            Assert.That(firstTransport.Requests, Has.Count.EqualTo(1));
            Assert.That(firstPage.Values.Single().Value, Is.EqualTo(180.5));
            Assert.That(firstPage.ContinuationToken, Is.EqualTo(nextLink));

            var resumedTransport = new MockTransport(CreatePageResponse(
                """[{"occurredAt":"2026-10-01T00:00:00Z","healthState":"Degraded","value":250,"additionalContext":"Earlier observation"}]"""));
            CloudHealthClient resumedClient = CreateClient(resumedTransport);
            List<Page<SignalHistoryDataPoint>> resumedPages = await ReadPagesAsync(
                isAsync,
                resumedClient.GetSignalHistory("entity", "signal", StartsOn, EndsOn, maxPageSize: 1),
                resumedClient.GetSignalHistoryAsync("entity", "signal", StartsOn, EndsOn, maxPageSize: 1),
                firstPage.ContinuationToken);

            Assert.That(resumedPages, Has.Count.EqualTo(1));
            SignalHistoryDataPoint point = resumedPages[0].Values.Single();
            Assert.That(point.OccurredOn, Is.EqualTo(StartsOn));
            Assert.That(point.HealthState, Is.EqualTo(CloudHealthState.Degraded));
            Assert.That(point.Value, Is.EqualTo(250));
            Assert.That(point.AdditionalContext, Is.EqualTo("Earlier observation"));
            Assert.That(resumedPages[0].ContinuationToken, Is.Null);
            Assert.That(resumedTransport.SingleRequest.Uri.ToUri(), Is.EqualTo(new Uri(Endpoint, nextLink)));
        }

        [TestCase(false, 429)]
        [TestCase(false, 503)]
        [TestCase(true, 429)]
        [TestCase(true, 503)]
        public async Task IngestionRetriesPreserveRepeatabilityHeadersAndBody(bool isAsync, int retryStatus)
        {
            var attempts = new List<(string RequestId, string FirstSent, string Body)>();
            var transport = MockTransport.FromMessageCallback(message =>
            {
                Request request = message.Request;
                Assert.That(request.Method, Is.EqualTo(RequestMethod.Post));
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo("/api/entities/entity/healthReports"));
                Assert.That(request.Headers.TryGetValue("Content-Type", out string contentType), Is.True);
                Assert.That(contentType, Is.EqualTo("application/json"));
                Assert.That(request.Headers.TryGetValue("Repeatability-Request-ID", out string requestId), Is.True);
                Assert.That(request.Headers.TryGetValue("Repeatability-First-Sent", out string firstSent), Is.True);
                using var stream = new MemoryStream();
                request.Content.WriteTo(stream, default);
                attempts.Add((requestId, firstSent, Encoding.UTF8.GetString(stream.ToArray())));

                MockResponse response = CreateResponse("""{"accepted":true}""", attempts.Count % 2 == 1 ? retryStatus : 200);
                response.AddHeader("Retry-After", "0");
                return response;
            });
            CloudHealthClient client = CreateClient(transport);
            var report = new HealthReport("signal", CloudHealthState.Healthy)
            {
                Value = 180.5,
                ExpiresInMinutes = 5,
                AdditionalContext = "Latency is below the degraded threshold."
            };
            DateTimeOffset earliestFirstSent = DateTimeOffset.UtcNow.AddSeconds(-1);

            for (int submission = 0; submission < 2; submission++)
            {
                IngestHealthReportResult result = isAsync
                    ? (await client.IngestHealthReportAsync("entity", report)).Value
                    : client.IngestHealthReport("entity", report).Value;

                Assert.That(result.IsAccepted, Is.True);
            }

            Assert.That(attempts, Has.Count.EqualTo(4));
            for (int index = 0; index < attempts.Count; index += 2)
            {
                Assert.That(Guid.TryParse(attempts[index].RequestId, out _), Is.True);
                Assert.That(DateTimeOffset.TryParseExact(
                    attempts[index].FirstSent, "r", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTimeOffset firstSent), Is.True);
                Assert.That(firstSent, Is.InRange(earliestFirstSent, DateTimeOffset.UtcNow));
                Assert.That(attempts[index + 1], Is.EqualTo(attempts[index]));
            }

            Assert.That(attempts[2].RequestId, Is.Not.EqualTo(attempts[0].RequestId));
            Assert.That(attempts.Select(attempt => attempt.Body), Is.All.EqualTo(attempts[0].Body));
            using var body = System.Text.Json.JsonDocument.Parse(attempts[0].Body);
            Assert.That(body.RootElement.GetProperty("signalName").GetString(), Is.EqualTo("signal"));
            Assert.That(body.RootElement.GetProperty("healthState").GetString(), Is.EqualTo("Healthy"));
            Assert.That(body.RootElement.GetProperty("value").GetDouble(), Is.EqualTo(180.5));
            Assert.That(body.RootElement.GetProperty("expiresInMinutes").GetInt32(), Is.EqualTo(5));
            Assert.That(body.RootElement.GetProperty("additionalContext").GetString(), Is.EqualTo(report.AdditionalContext));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ConfigurationAndDIUseTheSameRequestAndRetryOptionsAsCode(bool isAsync)
        {
            MockTransport codeTransport = CreateUnavailableTransport();
            CloudHealthClient codeClient = CreateClient(codeTransport);
            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["CloudHealth:Endpoint"] = Endpoint.ToString(),
                    ["CloudHealth:Options:Version"] = ApiVersion,
                    ["CloudHealth:Options:Diagnostics:ApplicationId"] = ApplicationId,
                    ["CloudHealth:Options:Retry:MaxRetries"] = "1",
                    ["CloudHealth:Options:Retry:Mode"] = "Fixed",
                    ["CloudHealth:Options:Retry:Delay"] = "00:00:00",
                    ["CloudHealth:Options:Retry:MaxDelay"] = "00:00:00"
                })
                .Build();
            MockTransport configurationTransport = CreateUnavailableTransport();
            var settings = new CloudHealthClientSettings();
            settings.Bind(configuration.GetSection("CloudHealth"));
            settings.CredentialProvider = new MockCredential();
            settings.Options.Transport = configurationTransport;
            var configurationClient = new CloudHealthClient(settings);

            MockTransport diTransport = CreateUnavailableTransport();
            var builder = new HostApplicationBuilder(new HostApplicationBuilderSettings { DisableDefaults = true });
            builder.Configuration.AddInMemoryCollection(configuration.AsEnumerable());
            builder.AddCloudHealthClient("CloudHealth", clientSettings =>
            {
                clientSettings.CredentialProvider = new MockCredential();
                clientSettings.Options.Transport = diTransport;
            });
            using IHost host = builder.Build();
            CloudHealthClient diClient = host.Services.GetRequiredService<CloudHealthClient>();
            Assert.That(host.Services.GetRequiredService<CloudHealthClient>(), Is.SameAs(diClient));

            foreach (CloudHealthClient client in new[] { codeClient, configurationClient, diClient })
            {
                RequestFailedException exception;
                if (isAsync)
                {
                    exception = Assert.ThrowsAsync<RequestFailedException>(async () => { await client.GetStatusAsync(); });
                }
                else
                {
                    exception = Assert.Throws<RequestFailedException>(() => client.GetStatus());
                }
                Assert.That(exception.Status, Is.EqualTo(503));
            }

            foreach (MockTransport transport in new[] { codeTransport, configurationTransport, diTransport })
            {
                Assert.That(transport.Requests, Has.Count.EqualTo(2));
                foreach (MockRequest request in transport.Requests)
                {
                    Assert.That(request.Method, Is.EqualTo(RequestMethod.Get));
                    Assert.That(request.Uri.ToUri(), Is.EqualTo(new Uri(Endpoint, $"/api?api-version={ApiVersion}")));
                    Assert.That(request.Headers.TryGetValue("Authorization", out string authorization), Is.True);
                    Assert.That(authorization, Is.EqualTo("Bearer TEST TOKEN https://data.cloudhealth.azure.com/.default"));
                    Assert.That(request.Headers.TryGetValue("User-Agent", out string userAgent), Is.True);
                    Assert.That(userAgent, Does.StartWith(ApplicationId + " "));
                }
            }
        }

        private static CloudHealthClient CreateClient(HttpPipelineTransport transport)
        {
            return new CloudHealthClient(Endpoint, new MockCredential(), new CloudHealthClientOptions(
                CloudHealthClientOptions.ServiceVersion.V2026_10_01_Preview)
            {
                Transport = transport,
                Retry =
                {
                    MaxRetries = 1,
                    Mode = RetryMode.Fixed,
                    Delay = TimeSpan.Zero,
                    MaxDelay = TimeSpan.Zero
                },
                Diagnostics = { ApplicationId = ApplicationId }
            });
        }

        private static MockTransport CreateUnavailableTransport()
        {
            return MockTransport.FromMessageCallback(_ => CreateResponse(
                """{"error":{"code":"ServiceUnavailable","message":"Try again later."}}""", 503));
        }

        private static MockResponse CreateResponse(string json, int status = 200)
        {
            var response = new MockResponse(status);
            response.SetContent(json);
            return response;
        }

        private static MockResponse CreatePageResponse(string values, string nextLink = null)
        {
            string continuation = nextLink == null ? "" : $",\"nextLink\":\"{nextLink}\"";
            return CreateResponse($"{{\"value\":{values}{continuation}}}");
        }

        private static string CreateNextLink(string path, bool relativeLink)
        {
            string authority = relativeLink ? "" : Endpoint.GetLeftPart(UriPartial.Authority);
            return $"{authority}{path}?api-version={ApiVersion}&nextMarker=opaque%2Bmarker%2F%3D";
        }

        private static async Task<Page<T>> ReadFirstPageAsync<T>(bool isAsync, Pageable<T> query, AsyncPageable<T> asyncQuery)
        {
            if (!isAsync)
            {
                return query.AsPages().First();
            }

            await using IAsyncEnumerator<Page<T>> pages = asyncQuery.AsPages().GetAsyncEnumerator();
            Assert.That(await pages.MoveNextAsync(), Is.True);
            return pages.Current;
        }

        private static async Task<List<Page<T>>> ReadPagesAsync<T>(
            bool isAsync, Pageable<T> query, AsyncPageable<T> asyncQuery, string continuationToken = null)
        {
            var pages = new List<Page<T>>();
            if (isAsync)
            {
                await foreach (Page<T> page in asyncQuery.AsPages(continuationToken))
                {
                    pages.Add(page);
                }
            }
            else
            {
                pages.AddRange(query.AsPages(continuationToken));
            }
            return pages;
        }
    }
}
