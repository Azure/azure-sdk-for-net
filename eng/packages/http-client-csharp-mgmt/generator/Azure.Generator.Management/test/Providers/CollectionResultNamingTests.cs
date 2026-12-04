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
            var otherClient = plugin.TypeFactory.CreateClient(InputFactory.Client("OtherChildResources", methods: methods))!;

            // Colliding with an existing regular paging helper on the same client appends suffix 2, 3, ...
            var pagingBaseName = $"GetByManagementGroup{suffix}CollectionResultOfT";
            Assert.That(plugin.OutputLibrary.GetUniqueCollectionResultName(client, pagingBaseName), Is.EqualTo($"{pagingBaseName}2"));
            Assert.That(plugin.OutputLibrary.GetUniqueCollectionResultName(client, pagingBaseName), Is.EqualTo($"{pagingBaseName}3"));

            // Another client tracks collisions independently.
            var arrayBaseName = $"GetDependencies{suffix}CollectionResultOfT";
            Assert.That(plugin.OutputLibrary.GetUniqueCollectionResultName(client, arrayBaseName), Is.EqualTo(arrayBaseName));
            Assert.That(plugin.OutputLibrary.GetUniqueCollectionResultName(otherClient, arrayBaseName), Is.EqualTo(arrayBaseName));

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

        private static (ManagementClientGenerator Plugin, ClientProvider Client, InputPagingServiceMethod[] Methods, CSharpType ItemType) CreateScenario()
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
                clients: () => [inputClient], inputModels: () => [item, page]).Object;
            var client = plugin.TypeFactory.CreateClient(inputClient)!;
            var itemType = plugin.TypeFactory.CreateCSharpType(item)!;
            return (plugin, client, [method], itemType);
        }
    }
}
