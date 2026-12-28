// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.ComponentModel;

namespace Azure.ResourceManager.Confluent.Models
{
    /// <summary>
    /// Backward-compatible shim for the SCEnvironmentRecord type that existed in v1.2.1.
    /// In the new SDK, environment records are modeled as ARM resources (see <see cref="SCEnvironmentRecordData"/>).
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class SCEnvironmentRecord : IJsonModel<SCEnvironmentRecord>, IPersistableModel<SCEnvironmentRecord>
    {
        private readonly IDictionary<string, BinaryData> _serializedAdditionalRawData;

        internal SCEnvironmentRecord()
        {
        }

        internal SCEnvironmentRecord(string kind, string id, string name, SCMetadataEntity metadata, IDictionary<string, BinaryData> serializedAdditionalRawData = null)
        {
            Kind = kind;
            Id = id;
            Name = name;
            Metadata = metadata;
            _serializedAdditionalRawData = serializedAdditionalRawData;
        }

        /// <summary> Environment id. </summary>
        public string Id { get; }

        /// <summary> Type of environment. </summary>
        public string Kind { get; }

        /// <summary> Metadata of the record. </summary>
        public SCMetadataEntity Metadata { get; }

        /// <summary> Display name of the environment. </summary>
        public string Name { get; }

        internal static SCEnvironmentRecord FromData(SCEnvironmentRecordData data)
        {
            if (data == null)
            {
                return null;
            }
            return new SCEnvironmentRecord(
                data.Kind,
                data.Id?.ToString(),
                data.Name,
                data.Metadata);
        }
    }
}
