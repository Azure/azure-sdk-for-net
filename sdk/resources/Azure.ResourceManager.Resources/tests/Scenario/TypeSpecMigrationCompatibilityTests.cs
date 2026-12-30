// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.Resources.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Resources.Tests
{
    public class TypeSpecMigrationCompatibilityTests
    {
        private const string ScriptId = "/subscriptions/00000000-0000-0000-0000-000000000001/resourcegroups/testRg/providers/Microsoft.Resources/deploymentScripts/testScript";

        [TestCase("AzureCLI")]
        [TestCase("AzurePowerShell")]
        [TestCase("Other")]
        public void DeploymentScriptPreservesTrackedPropertiesForJsonAndWire(string kind)
        {
            var data = BinaryData.FromString($"{{\"kind\":\"{kind}\",\"location\":\"westus2\",\"tags\":{{\"environment\":\"test\"}},\"properties\":{{}}}}");
            foreach (var options in new[] { ModelReaderWriterOptions.Json, new ModelReaderWriterOptions("W") })
            {
                var script = ModelReaderWriter.Read<ArmDeploymentScriptData>(data, options, AzureResourceManagerResourcesContext.Default);
                Assert.AreEqual(AzureLocation.WestUS2, script.Location);
                Assert.AreEqual("test", script.Tags["environment"]);
                using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(script, options, AzureResourceManagerResourcesContext.Default));
                Assert.AreEqual(1, document.RootElement.EnumerateObject().Count(p => p.Name == "location"));
                Assert.AreEqual(1, document.RootElement.EnumerateObject().Count(p => p.Name == "tags"));
                Assert.AreEqual("westus2", document.RootElement.GetProperty("location").GetString());
                Assert.AreEqual("test", document.RootElement.GetProperty("tags").GetProperty("environment").GetString());
            }
        }

        [TestCase("AzureCLI", "J")]
        [TestCase("AzureCLI", "W")]
        [TestCase("AzurePowerShell", "J")]
        [TestCase("AzurePowerShell", "W")]
        public void ConcreteDeploymentScriptReadPreservesTrackedProperties(string kind, string format)
        {
            var data = BinaryData.FromString($"{{\"kind\":\"{kind}\",\"location\":\"westus2\",\"tags\":{{\"environment\":\"test\"}},\"properties\":{{}}}}");
            var options = new ModelReaderWriterOptions(format);
            ArmDeploymentScriptData script = kind == "AzureCLI"
                ? ModelReaderWriter.Read<AzureCliScript>(data, options, AzureResourceManagerResourcesContext.Default)
                : ModelReaderWriter.Read<AzurePowerShellScript>(data, options, AzureResourceManagerResourcesContext.Default);
            Assert.AreEqual(AzureLocation.WestUS2, script.Location);
            Assert.AreEqual("test", script.Tags["environment"]);
        }

        [Test]
        public void DeploymentScriptFactoriesPreserveNamedArguments()
        {
            var id = new ResourceIdentifier(ScriptId);
            var tags = new Dictionary<string, string> { ["environment"] = "test" };
            var container = new ScriptContainerConfiguration { ContainerGroupName = "test-container" };
            var scriptData = ArmResourcesModelFactory.ArmDeploymentScriptData(id: id, name: "testScript", resourceType: default, systemData: null,
                identity: null, location: AzureLocation.WestUS2, tags: tags, kind: "Other");
            var cli = ArmResourcesModelFactory.AzureCliScript(id: id, name: "testScript", resourceType: default, systemData: null,
                identity: null, location: AzureLocation.WestUS2, tags: tags, containerSettings: container, azCliVersion: "2.0");
            var powerShell = ArmResourcesModelFactory.AzurePowerShellScript(id: id, name: "testScript", resourceType: default, systemData: null,
                identity: null, location: AzureLocation.WestUS2, tags: tags, containerSettings: container, azPowerShellVersion: "7.0");
            foreach (var script in new ArmDeploymentScriptData[] { scriptData, cli, powerShell })
            {
                Assert.AreEqual(id, script.Id);
                Assert.AreEqual("testScript", script.Name);
                Assert.AreEqual(AzureLocation.WestUS2, script.Location);
                Assert.AreEqual("test", script.Tags["environment"]);
            }
            Assert.AreSame(container, cli.ContainerSettings);
            Assert.AreSame(container, powerShell.ContainerSettings);
            Assert.AreEqual("2.0", cli.AzCliVersion);
            Assert.AreEqual("7.0", powerShell.AzPowerShellVersion);
        }

        [TestCase("AzureCLI")]
        [TestCase("AzurePowerShell")]
        public void DeploymentScriptRoundTripsResourceAndFlattenedProperties(string kind)
        {
            BinaryData json = BinaryData.FromObjectAsJson(new
            {
                id = ScriptId,
                name = "testScript",
                type = "Microsoft.Resources/deploymentScripts",
                location = "westus2",
                tags = new { environment = "test" },
                kind,
                properties = new
                {
                    azCliVersion = "2.0",
                    azPowerShellVersion = "7.0",
                    retentionInterval = "P1D",
                    primaryScriptUri = "https://example.com/script",
                    supportingScriptUris = new[] { "https://example.com/helper" },
                    containerSettings = new { containerGroupName = "test-container" },
                    outputs = new { result = 42 }
                }
            });

            var script = ModelReaderWriter.Read<ArmDeploymentScriptData>(json, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default);
            Assert.AreEqual(new ResourceIdentifier(ScriptId), script.Id);
            Assert.AreEqual(AzureLocation.WestUS2, script.Location);
            Assert.AreEqual("test", script.Tags["environment"]);
            Assert.IsInstanceOf(kind == "AzureCLI" ? typeof(AzureCliScript) : typeof(AzurePowerShellScript), script);

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(script, ModelReaderWriterOptions.Json, AzureResourceManagerResourcesContext.Default));
            JsonElement root = document.RootElement;
            Assert.AreEqual(kind, root.GetProperty("kind").GetString());
            Assert.AreEqual("westus2", root.GetProperty("location").GetString());
            Assert.AreEqual("test", root.GetProperty("tags").GetProperty("environment").GetString());
            JsonElement properties = root.GetProperty("properties");
            Assert.AreEqual("https://example.com/script", properties.GetProperty("primaryScriptUri").GetString());
            Assert.AreEqual("test-container", properties.GetProperty("containerSettings").GetProperty("containerGroupName").GetString());
            Assert.AreEqual(42, properties.GetProperty("outputs").GetProperty("result").GetInt32());
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task ScriptLogsRemainPageable(bool isAsync, bool empty)
        {
            var response = new MockResponse(200);
            response.SetContent(BinaryData.FromObjectAsJson(new
            {
                value = empty ? Array.Empty<object>() : new object[]
                {
                    new
                    {
                        id = ScriptId + "/logs/default",
                        name = "default",
                        type = "Microsoft.Resources/deploymentScripts/logs",
                        properties = new { log = "script output" }
                    }
                }
            }).ToString());
            var transport = new MockTransport(response);
            var options = new ArmClientOptions { Transport = transport };
            options.SetApiVersion(ArmDeploymentScriptResource.ResourceType, "2020-01-01");
            options.SetApiVersion(ScriptLogResource.ResourceType, "2021-01-01");
            var client = new ArmClient(new MockCredential(), default, options);
            ArmDeploymentScriptResource script = client.GetArmDeploymentScriptResource(new ResourceIdentifier(ScriptId));
            var logs = new List<ScriptLogResource>();

            if (isAsync)
            {
                await foreach (ScriptLogResource log in script.GetLogsAsync())
                {
                    logs.Add(log);
                }
            }
            else
            {
                logs.AddRange(script.GetLogs());
            }

            Assert.AreEqual(empty ? 0 : 1, logs.Count);
            if (!empty)
            {
                Assert.AreEqual("script output", logs.Single().Data.Log);
            }
            Assert.AreEqual(new Uri("https://management.azure.com" + ScriptId + "/logs"), new Uri(transport.SingleRequest.Uri.ToUri().GetLeftPart(UriPartial.Path)));
            StringAssert.Contains("api-version=2021-01-01", transport.SingleRequest.Uri.ToUri().Query);
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public async Task ScopedDataBoundaryGetUsesRequestedName(bool isAsync, bool useLegacyOverload)
        {
            string scope = "/subscriptions/00000000-0000-0000-0000-000000000001";
            string requestedId = scope + "/providers/Microsoft.Resources/dataBoundaries/requested";
            var response = new MockResponse(200);
            response.SetContent(BinaryData.FromObjectAsJson(new
            {
                id = requestedId,
                name = "requested",
                type = "Microsoft.Resources/dataBoundaries",
                properties = new { dataBoundary = "EU" }
            }).ToString());
            var transport = new MockTransport(response);
            var client = new ArmClient(new MockCredential(), default, new ArmClientOptions { Transport = transport });
            DataBoundaryResource boundary = client.GetDataBoundaryResource(new ResourceIdentifier(
                useLegacyOverload ? scope + "/providers/Microsoft.Resources/dataBoundaries/default" : requestedId));

            Response<DataBoundaryResource> result = useLegacyOverload
                ? (isAsync ? await boundary.GetAsync(new DataBoundaryName("requested")) : boundary.Get(new DataBoundaryName("requested")))
                : (isAsync ? await boundary.GetAsync() : boundary.Get());

            Assert.AreEqual(new ResourceIdentifier(requestedId), result.Value.Id);
            Assert.AreEqual(requestedId, transport.SingleRequest.Uri.ToUri().AbsolutePath);
        }
    }
}
