// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Maps._Geolocation
{
    // Internal wire models aren't registered automatically for source-generated serialization.
    [CodeGenType("AzureMaps_GeolocationContext")]
    [ModelReaderWriterBuildable(typeof(CountryRegion))]
    [ModelReaderWriterBuildable(typeof(IPAddressToLocationResult))]
    internal partial class AzureMaps_GeolocationContext
    {
    }
}
