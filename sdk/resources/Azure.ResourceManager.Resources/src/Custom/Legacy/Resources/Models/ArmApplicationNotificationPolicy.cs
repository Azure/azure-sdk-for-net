// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

using System;
using System.Collections.Generic;
using System.Linq;

namespace Azure.ResourceManager.Resources.Models
{
    /// <summary> Managed application notification policy. </summary>
    internal partial class ArmApplicationNotificationPolicy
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

        /// <summary> Initializes a new instance of <see cref="ArmApplicationNotificationPolicy"/>. </summary>
        /// <param name="notificationEndpoints"> The managed application notification endpoint. </param>
        /// <exception cref="ArgumentNullException"> <paramref name="notificationEndpoints"/> is null. </exception>
        public ArmApplicationNotificationPolicy(IEnumerable<ArmApplicationNotificationEndpoint> notificationEndpoints)
        {
            Argument.AssertNotNull(notificationEndpoints, nameof(notificationEndpoints));

            NotificationEndpoints = notificationEndpoints.ToList();
        }

        /// <summary> Initializes a new instance of <see cref="ArmApplicationNotificationPolicy"/>. </summary>
        /// <param name="notificationEndpoints"> The managed application notification endpoint. </param>
        /// <param name="serializedAdditionalRawData"> Keeps track of any properties unknown to the library. </param>
        internal ArmApplicationNotificationPolicy(IList<ArmApplicationNotificationEndpoint> notificationEndpoints, IDictionary<string, BinaryData> serializedAdditionalRawData)
        {
            NotificationEndpoints = notificationEndpoints;
            _serializedAdditionalRawData = serializedAdditionalRawData;
        }

        /// <summary> Initializes a new instance of <see cref="ArmApplicationNotificationPolicy"/> for deserialization. </summary>
        internal ArmApplicationNotificationPolicy()
        {
        }

        /// <summary> The managed application notification endpoint. </summary>
        [WirePath("notificationEndpoints")]
        public IList<ArmApplicationNotificationEndpoint> NotificationEndpoints { get; }
    }
}
