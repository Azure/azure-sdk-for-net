// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.PureStorageBlock.Models
{
    // The generated factories drop these flattened arguments when the update wrappers are renamed.
    [CodeGenSuppress("PureStorageReservationPatch", typeof(IDictionary<string, string>), typeof(PureStorageUserDetails))]
    [CodeGenSuppress("PureStoragePoolPatch", typeof(ManagedServiceIdentity), typeof(IDictionary<string, string>), typeof(long?))]
    public static partial class ArmPureStorageBlockModelFactory
    {
        /// <param name="tags"> Resource tags. </param>
        /// <param name="reservationUpdateUser"> User details. </param>
        /// <returns> A new <see cref="PureStorageReservationPatch"/> instance for mocking. </returns>
        public static PureStorageReservationPatch PureStorageReservationPatch(IDictionary<string, string> tags = default, PureStorageUserDetails reservationUpdateUser = default)
        {
            return new PureStorageReservationPatch(
                tags ?? new ChangeTrackingDictionary<string, string>(),
                reservationUpdateUser is null ? default : new PureStorageReservationUpdateProperties(reservationUpdateUser, default),
                default);
        }

        /// <param name="identity"> The managed service identities assigned to this resource. </param>
        /// <param name="tags"> Resource tags. </param>
        /// <param name="storagePoolUpdateProvisionedBandwidthMbPerSec"> Total bandwidth provisioned for the pool, in MB/s. </param>
        /// <returns> A new <see cref="PureStoragePoolPatch"/> instance for mocking. </returns>
        public static PureStoragePoolPatch PureStoragePoolPatch(ManagedServiceIdentity identity = default, IDictionary<string, string> tags = default, long? storagePoolUpdateProvisionedBandwidthMbPerSec = default)
        {
            return new PureStoragePoolPatch(
                identity,
                tags ?? new ChangeTrackingDictionary<string, string>(),
                storagePoolUpdateProvisionedBandwidthMbPerSec.HasValue ? new PureStoragePoolUpdateProperties(storagePoolUpdateProvisionedBandwidthMbPerSec, default) : default,
                default);
        }
    }
}
