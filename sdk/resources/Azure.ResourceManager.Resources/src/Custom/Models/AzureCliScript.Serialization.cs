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
    public partial class AzureCliScript
    {
        /// <summary> Initializes a new instance of <see cref="AzureCliScript"/>. </summary>
        /// <param name="location"> The location of the ACI and the storage account for the deployment script. </param>
        /// <param name="retentionInterval"> The time the service retains the script resource. </param>
        /// <param name="azCliVersion"> The Azure CLI module version. </param>
        public AzureCliScript(AzureLocation location, TimeSpan retentionInterval, string azCliVersion) : base(location, ScriptType.AzureCLI)
        {
            Argument.AssertNotNull(azCliVersion, nameof(azCliVersion));
            Properties = new AzureCliScriptProperties(retentionInterval, azCliVersion);
        }

        /// <inheritdoc/>
        protected override ResourceData JsonModelCreateCore(ref Utf8JsonReader reader, ModelReaderWriterOptions options)
        {
            ValidateReadFormat(options);
            using JsonDocument document = JsonDocument.ParseValue(ref reader);
            return DeserializeAzureCliScript(document.RootElement, options)?.ReadTrackedProperties<AzureCliScript>(document.RootElement);
        }

        /// <inheritdoc/>
        protected override ResourceData PersistableModelCreateCore(BinaryData data, ModelReaderWriterOptions options)
        {
            ValidateReadFormat(options);
            using JsonDocument document = JsonDocument.Parse(data, ModelSerializationExtensions.JsonDocumentOptions);
            return DeserializeAzureCliScript(document.RootElement, options)?.ReadTrackedProperties<AzureCliScript>(document.RootElement);
        }

        private static void ValidateReadFormat(ModelReaderWriterOptions options)
        {
            if (options.Format != "W" && options.Format != "J")
                throw new FormatException($"The model {nameof(AzureCliScript)} does not support reading '{options.Format}' format.");
        }
    }
}
