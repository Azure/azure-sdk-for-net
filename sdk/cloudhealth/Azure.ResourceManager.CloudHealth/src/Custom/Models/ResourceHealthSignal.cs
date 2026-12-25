// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.CloudHealth.Models
{
    [CodeGenSerialization(nameof(Configuration), SerializationValueHook = nameof(SerializeConfiguration))]
    public partial class ResourceHealthSignal
    {
        // Preserve the GA Enabled API and literal while the current wire contract uses configuration: Automatic.
        /// <summary> Gets or sets whether to automatically add the Azure Resource Health signal. </summary>
        public ResourceHealthAvailabilityStateSignalBehavior? Enabled
        {
            get => Configuration == ResourceHealthAvailabilityStateSignalBehavior.Automatic
                ? ResourceHealthAvailabilityStateSignalBehavior.Enabled
                : Configuration;
            set => Configuration = ToConfiguration(value);
        }

        private static ResourceHealthAvailabilityStateSignalBehavior? ToConfiguration(ResourceHealthAvailabilityStateSignalBehavior? value)
            => value == ResourceHealthAvailabilityStateSignalBehavior.Enabled
                ? ResourceHealthAvailabilityStateSignalBehavior.Automatic
                : value;

        private void SerializeConfiguration(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => writer.WriteStringValue(ToConfiguration(Configuration).Value.ToString());
    }
}
