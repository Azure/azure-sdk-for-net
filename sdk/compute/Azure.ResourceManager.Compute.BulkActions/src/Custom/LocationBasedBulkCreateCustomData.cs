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
    [CodeGenSuppress("ToRequestContent", typeof(LocationBasedBulkCreateCustomData))]
    public partial class LocationBasedBulkCreateCustomData
    {
        internal static RequestContent ToRequestContent(LocationBasedBulkCreateCustomData data)
        {
            if (data is null)
            {
                return null;
            }

            BulkCreateProfileValidation.Validate(data.Properties?.ComputeProfile?.VirtualMachineProfile, "Properties.ComputeProfile.VirtualMachineProfile");
            var overrides = data.Properties?.OverridesProfile?.Overrides;
            if (overrides is not null)
            {
                for (int i = 0; i < overrides.Count; i++)
                {
                    BulkCreateProfileValidation.Validate(overrides[i]?.VirtualMachineProfile, $"Properties.OverridesProfile.Overrides[{i}].VirtualMachineProfile");
                }
            }
            return RequestContent.Create(data, ModelSerializationExtensions.WireOptions);
        }

        private void WriteIdentity(Utf8JsonWriter writer, ModelReaderWriterOptions options)
            => BulkCreateIdentitySerialization.Write(writer, Identity, options);
    }
}
