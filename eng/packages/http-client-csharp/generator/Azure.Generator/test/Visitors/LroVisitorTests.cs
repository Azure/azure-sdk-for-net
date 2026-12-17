// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Generator.Providers;
using Azure.Generator.Tests.Common;
using Azure.Generator.Tests.TestHelpers;
using Azure.Generator.Visitors;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.EmitterRpc;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Tests.Visitors
{
    public class LroVisitorTests
    {
        [TestCase(true)]
        [TestCase(false)]
        public void OperationIdPreservesSignaturesAndWrapsProtocolOperation(bool hasResult)
        {
            var (output, client, lro, ordinary) = CreateOperationIdClient(hasResult);
            foreach (var method in client.Methods.OfType<ScmMethodProvider>())
            {
                var returnType = method.Signature.ReturnType!;
                if (method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Async))
                {
                    returnType = returnType.Arguments[0];
                }
                Assert.AreEqual("Operation", returnType.Name);
                if (hasResult && method.ServiceMethod == lro)
                {
                    Assert.AreEqual(method.Kind == ScmMethodKind.Protocol ? "BinaryData" : "Result", returnType.Arguments[0].Name);
                }
                if (method.Kind == ScmMethodKind.Protocol && method.ServiceMethod == ordinary)
                {
                    StringAssert.DoesNotContain("ProcessMessageWithMonitor", method.BodyStatements!.ToDisplayString());
                }
            }
            Assert.IsFalse(client.Methods.Any(m => m.Signature.Name.StartsWith("Rehydrate", StringComparison.Ordinal)));
            Assert.IsNull(AzureClientGenerator.Instance.TypeFactory.CreateOperationType(ordinary, client));
            var operation = GetOperationTypes(output).Single();
            Assert.AreEqual("StartOperation", operation.Name);
            Assert.AreSame(client, operation.DeclaringTypeProvider);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void WritesOperationIdOperation(bool hasResult)
        {
            var (output, _, _, _) = CreateOperationIdClient(hasResult);
            var clientLongRunningOps = output.TypeProviders.OfType<ClientLongRunningOpsProvider>().Single();

            Assert.AreEqual(Path.Combine("src", "Generated", "TestClient.LongRunningOps.cs"), clientLongRunningOps.RelativeFilePath);
            var file = new TypeProviderWriter(clientLongRunningOps).Write();
            Assert.AreEqual(Helpers.GetExpectedFromFile(hasResult.ToString()), file.Content);
        }

        private static IEnumerable<LroOperationProvider> GetOperationTypes(OutputLibrary output)
            => output.TypeProviders.OfType<ClientLongRunningOpsProvider>().SelectMany(c => c.NestedTypes).OfType<LroOperationProvider>();

        [TestCase(true)]
        [TestCase(false)]
        public void UpdatesProtocolMethodsWithOperationId(bool hasResult)
        {
            var (_, client, lro, _) = CreateOperationIdClient(hasResult);
            var protocolMethods = client.Methods.OfType<ScmMethodProvider>()
                .Where(m => m.ServiceMethod == lro && m.Kind == ScmMethodKind.Protocol);

            var file = new TypeProviderWriter(new MembersProvider("TestClient", methods: protocolMethods)).Write();
            Assert.AreEqual(Helpers.GetExpectedFromFile(hasResult.ToString()), file.Content);
        }

        // Renders a focused set of members so that a TestData baseline shows their full signatures and bodies.
        private sealed class MembersProvider : TypeProvider
        {
            private readonly string _name;
            private readonly MethodProvider[] _methods;
            private readonly PropertyProvider[] _properties;

            public MembersProvider(string name, IEnumerable<MethodProvider>? methods = null, IEnumerable<PropertyProvider>? properties = null)
            {
                _name = name;
                _methods = [.. methods ?? []];
                _properties = [.. properties ?? []];
            }

            protected override string BuildRelativeFilePath() => $"{Name}.cs";
            protected override string BuildName() => _name;
            protected override string BuildNamespace() => "Samples";
            protected override MethodProvider[] BuildMethods() => _methods;
            protected override PropertyProvider[] BuildProperties() => _properties;
        }

        private static (AzureOutputLibrary Output, ClientProvider Client, InputLongRunningServiceMethod Lro, InputLongRunningServiceMethod Ordinary) CreateOperationIdClient(
            bool hasResult, Func<InputServiceMethod, ClientProvider, TypeProvider?>? createOperationTypeCore = null)
        {
            var id = InputFactory.Property("id", InputPrimitiveType.String, wireName: "jobId");
            var pathParameter = InputFactory.PathParameter("operationId", InputPrimitiveType.String, isRequired: true);
            var pollingLink = new InputOperationLink(InputOperationLinkLocation.ResponseHeader,
                InputFactory.Property("operationLocation", InputPrimitiveType.String, serializedName: "Operation-Location"));
            var metadata = new InputLongRunningServiceMetadata(1, InputFactory.OperationResponse(), null,
            [
                new InputLroOperationIdPathMetadata(pollingLink, pathParameter, "/operations/{operationId}"),
                new InputLroOperationIdPropertyMetadata(id, [id])
            ]);
            var response = hasResult ? InputFactory.Model("Result") : null;
            var lro = InputFactory.LongRunningServiceMethod("start", InputFactory.Operation("start"),
                response: InputFactory.ServiceMethodResponse(response, null), longRunningServiceMetadata: metadata);
            var ordinary = InputFactory.LongRunningServiceMethod("ordinary", InputFactory.Operation("ordinary"));
            var inputClient = InputFactory.Client("TestClient", methods: [lro, ordinary]);
            var generator = MockHelpers.LoadMockGenerator(clients: () => [inputClient], createOperationTypeCore: createOperationTypeCore);
            var output = (AzureOutputLibrary)generator.Object.OutputLibrary;
            new TestLroVisitor().InvokeVisitLibrary(output);
            return (output, output.TypeProviders.OfType<ClientProvider>().Single(), lro, ordinary);
        }

        [Test]
        public void CreateOperationTypeCoreCanSuppressCachedOperation()
        {
            var calls = new List<(InputServiceMethod Method, ClientProvider Client)>();
            var (output, client, lro, ordinary) = CreateOperationIdClient(true, (requestedMethod, requestedClient) =>
            {
                calls.Add((requestedMethod, requestedClient));
                return null;
            });

            Assert.IsEmpty(output.TypeProviders.OfType<ClientLongRunningOpsProvider>());
            var protocolMethods = client.Methods.OfType<ScmMethodProvider>()
                .Where(m => m.ServiceMethod == lro && m.Kind == ScmMethodKind.Protocol).ToList();
            Assert.AreEqual(2, protocolMethods.Count);
            foreach (var method in protocolMethods)
            {
                StringAssert.DoesNotContain("ProcessMessageWithMonitor", method.BodyStatements!.ToDisplayString());
            }
            // The output library and the protocol methods of both methods request an operation type, but each null result is cached.
            CollectionAssert.AreEqual(new InputServiceMethod[] { lro, ordinary }, calls.Select(c => c.Method));
            Assert.IsTrue(calls.All(c => c.Client == client));
        }

        [Test]
        public void CreateOperationTypeCachesPerMethodAndClient()
        {
            var id = InputFactory.Property("id", InputPrimitiveType.String);
            var metadata = new InputLongRunningServiceMetadata(1, InputFactory.OperationResponse(), null,
                [new InputLroOperationIdPropertyMetadata(id, [id])]);
            var start = InputFactory.LongRunningServiceMethod("start", InputFactory.Operation("start"), longRunningServiceMetadata: metadata);
            var cancel = InputFactory.LongRunningServiceMethod("cancel", InputFactory.Operation("cancel"), longRunningServiceMetadata: metadata);
            var ordinary = InputFactory.LongRunningServiceMethod("ordinary", InputFactory.Operation("ordinary"));
            var firstInput = InputFactory.Client("FirstClient", methods: [start, cancel, ordinary]);
            var secondInput = InputFactory.Client("SecondClient");
            var calls = 0;
            MockHelpers.LoadMockGenerator(clients: () => [firstInput, secondInput], createOperationTypeCore: (method, client) =>
            {
                calls++;
                return method is InputLongRunningServiceMethod lro && lro.LongRunningServiceMetadata.OperationIds.Count > 0
                    ? new LroOperationProvider(lro, client)
                    : null;
            });
            var typeFactory = AzureClientGenerator.Instance.TypeFactory;
            var first = typeFactory.CreateClient(firstInput)!;
            var second = typeFactory.CreateClient(secondInput)!;

            // A key created again from the same method and client finds the cached operation type.
            var operation = typeFactory.CreateOperationType(start, first);
            Assert.IsNotNull(operation);
            Assert.AreSame(operation, typeFactory.CreateOperationType(start, first));
            Assert.AreEqual(1, calls);

            // The key distinguishes both the method and the client.
            var otherMethod = typeFactory.CreateOperationType(cancel, first);
            var otherClient = typeFactory.CreateOperationType(start, second);
            Assert.AreNotSame(operation, otherMethod);
            Assert.AreNotSame(operation, otherClient);
            Assert.AreNotSame(otherMethod, otherClient);
            Assert.AreEqual(3, calls);
            Assert.AreSame(otherMethod, typeFactory.CreateOperationType(cancel, first));
            Assert.AreSame(otherClient, typeFactory.CreateOperationType(start, second));
            Assert.AreEqual(3, calls);

            // A null result, for a method that selects no operation ID, is cached too.
            Assert.IsNull(typeFactory.CreateOperationType(ordinary, first));
            Assert.IsNull(typeFactory.CreateOperationType(ordinary, first));
            Assert.AreEqual(4, calls);
        }

        // Path styles, using a lowercase header name to cover its normalization.
        [TestCase(InputOperationLinkLocation.ResponseHeader, "operation-location", InputPathParameterStyle.Unknown, false, null, "Simple", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "operation-location", InputPathParameterStyle.Simple, false, null, "Simple", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "operation-location", InputPathParameterStyle.Simple, true, null, "Reserved", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "operation-location", InputPathParameterStyle.Label, false, null, "Label", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "operation-location", InputPathParameterStyle.Matrix, false, null, "Matrix", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "operation-location", InputPathParameterStyle.Path, false, null, "Path", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "operation-location", InputPathParameterStyle.Fragment, false, null, "UnsupportedPath", "unsupported-lro-operation-id-path")]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "Operation-Location", InputPathParameterStyle.Simple, false, "/jobs/{other}/status", "UnsupportedPath", "unsupported-lro-operation-id-path")]
        // Polling link sources: only the headers Azure.Core polls are supported.
        [TestCase(InputOperationLinkLocation.ResponseHeader, "azure-asyncoperation", InputPathParameterStyle.Simple, false, null, "AzureAsyncOperation", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "Location", InputPathParameterStyle.Simple, false, null, "Location", null)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "custom-link", InputPathParameterStyle.Simple, false, null, "Unsupported", "unsupported-lro-operation-id-source")]
        [TestCase(InputOperationLinkLocation.ResponseBody, "status_url", InputPathParameterStyle.Simple, false, null, "Unsupported", "unsupported-lro-operation-id-source")]
        [TestCase(InputOperationLinkLocation.Self, "status_url", InputPathParameterStyle.Simple, false, null, "Unsupported", "unsupported-lro-operation-id-source")]
        [TestCase(InputOperationLinkLocation.Unknown, "status_url", InputPathParameterStyle.Simple, false, null, "Unsupported", "unsupported-lro-operation-id-source")]
        // With a status-monitor property also selected, the path selection's link gates the body ID: an unsupported link
        // exposes no ID, and an unreadable route still limits the body ID to the polled link.
        [TestCase(InputOperationLinkLocation.ResponseHeader, "custom-link", InputPathParameterStyle.Simple, false, null, "Unsupported", "unsupported-lro-operation-id-source", true)]
        [TestCase(InputOperationLinkLocation.ResponseHeader, "Operation-Location", InputPathParameterStyle.Simple, false, "/jobs/{other}/status", "BodyWithUnsupportedPath", "unsupported-lro-operation-id-path", true)]
        public void WritesOperationIdForPollingLink(
            InputOperationLinkLocation linkLocation, string linkName, InputPathParameterStyle style, bool allowReserved,
            string? pollingPath, string expected, string? diagnostic, bool selectsProperty = false)
        {
            var parameter = InputFactory.PathParameter("id", InputPrimitiveType.String, serializedName: "wireId", allowReserved: allowReserved);
            typeof(InputPathParameter).GetProperty(nameof(InputPathParameter.Style))!.SetValue(parameter, style);
            var link = new InputOperationLink(linkLocation, InputFactory.Property("link", InputPrimitiveType.String, serializedName: linkName));
            var operation = CreateOperationWithPollingLink(link, parameter, out var diagnostics, pollingPath, selectsProperty);

            var file = new TypeProviderWriter(new MembersProvider(operation.Name, properties: operation.Properties.Where(p => p.Name == "Id"))).Write();
            Assert.AreEqual(Helpers.GetExpectedFromFile(expected), file.Content);
            if (diagnostic is null)
            {
                Assert.IsEmpty(diagnostics());
            }
            else
            {
                StringAssert.Contains(diagnostic, diagnostics());
                StringAssert.Contains("Start", diagnostics());
            }
        }

        private static LroOperationProvider CreateOperationWithPollingLink(
            InputOperationLink location, InputPathParameter parameter, out Func<string> diagnostics, string? pollingPath = null, bool selectsProperty = false)
        {
            var id = InputFactory.Property("id", InputPrimitiveType.String);
            InputLroOperationIdMetadata pathSelection = new InputLroOperationIdPathMetadata(
                location, parameter, pollingPath ?? $"/jobs{{{parameter.SerializedName}}}/status");
            var metadata = new InputLongRunningServiceMetadata(1, InputFactory.OperationResponse(), null,
                selectsProperty ? [pathSelection, new InputLroOperationIdPropertyMetadata(id, [id])] : [pathSelection]);
            var method = InputFactory.LongRunningServiceMethod("start", InputFactory.Operation("start"), longRunningServiceMetadata: metadata);
            var inputClient = InputFactory.Client("TestClient", methods: [method]);
            var generator = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var stream = new MemoryStream();
            var emitter = (Emitter)Activator.CreateInstance(typeof(Emitter),
                BindingFlags.Instance | BindingFlags.NonPublic, null, [stream], null)!;
            generator.SetupGet(g => g.Emitter).Returns(emitter);
            diagnostics = () => Encoding.UTF8.GetString(stream.ToArray());
            var client = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!;
            var operation = (LroOperationProvider)AzureClientGenerator.Instance.TypeFactory.CreateOperationType(method, client)!;
            _ = operation.Properties;
            return operation;
        }

        // Operation types are nested in their client, so methods with the same name in different clients don't collide.
        [Test]
        public void OperationNamesAreScopedToTheirClient()
        {
            var first = CreateOperationIdMethod("start");
            var second = CreateOperationIdMethod("start");
            var third = CreateOperationIdMethod("firstClientStart");
            var firstClient = InputFactory.Client("FirstClient", methods: [first]);
            var secondClient = InputFactory.Client("SecondClient", methods: [second]);
            var thirdClient = InputFactory.Client("ThirdClient", methods: [third]);
            MockHelpers.LoadMockGenerator(clients: () => [firstClient, secondClient, thirdClient]);
            var typeFactory = AzureClientGenerator.Instance.TypeFactory;

            var names = new[] { (first, firstClient), (second, secondClient), (third, thirdClient) }
                .Select(pair => typeFactory.CreateOperationType(pair.Item1, typeFactory.CreateClient(pair.Item2)!)!)
                .Select(operation => $"{operation.DeclaringTypeProvider!.Name}.{operation.Name}");
            CollectionAssert.AreEqual(
                new[] { "FirstClient.StartOperation", "SecondClient.StartOperation", "ThirdClient.FirstClientStartOperation" }, names);
        }

        // A nested type can't repeat a client member's name, and inside the client it would hide a namespace type with its name.
        [Test]
        public void OperationNamesAvoidClientMembersAndNamespaceTypes()
        {
            var start = CreateOperationIdMethod("start");
            var cancel = CreateOperationIdMethod("cancel");
            var resume = CreateOperationIdMethod("resume");
            var startOperation = InputFactory.LongRunningServiceMethod("startOperation", InputFactory.Operation("startOperation"));
            var inputClient = InputFactory.Client("TestClient", methods: [start, cancel, resume, startOperation]);
            InputFactory.Client("ResumeOperation", parent: inputClient);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient], inputModels: () => [InputFactory.Model("CancelOperation")]);
            var typeFactory = AzureClientGenerator.Instance.TypeFactory;
            var client = typeFactory.CreateClient(inputClient)!;

            Assert.AreEqual("StartOperation2", typeFactory.CreateOperationType(start, client)!.Name);
            Assert.AreEqual("CancelOperation2", typeFactory.CreateOperationType(cancel, client)!.Name);
            Assert.AreEqual("ResumeOperation2", typeFactory.CreateOperationType(resume, client)!.Name);
        }

        // Handwritten code in the client's namespace declares a StartOperation type and a TestClient member named CancelOperation.
        [Test]
        public async Task OperationNamesAvoidCustomizationTypesAndMembers()
        {
            var start = CreateOperationIdMethod("start");
            var cancel = CreateOperationIdMethod("cancel");
            var inputClient = InputFactory.Client("TestClient", methods: [start, cancel]);
            await MockHelpers.LoadMockGeneratorAsync(
                clients: () => [inputClient],
                compilation: () => Helpers.GetCompilationFromDirectoryAsync());
            var typeFactory = AzureClientGenerator.Instance.TypeFactory;
            var client = typeFactory.CreateClient(inputClient)!;

            Assert.AreEqual("StartOperation2", typeFactory.CreateOperationType(start, client)!.Name);
            Assert.AreEqual("CancelOperation2", typeFactory.CreateOperationType(cancel, client)!.Name);
        }

        private static InputLongRunningServiceMethod CreateOperationIdMethod(string name)
        {
            var id = InputFactory.Property("id", InputPrimitiveType.String);
            var metadata = new InputLongRunningServiceMetadata(1, InputFactory.OperationResponse(), null,
                [new InputLroOperationIdPropertyMetadata(id, [id])]);
            return InputFactory.LongRunningServiceMethod(name, InputFactory.Operation(name), longRunningServiceMetadata: metadata);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void WarnsWhenPagedLroHasSelectedOperationId(bool hasOperationId)
        {
            var property = InputFactory.Property("id", InputPrimitiveType.String);
            var metadata = new InputLongRunningServiceMetadata(1, InputFactory.OperationResponse(), null,
                hasOperationId ? [new InputLroOperationIdPropertyMetadata(property, [property])] : []);
            var paging = new InputLongRunningPagingServiceMethod(
                "list", "public", [], null, null, InputFactory.Operation("list"), [],
                InputFactory.ServiceMethodResponse(null, null), null, false, true, true, "Test.list",
                metadata, InputFactory.PagingMetadata([], null, null));
            var inputClient = InputFactory.Client("TestClient", methods: [paging]);
            var generator = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            using var stream = new MemoryStream();
            using var emitter = (Emitter)Activator.CreateInstance(typeof(Emitter),
                BindingFlags.Instance | BindingFlags.NonPublic, null, [stream], null)!;
            generator.SetupGet(g => g.Emitter).Returns(emitter);
            var client = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!;

            new TestLroVisitor().InvokeVisitServiceMethod(paging, client, null);
            var output = Encoding.UTF8.GetString(stream.ToArray());
            if (!hasOperationId)
            {
                Assert.IsEmpty(output);
            }
            else
            {
                StringAssert.Contains("AZLRO001", output);
                StringAssert.Contains("Test.list", output);
                StringAssert.Contains("not supported for paged operation", output);
            }
        }

        [Test]
        public void UpdatesLroSignatureNoResponseBody()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters);
            var lroServiceMethod = InputFactory.LongRunningServiceMethod("foo", lro, parameters: parameters);
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            foreach (var method in clientProvider!.Methods)
            {
                var updatedMethod = visitor.InvokeVisitMethod(method);
                Assert.IsNotNull(updatedMethod);
                var scmMethod = method as ScmMethodProvider;
                Assert.IsNotNull(scmMethod);
                var waitUntilParameter = scmMethod!.Signature.Parameters[0];
                Assert.IsTrue(waitUntilParameter.Type.Equals(typeof(WaitUntil)));
                Assert.AreEqual("waitUntil", waitUntilParameter.Name);

                Assert.IsTrue(scmMethod.Signature.ReturnType!.Equals(typeof(Operation)) ||
                              scmMethod.Signature.ReturnType!.Equals(new CSharpType(typeof(Task<>), typeof(Operation))));

                if (scmMethod.Kind == ScmMethodKind.Protocol)
                {
                    var requestContextParameter = scmMethod.Signature.Parameters[^1];
                    Assert.IsTrue(requestContextParameter.Type.Equals(typeof(RequestContext)));
                    Assert.AreEqual("context", requestContextParameter.Name);
                }
                else
                {
                    var cancellationTokenParameter = scmMethod.Signature.Parameters[^1];
                    Assert.IsTrue(cancellationTokenParameter.Type.Equals(typeof(CancellationToken)));
                    Assert.AreEqual("cancellationToken", cancellationTokenParameter.Name);
                }
            }
        }

        [Test]
        public void UpdatesLroSignatureWithResponseBody()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters);
            var responseModel = InputFactory.Model("foo");
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro, parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var responseModelProvider = AzureClientGenerator.Instance.TypeFactory.CreateModel(responseModel);
            Assert.IsNotNull(responseModelProvider);

            foreach (var method in clientProvider!.Methods)
            {
                var updatedMethod = visitor.InvokeVisitMethod(method);
                Assert.IsNotNull(updatedMethod);
                var scmMethod = method as ScmMethodProvider;
                Assert.IsNotNull(scmMethod);
                var waitUntilParameter = scmMethod!.Signature.Parameters[0];
                Assert.IsTrue(waitUntilParameter.Type.Equals(typeof(WaitUntil)));
                Assert.AreEqual("waitUntil", waitUntilParameter.Name);

                if (scmMethod.Kind == ScmMethodKind.Protocol)
                {
                    var requestContextParameter = scmMethod.Signature.Parameters[^1];
                    Assert.IsTrue(requestContextParameter.Type.Equals(typeof(RequestContext)));
                    Assert.AreEqual("context", requestContextParameter.Name);
                }
                else
                {
                    var cancellationTokenParameter = scmMethod.Signature.Parameters[^1];
                    Assert.IsTrue(cancellationTokenParameter.Type.Equals(typeof(CancellationToken)));
                    Assert.AreEqual("cancellationToken", cancellationTokenParameter.Name);
                    Assert.IsTrue(scmMethod.Signature.ReturnType!.Equals(new CSharpType(typeof(Operation<>), responseModelProvider!.Type)) ||
                                  scmMethod.Signature.ReturnType!.Equals(new CSharpType(typeof(Task<>), new CSharpType(typeof(Operation<>), responseModelProvider.Type))));
                }
            }
        }

        [Test]
        public void AddsFromLroResponseMethodAndRemovesExplicitOperatorForLroOnlyModel()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var responseModel = InputFactory.Model("foo");
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro,
                parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]),
                longRunningServiceMetadata: InputFactory.LongRunningServiceMetadata(
                    finalState: 1,
                    finalResponse: InputFactory.OperationResponse(),
                    resultPath: "someResultPath"));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var responseModelProvider = AzureClientGenerator.Instance.TypeFactory.CreateModel(responseModel);
            Assert.IsNotNull(responseModelProvider);

            var methodCollection = new ScmMethodProviderCollection(lroServiceMethod, clientProvider!);
            visitor.InvokeVisitServiceMethod(lroServiceMethod, clientProvider!, methodCollection);

            var serializationProvider = responseModelProvider!.SerializationProviders[0];

            // Check that FromLroResponse method was added
            var fromLroResponseMethod = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Name == "FromLroResponse");

            Assert.IsNotNull(fromLroResponseMethod);
            Assert.IsNotNull(fromLroResponseMethod!.BodyStatements);
            var result = fromLroResponseMethod!.BodyStatements!.ToDisplayString();
            Assert.AreEqual(Helpers.GetExpectedFromFile(), result);

            // Check that explicit operator was removed since model is only used in LRO
            var explicitOperator = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Explicit) &&
                                     m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Operator));
            Assert.IsNull(explicitOperator);

            // does not add the method again on subsequent calls
            visitor.InvokeVisitServiceMethod(lroServiceMethod, clientProvider!, methodCollection);
            serializationProvider = responseModelProvider!.SerializationProviders[0];
            fromLroResponseMethod = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Name == "FromLroResponse");
            result = fromLroResponseMethod!.BodyStatements!.ToDisplayString();
            Assert.AreEqual(Helpers.GetExpectedFromFile(), result);
        }

        [Test]
        public void RetainsExplicitOperatorWhenModelUsedInNonLroContext()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var responseModel = InputFactory.Model("foo");

            // Create an LRO method
            var lro = InputFactory.Operation(
                "lroOp",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "lroOp",
                lro,
                parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]),
                longRunningServiceMetadata: InputFactory.LongRunningServiceMetadata(
                    finalState: 1,
                    finalResponse: InputFactory.OperationResponse(),
                    resultPath: "someResultPath"));

            // Create a non-LRO method that also returns the same model
            var nonLroOp = InputFactory.Operation(
                "nonLroOp",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var nonLroServiceMethod = InputFactory.BasicServiceMethod(
                "nonLroOp",
                nonLroOp,
                parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));

            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod, nonLroServiceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var responseModelProvider = AzureClientGenerator.Instance.TypeFactory.CreateModel(responseModel);
            Assert.IsNotNull(responseModelProvider);

            var methodCollection = new ScmMethodProviderCollection(lroServiceMethod, clientProvider!);
            visitor.InvokeVisitServiceMethod(lroServiceMethod, clientProvider!, methodCollection);

            var serializationProvider = responseModelProvider!.SerializationProviders[0];

            // Check that FromLroResponse method was added
            var fromLroResponseMethod = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Name == "FromLroResponse");
            Assert.IsNotNull(fromLroResponseMethod);

            // Check that explicit operator was RETAINED since model is also used in non-LRO context
            var explicitOperator = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Explicit) &&
                                     m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Operator));
            Assert.IsNotNull(explicitOperator);
        }

        [Test]
        public void DoesNotAddFromLroResponseMethodWhenNoResultPath()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var responseModel = InputFactory.Model("foo");
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            // LRO service method without result path
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro,
                parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]),
                longRunningServiceMetadata: InputFactory.LongRunningServiceMetadata(
                    finalState: 1,
                    finalResponse: InputFactory.OperationResponse(),
                    resultPath: null)); // No result path
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var responseModelProvider = AzureClientGenerator.Instance.TypeFactory.CreateModel(responseModel);
            Assert.IsNotNull(responseModelProvider);

            var methodCollection = new ScmMethodProviderCollection(lroServiceMethod, clientProvider!);
            visitor.InvokeVisitServiceMethod(lroServiceMethod, clientProvider!, methodCollection);

            var serializationProvider = responseModelProvider!.SerializationProviders[0];

            // Check that FromLroResponse method was NOT added
            var fromLroResponseMethod = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Name == "FromLroResponse");
            Assert.IsNull(fromLroResponseMethod);

            // Explicit operator should still be present
            var explicitOperator = serializationProvider.Methods
                .FirstOrDefault(m => m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Explicit) &&
                                     m.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Operator));
            Assert.IsNotNull(explicitOperator);
        }

        [Test]
        public void UpdatesConvenienceMethodBody()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters);
            var responseModel = InputFactory.Model("foo");
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro, parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            var plugin = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var outputLibrary = plugin.Object.OutputLibrary;
            visitor.InvokeVisitLibrary(outputLibrary);

            var clientProvider = outputLibrary.TypeProviders.OfType<ClientProvider>().FirstOrDefault();
            Assert.IsNotNull(clientProvider);
            var convenienceMethod = clientProvider!.Methods
                .FirstOrDefault(m => m.Signature.Parameters.All(p => p.Name != "context"));

            Assert.IsNotNull(convenienceMethod);
            var actual = convenienceMethod!.BodyStatements!.ToDisplayString();
            Assert.AreEqual(Helpers.GetExpectedFromFile(), actual);
        }

        [Test]
        public void UpdatesConvenienceMethodBodyWithResultPath()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var responseModel = InputFactory.Model("foo");
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro, parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]),
                longRunningServiceMetadata: InputFactory.LongRunningServiceMetadata(
                    finalState: 1,
                    finalResponse: InputFactory.OperationResponse(),
                    resultPath: "result"));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            var plugin = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var outputLibrary = plugin.Object.OutputLibrary;
            visitor.InvokeVisitLibrary(outputLibrary);

            var clientProvider = outputLibrary.TypeProviders.OfType<ClientProvider>().FirstOrDefault();
            Assert.IsNotNull(clientProvider);
            var convenienceMethod = clientProvider!.Methods
                .FirstOrDefault(m => m.Signature.Name == "Foo"
                    && m.Signature.Parameters.All(p => p.Name != "context"));

            Assert.IsNotNull(convenienceMethod);
            var actual = convenienceMethod!.BodyStatements!.ToDisplayString();
            Assert.AreEqual(Helpers.GetExpectedFromFile(), actual);
        }

        [Test]
        public void UpdatesAsyncConvenienceMethodBodyWithResultPath()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var responseModel = InputFactory.Model("foo");
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro, parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]),
                longRunningServiceMetadata: InputFactory.LongRunningServiceMetadata(
                    finalState: 1,
                    finalResponse: InputFactory.OperationResponse(),
                    resultPath: "result"));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            var plugin = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var outputLibrary = plugin.Object.OutputLibrary;
            visitor.InvokeVisitLibrary(outputLibrary);

            var clientProvider = outputLibrary.TypeProviders.OfType<ClientProvider>().FirstOrDefault();
            Assert.IsNotNull(clientProvider);
            var asyncConvenienceMethod = clientProvider!.Methods
                .FirstOrDefault(m => m.Signature.Name == "FooAsync"
                    && m.Signature.Parameters.All(p => p.Name != "context"));

            Assert.IsNotNull(asyncConvenienceMethod);
            var actual = asyncConvenienceMethod!.BodyStatements!.ToDisplayString();
            Assert.AreEqual(Helpers.GetExpectedFromFile(), actual);
        }

        [Test]
        public void UpdatesProtocolMethodBody()
        {
            var visitor = new TestLroVisitor();
            List<InputParameter> parameters =
            [
                InputFactory.BodyParameter("p1", InputPrimitiveType.String)
            ];
            List<InputMethodParameter> methodParameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters);
            var responseModel = InputFactory.Model("foo");
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro, parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            var plugin = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var outputLibrary = plugin.Object.OutputLibrary;
            visitor.InvokeVisitLibrary(outputLibrary);

            var clientProvider = outputLibrary.TypeProviders.OfType<ClientProvider>().FirstOrDefault();
            Assert.IsNotNull(clientProvider);
            var protocolMethod = clientProvider!.Methods
                .FirstOrDefault(m => m.Signature.Parameters.Any(p => p.Name == "context"));

            Assert.IsNotNull(protocolMethod);
            var actual = protocolMethod!.BodyStatements!.ToDisplayString();
            Assert.AreEqual(Helpers.GetExpectedFromFile(), actual);
        }

        // Regression test for the Async-suffix scope-name bug: when both visitors run
        // (DistributedTracingVisitor adds the outer client-method scope, LroVisitor rewrites
        // the ProcessMessage call and injects the polling scope argument), the async protocol
        // method must use the stripped scope name ("TestClient.Foo") in BOTH places, never
        // "TestClient.FooAsync".
        [Test]
        public void AsyncProtocolMethodUsesStrippedScopeNameForOuterScopeAndScopeArg()
        {
            var lroVisitor = new TestLroVisitor();
            var tracingVisitor = new TestDistributedTracingVisitor();
            List<InputParameter> parameters =
            [
                InputFactory.BodyParameter("p1", InputPrimitiveType.String)
            ];
            List<InputMethodParameter> methodParameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters);
            var responseModel = InputFactory.Model("foo");
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro, parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            var plugin = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var outputLibrary = plugin.Object.OutputLibrary;

            // Run the visitors in the same order as the real generation pipeline:
            // DistributedTracingVisitor wraps the body with the outer scope first,
            // then LroVisitor rewrites the inner ProcessMessage call / scope argument.
            tracingVisitor.InvokeVisitLibrary(outputLibrary);
            lroVisitor.InvokeVisitLibrary(outputLibrary);

            var clientProvider = outputLibrary.TypeProviders.OfType<ClientProvider>().FirstOrDefault();
            Assert.IsNotNull(clientProvider);
            var asyncProtocolMethod = clientProvider!.Methods
                .FirstOrDefault(m => m.Signature.Name == "FooAsync"
                    && m.Signature.Parameters.Any(p => p.Name == "context"));

            Assert.IsNotNull(asyncProtocolMethod);
            var actual = asyncProtocolMethod!.BodyStatements!.ToDisplayString();

            // The expected snapshot captures both the outer scope (added by
            // DistributedTracingVisitor) and the ProcessMessageAsync scope argument (added by
            // LroVisitor), both of which must use the stripped scope name "TestClient.Foo"
            // rather than the Async-suffixed "TestClient.FooAsync".
            Assert.AreEqual(Helpers.GetExpectedFromFile(), actual);
        }

        // Regression: a convenience LRO method body whose `return Response.FromValue(...)` call has
        // an argument shape that does NOT match `(T)response` (i.e. Arguments[0] is not a CastExpression)
        // must not crash the visitor. Before the fix, the cast was unwrapped via
        // `(Arguments[0] as CastExpression)!.Inner`, which threw NullReferenceException for any
        // unexpected shape. The visitor should leave such statements unchanged.
        [Test]
        public void VisitExpressionStatement_FromValueWithNonCastArg_LeavesStatementUnchanged()
        {
            var (visitor, convenienceMethod) = BuildConvenienceMethodForExpressionStatementGuardTests();

            // return Response.FromValue("not-a-cast", "response");  // Arguments[0] is a Literal, not a Cast.
            var statement = new KeywordExpression(
                "return",
                Static(typeof(Response)).Invoke(
                    "FromValue",
                    [Literal("not-a-cast"), Literal("response")])).Terminate();
            var expressionStatement = (ExpressionStatement)statement;

            MethodBodyStatement? result = null;
            Assert.DoesNotThrow(() =>
                result = visitor.InvokeVisitExpressionStatement(expressionStatement, convenienceMethod));
            Assert.AreSame(expressionStatement, result);
        }

        // Regression: a `return Response.FromValue()` call with no arguments must not crash the
        // visitor on the Arguments[0] index access.
        [Test]
        public void VisitExpressionStatement_FromValueWithNoArgs_LeavesStatementUnchanged()
        {
            var (visitor, convenienceMethod) = BuildConvenienceMethodForExpressionStatementGuardTests();

            var statement = new KeywordExpression(
                "return",
                Static(typeof(Response)).Invoke("FromValue", System.Array.Empty<ValueExpression>())).Terminate();
            var expressionStatement = (ExpressionStatement)statement;

            MethodBodyStatement? result = null;
            Assert.DoesNotThrow(() =>
                result = visitor.InvokeVisitExpressionStatement(expressionStatement, convenienceMethod));
            Assert.AreSame(expressionStatement, result);
        }

        private static (TestLroVisitor Visitor, ScmMethodProvider ConvenienceMethod)
            BuildConvenienceMethodForExpressionStatementGuardTests()
        {
            var visitor = new TestLroVisitor();
            List<InputMethodParameter> parameters =
            [
                InputFactory.MethodParameter("p1", InputPrimitiveType.String)
            ];
            var responseModel = InputFactory.Model("foo");
            var lro = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                lro,
                parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [lroServiceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            // Pick the synchronous convenience method (no `context` param) to satisfy the visitor's
            // gate `scmMethod.IsLroMethod() && scmMethod.Kind != ScmMethodKind.Protocol`.
            var convenienceMethod = clientProvider!.Methods
                .OfType<ScmMethodProvider>()
                .FirstOrDefault(m => m.Signature.Name == "Foo"
                    && m.Signature.Parameters.All(p => p.Name != "context"));
            Assert.IsNotNull(convenienceMethod);
            return (visitor, convenienceMethod!);
        }

        private class TestLroVisitor : LroVisitor
        {
            public MethodProvider? InvokeVisitMethod(MethodProvider method)
            {
                return base.VisitMethod(method);
            }

            public ScmMethodProviderCollection? InvokeVisitServiceMethod(
                InputServiceMethod serviceMethod,
                ClientProvider client,
                ScmMethodProviderCollection? methodCollection)
            {
                return base.Visit(serviceMethod, client, methodCollection);
            }

            public void InvokeVisitLibrary(OutputLibrary library)
            {
                base.VisitLibrary(library);
            }

            public MethodBodyStatement? InvokeVisitExpressionStatement(
                ExpressionStatement expressionStatement,
                MethodProvider method)
            {
                return base.VisitExpressionStatement(expressionStatement, method);
            }
        }

        private class TestDistributedTracingVisitor : DistributedTracingVisitor
        {
            public TestDistributedTracingVisitor()
                : base(
                    new CSharpType(typeof(ClientDiagnostics)),
                    new CSharpType(typeof(DiagnosticScope)))
            {
            }

            public void InvokeVisitLibrary(OutputLibrary library)
            {
                base.VisitLibrary(library);
            }
        }
    }
}