// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.ResilienceManagement.Models
{
    // Workaround for https://github.com/Azure/typespec-azure/issues/6491
    // and https://github.com/microsoft/typespec/issues/12905.
    // TCGC does not collect multi-level discriminated subtypes under DatabaseRecoveryConfiguration, so dispatch all four database discriminators here.
    // Remove after a generator upgrade includes the database subtypes in the generated root dispatcher.
    [CodeGenSuppress("DeserializeWorkloadConfiguration", typeof(JsonElement), typeof(ModelReaderWriterOptions))]
    public abstract partial class WorkloadConfiguration
    {
        internal static WorkloadConfiguration DeserializeWorkloadConfiguration(JsonElement element, ModelReaderWriterOptions options)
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
                        return FileShareRecoveryConfiguration.DeserializeFileShareRecoveryConfiguration(element, options);
                    case "AzureVm":
                        return VmRecoveryConfiguration.DeserializeVmRecoveryConfiguration(element, options);
                    case "SqlDatabaseInAzureVm":
                        return SqlDatabaseInAzureVmRecoveryConfiguration.DeserializeSqlDatabaseInAzureVmRecoveryConfiguration(element, options);
                    case "SapHanaInAzureVm":
                        return SapHanaInAzureVmRecoveryConfiguration.DeserializeSapHanaInAzureVmRecoveryConfiguration(element, options);
                    case "SapAseInAzureVm":
                        return SapAseInAzureVmRecoveryConfiguration.DeserializeSapAseInAzureVmRecoveryConfiguration(element, options);
                    case "OracleInAzureVm":
                        return OracleInAzureVmRecoveryConfiguration.DeserializeOracleInAzureVmRecoveryConfiguration(element, options);
                }
            }
            return UnknownWorkloadConfiguration.DeserializeUnknownWorkloadConfiguration(element, options);
        }
    }
}
