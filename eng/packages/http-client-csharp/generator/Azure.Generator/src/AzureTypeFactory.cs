// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;
using Azure.Core.Expressions.DataFactory;
using Azure.Core.Pipeline;
using Azure.Generator.Primitives;
using Azure.Generator.Providers;
using Azure.Generator.Providers.Abstraction;
using Azure.Generator.Utilities;
using Microsoft.TypeSpec.Generator;
using Microsoft.TypeSpec.Generator.ClientModel;
using Microsoft.TypeSpec.Generator.ClientModel.Providers;
using Microsoft.TypeSpec.Generator.Expressions;
using Microsoft.TypeSpec.Generator.Input;
using Microsoft.TypeSpec.Generator.Primitives;
using Microsoft.TypeSpec.Generator.Snippets;
using Microsoft.TypeSpec.Generator.Statements;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;

namespace Azure.Generator
{
    /// <inheritdoc/>
    public class AzureTypeFactory : ScmTypeFactory
    {
        /// <inheritdoc/>
        public override IClientResponseApi ClientResponseApi => AzureClientResponseProvider.Instance;

        /// <inheritdoc/>
        public override IHttpResponseApi HttpResponseApi => AzureResponseProvider.Instance;

        /// <inheritdoc/>
        public override IClientPipelineApi ClientPipelineApi => HttpPipelineProvider.Instance;

        /// <inheritdoc/>
        public override IHttpMessageApi HttpMessageApi => HttpMessageProvider.Instance;

        /// <inheritdoc/>
        public override IExpressionApi<HttpRequestApi> HttpRequestApi => HttpRequestProvider.Instance;

        /// <inheritdoc/>
        public override IStatusCodeClassifierApi StatusCodeClassifierApi => StatusCodeClassifierProvider.Instance;

        /// <inheritdoc/>
        public override IRequestContentApi RequestContentApi => RequestContentProvider.Instance;

        /// <inheritdoc/>
        public override IHttpRequestOptionsApi HttpRequestOptionsApi => HttpRequestOptionsProvider.Instance;

        /// <summary>
        /// Get dependency packages for Azure.
        /// </summary>
        protected internal virtual IReadOnlyList<CSharpProjectWriter.CSProjDependencyPackage> AzureDependencyPackages
        {
            get
            {
                var packages = new List<CSharpProjectWriter.CSProjDependencyPackage>(3)
                {
                    new("Azure.Core")
                };
                if (AzureClientGenerator.Instance.HasDataFactoryElement)
                {
                    packages.Add(new("Azure.Core.Expressions.DataFactory"));
                }
                if (AzureClientGenerator.Instance.InputLibrary.InputNamespace.Clients.Any(HasStreamingOperation))
                {
                    packages.Add(new("System.ClientModel"));
                }

                return packages;
            }
        }

        private static bool HasStreamingOperation(InputClient client)
            => client.Methods.Any(method => method.Response.Type is InputStreamingType)
                || client.Children.Any(HasStreamingOperation);

        private Dictionary<LroOperationCacheKey, LroOperationProvider?> LroOperationCache { get; } = [];

        /// <summary>
        /// Creates the internal operation type that the protocol method of <paramref name="method"/> returns so that
        /// <see cref="Operation.Id"/> exposes the <c>@lroOperationId</c> selection, or returns null when the method selects no operation ID.
        /// </summary>
        internal LroOperationProvider? CreateLroOperation(InputServiceMethod method, ClientProvider client)
        {
            // Checked before the overridable CreateLroOperationCore so all generators share it.
            if (method is not InputLongRunningServiceMethod lro || lro.LongRunningServiceMetadata.OperationIds.Count == 0)
            {
                return null;
            }

            var cacheKey = new LroOperationCacheKey(lro, client);
            if (LroOperationCache.TryGetValue(cacheKey, out var operation))
            {
                return operation;
            }

            operation = CreateLroOperationCore(lro, client);
            LroOperationCache.Add(cacheKey, operation);
            return operation;
        }

        /// <summary>
        /// Factory method for creating the <see cref="LroOperationProvider"/> of a long-running method that selects an operation ID.
        /// </summary>
        /// <param name="method">The long-running service method.</param>
        /// <param name="client">The client that contains the method's protocol methods.</param>
        /// <returns>An instance of <see cref="LroOperationProvider"/>, or null to return the protocol operation without an operation ID.</returns>
        protected virtual LroOperationProvider? CreateLroOperationCore(InputLongRunningServiceMethod method, ClientProvider client)
            => new LroOperationProvider(method, client);

        private readonly struct LroOperationCacheKey : IEquatable<LroOperationCacheKey>
        {
            public InputLongRunningServiceMethod Method { get; }
            public ClientProvider Client { get; }
            public LroOperationCacheKey(InputLongRunningServiceMethod method, ClientProvider client)
            {
                Method = method;
                Client = client;
            }

            public bool Equals(LroOperationCacheKey other) => Method == other.Method && Client == other.Client;
            public override bool Equals(object? obj) => obj is LroOperationCacheKey other && Equals(other);
            public override int GetHashCode() => HashCode.Combine(Method, Client);
        }

        /// <inheritdoc/>
        protected override string BuildServiceName()
        {
            return TypeNameUtilities.GetResourceProviderName();
        }

        /// <inheritdoc/>
        protected override CSharpType? CreateCSharpTypeCore(InputType inputType)
        {
            if (inputType is InputPrimitiveType inputPrimitiveType)
            {
                var result = CreateKnownPrimitiveType(inputPrimitiveType);
                if (result != null)
                {
                    return result;
                }
            }
            else if (inputType is InputModelType inputModelType)
            {
                if (KnownAzureTypes.TryGetKnownType(inputModelType.CrossLanguageDefinitionId, out var knownType))
                {
                    return knownType;
                }
            }
            else if (inputType is InputArrayType inputArrayType)
            {
                // Handle special collection types
                if (KnownAzureTypes.TryGetKnownType(inputArrayType.CrossLanguageDefinitionId, out var knownType))
                {
                    var elementType = CreateCSharpType(inputArrayType.ValueType);
                    return new CSharpType(knownType, elementType!);
                }
            }
            else if (inputType is InputUnionType inputUnionType)
            {
                var dataFactoryElementType = TryCreateDataFactoryElementTypeFromUnion(inputUnionType);
                if (dataFactoryElementType != null)
                {
                    return dataFactoryElementType;
                }
            }

            return base.CreateCSharpTypeCore(inputType);
        }

        private CSharpType? TryCreateDataFactoryElementTypeFromUnion(InputUnionType inputUnionType)
        {
            if (inputUnionType.External?.Identity != AzureClientGenerator.DataFactoryElementIdentity)
            {
                return null;
            }

            // The first variant is used as the type argument T in DataFactoryElement<T>
            if (inputUnionType.VariantTypes.Count != 2)
            {
                AzureClientGenerator.Instance.Emitter.ReportDiagnostic(
                    "DFE001",
                    $"DataFactoryElement union '{inputUnionType.Name}' must have 2 variant types. Skipping DataFactoryElement<T> specialized handling.");
                return null;
            }

            // Create the inner type T from the other variant
            var innerType = CreateCSharpType(inputUnionType.VariantTypes[0]);
            if (innerType == null)
            {
                return null;
            }

            // Return DataFactoryElement<T>
            return new CSharpType(typeof(DataFactoryElement<>), innerType);
        }

        /// <inheritdoc/>
        protected override Type? CreateFrameworkType(string fullyQualifiedTypeName)
        {
            return fullyQualifiedTypeName switch
            {
                "Azure.Core.Pipeline.ClientDiagnostics" => typeof(ClientDiagnostics),
                _ => base.CreateFrameworkType(fullyQualifiedTypeName)
                    ?? typeof(Response).Assembly.GetType(fullyQualifiedTypeName)
                    ?? typeof(DataFactoryElement<>).Assembly.GetType(fullyQualifiedTypeName)
            };
        }

        private CSharpType? CreateKnownPrimitiveType(InputPrimitiveType inputType)
        {
            InputPrimitiveType? primitiveType = inputType;
            while (primitiveType != null)
            {
                if (KnownAzureTypes.TryGetKnownType(primitiveType.CrossLanguageDefinitionId, out var knownType))
                {
                    return knownType;
                }

                primitiveType = primitiveType.BaseType;
            }

            return null;
        }

        /// <inheritdoc/>
        public override ValueExpression DeserializeJsonValue(
            CSharpType valueType,
            ScopedApi<JsonElement> element,
            ScopedApi<BinaryData> data,
            ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter,
            SerializationFormat format)
        {
            var expression = DeserializeJsonValueCore(valueType, element, data, mrwOptionsParameter, format);
            return expression ?? base.DeserializeJsonValue(valueType, element, data, mrwOptionsParameter, format);
        }

        private ValueExpression? DeserializeJsonValueCore(
            CSharpType valueType,
            ScopedApi<JsonElement> element,
            ScopedApi<BinaryData> data,
            ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter,
            SerializationFormat format)
        {
            return KnownAzureTypes.TryGetJsonDeserializationExpression(valueType, out var deserializationExpression) ?
                deserializationExpression(valueType, element, data, mrwOptionsParameter, format) :
                null;
        }

        /// <inheritdoc/>
        public override MethodBodyStatement SerializeJsonValue(CSharpType valueType, ValueExpression value, ScopedApi<Utf8JsonWriter> utf8JsonWriter, ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter, SerializationFormat serializationFormat)
        {
            var statement = SerializeValueTypeCore(serializationFormat, value, valueType, utf8JsonWriter, mrwOptionsParameter);
            return statement ?? base.SerializeJsonValue(valueType, value, utf8JsonWriter, mrwOptionsParameter, serializationFormat);
        }

        private MethodBodyStatement? SerializeValueTypeCore(SerializationFormat serializationFormat, ValueExpression value, CSharpType valueType, ScopedApi<Utf8JsonWriter> utf8JsonWriter, ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter)
        {
            return KnownAzureTypes.TryGetJsonSerializationExpression(valueType, out var serializationExpression) ?
                serializationExpression(valueType, value, utf8JsonWriter, mrwOptionsParameter, serializationFormat) :
                null;
        }

        /// <inheritdoc/>
        public override ValueExpression DeserializeXmlValue(
            CSharpType valueType,
            ScopedApi<XElement> element,
            ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter,
            SerializationFormat format)
        {
            var expression = DeserializeXmlValueCore(valueType, element, mrwOptionsParameter, format);
            return expression ?? base.DeserializeXmlValue(valueType, element, mrwOptionsParameter, format);
        }

        private static ValueExpression? DeserializeXmlValueCore(
            CSharpType valueType,
            ScopedApi<XElement> element,
            ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter,
            SerializationFormat format)
        {
            return KnownAzureTypes.TryGetXmlDeserializationExpression(valueType, out var deserializationExpression) ?
                deserializationExpression(valueType, element, mrwOptionsParameter, format) :
                null;
        }

        /// <inheritdoc/>
        public override MethodBodyStatement SerializeXmlValue(
            CSharpType valueType,
            ValueExpression value,
            ScopedApi<XmlWriter> xmlWriter,
            ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter,
            SerializationFormat format)
        {
            var statement = SerializeXmlValueCore(valueType, value, xmlWriter, mrwOptionsParameter, format);
            return statement ?? base.SerializeXmlValue(valueType, value, xmlWriter, mrwOptionsParameter, format);
        }

        private static MethodBodyStatement? SerializeXmlValueCore(
            CSharpType valueType,
            ValueExpression value,
            ScopedApi<XmlWriter> xmlWriter,
            ScopedApi<ModelReaderWriterOptions> mrwOptionsParameter,
            SerializationFormat format)
        {
            return KnownAzureTypes.TryGetXmlSerializationExpression(valueType, out var serializationExpression) ?
                serializationExpression(valueType, value, xmlWriter, mrwOptionsParameter, format) :
                null;
        }

        /// <inheritdoc/>
        public override NewProjectScaffolding CreateNewProjectScaffolding()
        {
            return new NewAzureProjectScaffolding();
        }
    }
}
