// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Resources.Models
{
    // The published model uses ResourceData, so the generator cannot inherit location and tags.
    [CodeGenSuppress(".ctor", typeof(TimeSpan), typeof(string))]
    [CodeGenSuppress("JsonModelCreateCore", typeof(Utf8JsonReader), typeof(ModelReaderWriterOptions))]
    [CodeGenSuppress("PersistableModelCreateCore", typeof(BinaryData), typeof(ModelReaderWriterOptions))]
    public partial class AzurePowerShellScript
    {
        /// <summary> Initializes a new instance of <see cref="AzurePowerShellScript"/>. </summary>
        /// <param name="location"> The location of the ACI and the storage account for the deployment script. </param>
        /// <param name="retentionInterval"> The time the service retains the script resource. </param>
        /// <param name="azPowerShellVersion"> The Azure PowerShell module version. </param>
        public AzurePowerShellScript(AzureLocation location, TimeSpan retentionInterval, string azPowerShellVersion) : base(location, ScriptType.AzurePowerShell)
        {
            Argument.AssertNotNull(azPowerShellVersion, nameof(azPowerShellVersion));
            Properties = new AzurePowerShellScriptProperties(retentionInterval, azPowerShellVersion);
        }

        /// <inheritdoc/>
        protected override ResourceData JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            ValidateReadFormat(options);
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            return DeserializeAzurePowerShellScript(document.RootElement, options)?.ReadTrackedProperties<AzurePowerShellScript>(document.RootElement);
        }

        /// <inheritdoc/>
        protected override ResourceData PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options)
        {
            ValidateReadFormat(options);
            using JsonDocument document = JsonDocument.Parse(data, ModelSerializationExtensions.JsonDocumentOptions);
            return DeserializeAzurePowerShellScript(document.RootElement, options)?.ReadTrackedProperties<AzurePowerShellScript>(document.RootElement);
        }

        private static void ValidateReadFormat(ModelReaderWriterOptions options)
        {
            if (options.Format != "W" && options.Format != "J")
                throw new FormatException($"The model {nameof(AzurePowerShellScript)} does not support reading '{options.Format}' format.");
        }
    }
}
