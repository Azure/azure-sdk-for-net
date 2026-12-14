# Azure.Search.Documents Samples - Customer-managed Encryption Keys

Azure AI Search automatically encrypts indexed content at rest with [service-managed keys](https://learn.microsoft.com/azure/security/fundamentals/encryption-atrest#azure-encryption-at-rest-components). If more protection is needed, you can supplement default encryption with an additional encryption layer using keys that you create and manage in Azure Key Vault. This sample shows you how to set up and use customer-managed keys to further encrypt your data source connections, skillsets, indexers, and indexes for additional security.

## Getting started

This example uses an existing Azure AI Search service (Basic tier or higher) and its system-assigned managed identity in the same tenant as an Azure Key Vault. Follow [configure customer-managed keys for data encryption](https://learn.microsoft.com/azure/search/search-security-manage-encryption-keys) for network requirements and other identity configurations. Search supports RSA keys of sizes 2048, 3072, and 4096 with wrap and unwrap operations.

The following Azure CLI commands use **Azure RBAC**, not Key Vault access policies. Run them as an administrator who can create the vault, update the Search service identity, and assign roles at the vault and Search service scopes. Sign in as the user who will create the key and run the sample; that user receives **Key Vault Crypto Officer** to create and manage keys. The Search service identity separately receives **Key Vault Crypto Service Encryption User** to read, wrap, and unwrap the key.

```bash
az login --tenant "<tenant-id>"
az account set --subscription "<subscription-id>"

az group create -n "<vault-group-name>" -l "<location>"
az keyvault create -g "<vault-group-name>" -n "<vault-name>" -l "<location>" \
    --enable-rbac-authorization true --enable-purge-protection true

# Soft delete is enabled by default for a new vault; purge protection is required.
vault_id=$(az keyvault show -g "<vault-group-name>" -n "<vault-name>" --query id -o tsv)
caller_id=$(az ad signed-in-user show --query id -o tsv)

az search service update -g "<search-group-name>" -n "<search-service-name>" \
    --identity-type SystemAssigned
search_identity_id=$(az search service show -g "<search-group-name>" -n "<search-service-name>" --query identity.principalId -o tsv)
search_id=$(az search service show -g "<search-group-name>" -n "<search-service-name>" --query id -o tsv)

az role assignment create --assignee-object-id "$caller_id" --assignee-principal-type User \
    --role "Key Vault Crypto Officer" --scope "$vault_id"
az role assignment create --assignee-object-id "$search_identity_id" --assignee-principal-type ServicePrincipal \
    --role "Key Vault Crypto Service Encryption User" --scope "$vault_id"

# The application creates Search objects and queries documents.
az role assignment create --assignee-object-id "$caller_id" --assignee-principal-type User \
    --role "Search Service Contributor" --scope "$search_id"
az role assignment create --assignee-object-id "$caller_id" --assignee-principal-type User \
    --role "Search Index Data Reader" --scope "$search_id"
```

Allow role assignments to propagate before creating the key or running the sample. Enable RBAC authentication on the Search service and allow network access to the vault from both the caller and the Search service. If your application uses a different identity through `DefaultAzureCredential`, grant the Search roles to that identity instead. Do not change the authorization model or identity of an existing shared resource without its owner's approval.

```bash
# Create an RSA key that can wrap and unwrap service-managed keys.
az keyvault key create --vault-name "<vault-name>" -n "<key-name>" --kty rsa --size 2048 --expires "<Y-m-d'T'H:M:S'Z'>" --ops wrapKey unwrapKey
```

Set `KEYVAULT_URL`, `KEYVAULT_KEY_NAME`, and `KEYVAULT_KEY_VERSION` from the created key's versioned identifier. Use an existing blob container containing the hotel documents, supply `STORAGE_CONNECTION_STRING` and `STORAGE_CONTAINER_NAME`, and set `SEARCH_ENDPOINT` to the Search service endpoint. The snippet assumes the target `hotels` index already exists. This setup does not enable service-wide CMK enforcement; the snippet configures an explicit key on its new data source and indexer.

## Using the encryption key

Once you have a Key Vault key you can use for wrapping and unwrapping service keys, create a `SearchResourceEncryptionKey` with the vault URI, key name, and key version.

The following example uses the Search service's system-assigned managed identity
for Key Vault access and `DefaultAzureCredential` for the application calling
Search. Grant the Search identity **Key Vault Crypto Service Encryption User**
and grant the caller the required Search data-plane roles. Application credentials
are not required for this managed-identity configuration.

```C# Snippet:Azure_Search_Tests_Sample06_EncryptedIndex_CreateDoubleEncryptedIndex_Index
// Create a credential to connect to Key Vault and use a specific key version created previously.
SearchResourceEncryptionKey encryptionKey = new SearchResourceEncryptionKey(
    new Uri(Environment.GetEnvironmentVariable("KEYVAULT_URL")),
    Environment.GetEnvironmentVariable("KEYVAULT_KEY_NAME"),
    Environment.GetEnvironmentVariable("KEYVAULT_KEY_VERSION"));

// Create a connection to our storage blob container using the credential.
string dataSourceConnectionName = "hotels-data-source";
SearchIndexerDataSourceConnection dataSourceConnection = new SearchIndexerDataSourceConnection(
    dataSourceConnectionName,
    SearchIndexerDataSourceType.AzureBlob,
    Environment.GetEnvironmentVariable("STORAGE_CONNECTION_STRING"),
    new SearchIndexerDataContainer(
        Environment.GetEnvironmentVariable("STORAGE_CONTAINER_NAME")
    )
)
{
    EncryptionKey = encryptionKey
};

// Create an indexer to process documents from the blob container into the index.
// You can optionally configure a skillset to use cognitive services when processing documents.
// Set the SearchIndexerSkillset.EncryptionKey to the same credential if you use a skillset.
string indexName = "hotels";
string indexerName = "hotels-indexer";
SearchIndexer indexer = new SearchIndexer(
    indexerName,
    dataSourceConnectionName,
    indexName)
{
    EncryptionKey = encryptionKey,

    // Map the fields in our documents we want to index.
    FieldMappings =
    {
        new FieldMapping("HotelId"),
        new FieldMapping("HotelName"),
        new FieldMapping("Description"),
        new FieldMapping("Tags"),
        new FieldMapping("Address")
    },
    Parameters = new IndexingParameters
    {
        // Tell the indexer to parse each blob as a separate JSON document.
        IndexingParametersConfiguration = new IndexingParametersConfiguration
        {
            ParsingMode = BlobIndexerParsingMode.Json
        }
    }
};

// Now connect to our Search service and set up the data source and indexer.
// Documents already in the storage blob will begin indexing immediately.
Uri endpoint = new Uri(Environment.GetEnvironmentVariable("SEARCH_ENDPOINT"));
TokenCredential credential = new DefaultAzureCredential();

SearchIndexerClient indexerClient = new SearchIndexerClient(endpoint, credential);
indexerClient.CreateDataSourceConnection(dataSourceConnection);
indexerClient.CreateIndexer(indexer);
```

The data source connections, skillsets, indexers, and indexes are doubly encrypted, but querying the index works exactly the same as normally encrypted index encrypted by the service:

```C# Snippet:Azure_Search_Tests_Sample06_EncryptedIndex_CreateDoubleEncryptedIndex_Query
// Create a SearchClient and search for luxury hotels. In production, grant only the roles needed for querying.
SearchClient searchClient = new SearchClient(endpoint, "hotels", credential);
Response<SearchResults<Hotel>> results = searchClient.Search<Hotel>("luxury hotels");
foreach (SearchResult<Hotel> result in results.Value.GetResults())
{
    Hotel hotel = result.Document;

    Console.WriteLine($"{hotel.HotelName} ({hotel.HotelId})");
    Console.WriteLine($"  Description: {hotel.Description}");
}
```
