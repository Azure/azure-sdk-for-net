// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace Azure.Data.Cosmos.Interop
{
    [Experimental("SCME0002")]
    internal sealed class GatewayPrototypeClientSettings : ClientSettings
    {
        public Uri Endpoint { get; set; }

        public GatewayPrototypeOptions Options { get; set; }

        protected override void BindCore(IConfigurationSection section)
        {
            string endpoint = section[nameof(Endpoint)];
            if (!string.IsNullOrEmpty(endpoint))
            {
                if (!Uri.TryCreate(endpoint, UriKind.Absolute, out Uri parsedEndpoint))
                {
                    throw new InvalidOperationException($"Configuration value '{section.Path}:{nameof(Endpoint)}' must be an absolute URI.");
                }

                Endpoint = parsedEndpoint;
            }

            IConfigurationSection optionsSection = section.GetSection(nameof(Options));
            if (optionsSection.Exists())
            {
                Options = GatewayPrototypeOptions.FromConfiguration(optionsSection);
            }
        }
    }
}
