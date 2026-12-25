// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using Azure.Core;

namespace Azure.Security.Ledger
{
    internal static class LedgerEndpoint
    {
        internal const string IdentityService = "https://identity.confidential-ledger.core.azure.com";
        private const string Suffix = ".confidential-ledger.azure.com";

        internal static string GetName(Uri endpoint)
        {
            Argument.AssertNotNull(endpoint, nameof(endpoint));
            if (!IsHttps(endpoint) || !endpoint.IsDefaultPort || endpoint.AbsolutePath != "/" || endpoint.Query.Length != 0 ||
                !endpoint.Host.EndsWith(Suffix, StringComparison.OrdinalIgnoreCase) || !IsBaseEndpoint(endpoint))
            {
                throw new ArgumentException("Use the canonical HTTPS endpoint of an Azure public cloud ledger.", nameof(endpoint));
            }

            string name = endpoint.Host.Substring(0, endpoint.Host.Length - Suffix.Length);
            if (!IsName(name))
            {
                throw new ArgumentException("Expected a ledger name, not a node name or alias.", nameof(endpoint));
            }
            return name.ToLowerInvariant();
        }

        private static bool IsBaseEndpoint(Uri endpoint)
        {
            string original = endpoint.OriginalString.TrimEnd('/');
            return original.Equals($"https://{endpoint.Host}", StringComparison.OrdinalIgnoreCase) ||
                original.Equals($"https://{endpoint.Host}:443", StringComparison.OrdinalIgnoreCase);
        }

        internal static bool IsName(string name)
        {
            if (name == null || name.Length < 3 || name.Length > 35 ||
                !char.IsLetter(name[0]) || name[name.Length - 1] == '-')
            {
                return false;
            }
            foreach (char c in name)
            {
                if (!(c >= 'a' && c <= 'z' || c >= 'A' && c <= 'Z' || c >= '0' && c <= '9' || c == '-'))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsHttps(Uri uri) =>
            uri.IsAbsoluteUri && uri.Scheme == Uri.UriSchemeHttps &&
            uri.UserInfo.Length == 0 && uri.Fragment.Length == 0;

        internal static void RequireOrigin(Uri endpoint, Uri target)
        {
            if (!IsHttps(target) || target.Port != endpoint.Port ||
                !(target.IdnHost.Equals(endpoint.IdnHost, StringComparison.OrdinalIgnoreCase) ||
                  target.IdnHost.EndsWith("." + endpoint.IdnHost, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidDataException("The request target does not belong to the selected ledger.");
            }
        }

        internal static Uri ResolveLocation(Uri endpoint, Uri request, Response response)
        {
            if (!response.Headers.TryGetValue("Location", out string location) || string.IsNullOrWhiteSpace(location) ||
                !Uri.TryCreate(request, location, out Uri target))
            {
                throw new InvalidDataException("The ledger returned an invalid redirect location.");
            }
            RequireOrigin(endpoint, target);
            return target;
        }

        internal static bool IsTransactionId(string id)
        {
            int dot = id?.IndexOf('.') ?? -1;
            return dot > 0 && dot < id.Length - 1 && id.Length <= 41 &&
                IsPositiveInteger(id.Substring(0, dot)) && IsPositiveInteger(id.Substring(dot + 1));
        }

        private static bool IsPositiveInteger(string text) =>
            ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out ulong number) &&
            number != 0 && text == number.ToString(CultureInfo.InvariantCulture);

        // Version 1 only identifies ledgers in Azure public cloud. Never resolve a URL from a saved reference.
        internal static string EncodeReference(string product, string ledger, string id, string collectionId = null)
        {
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
            {
                writer.WriteStartObject();
                writer.WriteNumber("v", 1);
                writer.WriteString("product", product);
                writer.WriteString("ledger", ledger);
                writer.WriteString(product == "ACL" ? "transactionId" : "entryId", id);
                if (product == "ACL")
                {
                    writer.WriteString("collectionId", collectionId);
                }
                writer.WriteEndObject();
            }
            return Encoding.UTF8.GetString(stream.ToArray());
        }

        internal static (string Ledger, string Id, string Collection) ParseReference(string value, string product)
        {
            Argument.AssertNotNull(value, nameof(value));
            const string error = "Invalid ledger reference, product, or version.";
            try
            {
                using JsonDocument document = JsonDocument.Parse(value);
                JsonElement root = document.RootElement;
                bool acl = product == "ACL";
                if (root.ValueKind != JsonValueKind.Object ||
                    !root.TryGetProperty("v", out JsonElement version) || !version.TryGetInt32(out int v) || v != 1 ||
                    !root.TryGetProperty("product", out JsonElement kind) || kind.GetString() != product ||
                    !root.TryGetProperty("ledger", out JsonElement ledger) || !LedgerEndpoint.IsName(ledger.GetString()) ||
                    !root.TryGetProperty(acl ? "transactionId" : "entryId", out JsonElement id) || !LedgerEndpoint.IsTransactionId(id.GetString()) ||
                    (acl && !root.TryGetProperty("collectionId", out _)))
                {
                    throw new FormatException(error);
                }
                int count = 0;
                foreach (JsonProperty property in root.EnumerateObject())
                {
                    count++;
                }
                if (count != (acl ? 5 : 4))
                {
                    throw new FormatException(error);
                }
                return (ledger.GetString().ToLowerInvariant(), id.GetString(), acl ? root.GetProperty("collectionId").GetString() : null);
            }
            catch (Exception e) when (e is JsonException || e is InvalidOperationException)
            {
                throw new FormatException(error, e);
            }
        }
    }
}
