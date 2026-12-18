// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.SourceInput;
using Moq;

namespace Client.Plugin.Tests.TestHelpers
{
    internal static class MockHelpers
    {
        private const string ConfigurationJson = """{ "package-name": "Samples" }""";

        // Loads the unbranded generator the plugin runs in, so clients are built with the System.ClientModel APIs.
        public static Mock<ScmCodeModelGenerator> LoadMockGenerator(Func<IReadOnlyList<InputClient>>? clients = null)
        {
            var inputNamespace = new Mock<InputNamespace>(
                "Samples",
                Array.Empty<string>(),
                Array.Empty<InputLiteralType>(),
                Array.Empty<InputEnumType>(),
                Array.Empty<InputModelType>(),
                clients?.Invoke() ?? [],
                new InputAuth(null, null));
            var inputLibrary = new Mock<InputLibrary>(AppContext.BaseDirectory);
            inputLibrary.Setup(p => p.InputNamespace).Returns(inputNamespace.Object);

            var loadMethod = typeof(Configuration).GetMethod("Load", BindingFlags.Static | BindingFlags.NonPublic);
            var configuration = loadMethod!.Invoke(null, [AppContext.BaseDirectory, ConfigurationJson]);
            var generatorContext = new Mock<GeneratorContext>(configuration!);
            var generator = new Mock<ScmCodeModelGenerator>(generatorContext.Object) { CallBase = true };

            typeof(CodeModelGenerator).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, generator.Object);
            typeof(ScmCodeModelGenerator).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic)!.SetValue(null, generator.Object);
            generator.SetupGet(p => p.InputLibrary).Returns(inputLibrary.Object);
            var sourceInputModel = new Mock<SourceInputModel>(() => new SourceInputModel(null, null)) { CallBase = true };
            generator.Setup(p => p.SourceInputModel).Returns(sourceInputModel.Object);

            return generator;
        }
    }
}
