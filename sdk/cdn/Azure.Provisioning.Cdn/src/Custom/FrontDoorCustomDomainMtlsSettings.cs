// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Provisioning.Cdn
{
    // Only the concrete settings types initialize the required scenario discriminator.
    [CodeGenSuppress(nameof(FrontDoorCustomDomainMtlsSettings))]
    public abstract partial class FrontDoorCustomDomainMtlsSettings
    {
        private protected FrontDoorCustomDomainMtlsSettings()
        {
        }
    }
}
