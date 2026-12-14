// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Xml;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for <see cref="XmlReader"/>. The base generator's equivalents are internal.
    /// </summary>
    internal static class XmlReaderSnippets
    {
        public static ScopedApi<XmlReader> Create(ValueExpression input, ValueExpression settings)
            => Static<XmlReader>().Invoke(nameof(XmlReader.Create), [input, settings]).As<XmlReader>();

        public static MethodBodyStatement MoveToContent(this ScopedApi<XmlReader> reader)
            => reader.Invoke(nameof(XmlReader.MoveToContent)).Terminate();

        public static ScopedApi<bool> MoveToNextAttribute(this ScopedApi<XmlReader> reader)
            => reader.Invoke(nameof(XmlReader.MoveToNextAttribute)).As<bool>();

        public static MethodBodyStatement MoveToElement(this ScopedApi<XmlReader> reader)
            => reader.Invoke(nameof(XmlReader.MoveToElement)).Terminate();

        public static MethodBodyStatement ReadStartElement(this ScopedApi<XmlReader> reader)
            => reader.Invoke(nameof(XmlReader.ReadStartElement)).Terminate();

        public static ScopedApi<XmlNodeType> NodeType(this ScopedApi<XmlReader> reader)
            => reader.Property(nameof(XmlReader.NodeType)).As<XmlNodeType>();

        public static ScopedApi<bool> IsEmptyElement(this ScopedApi<XmlReader> reader)
            => reader.Property(nameof(XmlReader.IsEmptyElement)).As<bool>();

        public static ScopedApi<string> Prefix(this ScopedApi<XmlReader> reader)
            => reader.Property(nameof(XmlReader.Prefix)).As<string>();

        public static ScopedApi<string> LocalName(this ScopedApi<XmlReader> reader)
            => reader.Property(nameof(XmlReader.LocalName)).As<string>();

        public static ScopedApi<string> NamespaceURI(this ScopedApi<XmlReader> reader)
            => reader.Property(nameof(XmlReader.NamespaceURI)).As<string>();

        public static ScopedApi<string> Value(this ScopedApi<XmlReader> reader)
            => reader.Property(nameof(XmlReader.Value)).As<string>();
    }
}
