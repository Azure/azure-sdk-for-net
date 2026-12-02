// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Linq;
using System.Net;
using System.Reflection;
using NUnit.Framework;

namespace Azure.Compute.Batch.Tests.UnitTests
{
    public class BatchModelFactoryOrderingTests
    {
        [Test]
        public void NodePreservesPartiallyPositionalArguments()
        {
            BatchNode node = ComputeBatchModelFactory.BatchNode(
                "node", null, BatchNodeState.Idle, null, default, default, default,
                null, null, "affinity", "Standard_D2");

            Assert.AreEqual("affinity", node.AffinityId);
            Assert.AreEqual("Standard_D2", node.VmSize);
            Assert.IsNull(node.PublicIPAddress);
            Assert.IsNull(node.PublicIPv6Address);
        }

        [Test]
        public void PoolsPreservePartiallyPositionalArguments()
        {
            TimeSpan timeout = TimeSpan.FromMinutes(10);
            BatchPoolCreateOptions create = ComputeBatchModelFactory.BatchPoolCreateOptions("pool", "display", "Standard_D2", null, timeout, 3);
            BatchPool pool = ComputeBatchModelFactory.BatchPool("pool", "display", null, default, default, default, default, default, null, null, "Standard_D2", null, timeout);
            BatchPoolUpdateOptions update = ComputeBatchModelFactory.BatchPoolUpdateOptions("display", "Standard_D2", true, null, null, null, null, 4);

            Assert.AreEqual(timeout, create.ResizeTimeout);
            Assert.AreEqual(3, create.TargetDedicatedNodes);
            Assert.AreEqual(timeout, pool.ResizeTimeout);
            Assert.AreEqual(4, update.TaskSlotsPerNode);
            Assert.IsNull(create.VmSkuProfile);
            Assert.IsNull(pool.VmSkuProfile);
            Assert.IsNull(update.VmSkuProfile);
        }

        [Test]
        public void NewArgumentsPopulateNewProperties()
        {
            var profile = new VirtualMachineSkuProfile();
            Assert.AreSame(profile, ComputeBatchModelFactory.BatchPoolCreateOptions(vmSkuProfile: profile).VmSkuProfile);
            Assert.AreSame(profile, ComputeBatchModelFactory.BatchPool(vmSkuProfile: profile).VmSkuProfile);
            Assert.AreSame(profile, ComputeBatchModelFactory.BatchPoolUpdateOptions(vmSkuProfile: profile).VmSkuProfile);
            BatchNode node = ComputeBatchModelFactory.BatchNode(publicIPAddress: IPAddress.Parse("192.0.2.1"), publicIPv6Address: IPAddress.Parse("2001:db8::1"));
            Assert.AreEqual(IPAddress.Parse("192.0.2.1"), node.PublicIPAddress);
            Assert.AreEqual(IPAddress.Parse("2001:db8::1"), node.PublicIPv6Address);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void NodePreservesAllArguments(bool useLegacyOverload)
        {
            var uri = new Uri("https://example.com/nodes/node");
            var transitionTime = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
            var bootTime = transitionTime.AddMinutes(1);
            var allocationTime = transitionTime.AddMinutes(-1);
            var ipAddress = IPAddress.Parse("192.0.2.1");
            var ipv6Address = IPAddress.Parse("2001:db8::1");
            var recentTasks = new[] { ComputeBatchModelFactory.BatchTaskInfo() };
            var startTask = new BatchStartTask("echo factory-test");
            var startTaskInfo = ComputeBatchModelFactory.BatchStartTaskInfo();
            var errors = new[] { ComputeBatchModelFactory.BatchNodeError() };
            var endpointConfiguration = ComputeBatchModelFactory.BatchNodeEndpointConfiguration();
            var nodeAgentInfo = ComputeBatchModelFactory.BatchNodeAgentInfo();
            var virtualMachineInfo = ComputeBatchModelFactory.VirtualMachineInfo();
            var publicIPAddress = IPAddress.Parse("198.51.100.1");
            var publicIPv6Address = IPAddress.Parse("2001:db8::2");

            BatchNode node = useLegacyOverload
                ? ComputeBatchModelFactory.BatchNode(
                    "node", uri, BatchNodeState.Idle, SchedulingState.Enabled, transitionTime,
                    bootTime, allocationTime, ipAddress, ipv6Address, "affinity", "Standard_D2",
                    7, 2, 3, 5, recentTasks, startTask, startTaskInfo, errors, true,
                    endpointConfiguration, nodeAgentInfo, virtualMachineInfo)
                : ComputeBatchModelFactory.BatchNode(
                    "node", uri, BatchNodeState.Idle, SchedulingState.Enabled, transitionTime,
                    bootTime, allocationTime, ipAddress, ipv6Address, "affinity", "Standard_D2",
                    7, 2, 3, 5, recentTasks, startTask, startTaskInfo, errors, true,
                    endpointConfiguration, nodeAgentInfo, virtualMachineInfo, publicIPAddress, publicIPv6Address);

            Assert.AreEqual("node", node.Id);
            Assert.AreEqual(uri, node.Uri);
            Assert.AreEqual(BatchNodeState.Idle, node.State);
            Assert.AreEqual(SchedulingState.Enabled, node.SchedulingState);
            Assert.AreEqual(transitionTime, node.StateTransitionTime);
            Assert.AreEqual(bootTime, node.LastBootTime);
            Assert.AreEqual(allocationTime, node.AllocationTime);
            Assert.AreEqual(ipAddress, node.IpAddress);
            Assert.AreEqual(ipv6Address, node.Ipv6Address);
            Assert.AreEqual("affinity", node.AffinityId);
            Assert.AreEqual("Standard_D2", node.VmSize);
            Assert.AreEqual(7, node.TotalTasksRun);
            Assert.AreEqual(2, node.RunningTasksCount);
            Assert.AreEqual(3, node.RunningTaskSlotsCount);
            Assert.AreEqual(5, node.TotalTasksSucceeded);
            CollectionAssert.AreEqual(recentTasks, node.RecentTasks);
            Assert.AreSame(startTask, node.StartTask);
            Assert.AreSame(startTaskInfo, node.StartTaskInfo);
            CollectionAssert.AreEqual(errors, node.Errors);
            Assert.IsTrue(node.IsDedicated);
            Assert.AreSame(endpointConfiguration, node.EndpointConfiguration);
            Assert.AreSame(nodeAgentInfo, node.NodeAgentInfo);
            Assert.AreSame(virtualMachineInfo, node.VirtualMachineInfo);
            Assert.AreEqual(useLegacyOverload ? null : publicIPAddress, node.PublicIPAddress);
            Assert.AreEqual(useLegacyOverload ? null : publicIPv6Address, node.PublicIPv6Address);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void NodeAcceptsNullArguments(bool useLegacyOverload)
        {
            BatchNode node = useLegacyOverload
                ? ComputeBatchModelFactory.BatchNode(
                    null, null, default, null, default, default, default, null, null, null, null,
                    0, null, null, null, null, null, null, null, null, null, null, null)
                : ComputeBatchModelFactory.BatchNode(
                    null, null, default, null, default, default, default, null, null, null, null,
                    0, null, null, null, null, null, null, null, null, null, null, null, null, null);

            Assert.IsEmpty(node.RecentTasks);
            Assert.IsEmpty(node.Errors);
            Assert.IsNull(node.StartTask);
            Assert.IsNull(node.StartTaskInfo);
            Assert.IsNull(node.EndpointConfiguration);
            Assert.IsNull(node.NodeAgentInfo);
            Assert.IsNull(node.VirtualMachineInfo);
            Assert.IsNull(node.PublicIPAddress);
            Assert.IsNull(node.PublicIPv6Address);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PoolUpdatePreservesAllArguments(bool useLegacyOverload)
        {
            var startTask = new BatchStartTask("echo factory-test");
            var applications = new[] { new BatchApplicationPackageReference("application") };
            var metadata = new[] { new BatchMetadataItem("key", "value") };
            var virtualMachineConfiguration = new VirtualMachineConfiguration(new BatchVmImageReference(), "batch.node.windows amd64");
            var taskSchedulingPolicy = new BatchTaskSchedulingPolicy();
            var networkConfiguration = new NetworkConfiguration();
            var userAccounts = new[] { new UserAccount("factory-user", "sample-password") };
            var mounts = new[] { new MountConfiguration() };
            var upgradePolicy = new UpgradePolicy();
            var profile = new VirtualMachineSkuProfile();

            BatchPoolUpdateOptions update = useLegacyOverload
                ? ComputeBatchModelFactory.BatchPoolUpdateOptions(
                    "display", "Standard_D2", true, startTask, applications, metadata,
                    virtualMachineConfiguration, 4, taskSchedulingPolicy, networkConfiguration,
                    userAccounts, mounts, upgradePolicy)
                : ComputeBatchModelFactory.BatchPoolUpdateOptions(
                    "display", "Standard_D2", true, startTask, applications, metadata,
                    virtualMachineConfiguration, 4, taskSchedulingPolicy, networkConfiguration,
                    userAccounts, mounts, upgradePolicy, profile);

            Assert.AreEqual("display", update.DisplayName);
            Assert.AreEqual("Standard_D2", update.VmSize);
            Assert.IsTrue(update.EnableInterNodeCommunication);
            Assert.AreSame(startTask, update.StartTask);
            CollectionAssert.AreEqual(applications, update.ApplicationPackageReferences);
            CollectionAssert.AreEqual(metadata, update.Metadata);
            Assert.AreSame(virtualMachineConfiguration, update.VirtualMachineConfiguration);
            Assert.AreEqual(4, update.TaskSlotsPerNode);
            Assert.AreSame(taskSchedulingPolicy, update.TaskSchedulingPolicy);
            Assert.AreSame(networkConfiguration, update.NetworkConfiguration);
            CollectionAssert.AreEqual(userAccounts, update.UserAccounts);
            CollectionAssert.AreEqual(mounts, update.MountConfiguration);
            Assert.AreSame(upgradePolicy, update.UpgradePolicy);
            Assert.AreSame(useLegacyOverload ? null : profile, update.VmSkuProfile);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void PoolUpdateAcceptsNullArguments(bool useLegacyOverload)
        {
            BatchPoolUpdateOptions update = useLegacyOverload
                ? ComputeBatchModelFactory.BatchPoolUpdateOptions(null, null, null, null, null, null, null, null, null, null, null, null, null)
                : ComputeBatchModelFactory.BatchPoolUpdateOptions(null, null, null, null, null, null, null, null, null, null, null, null, null, null);

            Assert.IsNull(update.DisplayName);
            Assert.IsNull(update.VmSize);
            Assert.IsNull(update.EnableInterNodeCommunication);
            Assert.IsNull(update.StartTask);
            Assert.IsEmpty(update.ApplicationPackageReferences);
            Assert.IsEmpty(update.Metadata);
            Assert.IsNull(update.VirtualMachineConfiguration);
            Assert.IsNull(update.TaskSlotsPerNode);
            Assert.IsNull(update.TaskSchedulingPolicy);
            Assert.IsNull(update.NetworkConfiguration);
            Assert.IsEmpty(update.UserAccounts);
            Assert.IsEmpty(update.MountConfiguration);
            Assert.IsNull(update.UpgradePolicy);
            Assert.IsNull(update.VmSkuProfile);
        }

        [TestCase("BatchNode", 23, "publicIPAddress", "publicIPv6Address")]
        [TestCase("BatchPoolCreateOptions", 20, "vmSkuProfile", null)]
        [TestCase("BatchPool", 34, "vmSkuProfile", null)]
        [TestCase("BatchPoolUpdateOptions", 13, "vmSkuProfile", null)]
        public void AppendsNewArgumentsAndRetainsLegacySignature(string name, int oldCount, string firstNew, string secondNew)
        {
            MethodInfo[] methods = typeof(ComputeBatchModelFactory).GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(method => method.Name == name).ToArray();
            MethodInfo current = methods.Single(method => method.GetParameters().Length > oldCount);
            MethodInfo legacy = methods.Single(method => method.GetParameters().Length == oldCount);
            ParameterInfo[] currentParameters = current.GetParameters();
            ParameterInfo[] legacyParameters = legacy.GetParameters();
            Assert.AreEqual(firstNew, currentParameters[oldCount].Name);
            if (secondNew != null)
            {
                Assert.AreEqual(secondNew, currentParameters[oldCount + 1].Name);
            }
            for (int i = 0; i < oldCount; i++)
            {
                Assert.AreEqual(legacyParameters[i].Name, currentParameters[i].Name);
                Assert.AreEqual(legacyParameters[i].ParameterType, currentParameters[i].ParameterType);
                Assert.IsTrue(currentParameters[i].IsOptional);
                Assert.IsFalse(legacyParameters[i].IsOptional);
            }

            object[] arguments = legacyParameters.Select(parameter =>
                parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null).ToArray();
            Assert.IsNotNull(legacy.Invoke(null, arguments));
        }
    }
}
