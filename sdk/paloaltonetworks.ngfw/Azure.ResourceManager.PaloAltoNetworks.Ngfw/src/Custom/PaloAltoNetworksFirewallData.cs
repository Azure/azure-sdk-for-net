// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.ComponentModel;
using Azure.ResourceManager.PaloAltoNetworks.Ngfw.Models;

namespace Azure.ResourceManager.PaloAltoNetworks.Ngfw
{
    public partial class PaloAltoNetworksFirewallData
    {
        // Preserves backwards compatibility with GA 1.2.1 after StrataCloudManagerConfiguration gained
        // LinkCode and stopped being flattened to a single CloudManagerName property.
        /// <summary> Strata Cloud Manager name which is intended to manage the policy for this firewall. </summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public string CloudManagerName
        {
            get => StrataCloudManagerConfiguration?.CloudManagerName;
            set
            {
                if (value is null)
                {
                    if (StrataCloudManagerConfiguration is not null)
                    {
                        if (StrataCloudManagerConfiguration.LinkCode is null)
                        {
                            StrataCloudManagerConfiguration = null;
                        }
                        else
                        {
                            StrataCloudManagerConfiguration.CloudManagerName = null;
                        }
                    }
                }
                else if (StrataCloudManagerConfiguration is null)
                {
                    StrataCloudManagerConfiguration = new StrataCloudManagerConfiguration(value);
                }
                else
                {
                    StrataCloudManagerConfiguration.CloudManagerName = value;
                }
            }
        }
    }
}
