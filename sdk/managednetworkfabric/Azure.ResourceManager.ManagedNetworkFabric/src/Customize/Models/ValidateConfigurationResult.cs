// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Azure;

namespace Azure.ResourceManager.ManagedNetworkFabric.Models
{
    // 1. The 2026-01-15-preview spec switched ValidateConfiguration actions from ValidateConfigurationResponse to
    //    ValidateConfigurationResponseV2 (wrapping configurationState and url under a properties object).
    // 2. We preserve the shipped GA ValidateConfigurationResult model and deserialize both the v2 envelope and
    //    the original flat JSON shape so existing callers and ApiCompat stay unbroken.
    // 3. Without this custom model, ValidateConfigurationResult would be removed from the public API surface.
    /// <summary> The response of the action validate configuration. </summary>
    public partial class ValidateConfigurationResult : NetworkFabricErrorResult, IJsonModel<ValidateConfigurationResult>
    {
        /// <summary> Initializes a new instance of <see cref="ValidateConfigurationResult"/>. </summary>
        internal ValidateConfigurationResult()
        {
        }

        /// <summary> Initializes a new instance of <see cref="ValidateConfigurationResult"/>. </summary>
        /// <param name="error"> The error object. </param>
        /// <param name="additionalBinaryDataProperties"> Keeps track of any properties unknown to the library. </param>
        /// <param name="configurationState"> Gets the configuration state. </param>
        /// <param name="uri"> URL for the details of the response. </param>
        internal ValidateConfigurationResult(ResponseError error, IDictionary<string, BinaryData> additionalBinaryDataProperties, NetworkFabricConfigurationState? configurationState, Uri uri) : base(error, additionalBinaryDataProperties)
        {
            ConfigurationState = configurationState;
            Uri = uri;
        }

        /// <summary> Gets the configuration state. </summary>
        public NetworkFabricConfigurationState? ConfigurationState { get; }

        /// <summary> URL for the details of the response. </summary>
        public Uri Uri { get; }

        /// <param name="data"> The data to parse. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected override NetworkFabricErrorResult PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<ValidateConfigurationResult>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    using (JsonDocument document = JsonDocument.Parse(data, ModelSerializationExtensions.JsonDocumentOptions))
                    {
                        return DeserializeValidateConfigurationResult(document.RootElement, options);
                    }
                default:
                    throw new FormatException($"The model {nameof(ValidateConfigurationResult)} does not support reading '{options.Format}' format.");
            }
        }

        /// <param name="options"> The client options for reading and writing models. </param>
        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<ValidateConfigurationResult>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    return ModelReaderWriter.Write(this, options, AzureResourceManagerManagedNetworkFabricContext.Default);
                default:
                    throw new FormatException($"The model {nameof(ValidateConfigurationResult)} does not support writing '{options.Format}' format.");
            }
        }

        /// <param name="options"> The client options for reading and writing models. </param>
        BinaryData IPersistableModel<ValidateConfigurationResult>.Write(ModelReaderWriterOptions options) => PersistableModelWriteCore(options);

        /// <param name="data"> The data to parse. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        ValidateConfigurationResult IPersistableModel<ValidateConfigurationResult>.Create(BinaryData data, ModelReaderWriterOptions options) => (ValidateConfigurationResult)PersistableModelCreateCore(data, options);

        /// <param name="options"> The client options for reading and writing models. </param>
        string IPersistableModel<ValidateConfigurationResult>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        /// <param name="response"> The <see cref="Response"/> to deserialize the <see cref="ValidateConfigurationResult"/> from. </param>
        internal static ValidateConfigurationResult FromResponse(Response response)
        {
            using JsonDocument document = JsonDocument.Parse(response.Content, ModelSerializationExtensions.JsonDocumentOptions);
            return DeserializeValidateConfigurationResult(document.RootElement, ModelSerializationExtensions.WireOptions);
        }

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        void IJsonModel<ValidateConfigurationResult>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            writer.WriteStartObject();
            JsonModelWriteCore(writer, options);
            writer.WriteEndObject();
        }

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<ValidateConfigurationResult>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(ValidateConfigurationResult)} does not support writing '{format}' format.");
            }
            base.JsonModelWriteCore(writer, options);
            if (options.Format != "W" && Optional.IsDefined(ConfigurationState))
            {
                writer.WritePropertyName("configurationState"u8);
                writer.WriteStringValue(ConfigurationState.Value.ToString());
            }
            if (Optional.IsDefined(Uri))
            {
                writer.WritePropertyName("url"u8);
                writer.WriteStringValue(Uri.AbsoluteUri);
            }
        }

        /// <param name="reader"> The JSON reader. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        ValidateConfigurationResult IJsonModel<ValidateConfigurationResult>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => (ValidateConfigurationResult)JsonModelCreateCore(ref reader, options);

        /// <param name="reader"> The JSON reader. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected override NetworkFabricErrorResult JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<ValidateConfigurationResult>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(ValidateConfigurationResult)} does not support reading '{format}' format.");
            }
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            return DeserializeValidateConfigurationResult(document.RootElement, options);
        }

        /// <param name="element"> The JSON element to deserialize. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        internal static ValidateConfigurationResult DeserializeValidateConfigurationResult(JsonElement element, ModelReaderWriterOptions options)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return null;
            }
            ResponseError error = default;
            IDictionary<string, BinaryData> additionalBinaryDataProperties = new ChangeTrackingDictionary<string, BinaryData>();
            NetworkFabricConfigurationState? configurationState = default;
            Uri uri = default;
            foreach (var prop in element.EnumerateObject())
            {
                if (prop.NameEquals("error"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    error = ModelReaderWriter.Read<ResponseError>(new BinaryData(Encoding.UTF8.GetBytes(prop.Value.GetRawText())), ModelSerializationExtensions.WireOptions, AzureResourceManagerManagedNetworkFabricContext.Default);
                    continue;
                }
                if (prop.NameEquals("configurationState"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    configurationState = new NetworkFabricConfigurationState(prop.Value.GetString());
                    continue;
                }
                if (prop.NameEquals("url"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    uri = string.IsNullOrEmpty(prop.Value.GetString()) ? null : new Uri(prop.Value.GetString(), UriKind.RelativeOrAbsolute);
                    continue;
                }
                if (prop.NameEquals("properties"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    foreach (var nestedProp in prop.Value.EnumerateObject())
                    {
                        if (nestedProp.NameEquals("configurationState"u8))
                        {
                            if (nestedProp.Value.ValueKind == JsonValueKind.Null)
                            {
                                continue;
                            }
                            configurationState = new NetworkFabricConfigurationState(nestedProp.Value.GetString());
                            continue;
                        }
                        if (nestedProp.NameEquals("url"u8))
                        {
                            if (nestedProp.Value.ValueKind == JsonValueKind.Null)
                            {
                                continue;
                            }
                            uri = string.IsNullOrEmpty(nestedProp.Value.GetString()) ? null : new Uri(nestedProp.Value.GetString(), UriKind.RelativeOrAbsolute);
                            continue;
                        }
                    }
                    continue;
                }
                if (options.Format != "W")
                {
                    additionalBinaryDataProperties.Add(prop.Name, prop.Value.GetUtf8Bytes());
                }
            }
            return new ValidateConfigurationResult(error, additionalBinaryDataProperties, configurationState, uri);
        }
    }
}
