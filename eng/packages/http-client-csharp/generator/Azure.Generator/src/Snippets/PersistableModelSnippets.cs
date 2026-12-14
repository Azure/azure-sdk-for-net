// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Snippets;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for <see cref="IPersistableModel{T}"/>.
    /// </summary>
    internal static class PersistableModelSnippets
    {
        public static ScopedApi<string> GetFormatFromOptions(this ValueExpression persistableModel, ValueExpression options)
            => persistableModel.Invoke(nameof(IPersistableModel<object>.GetFormatFromOptions), [options]).As<string>();
    }
}
