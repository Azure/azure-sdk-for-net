// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.Messaging.WebPubSub
{
    internal sealed class PathParameterValidationPolicy : HttpPipelineSynchronousPolicy
    {
        public override void OnSendingRequest(HttpMessage message)
        {
            // Inspect the builder's path before ToUri normalizes dot segments.
            string resource = string.Empty;
            foreach (string segment in message.Request.Uri.Path.Split('/'))
            {
                if (segment == "." || segment == "..")
                {
                    // Generated routes put the resource name immediately before its parameter.
                    string parameterName = resource switch
                    {
                        "hubs" => "hub",
                        "users" => "userId",
                        "groups" => "group",
                        "connections" => "connectionId",
                        "permissions" => "permission",
                        _ => "path"
                    };
                    throw new ArgumentException("Path parameters cannot be '.' or '..'.", parameterName);
                }

                resource = segment;
            }
        }
    }
}
