# Release History

## 12.29.0-beta.3 (Unreleased)

### Features Added

### Breaking Changes
- `ShareSasBuilder.ToSasQueryParameters` and the `GenerateSasUri`/`GenerateUserDelegationSasUri` methods now throw an `ArgumentException` when a string value included in the SAS string-to-sign contains a newline (`\n`) character. This includes the share name and file path, the account name, raw permissions, `Identifier`, the response header overrides (`CacheControl`, `ContentDisposition`, `ContentEncoding`, `ContentLanguage`, `ContentType`), `DelegatedUserObjectId`, and the `UserDelegationKey` signed fields. Newlines are the string-to-sign field separator, so such values could previously produce a malformed SAS.

### Bugs Fixed

### Other Changes

## 12.29.0-beta.2 (2026-11-19)

### Bugs Fixed

- Fixed SAS builder/client share and path name validation to use ordinal comparisons in `ShareClient`, `ShareDirectoryClient`, and `ShareFileClient`, so culture-equivalent but service-distinct Unicode names are rejected when generating SAS URIs.
- Fixed an issue where conditional create/write flows using structured-message upload validation could classify `409 *AlreadyExists` responses as non-errors, potentially resulting in `InvalidDataException` instead of the expected `RequestFailedException`.

## 12.28.1 (2026-11-19)

### Bugs Fixed

- Fixed SAS timestamp handling for non-UTC `DateTimeOffset` values. SAS times are now normalized to UTC before formatting/signing, preventing unintended validity windows in st/se (Start Time, Expiry Time) and related delegation key fields. Affected APIs include:
  - `ShareClient.GenerateSasUri(...)`
  - `ShareClient.GenerateUserDelegationSasUri(...)`
  - `ShareDirectoryClient.GenerateSasUri(...)`
  - `ShareFileClient.GenerateSasUri(...)`
  - `ShareFileClient.GenerateUserDelegationSasUri(...)`
  - `ShareServiceClient.GenerateAccountSasUri(...)`
  - `ShareSasBuilder`
- Fixed SAS builder/client share and path name validation to use ordinal comparisons in `ShareClient`, `ShareDirectoryClient`, and `ShareFileClient`, so culture-equivalent but service-distinct Unicode names are rejected when generating SAS URIs.
- Fixed an issue where conditional create/write flows using structured-message upload validation could classify `409 *AlreadyExists` responses as non-errors, potentially resulting in `InvalidDataException` instead of the expected `RequestFailedException`.

## 12.29.0-beta.1 (2026-11-05)

### Features Added
- Added support for `ShareFileClient` and `ShareDirectoryClient` constructed using File Id-based URLs. `ShareFileClient` constructed via File Id-based URLs can only perform `GetProperties` and `GetFileLinks` operations currently. `ShareDirectoryClient` constructed via File Id-based URLs can only perform `GetProperties` operation currently.
- Added support for `ShareFileClient.GetFileLinks` and `ShareFileClient.GetFileLinksAsync` operations. These operations are only supported for clients constructed using File Id-based URLs and not path-based URLs.
- Added support for `ShareProperties.CreatedOn` for `ShareServiceClient.GetShare`, `ShareServiceClient.GetShareAsync`, `ShareClient.GetProperties`, and `ShareClient.GetPropertiesAsync` operations.
- Added support for `ShareProperties.EnableChangeFeed`, `ShareProperties.ChangeFeedRetentionInDays`, and `ShareProperties.ChangeFeedBlobContainerName` for `ShareClient.GetProperties` and `ShareClient.GetPropertiesAsync` operations.
- Added support for `ShareSetPropertiesOptions.EnableChangeFeed` and `ShareSetPropertiesOptions.ChangeFeedRetentionInDays` for `ShareClient.SetProperties` and `ShareClient.SetPropertiesAsync` operations.
- Added support for `ShareCreateOptions.EnableChangeFeed` and `ShareCreateOptions.ChangeFeedRetentionInDays` for `ShareClient.Create` and `ShareClient.CreateAsync` operations.

### Bugs Fixed
- Fixed SAS timestamp handling for non-UTC `DateTimeOffset` values. SAS times are now normalized to UTC before formatting/signing, preventing unintended validity windows in st/se (Start Time, Expiry Time) and related delegation key fields. Affected APIs include:
  - `ShareClient.GenerateSasUri(...)`
  - `ShareClient.GenerateUserDelegationSasUri(...)`
  - `ShareDirectoryClient.GenerateSasUri(...)`
  - `ShareFileClient.GenerateSasUri(...)`
  - `ShareFileClient.GenerateUserDelegationSasUri(...)`
  - `ShareServiceClient.GenerateAccountSasUri(...)`
  - `ShareSasBuilder`

## 12.28.0 (2026-09-28)

### Features Added
- Includes all features from 12.28.0-beta.1

## 12.28.0-beta.1 (2026-07-21)

### Features Added
- Added support for service version 2026-10-06.
- Added `ShareFileClient.GetAllRangeList()`, `GetAllRangeListAsync()`, `GetAllRangeListDiff()`, and `GetAllRangeListDiffAsync()`.

## 12.27.1 (2026-06-23)

### Bugs Fixed
- Fixed an issue where the `GenerateUserDelegationSasUri` convenience methods on Share clients did not honor the `DelegatedUserObjectId` property set on the supplied `ShareSasBuilder`.

## 12.27.0 (2026-06-04)

### Features Added
- Includes all features from 12.27.0-beta.1

## 12.26.0 (2026-05-12)

### Features Added
- Includes all features from 12.26.0-beta.1

### Bugs Fixed
- Fixed issue where the `TokenRequestContext.Scopes` contained a double slash (e.g. `https://storage.azure.com//.default`) when using `TokenCredential` authentication. (#58295)

## 12.27.0-beta.1 (2026-03-24)

### Features Added
- Added support for service version 2026-06-06.
- Added support for uploading up to 4 MiB of data with ShareFileClient.Create() and .CreateAsync().

## 12.26.0-beta.1 (2026-01-20)

### Features Added
- Added support for service version 2026-04-06.
- Added support for Content Validation via Structured Message
- Added cross-tenant support for Principal-Bound User Delegation SAS.
- Added support for Files Provisioned V2 Guardrails

### Other Changes
- Changed the default concurrency upload count from 5 to Math.Clamp(Environment.ProcessorCount * 2, 8, 32). This controls the maximum number of concurrent tasks that will be used during large uploads, and this change should result in higher throughput for these operations by default in most environments. This can be reverted by enabling "Azure.Storage.UseLegacyDefaultConcurrency" in the AppContext switch or "AZURE_STORAGE_USE_LEGACY_DEFAULT_CONCURRENCY" in the environment variable.

## 12.25.0 (2026-01-08)

### Features Added
- Includes all features from 12.25.0-beta.1

## 12.25.0-beta.1 (2025-11-17)

### Features Added
- Added support for service version 2026-02-06.
- Added support for User Delegation SAS.
- Added support for Principal-Bound Identity User Delegation SAS.
- Added support for the ShareServiceProperties.Protocol.SMB.EncryptionInTransit parameter on ShareServiceClient.SetProperties() and .SetPropertiesAsync().

## 12.24.0 (2025-10-13)

### Features Added
- Includes all features from 12.24.0-beta.1

## 12.23.0 (2025-07-14)

### Features Added
- Includes all features from 12.23.0-beta.1

## 12.24.0-beta.1 (2025-06-09)

### Features Added
- Added support for service version 2025-11-05.
- Added `ShareErrorCode.ShareSnapshotNotFound`.
- Added more useful error message when the SDK encounters an x-ms-version mis-match issue.

## 12.23.0-beta.1 (2025-05-06)

### Features Added
- Added support for service version 2025-07-05.
- Added the `ShareFileClient.CreateSymbolicLink()`, `.CreateSymbolicLinkAsync()`, `.GetSymbolicLink()`, and `.GetSymbolicLinkAsync()` APIs.

## 12.22.0 (2025-03-11)

### Features Added
- Includes all features from 12.22.0-beta.1
- Added the following Client Builders: `AddShareServiceClient(Uri, Azure.SasCredential)`, `AddShareServiceClient(Uri, TokenCredential)`

### Bugs Fixed
- Fixed bug where a `ShareServiceClient`, `ShareClient`, `ShareDirectoryClient`, `ShareFileClient` created with a connection string with an account name specified (e.g. "AccountName=..;"), the account name was not populated on the Storage Clients if the account name was not also specified in the endpoint. (#42925)
- Fixed bug where a `ShareServiceClient`, `ShareClient`, `ShareDirectoryClient`, `ShareFileClient` created with a `StorageSharedKeyCredential`, the account name was not populated on the Storage Clients if the account name was not also specified in the endpoint. (#42925)

## 12.22.0-beta.1 (2025-02-11)

### Features Added
- Added support for service version 2025-05-05.
- Added support for NFS over REST.

### Breaking Changes
- The following APIs no longer send the x-ms-file-permission-key, x-ms-file-attributes, x-ms-file-creation-time, and x-ms-file-last-write-time request headers by default.  These headers have been optional in the REST API since x-ms-version 2021-06-08:
    - ShareFileClient.Create() and .CreateAsync()
    - ShareFileClient.SetHttpHeaders() and .SetHttpHeadersAsync()
    - ShareDirectoryClient.Create() and .CreateAsync()
    - ShareDirectoryClient.SetHttpHeaders() and .SetHttpHeadersAsync()

### Bugs Fixed
- Fixed \[BUG\] Unable to create directory with only whiteSpaceChars #42891

## 12.21.0 (2024-11-12)

### Features Added
- Includes all features from 12.21.0-beta.1 and 12.21.0-beta.

## 12.21.0-beta.2 (2024-10-10)

### Other Changes
- Upgraded `System.Text.Json` package dependency to 6.0.10 for security fix.

## 12.20.1 (2024-10-10)

### Other Changes
- Upgraded `System.Text.Json` package dependency to 6.0.10 for security fix.

## 12.21.0-beta.1 (2024-10-08)

### Features Added
- Added support for service version 2025-01-05.
- Added support for the provisioned V2 billing model.
- Added support for specifying the binary file permission format for ShareFileClient.StartCopy() and .StartCopyAsync().
- Added ShareAccessTier.Premium enum value.

## 12.20.0 (2024-09-18)

### Features Added
- Includes all features from 12.20.0-beta.1.

### Bugs Fixed
- Fixed \[BUG\] Method overload ShareFileClient.OpenReadAsync()/OpenRead() to correctly handle the allowBlobModifications flag #45516
- Fixed \[BUG\] Fixed Equality failures due to implicit cast on ShareErrorCode #44213

## 12.20.0-beta.1 (2024-08-06)

### Features Added
- Added support for service version 2024-11-04.
- Added support for token-based authentication for all APIs.
- Added support for paid bursting on premium file share accounts.
- Added support for binary format for file permissions.
- Added ability to retrieve SAS string to sign for debugging purposes.

## 12.19.1 (2024-07-25)

### Bugs Fixed
- Fixed \[BUG\] Azure Blob Storage Client SDK No Longer Supports Globalization Invariant Mode for Account Key Authentication #45052

## 12.19.0 (2024-07-16)

### Features Added
- Includes all features from 12.19.0-beta.1.

### Bugs Fixed
- Fixed bug where storage clients when constructed with URLs with '#' character would truncate the path at the '#'.

## 12.19.0-beta.1 (2024-06-11)
- Added support for service version 2024-08-04.
- Added more detailed messaging for authorization failure cases.
- Added support for snapshot management on NFS shares.

## 12.18.0 (2024-05-13)
- Includes all features from 12.18.0-beta.1 and 12.18.0-beta.2.
- Fixed bug where `ShareClient` and `ShareFileClient` did not throw an exception on empty/null share container names and file names, respectively, when constructing a client.

## 12.18.0-beta.2 (2024-04-15)
- Added support for service version 2024-05-04.
- Added ability to retrieve file handle client name with ShareFile/DirectoryClient.GetHandles() and .GetHandlesAsync().
- Added ability to call ShareFileClient.GetRangeListDiff() and .GetRangeListDiffAsync() on a file that has been renamed.
- Fixed bug where on `ShareDirectoryClient` and `ShareFileClient`, calling `.Rename(..)` will throw a 403 Authentication Error, if the source storage client was instantiated with a SAS on the `Uri`, will not pass the SAS to the destination client, when the destination does not have any credentials.

## 12.18.0-beta.1 (2023-12-05)
- Added support for service version 2024-02-04.

## 12.17.1 (2023-11-13)
- Distributed tracing with `ActivitySource` is stable and no longer requires the [Experimental feature-flag](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/Diagnostics.md).

## 12.17.0 (2023-11-06)
- Includes all features from 12.17.0-beta.1.
- Fixed bug where the x-ms-file-request-intent request header was not being sent for ShareFileClient.UploadRangeFromUri() and .UploadRangeFromUriAsync().

## 12.17.0-beta.1 (2023-10-16)
- Added support for service version 2023-11-03.
- Added support for ShareClientOptions.Audience

## 12.16.0 (2023-09-12)
- Includes all features from 12.16.0-beta.1.

## 12.16.0-beta.1 (2023-08-08)
- Added support for service version 2023-05-03 and 2023-08-03.

## 12.15.0 (2023-07-23)
- Includes all features from 12.15.0-beta.1.

## 12.15.0-beta.1 (2023-05-30)
- Added support for service version 2023-01-03.
- Added AccessRights property to ShareFileHandle.

## 12.14.0 (2023-04-11)
- Includes all features from 12.14.0-beta.1.

## 12.14.0-beta.1 (2023-03-28)
- Added support for service version 2022-11-02.
- Added support OAuth.
- Added support for Trailing Dot.

## 12.13.1 (2023-03-24)
- Bumped Azure.Core dependency from 1.28 and 1.30, fixing issue with headers being non-resilient to double dispose of the request.

## 12.13.0 (2023-02-21)
- Includes all features from 12.13.0-beta.1.

## 12.13.0-beta.1 (2023-02-07)
- Added support for service version 2021-12-02.
- Added support for invalid XML characters in file and directory names for ShareDirectoryClient.GetfilesAndDirectories(), .GetHandles(), and ShareFileClient.GetHandles().

## 12.12.1 (2022-10-25)
- Fixed bug where ShareFileClient Download() and DownloadAsync() would return a consumed stream when TransferValidation was enabled.

## 12.12.0 (2022-10-12)
- Includes all features from 12.12.0-beta.1.
- Added support for StorageTransferOptions on ShareFile upload (concurrency not supported).

## 12.12.0-beta.1 (2022-08-23)
- Added support for service version 2021-10-04.
- Added support for SDK-calculated transactional checksums on data transfer.
- Fixed bug where ShareClient.GetParentServiceClient() persisted the filesystem name in the URL of the returned ShareServiceClient

## 12.11.0 (2022-07-07)
- Includes all features from 12.11.0-beta.1.
- Fixed bug where ShareFileClient and ShareDirectoryClient Rename() was not passing the AzureSasCredential to the source.

## 12.11.0-beta.1 (2022-06-15)
- Added support for service version 2021-08-06.
- Added ability to set file change time with ShareFileClient.StartCopy() and .StartCopyAsync().

## 12.10.0 (2022-05-02)
- Includes all features from 12.10.0-beta.1.

## 12.10.0-beta.1 (2022-04-12)
- Added support for service version 2021-06-08.
- Added ability to maintain a file's current LastWrittenOn time when calling ShareFileClient.PutRange(), .PutRangeAsync(), .PutRangeFromUri(), and .PutRangeFromUriAsync().
- Added ability to specify a file or directory's ChangedOn time when calling ShareFileClient/ShareDirectoryClient.Create(), .CreateAsync(), .SetProperties(), .SetPropertiesAsync(), .Rename(), and .RenameAsync().
- Added ability to specify Content-Type on a file when calling ShareFileClient.Rename(), .RenameAsync().

## 12.9.0 (2022-03-10)
- Includes all features from 12.9.0-beta.1, 12.9.0-beta.2, and 12.9.0-beta.3 except SDK-calculated transactional checksums on data transfer.
- Fixed bug where ShareFileClient.StartCopy() and .StartCopyAsync() were not sending the ignoreReadonly parameter correctly.
- Added new overload of ShareFileClient.StartCopy() and .StartCopyAsync(), added new parameters allowing the copying of the source file's CreatedOn, LastWrittenOn, and FileAttributes properties.
- Removed preview support for SDK-calculated transactional checksums on data transfer.
- Fixed bug where ShareUriBuilder was case sensitive for parameter names.

## 12.9.0-beta.3 (2022-02-07)
- Added support for service version 2021-04-10.
- Added support for ShareDirectoryClient.Rename() and ShareFileClient.Rename().
- Fixed a memory leak in ShareFileClient.UploadAsync().

## 12.9.0-beta.2 (2021-11-30)
- Added support for service version 2021-02-12.
- Added support for premium file share ProvisionedBandwidthMiBps property.

## 12.9.0-beta.1 (2021-11-03)
- Added support for service version 2020-12-06.
- Added support for SDK-calculated transactional hash checksums on data transfer.
- Fixed bug / regression where the ETag values that had quotation marks surrounding it were being removed starting in version 12.7.0.

## 12.8.0 (2021-09-08)
- Includes all features from 12.8.0-beta.1 and 12.8.0-beta.2.

## 12.8.0-beta.2 (2021-07-23)
- This release contains bug fixes to improve quality.

## 12.8.0-beta.1 (2021-07-22)
- Added support for service version 2020-10-02.
- Added support for OAuth copy sources in ShareFileClient.UploadRangeFromUri()
- Added support for including additional information in ShareDirectoryClient.GetFilesAndDirectories().
- Fixed bug where ShareDirectoryClient.SetMetadataAsync() would not property parse Last-Modified response header.
- Fixed bug where ShareFileClient.DownloadAsync() would fail downloading zero-length file.

## 12.7.0 (2021-06-08)
- Includes all features from 12.7.0-beta.4.
- Fixed bug where specifying conditions in ShareFileClient.OpenRead could override allowModifications flag in ShareFileOpenReadOptions leading to inconsistent read.
- Fixed bug where retry during streaming of ShareFileClient.Download result could lead to inconsistent read.
- TenantId can now be discovered through the service challenge response, when using a TokenCredential for authorization.
    - A new property is now available on the ClientOptions called `EnableTenantDiscovery`. If set to true, the client will attempt an initial unauthorized request to the service to prompt a challenge containing the tenantId hint.

## 12.6.2 (2021-05-20)
- This release contains bug fixes to improve quality.

## 12.7.0-beta.4 (2021-05-12)
- Added support for service version 2020-08-04.
- Added support for Share and Share Snapshot Lease.
- ShareLeaseClient now remembers the Lease ID after a lease change.
- Fixed bug where clients would sometimes throw a NullReferenceException when calling GenerateSas() with a ShareSasBuilder parameter.
- Deprecated property ShareSasBuilder.Version, so when generating SAS will always use the latest Storage Service SAS version.

## 12.7.0-beta.3 (2021-04-09)
- This release contains bug fixes to improve quality.

## 12.6.1 (2021-03-29)
- Fixed bug where ClientDiagnostics's DiagnosticListener was leaking resources.

## 12.7.0-beta.2 (2021-03-09)
- This release contains bug fixes to improve quality.

## 12.7.0-beta.1 (2021-02-09)
- Added support for service version 2020-06-12.
- Fixed bug where ShareFileClient.CanGenerateSasUri, ShareDirectoryClient.CanGenerateSasUri, ShareClient.CanGenerateSasUri, ShareServiceClient.CanGenerateSasUri was not mockable

## 12.6.0 (2021-01-12)
- Includes all features from 12.5.6-beta.1
- Fixed bug where the Stream returned by ShareFileClient.OpenRead() would return a different Length after calls to Seek().
- Added support for AzureSasCredential. That allows SAS rotation for long living clients.

## 12.6.0-beta.1 (2020-12-07)
- Added support for service version 2020-04-08.
- Added support for Share Enabled Protocol and Share Squash Root.
- Fixed bug where ShareServiceClient.GetShareClient(), ShareClient.GetDirectoryClient(), ShareClient.GetRootDirectoryClient(), ShareClient.WithSnapshot(), ShareDirectoryClient.GetSubDirectoryClient() and ShareDirectoryClient.GetFileClient() created clients that could not generate a SAS from clients that could generate a SAS

## 12.5.0 (2020-11-10)
- Includes all features from 12.5.0-preview.1
- Fixed bug where ShareDirectoryClient.Exists(), .DeleteIfExists() and ShareFileClient.Exists(), .DeleteIfExists() would thrown an exception when the directory or file's parent directory didn't exist.
- Renamed ShareClient.SetTier() -> ShareClient.SetProperties().  SetProperties() can be used to set both Share Tier and Share Quota.
- Changed ShareDeleteOptions.IncludeSnapshots -> .ShareSnapshotsDeleteOption, and added option to also delete Share Snapshots that have been leased.
- Added additional info to exception messages.
- Removed ability to create a ShareLeaseClient for a Share or Share Snapshot.  This feature has been rescheduled for future release.
- Fixed bug where File Share SDK coudn't handle SASs with start and expiry time in format other than yyyy-MM-ddTHH:mm:ssZ.
- Added ability to set Position on streams created with ShareFileClient.OpenRead().
- Added CanGenerateSasUri property and GenerateSasUri() to ShareFileClient, ShareDirectoryClient and ShareClient.
- Added CanGenerateSasUri property and GenerateAccountSasUri() to ShareServiceClient.
- Changed default constructor for FileSmbProperties from internal to public.

## 12.5.0-preview.1 (2020-09-30)
- Added support for service version 2020-02-10.
- Added support for 4 TB files.
- Added support for SMB Multichannel.
- Added support for Share and Share Snapshot Leases.
- Added support for Get File Range Diff.
- Added support for Set Share Tier.
- Fixed bug where Stream returned from ShareFileClient.OpenWrite() did not flush while disposing preventing compatibility with using keyword.
- Fixed bug where ShareAccessPolicy.StartsOn and .ExpiresOn would cause the process to crash.
- Added seekability to ShareFileClient.OpenRead().

## 12.4.0 (2020-08-31)
- Fixed bug where ShareFileClient.Upload() and .UploadRange() would deadlock if the content stream's position was not zero.
- Fixed bug in ShareFileClient.OpenRead() causing us to do more download called than necessary.
- Fixed bug where ShareClient.Delete() could not delete Share Snapshots unless the includeSnapshots parameter was set to false.

## 12.3.1 (2020-08-18)
- Fixed bug in TaskExtensions.EnsureCompleted method that causes it to unconditionally throw an exception in the environments with synchronization context

## 12.3.0 (2020-08-13)
- Includes all features from 12.3.0-preview.1 through 12.3.0-preview.2.
- Fixed bug where ShareClient.SetAccessPolicy() sends DateTimeOffset.MinValue when StartsOn and ExpiresOn when not set in ShareAccessPolicy
- Added nullable properties, PolicyStartsOn and PolicyExpiresOn to ShareAccessPolicy
- Added ShareFileClient.OpenWrite().

## 12.3.0-preview.2 (2020-07-27)
- Fixed bug where ShareUriBuilder would return LastDirectoryOrFileName and DirectoryOrFilePath URL-encoded.
- Updated ShareSasBuilder to correctly order raw string permissions and make the permissions lowercase.
- Added ShareFileClient.OpenRead().
- Fixed bug where in ShareFileClient.Upload(), all exceptions except for LeaseNotPresentWithFileOperation were not being thrown.

## 12.3.0-preview.1 (2020-07-03)
- Added support for service version 2019-12-12.
- Added support for Large Files.
- Added support for File Soft Delete.
- Fixed bug where ShareDirectoryClient and ShareFileClient.Name and .Path were sometimes URL-encoded.
- Fixed bug where ShareClient.WithSnapshot(), ShareDirectoryClient.WithSnapshot(), and ShareFileClient.WithSnapshot() were not functioning correctly.

## 12.2.3 
- This release contains bug fixes to improve quality.

## 12.2.2 
- Fixed bug where copy from URL did not handle non-ASCII characters correctly
- Fixed bug where download could hang indefinietly on .NET Framework

## 12.2.1 
- Fixed bug where blob, file and directory names were not URL encoded.

## 12.2.0 
- Added Exists() and DeleteIfExists() to ShareClient, ShareDirectoryClient, and ShareFileClient.
- Added CreateIfNotExists() to ShareClient and ShareDirectoryClient.

## 12.1.0 
- Added support for service version 2019-07-07.
- Added support for file leases.
- Added FailedHandlesCount to CloseHandlesResult.
- Added SMB parameters to File Copy APIs.
- Added premium file share properties.
- Added ShareFileClient.ClearRangesAsync() API.
- Fixed issue where SAS didn't work with signed identifiers.
- Sanitized header values in exceptions.

## 12.0.1 
 - Fixed issue where SAS content headers were not URL encoded when using ShareSasBuilder.
 - Fixed bug where using SAS connection string from portal would throw an exception if it included
   table endpoint.

## 12.0.0 
- Added check to enforce TokenCredential is used only over HTTPS
- Support using SAS token from connection string
- Updated ShareFileRangeInfo to use HttpRange
- Update return types of ForceCloseAllHandles/ForceCloseHandle to be CloseHandlesResult
  and Response<CloseHandlesResult>, respectively
- Fixed issue where AccountName on ShareUriBuilder would not be populated
  for non-IP style Uris.

## 12.0.0-preview.5 
- Renamed Azure.Storage.Files to Azure.Storage.Files.Shares to better align
  with the newly released Azure.Storage.Files.DataLake and provide a consistent
  set of APIs for working with files on Azure

## 12.0.0-preview.4 
- Added FileClient.PutRangeFromUri operation
- Verification of echoed client request IDs
- Added convenient resource Name properties on all clients

## 12.0.0-preview.3 
- New Storage features for service version 2019-02-02 (including new APIs that
  expose all SMB features)
- Added FileClient.Upload convenience helper to support arbitrarily large files
- Added FileUriBuilder for addressing Azure Storage resources

- For more information, please visit: https://aka.ms/azure-sdk-preview3-net.

## 12.0.0-preview.2 
- Distributed Tracing
- Bug fixes

## 12.0.0-preview.1 
This preview is the first release of a ground-up rewrite of our client
libraries to ensure consistency, idiomatic design, productivity, and an
excellent developer experience.  It was created following the Azure SDK Design
Guidelines for .NET at https://azuresdkspecs.z5.web.core.windows.net/DotNetSpec.html.

For more information, please visit: https://aka.ms/azure-sdk-preview1-net.
