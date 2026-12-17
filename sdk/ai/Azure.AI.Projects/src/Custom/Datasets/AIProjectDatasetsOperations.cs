// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

# nullable enable

using System;
using System.ClientModel.Primitives;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Storage.Blobs;

namespace Azure.AI.Projects
{
    [CodeGenType("AIProjectDatasetsOperations")]
    public partial class AIProjectDatasetsOperations
    {
        private readonly AuthenticationTokenProvider _tokenProvider;

        /// <summary> Initializes a new instance of Datasets with TokenProvider. </summary>
        /// <param name="clientDiagnostics"> The client diagnostics instance. </param>
        /// <param name="pipeline"> The HTTP pipeline for sending and receiving REST requests and responses. </param>
        /// <param name="endpoint"> Service endpoint. </param>
        /// <param name="apiVersion"> API version. </param>
        /// <param name="tokenProvider"> Token Provider for authentication. </param>
        internal AIProjectDatasetsOperations(ClientDiagnostics clientDiagnostics, ClientPipeline pipeline, Uri endpoint, string apiVersion, AuthenticationTokenProvider tokenProvider)
            : this(clientDiagnostics, pipeline, endpoint, apiVersion)
        {
            _tokenProvider = tokenProvider;
        }

        /// <summary>
        /// Uploads a file to blob storage and creates a dataset that references this file.
        /// </summary>
        public virtual ClientResult<FileDataset> UploadFile(string name, string version, string filePath, string? connectionName = null)
        {
            if (!File.Exists(filePath))
            {
                throw new ArgumentException($"The provided file does not exist: {filePath}.");
            }

            var (containerClient, outputVersion) = CreateDatasetAndGetContainerClient(name, version, connectionName);

            using (FileStream fileStream = File.OpenRead(filePath))
            {
                string blobName = Path.GetFileName(filePath);
                BlobClient blobClient = containerClient.GetBlobClient(blobName);
                blobClient.Upload(fileStream);

                var uriBuilder = new UriBuilder(blobClient.Uri) { Query = "" };
                Uri dataUri = uriBuilder.Uri;

                FileDataset fileDataset = new FileDataset(dataUri: dataUri);
                BinaryContent content = BinaryContent.Create(fileDataset);

                ClientResult result = CreateOrUpdate(name, outputVersion, content);

                return ClientResult.FromValue((FileDataset)result, result.GetRawResponse());
            }
        }

        /// <summary>
        /// Uploads all files in a folder to blob storage and creates a dataset that references this folder.
        /// </summary>
        public virtual ClientResult<FolderDataset> UploadFolder(string name, string version, string folderPath, string? connectionName = null, Regex? filePattern = null)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new ArgumentException($"The provided folder does not exist: {folderPath}");
            }

            var (containerClient, outputVersion) = CreateDatasetAndGetContainerClient(name, version, connectionName);

            var filesUploaded = false;
            foreach (var filePath in Directory.EnumerateFiles(folderPath, "*", SearchOption.AllDirectories))
            {
                string fileName = Path.GetFileName(filePath);
                if (filePattern != null && !filePattern.IsMatch(fileName))
                {
                    continue;
                }
                using (FileStream fileStream = File.OpenRead(filePath))
                {
                    // Keep the folder structure, so files with the same name in different subfolders don't collide.
                    BlobClient blobClient = containerClient.GetBlobClient(GetBlobName(folderPath, filePath));
                    blobClient.Upload(fileStream);
                    filesUploaded = true;
                }
            }

            if (!filesUploaded)
            {
                throw new ArgumentException("The provided folder is empty.");
            }

            // A folder dataset references the container that holds the uploaded files, not one of the files.
            var uriBuilder = new UriBuilder(containerClient.Uri) { Query = "" };
            Uri dataUri = uriBuilder.Uri;

            FolderDataset folderDataset = new FolderDataset(dataUri: dataUri);
            BinaryContent content = BinaryContent.Create(folderDataset);

            ClientResult result = CreateOrUpdate(name, outputVersion, content);
            return ClientResult.FromValue((FolderDataset)result, result.GetRawResponse());
        }

        /// <summary>
        /// Uploads a file to blob storage and creates a dataset that references this file.
        /// </summary>
        public virtual async Task<ClientResult<FileDataset>> UploadFileAsync(string name, string version, string filePath, string? connectionName = null)
        {
            if (!File.Exists(filePath))
            {
                throw new ArgumentException($"The provided file does not exist: {filePath}.");
            }

            var (containerClient, outputVersion) = await CreateDatasetAndGetContainerClientAsync(name, version, connectionName).ConfigureAwait(false);

            using (FileStream fileStream = File.OpenRead(filePath))
            {
                string blobName = Path.GetFileName(filePath);
                BlobClient blobClient = containerClient.GetBlobClient(blobName);
                await blobClient.UploadAsync(fileStream).ConfigureAwait(false);

                var uriBuilder = new UriBuilder(blobClient.Uri) { Query = "" };
                Uri dataUri = uriBuilder.Uri;

                FileDataset fileDataset = new FileDataset(dataUri: dataUri);
                BinaryContent content = BinaryContent.Create(fileDataset);

                ClientResult result = await CreateOrUpdateAsync(name, outputVersion, content).ConfigureAwait(false);

                return ClientResult.FromValue((FileDataset)result, result.GetRawResponse());
            }
        }

        /// <summary>
        /// Uploads all files in a folder to blob storage and creates a dataset that references this folder.
        /// </summary>
        public virtual async Task<ClientResult<FolderDataset>> UploadFolderAsync(string name, string version, string folderPath, string? connectionName = null, Regex? filePattern = null)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new ArgumentException($"The provided folder does not exist: {folderPath}");
            }

            var (containerClient, outputVersion) = await CreateDatasetAndGetContainerClientAsync(name, version, connectionName).ConfigureAwait(false);

            var filesUploaded = false;
            foreach (var filePath in Directory.EnumerateFiles(folderPath, "*", SearchOption.AllDirectories))
            {
                string fileName = Path.GetFileName(filePath);
                if (filePattern != null && !filePattern.IsMatch(fileName))
                {
                    continue;
                }
                using (FileStream fileStream = File.OpenRead(filePath))
                {
                    // Keep the folder structure, so files with the same name in different subfolders don't collide.
                    BlobClient blobClient = containerClient.GetBlobClient(GetBlobName(folderPath, filePath));
                    await blobClient.UploadAsync(fileStream).ConfigureAwait(false);
                    filesUploaded = true;
                }
            }

            if (!filesUploaded)
            {
                throw new ArgumentException("The provided folder is empty.");
            }

            // A folder dataset references the container that holds the uploaded files, not one of the files.
            var uriBuilder = new UriBuilder(containerClient.Uri) { Query = "" };
            Uri dataUri = uriBuilder.Uri;

            FolderDataset folderDataset = new FolderDataset(dataUri: dataUri);
            BinaryContent content = BinaryContent.Create(folderDataset);
            ClientResult result = await CreateOrUpdateAsync(name, outputVersion, content).ConfigureAwait(false);

            return ClientResult.FromValue((FolderDataset)result, result.GetRawResponse());
        }

        /// <summary>
        /// Gets the blob name for a file in an uploaded folder: its path relative to the folder, with "/" separators.
        /// </summary>
        private static string GetBlobName(string folderPath, string filePath)
        {
            string root = Path.GetFullPath(folderPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string relativePath = Path.GetFullPath(filePath).Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return relativePath.Replace(Path.DirectorySeparatorChar, '/');
        }

        /// <summary>
        /// Internal helper method to create a new dataset and return a BlobContainerClient to the dataset's blob storage.
        /// </summary>
        private (BlobContainerClient ContainerClient, string OutputVersion) CreateDatasetAndGetContainerClient(string name, string inputVersion, string? connectionName = null)
        {
            var pendingUploadConfiguration = new PendingUploadConfiguration(
                pendingUploadId: null,
                connectionName: connectionName,
                pendingUploadType: PendingUploadType.TemporaryBlobReference,
                additionalBinaryDataProperties: null);

            PendingUploadResult pendingUploadResult = PendingUpload(
                name: name,
                version: inputVersion,
                configuration: pendingUploadConfiguration
            );

            string outputVersion = inputVersion;

            return (GetContainerClientOrRaise(pendingUploadResult), outputVersion);
        }

        /// <summary>
        /// The convenience method to get the container client.
        /// </summary>
        /// <param name="pendingUploadResult">The pending upload request.</param>
        /// <returns></returns>
        private BlobContainerClient GetContainerClientOrRaise(PendingUploadResult pendingUploadResult)
        {
            bool isSasEmpty = false;

            if (pendingUploadResult.BlobReference == null)
            {
                throw new InvalidOperationException("Blob reference is not present.");
            }
            if (pendingUploadResult.BlobReference.Credential == null)
            {
                throw new InvalidOperationException("SAS credential is not present.");
            }
            if (pendingUploadResult.BlobReference.Credential.SasUri == null)
            {
                isSasEmpty = true;
            }

            BlobContainerClient containerClient;
            if (isSasEmpty)
            {
                if (_tokenProvider is TokenCredential tokenCredential)
                {
                    containerClient = new BlobContainerClient(
                        blobContainerUri: pendingUploadResult.BlobReference.BlobUri,
                        credential: tokenCredential,
                        options: null);
                }
                else
                {
                    throw new InvalidOperationException("SAS URI is empty and no TokenCredential is provided for authentication.");
                }
            }
            else
            {
                containerClient = new BlobContainerClient(pendingUploadResult.BlobReference.Credential.SasUri);
            }
            return containerClient;
        }

        /// <summary>
        /// Internal helper method to create a new dataset and return a BlobContainerClient to the dataset's blob storage.
        /// </summary>
        private async Task<(BlobContainerClient ContainerClient, string OutputVersion)> CreateDatasetAndGetContainerClientAsync(string name, string inputVersion, string? connectionName = null)
        {
            PendingUploadConfiguration pendingUploadRequest = new(
                pendingUploadId: null,
                connectionName: connectionName,
                pendingUploadType: PendingUploadType.TemporaryBlobReference,
                additionalBinaryDataProperties: null);

            PendingUploadResult pendingUploadResult = await PendingUploadAsync(
                name: name,
                version: inputVersion,
                configuration: pendingUploadRequest
            ).ConfigureAwait(false);

            string outputVersion = inputVersion;

            return (GetContainerClientOrRaise(pendingUploadResult), outputVersion);
        }
    }
}
