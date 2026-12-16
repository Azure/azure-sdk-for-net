// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Generator.Providers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.SourceInput;
using Moq;
using Moq.Protected;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

namespace Azure.Generator.Tests.TestHelpers
{
    internal class MockHelpers
    {
        private static readonly string _configFilePath = Path.Combine(AppContext.BaseDirectory, TestHelpersFolder);
        private const string TestHelpersFolder = "TestHelpers";

        public static async Task<Mock<AzureClientGenerator>> LoadMockGeneratorAsync(
            Func<InputType, TypeProvider, IReadOnlyList<TypeProvider>>? createSerializationsCore = null,
            Func<InputType, CSharpType>? createCSharpTypeCore = null,
            Func<InputApiKeyAuth>? apiKeyAuth = null,
            Func<InputOAuth2Auth>? oauth2Auth = null,
            Func<IReadOnlyList<string>>? apiVersions = null,
            Func<IReadOnlyList<InputLiteralType>>? inputLiterals = null,
            Func<IReadOnlyList<InputEnumType>>? inputEnums = null,
            Func<IReadOnlyList<InputModelType>>? inputModels = null,
            Func<IReadOnlyList<InputClient>>? clients = null,
            Func<InputClient, ClientProvider?>? createClientCore = null,
            Func<IReadOnlyList<ScmLibraryVisitor>>? visitors = null,
            ClientResponseApi? clientResponseApi = null,
            ClientPipelineApi? clientPipelineApi = null,
            HttpMessageApi? httpMessageApi = null,
            string? configurationJson = null,
            string? inputNamespace = null,
            Func<Task<Compilation>>? compilation = null,
            Func<Task<Compilation>>? lastContractCompilation = null)
        {
            var mockGenerator = LoadMockGenerator(
                createSerializationsCore,
                createCSharpTypeCore,
                apiKeyAuth,
                oauth2Auth,
                apiVersions,
                inputLiterals,
                inputEnums,
                inputModels,
                clients,
                createClientCore,
                visitors,
                clientResponseApi,
                clientPipelineApi,
                httpMessageApi,
                configurationJson,
                inputNamespace);

            var compilationResult = compilation is null ? null : await compilation();
            var lastContractCompilationResult = lastContractCompilation is null ? null : await lastContractCompilation();
            var sourceInputModel = new Mock<SourceInputModel>(
                () => new SourceInputModel(compilationResult, lastContractCompilationResult))
            {
                CallBase = true
            };
            mockGenerator.Setup(p => p.SourceInputModel).Returns(sourceInputModel.Object);

            return mockGenerator;
        }

        public static Mock<AzureClientGenerator> LoadMockGenerator(
            Func<InputType, TypeProvider, IReadOnlyList<TypeProvider>>? createSerializationsCore = null,
            Func<InputType, CSharpType>? createCSharpTypeCore = null,
            Func<InputApiKeyAuth>? apiKeyAuth = null,
            Func<InputOAuth2Auth>? oauth2Auth = null,
            Func<IReadOnlyList<string>>? apiVersions = null,
            Func<IReadOnlyList<InputLiteralType>>? inputLiterals = null,
            Func<IReadOnlyList<InputEnumType>>? inputEnums = null,
            Func<IReadOnlyList<InputModelType>>? inputModels = null,
            Func<IReadOnlyList<InputClient>>? clients = null,
            Func<InputClient, ClientProvider?>? createClientCore = null,
            Func<IReadOnlyList<ScmLibraryVisitor>>? visitors = null,
            ClientResponseApi? clientResponseApi = null,
            ClientPipelineApi? clientPipelineApi = null,
            HttpMessageApi? httpMessageApi = null,
            string? configurationJson = null,
            string? inputNamespace = null,
            IEnumerable<string>? lastContractSources = null,
            string? outputDirectory = null,
            Func<InputLongRunningServiceMethod, ClientProvider, LroOperationProvider?>? createLroOperationCore = null)
        {
            IReadOnlyList<string> inputNsApiVersions = apiVersions?.Invoke() ?? [];
            IReadOnlyList<InputLiteralType> inputNsLiterals = inputLiterals?.Invoke() ?? [];
            IReadOnlyList<InputEnumType> inputNsEnums = inputEnums?.Invoke() ?? [];
            IReadOnlyList<InputClient> inputNsClients = clients?.Invoke() ?? [];
            IReadOnlyList<InputModelType> inputNsModels = inputModels?.Invoke() ?? [];
            InputAuth inputNsAuth = new InputAuth(apiKeyAuth?.Invoke(), oauth2Auth?.Invoke());
            var mockInputNs = new Mock<InputNamespace>(
                inputNamespace ?? "Samples",
                inputNsApiVersions,
                inputNsLiterals,
                inputNsEnums,
                inputNsModels,
                inputNsClients,
                inputNsAuth);
            var mockInputLibrary = new Mock<InputLibrary>(_configFilePath);
            mockInputLibrary.Setup(p => p.InputNamespace).Returns(mockInputNs.Object);

            Mock<AzureTypeFactory>? mockTypeFactory = null;
            if (createCSharpTypeCore is not null)
            {
                mockTypeFactory = new Mock<AzureTypeFactory>() { CallBase = true };
                mockTypeFactory.Protected().Setup<CSharpType>("CreateCSharpTypeCore", ItExpr.IsAny<InputType>()).Returns(createCSharpTypeCore);
            }

            if (createClientCore is not null)
            {
                mockTypeFactory ??= new Mock<AzureTypeFactory>() { CallBase = true };
                mockTypeFactory.Protected().Setup<ClientProvider?>("CreateClientCore", ItExpr.IsAny<InputClient>()).Returns(createClientCore);
            }

            if (createLroOperationCore is not null)
            {
                mockTypeFactory ??= new Mock<AzureTypeFactory>() { CallBase = true };
                mockTypeFactory.Protected().Setup<LroOperationProvider?>("CreateLroOperationCore",
                    ItExpr.IsAny<InputLongRunningServiceMethod>(), ItExpr.IsAny<ClientProvider>()).Returns(createLroOperationCore);
            }

            // initialize the mock singleton instance of the plugin
            var codeModelInstance = typeof(CodeModelGenerator).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
            var clientModelInstance = typeof(ScmCodeModelGenerator).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
            var azureInstance = typeof(AzureClientGenerator).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic);
            // invoke the load method with the config file path
            var loadMethod = typeof(Configuration).GetMethod("Load", BindingFlags.Static | BindingFlags.NonPublic);
            object?[] parameters = [outputDirectory ?? _configFilePath, configurationJson];
            var config = loadMethod?.Invoke(null, parameters);
            var mockGeneratorContext = new Mock<GeneratorContext>(config!);
            var mockPluginInstance = new Mock<AzureClientGenerator>(mockGeneratorContext.Object) { CallBase = true };
            codeModelInstance!.SetValue(null, mockPluginInstance.Object);
            clientModelInstance!.SetValue(null, mockPluginInstance.Object);
            azureInstance!.SetValue(null, mockPluginInstance.Object);
            mockPluginInstance.SetupGet(p => p.InputLibrary).Returns(mockInputLibrary.Object);

            if (mockTypeFactory is not null)
            {
                mockPluginInstance.SetupGet(p => p.TypeFactory).Returns(mockTypeFactory.Object);
            }

            var sourceInputModel = new Mock<SourceInputModel>(() => new SourceInputModel(null, BuildLastContractCompilation(lastContractSources))) { CallBase = true };
            mockPluginInstance.Setup(p => p.SourceInputModel).Returns(sourceInputModel.Object);

            if (visitors != null)
            {
                var visitorsList = visitors.Invoke();
                foreach (var visitor in visitorsList)
                {
                    mockPluginInstance.Object.AddVisitor(visitor);
                }
            }
            else
            {
                var configureMethod = typeof(CodeModelGenerator).GetMethod(
                    "Configure",
                    BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.InvokeMethod
                );
                configureMethod!.Invoke(mockPluginInstance.Object, null);
            }

            return mockPluginInstance;
        }

        public static void SetCustomCodeView(TypeProvider typeProvider, TypeProvider customCodeTypeProvider)
        {
            typeProvider.GetType().BaseType!.GetField(
                    "_customCodeView",
                    BindingFlags.NonPublic | BindingFlags.Instance)?
                .SetValue(typeProvider, new Lazy<TypeProvider>(() => customCodeTypeProvider));
        }

        private static Compilation? BuildLastContractCompilation(IEnumerable<string>? sources)
        {
            if (sources is null)
            {
                return null;
            }

            var syntaxTrees = new List<SyntaxTree>();
            foreach (var src in sources)
            {
                syntaxTrees.Add(CSharpSyntaxTree.ParseText(src));
            }

            var references = new[]
            {
                MetadataReference.CreateFromFile(typeof(object).Assembly.Location)
            };

            return CSharpCompilation.Create(
                "LastContract",
                syntaxTrees,
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        }
    }
}
