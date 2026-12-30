// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Provisioning.Cdn
{
    internal partial class FrontDoorCustomDomainProperties
    {
        private FrontDoorCustomDomainMtlsSettings _mtlsSettings;

        // The base model is abstract, and providing a default concrete model would enable mTLS implicitly.
        [CodeGenMember("MtlsSettings")]
        public FrontDoorCustomDomainMtlsSettings MtlsSettings
        {
            get => _mtlsSettings;
            set
            {
                Initialize();
                if (value is null)
                {
                    ProvisionableProperties.Remove(nameof(MtlsSettings));
                    _mtlsSettings = null;
                }
                else
                {
                    _mtlsSettings = DefineModelProperty(nameof(MtlsSettings), ["mtlsSettings"], value);
                }
            }
        }
    }
}
