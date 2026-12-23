// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// cspell:ignore Recieved Cluter

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Migrate.SqlAssessments.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.SqlAssessments.Tests
{
    public class SqlAssessmentModelTests
    {
        private const string ResourceId =
            "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group/providers/Microsoft.Migrate/assessmentProjects/project";

        [TestCase("{}")]
        [TestCase("{\"properties\":null}")]
        [TestCase("{\"properties\":{}}")]
        public void MissingOptionsPropertiesProduceEmptyEdges(string json)
        {
            var data = Read<SqlGraphAssessmentOptionsData>(json);
            Assert.That(data.SqlGraphAssessmentOptionsEdges, Is.Empty);
        }

        [Test]
        public void OptionsFactoryPreservesEdgesAndDefaultsToEmpty()
        {
            Assert.That(ArmMigrateSqlAssessmentsModelFactory.SqlGraphAssessmentOptionsData()
                .SqlGraphAssessmentOptionsEdges, Is.Empty);
            var edges = new Dictionary<string, SqlAssessmentOptionsOutboundEdgeGroup>
            {
                ["root"] = ArmMigrateSqlAssessmentsModelFactory.SqlAssessmentOptionsOutboundEdgeGroup()
            };
            var data = ArmMigrateSqlAssessmentsModelFactory.SqlGraphAssessmentOptionsData(
                sqlGraphAssessmentOptionsEdges: edges);
            Assert.That(data.SqlGraphAssessmentOptionsEdges, Is.EquivalentTo(edges));
        }

        [TestCase("{}")]
        [TestCase("{\"recommendedFor\":null}")]
        [TestCase("{\"recommendedFor\":{}}")]
        [TestCase("{\"recommendedFor\":{\"strategies\":null}}")]
        public void MissingRecommendationPropertiesProduceEmptyStrategies(string json)
        {
            Assert.That(Read<SqlEntityRecommendations>(json).RecommendedForStrategies, Is.Empty);
            Assert.That(Read<SqlMachineRecommendations>(json).RecommendedForStrategies, Is.Empty);
        }

        [Test]
        public void RecommendationFactoriesPreserveStrategiesAndDefaultToEmpty()
        {
            Assert.That(ArmMigrateSqlAssessmentsModelFactory.SqlEntityRecommendations().RecommendedForStrategies, Is.Empty);
            Assert.That(ArmMigrateSqlAssessmentsModelFactory.SqlMachineRecommendations().RecommendedForStrategies, Is.Empty);

            var strategies = new[] { StrategyType.CostOptimized };
            var entity = ArmMigrateSqlAssessmentsModelFactory.SqlEntityRecommendations(recommendedForStrategies: strategies);
            var machine = ArmMigrateSqlAssessmentsModelFactory.SqlMachineRecommendations(recommendedForStrategies: strategies);
            Assert.That(entity.RecommendedForStrategies, Is.EqualTo(strategies));
            Assert.That(machine.RecommendedForStrategies, Is.EqualTo(strategies));
            using JsonDocument entityJson = JsonDocument.Parse(Write(entity));
            using JsonDocument machineJson = JsonDocument.Parse(Write(machine));
            Assert.That(entityJson.RootElement.GetProperty("recommendedFor").GetProperty("strategies")[0].GetString(),
                Is.EqualTo("CostOptimized"));
            Assert.That(machineJson.RootElement.GetProperty("recommendedFor").GetProperty("strategies")[0].GetString(),
                Is.EqualTo("CostOptimized"));
        }

        [TestCase("{}")]
        [TestCase("{\"azureLocation\":null}")]
        public void AbsentAssessmentLocationRemainsNull(string json)
        {
            Assert.That(Read<SqlAssessmentSettings>(json).AzureLocation, Is.Null);
        }

        [Test]
        public void AssessmentSettingsKeepLocationAndCurrencyWireValues()
        {
            var settings = new SqlAssessmentSettings
            {
                AzureLocation = AzureLocation.EastUS,
                Currency = SqlAssessmentCurrency.USD
            };
            using JsonDocument json = JsonDocument.Parse(Write(settings));
            Assert.That(json.RootElement.GetProperty("azureLocation").GetString(), Is.EqualTo("eastus"));
            Assert.That(json.RootElement.GetProperty("currency").GetString(), Is.EqualTo("USD"));
            var roundTrip = Read<SqlAssessmentSettings>(json.RootElement.GetRawText());
            Assert.That(roundTrip.AzureLocation, Is.EqualTo(AzureLocation.EastUS));
            Assert.That(roundTrip.Currency, Is.EqualTo(SqlAssessmentCurrency.USD));
        }

        [Test]
        public void ResourceIdentifiersKeepStringWireValues()
        {
            var id = new ResourceIdentifier(ResourceId);
            var link = Read<Linkages>("{\"armId\":\"" + ResourceId + "\"}");
            var scope = Read<Scope>("{\"serverGroupId\":\"" + ResourceId + "\"}");
            var properties = Read<SqlAssessmentV3Properties>("{\"fallbackMachineAssessmentArmId\":\"" + ResourceId + "\"}");
            var group = Read<SqlAvailabilityGroupDataOverview>("{\"sqlAvailabilityGroupSdsArmId\":\"" + ResourceId + "\"}");
            var recommendation = Read<SqlEntityRecommendations>("{\"fallbackMachineAssessmentArmId\":\"" + ResourceId + "\"}");

            Assert.That(link.ArmId, Is.EqualTo(id));
            Assert.That(scope.ServerGroupId, Is.EqualTo(id));
            Assert.That(properties.FallbackMachineAssessmentArmId, Is.EqualTo(id));
            Assert.That(group.SqlAvailabilityGroupSdsArmId, Is.EqualTo(id));
            Assert.That(recommendation.FallbackMachineAssessmentArmId, Is.EqualTo(id));
            using JsonDocument linkJson = JsonDocument.Parse(Write(link));
            using JsonDocument scopeJson = JsonDocument.Parse(Write(scope));
            using JsonDocument propertiesJson = JsonDocument.Parse(Write(properties));
            using JsonDocument groupJson = JsonDocument.Parse(Write(group));
            using JsonDocument recommendationJson = JsonDocument.Parse(Write(recommendation));
            Assert.That(linkJson.RootElement.GetProperty("armId").GetString(), Is.EqualTo(ResourceId));
            Assert.That(scopeJson.RootElement.GetProperty("serverGroupId").GetString(), Is.EqualTo(ResourceId));
            Assert.That(propertiesJson.RootElement.GetProperty("fallbackMachineAssessmentArmId").GetString(), Is.EqualTo(ResourceId));
            Assert.That(groupJson.RootElement.GetProperty("sqlAvailabilityGroupSdsArmId").GetString(), Is.EqualTo(ResourceId));
            Assert.That(recommendationJson.RootElement.GetProperty("fallbackMachineAssessmentArmId").GetString(), Is.EqualTo(ResourceId));
        }

        [Test]
        public void InformationAndReportUrisKeepOriginalWireNames()
        {
            var link = Read<MoreInformation>("{\"title\":\"Help\",\"url\":\"https://example.com/help\"}");
            var report = Read<DownloadUri>(
                "{\"assessmentReportUrl\":\"https://example.com/report.csv\",\"expirationTime\":\"2026-01-01T00:00:00Z\"}");
            Assert.That(link.Uri, Is.EqualTo(new Uri("https://example.com/help")));
            Assert.That(report.AssessmentReportUri, Is.EqualTo(new Uri("https://example.com/report.csv")));
            using JsonDocument linkJson = JsonDocument.Parse(Write(link));
            using JsonDocument reportJson = JsonDocument.Parse(Write(report));
            Assert.That(linkJson.RootElement.GetProperty("url").GetString(), Is.EqualTo("https://example.com/help"));
            Assert.That(reportJson.RootElement.GetProperty("assessmentReportUrl").GetString(),
                Is.EqualTo("https://example.com/report.csv"));
        }

        [Test]
        public void CorrectedClientSpellingsKeepOriginalWireNames()
        {
            var adapter = Read<AssessedSqlNetworkAdaptersV3>("{\"megabytesPerSecondRecieved\":12.5}");
            var guideline = Read<SqlMigrationGuideline>(
                "{\"migrationGuidelineCategory\":\"FailoverCluterInstanceGuideLine\"}");
            Assert.That(adapter.MegabytesPerSecondReceived, Is.EqualTo(12.5f));
            Assert.That(guideline.MigrationGuidelineCategory,
                Is.EqualTo(SqlMigrationGuidelineCategory.FailoverClusterInstanceGuideline));
            using JsonDocument adapterJson = JsonDocument.Parse(Write(adapter));
            using JsonDocument guidelineJson = JsonDocument.Parse(Write(guideline));
            Assert.That(adapterJson.RootElement.GetProperty("megabytesPerSecondRecieved").GetSingle(), Is.EqualTo(12.5f));
            Assert.That(guidelineJson.RootElement.GetProperty("migrationGuidelineCategory").GetString(),
                Is.EqualTo("FailoverCluterInstanceGuideLine"));
        }

        private static T Read<T>(string json) =>
            ModelReaderWriter.Read<T>(BinaryData.FromString(json), ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateSqlAssessmentsContext.Default);

        private static BinaryData Write<T>(T model) =>
            ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateSqlAssessmentsContext.Default);
    }
}
