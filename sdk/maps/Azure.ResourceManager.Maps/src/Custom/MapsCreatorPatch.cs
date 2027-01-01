// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;

namespace Azure.ResourceManager.Maps.Models
{
    // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
    // Preserves the GA 1.1.0 MapsCreatorPatch type as obsolete so existing callers remain binary- and source-compatible.
    /// <summary> Parameters used to update an existing Creator resource. </summary>
    [Obsolete("This type is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class MapsCreatorPatch : IJsonModel<MapsCreatorPatch>, IPersistableModel<MapsCreatorPatch>
    {
        /// <summary> Initializes a new instance of <see cref="MapsCreatorPatch"/>. </summary>
        public MapsCreatorPatch()
        {
            Tags = new ChangeTrackingDictionary<string, string>();
        }

        /// <summary> Initializes a new instance of <see cref="MapsCreatorPatch"/>. </summary>
        internal MapsCreatorPatch(IDictionary<string, string> tags, string provisioningState, int? storageUnits)
        {
            Tags = tags;
            ProvisioningState = provisioningState;
            StorageUnits = storageUnits;
        }

        /// <summary> Gets or sets a list of key value pairs that describe the resource. These tags can be used in viewing and grouping this resource across resource groups. </summary>
        public IDictionary<string, string> Tags { get; }

        /// <summary> The state of the resource provisioning, terminal states: Succeeded, Failed, Canceled. </summary>
        public string ProvisioningState { get; }

        /// <summary> The storage units to be allocated. Integer values from 1 to 100, inclusive. </summary>
        public int? StorageUnits { get; set; }

        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The client options for reading and writing models. </param>
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorPatch IJsonModel<MapsCreatorPatch>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        void IJsonModel<MapsCreatorPatch>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorPatch IPersistableModel<MapsCreatorPatch>.Create(BinaryData data, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        string IPersistableModel<MapsCreatorPatch>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        BinaryData IPersistableModel<MapsCreatorPatch>.Write(ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");
    }
}
