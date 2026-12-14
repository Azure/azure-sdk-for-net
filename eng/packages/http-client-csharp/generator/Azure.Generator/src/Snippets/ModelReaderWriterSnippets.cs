// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using Microsoft.TypeSpec.Generator.ClientModel.Snippets;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Snippets;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for <see cref="ModelReaderWriter"/> calls that use the library's <see cref="ModelReaderWriterContext"/>.
    /// The base generator's equivalents are internal.
    /// </summary>
    internal static class ModelReaderWriterSnippets
    {
        public static ValueExpression Read(CSharpType type, ValueExpression data, ValueExpression options)
            => Static(typeof(ModelReaderWriter)).Invoke(
                nameof(ModelReaderWriter.Read),
                [data, options, ModelReaderWriterContextSnippets.Default],
                [type],
                false);

        public static ScopedApi<BinaryData> Write(ValueExpression value, ValueExpression options)
            => Static(typeof(ModelReaderWriter)).Invoke(
                nameof(ModelReaderWriter.Write),
                [value, options, ModelReaderWriterContextSnippets.Default]).As<BinaryData>();
    }
}
