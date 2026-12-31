// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

// Moved out of Generated because the source specification has not yet been migrated to TypeSpec.

#nullable disable

namespace Azure.ResourceManager.Resources.Models
{
    /// <summary> The identity type. </summary>
    public enum ArmApplicationManagedIdentityType
    {
        /// <summary> None. </summary>
        None,
        /// <summary> SystemAssigned. </summary>
        SystemAssigned,
        /// <summary> UserAssigned. </summary>
        UserAssigned,
        /// <summary> SystemAssigned, UserAssigned. </summary>
        SystemAssignedUserAssigned
    }
}
