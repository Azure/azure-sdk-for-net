// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using Client.Plugin.Tests.TestHelpers;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using NUnit.Framework;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Client.Plugin.Tests
{
    public class UnbrandedLroVisitorTests
    {
        [Test]
        public void ConvenienceMethodReturnsOperationResult()
        {
            var inputClient = CreateLroClient();
            var generator = MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var outputLibrary = generator.Object.OutputLibrary;

            var client = outputLibrary.TypeProviders.OfType<ClientProvider>().Single();
            // The client options support model proxies, so the generator converts the result with FromClientResult.
            Assert.That(GetConvenienceMethod(client).BodyStatements!.ToDisplayString(), Does.Contain(".FromClientResult(result, "));

            new TestUnbrandedLroVisitor().InvokeVisitLibrary(outputLibrary);

            var convenienceMethod = GetConvenienceMethod(client);
            Assert.That(convenienceMethod.Signature.ReturnType, Is.EqualTo(new CSharpType(typeof(OperationResult))));
            Assert.That(convenienceMethod.Signature.Parameters[0].Name, Is.EqualTo("waitUntilCompleted"));
            Assert.That(
                convenienceMethod.BodyStatements!.ToDisplayString(),
                Is.EqualTo(
                    "using global::System.ClientModel.BinaryContent content = global::System.ClientModel.BinaryContent.Create(global::System.BinaryData.FromString(p1));\n" +
                    "global::System.ClientModel.Primitives.OperationResult result = this.Foo(waitUntilCompleted, content, cancellationToken.ToRequestOptions());\n" +
                    "return result;\n"));
        }

        // The convenience method converts the protocol result to its value with `(T)result` or, when the client options
        // support model proxies, with `T.FromClientResult(result, options)`. Either way, the LRO returns the protocol result.
        [TestCase(false)]
        [TestCase(true)]
        public void ConvenienceMethodReturnsProtocolResult(bool withModelProxies)
        {
            var (visitor, convenienceMethod) = CreateConvenienceMethod();
            var result = new VariableExpression(typeof(ClientResult), "result");
            var modelType = convenienceMethod.ServiceMethod!.Response.Type is InputModelType responseModel
                ? ScmCodeModelGenerator.Instance.TypeFactory.CreateCSharpType(responseModel)!
                : throw new AssertionException("The LRO convenience method should return a model.");
            ValueExpression value = withModelProxies
                ? Static(modelType).Invoke(
                    "FromClientResult",
                    [result, new VariableExpression(typeof(ModelReaderWriterOptions), "_modelReaderWriterOptions")])
                : result.CastTo(modelType);
            var statement = (ExpressionStatement)Return(
                Static(typeof(ClientResult)).Invoke("FromValue", [value, result.Invoke("GetRawResponse")]));

            var updated = visitor.InvokeVisitExpressionStatement(statement, convenienceMethod);

            Assert.That(updated!.ToDisplayString(), Is.EqualTo("return result;\n"));
        }

        [Test]
        public void LeavesUnrecognizedFromValueConversionUnchanged()
        {
            var (visitor, convenienceMethod) = CreateConvenienceMethod();
            var statement = (ExpressionStatement)Return(
                Static(typeof(ClientResult)).Invoke("FromValue", [Literal("value"), Literal("response")]));

            var updated = visitor.InvokeVisitExpressionStatement(statement, convenienceMethod);

            Assert.That(updated, Is.SameAs(statement));
        }

        private static (TestUnbrandedLroVisitor Visitor, ScmMethodProvider ConvenienceMethod) CreateConvenienceMethod()
        {
            var inputClient = CreateLroClient();
            MockHelpers.LoadMockGenerator(clients: () => [inputClient]);
            var client = ((ScmTypeFactory)ScmCodeModelGenerator.Instance.TypeFactory).CreateClient(inputClient);
            Assert.That(client, Is.Not.Null);
            return (new TestUnbrandedLroVisitor(), GetConvenienceMethod(client!));
        }

        private static InputClient CreateLroClient()
        {
            List<InputMethodParameter> parameters = [InputFactory.MethodParameter("p1", InputPrimitiveType.String)];
            var responseModel = InputFactory.Model("foo");
            var operation = InputFactory.Operation(
                "foo",
                parameters: parameters,
                responses: [InputFactory.OperationResponse(bodytype: responseModel)]);
            var lroServiceMethod = InputFactory.LongRunningServiceMethod(
                "foo",
                operation,
                parameters: parameters,
                response: InputFactory.ServiceMethodResponse(responseModel, ["result"]));
            return InputFactory.Client("TestClient", methods: [lroServiceMethod]);
        }

        private static ScmMethodProvider GetConvenienceMethod(ClientProvider client) =>
            client.Methods
                .OfType<ScmMethodProvider>()
                .Single(m => m.Signature.Name == "Foo" && m.Kind != ScmMethodKind.Protocol);

        private class TestUnbrandedLroVisitor : UnbrandedLroVisitor
        {
            public void InvokeVisitLibrary(OutputLibrary library) => VisitLibrary(library);

            public MethodBodyStatement? InvokeVisitExpressionStatement(ExpressionStatement statement, MethodProvider method)
                => VisitExpressionStatement(statement, method);
        }
    }
}
