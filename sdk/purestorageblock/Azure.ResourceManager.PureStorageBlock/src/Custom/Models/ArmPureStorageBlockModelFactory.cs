// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    // Renaming synthesized update wrappers changes flattened factory parameter names. Keep the
    // 1.0.1 signatures and optional defaults so positional and named-argument callers still compile.
    [CodeGenSuppress("PureStorageReservationPatch", typeof(IDictionary<string, string>), typeof(PureStorageUserDetails))]
    [CodeGenSuppress("PureStoragePoolPatch", typeof(ManagedServiceIdentity), typeof(IDictionary<string, string>), typeof(long?))]
    [CodeGenSuppress("PureStorageAvsVmPatch", typeof(PureStorageSoftDeletionState))]
    [CodeGenSuppress("PureStorageAvsVmVolumePatch", typeof(PureStorageSoftDeletionState))]
    [CodeGenSuppress("PureStorageAvsStorageContainerVolumePatch", typeof(PureStorageSoftDeletionState))]
    public static partial class ArmPureStorageBlockModelFactory
    {
        // The renamed reservation wrapper still stores the user under properties.user; recreating
        // that wrapper preserves the GA reservationUpdateUser argument rather than renaming it.
        /// <summary> Initializes a new instance of <see cref="Models.PureStorageReservationPatch"/>. </summary>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="reservationUpdateUser"> User details. </param>
        /// <returns> A new <see cref="Models.PureStorageReservationPatch"/> instance for mocking. </returns>
        public static PureStorageReservationPatch PureStorageReservationPatch(IDictionary<string, string> tags = default, PureStorageUserDetails reservationUpdateUser = default)
        {
            return new PureStorageReservationPatch(
                tags ?? new ChangeTrackingDictionary<string, string>(),
                reservationUpdateUser is null ? default : new PureStorageReservationUpdateProperties(reservationUpdateUser, default),
                default);
        }

        // Bandwidth is no longer flattened because the wrapper also contains console settings.
        // Preserve the GA optional bandwidth argument while leaving the new settings unspecified.
        /// <summary> Initializes a new instance of <see cref="Models.PureStoragePoolPatch"/>. </summary>
        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="storagePoolUpdateProvisionedBandwidthMbPerSec"> Total bandwidth provisioned for the pool, in MB/s. </param>
        /// <returns> A new <see cref="Models.PureStoragePoolPatch"/> instance for mocking. </returns>
        public static PureStoragePoolPatch PureStoragePoolPatch(ManagedServiceIdentity identity = default, IDictionary<string, string> tags = default, long? storagePoolUpdateProvisionedBandwidthMbPerSec = default)
        {
            return new PureStoragePoolPatch(
                identity,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                storagePoolUpdateProvisionedBandwidthMbPerSec.HasValue ? new PureStoragePoolUpdateProperties(storagePoolUpdateProvisionedBandwidthMbPerSec, default, default) : default,
                default);
        }

        // Preserve the GA named argument after the synthesized VM update wrapper gained a prefix.
        /// <summary> Initializes a new instance of <see cref="Models.PureStorageAvsVmPatch"/>. </summary>
        /// <param name="avsVmUpdateSoftDeletion"> AVS VM's soft-deletion state. </param>
        /// <returns> A new <see cref="Models.PureStorageAvsVmPatch"/> instance for mocking. </returns>
        public static PureStorageAvsVmPatch PureStorageAvsVmPatch(PureStorageSoftDeletionState avsVmUpdateSoftDeletion = default)
        {
            return new PureStorageAvsVmPatch(avsVmUpdateSoftDeletion is null ? default : new PureStorageAvsVmUpdateProperties(avsVmUpdateSoftDeletion, default), default);
        }

        // Preserve the GA named argument after the synthesized VM volume update wrapper gained a prefix.
        /// <summary> Initializes a new instance of <see cref="Models.PureStorageAvsVmVolumePatch"/>. </summary>
        /// <param name="avsVmVolumeUpdateSoftDeletion"> Volume's soft-deletion state. </param>
        /// <returns> A new <see cref="Models.PureStorageAvsVmVolumePatch"/> instance for mocking. </returns>
        public static PureStorageAvsVmVolumePatch PureStorageAvsVmVolumePatch(PureStorageSoftDeletionState avsVmVolumeUpdateSoftDeletion = default)
        {
            return new PureStorageAvsVmVolumePatch(avsVmVolumeUpdateSoftDeletion is null ? default : new PureStorageAvsVmVolumeUpdateProperties(avsVmVolumeUpdateSoftDeletion, default), default);
        }

        // Preserve the GA named argument after the storage container volume update wrapper gained a prefix.
        /// <summary> Initializes a new instance of <see cref="Models.PureStorageAvsStorageContainerVolumePatch"/>. </summary>
        /// <param name="avsStorageContainerVolumeUpdateSoftDeletion"> Volume's soft-deletion state. </param>
        /// <returns> A new <see cref="Models.PureStorageAvsStorageContainerVolumePatch"/> instance for mocking. </returns>
        public static PureStorageAvsStorageContainerVolumePatch PureStorageAvsStorageContainerVolumePatch(PureStorageSoftDeletionState avsStorageContainerVolumeUpdateSoftDeletion = default)
        {
            return new PureStorageAvsStorageContainerVolumePatch(avsStorageContainerVolumeUpdateSoftDeletion is null ? default : new PureStorageAvsStorageContainerVolumeUpdateProperties(avsStorageContainerVolumeUpdateSoftDeletion, default), default);
        }
    }
}
