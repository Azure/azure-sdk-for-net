// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.Terraform.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.Terraform.Tests
{
    public class ArmTerraformModelFactoryTests
    {
        [Test]
        public void CommonExportProperties_OmitAndPopulateExtensionsToInclude()
        {
            CommonExportProperties withoutExtensions = ArmTerraformModelFactory.CommonExportProperties(
                type: "CustomType",
                targetProvider: TargetTerraformProvider.AzApi,
                isOutputFullPropertiesEnabled: false,
                isMaskSensitiveEnabled: false,
                includeRoleAssignment: true,
                includeManagedResource: true,
                azureResourcesToExclude: new[] { "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-exclude" },
                terraformResourcesToExclude: new[] { "azurerm_virtual_network" });

            Assert.That(withoutExtensions.TargetProvider, Is.EqualTo(TargetTerraformProvider.AzApi));
            Assert.That(withoutExtensions.IsOutputFullPropertiesEnabled, Is.False);
            Assert.That(withoutExtensions.IsMaskSensitiveEnabled, Is.False);
            Assert.That(withoutExtensions.IncludeRoleAssignment, Is.True);
            Assert.That(withoutExtensions.IncludeManagedResource, Is.True);
            Assert.That(withoutExtensions.AzureResourcesToExclude, Is.EqualTo(new[] { "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-exclude" }));
            Assert.That(withoutExtensions.TerraformResourcesToExclude, Is.EqualTo(new[] { "azurerm_virtual_network" }));
            Assert.That(withoutExtensions.ExtensionsToInclude, Is.Empty);

            AzureExtensionResourceType[] extensions = new[]
            {
                AzureExtensionResourceType.RoleAssignments,
                AzureExtensionResourceType.Locks
            };

            CommonExportProperties withExtensions = ArmTerraformModelFactory.CommonExportProperties(
                "CustomType",
                TargetTerraformProvider.AzureRM,
                true,
                true,
                false,
                extensions,
                true,
                new[] { "/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-a" },
                new[] { "azurerm_storage_account" });

            Assert.That(withExtensions.TargetProvider, Is.EqualTo(TargetTerraformProvider.AzureRM));
            Assert.That(withExtensions.IncludeManagedResource, Is.True);
            Assert.That(withExtensions.ExtensionsToInclude, Is.EqualTo(extensions));
        }

        [Test]
        public void ExportQueryTerraform_OmitAndPopulateExtensionsToInclude()
        {
            ExportQueryTerraform withoutExtensions = ArmTerraformModelFactory.ExportQueryTerraform(
                targetProvider: TargetTerraformProvider.AzApi,
                isOutputFullPropertiesEnabled: false,
                isMaskSensitiveEnabled: true,
                includeRoleAssignment: false,
                includeManagedResource: true,
                azureResourcesToExclude: new[] { "exclude-az" },
                terraformResourcesToExclude: new[] { "exclude-tf" },
                query: "resourceGroup =~ \"rg-test\"",
                namePattern: "res-",
                isRecursive: true,
                includeResourceGroup: true,
                table: "Resources",
                authorizationScopeFilter: TerraformAuthorizationScopeFilter.AtScopeAndBelow);

            Assert.That(withoutExtensions.TargetProvider, Is.EqualTo(TargetTerraformProvider.AzApi));
            Assert.That(withoutExtensions.IsOutputFullPropertiesEnabled, Is.False);
            Assert.That(withoutExtensions.IsMaskSensitiveEnabled, Is.True);
            Assert.That(withoutExtensions.IncludeRoleAssignment, Is.False);
            Assert.That(withoutExtensions.IncludeManagedResource, Is.True);
            Assert.That(withoutExtensions.AzureResourcesToExclude, Is.EqualTo(new[] { "exclude-az" }));
            Assert.That(withoutExtensions.TerraformResourcesToExclude, Is.EqualTo(new[] { "exclude-tf" }));
            Assert.That(withoutExtensions.Query, Is.EqualTo("resourceGroup =~ \"rg-test\""));
            Assert.That(withoutExtensions.NamePattern, Is.EqualTo("res-"));
            Assert.That(withoutExtensions.IsRecursive, Is.True);
            Assert.That(withoutExtensions.IncludeResourceGroup, Is.True);
            Assert.That(withoutExtensions.Table, Is.EqualTo("Resources"));
            Assert.That(withoutExtensions.AuthorizationScopeFilter, Is.EqualTo(TerraformAuthorizationScopeFilter.AtScopeAndBelow));
            Assert.That(withoutExtensions.ExtensionsToInclude, Is.Empty);

            AzureExtensionResourceType[] extensions = new[]
            {
                AzureExtensionResourceType.DiagnosticSettings,
                AzureExtensionResourceType.RoleAssignments
            };

            ExportQueryTerraform withExtensions = ArmTerraformModelFactory.ExportQueryTerraform(
                TargetTerraformProvider.AzureRM,
                true,
                false,
                false,
                extensions,
                false,
                null,
                null,
                "type =~ \"microsoft.network/virtualnetworks\"",
                "vnet-",
                false,
                false,
                "Resources",
                TerraformAuthorizationScopeFilter.AtScopeExact);

            Assert.That(withExtensions.Query, Is.EqualTo("type =~ \"microsoft.network/virtualnetworks\""));
            Assert.That(withExtensions.AuthorizationScopeFilter, Is.EqualTo(TerraformAuthorizationScopeFilter.AtScopeExact));
            Assert.That(withExtensions.ExtensionsToInclude, Is.EqualTo(extensions));
        }

        [Test]
        public void ExportResourceTerraform_OmitAndPopulateExtensionsToInclude()
        {
            ResourceIdentifier resourceId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg-test/providers/Microsoft.Network/virtualNetworks/vnet-1");

            ExportResourceTerraform withoutExtensions = ArmTerraformModelFactory.ExportResourceTerraform(
                targetProvider: TargetTerraformProvider.AzureRM,
                isOutputFullPropertiesEnabled: true,
                isMaskSensitiveEnabled: false,
                includeRoleAssignment: true,
                includeManagedResource: true,
                azureResourcesToExclude: new[] { "exclude-az" },
                terraformResourcesToExclude: new[] { "exclude-tf" },
                resourceIds: new[] { resourceId },
                resourceName: "res-0",
                resourceType: "azurerm_virtual_network",
                namePattern: "res-",
                recursive: true,
                includeResourceGroup: true);

            Assert.That(withoutExtensions.IncludeManagedResource, Is.True);
            Assert.That(withoutExtensions.ResourceIds, Is.EqualTo(new[] { resourceId }));
            Assert.That(withoutExtensions.ResourceName, Is.EqualTo("res-0"));
            Assert.That(withoutExtensions.ResourceType, Is.EqualTo("azurerm_virtual_network"));
            Assert.That(withoutExtensions.NamePattern, Is.EqualTo("res-"));
            Assert.That(withoutExtensions.Recursive, Is.True);
            Assert.That(withoutExtensions.IncludeResourceGroup, Is.True);
            Assert.That(withoutExtensions.ExtensionsToInclude, Is.Empty);

            AzureExtensionResourceType[] extensions = new[] { AzureExtensionResourceType.Locks };

            ExportResourceTerraform withExtensions = ArmTerraformModelFactory.ExportResourceTerraform(
                TargetTerraformProvider.AzApi,
                false,
                true,
                false,
                extensions,
                false,
                null,
                null,
                new[] { resourceId },
                "res-1",
                "azurerm_virtual_network",
                "pfx-",
                false,
                false);

            Assert.That(withExtensions.ResourceIds, Is.EqualTo(new[] { resourceId }));
            Assert.That(withExtensions.NamePattern, Is.EqualTo("pfx-"));
            Assert.That(withExtensions.ExtensionsToInclude, Is.EqualTo(extensions));
        }

        [Test]
        public void ExportResourceGroupTerraform_OmitAndPopulateExtensionsToInclude()
        {
            ExportResourceGroupTerraform withoutExtensions = ArmTerraformModelFactory.ExportResourceGroupTerraform(
                targetProvider: TargetTerraformProvider.AzureRM,
                isOutputFullPropertiesEnabled: false,
                isMaskSensitiveEnabled: false,
                includeRoleAssignment: true,
                includeManagedResource: true,
                azureResourcesToExclude: new[] { "exclude-az" },
                terraformResourcesToExclude: new[] { "exclude-tf" },
                resourceGroupName: "rg-test",
                namePattern: "rg-res-");

            Assert.That(withoutExtensions.IncludeManagedResource, Is.True);
            Assert.That(withoutExtensions.ResourceGroupName, Is.EqualTo("rg-test"));
            Assert.That(withoutExtensions.NamePattern, Is.EqualTo("rg-res-"));
            Assert.That(withoutExtensions.ExtensionsToInclude, Is.Empty);

            AzureExtensionResourceType[] extensions = new[]
            {
                AzureExtensionResourceType.RoleAssignments,
                AzureExtensionResourceType.Locks,
                AzureExtensionResourceType.DiagnosticSettings
            };

            ExportResourceGroupTerraform withExtensions = ArmTerraformModelFactory.ExportResourceGroupTerraform(
                TargetTerraformProvider.AzApi,
                true,
                true,
                false,
                extensions,
                false,
                null,
                null,
                "rg-prod",
                "prod-");

            Assert.That(withExtensions.ResourceGroupName, Is.EqualTo("rg-prod"));
            Assert.That(withExtensions.NamePattern, Is.EqualTo("prod-"));
            Assert.That(withExtensions.ExtensionsToInclude, Is.EqualTo(extensions));
        }

        [Test]
        public void ExtensionsToInclude_JsonRoundTripSerialization()
        {
            ExportResourceGroupTerraform model = new ExportResourceGroupTerraform("rg-roundtrip");
            model.ExtensionsToInclude.Add(AzureExtensionResourceType.RoleAssignments);
            model.ExtensionsToInclude.Add(AzureExtensionResourceType.Locks);
            model.ExtensionsToInclude.Add(AzureExtensionResourceType.DiagnosticSettings);
            model.ExtensionsToInclude.Add(new AzureExtensionResourceType("custom-extension"));

            BinaryData serialized = ModelReaderWriter.Write(model, ModelReaderWriterOptions.Json, AzureResourceManagerTerraformContext.Default);
            using (JsonDocument doc = JsonDocument.Parse(serialized))
            {
                Assert.That(doc.RootElement.TryGetProperty("includeExtensions", out JsonElement includeExtensionsProp), Is.True);
                List<string> wireValues = new List<string>();
                foreach (JsonElement item in includeExtensionsProp.EnumerateArray())
                {
                    wireValues.Add(item.GetString());
                }

                Assert.That(wireValues, Is.EqualTo(new[] { "role-assignments", "locks", "diagnostic-settings", "custom-extension" }));
            }

            CommonExportProperties deserializedBase = ModelReaderWriter.Read<CommonExportProperties>(serialized, ModelReaderWriterOptions.Json, AzureResourceManagerTerraformContext.Default);
            Assert.That(deserializedBase, Is.InstanceOf<ExportResourceGroupTerraform>());
            ExportResourceGroupTerraform deserialized = (ExportResourceGroupTerraform)deserializedBase;
            Assert.That(deserialized.ResourceGroupName, Is.EqualTo("rg-roundtrip"));
            Assert.That(deserialized.ExtensionsToInclude, Is.EqualTo(new[]
            {
                AzureExtensionResourceType.RoleAssignments,
                AzureExtensionResourceType.Locks,
                AzureExtensionResourceType.DiagnosticSettings,
                new AzureExtensionResourceType("custom-extension")
            }));

            ExportQueryTerraform emptyExtensionsModel = new ExportQueryTerraform("resourceGroup =~ \"rg-empty\"");
            BinaryData emptySerialized = ModelReaderWriter.Write(emptyExtensionsModel, ModelReaderWriterOptions.Json, AzureResourceManagerTerraformContext.Default);
            using (JsonDocument emptyDoc = JsonDocument.Parse(emptySerialized))
            {
                Assert.That(emptyDoc.RootElement.TryGetProperty("includeExtensions", out _), Is.False);
            }
        }
    }
}
