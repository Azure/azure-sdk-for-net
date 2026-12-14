// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Xml;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for <see cref="XmlWriter"/>. The base generator's equivalents are internal.
    /// </summary>
    internal static class XmlWriterSnippets
    {
        public static MethodBodyStatement WriteStartElement(this ScopedApi<XmlWriter> writer, ValueExpression localName)
            => writer.Invoke(nameof(XmlWriter.WriteStartElement), [localName]).Terminate();

        public static MethodBodyStatement WriteStartElement(this ScopedApi<XmlWriter> writer, ValueExpression prefix, ValueExpression localName, ValueExpression ns)
            => writer.Invoke(nameof(XmlWriter.WriteStartElement), [prefix, localName, ns]).Terminate();

        public static MethodBodyStatement WriteEndElement(this ScopedApi<XmlWriter> writer)
            => writer.Invoke(nameof(XmlWriter.WriteEndElement)).Terminate();

        public static MethodBodyStatement WriteAttributeString(this ScopedApi<XmlWriter> writer, ValueExpression prefix, ValueExpression localName, ValueExpression ns, ValueExpression value)
            => writer.Invoke(nameof(XmlWriter.WriteAttributeString), [prefix, localName, ns, value]).Terminate();

        public static MethodBodyStatement WriteNode(this ScopedApi<XmlWriter> writer, ValueExpression reader, ValueExpression defattr)
            => writer.Invoke(nameof(XmlWriter.WriteNode), [reader, defattr]).Terminate();

        public static ScopedApi<string> LookupPrefix(this ScopedApi<XmlWriter> writer, ValueExpression ns)
            => writer.Invoke(nameof(XmlWriter.LookupPrefix), [ns]).As<string>();
    }
}
