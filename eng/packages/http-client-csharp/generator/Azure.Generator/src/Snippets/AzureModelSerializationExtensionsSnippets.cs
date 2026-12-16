// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Microsoft.TypeSpec.Generator.Snippets;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for the <c>ModelSerializationExtensions</c> members that only the Azure generator adds. The base generator's
    /// <see cref="Microsoft.TypeSpec.Generator.ClientModel.Snippets.ModelSerializationExtensionsSnippets"/> covers the rest.
    /// </summary>
    internal static class AzureModelSerializationExtensionsSnippets
    {
        public const string ShouldWriteThroughProxyMethodName = "ShouldWriteThroughProxy";

        public static ScopedApi<bool> ShouldWriteThroughProxy(this ScopedApi<ModelReaderWriterOptions> options)
            => options.Invoke(ShouldWriteThroughProxyMethodName).As<bool>();
    }
}
