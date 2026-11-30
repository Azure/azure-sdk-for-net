// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using CodeGenSuppressAttribute = Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppressAttribute;

namespace Azure.ResourceManager.PrivateDns.Models
{
    // Generation leaves the flattened collection null when its optional properties object is absent.
    [CodeGenSuppressAttribute("PrivateDnsResourceReferenceResult")]
    [CodeGenSuppressAttribute("PrivateDnsResourceReferenceResult", typeof(PrivateDnsResourceReferenceResultProperties), typeof(IDictionary<string, BinaryData>))]
    public partial class PrivateDnsResourceReferenceResult
    {
        internal PrivateDnsResourceReferenceResult() : this(null, null)
        {
        }

        internal PrivateDnsResourceReferenceResult(PrivateDnsResourceReferenceResultProperties properties, IDictionary<string, BinaryData> additionalBinaryDataProperties)
        {
            Properties = properties ?? new PrivateDnsResourceReferenceResultProperties();
            _additionalBinaryDataProperties = additionalBinaryDataProperties;
        }
    }
}
