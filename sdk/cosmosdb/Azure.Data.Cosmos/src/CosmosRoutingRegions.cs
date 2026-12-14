// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.Data.Cosmos;

/// <summary>Azure Cosmos DB region short names from the Go v2 region catalog. Routing APIs also accept other region names.</summary>
/// <remarks>A named region need not have proximity estimates. Explicit preferred-region orders do not require those estimates.</remarks>
public static class CosmosRegions
{
    /// <summary>East US.</summary>
    public const string EastUS = "eastus";
    /// <summary>East US 2.</summary>
    public const string EastUS2 = "eastus2";
    /// <summary>Central US.</summary>
    public const string CentralUS = "centralus";
    /// <summary>North Central US.</summary>
    public const string NorthCentralUS = "northcentralus";
    /// <summary>South Central US.</summary>
    public const string SouthCentralUS = "southcentralus";
    /// <summary>West Central US.</summary>
    public const string WestCentralUS = "westcentralus";
    /// <summary>West US.</summary>
    public const string WestUS = "westus";
    /// <summary>West US 2.</summary>
    public const string WestUS2 = "westus2";
    /// <summary>Canada East.</summary>
    public const string CanadaEast = "canadaeast";
    /// <summary>Canada Central.</summary>
    public const string CanadaCentral = "canadacentral";
    /// <summary>Brazil South.</summary>
    public const string BrazilSouth = "brazilsouth";
    /// <summary>North Europe.</summary>
    public const string NorthEurope = "northeurope";
    /// <summary>West Europe.</summary>
    public const string WestEurope = "westeurope";
    /// <summary>France Central.</summary>
    public const string FranceCentral = "francecentral";
    /// <summary>France South.</summary>
    public const string FranceSouth = "francesouth";
    /// <summary>UK West.</summary>
    public const string UKWest = "ukwest";
    /// <summary>UK South.</summary>
    public const string UKSouth = "uksouth";
    /// <summary>Germany Central.</summary>
    public const string GermanyCentral = "germanycentral";
    /// <summary>Germany Northeast.</summary>
    public const string GermanyNortheast = "germanynortheast";
    /// <summary>Germany North.</summary>
    public const string GermanyNorth = "germanynorth";
    /// <summary>Germany West Central.</summary>
    public const string GermanyWestCentral = "germanywestcentral";
    /// <summary>Switzerland North.</summary>
    public const string SwitzerlandNorth = "switzerlandnorth";
    /// <summary>Switzerland West.</summary>
    public const string SwitzerlandWest = "switzerlandwest";
    /// <summary>Southeast Asia.</summary>
    public const string SoutheastAsia = "southeastasia";
    /// <summary>East Asia.</summary>
    public const string EastAsia = "eastasia";
    /// <summary>Australia East.</summary>
    public const string AustraliaEast = "australiaeast";
    /// <summary>Australia Southeast.</summary>
    public const string AustraliaSoutheast = "australiasoutheast";
    /// <summary>Australia Central.</summary>
    public const string AustraliaCentral = "australiacentral";
    /// <summary>Australia Central 2.</summary>
    public const string AustraliaCentral2 = "australiacentral2";
    /// <summary>China East.</summary>
    public const string ChinaEast = "chinaeast";
    /// <summary>China North.</summary>
    public const string ChinaNorth = "chinanorth";
    /// <summary>Central India.</summary>
    public const string CentralIndia = "centralindia";
    /// <summary>West India.</summary>
    public const string WestIndia = "westindia";
    /// <summary>South India.</summary>
    public const string SouthIndia = "southindia";
    /// <summary>Japan East.</summary>
    public const string JapanEast = "japaneast";
    /// <summary>Japan West.</summary>
    public const string JapanWest = "japanwest";
    /// <summary>Korea Central.</summary>
    public const string KoreaCentral = "koreacentral";
    /// <summary>Korea South.</summary>
    public const string KoreaSouth = "koreasouth";
    /// <summary>US Government Virginia.</summary>
    public const string USGovVirginia = "usgovvirginia";
    /// <summary>US Government Iowa.</summary>
    public const string USGovIowa = "usgoviowa";
    /// <summary>US Government Arizona.</summary>
    public const string USGovArizona = "usgovarizona";
    /// <summary>US Government Texas.</summary>
    public const string USGovTexas = "usgovtexas";
    /// <summary>US Government Department of Defense East.</summary>
    public const string USDodEast = "usdodeast";
    /// <summary>US Government Department of Defense Central.</summary>
    public const string USDodCentral = "usdodcentral";
    /// <summary>US SEC East.</summary>
    public const string USSecEast = "usseceast";
    /// <summary>US SEC West.</summary>
    public const string USSecWest = "ussecwest";
    /// <summary>South Africa West.</summary>
    public const string SouthAfricaWest = "southafricawest";
    /// <summary>South Africa North.</summary>
    public const string SouthAfricaNorth = "southafricanorth";
    /// <summary>UAE Central.</summary>
    public const string UAECentral = "uaecentral";
    /// <summary>UAE North.</summary>
    public const string UAENorth = "uaenorth";
    /// <summary>Central US EUAP.</summary>
    public const string CentralUSEuap = "centraluseuap";
    /// <summary>East US 2 EUAP.</summary>
    public const string EastUS2Euap = "eastus2euap";
    /// <summary>North Europe 2.</summary>
    public const string NorthEurope2 = "northeurope2";
    /// <summary>East Europe.</summary>
    public const string EastEurope = "easteurope";
    /// <summary>APAC Southeast 2.</summary>
    public const string ApacSoutheast2 = "apacsoutheast2";
    /// <summary>UK South 2.</summary>
    public const string UKSouth2 = "uksouth2";
    /// <summary>UK North.</summary>
    public const string UKNorth = "uknorth";
    /// <summary>East US STG.</summary>
    public const string EastUSStg = "eastusstg";
    /// <summary>South Central US STG.</summary>
    public const string SouthCentralUSStg = "southcentralusstg";
    /// <summary>Norway East.</summary>
    public const string NorwayEast = "norwayeast";
    /// <summary>Norway West.</summary>
    public const string NorwayWest = "norwaywest";
    /// <summary>US Government Wyoming.</summary>
    public const string USGovWyoming = "usgovwyoming";
    /// <summary>US Government Department of Defense Southwest.</summary>
    public const string USDodSouthwest = "usdodsouthwest";
    /// <summary>US Government Department of Defense West Central.</summary>
    public const string USDodWestCentral = "usdodwestcentral";
    /// <summary>US Government Department of Defense South Central.</summary>
    public const string USDodSouthCentral = "usdodsouthcentral";
    /// <summary>China East 2.</summary>
    public const string ChinaEast2 = "chinaeast2";
    /// <summary>China North 2.</summary>
    public const string ChinaNorth2 = "chinanorth2";
    /// <summary>US NAT East.</summary>
    public const string USNatEast = "usnateast";
    /// <summary>US NAT West.</summary>
    public const string USNatWest = "usnatwest";
    /// <summary>China North 10.</summary>
    public const string ChinaNorth10 = "chinanorth10";
    /// <summary>Sweden Central.</summary>
    public const string SwedenCentral = "swedencentral";
    /// <summary>Sweden South.</summary>
    public const string SwedenSouth = "swedensouth";
    /// <summary>Korea South 2.</summary>
    public const string KoreaSouth2 = "koreasouth2";
    /// <summary>US SEC West Central.</summary>
    public const string USSecWestCentral = "ussecwestcentral";
    /// <summary>Austria East.</summary>
    public const string AustriaEast = "austriaeast";
    /// <summary>Belgium Central.</summary>
    public const string BelgiumCentral = "belgiumcentral";
    /// <summary>BLEU France Central.</summary>
    public const string BleuFranceCentral = "bleufrancecentral";
    /// <summary>BLEU France South.</summary>
    public const string BleuFranceSouth = "bleufrancesouth";
    /// <summary>Brazil Southeast.</summary>
    public const string BrazilSoutheast = "brazilsoutheast";
    /// <summary>Chile Central.</summary>
    public const string ChileCentral = "chilecentral";
    /// <summary>China East 3.</summary>
    public const string ChinaEast3 = "chinaeast3";
    /// <summary>China North 3.</summary>
    public const string ChinaNorth3 = "chinanorth3";
    /// <summary>Delos Cloud Germany Central.</summary>
    public const string DelosCloudGermanyCentral = "deloscloudgermanycentral";
    /// <summary>Delos Cloud Germany North.</summary>
    public const string DelosCloudGermanyNorth = "deloscloudgermanynorth";
    /// <summary>Denmark East.</summary>
    public const string DenmarkEast = "denmarkeast";
    /// <summary>East US 3.</summary>
    public const string EastUS3 = "eastus3";
    /// <summary>East US SLV.</summary>
    public const string EastUSSlv = "eastusslv";
    /// <summary>India South Central.</summary>
    public const string IndiaSouthCentral = "indiasouthcentral";
    /// <summary>Indonesia Central.</summary>
    public const string IndonesiaCentral = "indonesiacentral";
    /// <summary>Israel Central.</summary>
    public const string IsraelCentral = "israelcentral";
    /// <summary>Israel Northwest.</summary>
    public const string IsraelNorthwest = "israelnorthwest";
    /// <summary>Italy North.</summary>
    public const string ItalyNorth = "italynorth";
    /// <summary>Jio India Central.</summary>
    public const string JioIndiaCentral = "jioindiacentral";
    /// <summary>Jio India West.</summary>
    public const string JioIndiaWest = "jioindiawest";
    /// <summary>Malaysia South.</summary>
    public const string MalaysiaSouth = "malaysiasouth";
    /// <summary>Malaysia West.</summary>
    public const string MalaysiaWest = "malaysiawest";
    /// <summary>Mexico Central.</summary>
    public const string MexicoCentral = "mexicocentral";
    /// <summary>New Zealand North.</summary>
    public const string NewZealandNorth = "newzealandnorth";
    /// <summary>Northeast US 5.</summary>
    public const string NortheastUS5 = "northeastus5";
    /// <summary>Poland Central.</summary>
    public const string PolandCentral = "polandcentral";
    /// <summary>Qatar Central.</summary>
    public const string QatarCentral = "qatarcentral";
    /// <summary>Singapore Central.</summary>
    public const string SingaporeCentral = "singaporecentral";
    /// <summary>Singapore North.</summary>
    public const string SingaporeNorth = "singaporenorth";
    /// <summary>South Central US 2.</summary>
    public const string SouthCentralUS2 = "southcentralus2";
    /// <summary>Southeast US.</summary>
    public const string SoutheastUS = "southeastus";
    /// <summary>Southeast US 3.</summary>
    public const string SoutheastUS3 = "southeastus3";
    /// <summary>Southeast US 5.</summary>
    public const string SoutheastUS5 = "southeastus5";
    /// <summary>Southwest US.</summary>
    public const string SouthwestUS = "southwestus";
    /// <summary>Spain Central.</summary>
    public const string SpainCentral = "spaincentral";
    /// <summary>Taiwan North.</summary>
    public const string TaiwanNorth = "taiwannorth";
    /// <summary>Taiwan Northwest.</summary>
    public const string TaiwanNorthwest = "taiwannorthwest";
    /// <summary>West US 3.</summary>
    public const string WestUS3 = "westus3";
}