// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.ResourceManager.AIGateway
{
    // Workaround for https://github.com/Azure/azure-sdk-for-net/issues/65548 (fix pending in #65578):
    // The generator currently emits TypeFormatters.ConvertToString(ifMatch) for required ETag headers,
    // which falls through to ETag.ToString() ("G") instead of HTTP header format ("H") and omits
    // RFC 9110 quotes on strong ETags. Remove once regenerated with an Azure.Generator release
    // containing the fix for #65548.
    internal static partial class TypeFormatters
    {
        public static string ConvertToString(ETag value, SerializationFormat format = SerializationFormat.Default)
            => value.ToString("H");
    }
}
