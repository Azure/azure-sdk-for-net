// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Buffers;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.Azure.SignalR.Serverless.Protocols;
using Microsoft.Extensions.Options;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    internal class SignalRRequestResolver : IRequestResolver
    {
        public bool ValidateContentType(HttpRequestMessage request)
        {
            var contentType = request.Content.Headers.ContentType.MediaType;
            if (string.IsNullOrEmpty(contentType))
            {
                return false;
            }
            return contentType == Constants.JsonContentType || contentType == Constants.MessagePackContentType;
        }

        // The algorithm is defined in spec: Hex_encoded(HMAC_SHA256(access-key, connection-id))
        public bool ValidateSignature(HttpRequestMessage request, IOptionsMonitor<SignatureValidationOptions> signatureValidationOptions)
        {
            if (!signatureValidationOptions.CurrentValue.RequireSignatureValidation)
            {
                return true;
            }

            if (!request.Headers.TryGetValues(Constants.AsrsConnectionIdHeader, out var connectionIdValues))
            {
                return false;
            }

            var connectionIds = connectionIdValues.ToArray();
            if (connectionIds.Length != 1 || !IsValidConnectionId(connectionIds[0]))
            {
                return false;
            }

            var connectionIdBytes = Encoding.UTF8.GetBytes(connectionIds[0]);
            foreach (var accessKey in signatureValidationOptions.CurrentValue.AccessKeys)
            {
                if (!string.IsNullOrEmpty(accessKey) &&
                     request.Headers.TryGetValues(Constants.AsrsSignature, out var values))
                {
                    var signatures = SignalRTriggerUtils.GetSignatureList(values.FirstOrDefault());
                    if (signatures == null)
                    {
                        continue;
                    }
                    using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(accessKey)))
                    {
                        var hashBytes = hmac.ComputeHash(connectionIdBytes);
                        var hash = "sha256=" + BitConverter.ToString(hashBytes).Replace("-", "");
                        if (signatures.Contains(hash, StringComparer.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                        else
                        {
                            continue;
                        }
                    }
                }
            }
            return false;
        }

        internal static bool IsValidConnectionId(string connectionId)
        {
            if (string.IsNullOrEmpty(connectionId))
            {
                return false;
            }

            // Azure SignalR Service uses 31-character Base64Url V2 connection IDs ending in "02";
            // Microsoft.Azure.SignalR.Emulator uses 22-character ASP.NET Core Base64Url connection IDs.
            if (connectionId.Length == 31)
            {
                if (!connectionId.EndsWith("02", StringComparison.Ordinal))
                {
                    return false;
                }
            }
            else if (connectionId.Length != 22)
            {
                return false;
            }

            foreach (char c in connectionId)
            {
                if (c is not (>= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_'))
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryGetInvocationContext(HttpRequestMessage request, out InvocationContext context)
        {
            context = new InvocationContext
            {
                // Required properties
                ConnectionId = request.Headers.GetValues(Constants.AsrsConnectionIdHeader).FirstOrDefault()
            };
            if (string.IsNullOrEmpty(context.ConnectionId))
            {
                return false;
            }
            context.Hub = request.Headers.GetValues(Constants.AsrsHubNameHeader).FirstOrDefault();
            context.Category = request.Headers.GetValues(Constants.AsrsCategory).FirstOrDefault();
            context.Event = request.Headers.GetValues(Constants.AsrsEvent).FirstOrDefault();
            // Optional properties
            if (request.Headers.TryGetValues(Constants.AsrsUserId, out var values))
            {
                context.UserId = values.FirstOrDefault();
            }
            if (request.Headers.TryGetValues(Constants.AsrsClientQueryString, out values))
            {
                context.Query = SignalRTriggerUtils.GetQueryDictionary(values.FirstOrDefault());
            }
            if (request.Headers.TryGetValues(Constants.AsrsUserClaims, out var claimValues))
            {
                if (request.Headers.TryGetValues(Constants.AsrsHeaderEncoding, out var encodingValues))
                {
                    var encodings = encodingValues.ToArray();
                    var claims = claimValues.ToArray();
                    if (encodings.Length != 1 || !HasSupportedClaimsEncoding(encodings[0]) ||
                        claims.Length != 1 ||
                        !SignalRTriggerUtils.TryGetEncodedClaimDictionary(claims[0], out var decodedClaims))
                    {
                        return false;
                    }
                    context.Claims = decodedClaims;
                }
                else
                {
                    context.Claims = SignalRTriggerUtils.GetClaimDictionary(claimValues.FirstOrDefault());
                }
            }
            context.Headers = SignalRTriggerUtils.GetHeaderDictionary(request.Headers);

            return true;
        }

        private static bool HasSupportedClaimsEncoding(string encoding) =>
            NameValueWithParametersHeaderValue.TryParse(encoding, out var header) &&
            header.Parameters.Prepend(header).Any(parameter => parameter.Name == "claims" && parameter.Value == "v01");

        public async Task<(T Message, IHubProtocol Protocol)> GetMessageAsync<T>(HttpRequestMessage request) where T : ServerlessMessage, new()
        {
            var payload = new ReadOnlySequence<byte>(await request.Content.ReadAsByteArrayAsync().ConfigureAwait(false));
            var messageParser = MessageParser.GetParser(request.Content.Headers.ContentType.MediaType);
            if (!messageParser.TryParseMessage(ref payload, out var message))
            {
                throw new SignalRTriggerException("Parsing message failed");
            }

            return ((T)message, messageParser.Protocol);
        }
    }
}
