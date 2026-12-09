// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Linq;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.HorizonDB.Models
{
    [CodeGenSuppress("ChangeDataCaptureConfigurationPatch", typeof(ChangeDataCaptureDesiredState?))]
    [CodeGenSuppress("ChangeDataCaptureDestinationPatch", typeof(ChangeDataCaptureDesiredState?))]
    [CodeGenSuppress("MicrosoftEntraAuthenticationPatch", typeof(HorizonDBAuthenticationState?))]
    public static partial class ArmHorizonDBModelFactory
    {
        // Match the customized public state property instead of exposing the internal wrapper name.
        /// <summary> Creates a change data capture configuration patch for mocking. </summary>
        /// <param name="desiredState"> The requested configuration state. </param>
        /// <returns> A configuration patch. </returns>
        public static ChangeDataCaptureConfigurationPatch ChangeDataCaptureConfigurationPatch(ChangeDataCaptureDesiredState? desiredState = default)
            => new ChangeDataCaptureConfigurationPatch(desiredState is null ? null : new ChangeDataCaptureConfigurationPropertiesForPatchUpdate(desiredState, default), default);

        // Match the customized public state property instead of exposing the internal wrapper name.
        /// <summary> Creates a change data capture destination patch for mocking. </summary>
        /// <param name="desiredState"> The requested destination state. </param>
        /// <returns> A destination patch. </returns>
        public static ChangeDataCaptureDestinationPatch ChangeDataCaptureDestinationPatch(ChangeDataCaptureDesiredState? desiredState = default)
            => new ChangeDataCaptureDestinationPatch(desiredState is null ? null : new ChangeDataCaptureDestinationPropertiesForPatchUpdate(desiredState, default), default);

        // Match the customized public state property instead of exposing the internal wrapper name.
        /// <summary> Creates a Microsoft Entra authentication patch for mocking. </summary>
        /// <param name="state"> The requested authentication state. </param>
        /// <returns> An authentication patch. </returns>
        public static MicrosoftEntraAuthenticationPatch MicrosoftEntraAuthenticationPatch(HorizonDBAuthenticationState? state = default)
            => new MicrosoftEntraAuthenticationPatch(state is null ? null : new MicrosoftEntraAuthenticationPropertiesForPatchUpdate(state, default), default);

        // The internal maintenance-wrapper customization prevents generation of this existing flattened factory.
        /// <summary> Creates pool patch properties for mocking. </summary>
        /// <param name="computeModel"> The compute model properties to update. </param>
        /// <param name="nodeCount"> The number of nodes to allocate. </param>
        /// <param name="highAvailabilityMode"> The high-availability mode. </param>
        /// <param name="parameterGroup"> The parameter group to associate with the pool. </param>
        /// <param name="maintenanceManagementType"> The scheduled maintenance management type. </param>
        /// <returns> Pool patch properties. </returns>
        public static HorizonDBPoolPatchProperties HorizonDBPoolPatchProperties(
            HorizonDBPoolComputeModelPatch computeModel = default,
            int? nodeCount = default,
            PoolHighAvailabilityMode? highAvailabilityMode = default,
            PoolParameterGroupReferencePatch parameterGroup = default,
            HorizonDBScheduledMaintenanceManagementType? maintenanceManagementType = default)
            => new HorizonDBPoolPatchProperties(
                computeModel,
                nodeCount,
                highAvailabilityMode is null ? null : new PoolHighAvailabilityPatch(highAvailabilityMode, default),
                parameterGroup,
                maintenanceManagementType is null ? null : new ScheduledMaintenancePropertiesForPatchUpdate(maintenanceManagementType, default),
                default);

        /// <summary> Initializes a new instance of <see cref="HorizonDBProvisionedComputeModelCapability"/> for mocking. </summary>
        /// <param name="recommendedVCoreCount"> The recommended provisioned vCore count. </param>
        /// <param name="supportedComputeSizes"> The supported provisioned compute sizes. </param>
        /// <returns> A new provisioned compute model capability. </returns>
        public static HorizonDBProvisionedComputeModelCapability HorizonDBProvisionedComputeModelCapability(
            int recommendedVCoreCount = default,
            IEnumerable<HorizonDBComputeSizeCapability> supportedComputeSizes = default)
        {
            return new HorizonDBProvisionedComputeModelCapability(
                PoolComputeModelType.Provisioned,
                default,
                recommendedVCoreCount,
                supportedComputeSizes?.ToList() ?? new List<HorizonDBComputeSizeCapability>());
        }
    }
}
