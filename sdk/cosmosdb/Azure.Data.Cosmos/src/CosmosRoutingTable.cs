// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.IO;
using System.IO.Compression;

namespace Azure.Data.Cosmos;

// Go azcosmos 671be5bf, region_proximity.go (Rust source 294719d5da11318f5d49d090302cc61c461bf83a).
// Each row is a permutation of the ordinally sorted names, one byte per index. To regenerate, concatenate
// rows in source-name order, gzip the bytes, and base64 encode. OptionsParityTests checks the uncompressed
// region strings against the upstream golden digest, independently of the compression algorithm.
internal static class CosmosRoutingTable
{
    private static readonly string[] s_names = (
        "australiacentral australiacentral2 australiaeast australiasoutheast austriaeast belgiumcentral bleufrancecentral bleufrancesouth " +
        "brazilsouth brazilsoutheast canadacentral canadaeast centralindia centralus centraluseuap chilecentral chinaeast chinaeast2 " +
        "chinaeast3 chinanorth chinanorth2 chinanorth3 deloscloudgermanycentral deloscloudgermanynorth denmarkeast eastasia " +
        "eastus eastus2 eastus2euap eastus3 eastusslv francecentral francesouth germanynorth germanywestcentral indiasouthcentral " +
        "indonesiacentral israelcentral israelnorthwest italynorth japaneast japanwest jioindiacentral jioindiawest koreacentral koreasouth " +
        "malaysiasouth malaysiawest mexicocentral newzealandnorth northcentralus northeastus5 northeurope norwayeast norwaywest polandcentral " +
        "qatarcentral singaporecentral singaporenorth southafricanorth southafricawest southcentralus southcentralus2 southeastasia southeastus " +
        "southeastus3 southeastus5 southindia southwestus spaincentral swedencentral swedensouth switzerlandnorth switzerlandwest taiwannorth " +
        "taiwannorthwest uaecentral uaenorth uksouth ukwest usdodcentral usdodeast usgovarizona usgovtexas usgovvirginia usnateast usnatwest " +
        "usseceast ussecwest ussecwestcentral westcentralus westeurope westindia westus westus2 westus3").Split(' ');

    private static readonly byte[] s_order = ReadOrder();

    internal static string[] Lookup(string name)
    {
        int row = Array.BinarySearch(s_names, name, StringComparer.Ordinal);
        if (row < 0) return null;
        var result = new string[s_names.Length];
        for (int i = 0; i < result.Length; i++) result[i] = s_names[s_order[row * result.Length + i]];
        return result;
    }

    private static byte[] ReadOrder()
    {
        using var input = new MemoryStream(Convert.FromBase64String(EncodedOrder));
        using var stream = new GZipStream(input, CompressionMode.Decompress);
        var result = new byte[s_names.Length * s_names.Length];
        stream.ReadExactly(result);
        return result;
    }

    private const string EncodedOrder =
        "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" +
        "G+jbq+J7r8Llqm/fh/RzkSv/H0l4pZEAJAAA";
}