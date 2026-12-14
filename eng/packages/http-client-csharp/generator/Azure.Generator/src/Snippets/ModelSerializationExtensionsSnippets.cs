// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Xml;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.ClientModel.Snippets;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for the members the generator emits on <c>ModelSerializationExtensions</c>. The base generator's
    /// equivalents are internal.
    /// </summary>
    internal static class ModelSerializationExtensionsSnippets
    {
        public const string ShouldReadThroughProxyMethodName = "ShouldReadThroughProxy";
        public const string ShouldWriteThroughProxyMethodName = "ShouldWriteThroughProxy";
        public const string ToXmlOptionsMethodName = "ToXmlOptions";
        public const string WriteObjectValueMethodName = "WriteObjectValue";
        private const string WireOptionsName = "WireOptions";
        private const string JsonDocumentOptionsName = "JsonDocumentOptions";
        private const string XmlReaderSettingsName = "XmlReaderSettings";

        public static ScopedApi<ModelReaderWriterOptions> Wire
            => Static<ModelSerializationExtensionsDefinition>().Property(WireOptionsName).As<ModelReaderWriterOptions>();

        public static ValueExpression JsonDocumentOptions
            => Static<ModelSerializationExtensionsDefinition>().Property(JsonDocumentOptionsName);

        public static ValueExpression XmlReaderSettings
            => Static<ModelSerializationExtensionsDefinition>().Property(XmlReaderSettingsName);

        public static ScopedApi<bool> ShouldReadThroughProxy(this ScopedApi<ModelReaderWriterOptions> options, CSharpType modelType)
            => options.Invoke(ShouldReadThroughProxyMethodName, [ModelReaderWriterContextSnippets.Default], [modelType], false).As<bool>();

        public static ScopedApi<bool> ShouldWriteThroughProxy(this ScopedApi<ModelReaderWriterOptions> options)
            => options.Invoke(ShouldWriteThroughProxyMethodName).As<bool>();

        public static ScopedApi<ModelReaderWriterOptions> ToXmlOptions(this ScopedApi<ModelReaderWriterOptions> options)
            => options.Invoke(ToXmlOptionsMethodName).As<ModelReaderWriterOptions>();

        public static MethodBodyStatement WriteObjectValue(this ScopedApi<XmlWriter> writer, ValueExpression value, ValueExpression options, ValueExpression nameHint)
            => writer.Invoke(WriteObjectValueMethodName, [value, options, nameHint]).Terminate();
    }
}
