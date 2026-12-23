// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Migrate.ContainerAppsAssessments.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Migrate.ContainerAppsAssessments.Tests
{
    public class ContainerAppsAssessmentModelTests
    {
        [TestCase("{}")]
        [TestCase("{\"properties\":null}")]
        [TestCase("{\"properties\":{}}")]
        public void MissingOptionsPropertiesProduceEmptyEdges(string json)
        {
            var data = ModelReaderWriter.Read<ContainerAppsAssessmentConfigData>(
                BinaryData.FromString(json), ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);

            Assert.That(data.ContainerAppsAssessmentOptionsEdges, Is.Empty);
        }

        [Test]
        public void OptionsFactoryPreservesProvidedEdgesAndDefaultsToEmpty()
        {
            Assert.That(ArmMigrateContainerAppsAssessmentsModelFactory.ContainerAppsAssessmentConfigData()
                .ContainerAppsAssessmentOptionsEdges, Is.Empty);

            var edges = new Dictionary<string, ContainerAppsAssessmentOptionsOutboundEdgeGroup>
            {
                ["root"] = ArmMigrateContainerAppsAssessmentsModelFactory.ContainerAppsAssessmentOptionsOutboundEdgeGroup()
            };
            var data = ArmMigrateContainerAppsAssessmentsModelFactory.ContainerAppsAssessmentConfigData(
                containerAppsAssessmentOptionsEdges: edges);

            Assert.That(data.ContainerAppsAssessmentOptionsEdges, Is.EquivalentTo(edges));
        }

        [TestCase("{}")]
        [TestCase("{\"recommendedFor\":null}")]
        [TestCase("{\"recommendedFor\":{}}")]
        public void MissingRecommendationPropertiesProduceEmptyStrategies(string json)
        {
            var recommendation = ModelReaderWriter.Read<ContainerAppsAssessmentRecommendation>(
                BinaryData.FromString(json), ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);

            Assert.That(recommendation.RecommendedForStrategies, Is.Empty);
        }

        [Test]
        public void RecommendationFactoryPreservesStrategiesAndDefaultsToEmpty()
        {
            Assert.That(ArmMigrateContainerAppsAssessmentsModelFactory.ContainerAppsAssessmentRecommendation()
                .RecommendedForStrategies, Is.Empty);

            var strategies = new[] { ContainerAppsAssessmentStrategyType.CostOptimized };
            var recommendation = ArmMigrateContainerAppsAssessmentsModelFactory.ContainerAppsAssessmentRecommendation(
                recommendedForStrategies: strategies);

            Assert.That(recommendation.RecommendedForStrategies, Is.EqualTo(strategies));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(recommendation, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default));
            Assert.That(json.RootElement.GetProperty("recommendedFor").GetProperty("strategies")[0].GetString(),
                Is.EqualTo("CostOptimized"));
        }

        [TestCase("{}")]
        [TestCase("{\"azureLocation\":null}")]
        public void AbsentAssessmentLocationRemainsNull(string json)
        {
            var settings = ModelReaderWriter.Read<ContainerAppsAssessmentSettings>(
                BinaryData.FromString(json), ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);

            Assert.That(settings.AzureLocation, Is.Null);
        }

        [Test]
        public void AssessmentLocationAndScopeKeepStringWireValues()
        {
            var settings = ModelReaderWriter.Read<ContainerAppsAssessmentSettings>(
                BinaryData.FromString("{\"azureLocation\":\"eastus\",\"sku\":\"Consumption\",\"workloadProfileType\":\"Consumption\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);
            Assert.That(settings.AzureLocation, Is.EqualTo(AzureLocation.EastUS));
            BinaryData serialized = ModelReaderWriter.Write(settings, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);
            using JsonDocument settingsJson = JsonDocument.Parse(serialized);
            Assert.That(settingsJson.RootElement.GetProperty("azureLocation").GetString(), Is.EqualTo("eastus"));

            const string id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group/providers/Microsoft.Migrate/assessmentProjects/project/groups/group";
            var scope = ModelReaderWriter.Read<ContainerAppsAssessmentScope>(
                BinaryData.FromString("{\"serverGroupId\":\"" + id + "\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);
            Assert.That(scope.ServerGroupId, Is.EqualTo(new ResourceIdentifier(id)));
            using JsonDocument scopeJson = JsonDocument.Parse(ModelReaderWriter.Write(scope, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default));
            Assert.That(scopeJson.RootElement.GetProperty("serverGroupId").GetString(), Is.EqualTo(id));
        }

        [Test]
        public void ReferencedContainerAppIdsUseResourceIdentifiers()
        {
            const string id = "/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/group/providers/Microsoft.App/containerApps/app";
            var app = ModelReaderWriter.Read<ContainerApp>(
                BinaryData.FromString("{\"containerAppId\":\"" + id + "\",\"containerAppName\":\"app\",\"environmentName\":\"environment\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);
            Assert.That(app.ContainerAppId, Is.EqualTo(new ResourceIdentifier(id)));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(app, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default));
            Assert.That(json.RootElement.GetProperty("containerAppId").GetString(), Is.EqualTo(id));
        }

        [Test]
        public void InformationLinksKeepOriginalUrlWireName()
        {
            var link = ModelReaderWriter.Read<ContainerAppsAssessmentInformationLink>(
                BinaryData.FromString("{\"title\":\"Help\",\"url\":\"https://example.com/help\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);
            Assert.That(link.Uri, Is.EqualTo(new Uri("https://example.com/help")));
            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(link, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default));
            Assert.That(json.RootElement.GetProperty("url").GetString(), Is.EqualTo("https://example.com/help"));
            Assert.That(json.RootElement.TryGetProperty("uri", out _), Is.False);
        }

        [TestCase("ilzutagvyvwfpzw")]
        [TestCase("/resources/sku")]
        [TestCase("https://example.com/resources/sku")]
        public void SkuResourceUriPreservesArbitraryStringValues(string resourceUri)
        {
            var sku = ModelReaderWriter.Read<ContainerAppsAssessmentSku>(
                BinaryData.FromString("{\"resourceUri\":\"" + resourceUri + "\"}"),
                ModelReaderWriterOptions.Json, AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default);

            using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(sku, ModelReaderWriterOptions.Json,
                AzureResourceManagerMigrateContainerAppsAssessmentsContext.Default));
            Assert.That(sku.ResourceUri, Is.EqualTo(resourceUri));
            Assert.That(json.RootElement.GetProperty("resourceUri").GetString(), Is.EqualTo(resourceUri));
        }
    }
}
