// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Linq;
using Azure.Generator.Providers;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;

namespace Azure.Generator
{
    /// <inheritdoc/>
    public class AzureOutputLibrary : ScmOutputLibrary
    {
        /// <inheritdoc/>
        protected override TypeProvider[] BuildTypeProviders()
        {
            var types = base.BuildTypeProviders();
            var publicClients = types.OfType<ClientProvider>().Where(
                client => client.DeclarationModifiers.HasFlag(TypeSignatureModifiers.Public)).ToList();

            // Only emit ClientBuilderExtensions for libraries that already ship it (backcompat).
            // Newly generated libraries do not get this Microsoft.Extensions.Azure integration type.
            ClientBuilderExtensionsDefinition? clientBuilderExtensions = null;
            if (publicClients.Count > 0)
            {
                var candidate = new ClientBuilderExtensionsDefinition(publicClients);
                if (candidate.LastContractView is not null)
                {
                    clientBuilderExtensions = candidate;
                }
            }

            return
            [
                .. types,
                .. BuildClientLongRunningOps(),
                new RequestContextExtensionsDefinition(),
                AzureClientGenerator.Instance.RawRequestUriBuilderExtensionsDefinition,
                AzureClientGenerator.Instance.RequestHeaderExtensionsDefinition,
                .. clientBuilderExtensions is not null ? [clientBuilderExtensions] : Array.Empty<TypeProvider>(),
                .. publicClients.Where(c => c.ClientSettings != null).Select(c => new ClientHostExtensionsDefinition(c))
            ];
        }

        // Nests each client's long-running operation types in one partial declaration, like the paging helpers in
        // <ClientName>.Collections.cs. An operation type is added even when its protocol method is customized or suppressed;
        // the post processor removes it if it is not referenced.
        private static List<ClientLongRunningOpsProvider> BuildClientLongRunningOps()
        {
            var typeFactory = AzureClientGenerator.Instance.TypeFactory;
            var clientLongRunningOps = new List<ClientLongRunningOpsProvider>();
            var inputClients = new Stack<InputClient>(AzureClientGenerator.Instance.InputLibrary.InputNamespace.Clients);
            while (inputClients.Count > 0)
            {
                var inputClient = inputClients.Pop();
                foreach (var child in inputClient.Children)
                {
                    inputClients.Push(child);
                }
                if (typeFactory.CreateClient(inputClient) is not { } client)
                {
                    continue;
                }
                var operationTypes = new List<TypeProvider>();
                foreach (var method in inputClient.Methods)
                {
                    if (typeFactory.CreateOperationType(method, client) is { } operationType)
                    {
                        operationTypes.Add(operationType);
                    }
                }
                if (operationTypes.Count > 0)
                {
                    clientLongRunningOps.Add(new ClientLongRunningOpsProvider(client, operationTypes));
                }
            }
            return clientLongRunningOps;
        }
    }
}
