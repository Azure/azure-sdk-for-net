// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.ClientModel.Primitives;
using System.ComponentModel;
using System.Text.Json;

namespace Azure.ResourceManager.Maps.Models
{
    // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
    // Preserves the GA 1.1.0 MapsCreatorProperties type as obsolete so existing callers remain binary- and source-compatible.
    /// <summary> Creator resource properties. </summary>
    [Obsolete("This type is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class MapsCreatorProperties : IJsonModel<MapsCreatorProperties>, IPersistableModel<MapsCreatorProperties>
    {
        /// <summary> Initializes a new instance of <see cref="MapsCreatorProperties"/>. </summary>
        /// <param name="storageUnits"> The storage units to be allocated. Integer values from 1 to 100, inclusive. </param>
        public MapsCreatorProperties(int storageUnits)
        {
            StorageUnits = storageUnits;
        }

        /// <summary> Initializes a new instance of <see cref="MapsCreatorProperties"/>. </summary>
        internal MapsCreatorProperties(string provisioningState, int storageUnits)
        {
            ProvisioningState = provisioningState;
            StorageUnits = storageUnits;
        }

        /// <summary> The state of the resource provisioning, terminal states: Succeeded, Failed, Canceled. </summary>
        public string ProvisioningState { get; }

        /// <summary> The storage units to be allocated. Integer values from 1 to 100, inclusive. </summary>
        public int StorageUnits { get; set; }

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorProperties IJsonModel<MapsCreatorProperties>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        void IJsonModel<MapsCreatorProperties>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorProperties IPersistableModel<MapsCreatorProperties>.Create(BinaryData data, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        string IPersistableModel<MapsCreatorProperties>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        BinaryData IPersistableModel<MapsCreatorProperties>.Write(ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");
    }
}
