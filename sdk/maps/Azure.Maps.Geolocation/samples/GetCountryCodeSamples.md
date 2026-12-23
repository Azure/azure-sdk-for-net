# Get Location Samples

To use these samples, you'll first need to set up resources. See [getting started](https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/maps/Azure.Maps.Geolocation#getting-started) for details.

## Get Location with IP Address

The sample below looks up the country or region for an IPv6 address. The same method accepts IPv4 addresses.

```C# Snippet:GetCountryCode
IPAddress ipAddress = IPAddress.Parse("2001:4898:80e8:b::189");
Response<CountryRegionResult> result = client.GetCountryCode(ipAddress);

Console.WriteLine(result.Value.IsoCode ?? "No country or region was found.");
```
