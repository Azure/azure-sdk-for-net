// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.IO;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;

namespace Azure.Generator.Providers
{
    /// <summary>
    /// An additional partial declaration of a client that groups the long-running operation types its protocol methods return
    /// in a single <c>&lt;ClientName&gt;.LongRunningOps.cs</c> file, like the paging helpers in <c>&lt;ClientName&gt;.Collections.cs</c>.
    /// </summary>
    public class ClientLongRunningOpsProvider : TypeProvider
    {
        private readonly ClientProvider _client;
        private readonly IReadOnlyList<TypeProvider> _operations;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientLongRunningOpsProvider"/> class.
        /// </summary>
        /// <param name="client">The client to declare.</param>
        /// <param name="operations">The operation types to nest in the client.</param>
        public ClientLongRunningOpsProvider(ClientProvider client, IReadOnlyList<TypeProvider> operations)
        {
            _client = client;
            _operations = operations;
        }

        /// <inheritdoc/>
        protected override string BuildName() => _client.Name;

        /// <inheritdoc/>
        protected override string BuildNamespace() => _client.Type.Namespace;

        /// <inheritdoc/>
        protected override string BuildRelativeFilePath() => Path.Combine("src", "Generated", $"{Name}.LongRunningOps.cs");

        /// <inheritdoc/>
        protected override TypeSignatureModifiers BuildDeclarationModifiers() => _client.DeclarationModifiers;

        /// <inheritdoc/>
        /// <remarks>The client's own declaration already has its compatibility overloads.</remarks>
        protected override IReadOnlyList<MethodProvider> BuildMethodsForBackCompatibility(IEnumerable<MethodProvider> originalMethods)
            => [.. originalMethods];

        /// <inheritdoc/>
        protected override TypeProvider[] BuildNestedTypes() => [.. _operations];
    }
}
