// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Microsoft.TypeSpec.Generator.Snippets;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for <see cref="ModelReaderWriterOptions"/>. The base generator's equivalents are internal.
    /// </summary>
    internal static class ModelReaderWriterOptionsSnippets
    {
        public static ScopedApi<ModelReaderWriterOptions> Json
            => Static<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Json)).As<ModelReaderWriterOptions>();

        public static ScopedApi<ModelReaderWriterOptions> Xml
            => Static<ModelReaderWriterOptions>().Property(nameof(ModelReaderWriterOptions.Xml)).As<ModelReaderWriterOptions>();

        public static ScopedApi<string> Format(this ScopedApi<ModelReaderWriterOptions> options)
            => options.Property(nameof(ModelReaderWriterOptions.Format)).As<string>();
    }
}
