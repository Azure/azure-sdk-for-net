// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Snippets;
using System;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Management.Snippets
{
    internal static class ArmCollectionSnippets
    {
        private static ValueExpression? InstanceOrNull(ScopedApi<ArmCollection> collection)
            => ReferenceEquals(collection.Original, This) ? null : collection;

        public static ScopedApi<ResourceIdentifier> Id(this ScopedApi<ArmCollection> collection)
            => new MemberExpression(InstanceOrNull(collection), nameof(ArmCollection.Id)).As<ResourceIdentifier>();

        public static ScopedApi<ArmClient> Client(this ScopedApi<ArmCollection> collection)
            => new MemberExpression(InstanceOrNull(collection), "Client").As<ArmClient>();

        public static ScopedApi<DiagnosticsOptions> Diagnostics(this ScopedApi<ArmCollection> collection)
            => new MemberExpression(InstanceOrNull(collection), "Diagnostics").As<DiagnosticsOptions>();

        public static ScopedApi<HttpPipeline> Pipeline(this ScopedApi<ArmCollection> collection)
            => new MemberExpression(InstanceOrNull(collection), "Pipeline").As<HttpPipeline>();

        public static ScopedApi<Uri> Endpoint(this ScopedApi<ArmCollection> collection)
            => new MemberExpression(InstanceOrNull(collection), "Endpoint").As<Uri>();

        public static ScopedApi<bool> TryGetApiVersion(this ScopedApi<ArmCollection> collection, ValueExpression resourceType, string variableName, out ScopedApi<string> apiVersion)
        {
            var apiVersionVariable = new VariableExpression(typeof(string), variableName);
            var invocation = new InvokeMethodExpression(InstanceOrNull(collection), "TryGetApiVersion", [resourceType, new DeclarationExpression(apiVersionVariable, IsOut: true)]);
            apiVersion = apiVersionVariable.As<string>();
            return invocation.As<bool>();
        }

        public static ValueExpression GetCachedClient(this ScopedApi<ArmCollection> collection, CodeWriterDeclaration client, Func<ScopedApi<ArmClient>, ValueExpression> factory)
        {
            var f = new FuncExpression([client], factory(new VariableExpression(typeof(ArmClient), client).As<ArmClient>()));
            return new InvokeMethodExpression(InstanceOrNull(collection), nameof(ArmCollection.GetCachedClient), [f]);
        }

        /// <summary>
        /// Constructs a method expression that calls the ValidateResourceId method on the ArmCollection type.
        /// Note: this method is a static method, the <paramref name="type"/> must be a static type reference of the type.
        /// Also the abstract class ArmCollection does not have a ValidateResourceId method, but our generated ArmCollection's derived classes will always have one.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static InvokeMethodExpression ValidateResourceId(this ScopedApi<ArmCollection> type, ValueExpression id)
            => type.Invoke("ValidateResourceId", id);
    }
}
