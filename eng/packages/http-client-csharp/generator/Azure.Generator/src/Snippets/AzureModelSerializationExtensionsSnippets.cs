// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Xml;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for the <c>ModelSerializationExtensions</c> members that only the Azure generator uses. The base generator's
    /// <see cref="Microsoft.TypeSpec.Generator.ClientModel.Snippets.ModelSerializationExtensionsSnippets"/> covers the rest.
    /// </summary>
    internal static class AzureModelSerializationExtensionsSnippets
    {
        public const string ShouldReadThroughProxyMethodName = "ShouldReadThroughProxy";
        public const string ShouldWriteThroughProxyMethodName = "ShouldWriteThroughProxy";
        public const string WriteObjectValueMethodName = "WriteObjectValue";

        public static ScopedApi<bool> ShouldWriteThroughProxy(this ScopedApi<ModelReaderWriterOptions> options)
            => options.Invoke(ShouldWriteThroughProxyMethodName).As<bool>();

        // writer.WriteObjectValue(value, options, nameHint), without the explicit type argument the base generator's snippet adds.
        public static MethodBodyStatement WriteObjectValue(this ScopedApi<XmlWriter> writer, ValueExpression value, ValueExpression options, ValueExpression nameHint)
            => writer.Invoke(WriteObjectValueMethodName, [value, options, nameHint]).Terminate();
    }
}
