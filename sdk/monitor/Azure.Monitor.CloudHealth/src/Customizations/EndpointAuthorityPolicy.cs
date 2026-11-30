// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Monitor.CloudHealth
{
    internal sealed class EndpointAuthorityPolicy : HttpPipelineSynchronousPolicy
    {
        private readonly Uri _endpoint;

        internal EndpointAuthorityPolicy(Uri endpoint)
        {
            _endpoint = endpoint;
        }

        public override void OnSendingRequest(HttpMessage message)
        {
            Uri requestUri = message.Request.Uri.ToUri();
            if (!string.Equals(requestUri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(requestUri.Scheme, _endpoint.Scheme, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(requestUri.IdnHost, _endpoint.IdnHost, StringComparison.OrdinalIgnoreCase)
                || requestUri.Port != _endpoint.Port)
            {
                throw new InvalidOperationException("Requests must use HTTPS and match the configured endpoint authority.");
            }
        }
    }
}
