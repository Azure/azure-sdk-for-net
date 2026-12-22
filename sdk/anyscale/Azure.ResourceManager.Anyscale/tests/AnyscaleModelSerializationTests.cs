// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Anyscale.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Anyscale.Tests
{
    public class AnyscaleModelSerializationTests
    {
        [Test]
        public void AssemblyHasAnyscalePlatformProviderNamespace()
        {
            var attr = typeof(AnyscaleExtensions).Assembly.GetCustomAttribute<AzureResourceProviderNamespaceAttribute>();
            Assert.That(attr, Is.Not.Null);
            Assert.That(attr.ResourceProviderNamespace, Is.EqualTo("Anyscale.Platform"));
        }

        [Test]
        public void ServiceDeploymentConfigurationRoundTripsMaxUptimeAndRecords()
        {
            var config = new AnyscaleServiceDeploymentConfiguration
            {
                ImageReference = "myacr.azurecr.io/app:v1",
                MaxUptime = TimeSpan.FromSeconds(3600),
                IsAutoCompleteRolloutEnabled = true
            };
            config.Applications.Add(new Dictionary<string, BinaryData>
            {
                ["importPath"] = BinaryData.FromObjectAsJson("my_app:deployment")
            });
            config.HttpConfiguration["port"] = BinaryData.FromObjectAsJson(8000);
            config.GrpcConfiguration["port"] = BinaryData.FromObjectAsJson(9000);
            config.EnvironmentVariables["RAY_LOG_LEVEL"] = "INFO";

            BinaryData serialized = ModelReaderWriter.Write(config);
            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.That(doc.RootElement.GetProperty("maxUptimeTimeoutSec").GetInt32(), Is.EqualTo(3600));
                Assert.That(doc.RootElement.GetProperty("imageUri").GetString(), Is.EqualTo("myacr.azurecr.io/app:v1"));
                Assert.That(doc.RootElement.GetProperty("envVars").GetProperty("RAY_LOG_LEVEL").GetString(), Is.EqualTo("INFO"));
                Assert.That(doc.RootElement.GetProperty("httpConfig").GetProperty("port").GetInt32(), Is.EqualTo(8000));
                Assert.That(doc.RootElement.GetProperty("grpcConfig").GetProperty("port").GetInt32(), Is.EqualTo(9000));
                Assert.That(doc.RootElement.GetProperty("applications")[0].GetProperty("importPath").GetString(), Is.EqualTo("my_app:deployment"));
            }

            AnyscaleServiceDeploymentConfiguration roundTripped = ModelReaderWriter.Read<AnyscaleServiceDeploymentConfiguration>(serialized);
            Assert.That(roundTripped, Is.Not.Null);
            Assert.That(roundTripped.MaxUptime, Is.EqualTo(TimeSpan.FromSeconds(3600)));
            Assert.That(roundTripped.EnvironmentVariables["RAY_LOG_LEVEL"], Is.EqualTo("INFO"));
            Assert.That(roundTripped.Applications.Count, Is.EqualTo(1));
            Assert.That(roundTripped.Applications[0]["importPath"].ToString(), Is.EqualTo("\"my_app:deployment\""));
            Assert.That(roundTripped.HttpConfiguration["port"].ToString(), Is.EqualTo("8000"));
            Assert.That(roundTripped.GrpcConfiguration["port"].ToString(), Is.EqualTo("9000"));
        }

        [Test]
        public void LogicalResourcesAndNodeTypeRoundTripRecords()
        {
            var logical = new AnyscaleLogicalResources();
            logical.CustomResources["custom_gpu"] = 2.5;

            var node = new AnyscaleNodeType("worker-group")
            {
                Resources = logical
            };
            node.Labels["tier"] = "gpu";
            node.RequiredLabels["zone"] = "eastus-1";
            node.Flags["allowSpot"] = BinaryData.FromObjectAsJson(true);

            BinaryData serialized = ModelReaderWriter.Write(node);
            AnyscaleNodeType roundTripped = ModelReaderWriter.Read<AnyscaleNodeType>(serialized);
            Assert.That(roundTripped, Is.Not.Null);
            Assert.That(roundTripped.Resources.CustomResources["custom_gpu"], Is.EqualTo(2.5));
            Assert.That(roundTripped.Labels["tier"], Is.EqualTo("gpu"));
            Assert.That(roundTripped.RequiredLabels["zone"], Is.EqualTo("eastus-1"));
            Assert.That(roundTripped.Flags["allowSpot"].ToString(), Is.EqualTo("true"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ComputeResourceIdsRoundTripWithOriginalWireName(bool useModelFactory)
        {
            var computeResourceId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Anyscale.Platform/clouds/cloud/cloudResources/compute");
            var headNode = new AnyscaleNodeType("head");
            AnyscaleComputeConfigurationProfile profile;
            if (useModelFactory)
            {
                profile = ArmAnyscaleModelFactory.AnyscaleComputeConfigurationProfile(
                    computeResourceIds: new[] { computeResourceId }, headNode: headNode);
            }
            else
            {
                profile = new AnyscaleComputeConfigurationProfile(headNode);
                profile.ComputeResourceIds.Add(computeResourceId);
            }

            BinaryData serialized = ModelReaderWriter.Write(profile);
            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.That(doc.RootElement.GetProperty("cloudResourceNames")[0].GetString(), Is.EqualTo(computeResourceId.ToString()));
            }

            AnyscaleComputeConfigurationProfile roundTripped = ModelReaderWriter.Read<AnyscaleComputeConfigurationProfile>(serialized);
            Assert.That(roundTripped.ComputeResourceIds, Is.EqualTo(new[] { computeResourceId }));
        }

        [Test]
        public void RenamedPatchPropertiesAndModelFactorySerializeExpectedWirePayload()
        {
            var acrId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ContainerRegistry/registries/myacr");
            AnyscaleCloudPatch cloudPatch = ArmAnyscaleModelFactory.AnyscaleCloudPatch(acrResourceId: acrId);
            Assert.That(cloudPatch.AcrResourceId, Is.EqualTo(acrId));

            BinaryData cloudJson = ModelReaderWriter.Write(cloudPatch);
            using (JsonDocument doc = JsonDocument.Parse(cloudJson))
            {
                Assert.That(doc.RootElement.GetProperty("properties").GetProperty("acrResourceId").GetString(), Is.EqualTo(acrId.ToString()));
            }

            var jobConfig = new AnyscaleJobConfiguration { Entrypoint = "python main.py" };
            jobConfig.EnvironmentVariables["ENV"] = "prod";
            AnyscaleJobPatch jobPatch = ArmAnyscaleModelFactory.AnyscaleJobPatch(configuration: jobConfig);
            Assert.That(jobPatch.Configuration, Is.Not.Null);
            Assert.That(jobPatch.Configuration.Entrypoint, Is.EqualTo("python main.py"));

            var serviceDeployConfig = new AnyscaleServiceDeploymentConfiguration { Description = "updated" };
            AnyscaleServicePatch servicePatch = ArmAnyscaleModelFactory.AnyscaleServicePatch(deploymentConfiguration: serviceDeployConfig);
            Assert.That(servicePatch.DeploymentConfiguration.Description, Is.EqualTo("updated"));

            var profile = new AnyscaleComputeConfigurationProfile(new AnyscaleNodeType("head"));
            profile.Flags["featureFlag"] = BinaryData.FromObjectAsJson(true);
            AnyscaleComputeConfigurationPatch computePatch = ArmAnyscaleModelFactory.AnyscaleComputeConfigurationPatch(specificationOptions: new[] { profile });
            Assert.That(computePatch.SpecificationOptions.Count, Is.EqualTo(1));
            Assert.That(computePatch.SpecificationOptions.Single().Flags["featureFlag"].ToString(), Is.EqualTo("true"));
        }
    }
}
