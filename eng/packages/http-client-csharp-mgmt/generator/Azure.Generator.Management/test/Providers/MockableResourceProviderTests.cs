// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Generator.Management.Models;
using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Utilities;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.Generator.MgmtTypeSpec.Tests;
using Azure.Generator.MgmtTypeSpec.Tests.Mocking;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using Microsoft.TypeSpec.Generator.Primitives;
using Moq;
using NUnit.Framework;
using System.Reflection;

namespace Azure.Generator.Management.Tests.Providers
{
    internal class MockableResourceProviderTests
    {
        [Test]
        public void ResourceFactoryDelegatesValidationToConstructor()
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var provider = plugin.Object.OutputLibrary.TypeProviders.OfType<MockableArmClientProvider>().Single();
            var factory = provider.Methods.Single(m => m.Signature.Name == "GetResponseTypeResource");
            var factoryProvider = new TestTypeProvider(
                name: provider.Name,
                ns: provider.Type.Namespace,
                declarationModifiers: provider.DeclarationModifiers,
                methods: [factory]);
            var rendered = new TypeProviderWriter(factoryProvider).Write().Content;

            Assert.That(rendered, Does.Contain("new global::Samples.ResponseTypeResource("));
            Assert.That(rendered, Does.Not.Contain("Argument.AssertNotNull"));
            Assert.That(rendered, Does.Not.Contain("ValidateResourceId"));
        }

        [TestCase("current", true)]
        [TestCase("{name}?query", false)]
        public void SingletonResourceFactoryUsesNullValidationOnlyForFixedNames(string singletonName, bool expectsValidation)
        {
            var (client, models) = InputResourceData.ClientWithResource(singletonResourceName: singletonName);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var provider = plugin.Object.OutputLibrary.TypeProviders.OfType<MockableArmClientProvider>().Single();
            var factory = provider.Methods.Single(m => m.Signature.Name == "GetResponseTypeResource");
            var factoryProvider = new TestTypeProvider(
                name: provider.Name,
                ns: provider.Type.Namespace,
                declarationModifiers: provider.DeclarationModifiers,
                methods: [factory]);
            var rendered = new TypeProviderWriter(factoryProvider).Write().Content;

            Assert.That(rendered.Split("Argument.AssertNotNull(id, nameof(id))").Length - 1, Is.EqualTo(expectsValidation ? 1 : 0));
        }

        private static IEnumerable<MethodInfo> ResourceFactories =>
            typeof(MockableAzureGeneratorMgmtTypeSpecTestsArmClient).GetMethods()
                .Where(m => m.Name.StartsWith("Get", StringComparison.Ordinal)
                    && m.Name.EndsWith("Resource", StringComparison.Ordinal)
                    && m.GetParameters() is [var parameter]
                    && parameter.ParameterType == typeof(ResourceIdentifier));

        [TestCaseSource(nameof(ResourceFactories))]
        public void ResourceFactoryRejectsNullId(MethodInfo factory)
        {
            var exception = Assert.Throws<TargetInvocationException>(() => factory.Invoke(new MockableArmClient(), [null]));
            Assert.That(exception!.InnerException, Is.TypeOf<ArgumentNullException>());
            Assert.That(((ArgumentNullException)exception.InnerException!).ParamName, Is.EqualTo("id"));
        }

        [Test]
        public void ResourceFactoryAcceptsValidId()
        {
            var client = new ArmClient(Mock.Of<TokenCredential>());
            var id = FooResource.CreateResourceIdentifier("00000000-0000-0000-0000-000000000000", "rg", "foo");

            var resource = client.GetFooResource(id);

            Assert.That(resource.Id, Is.EqualTo(id));
        }

#if DEBUG
        [Test]
        public void ResourceFactoryStillRejectsIncorrectResourceType()
        {
            var client = new ArmClient(Mock.Of<TokenCredential>());
            var id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg");

            var exception = Assert.Throws<ArgumentException>(() => client.GetFooResource(id));

            Assert.That(exception!.ParamName, Is.EqualTo("id"));
        }
#endif

        private sealed class MockableArmClient : MockableAzureGeneratorMgmtTypeSpecTestsArmClient
        {
        }

        [TestCase]
        public void Verify_BackCompatOverloadIsDecorated()
        {
            // The current spec exposes a scoped list method with an optional "filter" query parameter; the previous
            // contract (loaded from TestData) did not, so the upstream generator synthesizes a hidden back-compat overload.
            var (client, models) = InputResourceData.ClientWithExtensionScopedResourceList();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client], lastContractCompilation: () => Helpers.GetCompilationFromDirectory());
            var provider = plugin.Object.OutputLibrary.TypeProviders.OfType<MockableResourceProvider>().Single(p => p.ArmCoreType.Equals(typeof(ArmClient)));
            Assert.That(provider.LastContractView, Is.Not.Null);

            ManagementMockHelpers.ProcessTypeForBackCompatibility(provider);

            var backCompatMethods = new TestTypeProvider(
                name: provider.Name,
                ns: provider.Type.Namespace,
                declarationModifiers: provider.DeclarationModifiers,
                methods: provider.Methods.Where(m => m.Signature.Name == "GetEvents" || m.Signature.Name == "GetEventsAsync"));
            var rendered = new TypeProviderWriter(backCompatMethods).Write().Content.Replace("\r\n", "\n");
            Assert.That(rendered, Is.EqualTo(Helpers.GetExpectedFromFile()));
        }

        [Test]
        public void PreservesUrlOperationNameInMockableAndExtensionProjections()
        {
            var (client, models) = InputResourceData.ClientWithExtensionScopedResourceList("GetUrl", hasClientNameOverride: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client],
                lastContractCompilation: () => Helpers.BuildCompilation([
                    ("MockableSamplesArmClient.cs", """
                        namespace Samples.Mocking
                        {
                            public partial class MockableSamplesArmClient : global::Azure.ResourceManager.ArmResource
                            {
                                public virtual global::Azure.Pageable<global::Samples.EventResource> GetUrl(global::Azure.Core.ResourceIdentifier scope, string filter = default, global::System.Threading.CancellationToken cancellationToken = default) => throw null;
                                public virtual global::Azure.AsyncPageable<global::Samples.EventResource> GetUrlAsync(global::Azure.Core.ResourceIdentifier scope, string filter = default, global::System.Threading.CancellationToken cancellationToken = default) => throw null;
                            }
                        }
                        """)]));

            var mockableProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<MockableResourceProvider>()
                .Single(p => p.ArmCoreType.Equals(typeof(ArmClient)));
            Assert.That(mockableProvider.LastContractView, Is.Not.Null);
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetUrl"), Is.True);
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetUrlAsync"), Is.True);

            var extensionProvider = plugin.Object.OutputLibrary.TypeProviders.OfType<ExtensionProvider>().Single();
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetUrl"), Is.True);
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetUrlAsync"), Is.True);
        }

        [Test]
        public void NormalizesNewUrlOperationNameInMockableAndExtensionProjections()
        {
            var (client, models) = InputResourceData.ClientWithExtensionScopedResourceList("GetUrl", hasClientNameOverride: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var mockableProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<MockableResourceProvider>()
                .Single(p => p.ArmCoreType.Equals(typeof(ArmClient)));
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetUri"), Is.True);
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetUriAsync"), Is.True);

            var extensionProvider = plugin.Object.OutputLibrary.TypeProviders.OfType<ExtensionProvider>().Single();
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetUri"), Is.True);
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetUriAsync"), Is.True);
        }

        [Test]
        public void SingletonResourceListIsGeneratedOnExtensionProvider()
        {
            var (client, models) = InputResourceData.ClientWithResource(
                singletonResourceName: "default",
                includeListByResourceGroup: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var mockableProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<MockableResourceProvider>()
                .Single(p => p.ArmCoreType.Equals(typeof(ResourceGroupResource)));
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetResponseType"), Is.True);
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetResponseTypes"), Is.True);
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetResponseTypesAsync"), Is.True);

            var extensionProvider = plugin.Object.OutputLibrary.TypeProviders.OfType<ExtensionProvider>().Single();
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetResponseTypes"), Is.True);
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetResponseTypesAsync"), Is.True);
        }

        [Test]
        public void UncountableSingletonResourceListUsesGetAllToAvoidShadowingFactory()
        {
            var (client, models) = InputResourceData.ClientWithResource(
                resourceName: "DiagnosticSettings",
                singletonResourceName: "default",
                includeListByResourceGroup: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var mockableProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<MockableResourceProvider>()
                .Single(p => p.ArmCoreType.Equals(typeof(ResourceGroupResource)));
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetDiagnosticSettings" && m.Signature.Parameters.Count == 0), Is.True);
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetAllDiagnosticSettings"), Is.True);
            Assert.That(mockableProvider.Methods.Any(m => m.Signature.Name == "GetAllDiagnosticSettingsAsync"), Is.True);

            var extensionProvider = plugin.Object.OutputLibrary.TypeProviders.OfType<ExtensionProvider>().Single();
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetAllDiagnosticSettings"), Is.True);
            Assert.That(extensionProvider.Methods.Any(m => m.Signature.Name == "GetAllDiagnosticSettingsAsync"), Is.True);
        }

        [Test]
        public void CrossScopeUncountableSingletonListKeepsStandardName()
        {
            var (client, models) = InputResourceData.ClientWithResource(
                resourceName: "DiagnosticSettings",
                singletonResourceName: "default",
                includeListBySubscription: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var subscriptionMockable = plugin.Object.OutputLibrary.TypeProviders
                .OfType<MockableResourceProvider>()
                .Single(p => p.ArmCoreType.Equals(typeof(SubscriptionResource)));
            Assert.That(subscriptionMockable.Methods.Any(m => m.Signature.Name == "GetDiagnosticSettings"), Is.True);
            Assert.That(subscriptionMockable.Methods.Any(m => m.Signature.Name == "GetDiagnosticSettingsAsync"), Is.True);
            Assert.That(subscriptionMockable.Methods.Any(m => m.Signature.Name == "GetAllDiagnosticSettings"), Is.False);
        }

        [Test]
        public void ParentedSingletonResourceListIsNotMisroutedToAncestorExtension()
        {
            var parentId = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/parents/{parentName}");
            var childId = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/parents/{parentName}/childSingletons/default");
            var listPath = new RequestPathPattern("/subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/Microsoft.Tests/parents/{parentName}/childSingletons");
            var listMethod = new ResourceMethod(
                ResourceOperationKind.List,
                null!,
                listPath,
                new ArmScopeInfo(ResourceScope.ResourceGroup, parentId, null),
                null!);
            var metadata = new ArmResourceMetadata(
                ResourceIdPattern: childId,
                ResourceName: "ChildSingleton",
                ResourceType: new ResourceTypePattern("Microsoft.Tests/parents/childSingletons"),
                ResourceModel: null!,
                Scope: new ArmScopeInfo(ResourceScope.ResourceGroup, parentId, null),
                Methods: [listMethod],
                SingletonResourceName: "default",
                ParentResourceId: parentId,
                ChildResourceIds: [],
                NameConstraints: new ArmResourceNameConstraints(null, null, null),
                ApiVersions: ["2023-01-01"],
                RbacRoles: []);

            var category = metadata.CategorizeMethods();

            Assert.That(category.MethodsInExtension, Is.Empty);
        }

        [Test]
        public void MultiScopeExtensionSingletonListDisambiguatesByScope()
        {
            var (client, models) = InputResourceData.ClientWithMultiScopeExtensionSingletonList();
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var armClientMockable = plugin.Object.OutputLibrary.TypeProviders
                .OfType<MockableArmClientProvider>()
                .Single();
            Assert.That(armClientMockable.Methods.Count(m => m.Signature.Name == "GetEducationLabs"), Is.EqualTo(1));
            Assert.That(armClientMockable.Methods.Count(m => m.Signature.Name == "GetEducationLabsAsync"), Is.EqualTo(1));
            Assert.That(armClientMockable.Methods.Count(m => m.Signature.Name == "GetEducationLabsByBillingProfile"), Is.EqualTo(1));
            Assert.That(armClientMockable.Methods.Count(m => m.Signature.Name == "GetEducationLabsByBillingProfileAsync"), Is.EqualTo(1));

            var extensionProvider = plugin.Object.OutputLibrary.TypeProviders.OfType<ExtensionProvider>().Single();
            Assert.That(extensionProvider.Methods.Count(m => m.Signature.Name == "GetEducationLabs"), Is.EqualTo(1));
            Assert.That(extensionProvider.Methods.Count(m => m.Signature.Name == "GetEducationLabsAsync"), Is.EqualTo(1));
            Assert.That(extensionProvider.Methods.Count(m => m.Signature.Name == "GetEducationLabsByBillingProfile"), Is.EqualTo(1));
            Assert.That(extensionProvider.Methods.Count(m => m.Signature.Name == "GetEducationLabsByBillingProfileAsync"), Is.EqualTo(1));
        }

        [Test]
        public void SameScopeMultiListDisambiguatesByPathSegment()
        {
            var (client, models) = InputResourceData.ClientWithSameScopeMultiPathSingletonList();
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client]);

            var subscriptionMockable = plugin.Object.OutputLibrary.TypeProviders
                .OfType<MockableResourceProvider>()
                .Single(p => p.ArmCoreType.Equals(typeof(SubscriptionResource)));
            Assert.That(subscriptionMockable.Methods.Count(m => m.Signature.Name == "GetWidgets"), Is.EqualTo(1));
            Assert.That(subscriptionMockable.Methods.Count(m => m.Signature.Name == "GetWidgetsAsync"), Is.EqualTo(1));
            Assert.That(subscriptionMockable.Methods.Count(m => m.Signature.Name == "GetWidgetsByLocation"), Is.EqualTo(1));
            Assert.That(subscriptionMockable.Methods.Count(m => m.Signature.Name == "GetWidgetsByLocationAsync"), Is.EqualTo(1));
        }
    }
}
