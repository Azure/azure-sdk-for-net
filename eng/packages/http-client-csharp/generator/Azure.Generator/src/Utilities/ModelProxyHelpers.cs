// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Linq;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.ClientModel.Snippets;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Providers;
using Microsoft.TypeSpec.Generator.Snippets;
using static Microsoft.TypeSpec.Generator.Snippets.Snippet;

namespace Azure.Generator.Utilities
{
    /// <summary>
    /// Helpers for the model proxy code the base generator emits when the client pipeline options carry model proxies.
    /// </summary>
    internal static class ModelProxyHelpers
    {
        private const string ShouldReadThroughProxyMethodName = "ShouldReadThroughProxy";
        private const string GetUtf8BytesMethodName = "GetUtf8Bytes";
        private const string WireOptionsPropertyName = "WireOptions";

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

        // options.ShouldReadThroughProxy<T>(Context.Default)
        public static ScopedApi<bool> ShouldReadThroughProxy(ValueExpression options, CSharpType modelType)
            => options.Invoke(ShouldReadThroughProxyMethodName, [ModelReaderWriterContextSnippets.Default], [modelType], false).As<bool>();

        // ModelReaderWriter.Read<T>(element.GetUtf8Bytes(), options, Context.Default)
        public static ValueExpression ReadThroughProxy(CSharpType modelType, ValueExpression jsonElement, ValueExpression options)
            => Static(typeof(ModelReaderWriter)).Invoke(
                nameof(ModelReaderWriter.Read),
                [jsonElement.Invoke(GetUtf8BytesMethodName), options, ModelReaderWriterContextSnippets.Default],
                [modelType],
                false);

        // ModelSerializationExtensions.WireOptions
        public static ValueExpression WireOptions
            => Static<ModelSerializationExtensionsDefinition>().Property(WireOptionsPropertyName);

        private static bool IsFromResponseWithOptions(MethodProvider method)
            => method.Signature.Name == FromResponseMethodName
                && method.Signature.Modifiers.HasFlag(MethodSignatureModifiers.Static)
                && method.Signature.Parameters.Count == 2
                && method.Signature.Parameters[1].Type.Equals(typeof(ModelReaderWriterOptions));
    }
}
