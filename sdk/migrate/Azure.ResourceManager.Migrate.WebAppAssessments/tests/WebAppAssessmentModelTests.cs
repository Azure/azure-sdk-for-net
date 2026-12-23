// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Migrate.WebAppAssessments.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.WebAppAssessments.Tests
{
    public class WebAppAssessmentModelTests
    {
        [TestCase("{}")]
        [TestCase("{\"properties\":null}")]
        [TestCase("{\"properties\":{}}")]
        public void MissingOptionsPropertiesProduceInstanceLocalEmptyEdges(string json)
        {
            var data = Read<WebAppGraphAssessmentOptionsData>(json);
            var other = Read<WebAppGraphAssessmentOptionsData>(json);
            Assert.That(data.WebAppGraphAssessmentOptionsEdges, Is.Empty);
            Assert.That(data.WebAppGraphAssessmentOptionsEdges, Is.SameAs(data.WebAppGraphAssessmentOptionsEdges));
            data.WebAppGraphAssessmentOptionsEdges.Add("root",
                ArmMigrateWebAppAssessmentsModelFactory.WebAppAssessmentOptionsOutboundEdgeGroup());
            Assert.That(other.WebAppGraphAssessmentOptionsEdges, Is.Empty);
        }

        [Test]
        public void OptionsFactoryPreservesEdgesAndDefaultsToEmpty()
        {
            Assert.That(ArmMigrateWebAppAssessmentsModelFactory.WebAppGraphAssessmentOptionsData()
                .WebAppGraphAssessmentOptionsEdges, Is.Empty);
            var edges = new Dictionary<string, WebAppAssessmentOptionsOutboundEdgeGroup>
            {
                ["root"] = ArmMigrateWebAppAssessmentsModelFactory.WebAppAssessmentOptionsOutboundEdgeGroup()
            };
            var data = ArmMigrateWebAppAssessmentsModelFactory.WebAppGraphAssessmentOptionsData(
                webAppGraphAssessmentOptionsEdges: edges);
            Assert.That(data.WebAppGraphAssessmentOptionsEdges, Is.EquivalentTo(edges));
        }

        [TestCase("{}")]
        [TestCase("{\"recommendedFor\":null}")]
        [TestCase("{\"recommendedFor\":{}}")]
        public void MissingRecommendedForProducesEmptyStrategies(string json)
        {
            Assert.That(Read<RecommendationsMigrationIssuesMigrationSuitabilitySkus>(json).RecommendedForStrategies,
                Is.Empty);
        }

        [Test]
        public void RecommendationFactoryPreservesStrategiesAndDefaultsToEmpty()
        {
            Assert.That(ArmMigrateWebAppAssessmentsModelFactory.RecommendationsMigrationIssuesMigrationSuitabilitySkus()
                .RecommendedForStrategies, Is.Empty);
            var strategies = new[] { StrategyType.CostOptimized };
            var recommendation = ArmMigrateWebAppAssessmentsModelFactory.RecommendationsMigrationIssuesMigrationSuitabilitySkus(
                recommendedForStrategies: strategies);
            Assert.That(recommendation.RecommendedForStrategies, Is.EqualTo(strategies));
            using JsonDocument json = JsonDocument.Parse(Write(recommendation));
            Assert.That(json.RootElement.GetProperty("recommendedFor").GetProperty("strategies")[0].GetString(),
                Is.EqualTo("CostOptimized"));
        }

        [Test]
        public void LinksAndResourceIdentifiersPreserveServiceWireNames()
        {
            var report = Read<DownloadUri>("{\"assessmentReportUrl\":\"https://example.com/report.csv\"}");
            Assert.That(report.AssessmentReportUri, Is.EqualTo(new Uri("https://example.com/report.csv")));
            var information = Read<MoreInformation>("{\"title\":\"Help\",\"url\":\"https://example.com/help\"}");
            Assert.That(information.Uri, Is.EqualTo(new Uri("https://example.com/help")));
            using JsonDocument informationJson = JsonDocument.Parse(Write(information));
            Assert.That(informationJson.RootElement.GetProperty("url").GetString(), Is.EqualTo("https://example.com/help"));

            const string id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group/providers/Microsoft.Migrate/assessmentProjects/project/groups/group";
            var scope = Read<WebAppAssessmentScope>("{\"serverGroupId\":\"" + id + "\"}");
            var linkage = Read<Linkages>("{\"armId\":\"" + id + "\"}");
            var properties = Read<WebAppAssessmentV3Properties>("{\"fallbackMachineAssessmentArmId\":\"" + id + "\"}");
            Assert.That(scope.ServerGroupId, Is.EqualTo(new ResourceIdentifier(id)));
            Assert.That(linkage.ArmId, Is.EqualTo(new ResourceIdentifier(id)));
            Assert.That(properties.FallbackMachineAssessmentArmId, Is.EqualTo(new ResourceIdentifier(id)));
            using JsonDocument json = JsonDocument.Parse(Write(properties));
            Assert.That(json.RootElement.GetProperty("fallbackMachineAssessmentArmId").GetString(), Is.EqualTo(id));
        }

        [TestCase("{}")]
        [TestCase("{\"azureLocation\":null}")]
        public void MissingLocationRemainsNull(string json)
        {
            Assert.That(Read<WebAppAssessmentSettings>(json).AzureLocation, Is.Null);
        }

        private static T Read<T>(string json) =>
            ModelReaderWriter.Read<T>(BinaryData.FromString(json), ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWebAppAssessmentsContext.Default);

        private static BinaryData Write<T>(T model) =>
            ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateWebAppAssessmentsContext.Default);
    }
}
