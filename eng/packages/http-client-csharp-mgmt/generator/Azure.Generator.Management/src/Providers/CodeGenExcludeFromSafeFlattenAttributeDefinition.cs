// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.Collections.Generic;
using System.IO;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Providers;

internal sealed class CodeGenExcludeFromSafeFlattenAttributeDefinition : CustomCodeAttributeDefinition
{
    public const string AttributeName = "CodeGenExcludeFromSafeFlattenAttribute";
    public const string AttributeShortName = "CodeGenExcludeFromSafeFlatten";
    public const string AttributeNamespace = "Microsoft.TypeSpec.Generator.Customizations";

    protected override string BuildRelativeFilePath() => Path.Combine("src", "Generated", "Internal", $"{Name}.cs");

    protected override string BuildName() => AttributeName;

    protected override string BuildNamespace() => AttributeNamespace;

    protected override TypeSignatureModifiers BuildDeclarationModifiers() => TypeSignatureModifiers.Internal | TypeSignatureModifiers.Class;

    protected override CSharpType[] BuildImplements() => [typeof(Attribute)];

    protected override IReadOnlyList<AttributeStatement> BuildAttributes()
    {
        return [new AttributeStatement(typeof(AttributeUsageAttribute),
            [
                FrameworkEnumValue(AttributeTargets.Property),
            ],
            [
                new KeyValuePair<string, ValueExpression>("AllowMultiple", Literal(false)),
                new KeyValuePair<string, ValueExpression>("Inherited", Literal(false)),
            ])];
    }
}
