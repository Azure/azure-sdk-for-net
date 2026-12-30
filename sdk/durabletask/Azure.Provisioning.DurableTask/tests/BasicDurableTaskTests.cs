// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading.Tasks;
using Azure.Provisioning.Expressions;
using Azure.Provisioning.Tests;
using NUnit.Framework;

namespace Azure.Provisioning.DurableTask.Tests;

public class BasicDurableTaskTests
{
    internal static Trycep CreateDurableTaskSchedulerTest()
    {
        return new Trycep().Define(
            ctx =>
            {
                #region Snippet:DurableTaskSchedulerBasic
                Infrastructure infra = new();

                DurableTaskScheduler scheduler =
                    new(nameof(scheduler), DurableTaskScheduler.ResourceVersions.V2026_02_01)
                    {
                        Tags = { ["environment"] = "test" },
                        Properties = new DurableTaskSchedulerProperties
                        {
                            IPAllowlist = { "0.0.0.0/0" },
                            Sku = new DurableTaskSchedulerSku
                            {
                                Name = DurableTaskSchedulerSkuName.Dedicated,
                                Capacity = 1,
                            },
                            PublicNetworkAccess = DurableTaskPublicNetworkAccess.Enabled,
                        },
                    };
                infra.Add(scheduler);
                #endregion

                return infra;
            });
    }

    [Test]
    public async Task CreateDurableTaskScheduler()
    {
        await using Trycep test = CreateDurableTaskSchedulerTest();
        test.Compare(
            """
            @description('The location for the resource(s) to be deployed.')
            param location string = resourceGroup().location

            resource scheduler 'Microsoft.DurableTask/schedulers@2026-02-01' = {
              name: take('scheduler-${uniqueString(resourceGroup().id)}', 24)
              location: location
              properties: {
                ipAllowlist: [
                  '0.0.0.0/0'
                ]
                publicNetworkAccess: 'Enabled'
                sku: {
                  capacity: 1
                  name: 'Dedicated'
                }
              }
              tags: {
                environment: 'test'
              }
            }
            """);
    }

    internal static Trycep CreateTaskQueueTest()
    {
        return new Trycep().Define(
            ctx =>
            {
                #region Snippet:DurableTaskTaskQueue
                Infrastructure infra = new();

                DurableTaskScheduler scheduler = DurableTaskScheduler.FromExisting(nameof(scheduler));
                scheduler.Name = "scheduler";
                infra.Add(scheduler);

                DurableTaskHub hub = DurableTaskHub.FromExisting(nameof(hub));
                hub.Name = "hub";
                hub.Parent = scheduler;
                infra.Add(hub);

                TaskQueue queue =
                    new(nameof(queue))
                    {
                        Name = "queue",
                        Parent = hub,
                        Properties = new TaskQueueProperties
                        {
                            ThroughputActionsPerSecond = 5,
                        },
                    };
                infra.Add(queue);
                #endregion

                return infra;
            });
    }

    [Test]
    public async Task CreateTaskQueue()
    {
        await using Trycep test = CreateTaskQueueTest();
        test.Compare(
            """
            resource scheduler 'Microsoft.DurableTask/schedulers@2026-07-01-preview' existing = {
              name: 'scheduler'
            }

            resource hub 'Microsoft.DurableTask/schedulers/taskHubs@2026-07-01-preview' existing = {
              name: 'hub'
              parent: scheduler
            }

            resource queue 'Microsoft.DurableTask/schedulers/taskHubs/taskQueues@2026-07-01-preview' = {
              name: 'queue'
              parent: hub
              properties: {
                throughput: {
                  actionsPerSecond: 5
                }
              }
            }
            """);
    }

    internal static Trycep CreateDetectorNumericOutputsTest()
    {
        return new Trycep().Define(
            ctx =>
            {
                Infrastructure infra = new();

                DurableTaskScheduler scheduler = DurableTaskScheduler.FromExisting(nameof(scheduler));
                scheduler.Name = "scheduler";
                infra.Add(scheduler);

                DurableTaskDetector detector = DurableTaskDetector.FromExisting(nameof(detector));
                detector.Name = "detector";
                detector.Parent = scheduler;
                infra.Add(detector);

                infra.Add(
                    new ProvisioningOutput("statusId", typeof(int))
                    {
                        Value = detector.Properties.Status.StatusId,
                    });
                infra.Add(
                    new ProvisioningOutput("renderingType", typeof(int))
                    {
                        Value = new MemberExpression(
                            new MemberExpression(
                                new IndexExpression(
                                    new MemberExpression(
                                        new MemberExpression(
                                            new IdentifierExpression(detector.BicepIdentifier),
                                            "properties"),
                                        "dataset"),
                                    new IntLiteralExpression(0)),
                                "renderingProperties"),
                            "type"),
                    });

                return infra;
            });
    }

    [Test]
    public async Task DetectorNumericOutputsUseIntegerBicepTypes()
    {
        await using Trycep test = CreateDetectorNumericOutputsTest();
        test.Compare(
            """
            resource scheduler 'Microsoft.DurableTask/schedulers@2026-07-01-preview' existing = {
              name: 'scheduler'
            }

            resource detector 'Microsoft.DurableTask/schedulers/detectors@2026-07-01-preview' existing = {
              name: 'detector'
              parent: scheduler
            }

            output statusId int = detector.properties.status.statusId

            output renderingType int = detector.properties.dataset[0].renderingProperties.type
            """);
    }
}
