// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Threading.Tasks;
using Azure.Provisioning.Tests;
using NUnit.Framework;

namespace Azure.Provisioning.CognitiveServices.Tests;

public class CognitiveServicesRequiredLiteralTests
{
    [Test]
    public async Task AcsInterventionPointsEmitFixedPolicyTargets()
    {
        await using Trycep test = new Trycep().Define(
            ctx =>
            {
                Infrastructure infra = new();

                CognitiveServicesAccount account = new(nameof(account));
                infra.Add(account);

                RaiPolicy policy =
                    new(nameof(policy))
                    {
                        Parent = account,
                        Name = "acs-policy",
                        Properties = new RaiPolicyProperties
                        {
                            Acs = new RaiAcsManifest
                            {
                                InterventionPoints = new RaiAcsInterventionPoints
                                {
                                    AgentStartup = new RaiAcsAgentStartupInterventionPoint { Policy = new RaiAcsPolicyBinding { Id = "startup" } },
                                    PreModelCall = new RaiAcsPreModelCallInterventionPoint { Policy = new RaiAcsPolicyBinding { Id = "pre-model" } },
                                    PostModelCall = new RaiAcsPostModelCallInterventionPoint { Policy = new RaiAcsPolicyBinding { Id = "post-model" } },
                                    AgentShutdown = new RaiAcsAgentShutdownInterventionPoint { Policy = new RaiAcsPolicyBinding { Id = "shutdown" } }
                                }
                            }
                        }
                    };
                infra.Add(policy);

                return infra;
            });
        test.Compare(
            """
            @description('The location for the resource(s) to be deployed.')
            param location string = resourceGroup().location

            resource account 'Microsoft.CognitiveServices/accounts@2026-11-15-preview' = {
              name: take('account-${uniqueString(resourceGroup().id)}', 64)
              location: location
            }

            resource policy 'Microsoft.CognitiveServices/accounts/raiPolicies@2026-11-15-preview' = {
              name: 'acs-policy'
              parent: account
              properties: {
                acs: {
                  intervention_points: {
                    agent_shutdown: {
                      policy: {
                        id: 'shutdown'
                      }
                      policy_target: '\$snap.summary'
                      policy_target_kind: 'agent_summary'
                    }
                    agent_startup: {
                      policy: {
                        id: 'startup'
                      }
                      policy_target: '\$snap.agent_init'
                      policy_target_kind: 'agent_init'
                    }
                    post_model_call: {
                      policy: {
                        id: 'post-model'
                      }
                      policy_target: '\$snap.response'
                      policy_target_kind: 'model_response'
                    }
                    pre_model_call: {
                      policy: {
                        id: 'pre-model'
                      }
                      policy_target: '\$snap.messages'
                      policy_target_kind: 'messages'
                    }
                  }
                }
              }
            }
            """);
    }

    [Test]
    public async Task UnsetOrReadOnlyLiteralModelsAreNotEmitted()
    {
        await using Trycep test = new Trycep().Define(
            ctx =>
            {
                Infrastructure infra = new();

                CognitiveServicesAccount account = new(nameof(account));
                infra.Add(account);

                RaiPolicy policy =
                    new(nameof(policy))
                    {
                        Parent = account,
                        Name = "acs-policy",
                        Properties = new RaiPolicyProperties
                        {
                            Acs = new RaiAcsManifest
                            {
                                InterventionPoints = new RaiAcsInterventionPoints
                                {
                                    Input = new RaiAcsInterventionPoint { Policy = new RaiAcsPolicyBinding { Id = "input" } }
                                }
                            }
                        }
                    };
                infra.Add(policy);

                CognitiveServicesAccountCostControl costControl =
                    new(nameof(costControl))
                    {
                        Parent = account,
                        Name = "budget",
                        Properties = new CostControlProperties { Amount = 100 }
                    };
                infra.Add(costControl);

                // Reading a property initializes these models, but they aren't part of the payload.
                _ = policy.Properties.Acs.InterventionPoints.AgentShutdown.Policy;
                _ = costControl.Properties.Filter.AdditionalInfo.Name;

                return infra;
            });
        test.Compare(
            """
            @description('The location for the resource(s) to be deployed.')
            param location string = resourceGroup().location

            resource account 'Microsoft.CognitiveServices/accounts@2026-11-15-preview' = {
              name: take('account-${uniqueString(resourceGroup().id)}', 64)
              location: location
            }

            resource policy 'Microsoft.CognitiveServices/accounts/raiPolicies@2026-11-15-preview' = {
              name: 'acs-policy'
              parent: account
              properties: {
                acs: {
                  intervention_points: {
                    input: {
                      policy: {
                        id: 'input'
                      }
                    }
                  }
                }
              }
            }

            resource costControl 'Microsoft.CognitiveServices/accounts/costControls@2026-11-15-preview' = {
              name: 'budget'
              parent: account
              properties: {
                amount: 100
              }
            }
            """);
    }

    [Test]
    public async Task ExistingResourceReadsDoNotEmitLiteralModels()
    {
        await using Trycep test = new Trycep().Define(
            ctx =>
            {
                Infrastructure infra = new();

                CognitiveServicesAccount account = CognitiveServicesAccount.FromExisting(nameof(account));
                account.Name = "account";
                infra.Add(account);

                RaiPolicy policy = RaiPolicy.FromExisting(nameof(policy));
                policy.Parent = account;
                policy.Name = "acs-policy";
                infra.Add(policy);

                CognitiveServicesAccountCostControl costControl = CognitiveServicesAccountCostControl.FromExisting(nameof(costControl));
                costControl.Parent = account;
                costControl.Name = "budget";
                infra.Add(costControl);

                infra.Add(new ProvisioningOutput("shutdownPolicyId", typeof(string)) { Value = policy.Properties.Acs.InterventionPoints.AgentShutdown.Policy.Id });
                infra.Add(new ProvisioningOutput("filterName", typeof(string)) { Value = costControl.Properties.Filter.AdditionalInfo.Name });
                infra.Add(new ProvisioningOutput("shutdownTargetKind", typeof(string)) { Value = policy.Properties.Acs.InterventionPoints.AgentShutdown.PolicyTargetKind });
                infra.Add(new ProvisioningOutput("filterOperator", typeof(string)) { Value = costControl.Properties.Filter.AdditionalInfo.Operator });

                return infra;
            });
        test.Compare(
            """
            resource account 'Microsoft.CognitiveServices/accounts@2026-11-15-preview' existing = {
              name: 'account'
            }

            resource policy 'Microsoft.CognitiveServices/accounts/raiPolicies@2026-11-15-preview' existing = {
              name: 'acs-policy'
              parent: account
            }

            resource costControl 'Microsoft.CognitiveServices/accounts/costControls@2026-11-15-preview' existing = {
              name: 'budget'
              parent: account
            }

            output shutdownPolicyId string = policy.properties.acs.intervention_points.agent_shutdown.policy.id

            output filterName string = costControl.properties.filter.additionalInfo.name

            output shutdownTargetKind string = policy.properties.acs.intervention_points.agent_shutdown.policy_target_kind

            output filterOperator string = costControl.properties.filter.additionalInfo.operator
            """);
    }

    [Test]
    public async Task CostControlModelsEmitFixedOperatorsAndTypes()
    {
        await using Trycep test = new Trycep().Define(
            ctx =>
            {
                Infrastructure infra = new();

                CognitiveServicesAccount account = new(nameof(account));
                infra.Add(account);

                CognitiveServicesAccountCostControl costControl =
                    new(nameof(costControl))
                    {
                        Parent = account,
                        Name = "budget",
                        Properties = new CostControlProperties
                        {
                            Amount = 100,
                            Grouping = { new CostControlGrouping { Name = CostControlGroupingName.Project } },
                            Filter = new CostControlFilter
                            {
                                AdditionalInfo = new CostControlAdditionalInfoFilter { Name = CostControlFilterName.Deployment, Values = { "chat" } }
                            },
                            Notifications = { ["alert"] = new CostControlNotification { Threshold = 80 } },
                            ProviderActions = { ["block"] = new CostControlAction { Threshold = 100 } }
                        }
                    };
                infra.Add(costControl);

                return infra;
            });
        test.Compare(
            """
            @description('The location for the resource(s) to be deployed.')
            param location string = resourceGroup().location

            resource account 'Microsoft.CognitiveServices/accounts@2026-11-15-preview' = {
              name: take('account-${uniqueString(resourceGroup().id)}', 64)
              location: location
            }

            resource costControl 'Microsoft.CognitiveServices/accounts/costControls@2026-11-15-preview' = {
              name: 'budget'
              parent: account
              properties: {
                amount: 100
                filter: {
                  additionalInfo: {
                    name: 'deployment'
                    operator: 'In'
                    values: [
                      'chat'
                    ]
                  }
                }
                grouping: [
                  {
                    name: 'project'
                    type: 'AdditionalInfoKey'
                  }
                ]
                notifications: {
                  alert: {
                    operator: 'GreaterThanOrEqualTo'
                    threshold: 80
                  }
                }
                providerProperties: {
                  actions: {
                    block: {
                      operator: 'GreaterThanOrEqualTo'
                      threshold: 100
                      type: 'Block'
                    }
                  }
                }
              }
            }
            """);
    }
}
