// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Generator.Management.Utilities;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Providers;

internal sealed class ManagementClientProvider : ClientProvider
{
    private readonly bool _isRootClient;
    private readonly bool _needsApiVersionField;
    private readonly FieldProvider? _apiVersionField;
    private readonly FieldProvider? _apiVersionResolverField;
    private readonly FieldProvider? _endpointField;
    private readonly FieldProvider _userAgentField;
    private readonly PropertyProvider? _pipelineProperty;
    private readonly PropertyProvider? _clientDiagnosticsProperty;
    private HashSet<string>? _reservedCollectionResultNames;

    public ManagementClientProvider(InputClient inputClient)
        : base(inputClient)
    {
        _isRootClient = inputClient.Parent is null;
        _needsApiVersionField = inputClient.NeedsApiVersionField;
        if (inputClient.NeedsApiVersionResolver)
        {
            _apiVersionResolverField = new FieldProvider(FieldModifiers.Private | FieldModifiers.ReadOnly, typeof(Func<ResourceType, string>), "_getApiVersion", this);
        }
        _userAgentField = new FieldProvider(FieldModifiers.Private | FieldModifiers.ReadOnly, typeof(TelemetryDetails), "_userAgent", this);

        if (_isRootClient)
        {
            if (_needsApiVersionField)
            {
                _apiVersionField = new FieldProvider(FieldModifiers.Private | FieldModifiers.ReadOnly, typeof(string), "_apiVersion", this);
            }
            _endpointField = new FieldProvider(FieldModifiers.Private | FieldModifiers.ReadOnly, typeof(Uri), "_endpoint", this);
            _pipelineProperty = new PropertyProvider(
                description: $"The HTTP pipeline for sending and receiving REST requests and responses.",
                modifiers: MethodSignatureModifiers.Public,
                type: typeof(HttpPipeline),
                name: "Pipeline",
                body: new AutoPropertyBody(false),
                enclosingType: this);
            _clientDiagnosticsProperty = new PropertyProvider(
                description: $"The ClientDiagnostics is used to provide tracing support for the client library.",
                modifiers: MethodSignatureModifiers.Internal,
                type: typeof(ClientDiagnostics),
                name: "ClientDiagnostics",
                body: new AutoPropertyBody(false),
                enclosingType: this);
        }
    }

    internal FieldProvider ApiVersionResolverField => _apiVersionResolverField!;

    internal FieldProvider ConstructorApiVersionField => _isRootClient
        ? _apiVersionField!
        : Fields.Single(candidate => candidate.WireInfo?.IsApiVersion == true);

    // Allocates a nested collection-result type name unique within this client so it does not collide
    // with the client name, members, existing nested types, or [CodeGenType] alias targets.
    internal string AllocateNestedCollectionResultName(string baseName)
    {
        var reservedNames = _reservedCollectionResultNames ??= BuildReservedCollectionResultNames();
        var candidate = baseName;
        var suffix = 2;
        while (!reservedNames.Add(candidate))
        {
            candidate = $"{baseName}{suffix++}";
        }

        return candidate;
    }

    private HashSet<string> BuildReservedCollectionResultNames()
    {
        var reservedNames = RestClient.Methods
            .Select(m => m.Signature.Name)
            .Concat(Fields.Select(f => f.Name))
            .Concat(Properties.Select(p => p.Name))
            .Concat(NestedTypes.Select(t => t.Name))
            .Concat(CollectionResultProviders.NestedTypes.Select(t => t.Name))
            .ToHashSet(StringComparer.Ordinal);
        reservedNames.Add(Name);

        if (CustomCodeView is { } customCodeView)
        {
            var customType = ManagementClientGenerator.Instance.SourceInputModel.Customization?
                .GetTypeByMetadataName(customCodeView.Type.FullyQualifiedName.TrimStart('.'));
            if (customType is not null)
            {
                var boundCustomNestedTypeNames = NestedTypes
                    .Concat(CollectionResultProviders.NestedTypes)
                    .Select(t => t.CustomCodeView?.Name)
                    .OfType<string>()
                    .ToHashSet(StringComparer.Ordinal);

                foreach (var member in customType.GetMembers())
                {
                    if (member is not INamedTypeSymbol nestedType)
                    {
                        reservedNames.Add(member.Name);
                        continue;
                    }

                    var originalName = GetCodeGenTypeOriginalName(nestedType);
                    if (!IsPartialType(nestedType))
                    {
                        reservedNames.Add(nestedType.Name);
                    }
                    else if (originalName is not null && originalName != nestedType.Name)
                    {
                        reservedNames.Add(nestedType.Name);
                        if (boundCustomNestedTypeNames.Contains(nestedType.Name))
                        {
                            reservedNames.Add(originalName);
                        }
                    }
                }
            }
        }

        return reservedNames;
    }

    private static bool IsPartialType(INamedTypeSymbol type)
    {
        return type.DeclaringSyntaxReferences.Length > 0 &&
            type.DeclaringSyntaxReferences.All(reference =>
                reference.GetSyntax() is TypeDeclarationSyntax declaration &&
                declaration.Modifiers.Any(SyntaxKind.PartialKeyword));
    }

    private static string? GetCodeGenTypeOriginalName(INamedTypeSymbol type)
    {
        foreach (var attribute in type.GetAttributes())
        {
            for (var attributeType = attribute.AttributeClass; attributeType is not null; attributeType = attributeType.BaseType)
            {
                if (attributeType.Name == "CodeGenTypeAttribute" && attribute.ConstructorArguments.Length > 0)
                {
                    return attribute.ConstructorArguments[0].Value as string;
                }
            }
        }

        return null;
    }

    protected override FieldProvider[] BuildFields()
    {
        List<FieldProvider> fields = _isRootClient
            ? [.. _apiVersionField is null ? Array.Empty<FieldProvider>() : [_apiVersionField], _endpointField!, _userAgentField]
            : [.. base.BuildFields().Where(field => _needsApiVersionField || field.WireInfo?.IsApiVersion != true), _userAgentField];
        if (_apiVersionResolverField is not null)
        {
            fields.Add(_apiVersionResolverField);
        }
        return [.. fields];
    }

    protected override PropertyProvider[] BuildProperties()
        => _isRootClient
            ? [_pipelineProperty!]
            : base.BuildProperties();

    protected override ConstructorProvider[] BuildConstructors()
        => _isRootClient ? BuildRootConstructors() : BuildNonRootConstructors();

    protected override FormattableString BuildDescription() => $"";

    protected override string BuildRelativeFilePath()
        => Path.Combine("src", "Generated", "RestOperations", $"{Name}RestOperations.cs");

    private ConstructorProvider[] BuildRootConstructors()
    {
        var clientDiagnosticsParam = new ParameterProvider("clientDiagnostics", $"The ClientDiagnostics is used to provide tracing support for the client library.", typeof(ClientDiagnostics));
        var pipelineParam = new ParameterProvider("pipeline", $"The HTTP pipeline for sending and receiving REST requests and responses.", typeof(HttpPipeline));
        var applicationIdParam = new ParameterProvider("applicationId", $"The application id to use for user agent.", typeof(string));
        var endpointParam = new ParameterProvider("endpoint", $"Service endpoint.", typeof(Uri), null);
        List<ParameterProvider> parameters = [clientDiagnosticsParam, pipelineParam, applicationIdParam, endpointParam];
        List<MethodBodyStatement> body =
        [
            _clientDiagnosticsProperty!.Assign(clientDiagnosticsParam).Terminate(),
            _endpointField!.Assign(endpointParam).Terminate(),
            _pipelineProperty!.Assign(pipelineParam).Terminate(),
            _userAgentField.Assign(New.Instance(typeof(TelemetryDetails), TypeOf(Type).Property(nameof(System.Type.Assembly)), applicationIdParam)).Terminate(),
        ];
        if (_apiVersionField is not null)
        {
            var apiVersionParam = new ParameterProvider("apiVersion", $"The API version to use for this client.", typeof(string));
            parameters.Add(apiVersionParam);
            body.Insert(3, _apiVersionField.Assign(apiVersionParam).Terminate());
        }
        if (_apiVersionResolverField is not null)
        {
            var resolverParameter = new ParameterProvider("getApiVersion", $"Resolves an explicit API-version override for the operation's resource type.", _apiVersionResolverField.Type);
            parameters.Add(resolverParameter);
            body.Add(_apiVersionResolverField.Assign(resolverParameter).Terminate());
        }
        var constructor = new ConstructorProvider(
            new ConstructorSignature(Type, null, MethodSignatureModifiers.Public, parameters), body, this);

        return [constructor, ConstructorProviderHelpers.BuildMockingConstructor(this)];
    }

    private ConstructorProvider[] BuildNonRootConstructors()
    {
        var constructors = base.BuildConstructors();
        var constructor = constructors.Single(constructor =>
            constructor.Signature.Parameters.Any(parameter => parameter.Type.Equals(typeof(HttpPipeline))));
        var applicationIdParam = new ParameterProvider("applicationId", $"The application id to use for user agent.", typeof(string));
        var parameters = constructor.Signature.Parameters
            .Where(parameter => _needsApiVersionField || parameter.Field?.WireInfo?.IsApiVersion != true).ToList();
        var removedFieldNames = constructor.Signature.Parameters.Except(parameters)
            .Select(parameter => parameter.Field!.Name).ToHashSet(StringComparer.Ordinal);
        var pipelineParameterIndex = parameters.FindIndex(parameter => parameter.Type.Equals(typeof(HttpPipeline)));
        parameters.Insert(pipelineParameterIndex + 1, applicationIdParam);
        var apiVersionResolverParam = _apiVersionResolverField is null ? null : new ParameterProvider("getApiVersion", $"Resolves an explicit API-version override for the operation's resource type.", _apiVersionResolverField.Type);
        if (apiVersionResolverParam is not null)
        {
            parameters.Add(apiVersionResolverParam);
        }

        var signature = new ConstructorSignature(
            constructor.Signature.Type,
            constructor.Signature.Description,
            constructor.Signature.Modifiers,
            parameters,
            constructor.Signature.Attributes,
            constructor.Signature.Initializer);
        MethodBodyStatement[] body =
        [
            .. constructor.BodyStatements?.Where(statement => statement is not ExpressionStatement
                { Expression: AssignmentExpression { Variable: MemberExpression member } }
                || !removedFieldNames.Contains(member.MemberName)) ?? Array.Empty<MethodBodyStatement>(),
            .. apiVersionResolverParam is null ? Array.Empty<MethodBodyStatement>() : [_apiVersionResolverField!.Assign(apiVersionResolverParam).Terminate()],
            _userAgentField.Assign(New.Instance(typeof(TelemetryDetails), TypeOf(Type).Property(nameof(System.Type.Assembly)), applicationIdParam)).Terminate(),
        ];

        var xmlDocs = constructor.XmlDocs;
        if (xmlDocs is not null)
        {
            var parameterDocs = xmlDocs.Parameters
                .Where(doc => parameters.Contains(doc.Parameter)).ToList();
            parameterDocs.Insert(pipelineParameterIndex + 1, new XmlDocParamStatement(applicationIdParam));
            if (apiVersionResolverParam is not null)
            {
                parameterDocs.Add(new XmlDocParamStatement(apiVersionResolverParam));
            }
            xmlDocs.Update(parameters: parameterDocs);
        }

        constructor.Update(signature: signature, bodyStatements: body, xmlDocs: xmlDocs);
        return constructors;
    }
}
