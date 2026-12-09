// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

namespace Azure.ResourceManager.HorizonDB.Models
{
    internal partial class ScheduledMaintenancePropertiesForPatchUpdate
    {
        // Clearing the known scalar must not prune a wrapper containing future service properties.
        internal bool HasUnknownProperties() => _additionalBinaryDataProperties?.Count > 0;
    }
}
