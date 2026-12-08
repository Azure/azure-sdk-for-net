// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Management.Providers;
using Azure.Generator.Management.Tests.Common;
using Azure.Generator.Management.Tests.TestHelpers;
using Azure.ResourceManager;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Tests.Providers
{
    internal class TagMethodProviderTests
    {
        [TestCase]
        public void Verify_AddTag()
        {
            var addTagMethod = GetTagMethodByName("AddTag", false);

            // verify the method signature
            var signature = addTagMethod.Signature;
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Virtual), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Async), Is.False);
            Assert.That(signature.Parameters.Count, Is.EqualTo(3));
            Assert.That(signature.Parameters[0].Name, Is.EqualTo("key"));
            Assert.That(signature.Parameters[1].Name, Is.EqualTo("value"));
            Assert.That(signature.Parameters[2].Name, Is.EqualTo("cancellationToken"));
            Assert.That(signature.Name, Is.EqualTo("AddTag"));
            // verify the method body
            var bodyStatements = addTagMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var expected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(expected));
        }

        [TestCase]
        public void Verify_AddTagAsync()
        {
            var addTagAsyncMethod = GetTagMethodByName("AddTagAsync", true);

            // verify the method signature
            var signature = addTagAsyncMethod.Signature;
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Virtual), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Async), Is.True);
            Assert.That(signature.Parameters.Count, Is.EqualTo(3));
            Assert.That(signature.Parameters[0].Name, Is.EqualTo("key"));
            Assert.That(signature.Parameters[1].Name, Is.EqualTo("value"));
            Assert.That(signature.Parameters[2].Name, Is.EqualTo("cancellationToken"));
            Assert.That(signature.Name, Is.EqualTo("AddTagAsync"));
            // verify the method body
            var bodyStatements = addTagAsyncMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var expected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(expected));
        }

        [TestCase]
        public void Verify_RemoveTag()
        {
            var removeTagMethod = GetTagMethodByName("RemoveTag", false);

            // verify the method signature
            var signature = removeTagMethod.Signature;
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Virtual), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Async), Is.False);
            Assert.That(signature.Parameters.Count, Is.EqualTo(2));
            Assert.That(signature.Parameters[0].Name, Is.EqualTo("key"));
            Assert.That(signature.Parameters[1].Name, Is.EqualTo("cancellationToken"));
            Assert.That(signature.Name, Is.EqualTo("RemoveTag"));
            // verify the method body
            var bodyStatements = removeTagMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var expected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(expected));
        }

        [TestCase]
        public void Verify_RemoveTagAsync()
        {
            var removeTagAsyncMethod = GetTagMethodByName("RemoveTagAsync", true);

            // verify the method signature
            var signature = removeTagAsyncMethod.Signature;
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Virtual), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Async), Is.True);
            Assert.That(signature.Parameters.Count, Is.EqualTo(2));
            Assert.That(signature.Parameters[0].Name, Is.EqualTo("key"));
            Assert.That(signature.Parameters[1].Name, Is.EqualTo("cancellationToken"));
            Assert.That(signature.Name, Is.EqualTo("RemoveTagAsync"));
            // verify the method body
            var bodyStatements = removeTagAsyncMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var expected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(expected));
        }

        [TestCase]
        public void Verify_SetTags()
        {
            var setTagsMethod = GetTagMethodByName("SetTags", false);

            // verify the method signature
            var signature = setTagsMethod.Signature;
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Virtual), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Async), Is.False);
            Assert.That(signature.Parameters.Count, Is.EqualTo(2));
            Assert.That(signature.Parameters[0].Name, Is.EqualTo("tags"));
            Assert.That(signature.Parameters[1].Name, Is.EqualTo("cancellationToken"));
            Assert.That(signature.Name, Is.EqualTo("SetTags"));
            // verify the method body
            var bodyStatements = setTagsMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var expected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(expected));
        }

        [TestCase]
        public void Verify_SetTagsAsync()
        {
            var setTagsAsyncMethod = GetTagMethodByName("SetTagsAsync", true);

            // verify the method signature
            var signature = setTagsAsyncMethod.Signature;
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Public), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Virtual), Is.True);
            Assert.That(signature.Modifiers.HasFlag(MethodSignatureModifiers.Async), Is.True);
            Assert.That(signature.Parameters.Count, Is.EqualTo(2));
            Assert.That(signature.Parameters[0].Name, Is.EqualTo("tags"));
            Assert.That(signature.Parameters[1].Name, Is.EqualTo("cancellationToken"));
            Assert.That(signature.Name, Is.EqualTo("SetTagsAsync"));
            // verify the method body
            var bodyStatements = setTagsAsyncMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            var expected = Helpers.GetExpectedFromFile();
            Assert.That(bodyStatements, Is.EqualTo(expected));
        }

        [TestCase]
        public void Verify_TagPatchHookRunsBeforePatchMutation()
        {
            string[] customizationSources =
            [
                """
                namespace Microsoft.TypeSpec.Generator.Customizations
                {
                    internal class CodeGenTagPatchHookAttribute : System.Attribute
                    {
                        public CodeGenTagPatchHookAttribute(string methodName) { }
                    }
                }

                namespace Samples
                {
                    using Microsoft.TypeSpec.Generator.Customizations;

                    [CodeGenTagPatchHook(nameof(PrepareTagPatch))]
                    public partial class ResponseTypeResource
                    {
                        private void PrepareTagPatch(ResponseTypeData patch, ResponseTypeData current) { }
                    }
                }
                """
            ];

            var setTagsMethod = GetTagMethodByName("SetTags", false, customizationSources);
            var bodyStatements = setTagsMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            Assert.That(bodyStatements, Does.Contain("PrepareTagPatch(patch, current);"));
            Assert.That(bodyStatements, Does.Not.Contain("this.PrepareTagPatch("));
            Assert.That(bodyStatements!.IndexOf("PrepareTagPatch(patch, current);"), Is.LessThan(bodyStatements.IndexOf("patch.Tags.ReplaceWith(tags);")));

            var addTagMethod = GetTagMethodByName("AddTag", false, customizationSources);
            bodyStatements = addTagMethod.BodyStatements?.ToDisplayString();
            Assert.That(bodyStatements, Is.Not.Null);
            Assert.That(bodyStatements, Does.Contain("PrepareTagPatch(patch, current);"));
            Assert.That(bodyStatements, Does.Not.Contain("this.PrepareTagPatch("));
            Assert.That(bodyStatements!.IndexOf("patch.Tags.Add(tag);"), Is.LessThan(bodyStatements.IndexOf("PrepareTagPatch(patch, current);")));
            Assert.That(bodyStatements.IndexOf("PrepareTagPatch(patch, current);"), Is.LessThan(bodyStatements.IndexOf("patch.Tags[key] = value;")));
        }

        [TestCase("SetTags", false)]
        [TestCase("SetTagsAsync", true)]
        [TestCase("AddTag", false)]
        [TestCase("AddTagAsync", true)]
        [TestCase("RemoveTag", false)]
        [TestCase("RemoveTagAsync", true)]
        public void Verify_TagPatchHookWithLocalNameIsQualified(string methodName, bool isAsync)
        {
            string[] customizationSources =
            [
                """
                namespace Microsoft.TypeSpec.Generator.Customizations
                {
                    internal class CodeGenTagPatchHookAttribute : System.Attribute
                    {
                        public CodeGenTagPatchHookAttribute(string methodName) { }
                    }
                }

                namespace Samples
                {
                    using Microsoft.TypeSpec.Generator.Customizations;

                    [CodeGenTagPatchHook(nameof(patch))]
                    public partial class ResponseTypeResource
                    {
                        private void patch(ResponseTypeData patch, ResponseTypeData current) { }
                    }
                }
                """
            ];

            var method = GetTagMethodByName(methodName, isAsync, customizationSources);
            var body = method.BodyStatements?.ToDisplayString();
            Assert.That(body, Does.Contain("this.patch(patch, current);"));
        }

        [TestCase("SetTags", false, true)]
        [TestCase("SetTagsAsync", true, true)]
        [TestCase("AddTag", false, false)]
        [TestCase("AddTagAsync", true, false)]
        [TestCase("RemoveTag", false, false)]
        [TestCase("RemoveTagAsync", true, false)]
        public void Verify_TagPatchHookWithParameterNameIsQualifiedOnlyWhenShadowed(string methodName, bool isAsync, bool expectQualified)
        {
            string[] customizationSources =
            [
                """
                namespace Microsoft.TypeSpec.Generator.Customizations
                {
                    internal class CodeGenTagPatchHookAttribute : System.Attribute
                    {
                        public CodeGenTagPatchHookAttribute(string methodName) { }
                    }
                }

                namespace Samples
                {
                    using Microsoft.TypeSpec.Generator.Customizations;

                    [CodeGenTagPatchHook(nameof(tags))]
                    public partial class ResponseTypeResource
                    {
                        private void tags(ResponseTypeData patch, ResponseTypeData current) { }
                    }
                }
                """
            ];

            var method = GetTagMethodByName(methodName, isAsync, customizationSources);
            var body = method.BodyStatements?.ToDisplayString();
            Assert.That(body, Does.Contain(expectQualified ? "this.tags(patch, current);" : "tags(patch, current);"));
            if (!expectQualified)
            {
                Assert.That(body, Does.Not.Contain("this.tags("));
            }
        }

        [TestCase("SetTags", false, false)]
        [TestCase("SetTagsAsync", true, false)]
        [TestCase("AddTag", false, true)]
        [TestCase("AddTagAsync", true, true)]
        [TestCase("RemoveTag", false, true)]
        [TestCase("RemoveTagAsync", true, true)]
        public void Verify_TagPatchHookWithForEachLocalNameIsQualifiedOnlyWhenLoopPresent(string methodName, bool isAsync, bool expectQualified)
        {
            string[] customizationSources =
            [
                """
                namespace Microsoft.TypeSpec.Generator.Customizations
                {
                    internal class CodeGenTagPatchHookAttribute : System.Attribute
                    {
                        public CodeGenTagPatchHookAttribute(string methodName) { }
                    }
                }

                namespace Samples
                {
                    using Microsoft.TypeSpec.Generator.Customizations;

                    [CodeGenTagPatchHook(nameof(tag))]
                    public partial class ResponseTypeResource
                    {
                        private void tag(ResponseTypeData patch, ResponseTypeData current) { }
                    }
                }
                """
            ];

            var method = GetTagMethodByName(methodName, isAsync, customizationSources);
            var body = method.BodyStatements?.ToDisplayString();
            Assert.That(body, Does.Contain(expectQualified ? "this.tag(patch, current);" : "tag(patch, current);"));
            if (!expectQualified)
            {
                Assert.That(body, Does.Not.Contain("this.tag("));
            }
        }

        [TestCase]
        public void Verify_TagPatchHookWithVerbatimLocalNameIsQualified()
        {
            string[] customizationSources =
            [
                """
                namespace Microsoft.TypeSpec.Generator.Customizations
                {
                    internal class CodeGenTagPatchHookAttribute : System.Attribute
                    {
                        public CodeGenTagPatchHookAttribute(string methodName) { }
                    }
                }

                namespace Samples
                {
                    using Microsoft.TypeSpec.Generator.Customizations;

                    [CodeGenTagPatchHook("@patch")]
                    public partial class ResponseTypeResource
                    {
                        private void patch(ResponseTypeData patch, ResponseTypeData current) { }
                    }
                }
                """
            ];

            var method = GetTagMethodByName("SetTags", false, customizationSources);
            var body = method.BodyStatements?.ToDisplayString();
            Assert.That(body, Does.Contain("this.@patch(patch, current);"));
        }

        [TestCase]
        public void Verify_NoTagMethods_WhenPatchHasNoBody()
        {
            var (client, models) = InputResourceData.ClientWithResourceBodylessPatch();
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            // Verify that no tag methods are generated
            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Null, $"Tag method '{tagMethodName}' should not be generated when PATCH has no body parameter.");
            }
        }

        [TestCase]
        public void Verify_NoTagMethods_WhenNonSingletonHasBodylessPatchAndPut()
        {
            var (client, models) = InputResourceData.ClientWithResourceBodylessPatchAndPut();
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            // For a non-singleton resource, the Create (PUT) method is categorized only into the collection,
            // not the resource. When PATCH has no body, the PUT fallback should not be found in the resource's
            // methods, so tag methods should NOT be generated.
            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Null, $"Tag method '{tagMethodName}' should not be generated for non-singleton resource when PATCH has no body and PUT is collection-only.");
            }
        }

        [TestCase]
        public void Verify_TagMethodsGenerated_WhenSingletonHasBodylessPatchAndPut()
        {
            var (client, models) = InputResourceData.ClientWithSingletonResourceBodylessPatchAndPut();
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            // For a singleton resource, the Create (PUT) method is categorized into the resource,
            // so the PUT fallback should be found and tag methods SHOULD be generated.
            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Not.Null, $"Tag method '{tagMethodName}' should be generated for singleton resource using PUT fallback when PATCH has no body.");
            }
        }

        [TestCase]
        public void Verify_TagMethodsGenerated_WhenNonSingletonHasNoPatchOnlyPut()
        {
            var (client, models) = InputResourceData.ClientWithResourceNoPatchOnlyPut();
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            // For a non-singleton resource with no PATCH at all, the Create (PUT) method gets added
            // to the resource's methods by the categorization fallback (no hasUpdateMethod).
            // Tag methods SHOULD be generated using PUT.
            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Not.Null, $"Tag method '{tagMethodName}' should be generated for non-singleton resource using PUT when no PATCH exists.");
            }
        }

        [TestCase]
        public void Verify_TagMethodsGenerated_WhenPutBodyIsOptionalResourceData()
        {
            var (client, models) = InputResourceData.ClientWithResourceNoPatchOnlyPut(isPutBodyRequired: false);
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Not.Null, $"Tag method '{tagMethodName}' should be generated when the optional PUT body uses the resource data model.");
            }
        }

        [TestCase]
        public void Verify_NoTagMethods_WhenPutBodyDiffersFromResourceData()
        {
            var (client, models) = InputResourceData.ClientWithResourceNoPatchOnlyPut(useSeparatePutBody: true);
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Null, $"Tag method '{tagMethodName}' should not be generated when the PUT body differs from the resource data model.");
            }
        }

        [TestCase]
        public void Verify_NoTagMethods_WhenPatchBodyHasNoTags()
        {
            var (client, models) = InputResourceData.ClientWithResourcePatchBodyWithoutTags();
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            // Verify that no tag methods are generated when PATCH body does not define tags
            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Null, $"Tag method '{tagMethodName}' should not be generated when PATCH body does not define a tags property.");
            }
        }

        [TestCase]
        public void Verify_NoTagMethods_WhenPatchReturnsNoContent()
        {
            var (client, models) = InputResourceData.ClientWithResourcePatchNoContent();
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            // Verify that no tag methods are generated when PATCH returns no content
            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Null, $"Tag method '{tagMethodName}' should not be generated when PATCH returns no content.");
            }
        }

        [TestCase]
        public void Verify_NoTagMethods_WhenUpdatePathHasQuerySuffix()
        {
            var (client, models) = InputResourceData.ClientWithResourcePatchBodyAfterNonContextualPathParameters(includeQueryInUpdatePath: true);
            _ = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client]);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);

            var tagMethodNames = new[] { "AddTag", "AddTagAsync", "SetTags", "SetTagsAsync", "RemoveTag", "RemoveTagAsync" };
            foreach (var tagMethodName in tagMethodNames)
            {
                var method = resourceClientProvider.Methods.SingleOrDefault(m => m.Signature.Name == tagMethodName);
                Assert.That(method, Is.Null, $"Tag method '{tagMethodName}' should not be generated when the update path has unresolved query-suffixed parameters.");
            }
        }

        private static MethodProvider GetTagMethodByName(string methodName, bool isAsync, string[]? customizationSources = null)
        {
            var (resource, restClient) = GetResourceClientProvider(customizationSources);
            var mockUpdateMethodProvider = CreateMockUpdateMethodProvider(resource);

            // validate the tag related methods are generated in the resource
            var method = resource.Methods.SingleOrDefault(m => m.Signature.Name == methodName);
            Assert.That(method, Is.Not.Null);
            return method!;
        }

        private static MethodProvider CreateMockUpdateMethodProvider(ResourceClientProvider resourceClientProvider)
        {
            // Create a mock Update method signature
            var updateSignature = new MethodSignature(
                "Update",
                $"Update a resource",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Virtual,
                new CSharpType(typeof(ArmOperation<>), resourceClientProvider.Type),
                $"The updated resource operation",
                [
                    new ParameterProvider("waitUntil", $"The wait until value", typeof(WaitUntil)),
                    new ParameterProvider("data", $"The resource data", resourceClientProvider.ResourceData.Type),
                    KnownParameters.CancellationTokenParameter
                ]);

            // Create a simple mock body that throws NotImplementedException
            var throwExpression = Throw(New.Instance(typeof(NotImplementedException)));
            var mockBody = new MethodBodyStatement[] { throwExpression };

            return new MethodProvider(updateSignature, mockBody, resourceClientProvider);
        }

        private static (ResourceClientProvider Resource, ClientProvider RestClientProvider) GetResourceClientProvider(string[]? customizationSources = null)
        {
            var (client, models) = InputResourceData.ClientWithResource();
            var plugin = ManagementMockHelpers.LoadMockPlugin(inputModels: () => models, clients: () => [client], customizationSources: customizationSources);
            var resourceClientProvider = ManagementClientGenerator.Instance.OutputLibrary.TypeProviders.OfType<ResourceClientProvider>().First();
            Assert.That(resourceClientProvider, Is.Not.Null);
            var clientProvider = ManagementClientGenerator.Instance.TypeFactory.CreateClient(client);
            Assert.That(clientProvider, Is.Not.Null);
            return (resourceClientProvider!, clientProvider!);
        }
    }
}
