// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Maps._Geolocation
{
    // Only expose the typed country lookup, not a second client requiring a string IP and format.
    [CodeGenType("Geolocation")]
    internal partial class Geolocation
    {
    }
}
