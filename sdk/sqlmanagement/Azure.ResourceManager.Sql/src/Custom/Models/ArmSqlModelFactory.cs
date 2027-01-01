// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Sql.Models
{
    // Preserve factory compatibility and collection-presence semantics until the generator supports them.
    [CodeGenSuppress("ReaderEndpointData", typeof(ResourceIdentifier), typeof(string), typeof(ResourceType), typeof(SystemData), typeof(ReaderEndpointProvisioningState?), typeof(ReaderEndpointPrimaryInfo), typeof(IEnumerable<ResourceIdentifier>), typeof(IDictionary<string, string>), typeof(AzureLocation?))]
    public static partial class ArmSqlModelFactory
    {
        // Keep omitted databases undefined rather than emitting an empty array: https://github.com/Azure/azure-sdk-for-net/issues/65808.
        /// <summary> Initializes a new instance of <see cref="Sql.ReaderEndpointData"/> for mocking. </summary>
        /// <param name="id"> Fully qualified resource ID for the resource. Ex - /subscriptions/{subscriptionId}/resourceGroups/{resourceGroupName}/providers/{resourceProviderNamespace}/{resourceType}/{resourceName}. </param>
        /// <param name="name"> The name of the resource. </param>
        /// <param name="resourceType"> The type of the resource. E.g. "Microsoft.Compute/virtualMachines" or "Microsoft.Storage/storageAccounts". </param>
        /// <param name="systemData"> Azure Resource Manager metadata containing createdBy and modifiedBy information. </param>
        /// <param name="provisioningState"> Provisioning state of the reader endpoint. </param>
        /// <param name="primaryInfo"> Primary database and server of the reader endpoint. </param>
        /// <param name="databases"> List of databases in the reader endpoint. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="location"> Resource location inherited from the parent server. </param>
        /// <returns> A new <see cref="Sql.ReaderEndpointData"/> instance for mocking. </returns>
        public static ReaderEndpointData ReaderEndpointData(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, ReaderEndpointProvisioningState? provisioningState = default, ReaderEndpointPrimaryInfo primaryInfo = default, IEnumerable<ResourceIdentifier> databases = default, IDictionary<string, string> tags = default, AzureLocation? location = default)
        {
            return new ReaderEndpointData(
                id,
                name,
                resourceType,
                systemData,
                provisioningState is null && primaryInfo is null && databases is null ? default : new ReaderEndpointProperties(
                    provisioningState,
                    primaryInfo,
                    databases is null ? new ChangeTrackingList<ResourceIdentifier>() : databases.ToList(),
                    default),
                tags ?? new ChangeTrackingDictionary<string, string>(),
                location,
                default);
        }

        /// <summary> Backward-compatible factory for the renamed <see cref="ManagedInstanceQueryData"/>. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("This function is obsolete and will be removed in a future release. Use ManagedInstanceQueryData instead.", false)]
        public static ManagedInstanceQuery ManagedInstanceQuery(ResourceIdentifier id = default, string name = default, ResourceType resourceType = default, SystemData systemData = default, string queryText = default)
        {
            throw new NotSupportedException("This function is obsolete and will be removed in a future release. Use ManagedInstanceQueryData instead.");
        }
    }
}
