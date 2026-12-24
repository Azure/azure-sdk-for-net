# Release History

## 1.0.0-beta.1 (Unreleased)

### Features Added

- Added `CosmosClient.GetContainer(databaseId, containerId)` and `CosmosDatabase.GetContainer(id)` for local references without discovery or existence checks. `GetContainerAsync` still resolves the container.
- Added experimental `CosmosClientSettings`, `CosmosClient(CosmosClientSettings)`, `AddCosmosClient` and `AddKeyedCosmosClient` for configuration and singleton host registration.
- Added `CosmosClient` constructors that accept a `Uri` endpoint, either a `TokenCredential` or an `AzureKeyCredential`, and optional `CosmosClientOptions`. Construction validates and snapshots the options without I/O. The first service operation loads account metadata and initializes routing; cancellation bounds the caller's wait. The existing `CosmosClient.CreateAsync` overloads remain available for eager initialization.

### Breaking Changes

### Bugs Fixed

### Other Changes
