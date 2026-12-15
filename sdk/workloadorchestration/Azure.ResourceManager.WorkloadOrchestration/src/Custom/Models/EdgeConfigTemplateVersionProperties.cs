// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ComponentModel;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Preserve GA 1.0.1 string constructor and property after configurations changed to string | Record<unknown> (ConfigurationsData) in 2026-05-01-preview.
    public partial class EdgeConfigTemplateVersionProperties
    {
        /// <summary> Initializes a new instance of <see cref="EdgeConfigTemplateVersionProperties"/>. </summary>
        /// <param name="configurations"> Configuration values. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="configurations"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This constructor is obsolete and will be removed in a future version. Please use EdgeConfigTemplateVersionProperties(BinaryData) instead.", false)]
        public EdgeConfigTemplateVersionProperties(string configurations)
        {
            Argument.AssertNotNull(configurations, nameof(configurations));

            ConfigurationsData = BinaryDataStringShim.FromString(configurations);
        }

        /// <summary> Configuration values. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use ConfigurationsData instead.", false)]
        public string Configurations
        {
            get => BinaryDataStringShim.ToString(ConfigurationsData);
            set => ConfigurationsData = BinaryDataStringShim.FromString(value);
        }
    }
}
