// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Migrate.SqlAssessments.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.SqlAssessments.Tests
{
    public class SqlAssessmentOperationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private static readonly ResourceIdentifier AssessmentId =
            SqlAssessmentV3Resource.CreateResourceIdentifier(SubscriptionId, "group", "project", "assessment");

        [TestCase(false)]
        [TestCase(true)]
        public async Task AssessmentLifecyclePreservesPathsAndRequestBody(bool isAsync)
        {
            string assessment = "{\"id\":\"" + AssessmentId + "\",\"name\":\"assessment\"," +
                "\"type\":\"Microsoft.Migrate/assessmentProjects/sqlAssessments\"," +
                "\"properties\":{\"provisioningState\":\"Succeeded\"}}";
            var transport = new MockTransport(
                new MockResponse(201).SetContent(assessment),
                new MockResponse(200).SetContent(assessment),
                new MockResponse(204));
            SqlAssessmentV3Collection assessments = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group")).GetSqlAssessmentV3s("project");
            var data = new SqlAssessmentV3Data
            {
                Properties = new SqlAssessmentV3Properties
                {
                    Settings = new SqlAssessmentSettings
                    {
                        AzureLocation = AzureLocation.EastUS,
                        Currency = SqlAssessmentCurrency.USD
                    }
                }
            };

            var operation = isAsync
                ? await assessments.CreateOrUpdateAsync(WaitUntil.Completed, "assessment", data)
                : assessments.CreateOrUpdate(WaitUntil.Completed, "assessment", data);
            Assert.That(operation.HasCompleted, Is.True);
            Assert.That(operation.Value.Id, Is.EqualTo(AssessmentId));
            var fetched = isAsync ? await operation.Value.GetAsync() : operation.Value.Get();
            Assert.That(fetched.Value.Data.Properties.ProvisioningState, Is.EqualTo(ProvisioningState.Succeeded));
            var deletion = isAsync
                ? await operation.Value.DeleteAsync(WaitUntil.Completed)
                : operation.Value.Delete(WaitUntil.Completed);
            Assert.That(deletion.HasCompleted, Is.True);
            Assert.That(transport.Requests.Select(request => request.Method),
                Is.EqualTo(new[] { RequestMethod.Put, RequestMethod.Get, RequestMethod.Delete }));
            foreach (var request in transport.Requests)
            {
                Assert.That(request.Uri.ToUri().AbsolutePath, Is.EqualTo(AssessmentId.ToString()));
                Assert.That(request.Uri.ToUri().Query, Is.EqualTo("?api-version=2024-03-03-preview"));
            }
            using var stream = new MemoryStream();
            transport.Requests[0].Content.WriteTo(stream, default);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            JsonElement settings = body.RootElement.GetProperty("properties").GetProperty("settings");
            Assert.That(settings.GetProperty("azureLocation").GetString(), Is.EqualTo("eastus"));
            Assert.That(settings.GetProperty("currency").GetString(), Is.EqualTo("USD"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task AssessmentsFollowRelativeNextLink(bool isAsync)
        {
            var transport = new MockTransport(
                new MockResponse(200).SetContent("{\"value\":[],\"nextLink\":\"/next?$skiptoken=second\"}"),
                new MockResponse(200).SetContent("{\"value\":[{\"id\":\"" + AssessmentId +
                    "\",\"name\":\"assessment\",\"type\":\"Microsoft.Migrate/assessmentProjects/sqlAssessments\",\"properties\":{}}]}"));
            SqlAssessmentV3Collection assessments = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group")).GetSqlAssessmentV3s("project");
            if (isAsync)
            {
                int count = 0;
                await foreach (SqlAssessmentV3Resource assessment in assessments.GetAllAsync())
                {
                    Assert.That(assessment.Id, Is.EqualTo(AssessmentId));
                    count++;
                }
                Assert.That(count, Is.EqualTo(1));
            }
            else
            {
                Assert.That(assessments.GetAll().Single().Id, Is.EqualTo(AssessmentId));
            }
            Assert.That(transport.Requests, Has.Count.EqualTo(2));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(AssessmentId.Parent.ToString() + "/sqlAssessments"));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo("/next"));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("$skiptoken=second"));
            Assert.That(transport.Requests[1].Uri.ToUri().Query, Does.Contain("api-version=2024-03-03-preview"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ReportDownloadPollsLocationAndDeserializesResult(bool isAsync)
        {
            var transport = new MockTransport(
                new MockResponse(202).AddHeader("Location", "https://management.azure.com/reportOperation"),
                new MockResponse(200).SetContent(
                    "{\"assessmentReportUrl\":\"https://example.com/report.csv\",\"expirationTime\":\"2026-01-01T00:00:00Z\"}"));
            SqlAssessmentV3Resource resource = CreateClient(transport).GetSqlAssessmentV3Resource(AssessmentId);
            var content = new DownloadUrlContent();
            var operation = isAsync
                ? await resource.DownloadUriAsync(WaitUntil.Completed, content)
                : resource.DownloadUri(WaitUntil.Completed, content);
            Assert.That(operation.Value.AssessmentReportUri, Is.EqualTo(new Uri("https://example.com/report.csv")));
            Assert.That(operation.Value.ExpiresOn,
                Is.EqualTo(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)));
            Assert.That(transport.Requests[0].Method, Is.EqualTo(RequestMethod.Post));
            Assert.That(transport.Requests[0].Uri.ToUri().AbsolutePath, Is.EqualTo(AssessmentId + "/downloadUrl"));
            Assert.That(transport.Requests[1].Method, Is.EqualTo(RequestMethod.Get));
            Assert.That(transport.Requests[1].Uri.ToUri().AbsolutePath, Is.EqualTo("/reportOperation"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task OptionsFactoryUsesProjectAndSingletonSegments(bool isAsync)
        {
            ResourceIdentifier id = SqlGraphAssessmentOptionsResource.CreateResourceIdentifier(SubscriptionId, "group", "project");
            var transport = new MockTransport(new MockResponse(200).SetContent(
                "{\"id\":\"" + id + "\",\"name\":\"default\",\"type\":\"Microsoft.Migrate/assessmentProjects/sqlAssessmentOptions\"}"));
            var options = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group")).GetSqlGraphAssessmentOptions("project");
            Assert.That(options.Id, Is.EqualTo(id));
            var response = isAsync ? await options.GetAsync() : options.Get();
            Assert.That(response.Value.Id, Is.EqualTo(id));
            Assert.That(response.Value.Data.SqlGraphAssessmentOptionsEdges, Is.Empty);
            Assert.That(transport.Requests.Single().Uri.ToUri().AbsolutePath, Is.EqualTo(id.ToString()));
            Assert.That(transport.Requests.Single().Uri.ToUri().Query, Is.EqualTo("?api-version=2024-03-03-preview"));
        }

        [TestCase(null)]
        [TestCase("")]
        public void OptionsFactoryRejectsMissingProjectName(string projectName)
        {
            var group = CreateClient(new MockTransport()).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group"));
            Assert.That(() => group.GetSqlGraphAssessmentOptions(projectName), Throws.InstanceOf<ArgumentException>());
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }
    }
}
