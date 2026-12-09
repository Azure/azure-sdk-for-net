# Azure Key Vault Key Encryptor for Microsoft.AspNetCore.DataProtection

The `Azure.Extensions.AspNetCore.DataProtection.Keys` package allows protecting keys at rest using Azure Key Vault Key Encryption/Wrapping feature.

## Getting started

### Install the package

Install the package with [NuGet][nuget]:

```dotnetcli
dotnet add package Azure.Extensions.AspNetCore.DataProtection.Keys
```

### Prerequisites

You need an [Azure subscription][azure_sub],
[Key Vault][keyvault_doc] and a Key to use this package.

To create a new Key Vault, you can use the [Azure Portal][keyvault_create_portal],
[Azure PowerShell][keyvault_create_ps], or the [Azure CLI][keyvault_create_cli].
Here's an example using the Azure CLI:

```Powershell
az keyvault create --name MyVault --resource-group MyResourceGroup --location westus
az keyvault key create --name MyKey --vault-name MyVault

# give write access to a service principal (application)
az keyvault set-policy -n MyVault --object-id <application_id> --key-permissions get unwrapKey wrapKey
```

## Key concepts

### Thread safety
We guarantee that all client instance methods are thread-safe and independent of each other ([guideline](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-service-methods-thread-safety)). This ensures that the recommendation of reusing client instances is always safe, even across threads.

### What key protection covers

Protecting keys with Key Vault keeps the Data Protection key material confidential from anyone who can **read** the key repository (Blob Storage, Redis, a database, a file share) but cannot use the Key Vault key to unwrap it.

It does not protect against anyone who can **write** to the key repository. ASP.NET Core Data Protection loads every key it finds in the repository, including keys stored without encryption, so a repository writer can add a key that the application will trust and use, without any access to Key Vault. This is part of the [Data Protection threat model][aspnetcore_dataprotection_threat_model], and it applies to every key encryption option, not only this package.

Restrict write access to the key repository as tightly as the keys themselves: only the applications that share the key ring should be able to create or change entries.

### Additional concepts
<!-- CLIENT COMMON BAR -->
[Client options](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/README.md#configuring-service-clients-using-clientoptions) |
[Accessing the response](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/README.md#accessing-http-response-details-using-responset) |
[Long-running operations](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/README.md#consuming-long-running-operations-using-operationt) |
[Handling failures](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/README.md#reporting-errors-requestfailedexception) |
[Diagnostics](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/Diagnostics.md) |
[Mocking](https://learn.microsoft.com/dotnet/azure/sdk/unit-testing-mocking) |
[Client lifetime](https://devblogs.microsoft.com/azure-sdk/lifetime-management-and-thread-safety-guarantees-of-azure-sdk-net-clients/)
<!-- CLIENT COMMON BAR -->

## Examples

To protect keys using Azure Key Vault Key, configure the system with `ProtectKeysWithAzureKeyVault` when configuring the services:

```C# Snippet:ProtectKeysWithAzureKeyVault
public void ConfigureServices(IServiceCollection services)
{
    services.AddDataProtection()
            .ProtectKeysWithAzureKeyVault(new Uri("<Key-ID>"), new DefaultAzureCredential());
}
```

The [Azure Identity library][identity] provides easy Azure Active Directory support for authentication.

### Using the authenticated key format

By default, keys are encrypted with AES-128-CBC and the data key is wrapped with RSA-OAEP, for compatibility with earlier versions of this package. To write new keys with AES-256-CBC and an HMAC-SHA256 over the encrypted key material and the fields used to unwrap it, and to choose the key wrap algorithm, configure `AzureKeyVaultKeyProtectionOptions` from the `Azure.Extensions.AspNetCore.DataProtection.Keys` namespace:

```C# Snippet:ProtectKeysWithAzureKeyVaultAuthenticatedFormat
public void ConfigureServices(IServiceCollection services)
{
    services.AddDataProtection()
            .ProtectKeysWithAzureKeyVault(new Uri("<Key-ID>"), new DefaultAzureCredential());

    services.Configure<AzureKeyVaultKeyProtectionOptions>(options =>
    {
        options.UseAuthenticatedEncryption = true;
        options.KeyWrapAlgorithm = KeyWrapAlgorithm.RsaOaep256.ToString();
    });
}
```

Keys already in the repository stay readable whichever format they were written in. Versions of this package before 1.7.0-beta.1 cannot read the authenticated format, so enable it only after every application that shares the key repository runs 1.7.0-beta.1 or later. The authenticated format detects corruption and edits to an existing entry's encrypted key material and wrapping fields. It does not cover the rest of the Data Protection key entry, such as its id or dates. As described in [What key protection covers](#what-key-protection-covers), it does not stop someone who can write to the repository from adding keys or replacing an entry outright: anyone with the Key Vault key's public half can write an entry in either format that passes these checks.

`KeyWrapAlgorithm` must suit the key: `RSA-OAEP` and `RSA-OAEP-256` need an RSA key, and `A128KW`, `A192KW` and `A256KW` need a symmetric key of at least that size, such as an `oct-HSM` key in Managed HSM, or a key stored as a Key Vault secret and resolved locally by its secret identifier. A mismatch is reported when wrapping is attempted, which is when the next key is created, either by Key Vault or by the local cryptography provider.

## Next steps

Read more about [DataProtection in ASP.NET Core][aspnetcore_dataprotection_doc].

## Contributing

This project welcomes contributions and suggestions.  Most contributions require
you to agree to a Contributor License Agreement (CLA) declaring that you have
the right to, and actually do, grant us the rights to use your contribution. For
details, visit [cla.microsoft.com][cla].

This project has adopted the [Microsoft Open Source Code of Conduct][coc].
For more information see the [Code of Conduct FAQ][coc_faq]
or contact [opencode@microsoft.com][coc_contact] with any
additional questions or comments.

<!-- LINKS -->
[source]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/extensions/Azure.Extensions.AspNetCore.DataProtection.Keys/src
[package]: https://www.nuget.org/packages/Azure.Extensions.AspNetCore.DataProtection.Keys/
[docs]: https://learn.microsoft.com/dotnet/api/Azure.Extensions.AspNetCore.DataProtection.Keys
[nuget]: https://www.nuget.org/packages/Azure.Extensions.AspNetCore.DataProtection.Keys
[keyvault_doc]: https://learn.microsoft.com/azure/key-vault/general/overview
[keyvault_create_cli]: https://learn.microsoft.com/azure/key-vault/quick-create-cli#create-a-key-vault
[keyvault_create_portal]: https://learn.microsoft.com/azure/key-vault/quick-create-portal#create-a-vault
[keyvault_create_ps]: https://learn.microsoft.com/azure/key-vault/quick-create-powershell#create-a-key-vault
[azure_cli]: https://learn.microsoft.com/cli/azure
[azure_sub]: https://azure.microsoft.com/free/dotnet/
[identity]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/identity/Azure.Identity/README.md
[aspnetcore_dataprotection_threat_model]: https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview#per-application-isolation
[aspnetcore_dataprotection_doc]: https://learn.microsoft.com/aspnet/core/security/data-protection/introduction?view=aspnetcore-3.1
[RequestFailedException]: https://github.com/Azure/azure-sdk-for-net/tree/main/sdk/core/Azure.Core/src/RequestFailedException.cs
[error_codes]: https://learn.microsoft.com/rest/api/storageservices/blob-service-error-codes
[samples]: samples/
[storage_contrib]: ../CONTRIBUTING.md
[cla]: https://cla.microsoft.com
[coc]: https://opensource.microsoft.com/codeofconduct/
[coc_faq]: https://opensource.microsoft.com/codeofconduct/faq/
[coc_contact]: mailto:opencode@microsoft.com
