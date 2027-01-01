// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Provisioning.Cdn
{
    internal partial class FrontDoorCustomDomainProperties
    {
        private FrontDoorCustomDomainMtlsSettings _mtlsSettings;

        // Keep a reference placeholder without enabling mTLS or reparenting a settings instance already in use.
        [CodeGenMember("MtlsSettings")]
        public FrontDoorCustomDomainMtlsSettings MtlsSettings
        {
            get
            {
                Initialize();
                return _mtlsSettings;
            }
            set
            {
                Initialize();
                if (ReferenceEquals(value, _mtlsSettings))
                {
                    return;
                }
                if (value is null)
                {
                    _mtlsSettings = DefineModelProperty<FrontDoorCustomDomainMtlsSettings>(
                        nameof(MtlsSettings), ["mtlsSettings"], new FrontDoorCustomDomainMtlsSettingsReference());
                }
                else if (((IBicepValue)value).Self is null)
                {
                    AssignOrReplace(ref _mtlsSettings, value);
                }
                else
                {
                    FrontDoorCustomDomainMtlsSettings reference = new FrontDoorCustomDomainMtlsSettingsReference();
                    ((IBicepValue)reference).Assign(value);
                    ((IBicepValue)reference).Expression = value.ToBicepExpression();
                    AssignOrReplace(ref _mtlsSettings, reference);
                }
            }
        }

        partial void DefineAdditionalProperties()
        {
            _mtlsSettings = DefineModelProperty<FrontDoorCustomDomainMtlsSettings>(
                nameof(MtlsSettings), ["mtlsSettings"], new FrontDoorCustomDomainMtlsSettingsReference());
        }
    }
}
