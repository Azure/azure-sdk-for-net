// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.ResourceManager.NetworkSecurity.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.NetworkSecurity.Tests
{
    public class AgentFabricModelSerializationTests
    {
        [TestCase(60, "J")]
        [TestCase(61, "J")]
        [TestCase(int.MaxValue, "J")]
        [TestCase(60, "W")]
        [TestCase(61, "W")]
        [TestCase(int.MaxValue, "W")]
        public void TrustBundleCacheValidityPreservesIntegerSecondsAndReadOnlyWireBehavior(int seconds, string format)
        {
            var options = new ModelReaderWriterOptions(format);
            var properties = ModelReaderWriter.Read<EgressTrustBundleProperties>(
                BinaryData.FromString($"{{\"cacheValiditySeconds\":{seconds}}}"), options);
            TimeSpan cacheValidity = properties.CacheValidity;
            Assert.That(cacheValidity, Is.EqualTo(TimeSpan.FromSeconds(seconds)));

            var factoryModel = ArmNetworkSecurityModelFactory.EgressTrustBundleProperties(cacheValidity: cacheValidity);
            BinaryData serialized = ModelReaderWriter.Write(factoryModel, options);
            using var document = JsonDocument.Parse(serialized);
            if (format == "J")
            {
                Assert.That(document.RootElement.GetProperty("cacheValiditySeconds").GetInt32(), Is.EqualTo(seconds));
                var roundTrip = ModelReaderWriter.Read<EgressTrustBundleProperties>(serialized, options);
                Assert.That(roundTrip.CacheValidity, Is.EqualTo(cacheValidity));
            }
            else
            {
                Assert.That(document.RootElement.TryGetProperty("cacheValiditySeconds", out _), Is.False);
            }
        }

        [TestCase("J")]
        [TestCase("W")]
        public void PolicyGroupRoundTripsPolicyTypesAndNestedSelectors(string format)
        {
            const string json = """
                {
                  "location": "eastus",
                  "properties": {
                    "networkSecurityPolicies": [
                      {
                        "type": "FqdnFiltering",
                        "ports": [443],
                        "source": {"type":"AddressPrefixes","prefixes":["10.0.0.0/24"]},
                        "destination": {"type":"Fqdns","fqdns":["api.contoso.com"]}
                      },
                      {
                        "type": "UrlFiltering",
                        "defaultAction": "Deny",
                        "source": {"type":"WorkloadIdPatterns","patterns":["spiffe://contoso/fabric/*"]},
                        "destination": {"type":"Fqdns","fqdns":["api.contoso.com"]},
                        "rules": [{"name":"allow-api","priority":1,"hostname":"api.contoso.com","method":"GET","paths":["/api/*"],"action":"Allow"}]
                      },
                      {
                        "type": "Mcp",
                        "defaultAction": "Deny",
                        "source": {"type":"AddressPrefixes","prefixes":["10.0.1.0/24"]},
                        "destination": {"type":"WorkloadIdPatterns","patterns":["spiffe://contoso/fabric/server"]},
                        "rules": [{"name":"allow-tool","priority":1,"action":"Allow","matchingConditions":{"destinations":{"serverFqdns":["tools.contoso.com"],"toolMatching":{"names":{"values":["search"],"matchType":"ExactMatch"}}}}}]
                      },
                      {
                        "type": "TlsInspection",
                        "source": {"type":"WorkloadIdPatterns","patterns":["spiffe://contoso/fabric/client"]},
                        "certificate": {"mode":"AzureManagedCA"},
                        "rules": [{"name":"inspect-api","priority":1,"action":"Inspect","destinations":[{"type":"Fqdns","fqdns":["api.contoso.com"]}]}]
                      },
                      {
                        "type": "ContentInspection",
                        "source": {"type":"AddressPrefixes","prefixes":["10.0.2.0/24"]},
                        "promptInjectionProtection": {"promptLocations":["$.prompt"],"onDetection":"BlockAndAlert"}
                      }
                    ]
                  }
                }
                """;
            var options = new ModelReaderWriterOptions(format);
            var group = ModelReaderWriter.Read<NetworkSecurityPolicyGroupData>(BinaryData.FromString(json), options);

            BinaryData serialized = ModelReaderWriter.Write(group, options);
            using var document = JsonDocument.Parse(serialized);
            var policies = document.RootElement.GetProperty("properties").GetProperty("networkSecurityPolicies");
            Assert.That(policies.GetArrayLength(), Is.EqualTo(5));
            string[] discriminators = { "FqdnFiltering", "UrlFiltering", "Mcp", "TlsInspection", "ContentInspection" };
            for (int i = 0; i < discriminators.Length; i++)
            {
                Assert.That(policies[i].GetProperty("type").GetString(), Is.EqualTo(discriminators[i]));
            }
            Assert.That(policies[1].GetProperty("rules")[0].GetProperty("method").GetString(), Is.EqualTo("GET"));
            Assert.That(policies[2].GetProperty("rules")[0].GetProperty("matchingConditions")
                .GetProperty("destinations").GetProperty("toolMatching").GetProperty("names")
                .GetProperty("values")[0].GetString(), Is.EqualTo("search"));
            Assert.That(policies[3].GetProperty("certificate").GetProperty("mode").GetString(), Is.EqualTo("AzureManagedCA"));

            var roundTrip = ModelReaderWriter.Read<NetworkSecurityPolicyGroupData>(serialized, options);
            var recovered = roundTrip.Properties.NetworkSecurityPolicies;
            Assert.That(recovered, Has.Count.EqualTo(5));
            Assert.That(recovered[0], Is.TypeOf<FqdnFilteringPolicy>());
            Assert.That(recovered[1], Is.TypeOf<UrlFilteringPolicy>());
            Assert.That(recovered[2], Is.TypeOf<McpPolicy>());
            Assert.That(recovered[3], Is.TypeOf<TlsInspectionPolicy>());
            Assert.That(recovered[4], Is.TypeOf<ContentInspectionPolicy>());

            var fqdn = (FqdnFilteringPolicy)recovered[0];
            Assert.That(fqdn.Source, Is.TypeOf<FqdnFilteringAddressPrefixesSource>());
            Assert.That(((FqdnFilteringAddressPrefixesSource)fqdn.Source).Prefixes, Is.EqualTo(new[] { "10.0.0.0/24" }));
            Assert.That(fqdn.Destination, Is.TypeOf<FqdnFilteringFqdnsDestination>());
            Assert.That(((FqdnFilteringFqdnsDestination)fqdn.Destination).Fqdns, Is.EqualTo(new[] { "api.contoso.com" }));

            var url = (UrlFilteringPolicy)recovered[1];
            Assert.That(url.Source, Is.TypeOf<UrlFilteringWorkloadIdPatternsSource>());
            Assert.That(((UrlFilteringWorkloadIdPatternsSource)url.Source).Patterns, Is.EqualTo(new[] { "spiffe://contoso/fabric/*" }));
            Assert.That(url.Destination, Is.TypeOf<UrlFilteringFqdnsDestination>());
            Assert.That(url.Rules[0].Paths, Is.EqualTo(new[] { "/api/*" }));
            Assert.That(url.Rules[0].Method, Is.EqualTo(UrlFilteringHttpMethod.Get));

            var mcp = (McpPolicy)recovered[2];
            Assert.That(mcp.Source, Is.TypeOf<McpPolicyAddressPrefixesSource>());
            Assert.That(mcp.Destination, Is.TypeOf<McpPolicyWorkloadIdPatternsDestination>());
            Assert.That(((McpPolicyWorkloadIdPatternsDestination)mcp.Destination).Patterns, Is.EqualTo(new[] { "spiffe://contoso/fabric/server" }));
            Assert.That(mcp.Rules[0].MatchingConditionsDestinations.ToolMatching.Names.Values, Is.EqualTo(new[] { "search" }));

            var tls = (TlsInspectionPolicy)recovered[3];
            Assert.That(tls.Source, Is.TypeOf<TlsInspectionPolicyWorkloadIdPatternsSource>());
            Assert.That(tls.Certificate, Is.TypeOf<AzureManagedCaCertificate>());
            Assert.That(tls.Rules[0].Destinations[0], Is.TypeOf<TlsInspectionRuleFqdnsDestination>());
            Assert.That(((TlsInspectionRuleFqdnsDestination)tls.Rules[0].Destinations[0]).Fqdns, Is.EqualTo(new[] { "api.contoso.com" }));

            var content = (ContentInspectionPolicy)recovered[4];
            Assert.That(content.Source, Is.TypeOf<ContentInspectionPolicyAddressPrefixesSource>());
            Assert.That(((ContentInspectionPolicyAddressPrefixesSource)content.Source).Prefixes, Is.EqualTo(new[] { "10.0.2.0/24" }));
            Assert.That(content.PromptInjectionProtection.OnDetection, Is.EqualTo(PromptInjectionOnDetection.BlockAndAlert));
            Assert.That(content.PromptInjectionProtection.PromptLocations, Is.EqualTo(new[] { "$.prompt" }));
        }

        [TestCase("J")]
        [TestCase("W")]
        public void PolicyGroupAcceptsUnknownPolicyAndSelectorDiscriminators(string format)
        {
            const string json = """
                {
                  "location": "eastus",
                  "properties": {
                    "networkSecurityPolicies": [
                      {"type":"FuturePolicy","configuration":{"enabled":true}},
                      {"type":"ContentInspection","source":{"type":"FutureSelector","selector":"future-value"}}
                    ]
                  }
                }
                """;
            var options = new ModelReaderWriterOptions(format);
            var group = ModelReaderWriter.Read<NetworkSecurityPolicyGroupData>(BinaryData.FromString(json), options);
            Assert.That(group.Properties.NetworkSecurityPolicies, Has.Count.EqualTo(2));
            Assert.That(group.Properties.NetworkSecurityPolicies[0].Type.ToString(), Is.EqualTo("FuturePolicy"));
            var content = (ContentInspectionPolicy)group.Properties.NetworkSecurityPolicies[1];
            Assert.That(content.Source.Type.ToString(), Is.EqualTo("FutureSelector"));
            Assert.That(content.Source, Is.Not.TypeOf<ContentInspectionPolicyAddressPrefixesSource>());
            Assert.That(content.Source, Is.Not.TypeOf<ContentInspectionPolicyWorkloadIdPatternsSource>());

            BinaryData serialized = ModelReaderWriter.Write(group, options);
            using var document = JsonDocument.Parse(serialized);
            var policies = document.RootElement.GetProperty("properties").GetProperty("networkSecurityPolicies");
            Assert.That(policies[0].GetProperty("type").GetString(), Is.EqualTo("FuturePolicy"));
            Assert.That(policies[1].GetProperty("source").GetProperty("type").GetString(), Is.EqualTo("FutureSelector"));
            if (format == "J")
            {
                Assert.That(policies[0].GetProperty("configuration").GetProperty("enabled").GetBoolean(), Is.True);
                Assert.That(policies[1].GetProperty("source").GetProperty("selector").GetString(), Is.EqualTo("future-value"));
            }
            else
            {
                Assert.That(policies[0].TryGetProperty("configuration", out _), Is.False);
                Assert.That(policies[1].GetProperty("source").TryGetProperty("selector", out _), Is.False);
            }

            var roundTrip = ModelReaderWriter.Read<NetworkSecurityPolicyGroupData>(serialized, options);
            Assert.That(roundTrip.Properties.NetworkSecurityPolicies[0].GetType(),
                Is.EqualTo(group.Properties.NetworkSecurityPolicies[0].GetType()));
            Assert.That(((ContentInspectionPolicy)roundTrip.Properties.NetworkSecurityPolicies[1]).Source.GetType(),
                Is.EqualTo(content.Source.GetType()));
        }
    }
}
