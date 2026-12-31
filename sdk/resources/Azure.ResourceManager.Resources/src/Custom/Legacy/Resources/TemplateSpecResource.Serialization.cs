// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Text.Json;

namespace Azure.ResourceManager.Resources
{
    public partial class TemplateSpecResource : IJsonModel<TemplateSpecData>
    {
        private static TemplateSpecData s_dataDeserializationInstance;
        private static TemplateSpecData DataDeserializationInstance => s_dataDeserializationInstance ??= new();

        void IJsonModel<TemplateSpecData>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options) => ((IJsonModel<TemplateSpecData>)Data).Write(writer, options);

        TemplateSpecData IJsonModel<TemplateSpecData>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options) => ((IJsonModel<TemplateSpecData>)DataDeserializationInstance).Create(ref reader, options);

        BinaryData IPersistableModel<TemplateSpecData>.Write(ModelReaderWriterOptions options) => ModelReaderWriter.Write<TemplateSpecData>(Data, options, AzureResourceManagerResourcesContext.Default);

        TemplateSpecData IPersistableModel<TemplateSpecData>.Create(BinaryData data, ModelReaderWriterOptions options) => ModelReaderWriter.Read<TemplateSpecData>(data, options, AzureResourceManagerResourcesContext.Default);

        string IPersistableModel<TemplateSpecData>.GetFormatFromOptions(ModelReaderWriterOptions options) => ((IPersistableModel<TemplateSpecData>)DataDeserializationInstance).GetFormatFromOptions(options);
    }
}
