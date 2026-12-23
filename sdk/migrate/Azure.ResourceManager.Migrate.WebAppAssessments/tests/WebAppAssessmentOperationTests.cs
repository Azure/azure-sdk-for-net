// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Migrate.WebAppAssessments.Models;
using Azure.ResourceManager.Resources;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.WebAppAssessments.Tests
{
    public class WebAppAssessmentOperationTests
    {
        private const string SubscriptionId = "00000000-0000-0000-0000-000000000001";
        private static readonly ResourceIdentifier AssessmentId =
            WebAppAssessmentV3Resource.CreateResourceIdentifier(SubscriptionId, "group", "project", "assessment");

        [TestCase(false)]
        [TestCase(true)]
        public async Task AssessmentLifecyclePreservesPathsAndRequestBody(bool isAsync)
        {
            string assessment = "{\"id\":\"" + AssessmentId + "\",\"name\":\"assessment\"," +
                "\"type\":\"Microsoft.Migrate/assessmentProjects/webAppAssessments\"," +
                "\"properties\":{\"provisioningState\":\"Succeeded\"}}";
            var transport = new MockTransport(
                new MockResponse(201).SetContent(assessment),
                new MockResponse(200).SetContent(assessment),
                new MockResponse(200).SetContent("{\"value\":[" + assessment + "]}"),
                new MockResponse(204));
            WebAppAssessmentV3Collection assessments = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group")).GetWebAppAssessmentV3s("project");
            var data = new WebAppAssessmentV3Data
            {
                Properties = new WebAppAssessmentV3Properties
                {
                    Settings = new WebAppAssessmentSettings(true, false, AzureSecurityOfferingType.Mdc)
                    {
                        AzureLocation = AzureLocation.EastUS,
                        Currency = WebAppAssessmentCurrency.Usd
                    }
                }
            };
            var operation = isAsync
                ? await assessments.CreateOrUpdateAsync(WaitUntil.Completed, "assessment", data)
                : assessments.CreateOrUpdate(WaitUntil.Completed, "assessment", data);
            Assert.That(operation.HasCompleted, Is.True);
            var fetched = isAsync ? await operation.Value.GetAsync() : operation.Value.Get();
            Assert.That(fetched.Value.Data.Properties.ProvisioningState, Is.EqualTo(ProvisioningState.Succeeded));
            if (isAsync)
            {
                int count = 0;
                await foreach (WebAppAssessmentV3Resource item in assessments.GetAllAsync())
                {
                    Assert.That(item.Id, Is.EqualTo(AssessmentId));
                    count++;
                }
                Assert.That(count, Is.EqualTo(1));
            }
            else
            {
                Assert.That(assessments.GetAll().Single().Id, Is.EqualTo(AssessmentId));
            }
            var deletion = isAsync
                ? await operation.Value.DeleteAsync(WaitUntil.Completed)
                : operation.Value.Delete(WaitUntil.Completed);
            Assert.That(deletion.HasCompleted, Is.True);
            Assert.That(transport.Requests.Select(request => request.Method),
                Is.EqualTo(new[] { RequestMethod.Put, RequestMethod.Get, RequestMethod.Get, RequestMethod.Delete }));
            for (int i = 0; i < transport.Requests.Count; i++)
            {
                Assert.That(transport.Requests[i].Uri.ToUri().AbsolutePath,
                    Is.EqualTo(i == 2 ? AssessmentId.Parent.ToString() + "/webAppAssessments" : AssessmentId.ToString()));
                Assert.That(transport.Requests[i].Uri.ToUri().Query, Is.EqualTo("?api-version=2024-03-03-preview"));
            }
            using var stream = new MemoryStream();
            transport.Requests[0].Content.WriteTo(stream, default);
            using JsonDocument body = JsonDocument.Parse(stream.ToArray());
            JsonElement settings = body.RootElement.GetProperty("properties").GetProperty("settings");
            Assert.That(settings.GetProperty("azureLocation").GetString(), Is.EqualTo("eastus"));
            Assert.That(settings.GetProperty("currency").GetString(), Is.EqualTo("USD"));
            Assert.That(settings.GetProperty("azureSecurityOfferingType").GetString(), Is.EqualTo("MDC"));
            Assert.That(settings.GetProperty("appSvcNativeSettings").GetProperty("isolationRequired").GetBoolean(), Is.True);
            Assert.That(settings.GetProperty("appSvcContainerSettings").GetProperty("isolationRequired").GetBoolean(), Is.False);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task OptionsAccessorUsesSelectedProjectAndCompleteSingletonPath(bool isAsync)
        {
            ResourceIdentifier expected = WebAppGraphAssessmentOptionsResource.CreateResourceIdentifier(
                SubscriptionId, "group", "selected-project");
            var transport = new MockTransport(new MockResponse(200).SetContent(
                "{\"id\":\"" + expected + "\",\"name\":\"default\"," +
                "\"type\":\"Microsoft.Migrate/assessmentProjects/webAppAssessmentOptions\"," +
                "\"properties\":{\"edges\":{\"root\":{\"targetLocations\":[\"eastus\"],\"currencies\":[],\"savingsOptions\":[],\"licensingProgram\":[],\"webAppTier\":[]}}}}"));
            var options = CreateClient(transport).GetResourceGroupResource(
                ResourceGroupResource.CreateResourceIdentifier(SubscriptionId, "group"))
                .GetWebAppGraphAssessmentOptions("selected-project");
            var response = isAsync ? await options.GetAsync() : options.Get();
            Assert.That(options.Id, Is.EqualTo(expected));
            Assert.That(transport.Requests.Single().Uri.ToUri().AbsolutePath, Is.EqualTo(expected.ToString()));
            Assert.That(transport.Requests.Single().Uri.ToUri().Query, Is.EqualTo("?api-version=2024-03-03-preview"));
            Assert.That(response.Value.Data.WebAppGraphAssessmentOptionsEdges["root"].TargetLocations,
                Is.EqualTo(new[] { AzureLocation.EastUS }));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void FailedGetSurfacesServiceError(bool isAsync)
        {
            var transport = new MockTransport(new MockResponse(403).SetContent(
                "{\"error\":{\"code\":\"AuthorizationFailed\",\"message\":\"test error\"}}"));
            var resource = CreateClient(transport).GetWebAppAssessmentV3Resource(AssessmentId);
            RequestFailedException exception = isAsync
                ? Assert.ThrowsAsync<RequestFailedException>(async () => await resource.GetAsync())
                : Assert.Throws<RequestFailedException>(() => resource.Get());
            Assert.That(exception.Status, Is.EqualTo(403));
        }

        private static ArmClient CreateClient(MockTransport transport)
        {
            var options = new ArmClientOptions { Transport = transport };
            options.Retry.MaxRetries = 0;
            return new ArmClient(new MockCredential(), SubscriptionId, options);
        }
    }
}
