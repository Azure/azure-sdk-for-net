// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Network.Models;
using Azure.ResourceManager.Resources.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Network.Tests
{
    [NUnit.Framework.Category("Compatibility")]
    public class ApplicationGatewayModelCompatibilityTests
    {
        [Test]
        public void OnDemandProbeFactoryPreservesReleasedPositionalAndOptionalArguments()
        {
            var shortProbe = ArmNetworkModelFactory.ApplicationGatewayOnDemandProbe(null, "host", "/");
            Assert.That(shortProbe.Host, Is.EqualTo("host"));
            Assert.That(shortProbe.Path, Is.EqualTo("/"));
            Assert.That(shortProbe.ServerNameIndication, Is.Null);
            var probe = ArmNetworkModelFactory.ApplicationGatewayOnDemandProbe(null, "host", "/", 30);
            Assert.That(probe.Path, Is.EqualTo("/"));
            Assert.That(probe.Timeout, Is.EqualTo(30));
            var named = ArmNetworkModelFactory.ApplicationGatewayOnDemandProbe(
                path: "/health", serverNameIndication: "tls.test", pickServerNameIndicationFromBackendSettings: true);
            Assert.That(named.Path, Is.EqualTo("/health"));
            Assert.That(named.ServerNameIndication, Is.EqualTo("tls.test"));
            Assert.That(named.PickServerNameIndicationFromBackendSettings, Is.True);
        }

        [Test]
        public void ProbeFactoryPreservesReleasedPositionalAndOptionalArguments()
        {
            var probe = ArmNetworkModelFactory.ApplicationGatewayProbe(null, "probe", null, ApplicationGatewayProtocol.Https, "host", "/", 30);
            Assert.That(probe.Host, Is.EqualTo("host"));
            Assert.That(probe.Path, Is.EqualTo("/"));
            Assert.That(probe.IntervalInSeconds, Is.EqualTo(30));
            Assert.That(probe.ServerNameIndication, Is.Null);
            var named = ArmNetworkModelFactory.ApplicationGatewayProbe(
                port: 443, serverNameIndication: "tls.test", pickServerNameIndicationFromBackendSettings: false);
            Assert.That(named.Port, Is.EqualTo(443));
            Assert.That(named.ServerNameIndication, Is.EqualTo("tls.test"));
            Assert.That(named.PickServerNameIndicationFromBackendSettings, Is.False);
        }

        [Test]
        public void BackendSettingsFactoryPreservesReleasedPositionalAndOptionalArguments()
        {
            var settings = ArmNetworkModelFactory.ApplicationGatewayBackendSettings(
                null, "backend", null, 443, ApplicationGatewayProtocol.Tls, 30, null, "host", true, false, NetworkProvisioningState.Succeeded);
            Assert.That(settings.Port, Is.EqualTo(443));
            Assert.That(settings.TimeoutInSeconds, Is.EqualTo(30));
            Assert.That(settings.HostName, Is.EqualTo("host"));
            Assert.That(settings.ProvisioningState, Is.EqualTo(NetworkProvisioningState.Succeeded));
            Assert.That(settings.TrustedRootCertificates, Is.Empty);
            Assert.That(settings.PickServerNameIndicationFromBackendAddress, Is.Null);
            var named = ArmNetworkModelFactory.ApplicationGatewayBackendSettings(
                hostName: "tls.test", pickServerNameIndicationFromBackendAddress: true,
                isValidateCertChainAndExpiryEnabled: false, isValidateSniEnabled: true);
            Assert.That(named.HostName, Is.EqualTo("tls.test"));
            Assert.That(named.PickServerNameIndicationFromBackendAddress, Is.True);
            Assert.That(named.IsValidateCertChainAndExpiryEnabled, Is.False);
            Assert.That(named.IsValidateSniEnabled, Is.True);
        }

        [TestCase(true)]
        [TestCase(false)]
        [TestCase(null)]
        public void ProbeProxyProtocolNamePreservesWireStorage(bool? enabled)
        {
            var poolId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg/providers/Microsoft.Network/applicationGateways/gateway/backendAddressPools/pool");
            var settingsId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000001/resourceGroups/rg/providers/Microsoft.Network/applicationGateways/gateway/backendHttpSettingsCollection/settings");
            var match = new ApplicationGatewayProbeHealthResponseMatch();
            var factoryProbe = ArmNetworkModelFactory.ApplicationGatewayOnDemandProbe(
                protocol: ApplicationGatewayProtocol.Http,
                host: "probe.test",
                path: "/health",
                timeout: 30,
                pickHostNameFromBackendHttpSettings: true,
                isProbeProxyProtocolHeaderEnabled: enabled,
                match: match,
                backendAddressPoolId: poolId,
                backendHttpSettingsId: settingsId);
            Assert.That(factoryProbe.IsProbeProxyProtocolHeaderEnabled, Is.EqualTo(enabled));
            Assert.That(factoryProbe.Protocol, Is.EqualTo(ApplicationGatewayProtocol.Http));
            Assert.That(factoryProbe.Host, Is.EqualTo("probe.test"));
            Assert.That(factoryProbe.Path, Is.EqualTo("/health"));
            Assert.That(factoryProbe.Timeout, Is.EqualTo(30));
            Assert.That(factoryProbe.PickHostNameFromBackendHttpSettings, Is.True);
            Assert.That(factoryProbe.Match, Is.SameAs(match));
            Assert.That(factoryProbe.BackendAddressPoolId, Is.EqualTo(poolId));
            Assert.That(factoryProbe.BackendHttpSettingsId, Is.EqualTo(settingsId));
            var probe = new ApplicationGatewayOnDemandProbe { IsProbeProxyProtocolHeaderEnabled = enabled };
            Assert.That(probe.IsProbeProxyProtocolHeaderEnabled, Is.EqualTo(enabled));

            BinaryData data = ModelReaderWriter.Write(probe, ModelReaderWriterOptions.Json);
            using JsonDocument json = JsonDocument.Parse(data.ToString());
            Assert.That(json.RootElement.EnumerateObject().Count(p => p.Name == "enableProbeProxyProtocolHeader"), Is.EqualTo(enabled.HasValue ? 1 : 0));
            Assert.That(json.RootElement.TryGetProperty("isProbeProxyProtocolHeaderEnabled", out _), Is.False);
            var roundTrip = ModelReaderWriter.Read<ApplicationGatewayOnDemandProbe>(data, ModelReaderWriterOptions.Json);
            Assert.That(roundTrip.IsProbeProxyProtocolHeaderEnabled, Is.EqualTo(probe.IsProbeProxyProtocolHeaderEnabled));
        }

        [Test]
        public void ReleasedProbeNameNeedsNoDeprecatedAlias()
        {
            Type type = typeof(ApplicationGatewayOnDemandProbe);
            Assert.That(type.GetProperty(nameof(ApplicationGatewayOnDemandProbe.IsProbeProxyProtocolHeaderEnabled)).GetCustomAttribute<ObsoleteAttribute>(), Is.Null);
            Assert.That(type.GetProperty("EnableProbeProxyProtocolHeader"), Is.Null);
        }

        [Test]
        public void ReleasedProtectedConstructorsRemainCallable()
        {
            Assert.That(new DerivedActiveRule(), Is.InstanceOf<ActiveBaseSecurityAdminRule>());
            Assert.That(new DerivedFirewallRule(), Is.InstanceOf<ApplicationGatewayFirewallRule>());
            Assert.That(new DerivedFirewallRuleGroup(), Is.InstanceOf<ApplicationGatewayFirewallRuleGroup>());
            Assert.That(new DerivedFirewallRuleSet(), Is.InstanceOf<ApplicationGatewayFirewallRuleSet>());
            Assert.That(new DerivedPrivateLinkResource(), Is.InstanceOf<ApplicationGatewayPrivateLinkResource>());
        }

        [Test]
        public void LegacySslOptionsRetainsFactoryAndResourceTypePersistence()
        {
#pragma warning disable CS0618 // This type is intentionally retained for binary compatibility.
            var resourceType = new ResourceType("Microsoft.Network/applicationGatewayAvailableSslOptions");
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000001/providers/Microsoft.Network/applicationGatewayAvailableSslOptions/default");
            var options = ArmNetworkModelFactory.ApplicationGatewayAvailableSslOptionsInfo(
                id: id,
                name: "default",
                resourceType: resourceType,
                predefinedPolicies: new[] { new WritableSubResource() },
                defaultPolicy: ApplicationGatewaySslPolicyName.AppGwSslPolicy20150501,
                availableCipherSuites: new[] { ApplicationGatewaySslCipherSuite.TlsDHERsaWithAes128GcmSha256 },
                availableProtocols: new[] { ApplicationGatewaySslProtocol.Tls1_2 });
            Assert.That(options.PredefinedPolicies, Has.Count.EqualTo(1));
            Assert.That(options.AvailableCipherSuites, Has.Count.EqualTo(1));
            Assert.That(options.AvailableProtocols, Has.Count.EqualTo(1));
            Assert.That(options.DefaultPolicy, Is.EqualTo(ApplicationGatewaySslPolicyName.AppGwSslPolicy20150501));
            Assert.That(options.ResourceType, Is.EqualTo(resourceType));
            BinaryData data = ModelReaderWriter.Write(options, ModelReaderWriterOptions.Json);
            var roundTrip = ModelReaderWriter.Read<ApplicationGatewayAvailableSslOptionsInfo>(data, ModelReaderWriterOptions.Json);
            Assert.That(roundTrip.Id, Is.EqualTo(id));
            Assert.That(roundTrip.Name, Is.EqualTo("default"));
            Assert.That(roundTrip.ResourceType, Is.EqualTo(resourceType));
            Type type = typeof(ApplicationGatewayAvailableSslOptionsInfo);
            Assert.That(type.GetProperty("ResourceType").DeclaringType, Is.EqualTo(typeof(NetworkTrackedResourceData)));
            Assert.That(type.GetProperty("ResourceType").PropertyType, Is.EqualTo(typeof(ResourceType?)));
            Assert.That(type.GetCustomAttribute<ObsoleteAttribute>(), Is.Not.Null);
            Assert.That(type.GetCustomAttribute<EditorBrowsableAttribute>().State, Is.EqualTo(EditorBrowsableState.Never));
#pragma warning restore CS0618
        }

        private sealed class DerivedActiveRule : ActiveBaseSecurityAdminRule
        {
            public DerivedActiveRule() : base() { }
        }

        private sealed class DerivedFirewallRule : ApplicationGatewayFirewallRule
        {
            public DerivedFirewallRule() : base() { }
        }

        private sealed class DerivedFirewallRuleGroup : ApplicationGatewayFirewallRuleGroup
        {
            public DerivedFirewallRuleGroup() : base() { }
        }

        private sealed class DerivedFirewallRuleSet : ApplicationGatewayFirewallRuleSet
        {
            public DerivedFirewallRuleSet() : base() { }
        }

        private sealed class DerivedPrivateLinkResource : ApplicationGatewayPrivateLinkResource
        {
            public DerivedPrivateLinkResource() : base() { }
        }
    }
}
