// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Suppress the colliding generated (BinaryData) constructor so GA 1.0.1 (string) calls including null remain unambiguous;
    // expose BinaryData construction via FromValueData(BinaryData).
    [CodeGenSuppress("EdgeSchemaVersionProperties", typeof(BinaryData))]
    [CodeGenSuppress("EdgeSchemaVersionProperties", typeof(BinaryData), typeof(Nullable<WorkloadOrchestrationProvisioningState>), typeof(IDictionary<string, BinaryData>))]
    public partial class EdgeSchemaVersionProperties
    {
        // Preserve GA JSON-null writes when deserialization omits this required value.
        // https://github.com/Azure/azure-sdk-for-net/issues/65812
        internal EdgeSchemaVersionProperties(BinaryData valueData, WorkloadOrchestrationProvisioningState? provisioningState, IDictionary<string, BinaryData> additionalBinaryDataProperties)
        {
            ValueData = valueData ?? BinaryData.FromString("null");
            ProvisioningState = provisioningState;
            _additionalBinaryDataProperties = additionalBinaryDataProperties;
        }

        /// <summary> Initializes a new instance of <see cref="EdgeSchemaVersionProperties"/>. </summary>
        /// <param name="value"> Value of schema version. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="value"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This constructor is obsolete and will be removed in a future version. Please use FromValueData(BinaryData) instead.", false)]
        public EdgeSchemaVersionProperties(string value)
        {
            Argument.AssertNotNull(value, nameof(value));

            ValueData = BinaryDataStringShim.FromString(value);
        }

        /// <summary> Creates a new instance of <see cref="EdgeSchemaVersionProperties"/> from schema value data. </summary>
        /// <param name="valueData"> Value of schema version. </param>
        /// <returns> A new <see cref="EdgeSchemaVersionProperties"/> instance. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="valueData"/> is null. </exception>
        public static EdgeSchemaVersionProperties FromValueData(BinaryData valueData)
        {
            Argument.AssertNotNull(valueData, nameof(valueData));

            return new EdgeSchemaVersionProperties(valueData, provisioningState: default, additionalBinaryDataProperties: default);
        }

        /// <summary> Value of schema version. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use ValueData instead.", false)]
        public string Value
        {
            get => BinaryDataStringShim.ToString(ValueData);
            set => ValueData = BinaryDataStringShim.FromRequiredString(value);
        }
    }
}
