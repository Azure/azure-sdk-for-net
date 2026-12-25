// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Text.Json;

namespace Azure.ResourceManager.Resources
{
    public partial class ArmApplicationResource : IJsonModel<ArmApplicationData>
    {
        private static ArmApplicationData s_dataDeserializationInstance;
        private static ArmApplicationData DataDeserializationInstance => s_dataDeserializationInstance ??= new();

        void IJsonModel<ArmApplicationData>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => ((IJsonModel<ArmApplicationData>)Data).Write(writer, options);

        ArmApplicationData IJsonModel<ArmApplicationData>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => ((IJsonModel<ArmApplicationData>)DataDeserializationInstance).Create(ref reader, options);

        BinaryData IPersistableModel<ArmApplicationData>.Write(ModelReaderWriterOptions options) => ModelReaderWriter.Write<ArmApplicationData>(Data, options, AzureResourceManagerResourcesContext.Default);

        ArmApplicationData IPersistableModel<ArmApplicationData>.Create(BinaryData data, ModelReaderWriterOptions options) => ModelReaderWriter.Read<ArmApplicationData>(data, options, AzureResourceManagerResourcesContext.Default);

        string IPersistableModel<ArmApplicationData>.GetFormatFromOptions(ModelReaderWriterOptions options) => ((IPersistableModel<ArmApplicationData>)DataDeserializationInstance).GetFormatFromOptions(options);
    }
}
