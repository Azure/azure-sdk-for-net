// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using Azure.Provisioning;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Provisioning.IotHub
{
    public partial class RoutingEventStreamProperties
    {
        private BicepValue<string> _name;
        private BicepValue<Uri> _endpointUri;

        // Preserve the service constraints that the provisioning emitter does not currently carry into generated property documentation.
        /// <summary> The name that identifies this endpoint. The name can only include alphanumeric characters, periods, underscores, and hyphens, and has a maximum length of 64 characters. The following names are reserved: events, fileNotifications, $default. Endpoint names must be unique across endpoint types. </summary>
        [CodeGenMember("Name")]
        public BicepValue<string> Name
        {
            get
            {
                Initialize();
                return _name;
            }
            set
            {
                Initialize();
                _name.Assign(value);
            }
        }

        // Preserve the service protocol requirement that the provisioning emitter does not currently carry into generated property documentation.
        /// <summary> The URI of the underlying Event Hubs namespace for the Event Stream endpoint. It must use the sb:// protocol. </summary>
        [CodeGenMember("EndpointUri")]
        public BicepValue<Uri> EndpointUri
        {
            get
            {
                Initialize();
                return _endpointUri;
            }
            set
            {
                Initialize();
                _endpointUri.Assign(value);
            }
        }

        partial void DefineAdditionalProperties()
        {
            _name = DefineProperty<string>(nameof(Name), new string[] { "name" }, isRequired: true);
            _endpointUri = DefineProperty<Uri>(nameof(EndpointUri), new string[] { "endpointUri" }, isRequired: true);
        }
    }
}
