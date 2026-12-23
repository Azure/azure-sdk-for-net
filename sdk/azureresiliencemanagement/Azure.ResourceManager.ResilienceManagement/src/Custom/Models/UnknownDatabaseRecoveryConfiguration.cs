// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905.
    // Proxy type backing abstract DatabaseRecoveryConfiguration for ModelReaderWriter and unknown database discriminators.
    // Remove with the abstract-base workaround after a generator upgrade supplies the database unknown-model proxy.
    internal partial class UnknownDatabaseRecoveryConfiguration : DatabaseRecoveryConfiguration, IJsonModel<DatabaseRecoveryConfiguration>
    {
        internal UnknownDatabaseRecoveryConfiguration()
        {
        }

        internal UnknownDatabaseRecoveryConfiguration(
            WorkloadType workloadType,
            IDictionary<string, BinaryData> additionalBinaryDataProperties,
            RecoveryType? recoveryType,
            string targetNamePrefix,
            string targetDirectoryForFileRestore,
            ResourceIdentifier targetVirtualMachineId,
            ResourceIdentifier targetVaultId,
            DatabaseOverwriteOption? overwriteOption,
            string instanceName)
            : base(
                workloadType != default ? workloadType : "unknown",
                additionalBinaryDataProperties,
                recoveryType,
                targetNamePrefix,
                targetDirectoryForFileRestore,
                targetVirtualMachineId,
                targetVaultId,
                overwriteOption,
                instanceName)
        {
        }

        protected override WorkloadConfiguration PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<DatabaseRecoveryConfiguration>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    using (JsonDocument document = JsonDocument.Parse(data, ModelSerializationExtensions.JsonDocumentOptions))
                    {
                        return DeserializeDatabaseRecoveryConfiguration(document.RootElement, options);
                    }
                default:
                    throw new FormatException($"The model {nameof(DatabaseRecoveryConfiguration)} does not support reading '{options.Format}' format.");
            }
        }

        protected override BinaryData PersistableModelWriteCore(ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<DatabaseRecoveryConfiguration>)this).GetFormatFromOptions(options) : options.Format;
            switch (format)
            {
                case "J":
                    return ModelReaderWriter.Write(this, options, AzureResourceManagerResilienceManagementContext.Default);
                default:
                    throw new FormatException($"The model {nameof(DatabaseRecoveryConfiguration)} does not support writing '{options.Format}' format.");
            }
        }

        BinaryData IPersistableModel<DatabaseRecoveryConfiguration>.Write(ModelReaderWriterOptions options) => PersistableModelWriteCore(options);

        DatabaseRecoveryConfiguration IPersistableModel<DatabaseRecoveryConfiguration>.Create(BinaryData data, ModelReaderWriterOptions options) => (DatabaseRecoveryConfiguration)PersistableModelCreateCore(data, options);

        string IPersistableModel<DatabaseRecoveryConfiguration>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        void IJsonModel<DatabaseRecoveryConfiguration>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            writer.WriteStartObject();
            JsonModelWriteCore(writer, options);
            writer.WriteEndObject();
        }

        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<DatabaseRecoveryConfiguration>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(DatabaseRecoveryConfiguration)} does not support writing '{format}' format.");
            }
            base.JsonModelWriteCore(writer, options);
        }

        DatabaseRecoveryConfiguration IJsonModel<DatabaseRecoveryConfiguration>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => (DatabaseRecoveryConfiguration)JsonModelCreateCore(ref reader, options);

        protected override WorkloadConfiguration JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<DatabaseRecoveryConfiguration>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(DatabaseRecoveryConfiguration)} does not support reading '{format}' format.");
            }
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            return DeserializeDatabaseRecoveryConfiguration(document.RootElement, options);
        }

        internal static UnknownDatabaseRecoveryConfiguration DeserializeUnknownDatabaseRecoveryConfiguration(JsonElement element, ModelReaderWriterOptions options)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return null;
            }
            WorkloadType workloadType = default;
            IDictionary<string, BinaryData> additionalBinaryDataProperties = new ChangeTrackingDictionary<string, BinaryData>();
            RecoveryType? recoveryType = default;
            string targetNamePrefix = default;
            string targetDirectoryForFileRestore = default;
            ResourceIdentifier targetVirtualMachineId = default;
            ResourceIdentifier targetVaultId = default;
            DatabaseOverwriteOption? overwriteOption = default;
            string instanceName = default;
            foreach (var prop in element.EnumerateObject())
            {
                if (prop.NameEquals("workloadType"u8))
                {
                    workloadType = new WorkloadType(prop.Value.GetString());
                    continue;
                }
                if (prop.NameEquals("recoveryType"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    recoveryType = new RecoveryType(prop.Value.GetString());
                    continue;
                }
                if (prop.NameEquals("targetNamePrefix"u8))
                {
                    targetNamePrefix = prop.Value.GetString();
                    continue;
                }
                if (prop.NameEquals("targetDirectoryForFileRestore"u8))
                {
                    targetDirectoryForFileRestore = prop.Value.GetString();
                    continue;
                }
                if (prop.NameEquals("targetVirtualMachineId"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    targetVirtualMachineId = new ResourceIdentifier(prop.Value.GetString());
                    continue;
                }
                if (prop.NameEquals("targetVaultId"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    targetVaultId = new ResourceIdentifier(prop.Value.GetString());
                    continue;
                }
                if (prop.NameEquals("overwriteOption"u8))
                {
                    if (prop.Value.ValueKind == JsonValueKind.Null)
                    {
                        continue;
                    }
                    overwriteOption = new DatabaseOverwriteOption(prop.Value.GetInt32());
                    continue;
                }
                if (prop.NameEquals("instanceName"u8))
                {
                    instanceName = prop.Value.GetString();
                    continue;
                }
                if (options.Format != "W")
                {
                    additionalBinaryDataProperties.Add(prop.Name, prop.Value.GetUtf8Bytes());
                }
            }
            return new UnknownDatabaseRecoveryConfiguration(
                workloadType,
                additionalBinaryDataProperties,
                recoveryType,
                targetNamePrefix,
                targetDirectoryForFileRestore,
                targetVirtualMachineId,
                targetVaultId,
                overwriteOption,
                instanceName);
        }
    }
}
