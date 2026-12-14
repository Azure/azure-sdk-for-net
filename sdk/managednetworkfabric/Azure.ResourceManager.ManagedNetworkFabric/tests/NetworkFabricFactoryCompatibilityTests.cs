// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.ManagedNetworkFabric.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ManagedNetworkFabric.Tests
{
    public class NetworkFabricFactoryCompatibilityTests
    {
        [Test]
        public void HistoricalAccessControlListFactoriesPreserveFlattenedValues()
        {
            var uri = new Uri("https://example.com/acls");
            var withAction = ArmManagedNetworkFabricModelFactory.NetworkFabricAccessControlListData(
                default, default, default, default, default, AzureLocation.EastUS,
                "annotation", NetworkFabricConfigurationType.File, uri, CommunityActionType.Permit,
                default, default, default, default, default, default);
            Assert.That(withAction.Annotation, Is.EqualTo("annotation"));
            Assert.That(withAction.ConfigurationType, Is.EqualTo(NetworkFabricConfigurationType.File));
            Assert.That(withAction.AclsUri, Is.EqualTo(uri));
            Assert.That(withAction.DefaultAction, Is.EqualTo(CommunityActionType.Permit));

            var withoutAction = ArmManagedNetworkFabricModelFactory.NetworkFabricAccessControlListData(
                default, default, default, default, default, AzureLocation.EastUS,
                "annotation", NetworkFabricConfigurationType.File, uri,
                default, default, default, default, default, default);
            Assert.That(withoutAction.ConfigurationType, Is.EqualTo(NetworkFabricConfigurationType.File));
            Assert.That(withoutAction.AclsUri, Is.EqualTo(uri));
        }

        [Test]
        public void ValidateConfigurationResultDeserializesV1AndV2Payloads()
        {
            var v2Json = BinaryData.FromString(
                "{\"status\":\"Succeeded\",\"properties\":{\"configurationState\":\"Succeeded\",\"url\":\"https://example.com/v2\"}}");
            ValidateConfigurationResult v2Result = ModelReaderWriter.Read<ValidateConfigurationResult>(
                v2Json,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerManagedNetworkFabricContext.Default);
            Assert.That(v2Result.ConfigurationState, Is.EqualTo(NetworkFabricConfigurationState.Succeeded));
            Assert.That(v2Result.Uri, Is.EqualTo(new Uri("https://example.com/v2")));

            var v1Json = BinaryData.FromString(
                "{\"configurationState\":\"Failed\",\"url\":\"https://example.com/v1\"}");
            ValidateConfigurationResult v1Result = ModelReaderWriter.Read<ValidateConfigurationResult>(
                v1Json,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerManagedNetworkFabricContext.Default);
            Assert.That(v1Result.ConfigurationState, Is.EqualTo(NetworkFabricConfigurationState.Failed));
            Assert.That(v1Result.Uri, Is.EqualTo(new Uri("https://example.com/v1")));

            ValidateConfigurationResult mocked = ArmManagedNetworkFabricModelFactory.ValidateConfigurationResult(
                configurationState: NetworkFabricConfigurationState.Succeeded,
                uri: new Uri("https://example.com/mock"));
            Assert.That(mocked.ConfigurationState, Is.EqualTo(NetworkFabricConfigurationState.Succeeded));
            Assert.That(mocked.Uri, Is.EqualTo(new Uri("https://example.com/mock")));
        }

        [Test]
        public void UpgradeProfileTimeoutRoundTripsAsIntegerSeconds()
        {
            var profile = new NetworkFabricDeviceUpgradeProfile
            {
                PreUpgradeMaxEnteringMaintenanceTimeout = TimeSpan.FromSeconds(180)
            };

            BinaryData serialized = ModelReaderWriter.Write(
                profile,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerManagedNetworkFabricContext.Default);
            Assert.That(serialized.ToString(), Does.Contain("\"maxEnteringMaintenanceTimeoutInSeconds\":180"));

            NetworkFabricDeviceUpgradeProfile roundTripped = ModelReaderWriter.Read<NetworkFabricDeviceUpgradeProfile>(
                serialized,
                ModelReaderWriterOptions.Json,
                AzureResourceManagerManagedNetworkFabricContext.Default);
            Assert.That(roundTripped.PreUpgradeMaxEnteringMaintenanceTimeout, Is.EqualTo(TimeSpan.FromSeconds(180)));
        }

        [Test]
        public void ReloadConfigurationOverloadsAreUnambiguous()
        {
            // Compile-time guard: the single-argument GA call shapes fail with CS0121 if an optional-body overload is regenerated.
            Func<NetworkFabricResource, WaitUntil, Task<ArmOperation<NetworkFabricOperationStatusResult>>> asyncGa =
                (resource, waitUntil) => resource.ReloadConfigurationAsync(waitUntil);
            Func<NetworkFabricResource, WaitUntil, CancellationToken, Task<ArmOperation<NetworkFabricOperationStatusResult>>> asyncNoBody =
                (resource, waitUntil, ct) => resource.ReloadConfigurationAsync(waitUntil, ct);
            Func<NetworkFabricResource, WaitUntil, NetworkFabricRefreshConfigurationContent, Task<ArmOperation<NetworkFabricOperationStatusResult>>> asyncWithBody =
                (resource, waitUntil, content) => resource.ReloadConfigurationAsync(waitUntil, content);
            Func<NetworkFabricResource, WaitUntil, NetworkFabricRefreshConfigurationContent, CancellationToken, Task<ArmOperation<NetworkFabricOperationStatusResult>>> asyncWithBodyAndToken =
                (resource, waitUntil, content, ct) => resource.ReloadConfigurationAsync(waitUntil, content, ct);

            Func<NetworkFabricResource, WaitUntil, ArmOperation<NetworkFabricOperationStatusResult>> syncGa =
                (resource, waitUntil) => resource.ReloadConfiguration(waitUntil);
            Func<NetworkFabricResource, WaitUntil, CancellationToken, ArmOperation<NetworkFabricOperationStatusResult>> syncNoBody =
                (resource, waitUntil, ct) => resource.ReloadConfiguration(waitUntil, ct);
            Func<NetworkFabricResource, WaitUntil, NetworkFabricRefreshConfigurationContent, ArmOperation<NetworkFabricOperationStatusResult>> syncWithBody =
                (resource, waitUntil, content) => resource.ReloadConfiguration(waitUntil, content);
            Func<NetworkFabricResource, WaitUntil, NetworkFabricRefreshConfigurationContent, CancellationToken, ArmOperation<NetworkFabricOperationStatusResult>> syncWithBodyAndToken =
                (resource, waitUntil, content, ct) => resource.ReloadConfiguration(waitUntil, content, ct);

            _ = (asyncGa, asyncNoBody, asyncWithBody, asyncWithBodyAndToken, syncGa, syncNoBody, syncWithBody, syncWithBodyAndToken);
        }
    }
}
