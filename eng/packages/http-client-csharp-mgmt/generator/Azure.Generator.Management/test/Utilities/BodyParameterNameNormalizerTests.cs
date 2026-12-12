// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Models;
using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.Generator.Management.Utilities;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;

namespace Azure.Generator.Management.Tests.Utilities
{
    internal class BodyParameterNameNormalizerTests
    {
        [TestCase("IPAddress", "ipAddress")]
        [TestCase("IPv4Address", "ipv4Address")]
        [TestCase("IPv6Address", "ipv6Address")]
        [TestCase("IPV4Address", "ipV4Address")]
        [TestCase("IPV6Address", "ipV6Address")]
        [TestCase("IpAddress", "ipAddress")]
        [TestCase("Ipv4Address", "ipv4Address")]
        [TestCase("Ipv6Address", "ipv6Address")]
        [TestCase("IpV4Address", "ipv4Address")]
        [TestCase("IpV6Address", "ipv6Address")]
        [TestCase("DBAccount", "dbAccount")]
        [TestCase("OSProfile", "osProfile")]
        [TestCase("SourceIpAddress", "sourceIPAddress")]
        [TestCase("SourceDbAccount", "sourceDBAccount")]
        [TestCase("SourceOsProfile", "sourceOSProfile")]
        [TestCase("SourceIpv4Address", "sourceIPv4Address")]
        [TestCase("SourceIpv6Address", "sourceIPv6Address")]
        [TestCase("SourceIpV4Address", "sourceIPv4Address")]
        [TestCase("IpAddressIpAddress", "ipAddressIPAddress")]
        [TestCase("IpIpAddress", "ipIPAddress")]
        [TestCase("IPIPAddress", "ipIPAddress")]
        [TestCase("DBDBAccount", "dbDBAccount")]
        [TestCase("OSOSProfile", "osOSProfile")]
        [TestCase("SourceIPIpAddress", "sourceIPIPAddress")]
        [TestCase("DbAccountDbAccount", "dbAccountDBAccount")]
        [TestCase("OsProfileOsProfile", "osProfileOSProfile")]
        [TestCase("Ipv4AddressIpv6Address", "ipv4AddressIPv6Address")]
        [TestCase("SourceIpsecPolicy", "sourceIpsecPolicy")]
        [TestCase("SourceIpv4address", "sourceIpv4address")]
        [TestCase("IpsecPolicy", "ipsecPolicy")]
        [TestCase("DbcConfiguration", "dbcConfiguration")]
        [TestCase("Ostrich", "ostrich")]
        [TestCase("WidgetPatch", "patch")]
        [TestCase("IPDetails", "details")]
        [TestCase("IPv4Data", "data")]
        [TestCase("IPv6Content", "content")]
        [TestCase("IPParameters", "content")]
        [TestCase("DBRequest", "content")]
        [TestCase("OSOptions", "content")]
        [TestCase("IPInfo", "content")]
        [TestCase("IPv4Input", "content")]
        public void NormalizesTypeDerivedBodyName(string typeName, string expected)
        {
            var parameter = CreateParameter(typeName);

            Assert.That(BodyParameterNameNormalizer.GetNormalizedBodyParameterName(parameter), Is.EqualTo(expected));
            Assert.That(parameter.WireInfo.SerializedName, Is.EqualTo("parameters"));
        }

        [TestCase("patch")]
        [TestCase("details")]
        [TestCase("data")]
        [TestCase("content")]
        [TestCase("iPv4Address")]
        [TestCase("iPv6Address")]
        public void LeavesNonFallbackNamesUnchanged(string name)
        {
            var parameter = CreateParameter("IPv4Address", name);

            Assert.That(BodyParameterNameNormalizer.GetNormalizedBodyParameterName(parameter), Is.EqualTo(name));
        }

        [Test]
        public void IgnoresNonBodyParameters()
        {
            var parameter = CreateParameter("IPAddress", location: ParameterLocation.Path);

            Assert.That(BodyParameterNameNormalizer.GetNormalizedBodyParameterName(parameter), Is.Null);
        }

        [TestCase("ExecuteGovernanceRuleParams", "executeGovernanceRuleParams")]
        [TestCase("ThreatIntelligenceFilteringCriteria", "threatIntelligenceFilteringCriteria")]
        [TestCase("DataConnectorsCheckRequirements", "dataConnectorsCheckRequirements")]
        [TestCase("rule_params", "ruleParams")]
        [TestCase("rule-params", "ruleParams")]
        [TestCase("_BodyParams", "bodyParams")]
        public void NormalizesPascalCaseBodyParameterNames(string name, string expected)
        {
            var parameter = CreateParameter("ExecuteGovernanceRuleParams", name);

            Assert.That(BodyParameterNameNormalizer.GetNormalizedBodyParameterName(parameter), Is.EqualTo(expected));
        }

        [TestCase("IPv4Address")]
        [TestCase("WidgetPatch")]
        [TestCase("WidgetContent")]
        public void PreservesExactBodyNames(string typeName)
        {
            var model = InputFactory.Model(typeName);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var input = InputFactory.MethodParameter("parameters", model, isRequired: true);
            typeof(InputParameter).GetProperty(nameof(InputParameter.IsExactName))!.SetValue(input, true);
            var parameter = new ParameterProvider(input);

            Assert.That(BodyParameterNameNormalizer.GetNormalizedBodyParameterName(parameter), Is.EqualTo("parameters"));
        }

        [TestCase("ExecuteGovernanceRuleParams")]
        [TestCase("ThreatIntelligenceFilteringCriteria")]
        [TestCase("DataConnectorsCheckRequirements")]
        public void PreservesExactPascalCaseBodyNames(string name)
        {
            var model = InputFactory.Model(name);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            var input = InputFactory.MethodParameter(name, model, isRequired: true);
            typeof(InputParameter).GetProperty(nameof(InputParameter.IsExactName))!.SetValue(input, true);
            var parameter = new ParameterProvider(input);

            Assert.That(BodyParameterNameNormalizer.GetNormalizedBodyParameterName(parameter), Is.EqualTo(name));
        }

        [Test]
        public void OperationBodyNormalizesOrdinaryPascalCaseNamesAndPreservesExactAndContractNames(
            [Values("ExecuteGovernanceRuleParams", "ThreatIntelligenceFilteringCriteria", "DataConnectorsCheckRequirements")] string parameterName,
            [Values] bool async,
            [Values] bool exact,
            [Values] bool hasContract)
        {
            var (client, resourceModels) = InputResourceData.ClientWithResource();
            var model = InputFactory.Model(parameterName);
            var methodName = async ? "ExecuteAsync" : "Execute";
            var contractSource = $$"""
                namespace Samples.Models { public class {{parameterName}} { } }
                namespace Samples
                {
                    public class ResponseTypeResource
                    {
                        public void {{methodName}}(Samples.Models.{{parameterName}} {{parameterName}}, System.Threading.CancellationToken cancellationToken = default) { }
                    }
                }
                """;
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [.. resourceModels, model],
                clients: () => [client],
                lastContractCompilation: hasContract ? () => Helpers.BuildCompilation([("Contract.cs", contractSource)]) : null);
            var resource = plugin.Object.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().Single();
            var input = InputFactory.MethodParameter(parameterName, model, isRequired: true, location: InputRequestLocation.Body);
            typeof(InputParameter).GetProperty(nameof(InputParameter.IsExactName))!.SetValue(input, exact);
            var parameter = new ParameterProvider(input);
            var convenience = new MethodProvider(
                new MethodSignature(methodName, null, MethodSignatureModifiers.Public, null, null, [parameter, KnownParameters.CancellationTokenParameter]),
                MethodBodyStatement.Empty,
                resource);
            var serviceMethod = InputFactory.BasicServiceMethod(
                "execute",
                InputFactory.Operation("execute", httpMethod: "POST", parameters: [InputFactory.BodyParameter(parameterName, model)]),
                parameters: [input]);

            var parameters = OperationMethodParameterHelper.GetOperationMethodParameters(
                serviceMethod, convenience, new ParameterContextRegistry([]), resource, methodName: methodName);

            var expected = exact || hasContract
                ? parameterName
                : char.ToLowerInvariant(parameterName[0]) + parameterName[1..];
            Assert.That(parameters[0].Name, Is.EqualTo(expected));
            Assert.That(((VariableExpression)parameters[0]).ToDisplayString(), Is.EqualTo(expected));
            Assert.That(parameters[0].InputParameter, Is.SameAs(input));
            Assert.That(parameters[0].WireInfo, Is.SameAs(parameter.WireInfo));
            Assert.That(parameter.Name, Is.EqualTo(parameterName), "The shared convenience parameter must not be mutated.");
        }

        [Test]
        public void MockableAndExtensionBodyParametersNormalizePascalCaseNames(
            [Values("POST", "DELETE")] string httpMethod,
            [Values] bool exact,
            [Values] bool hasContract)
        {
            const string parameterName = "ExecuteGovernanceRuleParams";
            const string camelCaseName = "executeGovernanceRuleParams";
            var bodyModel = InputFactory.Model(
                parameterName,
                usage: InputModelTypeUsage.Input | InputModelTypeUsage.Json,
                properties: [InputFactory.Property("override", InputPrimitiveType.Boolean)]);
            var subscriptionIdParam = InputFactory.PathParameter("subscriptionId", InputPrimitiveType.String, isRequired: true);
            var subscriptionIdMethodParam = InputFactory.MethodParameter("subscriptionId", InputPrimitiveType.String, isRequired: true, location: InputRequestLocation.Path);
            var bodyParam = InputFactory.BodyParameter(parameterName, bodyModel, isRequired: true);
            var bodyMethodParam = InputFactory.MethodParameter(parameterName, bodyModel, isRequired: true, location: InputRequestLocation.Body);
            typeof(InputParameter).GetProperty(nameof(InputParameter.IsExactName))!.SetValue(bodyParam, exact);
            typeof(InputParameter).GetProperty(nameof(InputParameter.IsExactName))!.SetValue(bodyMethodParam, exact);

            var operation = InputFactory.Operation(
                "Execute",
                httpMethod: httpMethod,
                path: "/subscriptions/{subscriptionId}/providers/Microsoft.Tests/execute",
                parameters: [subscriptionIdParam, bodyParam],
                responses: [InputFactory.OperationResponse(statusCodes: [200])]);
            var serviceMethod = InputFactory.BasicServiceMethod(
                "Execute",
                operation,
                parameters: [subscriptionIdMethodParam, bodyMethodParam],
                crossLanguageDefinitionId: "Test.Execute");
            var decorator = new InputDecoratorInfo(
                "Azure.ClientGenerator.Core.@armProviderSchema",
                new Dictionary<string, BinaryData>
                {
                    ["resources"] = BinaryData.FromObjectAsJson(Array.Empty<object>()),
                    ["nonResourceMethods"] = BinaryData.FromObjectAsJson(new[]
                    {
                        new
                        {
                            methodId = serviceMethod.CrossLanguageDefinitionId,
                            scope = new
                            {
                                kind = "Subscription",
                                scopeIdPattern = "/subscriptions/{subscriptionId}",
                                scopeResourceType = "Microsoft.Resources/subscriptions"
                            }
                        }
                    })
                });
            var client = InputFactory.Client("TestClient", methods: [serviceMethod], decorators: [decorator]);
            var contractSource = $$"""
                namespace Samples.Models { public class {{parameterName}} { } }
                namespace Samples.Mocking
                {
                    public partial class MockableSamplesSubscriptionResource
                    {
                        public virtual Azure.Response Execute(Samples.Models.{{parameterName}} {{parameterName}}, System.Threading.CancellationToken cancellationToken = default) => throw null;
                        public virtual System.Threading.Tasks.Task<Azure.Response> ExecuteAsync(Samples.Models.{{parameterName}} {{parameterName}}, System.Threading.CancellationToken cancellationToken = default) => throw null;
                    }
                }
                """;
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [bodyModel],
                clients: () => [client],
                lastContractCompilation: hasContract ? () => Helpers.BuildCompilation([("Contract.cs", contractSource)]) : null);

            var expected = exact || hasContract ? parameterName : camelCaseName;
            var mockable = plugin.Object.OutputLibrary.MockableResourceProviders.Single(p => p.Name == "MockableSamplesSubscriptionResource");
            var renderedMockable = new TypeProviderWriter(mockable).Write().Content;
            Assert.That(renderedMockable, Does.Contain($"Execute(global::Samples.Models.{parameterName} {expected},"));
            Assert.That(renderedMockable, Does.Contain($"ExecuteAsync(global::Samples.Models.{parameterName} {expected},"));

            var extension = plugin.Object.OutputLibrary.ExtensionProvider;
            var renderedExtension = new TypeProviderWriter(extension).Write().Content;
            Assert.That(renderedExtension, Does.Contain($"Execute(this global::Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, global::Samples.Models.{parameterName} {expected},"));
            Assert.That(renderedExtension, Does.Contain($"ExecuteAsync(this global::Azure.ResourceManager.Resources.SubscriptionResource subscriptionResource, global::Samples.Models.{parameterName} {expected},"));
        }

        [Test]
        public void OperationBodyPreservesContractNamesAndSourceMetadata(
            [Values("IPv4Address", "IPv6Address")] string typeName,
            [Values] bool custom,
            [Values] bool async,
            [Values] bool exact,
            [Values] bool uppercase)
        {
            var (client, resourceModels) = InputResourceData.ClientWithResource();
            var model = InputFactory.Model(typeName);
            var legacyName = uppercase ? typeName : typeName == "IPv4Address" ? "iPv4Address" : "iPv6Address";
            var methodName = async ? "ConfigureAsync" : "Configure";
            var source = $$"""
                namespace Samples.Models { public class {{typeName}} { } }
                namespace Samples
                {
                    public class ResponseTypeResource
                    {
                        public void {{methodName}}(Samples.Models.{{typeName}} {{legacyName}}, System.Threading.CancellationToken cancellationToken = default) { }
                    }
                }
                """;
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [.. resourceModels, model],
                clients: () => [client],
                customizationSources: custom ? [source] : null,
                lastContractCompilation: custom ? null : () => Helpers.BuildCompilation([("Contract.cs", source)]));
            var resource = plugin.Object.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().Single();
            var input = InputFactory.MethodParameter("parameters", model, isRequired: true);
            typeof(InputParameter).GetProperty(nameof(InputParameter.IsExactName))!.SetValue(input, exact);
            var parameter = new ParameterProvider(input);
            var convenience = new MethodProvider(
                new MethodSignature(methodName, null, MethodSignatureModifiers.Public, null, null, [parameter, KnownParameters.CancellationTokenParameter]),
                MethodBodyStatement.Empty,
                resource);
            var serviceMethod = InputFactory.BasicServiceMethod(
                "configure",
                InputFactory.Operation("configure", httpMethod: "POST", parameters: [InputFactory.BodyParameter("parameters", model)]),
                parameters: [input]);

            var parameters = OperationMethodParameterHelper.GetOperationMethodParameters(
                serviceMethod, convenience, new ParameterContextRegistry([]), resource, methodName: methodName);

            Assert.That(parameters[0].Name, Is.EqualTo(exact ? "parameters" : legacyName));
            Assert.That(((VariableExpression)parameters[0]).ToDisplayString(), Is.EqualTo(exact ? "parameters" : legacyName));
            Assert.That(parameters[0].InputParameter, Is.SameAs(input));
            Assert.That(parameters[0].WireInfo, Is.SameAs(parameter.WireInfo));
            Assert.That(parameter.Name, Is.EqualTo("parameters"), "The shared convenience parameter must not be mutated.");
        }

        private static ParameterProvider CreateParameter(string typeName, string name = "parameters", ParameterLocation location = ParameterLocation.Body)
        {
            var model = InputFactory.Model(typeName);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => [model]);
            return new ParameterProvider(name, $"The body.", plugin.Object.TypeFactory.CreateCSharpType(model)!, location: location);
        }
    }
}
