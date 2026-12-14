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
            var suffix = isAsync ? "Async" : "";
            var dependency = InputFactory.Model("Dependency", usage: InputModelTypeUsage.Output);
            var collidingOp1 = InputFactory.Operation(
                "getByManagementGroup",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var collidingOp2 = InputFactory.Operation(
                "getByManagementGroup",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var dependenciesOp = InputFactory.Operation(
                "listDependencies",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var collidingMethod1 = InputFactory.BasicServiceMethod("getByManagementGroup", collidingOp1);
            var collidingMethod2 = InputFactory.BasicServiceMethod("getByManagementGroup", collidingOp2);
            var dependenciesMethod = InputFactory.BasicServiceMethod("listDependencies", dependenciesOp);

            var otherDependenciesOp = InputFactory.Operation(
                "listDependencies",
                responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var otherDependenciesMethod = InputFactory.BasicServiceMethod("listDependencies", otherDependenciesOp);
            var otherInputClient = InputFactory.Client("OtherChildResources", methods: [otherDependenciesMethod]);

            var (plugin, client, _, itemType) = CreateScenario(
                additionalMethods: [collidingMethod1, collidingMethod2, dependenciesMethod],
                additionalClients: [otherInputClient],
                additionalModels: [dependency]);
            var otherClient = plugin.TypeFactory.CreateClient(otherInputClient)!;

            // Colliding with an existing regular paging helper on the same client appends suffix 2, 3, ...
            // deterministically in input operation order regardless of construction order, and survives Reset().
            var collidingHelper2 = new ArrayResponseCollectionResultDefinition(client, collidingMethod2, itemType, isAsync, []);
            var collidingHelper1 = new ArrayResponseCollectionResultDefinition(client, collidingMethod1, itemType, isAsync, []);
            var pagingBaseName = $"GetByManagementGroup{suffix}CollectionResultOfT";
            Assert.That(collidingHelper1.Name, Is.EqualTo($"{pagingBaseName}2"));
            Assert.That(collidingHelper2.Name, Is.EqualTo($"{pagingBaseName}3"));

            collidingHelper2.Reset();
            Assert.That(collidingHelper2.Name, Is.EqualTo($"{pagingBaseName}3"));

            // Another client tracks collisions independently.
            var helper = plugin.OutputLibrary.GetOrCreateArrayResponseCollectionResultDefinition(client, dependenciesMethod, itemType, isAsync, []);
            var deduplicatedHelper = plugin.OutputLibrary.GetOrCreateArrayResponseCollectionResultDefinition(client, dependenciesMethod, itemType, isAsync, []);
            var otherHelper = plugin.OutputLibrary.GetOrCreateArrayResponseCollectionResultDefinition(otherClient, otherDependenciesMethod, itemType, isAsync, []);

            Assert.That(deduplicatedHelper, Is.SameAs(helper));
            Assert.That(helper.Name, Is.EqualTo($"GetDependencies{suffix}CollectionResultOfT"));
            Assert.That(otherHelper.Name, Is.EqualTo($"GetDependencies{suffix}CollectionResultOfT"));
            Assert.That(helper.DeclaringTypeProvider, Is.SameAs(client));
            Assert.That(helper.Type.Namespace, Is.EqualTo(client.Type.Namespace));
            Assert.That(helper.RelativeFilePath, Is.EqualTo(Path.Combine("src", "Generated", $"{client.Name}.Collections.cs")));
            Assert.That(helper.Constructors.Single().Signature.Type.Name, Is.EqualTo($"GetDependencies{suffix}CollectionResultOfT"));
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
            var dependency = InputFactory.Model("Dependency", usage: InputModelTypeUsage.Output);
            var getAllOp = InputFactory.Operation("getAll", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var getOtherOp = InputFactory.Operation("getOther", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var getAllMethod = InputFactory.BasicServiceMethod("getAll", getAllOp);
            var getOtherMethod = InputFactory.BasicServiceMethod("getOther", getOtherOp);
            var (_, client, _, itemType) = CreateScenario(
                additionalMethods: [getAllMethod, getOtherMethod],
                additionalModels: [dependency],
                customizationSources: [source]);

            ArrayResponseCollectionResultDefinition renamed;
            ArrayResponseCollectionResultDefinition colliding;
            if (renamedFirst)
            {
                renamed = new ArrayResponseCollectionResultDefinition(client, getAllMethod, itemType, isAsync, []);
                colliding = new ArrayResponseCollectionResultDefinition(client, getOtherMethod, itemType, isAsync, []);
            }
            else
            {
                colliding = new ArrayResponseCollectionResultDefinition(client, getOtherMethod, itemType, isAsync, []);
                renamed = new ArrayResponseCollectionResultDefinition(client, getAllMethod, itemType, isAsync, []);
            }

            Assert.That(renamed.Name, Is.EqualTo($"GetOther{suffix}CollectionResultOfT"));
            Assert.That(renamed.CustomCodeView, Is.Not.Null);
            Assert.That(renamed.CustomCodeView!.Properties.Select(p => p.Name), Does.Contain("CustomMember"));
            Assert.That(colliding.Name, Is.EqualTo($"GetOther{suffix}CollectionResultOfT2"));
            Assert.That(colliding.CustomCodeView, Is.Null);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void ArrayCollectionResultAvoidsCustomClientMembers(bool isAsync)
        {
            var suffix = isAsync ? "Async" : "";
            var source = $$"""
                namespace Samples
                {
                    internal partial class ManagementGroupChildResources
                    {
                        internal int GetBlocked{{suffix}}CollectionResultOfT { get; }

                        internal class GetCustomNested{{suffix}}CollectionResultOfT { }
                    }
                }
                """;
            var dependency = InputFactory.Model("Dependency", usage: InputModelTypeUsage.Output);
            var blockedOp = InputFactory.Operation("getBlocked", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var customNestedOp = InputFactory.Operation("getCustomNested", responses: [InputFactory.OperationResponse(statusCodes: [200], bodytype: InputFactory.Array(dependency))]);
            var blockedMethod = InputFactory.BasicServiceMethod("getBlocked", blockedOp);
            var customNestedMethod = InputFactory.BasicServiceMethod("getCustomNested", customNestedOp);
            var (_, client, _, itemType) = CreateScenario(
                additionalMethods: [blockedMethod, customNestedMethod],
                additionalModels: [dependency],
                customizationSources: [source]);

            var blockedHelper = new ArrayResponseCollectionResultDefinition(client, blockedMethod, itemType, isAsync, []);
            var customNestedHelper = new ArrayResponseCollectionResultDefinition(client, customNestedMethod, itemType, isAsync, []);

            Assert.That(blockedHelper.Name, Is.EqualTo($"GetBlocked{suffix}CollectionResultOfT2"));
            Assert.That(customNestedHelper.Name, Is.EqualTo($"GetCustomNested{suffix}CollectionResultOfT2"));
        }

        private static (ManagementClientGenerator Plugin, ClientProvider Client, InputPagingServiceMethod[] Methods, CSharpType ItemType) CreateScenario(
            IEnumerable<InputServiceMethod>? additionalMethods = null,
            IEnumerable<InputClient>? additionalClients = null,
            IEnumerable<InputModelType>? additionalModels = null,
            IEnumerable<string>? customizationSources = null)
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
            InputServiceMethod[] methods = [method, .. additionalMethods ?? []];
            var inputClient = InputFactory.Client("ManagementGroupChildResources", methods: methods);
            InputClient[] clients = [inputClient, .. additionalClients ?? []];
            InputModelType[] models = [item, page, .. additionalModels ?? []];
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                clients: () => clients, inputModels: () => models, customizationSources: customizationSources).Object;
            var client = plugin.TypeFactory.CreateClient(inputClient)!;
            var itemType = plugin.TypeFactory.CreateCSharpType(item)!;
            return (plugin, client, [method], itemType);
        }
    }
}
