// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Retain the shipped GA ResourceGroupResource permissions API, deriving scope from Id and using generated REST paging directly.

#nullable disable

using System;
using System.Threading;
using Azure;
using Azure.Core;
using Azure.ResourceManager.Authorization.Models;

namespace Azure.ResourceManager.Authorization.Mocking
{
    public partial class MockableAuthorizationResourceGroupResource
    {
        // The generated ArmClient surface also rejects empty route segments accepted by the GA API.
        // Calling generated REST wrappers directly preserves the GA inputs and all generated paging infrastructure.

        /// <summary>
        /// Gets all permissions the caller has for a resource.
        /// <list type="bullet">
        /// <item>
        /// <term>Request Path</term>
        /// <description>/subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}/providers/Microsoft.Authorization/permissions</description>
        /// </item>
        /// <item>
        /// <term>Operation Id</term>
        /// <description>AzurePermissionsForResource_List</description>
        /// </item>
        /// <item>
        /// <term>Default Api Version</term>
        /// <description>2022-04-01</description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="resourceProviderNamespace"> The namespace of the resource provider. </param>
        /// <param name="parentResourcePath"> The parent resource identity. </param>
        /// <param name="resourceType"> The resource type of the resource. </param>
        /// <param name="resourceName"> The name of the resource to get the permissions for. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentException"> <paramref name="resourceName"/> is an empty string, and was expected to be non-empty. </exception>
        /// <exception cref="ArgumentNullException"> <paramref name="resourceProviderNamespace"/>, <paramref name="parentResourcePath"/>, <paramref name="resourceType"/> or <paramref name="resourceName"/> is null. </exception>
        /// <returns> An async collection of <see cref="RoleDefinitionPermission"/> that may take multiple service requests to iterate over. </returns>
        public virtual AsyncPageable<RoleDefinitionPermission> GetAzurePermissionsForResourcesAsync(string resourceProviderNamespace, string parentResourcePath, string resourceType, string resourceName, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceProviderNamespace, nameof(resourceProviderNamespace));
            Argument.AssertNotNull(parentResourcePath, nameof(parentResourcePath));
            Argument.AssertNotNull(resourceType, nameof(resourceType));
            Argument.AssertNotNullOrEmpty(resourceName, nameof(resourceName));

            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            string scope = BuildResourceScope(resourceProviderNamespace, parentResourcePath, resourceType, resourceName);
            return new Permissions.GetAzurePermissionsForResourceAsyncCollectionResultOfT(
                PermissionsRestClient,
                scope,
                context,
                "MockableAuthorizationResourceGroupResource.GetAzurePermissionsForResources");
        }

        /// <summary>
        /// Gets all permissions the caller has for a resource.
        /// <list type="bullet">
        /// <item>
        /// <term>Request Path</term>
        /// <description>/subscriptions/{subscriptionId}/resourcegroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{parentResourcePath}/{resourceType}/{resourceName}/providers/Microsoft.Authorization/permissions</description>
        /// </item>
        /// <item>
        /// <term>Operation Id</term>
        /// <description>AzurePermissionsForResource_List</description>
        /// </item>
        /// <item>
        /// <term>Default Api Version</term>
        /// <description>2022-04-01</description>
        /// </item>
        /// </list>
        /// </summary>
        /// <param name="resourceProviderNamespace"> The namespace of the resource provider. </param>
        /// <param name="parentResourcePath"> The parent resource identity. </param>
        /// <param name="resourceType"> The resource type of the resource. </param>
        /// <param name="resourceName"> The name of the resource to get the permissions for. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <exception cref="ArgumentException"> <paramref name="resourceName"/> is an empty string, and was expected to be non-empty. </exception>
        /// <exception cref="ArgumentNullException"> <paramref name="resourceProviderNamespace"/>, <paramref name="parentResourcePath"/>, <paramref name="resourceType"/> or <paramref name="resourceName"/> is null. </exception>
        /// <returns> A collection of <see cref="RoleDefinitionPermission"/> that may take multiple service requests to iterate over. </returns>
        public virtual Pageable<RoleDefinitionPermission> GetAzurePermissionsForResources(string resourceProviderNamespace, string parentResourcePath, string resourceType, string resourceName, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(resourceProviderNamespace, nameof(resourceProviderNamespace));
            Argument.AssertNotNull(parentResourcePath, nameof(parentResourcePath));
            Argument.AssertNotNull(resourceType, nameof(resourceType));
            Argument.AssertNotNullOrEmpty(resourceName, nameof(resourceName));

            RequestContext context = new RequestContext
            {
                CancellationToken = cancellationToken
            };
            string scope = BuildResourceScope(resourceProviderNamespace, parentResourcePath, resourceType, resourceName);
            return new Permissions.GetAzurePermissionsForResourceCollectionResultOfT(
                PermissionsRestClient,
                scope,
                context,
                "MockableAuthorizationResourceGroupResource.GetAzurePermissionsForResources");
        }

        private string BuildResourceScope(string resourceProviderNamespace, string parentResourcePath, string resourceType, string resourceName)
        {
            string trimmedParentPath = parentResourcePath.Trim('/');
            // The generated request builder adds the separator before the scope.
            return string.IsNullOrEmpty(trimmedParentPath)
                ? $"subscriptions/{Uri.EscapeDataString(Id.SubscriptionId)}/resourceGroups/{Uri.EscapeDataString(Id.ResourceGroupName)}/providers/{resourceProviderNamespace}/{resourceType}/{Uri.EscapeDataString(resourceName)}"
                : $"subscriptions/{Uri.EscapeDataString(Id.SubscriptionId)}/resourceGroups/{Uri.EscapeDataString(Id.ResourceGroupName)}/providers/{resourceProviderNamespace}/{trimmedParentPath}/{resourceType}/{Uri.EscapeDataString(resourceName)}";
        }
    }
}
