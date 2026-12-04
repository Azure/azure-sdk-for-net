// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using NUnit.Framework;

namespace Azure.Generator.Management.Tests.Providers
{
    internal class CollectionResultNamingTests
    {
        [TestCase(false)]
        [TestCase(true)]
        public void RegularPageableHelperUsesUpstreamNestedNaming(bool isAsync)
        {
            var (plugin, client, methods, itemType) = CreateScenario();
            var helper = plugin.TypeFactory.ClientResponseApi.CreateClientCollectionResultDefinition(client, methods[0], itemType, isAsync);
            var expectedName = $"GetByManagementGroup{(isAsync ? "Async" : "")}CollectionResultOfT";

            Assert.That(helper.Name, Is.EqualTo(expectedName));
            Assert.That(helper.DeclaringTypeProvider, Is.SameAs(client));
            Assert.That(helper.Constructors.Single().Signature.Type.Name, Is.EqualTo(expectedName));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ArrayCollectionResultHelperUsesNestedNamingAndPerClientCollisionTracking(bool isAsync)
        {
            var (plugin, client, methods, itemType) = CreateScenario();
            var suffix = isAsync ? "Async" : "";
            var managementClient = (ManagementClientProvider)client;
            var otherClient = (ManagementClientProvider)plugin.TypeFactory.CreateClient(InputFactory.Client("OtherChildResources", methods: methods))!;

            // Colliding with an existing regular paging helper on the same client appends suffix 2, 3, ...
            var pagingBaseName = $"GetByManagementGroup{suffix}CollectionResultOfT";
            Assert.That(managementClient.AllocateNestedCollectionResultName(pagingBaseName), Is.EqualTo($"{pagingBaseName}2"));
            Assert.That(managementClient.AllocateNestedCollectionResultName(pagingBaseName), Is.EqualTo($"{pagingBaseName}3"));

            // Colliding with existing client members (e.g., client name, property, REST method) appends a suffix.
            Assert.That(managementClient.AllocateNestedCollectionResultName(managementClient.Name), Is.EqualTo($"{managementClient.Name}2"));
            Assert.That(managementClient.AllocateNestedCollectionResultName("Pipeline"), Is.EqualTo("Pipeline2"));

            // Another client tracks collisions independently.
            var arrayBaseName = $"GetDependencies{suffix}CollectionResultOfT";
            Assert.That(managementClient.AllocateNestedCollectionResultName(arrayBaseName), Is.EqualTo(arrayBaseName));
            Assert.That(otherClient.AllocateNestedCollectionResultName(arrayBaseName), Is.EqualTo(arrayBaseName));

            var arrayOperation = InputFactory.Operation(
                "listDependencies",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(InputFactory.Model("Dependency", usage: InputModelTypeUsage.Output)))]);
            var arrayMethod = InputFactory.BasicServiceMethod("listDependencies", arrayOperation);
            var helper = new ArrayResponseCollectionResultDefinition(client, arrayMethod, itemType, isAsync, [], client);

            Assert.That(helper.Name, Is.EqualTo($"ListDependencies{suffix}CollectionResultOfT"));
            Assert.That(helper.DeclaringTypeProvider, Is.SameAs(client));
            Assert.That(helper.Type.Namespace, Is.EqualTo(client.Type.Namespace));
            Assert.That(helper.RelativeFilePath, Is.EqualTo(Path.Combine("src", "Generated", $"{client.Name}.Collections.cs")));
            Assert.That(helper.Constructors.Single().Signature.Type.Name, Is.EqualTo($"ListDependencies{suffix}CollectionResultOfT"));
        }

        [TestCase(false, false)]
        [TestCase(false, true)]
        [TestCase(true, false)]
        [TestCase(true, true)]
        public void ArrayCollectionResultAvoidsCollisionWithNestedCodeGenTypeAlias(bool isAsync, bool renamedFirst)
        {
            var suffix = isAsync ? "Async" : "";
            var source = $$"""
                namespace Microsoft.TypeSpec.Generator.Customizations
                {
                    internal class CodeGenTypeAttribute : System.Attribute
                    {
                        public CodeGenTypeAttribute(string name) { }
                    }
                }
                namespace Samples
                {
                    internal partial class ManagementGroupChildResources
                    {
                        [Microsoft.TypeSpec.Generator.Customizations.CodeGenType("GetAll{{suffix}}CollectionResultOfT")]
                        internal partial class GetOther{{suffix}}CollectionResultOfT
                        {
                            internal string CustomMember => "preserved";
                        }
                    }
                }
                """;
            var (_, client, _, itemType) = CreateScenario(customizationSources: [source]);
            var dependency = InputFactory.Model("Dependency", usage: InputModelTypeUsage.Output);
            var getAllOp = InputFactory.Operation("getAll", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var getOtherOp = InputFactory.Operation("getOther", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var getAllMethod = InputFactory.BasicServiceMethod("getAll", getAllOp);
            var getOtherMethod = InputFactory.BasicServiceMethod("getOther", getOtherOp);

            ArrayResponseCollectionResultDefinition renamed;
            ArrayResponseCollectionResultDefinition colliding;
            if (renamedFirst)
            {
                renamed = new ArrayResponseCollectionResultDefinition(client, getAllMethod, itemType, isAsync, [], client);
                colliding = new ArrayResponseCollectionResultDefinition(client, getOtherMethod, itemType, isAsync, [], client);
            }
            else
            {
                colliding = new ArrayResponseCollectionResultDefinition(client, getOtherMethod, itemType, isAsync, [], client);
                renamed = new ArrayResponseCollectionResultDefinition(client, getAllMethod, itemType, isAsync, [], client);
            }

            Assert.That(renamed.Name, Is.EqualTo($"GetOther{suffix}CollectionResultOfT"));
            Assert.That(renamed.CustomCodeView, Is.Not.Null);
            Assert.That(renamed.CustomCodeView!.Properties.Select(p => p.Name), Does.Contain("CustomMember"));
            Assert.That(colliding.Name, Is.EqualTo($"GetOther{suffix}CollectionResultOfT2"));
            Assert.That(colliding.CustomCodeView, Is.Null);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ArrayCollectionResultPreservesSameNamePartialAndAvoidsCustomMembers(bool isAsync)
        {
            var suffix = isAsync ? "Async" : "";
            var source = $$"""
                namespace Samples
                {
                    internal partial class ManagementGroupChildResources
                    {
                        internal partial class GetDependencies{{suffix}}CollectionResultOfT
                        {
                            internal string CustomMember => "preserved";
                        }

                        internal int GetBlocked{{suffix}}CollectionResultOfT { get; }

                        internal class GetNonPartial{{suffix}}CollectionResultOfT { }
                    }
                }
                """;
            var (_, client, _, itemType) = CreateScenario(customizationSources: [source]);
            var dependency = InputFactory.Model("Dependency", usage: InputModelTypeUsage.Output);

            var partialOp = InputFactory.Operation("getDependencies", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var blockedOp = InputFactory.Operation("getBlocked", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var nonPartialOp = InputFactory.Operation("getNonPartial", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);

            var partialHelper = new ArrayResponseCollectionResultDefinition(client, InputFactory.BasicServiceMethod("getDependencies", partialOp), itemType, isAsync, [], client);
            var blockedHelper = new ArrayResponseCollectionResultDefinition(client, InputFactory.BasicServiceMethod("getBlocked", blockedOp), itemType, isAsync, [], client);
            var nonPartialHelper = new ArrayResponseCollectionResultDefinition(client, InputFactory.BasicServiceMethod("getNonPartial", nonPartialOp), itemType, isAsync, [], client);

            Assert.That(partialHelper.Name, Is.EqualTo($"GetDependencies{suffix}CollectionResultOfT"));
            Assert.That(partialHelper.CustomCodeView, Is.Not.Null);
            Assert.That(partialHelper.CustomCodeView!.Properties.Select(p => p.Name), Does.Contain("CustomMember"));
            Assert.That(blockedHelper.Name, Is.EqualTo($"GetBlocked{suffix}CollectionResultOfT2"));
            Assert.That(nonPartialHelper.Name, Is.EqualTo($"GetNonPartial{suffix}CollectionResultOfT2"));
        }

        private static (ManagementClientGenerator Plugin, ClientProvider Client, InputPagingServiceMethod[] Methods, CSharpType ItemType) CreateScenario(IEnumerable<string>? customizationSources = null)
        {
            var item = InputFactory.Model("ManagementGroupChildResourceData", usage: InputModelTypeUsage.Output);
            var page = InputFactory.Model("ChildResourceListResult", usage: InputModelTypeUsage.Output, properties:
            [
                InputFactory.Property("value", InputFactory.Array(item)),
                InputFactory.Property("nextLink", InputPrimitiveType.String)
            ]);
            var operation = InputFactory.Operation(
                "GetByManagementGroup",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: page)]);
            var method = InputFactory.PagingServiceMethod(
                operation.Name,
                operation,
                pagingMetadata: InputFactory.NextLinkPagingMetadata("value", "nextLink", InputResponseLocation.Body));
            var inputClient = InputFactory.Client("ManagementGroupChildResources", methods: [method]);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                clients: () => [inputClient], inputModels: () => [item, page], customizationSources: customizationSources).Object;
            var client = plugin.TypeFactory.CreateClient(inputClient)!;
            var itemType = plugin.TypeFactory.CreateCSharpType(item)!;
            return (plugin, client, [method], itemType);
        }
    }
}
