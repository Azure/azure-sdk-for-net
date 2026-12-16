// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Compute.BulkActions.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Compute.BulkActions
{
    [CodeGenSerialization(nameof(Identity), SerializationValueHook = nameof(WriteIdentity))]
    [CodeGenSuppress("ToRequestContent", typeof(LocationBasedBulkCreateData))]
    public partial class LocationBasedBulkCreateData
    {
        internal static RequestContent ToRequestContent(LocationBasedBulkCreateData data)
        {
            if (data is null)
            {
                return null;
            }

            BulkCreateProfileValidation.Validate(data.Properties?.ComputeProfile?.VirtualMachineProfile, "Properties.ComputeProfile.VirtualMachineProfile");
            return RequestContent.Create(data, ModelSerializationExtensions.WireOptions);
        }

        private void WriteIdentity(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => BulkCreateIdentitySerialization.Write(writer, Identity, options);
    }
}
