// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Xml.Linq;
using Microsoft.TypeSpec.Generator.Snippets;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Snippets
{
    /// <summary>
    /// Snippets for <see cref="XNamespace"/>.
    /// </summary>
    internal static class XNamespaceSnippets
    {
        public static ScopedApi<XNamespace> Xmlns
            => Static<XNamespace>().Property(nameof(XNamespace.Xmlns)).As<XNamespace>();

        public static ScopedApi<string> NamespaceName(this ScopedApi<XNamespace> xNamespace)
            => xNamespace.Property(nameof(XNamespace.NamespaceName)).As<string>();
    }
}
