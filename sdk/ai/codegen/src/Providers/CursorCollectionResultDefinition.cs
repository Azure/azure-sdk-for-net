// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Linq;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Extensions.Plugin.Providers;

/// <summary> Builds cursor paging using the generator's request metadata and collection-provider APIs. </summary>
internal sealed class CursorCollectionResultDefinition : CollectionResultDefinition
{
    private readonly bool _directionalCursors;

    internal CursorCollectionResultDefinition(
        ClientProvider client, InputPagingServiceMethod serviceMethod, CSharpType itemModelType, bool isAsync,
        bool directionalCursors)
        : base(client, serviceMethod, itemModelType, isAsync)
    {
        _directionalCursors = directionalCursors;
    }

    protected override MethodProvider[] BuildMethods()
    {
        MethodProvider[] methods = base.BuildMethods();
        methods.Single(method => method.Signature.Name == (IsAsync
            ? nameof(AsyncCollectionResult.GetRawPagesAsync)
            : nameof(CollectionResult.GetRawPages))).Update(bodyStatements: BuildRawPages());
        MethodProvider continuation = methods.Single(method => method.Signature.Name == nameof(CollectionResult.GetContinuationToken));
        continuation.Update(bodyStatements: BuildContinuationToken(continuation.Signature.Parameters.Single()));
        return methods;
    }

    private MethodBodyStatement[] BuildRawPages()
    {
        MethodProvider request = Client.RestClient.GetCreateRequestMethod(Operation);
        int afterIndex = request.Signature.Parameters.ToList().FindIndex(parameter => parameter.Name == "after");
        int beforeIndex = request.Signature.Parameters.ToList().FindIndex(parameter => parameter.Name == "before");
        if (afterIndex < 0 || beforeIndex < 0 || request.Signature.Parameters.Count != RequestFields.Count)
        {
            throw new InvalidOperationException($"Unsupported cursor request metadata for {ScopeName}.");
        }
        ValueExpression[] initialArguments = RequestFields.Select(field => field.AsValueExpression).ToArray();
        var initial = new InvokeMethodExpression(ClientField, request.Signature, initialArguments).As<PipelineMessage>();
        MethodBodyStatement messageDeclaration = Declare("message", initial, out ScopedApi<PipelineMessage> message);
        MethodBodyStatement resultDeclaration = Declare("result", typeof(ClientResult),
            This.Invoke(GetNextResponseMethodName, [message], IsAsync), out var result);
        MethodBodyStatement tokenDeclaration = Declare("continuationToken", typeof(ContinuationToken),
            This.Invoke(nameof(CollectionResult.GetContinuationToken), result), out var token);
        MethodBodyStatement cursorDeclaration = Declare("cursor", typeof(string),
            token.Invoke(nameof(ContinuationToken.ToBytes)).Invoke(nameof(ToString)), out var cursor);
        ValueExpression[] nextArguments = [.. initialArguments];
        if (_directionalCursors)
        {
            ValueExpression backward = initialArguments[beforeIndex].NotEqual(Null);
            nextArguments[afterIndex] = new TernaryConditionalExpression(backward, Null, cursor);
            nextArguments[beforeIndex] = new TernaryConditionalExpression(backward, cursor, Null);
        }
        else
        {
            // Common Foundry pages retain the original before bound while advancing after.
            nextArguments[afterIndex] = cursor;
        }
        return
        [
            messageDeclaration,
            new WhileStatement(True)
            {
                resultDeclaration,
                YieldReturn(result),
                MethodBodyStatement.EmptyLine,
                tokenDeclaration,
                new IfStatement(token.Equal(Null)) { YieldBreak() },
                cursorDeclaration,
                message.Assign(new InvokeMethodExpression(ClientField, request.Signature, nextArguments)).Terminate()
            }
        ];
    }

    private MethodBodyStatement[] BuildContinuationToken(ParameterProvider page)
    {
        MethodProvider request = Client.RestClient.GetCreateRequestMethod(Operation);
        int beforeIndex = request.Signature.Parameters.ToList().FindIndex(parameter => parameter.Name == "before");
        if (beforeIndex < 0)
        {
            throw new InvalidOperationException($"Missing backward cursor request metadata for {ScopeName}.");
        }
        ValueExpression backward = _directionalCursors ? RequestFields[beforeIndex].AsValueExpression.NotEqual(Null) : False;
        return
        [
            Declare("cursor", typeof(string), Static().Invoke("VoiceAgentCursorPagination.GetContinuationCursor",
                [page.AsVariable(), backward]), out var cursor),
            new IfStatement(Static<string>().Invoke(nameof(string.IsNullOrEmpty), cursor)) { Return(Null) },
            Return(Static<ContinuationToken>().Invoke(nameof(ContinuationToken.FromBytes),
                Static<BinaryData>().Invoke(nameof(BinaryData.FromString), cursor)))
        ];
    }
}
