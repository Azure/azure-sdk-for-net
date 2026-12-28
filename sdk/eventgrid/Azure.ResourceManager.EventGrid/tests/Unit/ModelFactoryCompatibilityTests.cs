// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Azure.Core;
using Azure.ResourceManager.EventGrid.Models;
using Azure.ResourceManager.Models;
using NUnit.Framework;

namespace Azure.ResourceManager.EventGrid.Tests.Unit
{
    public class ModelFactoryCompatibilityTests
    {
        [Test]
        public void EventGridNamespaceDataPreservesGaOptionalParameters()
        {
            Type[] parameterTypes =
            {
                typeof(ResourceIdentifier),
                typeof(string),
                typeof(ResourceType),
                typeof(SystemData),
                typeof(IDictionary<string, string>),
                typeof(AzureLocation),
                typeof(NamespaceSku),
                typeof(ManagedServiceIdentity),
                typeof(IEnumerable<EventGridPrivateEndpointConnectionData>),
                typeof(NamespaceProvisioningState?),
                typeof(TopicsConfiguration),
                typeof(TopicSpacesConfiguration),
                typeof(bool?),
                typeof(EventGridPublicNetworkAccess?),
                typeof(IEnumerable<EventGridInboundIPRule>),
                typeof(TlsVersion?),
            };

            MethodInfo method = typeof(ArmEventGridModelFactory).GetMethod(
                nameof(ArmEventGridModelFactory.EventGridNamespaceData),
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: parameterTypes,
                modifiers: null);

            Assert.That(method, Is.Not.Null);
            Assert.That(method.GetParameters().All(parameter => parameter.IsOptional), Is.True);
            Assert.That(method.GetCustomAttribute<EditorBrowsableAttribute>(), Is.Null);
        }
    }
}
