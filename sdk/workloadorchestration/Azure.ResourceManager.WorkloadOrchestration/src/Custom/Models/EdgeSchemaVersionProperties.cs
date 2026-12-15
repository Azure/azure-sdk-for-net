// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ComponentModel;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Preserve GA 1.0.1 string constructor and property after value changed to string | Record<unknown> (ValueData) in 2026-05-01-preview.
    public partial class EdgeSchemaVersionProperties
    {
        /// <summary> Initializes a new instance of <see cref="EdgeSchemaVersionProperties"/>. </summary>
        /// <param name="value"> Value of schema version. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="value"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This constructor is obsolete and will be removed in a future version. Please use EdgeSchemaVersionProperties(BinaryData) instead.", false)]
        public EdgeSchemaVersionProperties(string value)
        {
            Argument.AssertNotNull(value, nameof(value));

            ValueData = BinaryDataStringShim.FromString(value);
        }

        /// <summary> Value of schema version. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use ValueData instead.", false)]
        public string Value
        {
            get => BinaryDataStringShim.ToString(ValueData);
            set => ValueData = BinaryDataStringShim.FromString(value);
        }
    }
}
