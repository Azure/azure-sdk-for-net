// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.ResourceManager.IotFirmwareDefense.Models
{
    public readonly partial struct CertificateUsage
    {
        // CRLSign was published in the GA SDK. Add the conventional spelling
        // without removing that member or changing its "crlSign" wire value.
        /// <summary> This certificate can be used to verify a certificate revocation list. </summary>
        public static CertificateUsage CrlSign => CRLSign;
    }
}
