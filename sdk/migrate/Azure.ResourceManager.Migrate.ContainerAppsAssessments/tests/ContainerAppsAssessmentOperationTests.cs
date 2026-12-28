// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.ContainerAppsAssessments.Tests
{
    public class ContainerAppsAssessmentOperationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private static readonly ResourceIdentifier AssessmentId =
            ContainerAppsAssessmentResource.CreateResourceIdentifier(SubscriptionId, "group", "project", "assessment");

        [TestCase(false)]
        [TestCase(true)]
        public async Task AssessmentLifecyclePreservesPathsAndRequestBody(bool isAsync)
        {
            string assessment = "{\"id\":\"" + AssessmentId + "\",\"name\":\"assessment\"," +
                "\"type\":\"Microsoft.Migrate/assessmentProjects/containerAppsAssessments\"," +
                "\"properties\":{\"provisioningState\":\"Succeeded\"}}";
            var transport = new MockTransport(
                new MockResponse(201).SetContent(assessment),
                new MockResponse(200).SetContent(assessment),
                new MockResponse(204));
            ArmClient client = CreateClient(transport);
            ContainerAppsAssessmentCollection assessments = client.GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group")).GetContainerAppsAssessments("project");
            var data = new ContainerAppsAssessmentData
            {
                Properties = new ContainerAppsAssessmentProperties
                {
                    Settings = new ContainerAppsAssessmentSettings(
                        ContainerAppsWorkloadProfileSku.Consumption, ContainerAppsWorkloadProfileType.Consumption)
                    {
                        AzureLocation = AzureLocation.EastUS,
                        Currency = AzureCurrency.Usd,
                        SavingsSettings = new ContainerAppsAssessmentSavingsSettings
                        {
                            SavingsOption = ContainerAppsAssessmentSavingsOption.RI1Year
                        }
                    }
                }
            };

            var operation = isAsync
                ? await assessments.CreateOrUpdateAsync(WaitUntil.Completed, "assessment", data)
                : assessments.CreateOrUpdate(WaitUntil.Completed, "assessment", data);
            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Id, Is.EqualTo(AssessmentId));
            var fetched = isAsync ? await operation.Value.GetAsync() : operation.Value.Get();
            Assert.That(fetched.Value.Data.Properties.ProvisioningState,
                Is.EqualTo(ContainerAppsAssessmentProvisioningState.Succeeded));
            var deletion = isAsync
                ? await operation.Value.DeleteAsync(WaitUntil.Completed)
                : operation.Value.Delete(WaitUntil.Completed);
            Assert.That(deletion.HasCompleted, Is.True);
            Assert.That(transport.Requests.Select(request => request.Method),
                Is.EqualTo(new[] { RequestMethod.Put, RequestMethod.Get, RequestMethod.Delete }));
            foreach (var request in transport.Requests)
            {
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(AssessmentId.ToString()));
                Assert.That(request.Uri.ToUri().Query, Is.EqualTo("?api-version=2025-09-09-preview"));
            }
            using var stream = new MemoryStream();
            transport.Requests[0].Content.WriteTo(stream, default);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            JsonElement settings = body.RootElement.GetProperty("properties").GetProperty("settings");
            Assert.That(settings.GetProperty("azureLocation").GetString(), Is.EqualTo("eastus"));
            Assert.That(settings.GetProperty("currency").GetString(), Is.EqualTo("USD"));
            Assert.That(settings.GetProperty("savingsSettings").GetProperty("savingsOptions").GetString(), Is.EqualTo("RI1Year"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task CostDetailsFollowRelativeNextLink(bool isAsync)
        {
            var transport = new MockTransport(
                new MockResponse(200).SetContent("{\"value\":[],\"nextLink\":\"/next?$skiptoken=second\"}"),
                new MockResponse(200).SetContent("{\"value\":[{\"id\":\"" + AssessmentId +
                    "/costDetails/one\",\"name\":\"one\",\"type\":\"Microsoft.Migrate/assessmentProjects/containerAppsAssessments/costDetails\"," +
                    "\"properties\":{\"containerAppId\":\"" + AssessmentId + "\"}}]}"));
            ContainerAppsAssessmentResource resource = CreateClient(transport).GetContainerAppsAssessmentResource(AssessmentId);
            if (isAsync)
            {
                int count = 0;
                await foreach (ContainerAppsCostDetail detail in resource.GetContainerAppsCostDetailsAsync())
                {
                    Assert.That(detail.Properties.ContainerAppId, Is.EqualTo(AssessmentId));
                    count++;
                }
                Assert.That(count, Is.EqualTo(1));
            }
            else
            {
                Assert.That(resource.GetContainerAppsCostDetails().Single().Properties.ContainerAppId,
                    Is.EqualTo(AssessmentId));
            }
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(AssessmentId + "/costDetails"));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo("/next"));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("$skiptoken=second"));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("api-version=2025-09-09-preview"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ReportDownloadPollsLocationAndDeserializesResult(bool isAsync)
        {
            var transport = new MockTransport(
                new MockResponse(202).AddHeader("Location", "https://management.azure.com/reportOperation"),
                new MockResponse(200).SetContent(
                    "{\"assessmentReportUrl\":\"https://example.com/report.csv?token=example\",\"expirationTime\":\"2026-01-01T00:00:00Z\"}"));
            ContainerAppsAssessmentResource resource = CreateClient(transport).GetContainerAppsAssessmentResource(AssessmentId);
            var operation = isAsync
                ? await resource.GetReportDownloadUriAsync(WaitUntil.Completed)
                : resource.GetReportDownloadUri(WaitUntil.Completed);

            Assert.That(operation.Value.AssessmentReportUri,
                Is.EqualTo(new Uri("https://example.com/report.csv?token=example")));
            Assert.That(operation.Value.ExpiresOn,
                Is.EqualTo(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(AssessmentId + "/downloadUrl"));
            Assert.That(transport.Requests[1].Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo("/reportOperation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public Task FailedGetSurfacesRequestFailedException(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(403).SetContent(
                "{\"error\":{\"code\":\"AuthorizationFailed\",\"message\":\"test error\"}}"));
            var resource = CreateClient(transport).GetContainerAppsAssessmentResource(AssessmentId);
            RequestFailedException exception;
            if (isAsync)
            {
                exception = Assert.ThrowsAsync<RequestFailedException>(async () => await resource.GetAsync());
            }
            else
            {
                exception = Assert.Throws<RequestFailedException>(() => resource.Get());
            }
            Assert.That(exception.Status, Is.EqualTo(403));
            Assert.That(transport.Requests, Has.Count.EqualTo(1));
            return Task.CompletedTask;
        }

        [Test]
        public void CancelledGetHonorsCancellation()
        {
            var transport = MockTransport.FromMessageCallback(message =>
            {
                message.CancellationToken.ThrowIfCancellationRequested();
                return new MockResponse(200);
            });
            var resource = CreateClient(transport).GetContainerAppsAssessmentResource(AssessmentId);
            using var cancellation = new CancellationTokenSource();
            cancellation.Cancel();
            Assert.Catch<OperationCanceledException>(() => resource.Get(cancellation.Token));
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }
    }
}
