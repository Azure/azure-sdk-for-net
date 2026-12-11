// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace System.ClientModel.Primitives;

/// <summary>
/// Provides a builder interface for configuring client applications.
/// </summary>
public interface IClientBuilder
{
    /// <summary>
    /// Adds a configuration action that mutates the <c>Credential</c>
    /// configuration section before it is handed to the registered
    /// <see cref="CredentialResolver"/> chain. Use this to override values
    /// such as <c>TenantId</c> or <c>ClientId</c> at registration time.
    /// </summary>
    /// <param name="configureOverrides">Callback that receives a writable
    /// view of the credential section.</param>
    [Experimental("SCME0002")]
    IClientBuilder ConfigureCredential(Action<IConfigurationSection> configureOverrides);
}
