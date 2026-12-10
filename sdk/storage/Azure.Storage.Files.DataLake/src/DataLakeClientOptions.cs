// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.Storage.Blobs;
using Azure.Storage.Files.DataLake.Models;
using Azure.Storage.Shared;
using Microsoft.Extensions.Configuration;

namespace Azure.Storage.Files.DataLake
{
    /// <summary>
    /// Provides the client configuration options for connecting to Azure Data Lake service.
    /// </summary>
    public partial class DataLakeClientOptions : ClientOptions, ISupportsTenantIdChallenges
    {
        /// <summary>
        /// The Latest service version supported by this client library.
        /// </summary>
        internal const ServiceVersion LatestVersion = StorageVersionExtensions.LatestVersion;

        /// <summary>
        /// The versions of Azure Data Lake Sevice supported by this client
        /// library.  For more, see
        /// <see href="https://docs.microsoft.com/en-us/rest/api/storageservices/versioning-for-the-azure-storage-services">
        /// Versioning for the Azure Storage services</see>.
        /// </summary>
        public enum ServiceVersion
        {
#pragma warning disable CA1707 // Identifiers should not contain underscores
            /// <summary>
            /// The 2019-02-02 service version described at
            /// <see href="https://docs.microsoft.com/en-us/rest/api/storageservices/version-2019-02-02">
            /// Version 2019-02-02</see>
            /// </summary>
            V2019_02_02 = 1,

            /// <summary>
            /// The 2019-07-07 service version described at
            /// <see href="https://docs.microsoft.com/en-us/rest/api/storageservices/version-2019-07-07">
            /// Version 2019-07-07</see>
            /// </summary>
            V2019_07_07 = 2,

            /// <summary>
            /// The 2019-12-12 service version.
            /// </summary>
            V2019_12_12 = 3,

            /// <summary>
            /// The 2020-02-10 service version.
            /// </summary>
            V2020_02_10 = 4,

            /// <summary>
            /// The 2020-04-08 service version.
            /// </summary>
            V2020_04_08 = 5,

            /// <summary>
            /// The 2020-06-12 service version.
            /// </summary>
            V2020_06_12 = 6,

            /// <summary>
            /// The 2020-08-14 service version.
            /// </summary>
            V2020_08_04 = 7,

            /// <summary>
            /// The 2020-10-02 service version.
            /// </summary>
            V2020_10_02 = 8,

            /// <summary>
            /// The 2020-12-06 service version.
            /// </summary>
            V2020_12_06 = 9,

            /// <summary>
            /// The 2021-02-12 service version.
            /// </summary>
            V2021_02_12 = 10,

            /// <summary>
            /// The 2021-04-10 serivce version.
            /// </summary>
            V2021_04_10 = 11,

            /// <summary>
            /// The 2021-06-08 service version.
            /// </summary>
            V2021_06_08 = 12,

            /// <summary>
            /// The 2021-08-06 service version.
            /// </summary>
            V2021_08_06 = 13,

            /// <summary>
            /// The 2021-10-04 service version.
            /// </summary>
            V2021_10_04 = 14,

            /// <summary>
            /// The 2021-12-02 service version.
            /// </summary>
            V2021_12_02 = 15,

            /// <summary>
            /// The 2022-11-02 service version.
            /// </summary>
            V2022_11_02 = 16,

            /// <summary>
            /// The 2023-01-03 service version.
            /// </summary>
            V2023_01_03 = 17,

            /// <summary>
            /// The 2023-05-03 service version.
            /// </summary>
            V2023_05_03 = 18,

            /// <summary>
            /// The 2023-08-03 service version.
            /// </summary>
            V2023_08_03 = 19,

            /// <summary>
            /// The 2023-11-03 service version.
            /// </summary>
            V2023_11_03 = 20,

            /// <summary>
            /// The 2024-02-04 service version.
            /// </summary>
            V2024_02_04 = 21,

            /// <summary>
            /// The 2024-05-04 service version.
            /// </summary>
            V2024_05_04 = 22,

            /// <summary>
            /// The 2024-08-04 service version.
            /// </summary>
            V2024_08_04 = 23,

            /// <summary>
            /// The 2024-11-04 service version.
            /// </summary>
            V2024_11_04 = 24,

            /// <summary>
            /// The 2025-01-05 service version.
            /// </summary>
            V2025_01_05 = 25,

            /// <summary>
            /// The 2025-05-05 service version.
            /// </summary>
            V2025_05_05 = 26,

            /// <summary>
            /// The 2025-07-05 service version.
            /// </summary>
            V2025_07_05 = 27,

            /// <summary>
            /// The 2025-11-05 service version.
            /// </summary>
            V2025_11_05 = 28,

            /// <summary>
            /// The 2026-02-06 service version.
            /// </summary>
            V2026_02_06 = 29,

            /// <summary>
            /// The 2026-04-06 service version.
            /// </summary>
            V2026_04_06 = 30,

            /// <summary>
            /// The 2026-06-06 service version.
            /// </summary>
            V2026_06_06 = 31,

            /// <summary>
            /// The 2026-10-06 service version.
            /// </summary>
            V2026_10_06 = 32,

            /// <summary>
            /// The 2026-12-06 service version.
            /// </summary>
            V2026_12_06 = 33,

            /// <summary>
            /// The 2027-03-07 service version.
            /// </summary>
            V2027_03_07 = 34,

            /// <summary>
            /// The 2027-05-07 service version.
            /// </summary>
            V2027_05_07 = 35
#pragma warning restore CA1707 // Identifiers should not contain underscores
        }

        /// <summary>
        /// Gets the <see cref="ServiceVersion"/> of the service API used when
        /// making requests.  For more, see
        /// <see href="https://docs.microsoft.com/en-us/rest/api/storageservices/versioning-for-the-azure-storage-services">
        /// Versioning for the Azure Storage services</see>.
        /// </summary>
        public ServiceVersion Version { get; }

        /// <summary>
        /// Gets the <see cref="CustomerProvidedKey"/> to be used when making requests.
        /// </summary>
        public DataLakeCustomerProvidedKey? CustomerProvidedKey { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DataLakeClientOptions"/>
        /// class.
        /// </summary>
        /// <param name="version">
        /// The <see cref="ServiceVersion"/> of the service API used when
        /// making requests.
        /// </param>
        public DataLakeClientOptions(ServiceVersion version = LatestVersion)
        {
            if (ServiceVersion.V2019_02_02 <= version
                && version <= StorageVersionExtensions.MaxVersion)
            {
                Version = version;
            }
            else
            {
                throw Errors.VersionNotSupported(nameof(version));
            }

            this.Initialize();
            AddHeadersAndQueryParameters();
            this.AddPolicy(DataLocalityPolicy.Shared, HttpPipelinePosition.PerCall);
        }

        /// <summary> Initializes a new instance of DataLakeClientOptions from configuration. </summary>
        /// <param name="section"> The configuration section. </param>
        [Experimental("SCME0002")]
        internal DataLakeClientOptions(IConfigurationSection section) : base(section, null)
        {
            Version = LatestVersion;
            if (section is null || !section.Exists())
            {
                return;
            }
            if (section["Version"] is string version && TryGetServiceVersion(version, out ServiceVersion serviceVersion))
            {
                Version = serviceVersion;
            }
            if (section["CustomerProvidedKey"] is string customerProvidedKey)
            {
                CustomerProvidedKey = new DataLakeCustomerProvidedKey(customerProvidedKey);
            }
            if (Uri.TryCreate(section["GeoRedundantSecondaryUri"], UriKind.Absolute, out Uri geoRedundantSecondaryUri))
            {
                GeoRedundantSecondaryUri = geoRedundantSecondaryUri;
            }
            if (bool.TryParse(section["EnableTenantDiscovery"], out bool enableTenantDiscovery))
            {
                EnableTenantDiscovery = enableTenantDiscovery;
            }
            if (section["Audience"] is string audience)
            {
                Audience = new DataLakeAudience(audience);
            }
            if (int.TryParse(section["DefaultRequestPriority"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int requestPriority))
            {
                DefaultRequestPriority = requestPriority;
            }
            this.Initialize();
            AddHeadersAndQueryParameters();
            this.AddPolicy(DataLocalityPolicy.Shared, HttpPipelinePosition.PerCall);
        }

        /// <summary>
        /// Gets or sets the secondary storage <see cref="Uri"/> that can be read from for the storage account if the
        /// account is enabled for RA-GRS.
        ///
        /// If this property is set, the secondary Uri will be used for GET or HEAD requests during retries.
        /// If the status of the response from the secondary Uri is a 404, then subsequent retries for
        /// the request will not use the secondary Uri again, as this indicates that the resource
        /// may not have propagated there yet. Otherwise, subsequent retries will alternate back and forth
        /// between primary and secondary Uri.
        /// </summary>
        public Uri GeoRedundantSecondaryUri { get; set; }

        /// <inheritdoc />
        public bool EnableTenantDiscovery { get; set; }

        /// <summary>
        /// Transfer validation options to be applied to blob transfers from this client.
        /// </summary>
        public TransferValidationOptions TransferValidation { get; } = new();

        /// <summary>
        /// Gets or sets the default priority, from 0 through 7, that the service should apply to
        /// every request sent by clients created with these options.
        /// Priority <c>0</c> is the highest priority, <c>3</c> is the service default, and <c>7</c> is the lowest priority.
        /// Values outside this range do not cause requests to fail; the service uses
        /// a default priority of 3 instead.
        /// If not set, no priority is sent and the service default applies.
        /// To send requests with different priorities, create separate clients with
        /// different options.
        /// </summary>
        public int? DefaultRequestPriority { get; set; }

        /// <summary>
        /// Add headers and query parameters in <see cref="DiagnosticsOptions.LoggedHeaderNames"/> and <see cref="DiagnosticsOptions.LoggedQueryParameters"/>
        /// </summary>
        private void AddHeadersAndQueryParameters()
        {
            // Data Lake headers
            Diagnostics.LoggedHeaderNames.Add("x-ms-properties");
            Diagnostics.LoggedHeaderNames.Add("x-ms-client-request-id");
            Diagnostics.LoggedHeaderNames.Add("If-Modified-Since");
            Diagnostics.LoggedHeaderNames.Add("If-Unmodified-Since");
            Diagnostics.LoggedHeaderNames.Add("If-Match");
            Diagnostics.LoggedHeaderNames.Add("If-None-Match");
            Diagnostics.LoggedHeaderNames.Add("x-ms-rename-source");
            Diagnostics.LoggedHeaderNames.Add("x-ms-source-lease-id");
            Diagnostics.LoggedHeaderNames.Add("x-ms-permissions");
            Diagnostics.LoggedHeaderNames.Add("x-ms-umask");
            Diagnostics.LoggedHeaderNames.Add("x-ms-owner");
            Diagnostics.LoggedHeaderNames.Add("x-ms-group");
            Diagnostics.LoggedHeaderNames.Add("x-ms-acl");

            // Data Lake query parameters
            Diagnostics.LoggedQueryParameters.Add("recursive");
            Diagnostics.LoggedQueryParameters.Add("resource");
            Diagnostics.LoggedQueryParameters.Add("action");
            Diagnostics.LoggedQueryParameters.Add("position");
            Diagnostics.LoggedQueryParameters.Add("retainUncommittedData");
            Diagnostics.LoggedQueryParameters.Add("close");
            Diagnostics.LoggedQueryParameters.Add("timeout");
            Diagnostics.LoggedQueryParameters.Add("directory");
            Diagnostics.LoggedQueryParameters.Add("continuation");
            Diagnostics.LoggedQueryParameters.Add("upn");
            Diagnostics.LoggedQueryParameters.Add("maxResults");
            Diagnostics.LoggedQueryParameters.Add("mode");

            // Blob headers
            Diagnostics.LoggedHeaderNames.Add("Access-Control-Allow-Origin");
            Diagnostics.LoggedHeaderNames.Add("x-ms-date");
            Diagnostics.LoggedHeaderNames.Add("x-ms-error-code");
            Diagnostics.LoggedHeaderNames.Add("x-ms-request-id");
            Diagnostics.LoggedHeaderNames.Add("x-ms-version");
            Diagnostics.LoggedHeaderNames.Add("Accept-Ranges");
            Diagnostics.LoggedHeaderNames.Add("Content-Disposition");
            Diagnostics.LoggedHeaderNames.Add("Content-Encoding");
            Diagnostics.LoggedHeaderNames.Add("Content-Language");
            Diagnostics.LoggedHeaderNames.Add("Content-MD5");
            Diagnostics.LoggedHeaderNames.Add("Content-Range");
            Diagnostics.LoggedHeaderNames.Add("Vary");
            Diagnostics.LoggedHeaderNames.Add("x-ms-content-crc64");
            Diagnostics.LoggedHeaderNames.Add("x-ms-copy-action");
            Diagnostics.LoggedHeaderNames.Add("x-ms-copy-completion-time");
            Diagnostics.LoggedHeaderNames.Add("x-ms-copy-id");
            Diagnostics.LoggedHeaderNames.Add("x-ms-copy-progress");
            Diagnostics.LoggedHeaderNames.Add("x-ms-copy-status");
            Diagnostics.LoggedHeaderNames.Add("x-ms-has-immutability-policy");
            Diagnostics.LoggedHeaderNames.Add("x-ms-has-legal-hold");
            Diagnostics.LoggedHeaderNames.Add("x-ms-lease-state");
            Diagnostics.LoggedHeaderNames.Add("x-ms-lease-status");
            Diagnostics.LoggedHeaderNames.Add("x-ms-range");
            Diagnostics.LoggedHeaderNames.Add("x-ms-request-server-encrypted");
            Diagnostics.LoggedHeaderNames.Add("x-ms-server-encrypted");
            Diagnostics.LoggedHeaderNames.Add("x-ms-snapshot");
            Diagnostics.LoggedHeaderNames.Add("x-ms-source-range");
            Diagnostics.LoggedHeaderNames.Add("x-ms-access-tier");
            Diagnostics.LoggedHeaderNames.Add("x-ms-access-tier-change-time");
            Diagnostics.LoggedHeaderNames.Add("x-ms-access-tier-inferred");
            Diagnostics.LoggedHeaderNames.Add("x-ms-account-kind");
            Diagnostics.LoggedHeaderNames.Add("x-ms-archive-status");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-append-offset");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-cache-control");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-committed-block-count");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-condition-appendpos");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-condition-maxsize");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-content-disposition");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-content-encoding");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-content-language");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-content-length");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-content-md5");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-content-type");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-public-access");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-sequence-number");
            Diagnostics.LoggedHeaderNames.Add("x-ms-blob-type");
            Diagnostics.LoggedHeaderNames.Add("x-ms-copy-destination-snapshot");
            Diagnostics.LoggedHeaderNames.Add("x-ms-creation-time");
            Diagnostics.LoggedHeaderNames.Add("x-ms-default-encryption-scope");
            Diagnostics.LoggedHeaderNames.Add("x-ms-delete-snapshots");
            Diagnostics.LoggedHeaderNames.Add("x-ms-delete-type-permanent");
            Diagnostics.LoggedHeaderNames.Add("x-ms-deny-encryption-scope-override");
            Diagnostics.LoggedHeaderNames.Add("x-ms-encryption-algorithm");
            Diagnostics.LoggedHeaderNames.Add("x-ms-if-sequence-number-eq");
            Diagnostics.LoggedHeaderNames.Add("x-ms-if-sequence-number-le");
            Diagnostics.LoggedHeaderNames.Add("x-ms-if-sequence-number-lt");
            Diagnostics.LoggedHeaderNames.Add("x-ms-incremental-copy");
            Diagnostics.LoggedHeaderNames.Add("x-ms-lease-action");
            Diagnostics.LoggedHeaderNames.Add("x-ms-lease-break-period");
            Diagnostics.LoggedHeaderNames.Add("x-ms-lease-duration");
            Diagnostics.LoggedHeaderNames.Add("x-ms-lease-id");
            Diagnostics.LoggedHeaderNames.Add("x-ms-lease-time");
            Diagnostics.LoggedHeaderNames.Add("x-ms-page-write");
            Diagnostics.LoggedHeaderNames.Add("x-ms-proposed-lease-id");
            Diagnostics.LoggedHeaderNames.Add("x-ms-range-get-content-md5");
            Diagnostics.LoggedHeaderNames.Add("x-ms-rehydrate-priority");
            Diagnostics.LoggedHeaderNames.Add("x-ms-sequence-number-action");
            Diagnostics.LoggedHeaderNames.Add("x-ms-sku-name");
            Diagnostics.LoggedHeaderNames.Add("x-ms-source-content-md5");
            Diagnostics.LoggedHeaderNames.Add("x-ms-source-if-match");
            Diagnostics.LoggedHeaderNames.Add("x-ms-source-if-modified-since");
            Diagnostics.LoggedHeaderNames.Add("x-ms-source-if-none-match");
            Diagnostics.LoggedHeaderNames.Add("x-ms-source-if-unmodified-since");
            Diagnostics.LoggedHeaderNames.Add("x-ms-tag-count");
            Diagnostics.LoggedHeaderNames.Add("x-ms-encryption-key-sha256");

            // Blob query parameters
            Diagnostics.LoggedQueryParameters.Add("comp");
            Diagnostics.LoggedQueryParameters.Add("maxresults");
            Diagnostics.LoggedQueryParameters.Add("rscc");
            Diagnostics.LoggedQueryParameters.Add("rscd");
            Diagnostics.LoggedQueryParameters.Add("rsce");
            Diagnostics.LoggedQueryParameters.Add("rscl");
            Diagnostics.LoggedQueryParameters.Add("rsct");
            Diagnostics.LoggedQueryParameters.Add("se");
            Diagnostics.LoggedQueryParameters.Add("si");
            Diagnostics.LoggedQueryParameters.Add("sip");
            Diagnostics.LoggedQueryParameters.Add("sp");
            Diagnostics.LoggedQueryParameters.Add("spr");
            Diagnostics.LoggedQueryParameters.Add("sr");
            Diagnostics.LoggedQueryParameters.Add("srt");
            Diagnostics.LoggedQueryParameters.Add("ss");
            Diagnostics.LoggedQueryParameters.Add("st");
            Diagnostics.LoggedQueryParameters.Add("sv");
            Diagnostics.LoggedQueryParameters.Add("include");
            Diagnostics.LoggedQueryParameters.Add("marker");
            Diagnostics.LoggedQueryParameters.Add("prefix");
            Diagnostics.LoggedQueryParameters.Add("copyid");
            Diagnostics.LoggedQueryParameters.Add("restype");
            Diagnostics.LoggedQueryParameters.Add("blockid");
            Diagnostics.LoggedQueryParameters.Add("blocklisttype");
            Diagnostics.LoggedQueryParameters.Add("delimiter");
            Diagnostics.LoggedQueryParameters.Add("prevsnapshot");
            Diagnostics.LoggedQueryParameters.Add("ske");
            Diagnostics.LoggedQueryParameters.Add("skoid");
            Diagnostics.LoggedQueryParameters.Add("sks");
            Diagnostics.LoggedQueryParameters.Add("skt");
            Diagnostics.LoggedQueryParameters.Add("sktid");
            Diagnostics.LoggedQueryParameters.Add("skv");
            Diagnostics.LoggedQueryParameters.Add("snapshot");
        }

        /// <summary>
        /// Create an HttpPipeline from DataLakeClientOptions.
        /// </summary>
        /// <param name="authentication">Optional authentication policy.</param>
        /// <returns>An HttpPipeline to use for Storage requests.</returns>
        internal HttpPipeline Build(HttpPipelinePolicy authentication = null)
        {
            return this.Build(authentication, GeoRedundantSecondaryUri);
        }

        /// <summary>
        /// Create an HttpPipeline from DataLakeClientOptions.
        /// </summary>
        /// <param name="credentials">Optional authentication credentials.</param>
        /// <returns>An HttpPipeline to use for Storage requests.</returns>
        internal HttpPipeline Build(object credentials)
        {
            return this.Build(credentials, GeoRedundantSecondaryUri);
        }

        /// <summary>
        /// Options for configuring session token authentication for blob operations.
        /// Note: Session token authentication currently only applies when using TokenCredentials for Blob Download operations.
        /// </summary>
        public Blobs.Models.SessionOptions SessionOptions { get; set; }

        /// <summary>
        /// Gets or sets the Audience to use for authentication with Azure Active Directory (AAD). The audience is not considered when using a shared key.
        /// </summary>
        /// <value>If <c>null</c>, <see cref="DataLakeAudience.DefaultAudience" /> will be assumed.</value>
        public DataLakeAudience? Audience { get; set; }

        internal static bool TryGetServiceVersion(string version, out ServiceVersion serviceVersion)
        {
            serviceVersion = ServiceVersion.V2019_02_02;
            switch (version)
            {
                case "2019-02-02":
                    serviceVersion = ServiceVersion.V2019_02_02;
                    return true;
                case "2019-07-07":
                    serviceVersion = ServiceVersion.V2019_07_07;
                    return true;
                case "2019-12-12":
                    serviceVersion = ServiceVersion.V2019_12_12;
                    return true;
                case "2020-02-10":
                    serviceVersion = ServiceVersion.V2020_02_10;
                    return true;
                case "2020-04-08":
                    serviceVersion = ServiceVersion.V2020_04_08;
                    return true;
                case "2020-06-12":
                    serviceVersion = ServiceVersion.V2020_06_12;
                    return true;
                case "2020-08-04":
                    serviceVersion = ServiceVersion.V2020_08_04;
                    return true;
                case "2020-10-02":
                    serviceVersion = ServiceVersion.V2020_10_02;
                    return true;
                case "2020-12-06":
                    serviceVersion = ServiceVersion.V2020_12_06;
                    return true;
                case "2021-02-12":
                    serviceVersion = ServiceVersion.V2021_02_12;
                    return true;
                case "2021-04-10":
                    serviceVersion = ServiceVersion.V2021_04_10;
                    return true;
                case "2021-06-08":
                    serviceVersion = ServiceVersion.V2021_06_08;
                    return true;
                case "2021-08-06":
                    serviceVersion = ServiceVersion.V2021_08_06;
                    return true;
                case "2021-10-04":
                    serviceVersion = ServiceVersion.V2021_10_04;
                    return true;
                case "2021-12-02":
                    serviceVersion = ServiceVersion.V2021_12_02;
                    return true;
                case "2022-11-02":
                    serviceVersion = ServiceVersion.V2022_11_02;
                    return true;
                case "2023-01-03":
                    serviceVersion = ServiceVersion.V2023_01_03;
                    return true;
                case "2023-05-03":
                    serviceVersion = ServiceVersion.V2023_05_03;
                    return true;
                case "2023-08-03":
                    serviceVersion = ServiceVersion.V2023_08_03;
                    return true;
                case "2023-11-03":
                    serviceVersion = ServiceVersion.V2023_11_03;
                    return true;
                case "2024-02-04":
                    serviceVersion = ServiceVersion.V2024_02_04;
                    return true;
                case "2024-05-04":
                    serviceVersion = ServiceVersion.V2024_05_04;
                    return true;
                case "2024-08-04":
                    serviceVersion = ServiceVersion.V2024_08_04;
                    return true;
                case "2024-11-04":
                    serviceVersion = ServiceVersion.V2024_11_04;
                    return true;
                case "2025-01-05":
                    serviceVersion = ServiceVersion.V2025_01_05;
                    return true;
                case "2025-05-05":
                    serviceVersion = ServiceVersion.V2025_05_05;
                    return true;
                case "2025-07-05":
                    serviceVersion = ServiceVersion.V2025_07_05;
                    return true;
                case "2025-11-05":
                    serviceVersion = ServiceVersion.V2025_11_05;
                    return true;
                case "2026-02-06":
                    serviceVersion = ServiceVersion.V2026_02_06;
                    return true;
                case "2026-04-06":
                    serviceVersion = ServiceVersion.V2026_04_06;
                    return true;
                case "2026-06-06":
                    serviceVersion = ServiceVersion.V2026_06_06;
                    return true;
                case "2026-10-06":
                    serviceVersion = ServiceVersion.V2026_10_06;
                    return true;
                case "2026-12-06":
                    serviceVersion = ServiceVersion.V2026_12_06;
                    return true;
                case "2027-03-07":
                    serviceVersion = ServiceVersion.V2027_03_07;
                    return true;
                case "2027-05-07":
                    serviceVersion = ServiceVersion.V2027_05_07;
                    return true;
                default:
                    return false;
            }
        }
    }
}
