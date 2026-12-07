# Azure Template Contoso client library for .NET

The Azure Template Contoso client library provides access to Azure services from .NET applications, with support for authentication, retries, and diagnostics.

## Getting started

### Install the package

Install the client library for .NET with [NuGet](https://www.nuget.org/):

```dotnetcli
dotnet add package Azure.Template.Contoso --prerelease
```

### Prerequisites

- You must have a [Microsoft Azure subscription](https://azure.microsoft.com/free/dotnet/).

### Authenticate the client

The client authenticates with a `TokenCredential`, such as `DefaultAzureCredential` from the [Azure.Identity](https://www.nuget.org/packages/Azure.Identity) package:

```C#
var client = new WidgetManagerClient(new Uri("<endpoint>"), new DefaultAzureCredential());
```

## Key concepts

`WidgetManagerClient` is the entry point of the library. Call `GetContosoWidgetsClient()` to get a `ContosoWidgets` client for creating, reading, listing and deleting widgets. Widgets can carry optional `Tags` (key/value string pairs), and `GetWidgets` accepts an optional `tag` filter in `key=value` form. Tags and the `tag` filter require service API version `2027-04-01-preview`.

### Thread safety

We guarantee that all client instance methods are thread-safe and independent of each other ([guideline](https://azure.github.io/azure-sdk/dotnet_introduction.html#dotnet-service-methods-thread-safety)). This ensures that the recommendation of reusing client instances is always safe, even across threads.

## Examples

### List widgets filtered by tag

```C#
ContosoWidgets widgets = client.GetContosoWidgetsClient();
foreach (WidgetSuite widget in widgets.GetWidgets(tag: "env=prod"))
{
    Console.WriteLine(widget.Name);
}
```

## Troubleshooting

Service errors are surfaced as `RequestFailedException`, which carries the HTTP status code and error code. For more on logging and diagnostics, see the [Azure.Core diagnostics documentation](https://github.com/Azure/azure-sdk-for-net/blob/main/sdk/core/Azure.Core/samples/Diagnostics.md).

## Next steps

See the [Azure SDK for .NET](https://github.com/Azure/azure-sdk-for-net) repository for additional documentation and samples.

## Contributing

This project welcomes contributions and suggestions. Most contributions require you to agree to a Contributor License Agreement (CLA) declaring that you have the right to, and actually do, grant us the rights to use your contribution. For details, visit <https://cla.microsoft.com>.

When you submit a pull request, a CLA-bot will automatically determine whether you need to provide a CLA and decorate the PR appropriately (for example, label, comment). Follow the instructions provided by the bot. You'll only need to do this action once across all repositories using our CLA.

This project has adopted the [Microsoft Open Source Code of Conduct](https://opensource.microsoft.com/codeofconduct/). For more information, see the [Code of Conduct FAQ](https://opensource.microsoft.com/codeofconduct/faq/) or contact [opencode@microsoft.com](mailto:opencode@microsoft.com) with any other questions or comments.