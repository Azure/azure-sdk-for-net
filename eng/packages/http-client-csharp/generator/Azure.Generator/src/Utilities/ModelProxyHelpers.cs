// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Linq;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Utilities
{
    /// <summary>
    /// Helpers for the model proxy code the base generator emits when the client pipeline options carry model proxies.
    /// </summary>
    internal static class ModelProxyHelpers
    {
        /// <summary>
        /// The name of the conversion the base generator emits on root output models to read them with the client's
        /// options, for example <c>internal static Model FromResponse(Response response, ModelReaderWriterOptions options)</c>.
        /// </summary>
        public static string FromResponseMethodName
            => $"From{AzureClientGenerator.Instance.TypeFactory.ClientResponseApi.ClientResponseType.Name}";

        public static bool SupportsModelProxies
            => AzureClientGenerator.Instance.TypeFactory.ClientPipelineApi.ClientPipelineOptionsSupportsModelProxies;

        /// <summary>
        /// Gets whether the model generates <c>FromResponse(Response, ModelReaderWriterOptions)</c>, which clients use instead
        /// of the explicit cast operator so the proxies configured on the client options apply.
        /// </summary>
        public static bool HasFromResponseWithOptions(TypeProvider? model)
            => SupportsModelProxies
                && model is ModelProvider
                && model.SerializationProviders.SelectMany(p => p.Methods).Any(IsFromResponseWithOptions);

        /// <inheritdoc cref="HasFromResponseWithOptions(TypeProvider?)"/>
        public static bool HasFromResponseWithOptions(CSharpType type)
            => SupportsModelProxies
                && AzureClientGenerator.Instance.TypeFactory.CSharpTypeMap.TryGetValue(type, out var provider)
                && HasFromResponseWithOptions(provider);

        // Model.FromResponse(response, options)
        public static ValueExpression FromResponse(CSharpType modelType, ValueExpression response, ValueExpression options)
            => Static(modelType.WithNullable(false)).Invoke(FromResponseMethodName, [response, options]);

        private static bool IsFromResponseWithOptions(MethodProvider method)
            => method.Signature.Name == FromResponseMethodName
                && method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Static)
                && method.Signature.Parameters.Count == 2
                && method.Signature.Parameters[1].Type.Equals(typeof(ModelReaderWriterOptions));
    }
}
