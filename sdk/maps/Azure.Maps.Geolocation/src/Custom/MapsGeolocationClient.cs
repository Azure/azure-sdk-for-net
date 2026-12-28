// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core.Pipeline;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Maps._Geolocation
{
    // The public client handles Maps authentication, including SAS and the required Entra account ID.
    [CodeGenType("MapsGeolocationClient")]
    internal partial class MapsGeolocationClient
    {
        // The generated constructor doesn't propagate the account ID to the subclient.
        internal MapsGeolocationClient(HttpPipelinePolicy authenticationPolicy, Uri endpoint, MapsGeolocationClientOptions options, string clientId)
            : this(authenticationPolicy, endpoint, options)
        {
            _clientId = clientId;
        }
    }
}
