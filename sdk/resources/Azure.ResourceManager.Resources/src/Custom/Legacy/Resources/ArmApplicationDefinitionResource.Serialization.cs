// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Text.Json;

namespace Azure.ResourceManager.Resources
{
    public partial class ArmApplicationDefinitionResource : IJsonModel<ArmApplicationDefinitionData>
    {
        private static ArmApplicationDefinitionData s_dataDeserializationInstance;
        private static ArmApplicationDefinitionData DataDeserializationInstance => s_dataDeserializationInstance ??= new();

        void IJsonModel<ArmApplicationDefinitionData>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => ((IJsonModel<ArmApplicationDefinitionData>)Data).Write(writer, options);

        ArmApplicationDefinitionData IJsonModel<ArmApplicationDefinitionData>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => ((IJsonModel<ArmApplicationDefinitionData>)DataDeserializationInstance).Create(ref reader, options);

        BinaryData IPersistableModel<ArmApplicationDefinitionData>.Write(ModelReaderWriterOptions options) => ModelReaderWriter.Write<ArmApplicationDefinitionData>(Data, options, AzureResourceManagerResourcesContext.Default);

        ArmApplicationDefinitionData IPersistableModel<ArmApplicationDefinitionData>.Create(BinaryData data, ModelReaderWriterOptions options) => ModelReaderWriter.Read<ArmApplicationDefinitionData>(data, options, AzureResourceManagerResourcesContext.Default);

        string IPersistableModel<ArmApplicationDefinitionData>.GetFormatFromOptions(ModelReaderWriterOptions options) => ((IPersistableModel<ArmApplicationDefinitionData>)DataDeserializationInstance).GetFormatFromOptions(options);
    }
}
