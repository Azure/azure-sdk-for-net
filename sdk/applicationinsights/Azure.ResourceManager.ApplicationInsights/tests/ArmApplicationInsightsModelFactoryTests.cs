// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.ResourceManager.ApplicationInsights.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ApplicationInsights.Tests
{
    public class ArmApplicationInsightsModelFactoryTests
    {
        [Test]
        public void ApplicationInsightsComponentDataPreservesEtagNamedArgument()
        {
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Insights/components/comp");
            var etag = new ETag("\"test-etag\"");
            var amwId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Monitor/accounts/amw");
            var dcrId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.Insights/dataCollectionRules/dcr");
            var metricsUri = new Uri("https://metrics.example.com");
            var logsUri = new Uri("https://logs.example.com");
            var tracesUri = new Uri("https://traces.example.com");

            ApplicationInsightsComponentData data = ArmApplicationInsightsModelFactory.ApplicationInsightsComponentData(
                id: id,
                etag: etag,
                azureMonitorWorkspaceResourceId: amwId,
                azureMonitorWorkspaceIngestionMode: ComponentAzureMonitorWorkspaceIngestionMode.Enabled,
                dataCollectionRuleResourceId: dcrId,
                otlpMetricsEndpoint: metricsUri,
                otlpLogsEndpoint: logsUri,
                otlpTracesEndpoint: tracesUri);

            Assert.AreEqual(id, data.Id);
            Assert.AreEqual(etag, data.ETag);
            Assert.AreEqual(amwId, data.AzureMonitorWorkspaceResourceId);
            Assert.AreEqual(ComponentAzureMonitorWorkspaceIngestionMode.Enabled, data.AzureMonitorWorkspaceIngestionMode);
            Assert.AreEqual(dcrId, data.DataCollectionRuleResourceId);
            Assert.AreEqual(metricsUri, data.OtlpMetricsEndpoint);
            Assert.AreEqual(logsUri, data.OtlpLogsEndpoint);
            Assert.AreEqual(tracesUri, data.OtlpTracesEndpoint);
        }
    }
}
