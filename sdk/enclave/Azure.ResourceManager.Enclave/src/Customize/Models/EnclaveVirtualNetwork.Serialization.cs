// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;

namespace Azure.ResourceManager.Enclave.Models
{
    public partial class EnclaveVirtualNetwork : IJsonModel<EnclaveVirtualNetwork>
    {
        /// <param name="data"> The data to parse. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual EnclaveVirtualNetwork PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<EnclaveVirtualNetwork>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    using (JsonDocument document = JsonDocument.Parse(data, ModelSerializationExtensions.JsonDocumentOptions))
                    {
                        return DeserializeEnclaveVirtualNetwork(document.RootElement, options);
                    }
                default:
                    throw new FormatException($"The model {nameof(EnclaveVirtualNetwork)} does not support reading '{options.Format}' format.");
            }
        }

        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<EnclaveVirtualNetwork>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    return ModelReaderWriter.Write(this, options, AzureResourceManagerEnclaveContext.Default);
                default:
                    throw new FormatException($"The model {nameof(EnclaveVirtualNetwork)} does not support writing '{options.Format}' format.");
            }
        }

        /// <param name="options"> The client options for reading and writing models. </param>
        BinaryData IPersistableModel<EnclaveVirtualNetwork>.Write(ModelReaderWriterOptions options) => PersistableModelWriteCore(options);

        /// <param name="data"> The data to parse. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        EnclaveVirtualNetwork IPersistableModel<EnclaveVirtualNetwork>.Create(BinaryData data, ModelReaderWriterOptions options) => PersistableModelCreateCore(data, options);

        /// <param name="options"> The client options for reading and writing models. </param>
        string IPersistableModel<EnclaveVirtualNetwork>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        void IJsonModel<EnclaveVirtualNetwork>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            writer.WriteStartObject();
            JsonModelWriteCore(writer, options);
            writer.WriteEndObject();
        }

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<EnclaveVirtualNetwork>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(EnclaveVirtualNetwork)} does not support writing '{format}' format.");
            }
            if (Optional.IsDefined(NetworkName))
            {
                writer.WritePropertyName("networkName"u8);
                writer.WriteStringValue(NetworkName);
            }
            if (Optional.IsDefined(NetworkSize))
            {
                writer.WritePropertyName("networkSize"u8);
                writer.WriteStringValue(NetworkSize);
            }
            if (Optional.IsDefined(CustomCidrRange))
            {
                writer.WritePropertyName("customCidrRange"u8);
                writer.WriteStringValue(CustomCidrRange);
            }
            if (Optional.IsCollectionDefined(SubnetConfigurations))
            {
                writer.WritePropertyName("subnetConfigurations"u8);
                writer.WriteStartArray();
                foreach (VirtualEnclaveSubnetConfiguration item in SubnetConfigurations)
                {
                    writer.WriteObjectValue(item, options);
                }
                writer.WriteEndArray();
            }
            if (Optional.IsDefined(AllowSubnetCommunication))
            {
                writer.WritePropertyName("allowSubnetCommunication"u8);
                writer.WriteBooleanValue(AllowSubnetCommunication.Value);
            }
            if (options.Format != "W" && _additionalBinaryDataProperties != null)
            {
                foreach (var item in _additionalBinaryDataProperties)
                {
                    writer.WritePropertyName(item.Key);
#if NET6_0_OR_GREATER
                    writer.WriteRawValue(item.Value);
#else
                    using (JsonDocument document = JsonDocument.Parse(item.Value))
                    {
                        JsonSerializer.Serialize(writer, document.RootElement);
                    }
#endif
                }
            }
        }

        /// <param name="reader"> The JSON reader. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        EnclaveVirtualNetwork IJsonModel<EnclaveVirtualNetwork>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => JsonModelCreateCore(ref reader, options);

        /// <param name="reader"> The JSON reader. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual EnclaveVirtualNetwork JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<EnclaveVirtualNetwork>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(EnclaveVirtualNetwork)} does not support reading '{format}' format.");
            }
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            return DeserializeEnclaveVirtualNetwork(document.RootElement, options);
        }

        /// <param name="element"> The JSON element to deserialize. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        internal static EnclaveVirtualNetwork DeserializeEnclaveVirtualNetwork(JsonElement element, ModelReaderWriterOptions options)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return null;
            }
            string networkName = default;
            string networkSize = default;
            string customCidrRange = default;
            IList<VirtualEnclaveSubnetConfiguration> subnetConfigurations = default;
            bool? allowSubnetCommunication = default;
            IDictionary<string, BinaryData> additionalBinaryDataProperties = new ChangeTrackingDictionary<string, BinaryData>();
            foreach (var prop in element.EnumerateObject())
            {
                if (prop.NameEquals("networkName"u8))
                {
                    networkName = prop.Value.GetString();
                    continue;
                }
                if (prop.NameEquals("networkSize"u8))
                {
                    networkSize = prop.Value.GetString();
                    continue;
                }
                if (prop.NameEquals("customCidrRange"u8))
                {
                    customCidrRange = prop.Value.GetString();
                    continue;
                }
                if (prop.NameEquals("subnetConfigurations"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    List<VirtualEnclaveSubnetConfiguration> array = new List<VirtualEnclaveSubnetConfiguration>();
                    foreach (var item in prop.Value.EnumerateArray())
                    {
                        array.Add(VirtualEnclaveSubnetConfiguration.DeserializeVirtualEnclaveSubnetConfiguration(item, options));
                    }
                    subnetConfigurations = array;
                    continue;
                }
                if (prop.NameEquals("allowSubnetCommunication"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    allowSubnetCommunication = prop.Value.GetBoolean();
                    continue;
                }
                if (options.Format != "W")
                {
                    additionalBinaryDataProperties.Add(prop.Name, prop.Value.GetUtf8Bytes());
                }
            }
            return new EnclaveVirtualNetwork(
                networkName,
                networkSize,
                customCidrRange,
                subnetConfigurations ?? new ChangeTrackingList<VirtualEnclaveSubnetConfiguration>(),
                allowSubnetCommunication,
                additionalBinaryDataProperties);
        }
    }
}
