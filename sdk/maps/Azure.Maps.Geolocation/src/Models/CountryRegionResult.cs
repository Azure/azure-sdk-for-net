// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Net;

namespace Azure.Maps.Geolocation
{
    // This type is a flattened view of the generated IPAddressToLocationResult wire data,
    // exposing only the ISO country/region code and IP address rather than the nested shape.
    /// <summary> The country or region associated with an IP address. </summary>
    public partial class CountryRegionResult
    {
        /// <summary> Initializes a new instance of CountryRegionResult. </summary>
        /// <param name="isoCode"> The IP Address's 2-character code (ISO 3166-1) of the country or region. </param>
        /// <param name="ipAddress"> The IP Address of the request. </param>
        internal CountryRegionResult(string isoCode, IPAddress ipAddress)
        {
            IsoCode = isoCode;
            IpAddress = ipAddress;
        }

        /// <summary> The IP Address's 2-character code <see href="https://www.iso.org/iso-3166-country-codes.html">(ISO 3166-1)</see> of the country or region. Please note, IP address in ranges reserved for special purpose will return Null for country/region. </summary>
        public string IsoCode { get; }

        /// <summary> The IP Address of the request. </summary>
        public IPAddress IpAddress { get; }
    }
}
