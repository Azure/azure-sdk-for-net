// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.ResourceManager;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.SourceInput;
using NUnit.Framework;
using System.Reflection;

namespace Azure.Generator.Management.Tests.Providers
{
    internal class ResourceClientProviderTests
    {
        [TestCase]
        public void Verify_BackCompatOverloadIsDecorated()
        {
            // The current spec adds an optional "expand" query parameter to Get; the previous contract (loaded from
            // TestData) did not, so the upstream generator synthesizes a hidden back-compat overload preserving the old
            // signature.
            var (client, models) = InputResourceData.ClientWithResource(includeGetQueryParameter: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client], lastContractCompilation: () => Helpers.GetCompilationFromDirectory());
            var provider = plugin.Object.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(provider.LastContractView, Is.Not.Null);

            ManagementMockHelpers.ProcessTypeForBackCompatibility(provider);

            var backCompatMethods = new TestTypeProvider(
                name: provider.Name,
                ns: provider.Type.Namespace,
                declarationModifiers: provider.DeclarationModifiers,
                methods: provider.Methods.Where(m => m.Signature.Name == "Get" || m.Signature.Name == "GetAsync"));
            var rendered = new TypeProviderWriter(backCompatMethods).Write().Content.Replace("\r\n", "\n");
            Assert.That(rendered, Is.EqualTo(Helpers.GetExpectedFromFile()));
        }

        [TestCase]
        public void Verify_BackCompatOverloadSuppressedByCustomCode()
        {
            var (client, models) = InputResourceData.ClientWithResource(includeGetQueryParameter: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [client],
                customizationCompilation: () => Helpers.GetCompilationFromDirectory(parameters: "Custom"),
                lastContractCompilation: () => Helpers.GetCompilationFromDirectory(parameters: "Last"));
            var provider = plugin.Object.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(provider.LastContractView, Is.Not.Null);
            Assert.That(provider.CustomCodeView, Is.Not.Null);

            ManagementMockHelpers.ProcessTypeForBackCompatibility(provider);

            // The current method (with the new optional "expand" parameter) is still generated.
            Assert.That(
                provider.Methods.Any(m => m.Signature.Name == "Get" && m.Signature.Parameters.Any(p => p.Name == "expand")),
                Is.True);
            Assert.That(
                provider.Methods.Any(m => m.Signature.Name == "GetAsync" && m.Signature.Parameters.Any(p => p.Name == "expand")),
                Is.True);

            // The back-compat shim (Get/GetAsync taking only a CancellationToken) is NOT generated because custom
            // code already defines a matching overload.
            Assert.That(
                provider.Methods.Any(m => m.Signature.Name == "Get" && IsCancellationTokenOnlyOverload(m.Signature)),
                Is.False);
            Assert.That(
                provider.Methods.Any(m => m.Signature.Name == "GetAsync" && IsCancellationTokenOnlyOverload(m.Signature)),
                Is.False);

            // Validate the resulting code: only the current Get/GetAsync overloads are emitted (no back-compat shim).
            var generatedMethods = new TestTypeProvider(
                name: provider.Name,
                ns: provider.Type.Namespace,
                declarationModifiers: provider.DeclarationModifiers,
                methods: provider.Methods.Where(m => m.Signature.Name == "Get" || m.Signature.Name == "GetAsync"));
            var rendered = new TypeProviderWriter(generatedMethods).Write().Content.Replace("\r\n", "\n");
            Assert.That(rendered, Is.EqualTo(Helpers.GetExpectedFromFile()));
        }

        private static bool IsCancellationTokenOnlyOverload(MethodSignature signature)
            => signature.Parameters.Count == 1 && signature.Parameters[0].Type.Equals(typeof(CancellationToken));

        [TestCase]
        public void Verify_ResourceNameUsesIdentifierName()
        {
            var (client, models) = InputResourceData.ClientWithResource(resourceName: "deploymentStackWhatIfResult");
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceClientProvider>()
                .FirstOrDefault();
            Assert.That(resourceProvider, Is.Not.Null);

            Assert.That(resourceProvider!.ResourceName, Is.EqualTo("DeploymentStackWhatIfResult"));
            Assert.That(resourceProvider.Name, Is.EqualTo("DeploymentStackWhatIfResultResource"));
        }

        [NonParallelizable]
        [TestCase]
        public async Task Verify_WirePathMetadataIsAvailableToCustomCompilation()
        {
            var (_, models) = InputResourceData.ClientWithResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models);
            var attributes = (IReadOnlyList<TypeProvider>)typeof(CodeModelGenerator).GetProperty(
                "CustomCodeAttributeProviders", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(plugin.Object)!;
            Assert.That(attributes.Count(provider => provider.Name == "WirePathAttribute"), Is.EqualTo(1),
                "WirePath must be compiled before customization attributes are read, not only emitted afterward.");
            Assert.That(plugin.Object.Visitors.Any(visitor => visitor.GetType().Name == "WirePathVisitor"), Is.False,
                "Making WirePath available to customizations must not enable blanket WirePath emission.");

            // LoadMockPlugin compiles customization callbacks before Configure registers the attributes.
            // Instead, mirror CSharpGen's custom-code workspace lifecycle after configuration completes.
            plugin.Object.AddSharedSourceDirectory(Path.Combine(AppContext.BaseDirectory, "Providers", "TestData",
                nameof(ResourceClientProviderTests), nameof(Verify_WirePathMetadataIsAvailableToCustomCompilation)));
            var workspaceType = typeof(CodeModelGenerator).Assembly.GetType(
                "Microsoft.TypeSpec.Generator.GeneratedCodeWorkspace", throwOnError: true)!;
            const BindingFlags staticFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
            const BindingFlags instanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            workspaceType.GetMethod("Initialize", staticFlags, null, Type.EmptyTypes, null)!.Invoke(null, null);
            var createTask = (Task)workspaceType.GetMethod("Create", staticFlags, null, [typeof(bool)], null)!
                .Invoke(null, [true])!;
            await createTask;
            var workspace = createTask.GetType().GetProperty("Result")!.GetValue(createTask)!;
            var addInMemoryFile = workspaceType.GetMethod("AddInMemoryFile", instanceFlags, null, [typeof(TypeProvider)], null)!;
            foreach (var attributeProvider in attributes)
            {
                await (Task)addInMemoryFile.Invoke(workspace, [attributeProvider])!;
            }
            var compilation = await (Task<CSharpCompilation>)workspaceType.GetMethod(
                "GetCompilationAsync", instanceFlags, null, Type.EmptyTypes, null)!.Invoke(workspace, null)!;

            var customType = compilation.GetTypeByMetadataName("Samples.Models.WirePathCustomization");
            Assert.That(customType, Is.Not.Null);
            var property = customType!.GetMembers("Value").OfType<IPropertySymbol>().Single();
            var attribute = property.GetAttributes().Single();
            Assert.That(attribute.AttributeClass?.ToDisplayString(), Is.EqualTo("Samples.WirePathAttribute"));
            var constructor = attribute.AttributeConstructor!;
            Assert.That(constructor, Is.Not.Null,
                "The fixture must bind the registered attribute's constructor, not just retain unresolved attribute syntax.");
            Assert.That(SymbolEqualityComparer.Default.Equals(constructor.ContainingAssembly, compilation.Assembly), Is.True,
                "WirePath must resolve to the definition added to the custom-code workspace.");
            Assert.That(constructor.Parameters, Has.Length.EqualTo(1));
            Assert.That(constructor.Parameters[0].Type.SpecialType, Is.EqualTo(SpecialType.System_String));
            Assert.That(attribute.ConstructorArguments, Has.Length.EqualTo(1));
            var argument = attribute.ConstructorArguments[0];
            Assert.That(argument.Kind, Is.EqualTo(TypedConstantKind.Primitive));
            Assert.That(argument.Type?.SpecialType, Is.EqualTo(SpecialType.System_String));
            Assert.That(argument.Value, Is.EqualTo("settings.value"));

            var sourceInputModel = new SourceInputModel(compilation, lastContract: null);
            var customProvider = sourceInputModel.FindForTypeInCurrentCompilation("Samples.Models", "WirePathCustomization");
            Assert.That(customProvider, Is.Not.Null);
            var propertyProvider = customProvider!.Properties.Single(candidate => candidate.Name == "Value");
            var parsedAttribute = propertyProvider.Attributes.Single();
            Assert.That(parsedAttribute.Type.Name, Is.EqualTo("WirePathAttribute"));
            Assert.That(parsedAttribute.Arguments, Has.Count.EqualTo(1));
            Assert.That(parsedAttribute.Arguments[0], Is.InstanceOf<LiteralExpression>());
            Assert.That(((LiteralExpression)parsedAttribute.Arguments[0]).Literal, Is.EqualTo("settings.value"));
            plugin.Setup(p => p.SourceInputModel).Returns(sourceInputModel);
            Assert.That(plugin.Object.OutputLibrary.TypeProviders.Count(provider => provider.Name == "WirePathAttribute"), Is.EqualTo(1),
                "An attribute used by handwritten code must still be emitted when blanket wire-path emission is disabled.");
        }

        [TestCase(false)]
        [TestCase(true)]
        public void Verify_UnusedWirePathDoesNotAddSdkOutput(bool enabled)
        {
            var (_, models) = InputResourceData.ClientWithResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models,
                configurationJson: enabled ? """{"enable-wire-path-attribute":true}""" : """{}""");
            var attributes = (IReadOnlyList<TypeProvider>)typeof(CodeModelGenerator).GetProperty(
                "CustomCodeAttributeProviders", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(plugin.Object)!;
            Assert.That(attributes.Count(provider => provider.Name == "WirePathAttribute"), Is.EqualTo(1),
                "Compilation availability must not depend on whether the output helper is needed.");
            Assert.That(plugin.Object.OutputLibrary.TypeProviders.Count(provider => provider.Name == "WirePathAttribute"),
                Is.EqualTo(enabled ? 1 : 0));
        }

        [TestCase]
        public void Verify_CodeGenResourceDataAttributeIsEmitted()
        {
            var (_, models) = InputResourceData.ClientWithResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models);

            var attributeProvider = plugin.Object.OutputLibrary.TypeProviders
                .FirstOrDefault(p => p.Name == "CodeGenResourceDataAttribute");

            Assert.That(attributeProvider, Is.Not.Null);
            var content = new TypeProviderWriter(attributeProvider!).Write().Content;
            Assert.That(content, Does.Contain("internal partial class CodeGenResourceDataAttribute : global::System.Attribute"));
            Assert.That(content, Does.Contain("public CodeGenResourceDataAttribute(global::System.Type dataType)"));
            Assert.That(content, Does.Contain("public global::System.Type DataType"));

            var customCodeAttributeProviders = typeof(CodeModelGenerator).GetProperty(
                "CustomCodeAttributeProviders",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
                .GetValue(plugin.Object) as IReadOnlyList<TypeProvider>;
            Assert.That(customCodeAttributeProviders!.Any(p => p.Name == "CodeGenResourceDataAttribute"), Is.True);
        }

        [TestCase]
        public void Verify_CodeGenTagPatchHookAttributeIsEmitted()
        {
            var (_, models) = InputResourceData.ClientWithResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models);

            var attributeProvider = plugin.Object.OutputLibrary.TypeProviders
                .FirstOrDefault(p => p.Name == "CodeGenTagPatchHookAttribute");

            Assert.That(attributeProvider, Is.Not.Null);
            var content = new TypeProviderWriter(attributeProvider!).Write().Content;
            Assert.That(content, Does.Contain("internal partial class CodeGenTagPatchHookAttribute : global::System.Attribute"));
            Assert.That(content, Does.Contain("public CodeGenTagPatchHookAttribute(string methodName)"));
            Assert.That(content, Does.Contain("public string MethodName"));

            var customCodeAttributeProviders = typeof(CodeModelGenerator).GetProperty(
                "CustomCodeAttributeProviders",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
                .GetValue(plugin.Object) as IReadOnlyList<TypeProvider>;
            Assert.That(customCodeAttributeProviders!.Any(p => p.Name == "CodeGenTagPatchHookAttribute"), Is.True);
        }

        [TestCase]
        public void Verify_CodeGenResourceDataChangesResourceDataType()
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var resourceModel = models.Single();
            var customDataModel = InputFactory.Model(
                "CustomResponseTypeData",
                properties: resourceModel.Properties,
                usage: InputModelTypeUsage.Output | InputModelTypeUsage.Json);
            var customization = """
                namespace Microsoft.TypeSpec.Generator.Customizations
                {
                    internal class CodeGenResourceDataAttribute : System.Attribute
                    {
                        public CodeGenResourceDataAttribute(System.Type dataType) { }
                    }
                }

                namespace Samples
                {
                    using Microsoft.TypeSpec.Generator.Customizations;

                    [CodeGenResourceData(typeof(CustomResponseTypeData))]
                    public partial class ResponseTypeResource { }

                    public partial class CustomResponseTypeData { }
                }
                """;

            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => [resourceModel, customDataModel],
                clients: () => [client],
                customizationSources: [customization]);

            var resourceProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceClientProvider>()
                .Single();

            Assert.That(resourceProvider.ResourceData.Name, Is.EqualTo("CustomResponseTypeData"));
            var dataProperty = resourceProvider.Properties.Single(p => p.Name == "Data");
            Assert.That(dataProperty.Type.Name, Is.EqualTo("CustomResponseTypeData"));
        }

        [TestCase]
        public void Verify_ValidateIdMethod()
        {
            var validateIdMethod = GetResourceClientProviderMethodByName("ValidateResourceId");

            // verify the method signature
            var signature = validateIdMethod.Signature;
            Assert.That(signature.Modifiers, Is.EqualTo(MethodSignatureModifiers.Internal | MethodSignatureModifiers.Static));
            Assert.That(signature.Parameters.Count, Is.EqualTo(1));
            Assert.That(signature.Parameters[0].Type.FrameworkType, Is.EqualTo(typeof(ResourceIdentifier)));
            Assert.That(signature.ReturnType?.FrameworkType, Is.Null);

            // verify the method body
            var bodyStatements = validateIdMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var exptected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(exptected));
        }

        private static MethodProvider GetResourceClientProviderMethodByName(string methodName)
        {
            ResourceClientProvider resourceProvider = GetResourceClientProvider();
            var method = resourceProvider.Methods.FirstOrDefault(m => m.Signature.Name == methodName);
            Assert.That(method, Is.Not.Null);
            return method!;
        }

        private static ResourceClientProvider GetResourceClientProvider()
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceProvider = plugin.Object.OutputLibrary.TypeProviders.FirstOrDefault(p => p is ResourceClientProvider) as ResourceClientProvider;
            Assert.That(resourceProvider, Is.Not.Null);
            return resourceProvider!;
        }

        private static ConstructorProvider GetResourceClientProviderConstructorByName(string constructorParameterName)
        {
            ResourceClientProvider resourceProvider = GetResourceClientProvider();
            var constructor = resourceProvider.Constructors.FirstOrDefault(c => c.Signature.Parameters.Any(p => p.Name == constructorParameterName));
            Assert.That(constructor, Is.Not.Null);
            return constructor!;
        }

        [TestCase]
        public void Verify_SyncOperationMethod()
        {
            MethodProvider getMethod = GetResourceClientProviderMethodByName("Get");

            // verify the method signature
            var signature = getMethod.Signature;
            Assert.That(signature.Modifiers, Is.EqualTo(MethodSignatureModifiers.Public | MethodSignatureModifiers.Virtual));
            Assert.That(signature.Parameters.Count, Is.EqualTo(1));
            Assert.That(signature.Parameters[0].Type.FrameworkType, Is.EqualTo(typeof(CancellationToken)));
            Assert.That(signature.ReturnType?.FrameworkType, Is.EqualTo(typeof(Response<>)));

            // verify the method body
            var bodyStatements = getMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var exptected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(exptected));
        }

        [TestCase]
        public void Verify_AsyncOperationMethod()
        {
            MethodProvider getMethod = GetResourceClientProviderMethodByName("GetAsync");

            // verify the method signature
            var signature = getMethod.Signature;
            Assert.That(signature.Modifiers, Is.EqualTo(MethodSignatureModifiers.Public | MethodSignatureModifiers.Virtual | MethodSignatureModifiers.Async));
            Assert.That(signature.Parameters.Count, Is.EqualTo(1));
            Assert.That(signature.Parameters[0].Type.FrameworkType, Is.EqualTo(typeof(CancellationToken)));
            Assert.That(signature.ReturnType?.FrameworkType, Is.EqualTo(typeof(Task<>)));

            // verify the method body
            var bodyStatements = getMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var exptected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(exptected));
        }

        [TestCase]
        public void Verify_LroActionReturningArrayIsArmOperationNotPageable()
        {
            // An LRO action that returns an array (without @list) should be surfaced as
            // ArmOperation<IReadOnlyList<T>> rather than a pageable.
            var (client, models) = InputResourceData.ClientWithResourceLroArrayAction();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceClientProvider>()
                .FirstOrDefault();
            Assert.That(resourceProvider, Is.Not.Null);

            var syncMethod = resourceProvider!.Methods.FirstOrDefault(m => m.Signature.Name == "SplitDependencies");
            Assert.That(syncMethod, Is.Not.Null);
            var asyncMethod = resourceProvider.Methods.FirstOrDefault(m => m.Signature.Name == "SplitDependenciesAsync");
            Assert.That(asyncMethod, Is.Not.Null);

            // Sync: ArmOperation<IReadOnlyList<T>> with a WaitUntil parameter (LRO shape), not Pageable<T>.
            var syncSignature = syncMethod!.Signature;
            Assert.That(syncSignature.ReturnType?.FrameworkType, Is.EqualTo(typeof(ArmOperation<>)));
            Assert.That(syncSignature.ReturnType?.Arguments[0].IsList, Is.True);
            Assert.That(syncSignature.Parameters[0].Type.FrameworkType, Is.EqualTo(typeof(WaitUntil)));

            // Async: Task<ArmOperation<IReadOnlyList<T>>>.
            var asyncSignature = asyncMethod!.Signature;
            Assert.That(asyncSignature.ReturnType?.FrameworkType, Is.EqualTo(typeof(Task<>)));
            Assert.That(asyncSignature.ReturnType?.Arguments[0].FrameworkType, Is.EqualTo(typeof(ArmOperation<>)));
            Assert.That(asyncSignature.ReturnType?.Arguments[0].Arguments[0].IsList, Is.True);
            Assert.That(asyncSignature.Parameters[0].Type.FrameworkType, Is.EqualTo(typeof(WaitUntil)));
            Assert.That(resourceProvider.BodyDependencyTypes, Does.Contain(plugin.Object.OutputLibrary.ArmOperationOfT.Type));
            Assert.That(resourceProvider.BodyDependencyTypes.Any(type => type.Name.EndsWith("OperationSource")), Is.True);
        }

        [TestCase]
        public void Verify_LroDeleteWithBody_UsesNonGenericArmOperation()
        {
            var (client, models) = InputResourceData.ClientWithResourceLroDeleteWithBody();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceClientProvider>()
                .FirstOrDefault();
            Assert.That(resourceProvider, Is.Not.Null);

            var syncMethod = resourceProvider!.Methods.FirstOrDefault(m => m.Signature.Name == "Delete");
            Assert.That(syncMethod, Is.Not.Null);
            var syncSignature = syncMethod!.Signature;
            Assert.That(syncSignature.Parameters[0].Type.FrameworkType, Is.EqualTo(typeof(WaitUntil)));
            Assert.That(syncSignature.ReturnType?.FrameworkType, Is.EqualTo(typeof(ArmOperation)));

            var asyncMethod = resourceProvider.Methods.FirstOrDefault(m => m.Signature.Name == "DeleteAsync");
            Assert.That(asyncMethod, Is.Not.Null);
            var asyncSignature = asyncMethod!.Signature;
            Assert.That(asyncSignature.Parameters[0].Type.FrameworkType, Is.EqualTo(typeof(WaitUntil)));
            Assert.That(asyncSignature.ReturnType?.FrameworkType, Is.EqualTo(typeof(Task<>)));
            Assert.That(asyncSignature.ReturnType?.Arguments[0].FrameworkType, Is.EqualTo(typeof(ArmOperation)));
            Assert.That(resourceProvider.BodyDependencyTypes, Does.Contain(plugin.Object.OutputLibrary.ArmOperation.Type));
            Assert.That(resourceProvider.BodyDependencyTypes.Any(type => type.Name.EndsWith("OperationSource")), Is.False);
        }

        [TestCase]
        public void Verify_ConstructorWithData()
        {
            var constructor = GetResourceClientProviderConstructorByName("data");

            // verify the constructor signature
            var signature = constructor.Signature;
            Assert.That(signature.Modifiers, Is.EqualTo(MethodSignatureModifiers.Internal));
            Assert.That(signature.Parameters.Count, Is.EqualTo(2));
            Assert.That(signature.Parameters.Single(p => p.Name == "client").Type.FrameworkType, Is.EqualTo(typeof(ArmClient)));

            // verify the method body
            var bodyStatements = constructor.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var exptected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(exptected));
        }

        [TestCase]
        public void Verify_ConstructorWithId()
        {
            var constructor = GetResourceClientProviderConstructorByName("id");

            // verify the constructor signature
            var signature = constructor.Signature;
            Assert.That(signature.Modifiers, Is.EqualTo(MethodSignatureModifiers.Internal));
            Assert.That(signature.Parameters.Count, Is.EqualTo(2));
            Assert.That(signature.Parameters.Single(p => p.Name == "client").Type.FrameworkType, Is.EqualTo(typeof(ArmClient)));

            // verify the method body
            var bodyStatements = constructor.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var exptected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(exptected));
        }

        [TestCase]
        public void Verify_CreateResourceIdentifierMethod()
        {
            MethodProvider createResourceIdentifierMethod = GetResourceClientProviderMethodByName("CreateResourceIdentifier");

            var signature = createResourceIdentifierMethod.Signature;
            Assert.That(signature.Modifiers, Is.EqualTo(MethodSignatureModifiers.Public | MethodSignatureModifiers.Static));
            Assert.That(signature.ReturnType?.FrameworkType, Is.EqualTo(typeof(ResourceIdentifier)));

            Assert.That(signature.Parameters.Count, Is.EqualTo(3));

            var subscriptionIdParam = signature.Parameters.FirstOrDefault(p => p.Name == "subscriptionId");
            Assert.That(subscriptionIdParam, Is.Not.Null);
            Assert.That(subscriptionIdParam!.Type.FrameworkType, Is.EqualTo(typeof(string)));

            var resourceGroupParam = signature.Parameters.FirstOrDefault(p => p.Name == "resourceGroupName");
            Assert.That(resourceGroupParam, Is.Not.Null);
            Assert.That(resourceGroupParam!.Type.FrameworkType, Is.EqualTo(typeof(string)));

            var testNameParam = signature.Parameters.FirstOrDefault(p => p.Name == "testName");
            Assert.That(testNameParam, Is.Not.Null);
            Assert.That(testNameParam!.Type.FrameworkType, Is.EqualTo(typeof(string)));

            var bodyStatements = createResourceIdentifierMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var exptected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(exptected));
        }

        [TestCase]
        public void Verify_CheckExistenceOperation_IsNotEmitted()
        {
            var (client, models) = InputResourceData.ClientWithResource(includeCheckExistence: true);
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceClientProvider>()
                .FirstOrDefault();
            Assert.That(resourceProvider, Is.Not.Null);
            var collectionProvider = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceCollectionClientProvider>()
                .FirstOrDefault();
            Assert.That(collectionProvider, Is.Not.Null);

            var generatedMethodNames = resourceProvider!.Methods
                .Concat(collectionProvider!.Methods)
                .Select(m => m.Signature.Name)
                .ToList();

            Assert.That(
                generatedMethodNames.Any(n => n.Contains("CheckExistence", StringComparison.OrdinalIgnoreCase)),
                Is.False,
                $"CheckExistence is detected in metadata but should not be emitted yet. Methods: {string.Join(", ", generatedMethodNames)}");
        }

        [TestCase]
        public void Verify_NestedChildResource_CollectionGetter_IncludesPathParameters()
        {
            var (parentClient, childClient, models) = InputResourceData.ClientWithNestedChildResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [parentClient, childClient]);

            var parentResource = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceClientProvider>()
                .FirstOrDefault(p => p.ResourceName == "ParentType");
            Assert.That(parentResource, Is.Not.Null);

            // Find the collection getter method — the name is based on pluralized resource name
            var childMethods = parentResource!.Methods
                .Where(m => m.Signature.Name.Contains("Child"))
                .Select(m => m.Signature.Name)
                .ToList();

            // The collection getter should exist
            Assert.That(childMethods.Count > 0, Is.True, $"Parent resource should have child methods. Available methods: {string.Join(", ", parentResource.Methods.Select(m => m.Signature.Name))}");

            var collectionGetter = parentResource.Methods
                .FirstOrDefault(m => m.Signature.ReturnType?.Name?.Contains("Collection") == true);
            Assert.That(collectionGetter, Is.Not.Null, $"Parent resource should have a collection getter. Available methods: {string.Join(", ", parentResource.Methods.Select(m => m.Signature.Name))}");

            // The collection getter should include nestedTypeName as a path parameter
            var nestedTypeParam = collectionGetter!.Signature.Parameters
                .FirstOrDefault(p => p.Name == "nestedTypeName");
            Assert.That(nestedTypeParam, Is.Not.Null, $"Collection getter '{collectionGetter.Signature.Name}' should include 'nestedTypeName' path parameter. Params: {string.Join(", ", collectionGetter.Signature.Parameters.Select(p => p.Name))}");
            Assert.That(nestedTypeParam!.Type.FrameworkType, Is.EqualTo(typeof(string)));
        }

        [TestCase]
        public void Verify_NestedChildResource_GetMethods_IncludePathParameters()
        {
            var (parentClient, childClient, models) = InputResourceData.ClientWithNestedChildResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(
                inputModels: () => models,
                clients: () => [parentClient, childClient]);

            var parentResource = plugin.Object.OutputLibrary.TypeProviders
                .OfType<ResourceClientProvider>()
                .FirstOrDefault(p => p.ResourceName == "ParentType");
            Assert.That(parentResource, Is.Not.Null);

            // Check sync Get method
            var getMethod = parentResource!.Methods
                .FirstOrDefault(m => m.Signature.Name == "GetChildType");
            Assert.That(getMethod, Is.Not.Null, "Parent resource should have a GetChildType method");

            // Should include nestedTypeName + childName parameters (plus cancellationToken)
            var nestedTypeParam = getMethod!.Signature.Parameters
                .FirstOrDefault(p => p.Name == "nestedTypeName");
            Assert.That(nestedTypeParam, Is.Not.Null, "GetChildType should include 'nestedTypeName' path parameter");

            var childNameParam = getMethod.Signature.Parameters
                .FirstOrDefault(p => p.Name == "childName");
            Assert.That(childNameParam, Is.Not.Null, "GetChildType should include 'childName' path parameter");

            // Check async Get method
            var getAsyncMethod = parentResource.Methods
                .FirstOrDefault(m => m.Signature.Name == "GetChildTypeAsync");
            Assert.That(getAsyncMethod, Is.Not.Null, "Parent resource should have a GetChildTypeAsync method");

            var asyncNestedTypeParam = getAsyncMethod!.Signature.Parameters
                .FirstOrDefault(p => p.Name == "nestedTypeName");
            Assert.That(asyncNestedTypeParam, Is.Not.Null, "GetChildTypeAsync should include 'nestedTypeName' path parameter");
        }

        /// <summary>
        /// Demonstrates that ArmResource.GetCachedClient uses typeof(T) as cache key,
        /// so different parameter values captured in the factory closure are silently ignored
        /// after the first call. This means parameterized collection getters that use
        /// GetCachedClient will return stale instances when called with different path parameters.
        /// </summary>
        [TestCase]
        public void Verify_GetCachedClient_IgnoresParameterChanges()
        {
            // ArmResource._clientCache is ConcurrentDictionary<Type, object>
            // GetCachedClient<T> calls: _clientCache.GetOrAdd(typeof(T), _ => clientFactory(Client))
            // This means the cache key is ONLY the type T, not the parameters.

            // Simulate the exact same caching mechanism used by ArmResource.GetCachedClient
            var cache = new System.Collections.Concurrent.ConcurrentDictionary<System.Type, object>();

            // First call with nestedTypeName = "typeA"
            var collection1 = cache.GetOrAdd(typeof(FakeCollection), _ => new FakeCollection("typeA")) as FakeCollection;

            // Second call with nestedTypeName = "typeB" — expects a DIFFERENT collection
            var collection2 = cache.GetOrAdd(typeof(FakeCollection), _ => new FakeCollection("typeB")) as FakeCollection;

            // BUG: Both return the same instance — the second parameter is silently ignored
            Assert.That(collection2, Is.SameAs(collection1), "GetCachedClient returns the same instance regardless of parameter values");
            Assert.That(collection2!.NestedTypeName, Is.EqualTo("typeA"),
                "Second call should have nestedTypeName='typeB' but got 'typeA' because GetCachedClient ignores the closure parameters after first call");
        }

        private class FakeCollection
        {
            public string NestedTypeName { get; }
            public FakeCollection(string nestedTypeName) => NestedTypeName = nestedTypeName;
        }
    }
}
