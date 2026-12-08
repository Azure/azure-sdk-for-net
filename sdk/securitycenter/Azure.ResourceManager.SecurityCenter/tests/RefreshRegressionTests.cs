// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Azure.Core;
using Azure.ResourceManager.SecurityCenter.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.SecurityCenter.Tests
{
    public class RefreshRegressionTests
    {
        [TestCase(false, true)]
        [TestCase(true, false)]
        public void ExistingAwsFactoryPreservesArgumentDestinations(bool auditLogsEnabled, bool defenderAgentEnabled)
        {
            var offering = ArmSecurityCenterModelFactory.DefenderForContainersAwsOffering(
                description: "original",
                kubernetesServiceCloudRoleArn: "service-role",
                kubernetesDataCollectionCloudRoleArn: "collection-role",
                cloudRoleArn: "cloudwatch-role",
                kinesisToS3CloudRoleArn: "kinesis-role",
                containerVulnerabilityAssessmentCloudRoleArn: null,
                enableAuditLogsAutoProvisioning: auditLogsEnabled,
                enableDefenderAgentAutoProvisioning: defenderAgentEnabled,
                kubeAuditRetentionTime: 12,
                dataCollectionExternalId: "external-id");

            Assert.That(offering.Description, Is.EqualTo("original"));
            Assert.That(offering.KubernetesServiceCloudRoleArn, Is.EqualTo("service-role"));
            Assert.That(offering.KubernetesDataCollectionCloudRoleArn, Is.EqualTo("collection-role"));
            Assert.That(offering.CloudRoleArn, Is.EqualTo("cloudwatch-role"));
            Assert.That(offering.KinesisToS3CloudRoleArn, Is.EqualTo("kinesis-role"));
            Assert.That(offering.EnableAuditLogsAutoProvisioning, Is.EqualTo(auditLogsEnabled));
            Assert.That(offering.EnableDefenderAgentAutoProvisioning, Is.EqualTo(defenderAgentEnabled));
            Assert.That(offering.KubeAuditRetentionTime, Is.EqualTo(12));
            Assert.That(offering.DataCollectionExternalId, Is.EqualTo("external-id"));
            Assert.That(offering.InstallationMethod, Is.Null);
            Assert.That(offering.IsSecurityGatingEnabled, Is.Null);
            Assert.That(offering.IsContainerAntiMalwareEnabled, Is.Null);
        }

        [Test]
        public void ExistingGcpFactoryLeavesNewConfigurationUnset()
        {
            Func<string, DefenderCspmGcpOffering> factory = ArmSecurityCenterModelFactory.DefenderCspmGcpOffering;
            var offering = factory("original");

            Assert.That(offering.Description, Is.EqualTo("original"));
            Assert.That(offering.CiemDiscovery, Is.Null);
            Assert.That(offering.Ciem, Is.Null);
            Assert.That(offering.VmScanners, Is.Null);
            Assert.That(offering.DataSensitivityDiscovery, Is.Null);
            Assert.That(offering.MdcContainersImageAssessment, Is.Null);
            Assert.That(offering.MdcContainersAgentlessDiscoveryK8S, Is.Null);
        }

        [Test]
        public void BatchPricingWritesAndReadsNonEmptyConfiguration()
        {
            ResourceIdentifier operatorId = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000001/providers/Microsoft.Security/securityOperators/operator");
            var configuration = new SecurityCenterPricingConfiguration(SecurityCenterPricingTier.Standard)
            {
                SubPlan = "DefenderForStorageV2",
                SecurityOperatorResourceId = operatorId,
                Extensions =
                {
                    new SecurityConnectorExtension("OnUploadMalwareScanning", new SecurityCenterExtensionIsEnabled("True"))
                    {
                        SecurityOperatorResourceId = operatorId
                    }
                }
            };
            var batch = new PricingBatchData();
            batch.PlanConfigurations.Add(new PricingBatchPlanItem("StorageAccounts", configuration));

            BinaryData payload = ModelReaderWriter.Write(batch, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(payload);
            JsonElement properties = document.RootElement.GetProperty("properties").GetProperty("plansConfigurations")[0].GetProperty("properties");
            Assert.That(properties.GetProperty("pricingTier").GetString(), Is.EqualTo("Standard"));
            Assert.That(properties.GetProperty("subPlan").GetString(), Is.EqualTo("DefenderForStorageV2"));
            Assert.That(properties.GetProperty("securityOperatorResourceId").GetString(), Is.EqualTo(operatorId.ToString()));
            Assert.That(properties.GetProperty("extensions")[0].GetProperty("name").GetString(), Is.EqualTo("OnUploadMalwareScanning"));

            var result = ModelReaderWriter.Read<PricingBatchData>(payload, new ModelReaderWriterOptions("W"));
            Assert.That(result.PlanConfigurations.Count, Is.EqualTo(1));
            Assert.That(result.PlanConfigurations[0].PlanName, Is.EqualTo("StorageAccounts"));
            Assert.That(result.PlanConfigurations[0].Properties.PricingTier, Is.EqualTo(SecurityCenterPricingTier.Standard));
            Assert.That(result.PlanConfigurations[0].Properties.SubPlan, Is.EqualTo("DefenderForStorageV2"));
            Assert.That(result.PlanConfigurations[0].Properties.SecurityOperatorResourceId, Is.EqualTo(operatorId));
            Assert.That(result.PlanConfigurations[0].Properties.Extensions[0].SecurityOperatorResourceId, Is.EqualTo(operatorId));
        }

        [Test]
        public void FilteredMalwareScanPreservesWireNames()
        {
            var content = new StartMalwareScanContent
            {
                Filters = new MalwareScanFilters
                {
                    Blobs = new BlobScanFilter
                    {
                        Container = new MalwareScanMatchFilter("images/", MalwareScanMatchType.Prefix)
                    },
                    Files = new FileScanFilter
                    {
                        Share = new MalwareScanMatchFilter("share", MalwareScanMatchType.Exact)
                    }
                }
            };

            BinaryData payload = ModelReaderWriter.Write(content, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(payload);
            JsonElement filters = document.RootElement.GetProperty("properties").GetProperty("filters");
            Assert.That(filters.GetProperty("blobs").GetProperty("container").GetProperty("value").GetString(), Is.EqualTo("images/"));
            Assert.That(filters.GetProperty("blobs").GetProperty("container").GetProperty("match").GetString(), Is.EqualTo("Prefix"));
            Assert.That(filters.GetProperty("files").GetProperty("share").GetProperty("value").GetString(), Is.EqualTo("share"));
            Assert.That(filters.GetProperty("files").GetProperty("share").GetProperty("match").GetString(), Is.EqualTo("Exact"));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void AuditLogIngestionFlagPreservesWireName(bool enabled)
        {
            var configuration = ArmSecurityCenterModelFactory.DefenderCspmGcpOfferingCiemDiscovery(
                isAuditLogIngestionEnabled: enabled);

            BinaryData payload = ModelReaderWriter.Write(configuration, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(payload);
            Assert.That(document.RootElement.GetProperty("enableAuditLogIngestion").GetBoolean(), Is.EqualTo(enabled));
            Assert.That(document.RootElement.TryGetProperty("isAuditLogIngestionEnabled", out _), Is.False);

            var result = ModelReaderWriter.Read<DefenderCspmGcpOfferingCiemDiscovery>(payload, new ModelReaderWriterOptions("W"));
            Assert.That(result.IsAuditLogIngestionEnabled, Is.EqualTo(enabled));
        }

        [Test]
        public void CloudTrailResourceSetsPreserveWireName()
        {
            var configuration = new AwsCloudTrailConfiguration
            {
                ResourceSets = { new AwsCloudTrailResourceSet { S3BucketArn = "arn:aws:s3:::audit-logs" } }
            };

            BinaryData payload = ModelReaderWriter.Write(configuration, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(payload);
            Assert.That(document.RootElement.GetProperty("cloudTrailResourceSets")[0].GetProperty("s3BucketArn").GetString(), Is.EqualTo("arn:aws:s3:::audit-logs"));
            Assert.That(document.RootElement.TryGetProperty("resourceSets", out _), Is.False);

            var result = ModelReaderWriter.Read<AwsCloudTrailConfiguration>(payload, new ModelReaderWriterOptions("W"));
            Assert.That(result.ResourceSets.Count, Is.EqualTo(1));
            Assert.That(result.ResourceSets[0].S3BucketArn, Is.EqualTo("arn:aws:s3:::audit-logs"));
        }

        [Test]
        public void CiemAuditLogIngestionPreservesWireName()
        {
            var configuration = new DefenderCspmGcpOfferingCiem
            {
                AuditLogIngestion = new GcpAuditLogConfiguration { ResourceNamePrefix = "audit" }
            };

            BinaryData payload = ModelReaderWriter.Write(configuration, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(payload);
            Assert.That(document.RootElement.GetProperty("gcpAuditLogIngestion").GetProperty("resourceNamePrefix").GetString(), Is.EqualTo("audit"));
            Assert.That(document.RootElement.TryGetProperty("auditLogIngestion", out _), Is.False);

            var result = ModelReaderWriter.Read<DefenderCspmGcpOfferingCiem>(payload, new ModelReaderWriterOptions("W"));
            Assert.That(result.AuditLogIngestion.ResourceNamePrefix, Is.EqualTo("audit"));
        }

        [Test]
        public void MalwareScanTimestampsPreserveWireNames()
        {
            BinaryData payload = BinaryData.FromString("{\"scanStartTime\":\"2026-12-08T01:02:03Z\",\"scanEndTime\":\"2026-12-08T01:03:04Z\"}");
            var result = ModelReaderWriter.Read<MalwareScanProperties>(payload, new ModelReaderWriterOptions("W"));

            Assert.That(result.ScanStartedOn, Is.EqualTo(new DateTimeOffset(2026, 12, 8, 1, 2, 3, TimeSpan.Zero)));
            Assert.That(result.ScanEndedOn, Is.EqualTo(new DateTimeOffset(2026, 12, 8, 1, 3, 4, TimeSpan.Zero)));

            BinaryData roundTrip = ModelReaderWriter.Write(result, new ModelReaderWriterOptions("W"));
            using var document = JsonDocument.Parse(roundTrip);
            Assert.That(document.RootElement.GetProperty("scanStartTime").GetDateTimeOffset(), Is.EqualTo(result.ScanStartedOn));
            Assert.That(document.RootElement.GetProperty("scanEndTime").GetDateTimeOffset(), Is.EqualTo(result.ScanEndedOn));
            Assert.That(document.RootElement.TryGetProperty("scanStartedOn", out _), Is.False);
            Assert.That(document.RootElement.TryGetProperty("scanEndedOn", out _), Is.False);
        }
    }
}
