// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.IotHub.Models
{
    public partial class RoutingEventStreamProperties
    {
        /// <summary> The url of the underlying event hub namespace of the event stream endpoint. It must include the protocol sb://. </summary>
        // Version 1.2.0 exposed this value as string; retain that type while future clients use Uri.
        [CodeGenMember("EndpointUri")]
        public string EndpointUri { get; set; }

        /// <summary> The unique GUID of the target Microsoft Fabric workspace for the event stream endpoint. </summary>
        // Version 1.2.0 exposed this value as string; retain that type while future clients use Guid.
        [CodeGenMember("WorkspaceId")]
        public string WorkspaceId { get; set; }

        /// <summary> The unique GUID of the target event stream under the workspace. </summary>
        // Version 1.2.0 exposed this value as string; retain that type while future clients use Guid.
        [CodeGenMember("EventStreamId")]
        public string EventStreamId { get; set; }

        /// <summary> The unique GUID of the custom source for the event stream. </summary>
        // Version 1.2.0 exposed this value as string; retain that type while future clients use Guid.
        [CodeGenMember("SourceId")]
        public string SourceId { get; set; }
    }
}
