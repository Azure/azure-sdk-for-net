// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Azure.ResourceManager.WorkloadOrchestration.Models
{
    // Preserve GA 1.0.1 string constructor and property after configurations changed to string | Record<unknown> (ConfigurationsData) in 2026-05-01-preview.
    public partial class EdgeSolutionTemplateVersionProperties
    {
        /// <summary> Initializes a new instance of <see cref="EdgeSolutionTemplateVersionProperties"/>. </summary>
        /// <param name="configurations"> Config expressions for this solution version. </param>
        /// <param name="specification"> App components spec. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="configurations"/> or <paramref name="specification"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This constructor is obsolete and will be removed in a future version. Please use EdgeSolutionTemplateVersionProperties(IDictionary<string, BinaryData>) and set ConfigurationsData instead.", false)]
        public EdgeSolutionTemplateVersionProperties(string configurations, IDictionary<string, BinaryData> specification) : this(specification)
        {
            Argument.AssertNotNull(configurations, nameof(configurations));

            ConfigurationsData = BinaryDataStringShim.FromString(configurations);
        }

        /// <summary> Config expressions for this solution version. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use ConfigurationsData instead.", false)]
        public string Configurations
        {
            get => BinaryDataStringShim.ToString(ConfigurationsData);
            set => ConfigurationsData = BinaryDataStringShim.FromString(value);
        }
    }
}
