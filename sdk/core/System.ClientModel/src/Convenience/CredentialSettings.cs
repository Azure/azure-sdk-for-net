// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace System.ClientModel.Primitives;

/// <summary>
/// Holds the credential settings used to configure authentication for a client that can be loaded from an <see cref="IConfigurationSection"/>.
/// </summary>
public sealed class CredentialSettings
{
    private readonly IConfigurationSection? _section;

    /// <summary>
    /// Initializes a new instance of the <see cref="CredentialSettings"/> class.
    /// </summary>
    /// <param name="section">The <see cref="IConfigurationSection"/> to load from.</param>
    public CredentialSettings(IConfigurationSection section)
    {
        if (section is null)
        {
            return;
        }

        _section = section;
        CredentialSource = section["CredentialSource"];
        Key = section["Key"];
#pragma warning disable SCME0002 // Type is for evaluation purposes only and is subject to change or removal in future updates.
        AdditionalProperties = section.GetSection("AdditionalProperties");
#pragma warning restore SCME0002
    }

    /// <summary>
    /// Reads an arbitrary value from the underlying credential configuration
    /// section. Library authors can extend the credential schema with custom
    /// properties (for example, a service-specific name or region) and surface
    /// them via extension methods that read through this indexer, without
    /// exposing the underlying <see cref="IConfigurationSection"/>. Supports
    /// the standard configuration <c>:</c> delimiter for nested paths. Returns
    /// <see langword="null"/> when no section was bound or if the specified value does not exist.
    /// </summary>
    /// <param name="key">The configuration key to read, relative to the credential section.</param>
    public string? this[string key] => _section?[key];

    /// <summary>
    /// Gets or sets the source of the credential.
    /// </summary>
    /// <remarks>
    /// This value determines the type of authentication policy to use. For example, "ApiKeyCredential" creates an <see cref="ApiKeyAuthenticationPolicy"/>.
    /// <para>
    /// Matching is case-insensitive: values read from configuration are normalized to lowercase before storage,
    /// so resolvers should compare against lowercase constants. Each resolver decides which forms it accepts
    /// (for example, both short <c>"broker"</c> and long <c>"brokercredential"</c>).
    /// </para>
    /// </remarks>
    public string? CredentialSource
    {
        get => field;
        set
        {
            string? lower = value?.ToLowerInvariant();
            field = lower == "apikey" ? "apikeycredential" : lower;
        }
    }

    /// <summary>
    /// Gets or sets the ApiKey.
    /// </summary>
    public string? Key { get; set; }

    /// <summary>
    /// Gets or sets additional properties for the credential.
    /// </summary>
    [Experimental("SCME0002")]
    public IConfigurationSection? AdditionalProperties { get; set; }

    /// <summary>
    /// Gets or sets the <see cref="AuthenticationTokenProvider"/> for this credential.
    /// </summary>
    [Experimental("SCME0002")]
    public AuthenticationTokenProvider? TokenProvider { get; set; }
}
