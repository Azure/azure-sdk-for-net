// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.Core.Pipeline;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("DataPlaneClient", typeof(HttpPipelinePolicy), typeof(Uri), typeof(DataPlaneClientOptions))]
    public partial class DataPlaneClient
    {
        internal DataPlaneClient(HttpPipelinePolicy authenticationPolicy, Uri endpoint, DataPlaneClientOptions options)
        {
            Argument.AssertNotNull(endpoint, nameof(endpoint));

            options ??= new DataPlaneClientOptions();

            _endpoint = endpoint;

            HttpPipelinePolicy authorityPolicy = new EndpointAuthorityPolicy(endpoint);
            HttpPipelinePolicy[] perRetryPolicies = authenticationPolicy == null
                ? new[] { authorityPolicy }
                : new[] { authorityPolicy, authenticationPolicy };
            Pipeline = HttpPipelineBuilder.Build(options, Array.Empty<HttpPipelinePolicy>(), perRetryPolicies, new ResponseClassifier());

            _apiVersion = options.Version;
            ClientDiagnostics = new ClientDiagnostics(options, true);
        }
    }
}
