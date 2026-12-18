// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Generator.Extensions;
using Azure.Generator.Providers.Abstraction;
using Azure.Generator.Utilities;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.ClientModel.Snippets;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Providers
{
    internal class AzureCollectionResultDefinition : CollectionResultDefinition
    {
        private readonly InputOperation _operation;
        private readonly CSharpType _itemModelType;
        private readonly InputPagingServiceMetadata _paging;
        private readonly string _scopeName;
        private readonly string _getNextResponseMethodName;

        private static readonly ParameterProvider ContinuationTokenParameter =
            new("continuationToken", $"A continuation token indicating where to resume paging.", new CSharpType(typeof(string)));
        private static readonly ParameterProvider NextLinkParameter =
            new("nextLink", $"The next link to use for the next page of results.", new CSharpType(typeof(Uri), isNullable: true));
        private static readonly ParameterProvider PageSizeHintParameter =
            new("pageSizeHint", $"The number of items per page.", new CSharpType(typeof(int?)));
        private static readonly ParameterProvider ScopeParameter =
            new("diagnosticScope", $"The diagnostic scope name.", new CSharpType(typeof(string)));
        private static readonly ParameterProvider CancellationTokenParameter =
            new("cancellationToken", $"The cancellation token to use.", typeof(CancellationToken));
        private static readonly ParameterProvider EnumerationCancellationTokenParameter =
            new("cancellationToken", $"The cancellation token to use.", typeof(CancellationToken),
                attributes: [new AttributeStatement(typeof(EnumeratorCancellationAttribute))]);

        private readonly bool _isProtocol;
        private readonly FieldProvider _scopeField;

        protected override string RequestOptionsFieldName => "_context";

        public AzureCollectionResultDefinition(ClientProvider client, InputPagingServiceMethod serviceMethod, CSharpType? itemModelType, bool isAsync) : base(client, serviceMethod, itemModelType, isAsync)
        {
            _paging = serviceMethod.PagingMetadata;
            _getNextResponseMethodName = isAsync ? "GetNextResponseAsync" : "GetNextResponse";

            _operation = serviceMethod.Operation;
            _isProtocol = itemModelType == null;
            _itemModelType = itemModelType ?? new CSharpType(typeof(BinaryData));
            _scopeName = Client.GetScopeName(_operation);
            _scopeField = new FieldProvider(
                FieldModifiers.Private | FieldModifiers.ReadOnly,
                typeof(string),
                "_diagnosticScope",
                this);
        }

        private IReadOnlyList<ParameterProvider> CreateRequestParameters
            => Client.RestClient.GetCreateRequestMethod(_operation).Signature.Parameters;

        private string CreateRequestMethodName
            => Client.RestClient.GetCreateRequestMethod(_operation).Signature.Name;

        // Protocol pages return each item as the service sent it, rebuilt by writing the item back with the shared JSON or XML
        // options. The client's wire options can't be used: the wire format leaves out members such as read-only properties.
        private ValueExpression ProtocolSerializationOptions
            => _operation.Responses.First(r => !r.IsErrorResponse).SerializationOptions?.Xml != null
                ? ModelReaderWriterOptionsSnippets.XmlFormatProperty
                : ModelReaderWriterOptionsSnippets.JsonFormatProperty;

        // We use "_diagnosticScope" rather than "_scope" to reduce collision risk with API parameters.
        // If a collision does occur, the framework's CodeWriter dedup renames declarations but not
        // AsValueExpression references, causing incorrect codegen. See: https://github.com/microsoft/typespec/issues/10130
        protected override FieldProvider[] BuildFields()
            => [.. base.BuildFields(), _scopeField];

        protected override TypeSignatureModifiers BuildDeclarationModifiers()
            => TypeSignatureModifiers.Internal | TypeSignatureModifiers.Partial | TypeSignatureModifiers.Class;

        protected override CSharpType[] BuildImplements() =>
            IsAsync
                ? [new CSharpType(typeof(AsyncPageable<>), _itemModelType)]
                : [new CSharpType(typeof(Pageable<>), _itemModelType)];

        protected override MethodProvider[] BuildMethods()
        {
            return IsAsync
                ? [BuildAsPagesMethod(), BuildAsPagesAsyncMethod(), BuildGetNextResponseMethod()]
                : [BuildAsPagesMethod(), BuildGetNextResponseMethod()];
        }

        private MethodProvider BuildAsPagesMethod()
        {
            var signature = new MethodSignature(
                "AsPages",
                $"Gets the pages of {Name} as an enumerable collection.",
                MethodSignatureModifiers.Public | MethodSignatureModifiers.Override,
                IsAsync ?
                    new CSharpType(typeof(IAsyncEnumerable<>), new CSharpType(typeof(Page<>), _itemModelType)) :
                    new CSharpType(typeof(IEnumerable<>), new CSharpType(typeof(Page<>), _itemModelType)),
                $"The pages of {Name} as an enumerable collection.",
                [ContinuationTokenParameter, PageSizeHintParameter]);

            return
                new MethodProvider(
                    signature,
                    IsAsync
                        ? Return(This.Invoke("AsPagesAsync", [ContinuationTokenParameter, PageSizeHintParameter,
                            RequestOptionsField.NullConditional().Property(nameof(RequestContext.CancellationToken)).NullCoalesce(Default)]))
                        : BuildAsPagesMethodBody(),
                    this);
        }

        private MethodProvider BuildAsPagesAsyncMethod()
        {
            var signature = new MethodSignature(
                "AsPagesAsync",
                null,
                MethodSignatureModifiers.Private | MethodSignatureModifiers.Async,
                new CSharpType(typeof(IAsyncEnumerable<>), new CSharpType(typeof(Page<>), _itemModelType)),
                null,
                [ContinuationTokenParameter, PageSizeHintParameter, EnumerationCancellationTokenParameter]);
            return new MethodProvider(signature, BuildAsPagesMethodBody(), this);
        }

        private MethodBodyStatement[] BuildAsPagesMethodBody()
        {
            if (_paging.NextLink == null && _paging.ContinuationToken == null)
            {
                return BuildAsPagesSinglePageMethodBody();
            }
            var statements = new List<MethodBodyStatement>();
            CSharpType nextPageType = _paging.NextLink != null
                ? new CSharpType(typeof(Uri))
                : NextTokenField!.Type;

            statements.Add(Declare("nextPage", nextPageType, _paging.NextLink != null ?
                new TernaryConditionalExpression(ContinuationTokenParameter.NotEqual(Null), New.Instance<Uri>(ContinuationTokenParameter, FrameworkEnumValue(UriKind.RelativeOrAbsolute)), Null) :
                ContinuationTokenParameter.NullCoalesce(NextTokenField!), out var nextPageVariable));

            var whileStatement = new WhileStatement(True)
            {
                // Get the response
                Declare("response", new CSharpType(typeof(Response), isNullable: true),
                    This.Invoke(_getNextResponseMethodName, IsAsync
                        ? [PageSizeHintParameter, nextPageVariable, EnumerationCancellationTokenParameter]
                        : [PageSizeHintParameter, nextPageVariable], IsAsync),
                    out var responseVariable),
                // Early exit if response is null
                new IfStatement(responseVariable.Is(Null)) { new YieldBreakStatement() },
                Declare("result", ResponseModelType, ToResponseModel(responseVariable), out var resultVariable),
            };

            // Determine the next page link/token from the current response BEFORE yielding, so that the
            // page's continuation token points to the NEXT page rather than the page just returned.
            // See https://github.com/Azure/azure-sdk-for-net/issues/60274.
            whileStatement.Add(AssignNextPageVariable(responseVariable, resultVariable, nextPageVariable));

            ValueExpression nextPageExpression = _paging.NextLink != null
                ? new TernaryConditionalExpression(
                    nextPageVariable.NullConditional().Property(nameof(Uri.IsAbsoluteUri)).Equal(True),
                    nextPageVariable.Property(nameof(Uri.AbsoluteUri)),
                    nextPageVariable.NullConditional().Property(nameof(Uri.OriginalString)))
                : nextPageVariable;
            if (_isProtocol)
            {
                // Convert items to BinaryData
                whileStatement.Add(ConvertItemsToListOfBinaryData(resultVariable, out var itemsVariable));

                // Create and yield the page
                whileStatement.Add(YieldReturn(Static(new CSharpType(typeof(Page<>), [_itemModelType])).Invoke("FromValues", [itemsVariable, nextPageExpression, responseVariable])));
            }
            else
            {
                // Create and yield the page
                whileStatement.Add(YieldReturn(Static(new CSharpType(typeof(Page<>), [_itemModelType])).Invoke("FromValues", [BuildGetPropertyExpression(Paging.ItemPropertySegments, resultVariable).CastTo(new CSharpType(typeof(IReadOnlyList<>), _itemModelType)), nextPageExpression, responseVariable])));
            }

            // Stop paging once there is no next page. Checked AFTER the yield so the final page is still returned.
            whileStatement.Add(CheckNextPageVariable(nextPageVariable));

            statements.Add(whileStatement);
            return [.. statements];
        }

        // Assigns the next page link/token from the current response into <paramref name="nextPageVariable"/>
        // without breaking out of the paging loop. This mirrors the assignment portion of the base
        // AssignAndCheckNextPageVariable, but the null check is performed separately (after the yield) by
        // CheckNextPageVariable so that the continuation token of the current page reflects the next page.
        private MethodBodyStatement[] AssignNextPageVariable(VariableExpression responseVariable, VariableExpression resultVariable, VariableExpression nextPageVariable)
        {
            switch (NextPageLocation)
            {
                case InputResponseLocation.Body:
                    var resultExpression = BuildGetPropertyExpression(NextPagePropertySegments, resultVariable);
                    if (Paging.ContinuationToken != null || NextPagePropertyType.Equals(typeof(Uri)))
                    {
                        // The next link (Uri) or continuation token can be assigned directly.
                        return [nextPageVariable.Assign(resultExpression).Terminate()];
                    }

                    // The next link is a string property; materialize it into a Uri (or null when empty).
                    return
                    [
                        Declare("nextPageString", resultExpression.As<string>(), out ScopedApi<string> nextPageString),
                        nextPageVariable.Assign(
                            new TernaryConditionalExpression(
                                Static<string>().Invoke(nameof(string.IsNullOrEmpty), nextPageString),
                                Null,
                                New.Instance<Uri>(nextPageString, FrameworkEnumValue(UriKind.RelativeOrAbsolute)))).Terminate()
                    ];
                case InputResponseLocation.Header:
                    return
                    [
                        new IfElseStatement(
                            new IfStatement(responseVariable.ToApi<ClientResponseApi>().GetRawResponse()
                                .TryGetHeader(NextPagePropertySegments[0], out var nextLinkHeader)
                                .And(Not(Static<string>().Invoke(nameof(string.IsNullOrEmpty), nextLinkHeader!))))
                            {
                                nextPageVariable.Type.Equals(typeof(Uri))
                                    ? nextPageVariable.Assign(New.Instance<Uri>(nextLinkHeader!, FrameworkEnumValue(UriKind.RelativeOrAbsolute))).Terminate()
                                    : nextPageVariable.Assign(nextLinkHeader!).Terminate(),
                            },
                            nextPageVariable.Assign(Null).Terminate())
                    ];
                default:
                    // Invalid location is logged by the emitter.
                    return [];
            }
        }

        // Breaks out of the paging loop when there is no next page. Performed after the page has been yielded.
        private MethodBodyStatement CheckNextPageVariable(VariableExpression nextPageVariable)
        {
            ValueExpression condition = nextPageVariable.Type.Equals(typeof(Uri))
                ? nextPageVariable.Equal(Null)
                : Static<string>().Invoke(nameof(string.IsNullOrEmpty), nextPageVariable);
            return new IfStatement(condition) { new YieldBreakStatement() };
        }

        // Pages, including their next link or continuation token, are read with the client's options so the model proxies
        // configured on the client options apply. The explicit cast operator can't take those options. Protocol pages keep
        // the cast: their items are written back to BinaryData without proxies (see ProtocolSerializationOptions), so reading
        // the page through the proxies would hand those writes items the proxies changed instead of what the service sent.
        private ValueExpression ToResponseModel(ValueExpression response)
            => !_isProtocol && ModelReaderWriterOptionsField != null && ModelProxyHelpers.HasFromResponseWithOptions(ResponseModel)
                ? ModelProxyHelpers.FromResponse(ResponseModelType, response, ModelReaderWriterOptionsField)
                : response.CastTo(ResponseModelType);

        private MethodBodyStatement[] ConvertItemsToListOfBinaryData(VariableExpression responseVariable, out VariableExpression itemsVariable)
        {
            return
            [
                Declare("items", new CSharpType(typeof(List<>), typeof(BinaryData)),
                    New.Instance(new CSharpType(typeof(List<>), typeof(BinaryData))), out itemsVariable),
                new ForEachStatement("item", BuildGetPropertyExpression(Paging.ItemPropertySegments, responseVariable).As<IEnumerable<object>>(), out var itemVariable)
                {
                    itemsVariable.Invoke("Add", ModelReaderWriterSnippets.Write(itemVariable, ProtocolSerializationOptions)).Terminate()
                }
            ];
        }

        private MethodBodyStatement[] BuildAsPagesSinglePageMethodBody()
        {
            var statements = new List<MethodBodyStatement>
            {
                Declare("response", new CSharpType(typeof(Response), isNullable: true),
                    This.Invoke(_getNextResponseMethodName, IsAsync
                        ? [PageSizeHintParameter, Null, EnumerationCancellationTokenParameter]
                        : [PageSizeHintParameter, Null], IsAsync),
                    out var responseVariable),
                Declare("result", ResponseModelType, ToResponseModel(responseVariable), out var resultVariable),
            };

            if (_isProtocol)
            {
                statements.Add(ConvertItemsToListOfBinaryData(resultVariable, out var itemsVariable));
                statements.Add(
                    YieldReturn(Static(new CSharpType(typeof(Page<>), [_itemModelType])).Invoke("FromValues", [itemsVariable, Null, responseVariable])));
            }
            else
            {
                statements.Add(YieldReturn(Static(new CSharpType(typeof(Page<>), [_itemModelType])).Invoke("FromValues", [BuildGetPropertyExpression(Paging.ItemPropertySegments, resultVariable).CastTo(new CSharpType(typeof(IReadOnlyList<>), _itemModelType)), Null, responseVariable])));
            }

            return [.. statements];
        }

        private MethodProvider BuildGetNextResponseMethod()
        {
            var nextPageParameter = _paging.NextLink != null
                ? NextLinkParameter
                : ContinuationTokenParameter;
            var signature = new MethodSignature(
                _getNextResponseMethodName,
                $"Get next page",
                IsAsync ? MethodSignatureModifiers.Private | MethodSignatureModifiers.Async : MethodSignatureModifiers.Private,
                IsAsync ? new CSharpType(typeof(ValueTask<>), new CSharpType(typeof(Response), isNullable: true)) : new CSharpType(typeof(Response), isNullable: true),
                null,
                IsAsync
                    ? [PageSizeHintParameter, nextPageParameter, CancellationTokenParameter]
                    : [PageSizeHintParameter, nextPageParameter]);

            var bodyStatements = new List<MethodBodyStatement>();

            // If there's a page size field, declare a local variable that uses pageSizeHint if available, otherwise the stored field
            VariableExpression? pageSizeVariable = null;
            if (PageSizeField != null)
            {
                bodyStatements.Add(Declare("pageSize", PageSizeField.Type,
                    new TernaryConditionalExpression(
                        PageSizeHintParameter.Property("HasValue"),
                        PageSizeHintParameter.Property("Value"),
                        PageSizeField),
                    out pageSizeVariable));
            }

            bodyStatements.Add(Declare("message", AzureClientGenerator.Instance.TypeFactory.HttpMessageApi.HttpMessageType, BuildCreateHttpMessageExpression(), out var messageVariable));
            bodyStatements.Add(UsingDeclare("scope", typeof(DiagnosticScope), ClientField.Property("ClientDiagnostics").Invoke(nameof(ClientDiagnostics.CreateScope), [_scopeField]), out var scopeVariable));
            bodyStatements.Add(scopeVariable.Invoke(nameof(DiagnosticScope.Start)).Terminate());
            bodyStatements.Add(new TryCatchFinallyStatement
                (BuildTryExpression(), Catch(Declare<Exception>("e", out var exceptionVariable), [scopeVariable.Invoke(nameof(DiagnosticScope.Failed), exceptionVariable).Terminate(), Throw()])));

            ValueExpression BuildCreateHttpMessageExpression()
            {
                if (_paging.NextLink is not null)
                {
                    return InvokeCreateRequestForNextLink(nextPageParameter, pageSizeVariable);
                }

                return ClientField.Invoke(CreateRequestMethodName, ApplyRequestArgumentTransformations(pageSizeVariable)).As<HttpMessage>();
            }

            TryExpression BuildTryExpression()
                => new TryExpression(IsAsync
                    ? new HttpPipelineProvider(ClientField.Property("Pipeline")).SendMessageAsync(
                        messageVariable.ToApi<HttpMessageApi>(), RequestOptionsField.AsValueExpression.ToApi<HttpRequestOptionsApi>(), CancellationTokenParameter)
                    : Return(ClientField.Property("Pipeline").Invoke("ProcessMessage", [messageVariable, RequestOptionsField])));

            return new MethodProvider(signature, bodyStatements.ToArray(), this);
        }

        private ScopedApi<HttpMessage> InvokeCreateRequestForNextLink(ValueExpression nextPageUri, VariableExpression? pageSizeVariable)
        {
            var createNextLinkRequestMethodSignature =
                Client.RestClient.GetCreateNextLinkRequestMethod(_operation).Signature;

            // The next link request method may not contain all the same parameters as the original create request method.
            var createNextLinkParameters = new HashSet<string>(createNextLinkRequestMethodSignature.Parameters.Select(p => p.Name.ToVariableName()));

            return new TernaryConditionalExpression(
                nextPageUri.NotEqual(Null),
                ClientField.Invoke(
                    createNextLinkRequestMethodSignature.Name,
                    [
                        nextPageUri,
                        .. ApplyRequestArgumentTransformations(
                            pageSizeVariable,
                            RequestFields.Where(f => createNextLinkParameters.Contains(f.AsParameter.Name.ToVariableName())))
                    ]),
                ClientField.Invoke(
                    CreateRequestMethodName,
                    [.. ApplyRequestArgumentTransformations(pageSizeVariable)])).As<HttpMessage>();
        }

        private IReadOnlyList<ValueExpression> ApplyRequestArgumentTransformations(
            VariableExpression? pageSizeVariable,
            IEnumerable<FieldProvider>? requestFields = null)
        {
            FieldProvider? pageSizeField = null;
            requestFields ??= RequestFields;

            if (PageSizeField != null)
            {
                pageSizeField = PageSizeField;
            }

            if (_paging.ContinuationToken != null)
            {
                return [.. requestFields.Select(
                    f => f.Name == NextTokenField?.Name ? ContinuationTokenParameter
                        : f.Name == pageSizeField?.Name && pageSizeVariable != null ? pageSizeVariable : f.AsValueExpression) ];
            }

            return [.. requestFields.Select(f => f.Name == pageSizeField?.Name && pageSizeVariable != null ? pageSizeVariable : f.AsValueExpression)];
        }

        protected override ConstructorProvider[] BuildConstructors()
        {
            var ctors = base.BuildConstructors();
            foreach (var ctor in ctors)
            {
                // The base constructor takes the model reader/writer options last and optional, so the scope goes before them:
                // a required parameter can't follow an optional one, and handwritten callers pass the scope last.
                var parameters = ctor.Signature.Parameters;
                int scopeIndex = ModelReaderWriterOptionsField != null && parameters.Count > 0 ? parameters.Count - 1 : parameters.Count;
                ctor.Signature.Update(
                    parameters: [.. parameters.Take(scopeIndex), ScopeParameter, .. parameters.Skip(scopeIndex)],
                    initializer: new ConstructorInitializer(
                        true,
                        // Pass the request context cancellation token to the base Pageable constructor
                        [CreateRequestParameters[^1].NullConditional().Property("CancellationToken").NullCoalesce(Default)]));

                // Add _scope = scope assignment to the constructor body
                List<MethodBodyStatement> updatedBody = ctor.BodyStatements != null
                    ? [ctor.BodyStatements, _scopeField.Assign(ScopeParameter).Terminate()]
                    : [_scopeField.Assign(ScopeParameter).Terminate()];

                // Add XML doc for the scope parameter, in the same position as the parameter
                if (ctor.XmlDocs != null)
                {
                    var docParameters = ctor.XmlDocs.Parameters;
                    int docIndex = scopeIndex < parameters.Count
                        ? docParameters.ToList().FindIndex(p => p.Parameter.Name == parameters[scopeIndex].Name)
                        : -1;
                    if (docIndex < 0)
                    {
                        docIndex = docParameters.Count;
                    }
                    List<XmlDocParamStatement> updatedParams = [.. docParameters.Take(docIndex), new XmlDocParamStatement(ScopeParameter), .. docParameters.Skip(docIndex)];
                    ctor.XmlDocs.Update(parameters: updatedParams);
                }

                ctor.Update(bodyStatements: updatedBody);
            }

            return ctors;
        }
    }
}