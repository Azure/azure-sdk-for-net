// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

namespace Azure.ResourceManager.AppService.Models
{
    public partial class CustomHostnameAnalysisResult
    {
        // Forward to the flattened Properties bag so CustomDomainVerificationFailureInfo returns
        // the deserialized or model-factory ResponseError value instead of an unassigned auto-property.
        /// <summary> Raw failure information if DNS verification fails. </summary>
        [WirePath("properties.customDomainVerificationFailureInfo")]
        public ResponseError CustomDomainVerificationFailureInfo => Properties is null ? default : Properties.CustomDomainVerificationFailureInfo;
    }
}
