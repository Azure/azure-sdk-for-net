// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ComponentModel;
using Azure.ResourceManager.AppService;

namespace Azure.ResourceManager.AppService.Models
{
    public partial class DefaultIdentity
    {
        // GA shipped ManagedServiceIdentityType (None=0, SystemAssigned=1, UserAssigned=2, SystemAssignedUserAssigned=3),
        // whose ordinals differ from AppServiceManagedServiceIdentityType (SystemAssigned=0, UserAssigned=1,
        // SystemAssignedUserAssigned=2, None=3). Map explicitly by enum member name instead of casting ordinals.
        /// <summary> Type of managed service identity. </summary>
        [WirePath("identityType")]
        [Obsolete("This property is deprecated and will be removed in a future release. Please use ManagedServiceIdentityType instead.")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType? IdentityType
        {
            get => ManagedServiceIdentityType switch
            {
                null => null,
                AppServiceManagedServiceIdentityType.None => Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.None,
                AppServiceManagedServiceIdentityType.SystemAssigned => Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.SystemAssigned,
                AppServiceManagedServiceIdentityType.UserAssigned => Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.UserAssigned,
                AppServiceManagedServiceIdentityType.SystemAssignedUserAssigned => Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.SystemAssignedUserAssigned,
                _ => throw new ArgumentOutOfRangeException(nameof(ManagedServiceIdentityType), ManagedServiceIdentityType, "Unknown AppServiceManagedServiceIdentityType value.")
            };
            set => ManagedServiceIdentityType = value switch
            {
                null => null,
                Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.None => AppServiceManagedServiceIdentityType.None,
                Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.SystemAssigned => AppServiceManagedServiceIdentityType.SystemAssigned,
                Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.UserAssigned => AppServiceManagedServiceIdentityType.UserAssigned,
                Azure.ResourceManager.AppService.Models.ManagedServiceIdentityType.SystemAssignedUserAssigned => AppServiceManagedServiceIdentityType.SystemAssignedUserAssigned,
                _ => throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown ManagedServiceIdentityType value.")
            };
        }
    }
}
