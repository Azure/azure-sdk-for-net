// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905.
    // TCGC does not collect multi-level discriminated subtypes under DatabaseRecoveryConfig, so dispatch all four database discriminators here.
    // Remove after a generator upgrade includes the database subtypes in the generated root dispatcher.
    [CodeGenSuppress("DeserializeWorkloadConfig", typeof(JsonElement), typeof(ModelReaderWriterOptions))]
    public abstract partial class WorkloadConfig
    {
        internal static WorkloadConfig DeserializeWorkloadConfig(JsonElement element, ModelReaderWriterOptions options)
        {
            if (element.ValueKind == JsonValueKind.Null)
            {
                return null;
            }
            if (element.TryGetProperty("workloadType"u8, out JsonElement discriminator))
            {
                switch (discriminator.GetString())
                {
                    case "AzureFileShare":
                        return FileShareRecoveryConfig.DeserializeFileShareRecoveryConfig(element, options);
                    case "AzureVm":
                        return VmRecoveryConfig.DeserializeVmRecoveryConfig(element, options);
                    case "SqlDatabaseInAzureVm":
                        return SqlDatabaseInAzureVmRecoveryConfig.DeserializeSqlDatabaseInAzureVmRecoveryConfig(element, options);
                    case "SapHanaInAzureVm":
                        return SapHanaInAzureVmRecoveryConfig.DeserializeSapHanaInAzureVmRecoveryConfig(element, options);
                    case "SapAseInAzureVm":
                        return SapAseInAzureVmRecoveryConfig.DeserializeSapAseInAzureVmRecoveryConfig(element, options);
                    case "OracleInAzureVm":
                        return OracleInAzureVmRecoveryConfig.DeserializeOracleInAzureVmRecoveryConfig(element, options);
                }
            }
            return UnknownWorkloadConfig.DeserializeUnknownWorkloadConfig(element, options);
        }
    }
}
