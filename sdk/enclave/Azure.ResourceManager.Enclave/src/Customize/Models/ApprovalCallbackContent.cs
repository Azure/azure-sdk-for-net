// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Enclave.Models
{
    [CodeGenSuppress("JsonModelWriteCore", typeof(Utf8JsonWriter), typeof(ModelReaderWriterOptions))]
    public partial class ApprovalCallbackContent
    {
        // All-version generation restores the resourceId required by older previews,
        // but the GA constructor and wire contract do not require that property.
        /// <summary> Initializes a new instance of <see cref="ApprovalCallbackContent"/>. </summary>
        /// <param name="resourceRequestAction"> Resource request action indicating the action to perform. </param>
        /// <param name="approvalStatus"> Approval status indicating 'Approved' or 'Rejected'. </param>
        public ApprovalCallbackContent(VirtualEnclaveApprovalCallbackResourceAction resourceRequestAction, ApprovalCallbackRequestApprovalStatus approvalStatus)
            : this(default, resourceRequestAction, approvalStatus, default, default)
        {
        }

        /// <summary> Writes the JSON representation of the model. </summary>
        /// <param name="writer"> The JSON writer. </param>
        /// <param name="options"> The serialization options. </param>
        protected virtual void JsonModelWriteCore(Utf8JsonWriter writer, ModelReaderWriterOptions options)
        {
            string format = options.Format == "W" ? ((IPersistableModel<ApprovalCallbackContent>)this).GetFormatFromOptions(options) : options.Format;
            if (format != "J")
            {
                throw new FormatException($"The model {nameof(ApprovalCallbackContent)} does not support writing '{format}' format.");
            }

            if (ResourceId != null)
            {
                writer.WritePropertyName("resourceId");
                writer.WriteStringValue(ResourceId);
            }
            writer.WritePropertyName("resourceRequestAction");
            writer.WriteStringValue(ResourceRequestAction.ToString());
            writer.WritePropertyName("approvalStatus");
            writer.WriteStringValue(ApprovalStatus.ToString());
            if (Optional.IsDefined(ApprovalCallbackPayload))
            {
                writer.WritePropertyName("approvalCallbackPayload");
                writer.WriteStringValue(ApprovalCallbackPayload);
            }
            if (options.Format != "W" && _additionalBinaryDataProperties != null)
            {
                foreach (var item in _additionalBinaryDataProperties)
                {
                    writer.WritePropertyName(item.Key);
                    using JsonDocument document = JsonDocument.Parse(item.Value);
                    document.RootElement.WriteTo(writer);
                }
            }
        }
    }
}
