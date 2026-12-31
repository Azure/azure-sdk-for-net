// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

using System;
using System.Collections.Generic;

namespace Azure.ResourceManager.Resources.Models
{
    /// <summary> The appliance package support URLs. </summary>
    public partial class ArmApplicationPackageSupportUris
    {
        /// <summary>
        /// Keeps track of any properties unknown to the library.
        /// <para>
        /// To assign an object to the value of this property use <see cref="BinaryData.FromObjectAsJson{T}(T, System.Text.Json.JsonSerializerOptions?)"/>.
        /// </para>
        /// <para>
        /// To assign an already formatted json string to this property use <see cref="BinaryData.FromString(string)"/>.
        /// </para>
        /// <para>
        /// Examples:
        /// <list type="bullet">
        /// <item>
        /// <term>BinaryData.FromObjectAsJson("foo")</term>
        /// <description>Creates a payload of "foo".</description>
        /// </item>
        /// <item>
        /// <term>BinaryData.FromString("\"foo\"")</term>
        /// <description>Creates a payload of "foo".</description>
        /// </item>
        /// <item>
        /// <term>BinaryData.FromObjectAsJson(new { key = "value" })</term>
        /// <description>Creates a payload of { "key": "value" }.</description>
        /// </item>
        /// <item>
        /// <term>BinaryData.FromString("{\"key\": \"value\"}")</term>
        /// <description>Creates a payload of { "key": "value" }.</description>
        /// </item>
        /// </list>
        /// </para>
        /// </summary>
        private IDictionary<string, BinaryData> _serializedAdditionalRawData;

        /// <summary> Initializes a new instance of <see cref="ArmApplicationPackageSupportUris"/>. </summary>
        internal ArmApplicationPackageSupportUris()
        {
        }

        /// <summary> Initializes a new instance of <see cref="ArmApplicationPackageSupportUris"/>. </summary>
        /// <param name="azurePublicCloudUri"> The public azure support URL. </param>
        /// <param name="azureGovernmentUri"> The government cloud support URL. </param>
        /// <param name="serializedAdditionalRawData"> Keeps track of any properties unknown to the library. </param>
        internal ArmApplicationPackageSupportUris(Uri azurePublicCloudUri, Uri azureGovernmentUri, IDictionary<string, BinaryData> serializedAdditionalRawData)
        {
            AzurePublicCloudUri = azurePublicCloudUri;
            AzureGovernmentUri = azureGovernmentUri;
            _serializedAdditionalRawData = serializedAdditionalRawData;
        }

        /// <summary> The public azure support URL. </summary>
        [WirePath("publicAzure")]
        public Uri AzurePublicCloudUri { get; }
        /// <summary> The government cloud support URL. </summary>
        [WirePath("governmentCloud")]
        public Uri AzureGovernmentUri { get; }
    }
}
