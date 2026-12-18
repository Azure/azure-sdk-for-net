// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#pragma warning disable CS0618

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Maps.Models;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.Maps
{
    // Backward compat: Azure Maps Creator was retired on September 30, 2025 and removed in API version 2026-12-01.
    // Preserves the GA 1.1.0 MapsCreatorData type as obsolete so existing callers remain binary- and source-compatible.
    /// <summary>
    /// A class representing the MapsCreator data model.
    /// An Azure resource which represents Maps Creator product and provides ability to manage private location data.
    /// </summary>
    [Obsolete("This type is obsolete and will be removed in a future version. Azure Maps Creator was retired on September 30, 2025.", false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class MapsCreatorData : TrackedResourceData, IJsonModel<MapsCreatorData>, IPersistableModel<MapsCreatorData>
    {
        /// <summary> Initializes a new instance of <see cref="MapsCreatorData"/>. </summary>
        /// <param name="location"> The location. </param>
        /// <param name="properties"> The Creator resource properties. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="properties"/> is null. </exception>
        public MapsCreatorData(AzureLocation location, MapsCreatorProperties properties) : base(location)
        {
            Argument.AssertNotNull(properties, nameof(properties));

            Properties = properties;
        }

        /// <summary> Initializes a new instance of <see cref="MapsCreatorData"/>. </summary>
        internal MapsCreatorData(ResourceIdentifier id, string name, ResourceType resourceType, SystemData systemData, IDictionary<string, string> tags, AzureLocation location, MapsCreatorProperties properties)
            : base(id, name, resourceType, systemData, tags, location)
        {
            Properties = properties;
        }

        /// <summary> The Creator resource properties. </summary>
        public MapsCreatorProperties Properties { get; set; }

        /// <inheritdoc />
        protected override void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorData IJsonModel<MapsCreatorData>.Create(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        void IJsonModel<MapsCreatorData>.Write(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        MapsCreatorData IPersistableModel<MapsCreatorData>.Create(BinaryData data, ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");

        string IPersistableModel<MapsCreatorData>.GetFormatFromOptions(ModelReaderWriterOptions options) => "J";

        BinaryData IPersistableModel<MapsCreatorData>.Write(ModelReaderWriterOptions options)
            => throw new NotSupportedException("Azure Maps Creator was retired on September 30, 2025.");
    }
}
