// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.TestFramework;
using Azure.ResourceManager.CloudHealth.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.CloudHealth.Tests
{
    public class CloudHealthCompatibilityTests
    {
        private static readonly ResourceIdentifier EntityId = new ResourceIdentifier(
            "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.CloudHealth/healthmodels/model/entities/entity");
        private static readonly ModelReaderWriterOptions WireOptions = new ModelReaderWriterOptions("W");

        [Test]
        public void GenevaDimensionFilterOperatorRoundTripsUsingOperatorWireName()
        {
            GenevaMetricDimension dimension = ArmCloudHealthModelFactory.GenevaMetricDimension(
                name: "region", filterOperator: GenevaMetricDimensionFilterOperator.Exclude, values: new[] { "westus" });

            BinaryData json = ModelReaderWriter.Write(dimension, WireOptions);
            using JsonDocument document = JsonDocument.Parse(json);
            GenevaMetricDimension restored = ModelReaderWriter.Read<GenevaMetricDimension>(json, WireOptions);

            Assert.Multiple(() =>
            {
                Assert.That(document.RootElement.GetProperty("operator").GetString(), Is.EqualTo("Exclude"));
                Assert.That(document.RootElement.TryGetProperty("filterOperator", out _), Is.False);
                Assert.That(restored.FilterOperator, Is.EqualTo(GenevaMetricDimensionFilterOperator.Exclude));
            });
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task LegacyEntityUpdateUsesPutAndPreservesSignalGroups(bool isAsync)
        {
            RequestMethod method = default;
            string content = string.Empty;
            HealthModelEntityResource resource = CreateEntityResource(request =>
            {
                method = request.Method;
                content = ReadContent(request);
            });
            HealthModelEntityData data = new HealthModelEntityData
            {
                Properties = new HealthModelEntityProperties
                {
                    DisplayName = "entity",
                    SignalGroups = new EntitySignalGroups
                    {
                        AzureResource = new HealthModelResourceSignals("auth", EntityId)
                    }
                }
            };

            if (isAsync)
            {
                await resource.UpdateAsync(WaitUntil.Started, data);
            }
            else
            {
                resource.Update(WaitUntil.Started, data);
            }

            using JsonDocument document = JsonDocument.Parse(content);
            Assert.Multiple(() =>
            {
                Assert.That(method, Is.EqualTo(RequestMethod.Put));
                Assert.That(document.RootElement.GetProperty("properties").GetProperty("signalGroups")
                    .GetProperty("azureResource").GetProperty("authenticationSetting").GetString(), Is.EqualTo("auth"));
            });
        }

        [Test]
        public void ResourceHealthFactoryPreservesPolicyAndReadOnlyValues()
        {
            ResourceHealthSignalStatus status = ArmCloudHealthModelFactory.ResourceHealthSignalStatus();
            ResourceHealthSignal signal = ArmCloudHealthModelFactory.ResourceHealthSignal(
                enabled: ResourceHealthAvailabilityStateSignalBehavior.Enabled,
                signalName: "availability",
                status: status);

            Assert.Multiple(() =>
            {
                Assert.That(signal.Configuration, Is.EqualTo(ResourceHealthAvailabilityStateSignalBehavior.Automatic));
                Assert.That(signal.SignalName, Is.EqualTo("availability"));
                Assert.That(signal.Status, Is.SameAs(status));
            });
        }

        [Test]
        public void ResourceHealthAliasPreservesThePlatformContainer()
        {
            HealthModelResourceSignals signals = new HealthModelResourceSignals("auth", EntityId);
            Assert.That(signals.ResourceHealth, Is.Null);
            Assert.That(signals.PlatformSignals, Is.Null);

            signals.ResourceHealth = null;
            Assert.That(signals.PlatformSignals, Is.Null);

            ResourceHealthSignal first = new ResourceHealthSignal();
            signals.ResourceHealth = first;
            PlatformSignals container = signals.PlatformSignals;
            Assert.That(container.AzureResourceHealth, Is.SameAs(first));

            ResourceHealthSignal second = new ResourceHealthSignal();
            container.AzureResourceHealth = second;
            Assert.That(signals.ResourceHealth, Is.SameAs(second));

            signals.ResourceHealth = null;
            Assert.That(signals.PlatformSignals, Is.SameAs(container));
            Assert.That(container.AzureResourceHealth, Is.Null);
        }

        [TestCase(null, null)]
        [TestCase("Enabled", "Automatic")]
        [TestCase("Disabled", "Disabled")]
        [TestCase("FuturePolicy", "FuturePolicy")]
        public void EnabledAliasMapsPoliciesWithoutChangingLegacyValues(string legacyValue, string configurationValue)
        {
            ResourceHealthAvailabilityStateSignalBehavior? enabled = default;
            if (legacyValue != null)
            {
                enabled = legacyValue == "Enabled"
                    ? ResourceHealthAvailabilityStateSignalBehavior.Enabled
                    : new ResourceHealthAvailabilityStateSignalBehavior(legacyValue);
            }
            ResourceHealthSignal signal = new ResourceHealthSignal { Enabled = enabled };
            Assert.That(signal.Configuration?.ToString(), Is.EqualTo(configurationValue));
            Assert.That(signal.Enabled?.ToString(), Is.EqualTo(legacyValue));

            signal.Configuration = default;
            if (configurationValue != null)
            {
                signal.Configuration = new ResourceHealthAvailabilityStateSignalBehavior(configurationValue);
            }
            Assert.That(signal.Enabled?.ToString(), Is.EqualTo(legacyValue));

            BinaryData json = ModelReaderWriter.Write(signal, WireOptions);
            using JsonDocument document = JsonDocument.Parse(json);
            Assert.That(document.RootElement.TryGetProperty("enabled", out _), Is.False);
            if (configurationValue == null)
            {
                Assert.That(document.RootElement.TryGetProperty("configuration", out _), Is.False);
            }
            else
            {
                Assert.That(document.RootElement.GetProperty("configuration").GetString(), Is.EqualTo(configurationValue));
            }
            Assert.That(ModelReaderWriter.Read<ResourceHealthSignal>(json, WireOptions).Enabled?.ToString(), Is.EqualTo(legacyValue));
        }

        [Test]
        public void LegacyEnabledValueOnConfigurationWritesAutomatic()
        {
            ResourceHealthSignal signal = new ResourceHealthSignal { Configuration = ResourceHealthAvailabilityStateSignalBehavior.Enabled };

            using JsonDocument document = JsonDocument.Parse(ModelReaderWriter.Write(signal, WireOptions));

            Assert.That(signal.Configuration.Value.ToString(), Is.EqualTo("Enabled"));
            Assert.That(document.RootElement.GetProperty("configuration").GetString(), Is.EqualTo("Automatic"));
        }

        [Test]
        public void DiscoveryAliasPreservesContainersAndUsesTheNestedWireShape()
        {
            HealthModelDiscoveryRuleProperties discovery = new HealthModelDiscoveryRuleProperties(
                "auth", HealthModelDiscoveryRuleRelationshipDiscoveryBehavior.Enabled,
                HealthModelDiscoveryRuleRecommendedSignalsBehavior.Enabled, new ResourceGraphQuerySpecification("resources"));
            Assert.That(discovery.AddResourceHealthSignal, Is.Null);
            Assert.That(discovery.PlatformSignals, Is.Null);
            discovery.AddResourceHealthSignal = null;
            Assert.That(discovery.PlatformSignals, Is.Null);

            PlatformSignals emptyContainer = new PlatformSignals();
            discovery.PlatformSignals = emptyContainer;
            Assert.That(discovery.AddResourceHealthSignal, Is.Null);
            discovery.AddResourceHealthSignal = null;
            Assert.That(discovery.PlatformSignals, Is.SameAs(emptyContainer));
            Assert.That(emptyContainer.AzureResourceHealth, Is.Null);

            discovery.AddResourceHealthSignal = ResourceHealthAvailabilityStateSignalBehavior.Enabled;
            PlatformSignals container = discovery.PlatformSignals;
            Assert.That(container, Is.SameAs(emptyContainer));
            ResourceHealthSignal signal = container.AzureResourceHealth;
            Assert.That(signal.Configuration, Is.EqualTo(ResourceHealthAvailabilityStateSignalBehavior.Automatic));

            BinaryData json = ModelReaderWriter.Write(discovery, WireOptions);
            using JsonDocument document = JsonDocument.Parse(json);
            Assert.That(document.RootElement.TryGetProperty("addResourceHealthSignal", out _), Is.False);
            Assert.That(document.RootElement.GetProperty("platformSignals").GetProperty("azureResourceHealth")
                .GetProperty("configuration").GetString(), Is.EqualTo("Automatic"));
            Assert.That(ModelReaderWriter.Read<HealthModelDiscoveryRuleProperties>(json, WireOptions).AddResourceHealthSignal,
                Is.EqualTo(ResourceHealthAvailabilityStateSignalBehavior.Enabled));

            signal.Configuration = ResourceHealthAvailabilityStateSignalBehavior.Disabled;
            Assert.That(discovery.AddResourceHealthSignal, Is.EqualTo(ResourceHealthAvailabilityStateSignalBehavior.Disabled));
            discovery.AddResourceHealthSignal = null;
            Assert.That(discovery.PlatformSignals, Is.SameAs(container));
            Assert.That(container.AzureResourceHealth, Is.SameAs(signal));
            Assert.That(signal.Configuration, Is.Null);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void BothResourceHealthAccessPathsUseOnlyTheNestedWireShape(bool useLegacyAlias)
        {
            HealthModelResourceSignals signals = new HealthModelResourceSignals("auth", EntityId);
            if (useLegacyAlias)
            {
                signals.ResourceHealth = new ResourceHealthSignal { Enabled = ResourceHealthAvailabilityStateSignalBehavior.Enabled };
            }
            else
            {
                signals.PlatformSignals = new PlatformSignals
                {
                    AzureResourceHealth = new ResourceHealthSignal { Configuration = ResourceHealthAvailabilityStateSignalBehavior.Automatic }
                };
            }

            BinaryData json = ModelReaderWriter.Write(signals, WireOptions);
            using JsonDocument document = JsonDocument.Parse(json);
            Assert.That(document.RootElement.TryGetProperty("resourceHealth", out _), Is.False);
            JsonElement health = document.RootElement.GetProperty("platformSignals").GetProperty("azureResourceHealth");
            Assert.That(health.TryGetProperty("enabled", out _), Is.False);
            Assert.That(health.GetProperty("configuration").GetString(), Is.EqualTo("Automatic"));
            HealthModelResourceSignals restored = ModelReaderWriter.Read<HealthModelResourceSignals>(json, WireOptions);
            Assert.That(restored.ResourceHealth, Is.SameAs(restored.PlatformSignals.AzureResourceHealth));
            Assert.That(restored.ResourceHealth.Enabled.Value.ToString(), Is.EqualTo("Enabled"));
        }

        [Test]
        public void LegacyFactoryCallsRetainOptionalParametersAndValues()
        {
            Assert.That(ArmCloudHealthModelFactory.HealthModelResourceSignals().ResourceHealth, Is.Null);
            Assert.That(ArmCloudHealthModelFactory.HealthModelResourceSignals(default, default, default, default, default).ResourceHealth, Is.Null);
            Assert.That(ArmCloudHealthModelFactory.ResourceHealthSignal().Enabled, Is.Null);
            Assert.That(ArmCloudHealthModelFactory.ResourceHealthSignal(default, default, default).Enabled, Is.Null);
            Assert.That(ArmCloudHealthModelFactory.HealthModelDiscoveryRuleProperties().AddResourceHealthSignal, Is.Null);
            Assert.That(ArmCloudHealthModelFactory.HealthModelDiscoveryRuleProperties(
                default, default, default, default, default, default, default, default, default).AddResourceHealthSignal, Is.Null);
            Assert.That(ArmCloudHealthModelFactory.HealthModelData().HealthModelProvisioningState, Is.Null);
            Assert.That(ArmCloudHealthModelFactory.HealthModelData(
                default, default, default, default, default, default, default, default).HealthModelProvisioningState, Is.Null);

            ResourceHealthSignal signal = ArmCloudHealthModelFactory.ResourceHealthSignal(enabled: ResourceHealthAvailabilityStateSignalBehavior.Enabled);
            HealthModelResourceSignals signals = ArmCloudHealthModelFactory.HealthModelResourceSignals(
                authenticationSetting: "auth", azureResourceId: EntityId, azureResourceKind: "kind", resourceHealth: signal);
            Assert.That(signals.ResourceHealth, Is.SameAs(signal));
            Assert.That(signals.AuthenticationSetting, Is.EqualTo("auth"));
            Assert.That(signals.AzureResourceId, Is.EqualTo(EntityId));
            Assert.That(signals.AzureResourceKind, Is.EqualTo("kind"));

            HealthModelDiscoveryError error = ArmCloudHealthModelFactory.HealthModelDiscoveryError(message: "discovery");
            HealthModelDiscoveryRuleProperties discovery = ArmCloudHealthModelFactory.HealthModelDiscoveryRuleProperties(
                addResourceHealthSignal: ResourceHealthAvailabilityStateSignalBehavior.Enabled,
                provisioningState: HealthModelProvisioningState.Succeeded, error: error, entityName: "discovered");
            Assert.That(discovery.AddResourceHealthSignal, Is.EqualTo(ResourceHealthAvailabilityStateSignalBehavior.Enabled));
            Assert.That(discovery.ProvisioningState, Is.EqualTo(HealthModelProvisioningState.Succeeded));
            Assert.That(discovery.Error, Is.SameAs(error));
            Assert.That(discovery.EntityName, Is.EqualTo("discovered"));

            HealthModelData model = ArmCloudHealthModelFactory.HealthModelData(healthModelProvisioningState: HealthModelProvisioningState.Succeeded);
            Assert.That(model.HealthModelProvisioningState, Is.EqualTo(HealthModelProvisioningState.Succeeded));
            Assert.That(model.Properties.ProvisioningState, Is.EqualTo(model.HealthModelProvisioningState));
        }

        [Test]
        public void ProvisioningStateAliasReadsTheResponseWithoutCreatingProperties()
        {
            HealthModelData empty = new HealthModelData(AzureLocation.WestUS);
            Assert.That(empty.HealthModelProvisioningState, Is.Null);
            Assert.That(empty.Properties, Is.Null);

            HealthModelData model = ModelReaderWriter.Read<HealthModelData>(
                BinaryData.FromString("""{"location":"westus","properties":{"provisioningState":"Succeeded"}}"""));

            Assert.That(model.HealthModelProvisioningState, Is.EqualTo(HealthModelProvisioningState.Succeeded));
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        [TestCase(true, true)]
        public async Task UpdatePropertiesUsesPatchAndPreservesFieldPresence(bool isAsync, bool clearTags)
        {
            RequestMethod method = default;
            string content = string.Empty;
            HealthModelEntityResource resource = CreateEntityResource(request =>
            {
                method = request.Method;
                content = ReadContent(request);
            });
            HealthModelEntityPatch patch = new HealthModelEntityPatch
            {
                Properties = new EntityUpdateProperties
                {
                    CanvasPosition = new HealthModelEntityCoordinatesContent { X = 3 },
                    Icon = new HealthModelEntityIconContent { CustomData = "icon" }
                }
            };
            if (clearTags)
            {
                patch.Properties.Tags.Clear();
            }

            if (isAsync)
            {
                await resource.UpdatePropertiesAsync(WaitUntil.Started, patch);
            }
            else
            {
                resource.UpdateProperties(WaitUntil.Started, patch);
            }

            using JsonDocument document = JsonDocument.Parse(content);
            JsonElement properties = document.RootElement.GetProperty("properties");
            Assert.That(method, Is.EqualTo(RequestMethod.Patch));
            Assert.That(properties.GetProperty("canvasPosition").GetProperty("x").GetSingle(), Is.EqualTo(3));
            Assert.That(properties.GetProperty("canvasPosition").TryGetProperty("y", out _), Is.False);
            Assert.That(properties.GetProperty("icon").TryGetProperty("iconName", out _), Is.False);
            Assert.That(properties.TryGetProperty("signalGroups", out _), Is.False);
            Assert.That(properties.TryGetProperty("tags", out JsonElement tags), Is.EqualTo(clearTags));
            if (clearTags)
            {
                Assert.That(tags.EnumerateObject(), Is.Empty);
            }
        }

        [Test]
        public void LegacyUpdateNullArgumentsRemainUnambiguous()
        {
            HealthModelEntityResource resource = CreateEntityResource(_ => Assert.Fail("No request should be sent."));

            Assert.That(Assert.Throws<ArgumentNullException>(() => resource.Update(WaitUntil.Started, null)).ParamName, Is.EqualTo("data"));
            Assert.That(Assert.ThrowsAsync<ArgumentNullException>(() => resource.UpdateAsync(WaitUntil.Started, null)).ParamName, Is.EqualTo("data"));
        }

        private static HealthModelEntityResource CreateEntityResource(Action<Request> onRequest)
        {
            MockResponse response = new MockResponse(200);
            response.SetContent(BinaryData.FromObjectAsJson(new
            {
                id = EntityId.ToString(),
                name = EntityId.Name,
                type = EntityId.ResourceType.ToString(),
                properties = new { displayName = "entity" }
            }).ToString());
            MockTransport transport = new MockTransport(request =>
            {
                onRequest(request);
                return response;
            });
            ArmClient client = new ArmClient(new MockCredential(), EntityId.SubscriptionId, new ArmClientOptions { Transport = transport });
            return client.GetHealthModelEntityResource(EntityId);
        }

        private static string ReadContent(Request request)
        {
            using MemoryStream stream = new MemoryStream();
            request.Content.WriteTo(stream, CancellationToken.None);
            return Encoding.UTF8.GetString(stream.ToArray());
        }
    }
}
