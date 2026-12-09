// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB.Models
{
    public partial class HorizonDBPoolPatchProperties
    {
        // The service requires a management type when scheduledMaintenance is present; omit empty wrappers without discarding unknown fields.
        /// <summary> Gets or sets whether scheduled maintenance is managed by the system or by the user. Omission preserves the current configuration. </summary>
        [CodeGenMember("MaintenanceManagementType")]
        public HorizonDBScheduledMaintenanceManagementType? MaintenanceManagementType
        {
            get => ScheduledMaintenance?.MaintenanceManagementType;
            set
            {
                if (value.HasValue)
                {
                    ScheduledMaintenance ??= new ScheduledMaintenancePropertiesForPatchUpdate();
                    ScheduledMaintenance.MaintenanceManagementType = value;
                }
                else if (ScheduledMaintenance != null)
                {
                    ScheduledMaintenance.MaintenanceManagementType = null;
                    if (!ScheduledMaintenance.HasUnknownProperties())
                    {
                        ScheduledMaintenance = null;
                    }
                }
            }
        }
    }
}
