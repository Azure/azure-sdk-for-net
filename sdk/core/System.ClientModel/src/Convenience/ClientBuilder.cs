// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace System.ClientModel.Primitives;

internal class ClientBuilder : IClientBuilder
{
    private readonly ReferenceConfigurationSection _section;

    public ClientBuilder(IHostApplicationBuilder host, IConfigurationSection section)
    {
        _section = new(host.Configuration, section.Path);
    }

    internal ReferenceConfigurationSection ConfigurationSection => _section;

    public IClientBuilder ConfigureCredential(Action<IConfigurationSection> configureOverrides)
    {
        ConfigureCredentialAction = configureOverrides;
        return this;
    }

    internal Action<IConfigurationSection>? ConfigureCredentialAction { get; private set; }
}
