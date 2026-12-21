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
    // expose BinaryData construction via FromConfigurationsData(BinaryData).
    [CodeGenSuppress("EdgeConfigTemplateVersionProperties", typeof(BinaryData))]
    [CodeGenSuppress("EdgeConfigTemplateVersionProperties", typeof(BinaryData), typeof(Nullable<WorkloadOrchestrationProvisioningState>), typeof(IDictionary<string, BinaryData>))]
    public partial class EdgeConfigTemplateVersionProperties
    {
        // Preserve GA JSON-null writes when deserialization omits this required value.
        // https://github.com/Azure/azure-sdk-for-net/issues/65812
        internal EdgeConfigTemplateVersionProperties(BinaryData configurationsData, WorkloadOrchestrationProvisioningState? provisioningState, IDictionary<string, BinaryData> additionalBinaryDataProperties)
        {
            ConfigurationsData = configurationsData ?? BinaryData.FromString("null");
            ProvisioningState = provisioningState;
            _additionalBinaryDataProperties = additionalBinaryDataProperties;
        }

        /// <summary> Initializes a new instance of <see cref="EdgeConfigTemplateVersionProperties"/>. </summary>
        /// <param name="configurations"> Configuration values. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="configurations"/> is null. </exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This constructor is obsolete and will be removed in a future version. Please use FromConfigurationsData(BinaryData) instead.", false)]
        public EdgeConfigTemplateVersionProperties(string configurations)
        {
            Argument.AssertNotNull(configurations, nameof(configurations));

            ConfigurationsData = BinaryDataStringShim.FromString(configurations);
        }

        /// <summary> Creates a new instance of <see cref="EdgeConfigTemplateVersionProperties"/> from configuration data. </summary>
        /// <param name="configurationsData"> Configuration values. </param>
        /// <returns> A new <see cref="EdgeConfigTemplateVersionProperties"/> instance. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="configurationsData"/> is null. </exception>
        public static EdgeConfigTemplateVersionProperties FromConfigurationsData(BinaryData configurationsData)
        {
            Argument.AssertNotNull(configurationsData, nameof(configurationsData));

            return new EdgeConfigTemplateVersionProperties(configurationsData, provisioningState: default, additionalBinaryDataProperties: default);
        }

        /// <summary> Configuration values. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This property is obsolete and will be removed in a future version. Please use ConfigurationsData instead.", false)]
        public string Configurations
        {
            get => BinaryDataStringShim.ToString(ConfigurationsData);
            set => ConfigurationsData = BinaryDataStringShim.FromRequiredString(value);
        }
    }
}
