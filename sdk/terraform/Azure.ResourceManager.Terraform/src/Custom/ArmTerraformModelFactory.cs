// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Linq;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Terraform.Models
{
    // Suppress the generated factory methods that insert `extensionsToInclude` mid-list (following
    // TypeSpec property order) so the custom overloads below can append `extensionsToInclude` at the
    // end and preserve positional backward compatibility for callers from earlier beta releases.
    [CodeGenSuppress("CommonExportProperties", typeof(string), typeof(TargetTerraformProvider?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(IEnumerable<AzureExtensionResourceType>), typeof(bool?), typeof(IEnumerable<string>), typeof(IEnumerable<string>))]
    [CodeGenSuppress("ExportQueryTerraform", typeof(TargetTerraformProvider?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(IEnumerable<AzureExtensionResourceType>), typeof(bool?), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(string), typeof(string), typeof(bool?), typeof(bool?), typeof(string), typeof(TerraformAuthorizationScopeFilter?))]
    [CodeGenSuppress("ExportResourceTerraform", typeof(TargetTerraformProvider?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(IEnumerable<AzureExtensionResourceType>), typeof(bool?), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(IEnumerable<ResourceIdentifier>), typeof(string), typeof(string), typeof(string), typeof(bool?), typeof(bool?))]
    [CodeGenSuppress("ExportResourceGroupTerraform", typeof(TargetTerraformProvider?), typeof(bool?), typeof(bool?), typeof(bool?), typeof(IEnumerable<AzureExtensionResourceType>), typeof(bool?), typeof(IEnumerable<string>), typeof(IEnumerable<string>), typeof(string), typeof(string))]
    public static partial class ArmTerraformModelFactory
    {
        // Appends `extensionsToInclude` at the end instead of inserting it before `includeManagedResource`
        // so existing positional callers keep compiling cleanly.
        /// <summary>
        /// The base export parameter
        /// Please note this is the abstract base class. The derived classes available for instantiation are: <see cref="Models.ExportQueryTerraform"/>, <see cref="Models.ExportResourceGroupTerraform"/>, and <see cref="Models.ExportResourceTerraform"/>.
        /// </summary>
        /// <param name="type"> The parameter type. </param>
        /// <param name="targetProvider"> The target Azure Terraform provider. Defaults to `azurerm`. </param>
        /// <param name="isOutputFullPropertiesEnabled"> Whether to output all non-computed properties in the generated Terraform configuration. If set to `false` empty-valued properties will be omitted from the configuration. Defaults to `true`. </param>
        /// <param name="isMaskSensitiveEnabled"> Mask sensitive attributes in the Terraform configuration. Defaults to `true`. </param>
        /// <param name="includeRoleAssignment"> Whether to include role assignments assigned to the resources exported. Defaults to `false`. This is deprecated in favor of `includeExtensions` (with `role-assignments` specified). </param>
        /// <param name="includeManagedResource"> Whether to include internal resources managed by Azure in the exported configuration. Defaults to `false`. </param>
        /// <param name="azureResourcesToExclude"> Excludes specified Azure Resource Ids. Case-insensitive Azure Resource ID regular expression. Example: `["/subscriptions/[0-9a-f-]+/resourceGroups/my-rg.*"]`. </param>
        /// <param name="terraformResourcesToExclude"> Excludes specified Terraform resource types. Example: `["azurerm_virtual_network"]`. </param>
        /// <param name="extensionsToInclude"> Include extension resource types directly associated to the resources exported. </param>
        /// <returns> A new <see cref="Models.CommonExportProperties"/> instance for mocking. </returns>
        public static CommonExportProperties CommonExportProperties(string @type = default, TargetTerraformProvider? targetProvider = default, bool? isOutputFullPropertiesEnabled = default, bool? isMaskSensitiveEnabled = default, bool? includeRoleAssignment = default, bool? includeManagedResource = default, IEnumerable<string> azureResourcesToExclude = default, IEnumerable<string> terraformResourcesToExclude = default, IEnumerable<AzureExtensionResourceType> extensionsToInclude = default)
        {
            extensionsToInclude ??= new ChangeTrackingList<AzureExtensionResourceType>();
            azureResourcesToExclude ??= new ChangeTrackingList<string>();
            terraformResourcesToExclude ??= new ChangeTrackingList<string>();

            return new UnknownCommonExportProperties(
                @type is null ? default : new CommonExportType(@type),
                targetProvider,
                isOutputFullPropertiesEnabled,
                isMaskSensitiveEnabled,
                includeRoleAssignment,
                extensionsToInclude.ToList(),
                includeManagedResource,
                azureResourcesToExclude.ToList(),
                terraformResourcesToExclude.ToList(),
                default);
        }

        // Appends `extensionsToInclude` at the end instead of inserting it before `includeManagedResource`
        // so existing positional callers keep compiling cleanly.
        /// <summary> Uses ARG (Azure Resource Graph) query to choose resources to be exported. </summary>
        /// <param name="targetProvider"> The target Azure Terraform provider. Defaults to `azurerm`. </param>
        /// <param name="isOutputFullPropertiesEnabled"> Whether to output all non-computed properties in the generated Terraform configuration. If set to `false` empty-valued properties will be omitted from the configuration. Defaults to `true`. </param>
        /// <param name="isMaskSensitiveEnabled"> Mask sensitive attributes in the Terraform configuration. Defaults to `true`. </param>
        /// <param name="includeRoleAssignment"> Whether to include role assignments assigned to the resources exported. Defaults to `false`. This is deprecated in favor of `includeExtensions` (with `role-assignments` specified). </param>
        /// <param name="includeManagedResource"> Whether to include internal resources managed by Azure in the exported configuration. Defaults to `false`. </param>
        /// <param name="azureResourcesToExclude"> Excludes specified Azure Resource Ids. Case-insensitive Azure Resource ID regular expression. Example: `["/subscriptions/[0-9a-f-]+/resourceGroups/my-rg.*"]`. </param>
        /// <param name="terraformResourcesToExclude"> Excludes specified Terraform resource types. Example: `["azurerm_virtual_network"]`. </param>
        /// <param name="query"> The ARG where predicate. Multiple predicates can be combined using `and` operator. Example: `resourceGroup =~ "my-rg" and type =~ "microsoft.network/virtualnetworks"`. The default ARG table is `Resources`, use 'table' property to query a different table. </param>
        /// <param name="namePattern"> The id prefix for the exported Terraform resources. Defaults to `res-`. </param>
        /// <param name="isRecursive"> Recursively includes child resources. Defaults to `false`. </param>
        /// <param name="includeResourceGroup"> Includes the resource group in the exported Terraform resources. Defaults to `false`. </param>
        /// <param name="table"> The ARG table name. Defaults to 'Resources'. </param>
        /// <param name="authorizationScopeFilter"> The ARG Scope Filter parameter. </param>
        /// <param name="extensionsToInclude"> Include extension resource types directly associated to the resources exported. </param>
        /// <returns> A new <see cref="Models.ExportQueryTerraform"/> instance for mocking. </returns>
        public static ExportQueryTerraform ExportQueryTerraform(TargetTerraformProvider? targetProvider = default, bool? isOutputFullPropertiesEnabled = default, bool? isMaskSensitiveEnabled = default, bool? includeRoleAssignment = default, bool? includeManagedResource = default, IEnumerable<string> azureResourcesToExclude = default, IEnumerable<string> terraformResourcesToExclude = default, string query = default, string namePattern = default, bool? isRecursive = default, bool? includeResourceGroup = default, string table = default, TerraformAuthorizationScopeFilter? authorizationScopeFilter = default, IEnumerable<AzureExtensionResourceType> extensionsToInclude = default)
        {
            extensionsToInclude ??= new ChangeTrackingList<AzureExtensionResourceType>();
            azureResourcesToExclude ??= new ChangeTrackingList<string>();
            terraformResourcesToExclude ??= new ChangeTrackingList<string>();

            return new ExportQueryTerraform(
                CommonExportType.ExportQuery,
                targetProvider,
                isOutputFullPropertiesEnabled,
                isMaskSensitiveEnabled,
                includeRoleAssignment,
                extensionsToInclude.ToList(),
                includeManagedResource,
                azureResourcesToExclude.ToList(),
                terraformResourcesToExclude.ToList(),
                default,
                query,
                namePattern,
                isRecursive,
                includeResourceGroup,
                table,
                authorizationScopeFilter);
        }

        // Appends `extensionsToInclude` at the end instead of inserting it before `includeManagedResource`
        // so existing positional callers keep compiling cleanly.
        /// <summary> Specified resources to be exported by their ids. </summary>
        /// <param name="targetProvider"> The target Azure Terraform provider. Defaults to `azurerm`. </param>
        /// <param name="isOutputFullPropertiesEnabled"> Whether to output all non-computed properties in the generated Terraform configuration. If set to `false` empty-valued properties will be omitted from the configuration. Defaults to `true`. </param>
        /// <param name="isMaskSensitiveEnabled"> Mask sensitive attributes in the Terraform configuration. Defaults to `true`. </param>
        /// <param name="includeRoleAssignment"> Whether to include role assignments assigned to the resources exported. Defaults to `false`. This is deprecated in favor of `includeExtensions` (with `role-assignments` specified). </param>
        /// <param name="includeManagedResource"> Whether to include internal resources managed by Azure in the exported configuration. Defaults to `false`. </param>
        /// <param name="azureResourcesToExclude"> Excludes specified Azure Resource Ids. Case-insensitive Azure Resource ID regular expression. Example: `["/subscriptions/[0-9a-f-]+/resourceGroups/my-rg.*"]`. </param>
        /// <param name="terraformResourcesToExclude"> Excludes specified Terraform resource types. Example: `["azurerm_virtual_network"]`. </param>
        /// <param name="resourceIds"> The id(s) of the resource to be exported. Example: `["/subscriptions/12345678-1234-1234-1234-1234567890ab/resourceGroups/my-rg"]. </param>
        /// <param name="resourceName"> The Terraform id of the exported resource. Only effective when `resourceIds` contains only one item. Defaults to `res-0`. </param>
        /// <param name="resourceType"> The Terraform resource type to map to. Only effective when `resourceIds` has one item. Example: `azurerm_virtual_network`. Automatic type mapping will be performed if not provided. </param>
        /// <param name="namePattern"> The id prefix for the exported Terraform resources. Defaults to `res-`. </param>
        /// <param name="recursive"> Recursively includes child resources. Defaults to `false`. </param>
        /// <param name="includeResourceGroup"> Includes the resource group in the exported Terraform resources. Defaults to `false`. </param>
        /// <param name="extensionsToInclude"> Include extension resource types directly associated to the resources exported. </param>
        /// <returns> A new <see cref="Models.ExportResourceTerraform"/> instance for mocking. </returns>
        public static ExportResourceTerraform ExportResourceTerraform(TargetTerraformProvider? targetProvider = default, bool? isOutputFullPropertiesEnabled = default, bool? isMaskSensitiveEnabled = default, bool? includeRoleAssignment = default, bool? includeManagedResource = default, IEnumerable<string> azureResourcesToExclude = default, IEnumerable<string> terraformResourcesToExclude = default, IEnumerable<ResourceIdentifier> resourceIds = default, string resourceName = default, string resourceType = default, string namePattern = default, bool? recursive = default, bool? includeResourceGroup = default, IEnumerable<AzureExtensionResourceType> extensionsToInclude = default)
        {
            extensionsToInclude ??= new ChangeTrackingList<AzureExtensionResourceType>();
            azureResourcesToExclude ??= new ChangeTrackingList<string>();
            terraformResourcesToExclude ??= new ChangeTrackingList<string>();
            resourceIds ??= new ChangeTrackingList<ResourceIdentifier>();

            return new ExportResourceTerraform(
                CommonExportType.ExportResource,
                targetProvider,
                isOutputFullPropertiesEnabled,
                isMaskSensitiveEnabled,
                includeRoleAssignment,
                extensionsToInclude.ToList(),
                includeManagedResource,
                azureResourcesToExclude.ToList(),
                terraformResourcesToExclude.ToList(),
                default,
                resourceIds.ToList(),
                resourceName,
                resourceType,
                namePattern,
                recursive,
                includeResourceGroup);
        }

        // Appends `extensionsToInclude` at the end instead of inserting it before `includeManagedResource`
        // so existing positional callers keep compiling cleanly.
        /// <summary> Export parameter for a resource group. </summary>
        /// <param name="targetProvider"> The target Azure Terraform provider. Defaults to `azurerm`. </param>
        /// <param name="isOutputFullPropertiesEnabled"> Whether to output all non-computed properties in the generated Terraform configuration. If set to `false` empty-valued properties will be omitted from the configuration. Defaults to `true`. </param>
        /// <param name="isMaskSensitiveEnabled"> Mask sensitive attributes in the Terraform configuration. Defaults to `true`. </param>
        /// <param name="includeRoleAssignment"> Whether to include role assignments assigned to the resources exported. Defaults to `false`. This is deprecated in favor of `includeExtensions` (with `role-assignments` specified). </param>
        /// <param name="includeManagedResource"> Whether to include internal resources managed by Azure in the exported configuration. Defaults to `false`. </param>
        /// <param name="azureResourcesToExclude"> Excludes specified Azure Resource Ids. Case-insensitive Azure Resource ID regular expression. Example: `["/subscriptions/[0-9a-f-]+/resourceGroups/my-rg.*"]`. </param>
        /// <param name="terraformResourcesToExclude"> Excludes specified Terraform resource types. Example: `["azurerm_virtual_network"]`. </param>
        /// <param name="resourceGroupName"> The name of the resource group to be exported. </param>
        /// <param name="namePattern"> The id prefix for the exported Terraform resources. Defaults to `res-`. </param>
        /// <param name="extensionsToInclude"> Include extension resource types directly associated to the resources exported. </param>
        /// <returns> A new <see cref="Models.ExportResourceGroupTerraform"/> instance for mocking. </returns>
        public static ExportResourceGroupTerraform ExportResourceGroupTerraform(TargetTerraformProvider? targetProvider = default, bool? isOutputFullPropertiesEnabled = default, bool? isMaskSensitiveEnabled = default, bool? includeRoleAssignment = default, bool? includeManagedResource = default, IEnumerable<string> azureResourcesToExclude = default, IEnumerable<string> terraformResourcesToExclude = default, string resourceGroupName = default, string namePattern = default, IEnumerable<AzureExtensionResourceType> extensionsToInclude = default)
        {
            extensionsToInclude ??= new ChangeTrackingList<AzureExtensionResourceType>();
            azureResourcesToExclude ??= new ChangeTrackingList<string>();
            terraformResourcesToExclude ??= new ChangeTrackingList<string>();

            return new ExportResourceGroupTerraform(
                CommonExportType.ExportResourceGroup,
                targetProvider,
                isOutputFullPropertiesEnabled,
                isMaskSensitiveEnabled,
                includeRoleAssignment,
                extensionsToInclude.ToList(),
                includeManagedResource,
                azureResourcesToExclude.ToList(),
                terraformResourcesToExclude.ToList(),
                default,
                resourceGroupName,
                namePattern);
        }
    }
}
