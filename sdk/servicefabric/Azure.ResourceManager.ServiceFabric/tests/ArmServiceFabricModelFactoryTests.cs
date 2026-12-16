// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Core;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.ServiceFabric.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.ServiceFabric.Tests
{
    public class ArmServiceFabricModelFactoryTests
    {
        [Test]
        public void ServiceFabricClusterData_BackCompatOverloadPreservesUpgradePauseTimestamps()
        {
            DateTimeOffset pauseStart = new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero);
            DateTimeOffset pauseEnd = new DateTimeOffset(2026, 6, 2, 10, 0, 0, TimeSpan.Zero);
            ETag etag = new ETag("\"cluster-etag\"");

            // Calls the 39-parameter GA 1.1.0 overload (all parameters supplied positionally).
            ServiceFabricClusterData cluster = ArmServiceFabricModelFactory.ServiceFabricClusterData(
                null,
                "cluster1",
                default,
                null,
                null,
                AzureLocation.EastUS,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                3L,
                null,
                null,
                null,
                null,
                null,
                pauseStart,
                pauseEnd,
                null,
                null,
                etag);

            Assert.AreEqual("cluster1", cluster.Name);
            Assert.AreEqual(AzureLocation.EastUS, cluster.Location);
            Assert.AreEqual(3L, cluster.MaxUnusedVersionsToKeep);
            Assert.AreEqual(pauseStart, cluster.UpgradePauseStartOn);
            Assert.AreEqual(pauseEnd, cluster.UpgradePauseEndOn);
            Assert.AreEqual(etag, cluster.ETag);
            Assert.IsNull(cluster.IsHttpGatewayExclusiveAuthModeEnabled);

            // Also verify Properties is initialized when only upgradePauseStartOn/upgradePauseEndOn are provided.
            ServiceFabricClusterData pauseOnlyCluster = ArmServiceFabricModelFactory.ServiceFabricClusterData(
                null,
                null,
                default,
                null,
                null,
                default,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                pauseStart,
                pauseEnd,
                null,
                null,
                null);

            Assert.AreEqual(pauseStart, pauseOnlyCluster.UpgradePauseStartOn);
            Assert.AreEqual(pauseEnd, pauseOnlyCluster.UpgradePauseEndOn);
        }

        [Test]
        public void ServiceFabricClusterData_SupportsGaOptionalDefaultsAndPreviewParameter()
        {
            ServiceFabricClusterData empty = ArmServiceFabricModelFactory.ServiceFabricClusterData();
            Assert.IsNotNull(empty);

            ETag etag = new ETag("\"1\"");
            ServiceFabricClusterData named = ArmServiceFabricModelFactory.ServiceFabricClusterData(
                name: "c",
                etag: etag,
                isHttpGatewayExclusiveAuthModeEnabled: true);

            Assert.AreEqual("c", named.Name);
            Assert.AreEqual(etag, named.ETag);
            Assert.AreEqual(true, named.IsHttpGatewayExclusiveAuthModeEnabled);

            // Positional call reaching maxUnusedVersionsToKeep at GA 1.1.0 index 28 with remaining args defaulted.
            ServiceFabricClusterData positional = ArmServiceFabricModelFactory.ServiceFabricClusterData(
                null,
                "c2",
                default,
                null,
                null,
                AzureLocation.WestUS,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                5L);

            Assert.AreEqual("c2", positional.Name);
            Assert.AreEqual(5L, positional.MaxUnusedVersionsToKeep);
        }

        [Test]
        public void ServiceFabricApplicationData_SupportsGaNamedAndPositionalCalls()
        {
            ETag etag = new ETag("\"app-etag\"");
            ServiceFabricApplicationData named = ArmServiceFabricModelFactory.ServiceFabricApplicationData(
                name: "app",
                etag: etag);

            Assert.AreEqual("app", named.Name);
            Assert.AreEqual(etag, named.ETag);

            ResourceIdentifier id = new ResourceIdentifier("/subscriptions/00000000-0000-0000-0000-000000000000/resourceGroups/rg/providers/Microsoft.ServiceFabric/clusters/c/applications/app");
            ResourceType resourceType = new ResourceType("Microsoft.ServiceFabric/clusters/applications");
            ManagedServiceIdentity identity = new ManagedServiceIdentity(ManagedServiceIdentityType.SystemAssigned);

            // Positional call reaching identity at GA 1.1.0 index 6 with trailing args defaulted.
            ServiceFabricApplicationData positional = ArmServiceFabricModelFactory.ServiceFabricApplicationData(
                id,
                "app",
                resourceType,
                null,
                null,
                AzureLocation.EastUS,
                identity);

            Assert.AreEqual(id, positional.Id);
            Assert.AreEqual("app", positional.Name);
            Assert.AreEqual(AzureLocation.EastUS, positional.Location);
            Assert.AreSame(identity, positional.Identity);
        }

        [Test]
        public void ServiceFabricApplicationPatch_SupportsGaNamedAndPositionalCalls()
        {
            ETag etag = new ETag("\"patch-etag\"");
            ServiceFabricApplicationPatch named = ArmServiceFabricModelFactory.ServiceFabricApplicationPatch(
                name: "app",
                etag: etag);

            Assert.AreEqual("app", named.Name);
            Assert.AreEqual(etag, named.ETag);

            // Full 15-parameter GA 1.1.0 positional call.
            ServiceFabricApplicationPatch positional = ArmServiceFabricModelFactory.ServiceFabricApplicationPatch(
                null,
                "app2",
                default,
                null,
                new Dictionary<string, string> { ["k"] = "v" },
                AzureLocation.EastUS,
                "1.0.0",
                null,
                null,
                1L,
                3L,
                false,
                null,
                null,
                etag);

            Assert.AreEqual("app2", positional.Name);
            Assert.AreEqual("1.0.0", positional.TypeVersion);
            Assert.AreEqual(1L, positional.MinimumNodes);
            Assert.AreEqual(3L, positional.MaximumNodes);
            Assert.AreEqual(etag, positional.ETag);
        }
    }
}
