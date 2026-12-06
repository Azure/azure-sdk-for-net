// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Extensions.Plugin.Providers;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Input.Extensions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Statements;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Extensions.Plugin.Visitors;

/// <summary> Applies the paging contract through operation metadata, not generated expressions or constructor layouts. </summary>
public class VoiceAgentPaginationVisitor : ScmLibraryVisitor
{
    private readonly Dictionary<string, (InputClient Input, ClientProvider Provider)> _clients = new(StringComparer.Ordinal);

    protected override ClientProvider Visit(InputClient client, ClientProvider provider)
    {
        if (provider?.Type.Namespace == "Azure.AI.Projects.Agents")
        {
            _clients[provider.Name] = (client, provider);
        }
        return base.Visit(client, provider);
    }

    protected override TypeProvider VisitType(TypeProvider type)
    {
        if (type is not CollectionResultDefinition pager)
        {
            return base.VisitType(type);
        }

        (bool Directional, bool Preview)? contract = pager.ScopeName switch
        {
            "BetaVoiceAgentsTelephony.GetTelephonyCalls" or "BetaVoiceAgentsTelephony.GetTelephonyCallJobs" => (false, false),
            "TelephonyCampaigns.GetAll" or "TelephonyCampaigns.GetValidationErrors" => (true, true),
            "BetaVoiceAgentsLiveConversations.GetLiveAgentConversations" or
                "BetaVoiceAgentsLiveConversations.GetLiveAgentConversationItems" => (false, true),
            _ => null
        };
        if (contract == null)
        {
            return base.VisitType(type);
        }

        string clientName = pager.ScopeName[..pager.ScopeName.LastIndexOf('.')];
        if (!_clients.TryGetValue(clientName, out var client))
        {
            throw new InvalidOperationException($"Cannot resolve the paging client for {pager.ScopeName}.");
        }
        InputPagingServiceMethod operation = client.Input.Methods.OfType<InputPagingServiceMethod>().Single(method =>
            $"{client.Provider.Name}.{method.Operation.Name.ToIdentifierName()}" == pager.ScopeName);
        CSharpType collection = pager.Implements.SingleOrDefault(implementation => implementation.IsFrameworkType &&
            (implementation.FrameworkType == typeof(CollectionResult) ||
             implementation.FrameworkType == typeof(CollectionResult<>) ||
             implementation.FrameworkType == typeof(AsyncCollectionResult) ||
             implementation.FrameworkType == typeof(AsyncCollectionResult<>)));
        if (collection == null)
        {
            throw new InvalidOperationException($"Unsupported collection base type for {pager.ScopeName}.");
        }
        CursorCollectionResultDefinition replacement = new(
            client.Provider, operation, collection.Arguments.Count == 0 ? null : collection.Arguments[0],
            collection.FrameworkType == typeof(AsyncCollectionResult) || collection.FrameworkType == typeof(AsyncCollectionResult<>),
            contract.Value.Directional);
        foreach (MethodProvider method in replacement.Methods.Where(method =>
            method.Signature.Name is nameof(CollectionResult.GetRawPages) or
                nameof(AsyncCollectionResult.GetRawPagesAsync) or nameof(CollectionResult.GetContinuationToken)))
        {
            pager.Methods.Single(original => original.Signature.Name == method.Signature.Name)
                .Update(bodyStatements: method.BodyStatements);
        }
        if (contract.Value.Preview &&
            !pager.Attributes.Any(attribute => attribute.Type.Equals(typeof(ExperimentalAttribute))))
        {
            pager.Update(attributes:
                [.. pager.Attributes, new AttributeStatement(typeof(ExperimentalAttribute), Literal("AAIP001"))]);
        }
        return base.VisitType(pager);
    }
}
