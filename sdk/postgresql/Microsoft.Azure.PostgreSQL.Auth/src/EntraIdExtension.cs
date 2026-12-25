// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable enable

using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Npgsql;

namespace Microsoft.Azure.PostgreSQL.Auth;

/// <summary>
/// Class with extension methods for configuring Entra ID authentication with Npgsql data sources
/// synchronously and asynchronously.
/// </summary>
public static class EntraIdExtension
{
    private const string AzureDatabaseForPostgresSqlScope = "https://ossrdbms-aad.database.windows.net/.default";
    private const string AzureManagementScope = "https://management.azure.com/.default";

    private static readonly TokenRequestContext s_azureDBForPostgresTokenRequestContext = new([AzureDatabaseForPostgresSqlScope]);
    private static readonly TokenRequestContext s_managementTokenRequestContext = new([AzureManagementScope]);

    /// <summary>
    /// Configures the NpgsqlDataSourceBuilder to use Entra ID authentication synchronously.
    /// The connection string must use <c>SSL Mode=VerifyFull</c> so the access token is only sent to a verified server.
    /// </summary>
    /// <param name="dataSourceBuilder">The NpgsqlDataSourceBuilder to configure.</param>
    /// <param name="credential">The TokenCredential to use for authentication.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>The configured NpgsqlDataSourceBuilder.</returns>
    /// <exception cref="InvalidOperationException">The SSL mode is not <see cref="SslMode.VerifyFull"/>.</exception>
    public static NpgsqlDataSourceBuilder UseEntraAuthentication(this NpgsqlDataSourceBuilder dataSourceBuilder, TokenCredential credential, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNull(dataSourceBuilder, nameof(dataSourceBuilder));
        Argument.AssertNotNull(credential, nameof(credential));
        EnsureVerifiedTls(dataSourceBuilder.ConnectionStringBuilder);

        if (dataSourceBuilder.ConnectionStringBuilder.Username == null)
        {
            // Ensure to use the management scope, so the token contains user names for all managed identity types - e.g. user and service principal
            var token = credential.GetToken(s_managementTokenRequestContext, cancellationToken);
            var username = TryGetUsernameFromToken(token.Token);

            if (username != null)
            {
                dataSourceBuilder.ConnectionStringBuilder.Username = username;
            }
            else
            {
                // Otherwise check using the PostgresSql scope
                token = credential.GetToken(s_azureDBForPostgresTokenRequestContext, cancellationToken);
                SetUsernameFromToken(dataSourceBuilder, token.Token);
            }
        }

        SetPasswordProvider(dataSourceBuilder, credential, s_azureDBForPostgresTokenRequestContext);

        return dataSourceBuilder;
    }

    /// <summary>
    /// Configures the NpgsqlDataSourceBuilder to use Entra ID authentication asynchronously.
    /// The connection string must use <c>SSL Mode=VerifyFull</c> so the access token is only sent to a verified server.
    /// </summary>
    /// <param name="dataSourceBuilder">The NpgsqlDataSourceBuilder to configure.</param>
    /// <param name="credential">The TokenCredential to use for authentication.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the configured NpgsqlDataSourceBuilder.</returns>
    /// <exception cref="InvalidOperationException">The SSL mode is not <see cref="SslMode.VerifyFull"/>.</exception>
    public static async Task<NpgsqlDataSourceBuilder> UseEntraAuthenticationAsync(this NpgsqlDataSourceBuilder dataSourceBuilder, TokenCredential credential, CancellationToken cancellationToken = default)
    {
        Argument.AssertNotNull(dataSourceBuilder, nameof(dataSourceBuilder));
        Argument.AssertNotNull(credential, nameof(credential));
        EnsureVerifiedTls(dataSourceBuilder.ConnectionStringBuilder);

        if (dataSourceBuilder.ConnectionStringBuilder.Username == null)
        {
            // Ensure to use the management scope, so the token contains user names for all managed identity types - e.g. user and service principal
            var token = await credential.GetTokenAsync(s_managementTokenRequestContext, cancellationToken).ConfigureAwait(false);
            var username = TryGetUsernameFromToken(token.Token);

            if (username != null)
            {
                dataSourceBuilder.ConnectionStringBuilder.Username = username;
            }
            else
            {
                // Otherwise check using the PostgresSql scope
                token = await credential.GetTokenAsync(s_azureDBForPostgresTokenRequestContext, cancellationToken).ConfigureAwait(false);
                SetUsernameFromToken(dataSourceBuilder, token.Token);
            }
        }

        SetPasswordProvider(dataSourceBuilder, credential, s_azureDBForPostgresTokenRequestContext);

        return dataSourceBuilder;
    }

    private static void SetPasswordProvider(NpgsqlDataSourceBuilder dataSourceBuilder, TokenCredential credential, TokenRequestContext tokenRequestContext)
    {
        // The Entra access token is a bearer credential; it must only be released over a TLS
        // connection whose server identity has been verified. The check is repeated per connection
        // because the connection string may be modified after this method is called.
        dataSourceBuilder.UsePasswordProvider(settings =>
        {
            EnsureVerifiedTls(settings);
            var token = credential.GetToken(tokenRequestContext, default);
            return token.Token;
        }, async (settings, ct) =>
        {
            EnsureVerifiedTls(settings);
            // Use the cancellation token provided by Npgsql for async operations
            var token = await credential.GetTokenAsync(tokenRequestContext, ct).ConfigureAwait(false);
            return token.Token;
        });
    }

    private static void EnsureVerifiedTls(NpgsqlConnectionStringBuilder settings)
    {
        if (settings.SslMode != SslMode.VerifyFull)
        {
            throw new InvalidOperationException(
                $"Entra ID authentication requires 'SSL Mode=VerifyFull' so the access token is only sent to a verified server, but the connection uses 'SSL Mode={settings.SslMode}'. " +
                "Set 'SSL Mode=VerifyFull' in the connection string.");
        }
    }

    private static void SetUsernameFromToken(NpgsqlDataSourceBuilder dataSourceBuilder, string token)
    {
        var username = TryGetUsernameFromToken(token);

        if (username != null)
        {
            dataSourceBuilder.ConnectionStringBuilder.Username = username;
        }
        else
        {
            throw new InvalidOperationException("Could not determine username from token claims");
        }
    }

    private static string? TryGetUsernameFromToken(string jwtToken)
    {
        // Split the token into its parts (Header, Payload, Signature)
        var tokenParts = jwtToken.Split('.');
        if (tokenParts.Length != 3)
        {
            return null;
        }

        // The payload is the second part, Base64Url encoded
        var payload = tokenParts[1];
        if (string.IsNullOrWhiteSpace(payload))
        {
            return null; // empty payload
        }

        try
        {
            // Add padding if necessary
            payload = AddBase64Padding(payload);

            // Convert from Base64Url to standard Base64
            payload = payload.Replace('-', '+').Replace('_', '/');

            // Decode the payload from Base64
            var decodedBytes = Convert.FromBase64String(payload);
            var decodedPayload = Encoding.UTF8.GetString(decodedBytes);

            if (string.IsNullOrWhiteSpace(decodedPayload))
            {
                return null; // nothing to parse
            }

            // Parse the decoded payload as JSON using JsonDocument which is AOT-compatible.
            using var document = JsonDocument.Parse(decodedPayload);
            var payloadJson = document.RootElement;

            // Try to get the username from 'xms_mirid', 'upn', 'preferred_username', or 'unique_name' claims
            if (payloadJson.TryGetProperty("xms_mirid", out var xms_mirid) &&
                xms_mirid.GetString() is string xms_miridString &&
                ParsePrincipalName(xms_miridString) is string principalName)
            {
                return principalName;
            }
            else if (payloadJson.TryGetProperty("upn", out var upn))
            {
                return upn.GetString();
            }
            else if (payloadJson.TryGetProperty("preferred_username", out var preferredUsername))
            {
                return preferredUsername.GetString();
            }
            else if (payloadJson.TryGetProperty("unique_name", out var uniqueName))
            {
                return uniqueName.GetString();
            }

            return null; // no relevant claims
        }
        catch (FormatException)
        {
            // Invalid Base64 content
            return null;
        }
        catch (JsonException)
        {
            // Invalid JSON content
            return null;
        }
    }

    private static string? ParsePrincipalName(string xms_mirid)
    {
        // parse the xms_mirid claim which looks like
        // /subscriptions/{subId}/resourcegroups/{resourceGroup}/providers/Microsoft.ManagedIdentity/userAssignedIdentities/{principalName}
        var lastSlashIndex = xms_mirid.LastIndexOf('/');
        if (lastSlashIndex == -1)
        {
            return null;
        }

        var beginning = xms_mirid.AsSpan(0, lastSlashIndex);
        var principalName = xms_mirid.AsSpan(lastSlashIndex + 1);

        if (principalName.IsEmpty || !beginning.EndsWith("providers/Microsoft.ManagedIdentity/userAssignedIdentities", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return principalName.ToString();
    }

    private static string AddBase64Padding(string base64) => (base64.Length % 4) switch
    {
        2 => base64 + "==",
        3 => base64 + "=",
        _ => base64,
    };
}
