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
using Microsoft.TypeSpec.Generator.Providers;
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

        private Dictionary<OperationTypeCacheKey, TypeProvider?> OperationTypeCache { get; } = [];

        /// <summary>
        /// Creates the operation type that the protocol methods of <paramref name="method"/> return in place of the protocol
        /// operation, or returns null when they return the protocol operation unchanged.
        /// </summary>
        internal TypeProvider? CreateOperationType(InputServiceMethod method, ClientProvider client)
        {
            var cacheKey = new OperationTypeCacheKey(method, client);
            if (OperationTypeCache.TryGetValue(cacheKey, out var operationType))
            {
                return operationType;
            }

            operationType = CreateOperationTypeCore(method, client);
            OperationTypeCache.Add(cacheKey, operationType);
            return operationType;
        }

        /// <summary>
        /// Factory method for creating the operation type that the protocol methods of <paramref name="method"/> return in place
        /// of the protocol operation. By default, a long-running method that selects an operation ID with <c>@lroOperationId</c>
        /// gets an <see cref="LroOperationProvider"/> that exposes it through <see cref="Operation.Id"/>.
        /// </summary>
        /// <param name="method">The service method.</param>
        /// <param name="client">The client that contains the method's protocol methods.</param>
        /// <returns>The operation type, or null to return the protocol operation unchanged.</returns>
        protected virtual TypeProvider? CreateOperationTypeCore(InputServiceMethod method, ClientProvider client)
            => method is InputLongRunningServiceMethod lro && lro.LongRunningServiceMetadata.OperationIds.Count > 0
                ? new LroOperationProvider(lro, client)
                : null;

        private readonly struct OperationTypeCacheKey : IEquatable<OperationTypeCacheKey>
        {
            public InputServiceMethod Method { get; }
            public ClientProvider Client { get; }
            public OperationTypeCacheKey(InputServiceMethod method, ClientProvider client)
            {
                Method = method;
                Client = client;
            }

            public bool Equals(OperationTypeCacheKey other) => Method == other.Method && Client == other.Client;
            public override bool Equals(object? obj) => obj is OperationTypeCacheKey other && Equals(other);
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
