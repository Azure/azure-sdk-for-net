// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Linq;
using Azure.Generator.Tests.Common;
using Azure.Generator.Tests.TestHelpers;
using Azure.Generator.Visitors;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Tests.Visitors
{
    public class MatchConditionsHeadersVisitorTests
    {
        private static readonly CSharpType ETagType = new CSharpType(typeof(ETag)).WithNullable(true);
        private static readonly CSharpType MatchConditionsType = new CSharpType(typeof(MatchConditions)).WithNullable(true);
        private static readonly CSharpType RequestConditionsType = new CSharpType(typeof(RequestConditions)).WithNullable(true);

        [Test]
        public void TestUpdatesParametersInMethods_AllMatchConditionHeaderParameters()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var methodParameters = CreateAllMatchConditionMethodParameters();
            var parameters = CreateAllMatchConditionHttpParameters();
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.BasicServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the RequestConditions parameter is added to all the client methods
                Assert.AreEqual(2, method.Signature.Parameters.Count);
                Assert.IsTrue(method.Signature.Parameters[0].Name == "requestConditions");
            }
        }

        [Test]
        public void TestValidateCreateRequestMethod_AllMatchConditionHeaderParameters()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var methodParameters = CreateAllMatchConditionMethodParameters();
            var parameters = CreateAllMatchConditionHttpParameters();
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var methods = restClient.Methods;
            Assert.IsTrue(methods.Count > 0, "RestClient should have methods defined.");

            // visit the method
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, methods[0]);

            var writer = new TypeProviderWriter(clientProvider!.RestClient);
            var file = writer.Write();

            Assert.AreEqual(Helpers.GetExpectedFromFile(), file.Content);
        }

        [TestCase("ifMatch")]
        [TestCase("If-Match")]
        [TestCase("ifNoneMatch")]
        [TestCase("If-None-Match")]
        public void TestSingleIfMatchParameterTransformedCorrectly(string conditionName)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the RequestConditions parameter is added to all the client methods
                Assert.AreEqual(2, method.Signature.Parameters.Count);
                Assert.IsTrue(method.Signature.Parameters[0].Name == conditionName.ToVariableName());
                Assert.IsTrue(method.Signature.Parameters[0].Type.Equals(ETagType));
            }
        }

        [TestCase("ifMatch")]
        [TestCase("If-Match")]
        [TestCase("ifNoneMatch")]
        [TestCase("If-None-Match")]
        public void TestValidateCreateRequestMethod_SingleIfMatchParameter(string conditionName)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var methods = restClient.Methods;
            Assert.IsTrue(methods.Count > 0, "RestClient should have methods defined.");

            // visit the method
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, methods[0]);

            var writer = new TypeProviderWriter(clientProvider!.RestClient);
            var file = writer.Write();

            Assert.AreEqual(Helpers.GetExpectedFromFile(conditionName), file.Content);
        }

        // Regression test ensuring that when the conditional header parameter uses the
        // Azure.Core.eTag scalar (which is mapped to the ETag struct), the generated body
        // accesses ".Value" on the ETag? parameter directly instead of incorrectly appending
        // ".Value" to a wrapping expression like TypeFormatters.ConvertToString(ifMatch).Value.
        [TestCase("ifMatch")]
        [TestCase("If-Match")]
        [TestCase("ifNoneMatch")]
        [TestCase("If-None-Match")]
        public void TestValidateCreateRequestMethod_SingleIfMatchETagScalarParameter(string conditionName)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var parameters = new List<InputParameter>
            {
                CreateTestParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header, type: eTagType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header, type: eTagType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var methods = restClient.Methods;
            Assert.IsTrue(methods.Count > 0, "RestClient should have methods defined.");

            // visit the method
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, methods[0]);

            var writer = new TypeProviderWriter(clientProvider!.RestClient);
            var file = writer.Write();

            // The output for the Azure.Core.eTag scalar should generate ifMatch.Value, not the
            // broken TypeFormatters.ConvertToString(ifMatch).Value.
            Assert.AreEqual(Helpers.GetExpectedFromFile(conditionName), file.Content);
        }

        [Test]
        public void TestValidateCreateRequestMethod_CustomETagScalarParameter()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifMatch", "x-ms-blob-if-match", InputRequestLocation.Header, type: eTagType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifMatch", "x-ms-blob-if-match", InputRequestLocation.Header, type: eTagType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var method = restClient.Methods.First();
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, method);

            var writer = new TypeProviderWriter(restClient);
            var file = writer.Write();

            Assert.AreEqual(Helpers.GetExpectedFromFile(), file.Content);
        }

        // Regression test ensuring that a required conditional header using the Azure.Core.eTag scalar
        // is written using the ETag header format (request.Headers.Add(name, ETag)) instead of
        // TypeFormatters.ConvertToString(ifMatch), which strips the quotes from strong ETags.
        [TestCase("If-Match")]
        [TestCase("If-None-Match")]
        public void TestValidateCreateRequestMethod_RequiredIfMatchETagScalarParameter(string conditionName)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var parameters = new List<InputParameter>
            {
                CreateTestParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header, isRequired: true, type: eTagType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter(conditionName.ToVariableName(), conditionName, InputRequestLocation.Header, isRequired: true, type: eTagType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var method = restClient.Methods.First();
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, method);

            var writer = new TypeProviderWriter(restClient);
            var file = writer.Write();

            Assert.AreEqual(Helpers.GetExpectedFromFile(conditionName), file.Content);
        }

        [Test]
        public void TestValidateCreateRequestMethod_RequiredCustomETagScalarParameter()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifMatch", "x-ms-blob-if-match", InputRequestLocation.Header, isRequired: true, type: eTagType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifMatch", "x-ms-blob-if-match", InputRequestLocation.Header, isRequired: true, type: eTagType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var method = restClient.Methods.First();
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, method);

            var writer = new TypeProviderWriter(restClient);
            var file = writer.Write();

            Assert.AreEqual(Helpers.GetExpectedFromFile(), file.Content);
        }

        // Regression test ensuring that a required conditional header is not grouped with
        // the optional conditional headers of the same operation.
        [Test]
        public void TestValidateCreateRequestMethod_RequiredIfMatchWithOptionalIfNoneMatch()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header, isRequired: true, type: eTagType),
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header, isRequired: true, type: eTagType),
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var method = restClient.Methods.First();
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, method);

            var writer = new TypeProviderWriter(restClient);
            var file = writer.Write();

            Assert.AreEqual(Helpers.GetExpectedFromFile(), file.Content);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TestRequiredConditionalHeaderIsNotGrouped(bool includeModificationTimeHeader)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header, isRequired: true, type: eTagType),
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header, isRequired: true, type: eTagType),
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType)
            };
            if (includeModificationTimeHeader)
            {
                var dateType = new InputDateTimeType(DateTimeKnownEncoding.Rfc7231, "utcDateTime", "TypeSpec.utcDateTime", InputPrimitiveType.String);
                parameters.Add(CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, type: dateType));
                methodParameters.Add(CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, type: dateType));
            }
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var createRequestMethod = restClient.Methods.OfType<ScmMethodProvider>().First();
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, createRequestMethod);

            Assert.AreEqual(
                Helpers.GetExpectedFromFile(method: includeModificationTimeHeader
                    ? nameof(TestRequiredConditionalHeaderIsNotGrouped)
                    : nameof(TestValidateCreateRequestMethod_RequiredIfMatchWithOptionalIfNoneMatch)),
                new TypeProviderWriter(restClient).Write().Content);

            var methods = new List<ScmMethodProvider> { createRequestMethod };
            methods.AddRange(new ScmMethodProviderCollection(serviceMethod, clientProvider!));

            foreach (var method in methods)
            {
                visitor.VisitScmMethod(method);

                // The required If-Match parameter is kept as a non-nullable ETag parameter
                var ifMatchParameter = method.Signature.Parameters.FirstOrDefault(p => p.Name == "ifMatch");
                Assert.IsNotNull(ifMatchParameter, $"Required If-Match parameter should be kept in {method.Signature.Name}.");
                Assert.IsTrue(ifMatchParameter!.Type.Equals(new CSharpType(typeof(ETag))));
                Assert.IsFalse(ifMatchParameter.Type.IsNullable);

                // The optional conditional headers are transformed
                if (includeModificationTimeHeader)
                {
                    Assert.IsTrue(method.Signature.Parameters.Any(p => p.Name == "requestConditions"));
                    Assert.IsFalse(method.Signature.Parameters.Any(p => p.Name == "ifNoneMatch" || p.Name == "ifModifiedSince"));
                }
                else
                {
                    var ifNoneMatchParameter = method.Signature.Parameters.FirstOrDefault(p => p.Name == "ifNoneMatch");
                    Assert.IsNotNull(ifNoneMatchParameter);
                    Assert.IsTrue(ifNoneMatchParameter!.Type.Equals(ETagType));
                }

                if (method.Kind == ScmMethodKind.Protocol)
                {
                    var body = method.BodyStatements!.ToDisplayString();
                    var expectedArguments = includeModificationTimeHeader
                        ? "CreateFooRequest(ifMatch, requestConditions, context)"
                        : "CreateFooRequest(ifMatch, ifNoneMatch, context)";
                    StringAssert.Contains(expectedArguments, body);
                }
            }
        }

        [TestCase(false)]
        [TestCase(true)]
        public void TestGroupedConditionalHeadersWithHyphenatedParameterNames(bool includeRequiredHeader)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var dateType = new InputDateTimeType(DateTimeKnownEncoding.Rfc7231, "utcDateTime", "TypeSpec.utcDateTime", InputPrimitiveType.String);
            var parameters = new List<InputParameter>();
            var methodParameters = new List<InputMethodParameter>();

            if (includeRequiredHeader)
            {
                parameters.Add(CreateTestParameter("required-match", "If-Match", InputRequestLocation.Header, isRequired: true, type: eTagType));
                methodParameters.Add(CreateTestMethodParameter("required-match", "If-Match", InputRequestLocation.Header, isRequired: true, type: eTagType));
            }
            else
            {
                parameters.Add(CreateTestParameter("if-match", "If-Match", InputRequestLocation.Header, type: eTagType));
                methodParameters.Add(CreateTestMethodParameter("if-match", "If-Match", InputRequestLocation.Header, type: eTagType));
            }
            parameters.Add(CreateTestParameter("if-none-match", "If-None-Match", InputRequestLocation.Header, type: eTagType));
            methodParameters.Add(CreateTestMethodParameter("if-none-match", "If-None-Match", InputRequestLocation.Header, type: eTagType));
            if (includeRequiredHeader)
            {
                parameters.Add(CreateTestParameter("if-modified-since", "If-Modified-Since", InputRequestLocation.Header, type: dateType));
                methodParameters.Add(CreateTestMethodParameter("if-modified-since", "If-Modified-Since", InputRequestLocation.Header, type: dateType));
            }

            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation("foo", parameters: parameters, responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod("foo", operation, parameters: methodParameters, response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!;
            var methods = new ScmMethodProviderCollection(serviceMethod, clientProvider);
            ScmMethodProvider? protocolMethod = null;
            foreach (var method in methods)
            {
                visitor.VisitScmMethod(method);
                if (method.Kind == ScmMethodKind.Protocol && method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Async))
                {
                    protocolMethod = method;
                }
            }

            Assert.IsNotNull(protocolMethod);
            clientProvider.Update(methods: [protocolMethod!], constructors: [], properties: [], fields: [], nestedTypes: []);
            var output = new TypeProviderWriter(clientProvider).Write().Content;
            var actualMethod = CSharpSyntaxTree.ParseText(output).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
            var expectedMethod = SyntaxFactory.ParseMemberDeclaration(Helpers.GetExpectedFromFile(includeRequiredHeader.ToString()))!;
            Assert.AreEqual(expectedMethod.NormalizeWhitespace().ToFullString(), actualMethod.WithoutLeadingTrivia().NormalizeWhitespace().ToFullString());
        }

        [Test]
        public void TestGroupedHeaderDoesNotReplaceResponseLocalWithSameName()
        {
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("value", "If-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("value", "If-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType)
            };
            var operation = InputFactory.Operation("foo", parameters: parameters);
            var serviceMethod = InputFactory.BasicServiceMethod("foo", operation, parameters: methodParameters);
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var client = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!;
            var ifMatch = new ParameterProvider(methodParameters[0]);
            var ifNoneMatch = new ParameterProvider(methodParameters[1]);
            var result = new ParameterProvider("result", $"result", typeof(Response));
            var signature = new MethodSignature("Foo", null, MethodSignatureModifiers.Public,
                new CSharpType(typeof(Response<>), typeof(int)), null, [result, ifMatch, ifNoneMatch]);
            var responseValue = new VariableExpression(typeof(int), "value");
            var body = new MethodBodyStatements([
                ((VariableExpression)result).Assign(This.Invoke("Send", [ifMatch, ifNoneMatch])).Terminate(),
                Declare(responseValue, Literal(42)),
                Return(Static(typeof(Response)).Invoke("FromValue", [responseValue, result]))
            ]);
            var method = new ScmMethodProvider(signature, body, client, ScmMethodKind.Convenience, serviceMethod: serviceMethod);

            new TestMatchConditionsHeaderVisitor().VisitScmMethod(method);
            client.Update(methods: [method], constructors: [], properties: [], fields: [], nestedTypes: []);
            var output = new TypeProviderWriter(client).Write().Content;
            var actualMethod = CSharpSyntaxTree.ParseText(output).GetRoot().DescendantNodes().OfType<MethodDeclarationSyntax>().Single();
            var expectedMethod = SyntaxFactory.ParseMemberDeclaration(Helpers.GetExpectedFromFile())!;
            Assert.AreEqual(expectedMethod.NormalizeWhitespace().ToFullString(), actualMethod.WithoutLeadingTrivia().NormalizeWhitespace().ToFullString());
        }

        [TestCase("If-Match", "If-None-Match")]
        [TestCase("If-None-Match", "If-Match")]
        public void TestRequiredETagWithOptionalConditionsWritesOnlySupportedHeaders(string requiredHeader, string optionalHeader)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var dateType = new InputDateTimeType(DateTimeKnownEncoding.Rfc7231, "utcDateTime", "TypeSpec.utcDateTime", InputPrimitiveType.String);
            var parameters = new List<InputParameter>
            {
                CreateTestParameter(requiredHeader.ToVariableName(), requiredHeader, InputRequestLocation.Header, isRequired: true, type: eTagType),
                CreateTestParameter(optionalHeader.ToVariableName(), optionalHeader, InputRequestLocation.Header, type: eTagType),
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, type: dateType),
                CreateTestParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header, type: dateType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter(requiredHeader.ToVariableName(), requiredHeader, InputRequestLocation.Header, isRequired: true, type: eTagType),
                CreateTestMethodParameter(optionalHeader.ToVariableName(), optionalHeader, InputRequestLocation.Header, type: eTagType),
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, type: dateType),
                CreateTestMethodParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header, type: dateType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation("foo", parameters: parameters, responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod("foo", operation, parameters: methodParameters, response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var restClient = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!.RestClient;
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, restClient.Methods.First());
            var output = new TypeProviderWriter(restClient).Write().Content;

            Assert.AreEqual(Helpers.GetExpectedFromFile(requiredHeader), output);
        }

        [Test]
        public void TestRequiredDateWithOptionalConditionsWritesOnlySupportedHeaders()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var dateType = new InputDateTimeType(DateTimeKnownEncoding.Rfc7231, "utcDateTime", "TypeSpec.utcDateTime", InputPrimitiveType.String);
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, isRequired: true, type: dateType),
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header, type: dateType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, isRequired: true, type: dateType),
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestMethodParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header, type: dateType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation("foo", parameters: parameters, responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod("foo", operation, parameters: methodParameters, response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var restClient = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!.RestClient;
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, restClient.Methods.First());
            var output = new TypeProviderWriter(restClient).Write().Content;

            Assert.AreEqual(Helpers.GetExpectedFromFile(), output);
        }

        [Test]
        public void TestOptionalConditionsRetainBulkSerialization()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var eTagType = InputFactory.Primitive.String("eTag", "Azure.Core.eTag");
            var dateType = new InputDateTimeType(DateTimeKnownEncoding.Rfc7231, "utcDateTime", "TypeSpec.utcDateTime", InputPrimitiveType.String);
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, type: dateType)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, type: eTagType),
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header, type: dateType)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation("foo", parameters: parameters, responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod("foo", operation, parameters: methodParameters, response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var restClient = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient)!.RestClient;
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, restClient.Methods.First());
            var output = new TypeProviderWriter(restClient).Write().Content;

            Assert.AreEqual(Helpers.GetExpectedFromFile(), output);
        }

        [Test]
        public void TestValidateCreateRequestMethod_RequestConditionParameter()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header),
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestParameter("contentType", "Content-Type", InputRequestLocation.Header),
                CreateTestParameter("foo", "foo", InputRequestLocation.Body)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestMethodParameter("contentType", "Content-Type", InputRequestLocation.Header),
                CreateTestMethodParameter("foo", "foo", InputRequestLocation.Body)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var restClient = clientProvider!.RestClient;
            var methods = restClient.Methods;
            Assert.IsTrue(methods.Count > 0, "RestClient should have methods defined.");

            // visit the method
            _ = visitor.VisitCreateRequest(serviceMethod, restClient, methods[0]);

            var writer = new TypeProviderWriter(clientProvider!.RestClient);
            var file = writer.Write();

            Assert.AreEqual(Helpers.GetExpectedFromFile(), file.Content);
        }

        [Test]
        public void TestProtocolMethodValidation()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header),
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            MethodProvider? protocolMethod = null;
            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                if (method.Kind == ScmMethodKind.Protocol && method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Async))
                {
                    protocolMethod = method;
                }
            }

            Assert.IsNotNull(protocolMethod, "Protocol method should be found.");
            Assert.IsNotNull(protocolMethod?.BodyStatements);

            var result = protocolMethod!.BodyStatements!.ToDisplayString();
            Assert.AreEqual(Helpers.GetExpectedFromFile(), result);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void TestProtocolMethodParameterOptionality(bool isRequired)
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, isRequired),
                CreateTestParameter("foo", "foo", InputRequestLocation.Body, isRequired),
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header, isRequired),
                CreateTestMethodParameter("foo", "foo", InputRequestLocation.Body, isRequired)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            MethodProvider? protocolMethod = null;
            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                if (method.Kind == ScmMethodKind.Protocol && method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Async))
                {
                    protocolMethod = method;
                }
            }

            Assert.IsNotNull(protocolMethod, "Protocol method should be found.");
            Assert.AreEqual(3, protocolMethod!.Signature.Parameters.Count, "Protocol method should have two parameters.");

            var etagParameter = protocolMethod.Signature.Parameters.FirstOrDefault(p => p.Name == "ifNoneMatch");
            Assert.IsNotNull(etagParameter, "If-None-Match parameter should be present.");
            var contextParameter = protocolMethod.Signature.Parameters.FirstOrDefault(p => p.Name == "context");
            Assert.IsNotNull(contextParameter, "Context parameter should be present.");

            Assert.AreEqual(isRequired, etagParameter!.DefaultValue == null);
        }

        [Test]
        public void TestDoesNotChangeNonMatchConditionParameters()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = CreateMixedHttpParameters();
            var methodParameters = CreateMixedMethodParameters();
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the RequestConditions parameter is added to all the client methods
                Assert.AreEqual(3, method.Signature.Parameters.Count);
                Assert.IsTrue(method.Signature.Parameters[0].Type.Equals(ETagType));
                Assert.IsFalse(method.Signature.Parameters[1].Type.Equals(ETagType));
            }
        }

        [Test]
        public void TestIgnoresMethodsWithoutMatchConditionHeaders()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("authorization", "Authorization", InputRequestLocation.Header),
                CreateTestParameter("contentType", "Content-Type", InputRequestLocation.Header)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("authorization", "Authorization", InputRequestLocation.Header),
                CreateTestMethodParameter("contentType", "Content-Type", InputRequestLocation.Header)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the parameters are unchanged
                Assert.AreEqual(3, method.Signature.Parameters.Count);
                Assert.IsTrue(method.Signature.Parameters.Any(p => p.Name == "authorization"));
                Assert.IsTrue(method.Signature.Parameters.Any(p => p.Name == "contentType"));
                Assert.IsFalse(method.Signature.Parameters.Any(p => p.Name == "requestConditions"));
                Assert.IsFalse(method.Signature.Parameters.Any(p => p.Name == "matchConditions"));
                Assert.IsFalse(method.Signature.Parameters.Any(p => p.Type.Equals(ETagType)));
            }
        }

        [Test]
        public void TestHandlesMultipleMatchConditionHeaders()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the MatchConditions parameter is added
                Assert.AreEqual(2, method.Signature.Parameters.Count);
                Assert.IsTrue(method.Signature.Parameters[0].Name == "matchConditions");
                Assert.IsTrue(method.Signature.Parameters[0].Type.Equals(MatchConditionsType));
            }
        }

        [Test]
        public void TestHandlesDateBasedConditionHeaders()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestMethodParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the RequestConditions parameter is added
                Assert.AreEqual(2, method.Signature.Parameters.Count);
                Assert.IsTrue(method.Signature.Parameters[0].Name == "requestConditions");
                Assert.IsTrue(method.Signature.Parameters[0].Type.Equals(RequestConditionsType));
            }
        }

        [Test]
        public void TestHandleMultipleMixedConditionalHeaders()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestParameter("someOtherParam", "some-other-param", InputRequestLocation.Query)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestMethodParameter("someOtherParam", "some-other-param", InputRequestLocation.Query)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the RequestConditions parameter is added
                Assert.AreEqual(3, method.Signature.Parameters.Count);
                Assert.IsTrue(method.Signature.Parameters[0].Name == "requestConditions");
                Assert.IsTrue(method.Signature.Parameters[0].Type.Equals(RequestConditionsType));
                Assert.IsTrue(method.Signature.Parameters[1].Name == "someOtherParam");
                Assert.IsTrue(method.Signature.Parameters[2].Name == "context" || method.Signature.Parameters[2].Name == "cancellationToken");
            }
        }

        [Test]
        public void TestMatchConditionsParameterDoesNotHaveIncorrectWireInfo()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the MatchConditions parameter is added
                Assert.AreEqual(2, method.Signature.Parameters.Count);
                var matchConditionsParam = method.Signature.Parameters[0];
                Assert.AreEqual("matchConditions", matchConditionsParam.Name);
                Assert.IsTrue(matchConditionsParam.Type.Equals(MatchConditionsType));

                // Verify that the WireInfo does not contain an incorrect SerializedName
                // The matchConditions parameter is synthetic and should not have a SerializedName
                // from the original conditional headers like "If-Match" or "If-None-Match"
                // It should have empty string as SerializedName since it's not directly serialized
                Assert.AreNotEqual("If-Match", matchConditionsParam.WireInfo.SerializedName,
                    "MatchConditions parameter should not have 'If-Match' as SerializedName");
                Assert.AreNotEqual("If-None-Match", matchConditionsParam.WireInfo.SerializedName,
                    "MatchConditions parameter should not have 'If-None-Match' as SerializedName");
                Assert.AreEqual(string.Empty, matchConditionsParam.WireInfo.SerializedName,
                    "MatchConditions parameter should have empty SerializedName since it's not directly serialized");
            }
        }

        [Test]
        public void TestRequestConditionsParameterDoesNotHaveIncorrectWireInfo()
        {
            var visitor = new TestMatchConditionsHeaderVisitor();
            var parameters = new List<InputParameter>
            {
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header)
            };
            var methodParameters = new List<InputMethodParameter>
            {
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestMethodParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header)
            };
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var serviceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: methodParameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            var inputClient = InputFactory.Client("TestClient", methods: [serviceMethod]);
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(inputClient);
            Assert.IsNotNull(clientProvider);

            var methodCollection = new ScmMethodProviderCollection(serviceMethod, clientProvider!);

            foreach (var method in methodCollection)
            {
                visitor.VisitScmMethod(method);
                // Verify that the RequestConditions parameter is added
                Assert.AreEqual(2, method.Signature.Parameters.Count);
                var requestConditionsParam = method.Signature.Parameters[0];
                Assert.AreEqual("requestConditions", requestConditionsParam.Name);
                Assert.IsTrue(requestConditionsParam.Type.Equals(RequestConditionsType));

                // Verify that the WireInfo does not contain an incorrect SerializedName
                // The requestConditions parameter is synthetic and should not have a SerializedName
                // from the original conditional headers like "If-Modified-Since" or "If-Unmodified-Since"
                // It should have empty string as SerializedName since it's not directly serialized
                Assert.AreNotEqual("If-Modified-Since", requestConditionsParam.WireInfo.SerializedName,
                    "RequestConditions parameter should not have 'If-Modified-Since' as SerializedName");
                Assert.AreNotEqual("If-Unmodified-Since", requestConditionsParam.WireInfo.SerializedName,
                    "RequestConditions parameter should not have 'If-Unmodified-Since' as SerializedName");
                Assert.AreEqual(string.Empty, requestConditionsParam.WireInfo.SerializedName,
                    "RequestConditions parameter should have empty SerializedName since it's not directly serialized");
            }
        }

        // This test validates that the CollectionResultDefinition is generated correctly when the payload contains match conditions headers.
        [Test]
        public void TestCollectionResultDefinitionNextLinkInBody()
        {
            var inputModel = InputFactory.Model("cat", properties:
            [
                InputFactory.Property("color", InputPrimitiveType.String, isRequired: true),
            ]);
            var pagingMetadata = InputFactory.NextLinkPagingMetadata("cats", "nextCat", InputResponseLocation.Body);
            var response = InputFactory.OperationResponse(
                [200],
                InputFactory.Model(
                    "page",
                    properties: [
                        InputFactory.Property("cats", InputFactory.Array(inputModel)),
                        InputFactory.Property("nextCat", InputPrimitiveType.Url)
                    ]));
            var operation = InputFactory.Operation("getCats", parameters: [.. CreateAllMatchConditionHttpParameters()], responses: [response]);
            var inputServiceMethod = InputFactory.PagingServiceMethod("getCats", operation, pagingMetadata: pagingMetadata);
            var client = InputFactory.Client("catClient", methods: [inputServiceMethod]);

            MockHelpers.LoadMockGenerator(inputModels: () => [inputModel], clients: () => [client]);

            var clientProvider = AzureClientGenerator.Instance.TypeFactory.CreateClient(client);
            Assert.IsNotNull(clientProvider);

            // visit
            var visitor = new TestMatchConditionsHeaderVisitor();

            var restClient = clientProvider!.RestClient;
            var methods = restClient.Methods;
            Assert.IsTrue(methods.Count > 0, "RestClient should have methods defined.");
            foreach (var method in methods)
            {
                visitor.VisitCreateRequest(inputServiceMethod, restClient, method as ScmMethodProvider);
            }

            var collectionResultDefinition = AzureClientGenerator.Instance.OutputLibrary.TypeProviders.SelectMany(t => t.NestedTypes).FirstOrDefault(
                t => t is CollectionResultDefinition && t.Name == "GetCatsCollectionResult");
            Assert.IsNotNull(collectionResultDefinition);
            visitor.TestVisitType(collectionResultDefinition!);

            // validate the fields are updated with the request condition type
            var matchConditionsField = collectionResultDefinition!.Fields.FirstOrDefault(f => f.Name == "_requestConditions");
            Assert.IsNotNull(matchConditionsField, "MatchConditions field should be present in the collection result definition.");
            var ifMatchField = collectionResultDefinition.Fields.FirstOrDefault(f => f.Name == "_ifMatch");
            Assert.IsNull(ifMatchField, "If-Match field should not be present in the collection result definition.");
        }

        private static List<InputMethodParameter> CreateAllMatchConditionMethodParameters()
        {
            List<InputMethodParameter> parameters =
            [
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestMethodParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header)
            ];
            return parameters;
        }

        private static List<InputParameter> CreateAllMatchConditionHttpParameters()
        {
            List<InputParameter> parameters =
            [
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestParameter("ifNoneMatch", "If-None-Match", InputRequestLocation.Header),
                CreateTestParameter("ifModifiedSince", "If-Modified-Since", InputRequestLocation.Header),
                CreateTestParameter("ifUnmodifiedSince", "If-Unmodified-Since", InputRequestLocation.Header)
            ];
            return parameters;
        }

        private static List<InputParameter> CreateMixedHttpParameters()
        {
            List<InputParameter> parameters =
            [
                CreateTestParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestParameter("some-other-parameter", "some-other-parameter", InputRequestLocation.Header)
            ];
            return parameters;
        }

        private static List<InputMethodParameter> CreateMixedMethodParameters()
        {
            List<InputMethodParameter> parameters =
            [
                CreateTestMethodParameter("ifMatch", "If-Match", InputRequestLocation.Header),
                CreateTestMethodParameter("some-other-parameter", "some-other-parameter", InputRequestLocation.Header)
            ];
            return parameters;
        }

        private static InputParameter CreateTestParameter(
            string name,
            string nameInRequest,
            InputRequestLocation location,
            bool isRequired = false,
            InputType? type = null)
        {
            type ??= InputPrimitiveType.String;
            if (location == InputRequestLocation.Header)
            {
                return InputFactory.HeaderParameter(
                    name,
                    type: type,
                    serializedName: nameInRequest,
                    isRequired: isRequired);
            }
            if (location == InputRequestLocation.Query)
            {
                return InputFactory.QueryParameter(
                    name,
                    type: type,
                    serializedName: nameInRequest,
                    isRequired: isRequired);
            }

            return InputFactory.BodyParameter(
                name,
                type: type,
                serializedName: nameInRequest,
                isRequired: isRequired);
        }

        private static InputMethodParameter CreateTestMethodParameter(
            string name,
            string nameInRequest,
            InputRequestLocation location,
            bool isRequired = false,
            InputType? type = null)
        {
            type ??= InputPrimitiveType.String;
            return InputFactory.MethodParameter(
                name,
                type: type,
                serializedName: nameInRequest,
                location: location,
                isRequired: isRequired);
        }

        private class TestMatchConditionsHeaderVisitor : MatchConditionsHeadersVisitor
        {
            public ScmMethodProvider? VisitScmMethod(ScmMethodProvider method)
            {
                return base.VisitMethod(method);
            }

            public ScmMethodProvider? VisitCreateRequest(
                InputServiceMethod serviceMethod,
                RestClientProvider enclosingType,
                MethodProvider? methodProvider)
            {
                return base.VisitCreateRequestMethod(serviceMethod, enclosingType, methodProvider as ScmMethodProvider);
            }

            public TypeProvider? TestVisitType(TypeProvider type)
            {
                return base.VisitType(type);
            }
        }
    }
}