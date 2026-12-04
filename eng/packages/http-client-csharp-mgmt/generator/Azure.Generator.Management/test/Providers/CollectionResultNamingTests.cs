// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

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
        public void ArrayCollectionResultNamesAppendNumericSuffixOnCollision(bool isAsync)
        {
            var library = ManagementMockHelpers.LoadMockPlugin().Object.OutputLibrary;
            var suffix = isAsync ? "Async" : "";
            var baseName = $"OwnerGetAll{suffix}";

            Assert.That(library.GetUniqueCollectionResultName(baseName), Is.EqualTo(baseName));
            Assert.That(library.GetUniqueCollectionResultName(baseName), Is.EqualTo($"{baseName}0"));
            Assert.That(library.GetUniqueCollectionResultName(baseName), Is.EqualTo($"{baseName}1"));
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
