// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace System.ClientModel.Primitives.Tests;

public class ConfigurationApiExperimentalTests
{
    private const string ExperimentalAttributeName = "System.Diagnostics.CodeAnalysis.ExperimentalAttribute";
    private const string ConfigurationDiagnosticId = "SCME0002";

    [TestCase(typeof(ClientSettings))]
    [TestCase(typeof(CredentialSettings))]
    [TestCase(typeof(IClientBuilder))]
    [TestCase(typeof(ConfigurationExtensions))]
    public void ConfigurationTypesAreNotExperimental(Type type)
    {
        Assert.IsTrue(type.IsPublic);
        Assert.IsNull(GetExperimentalDiagnosticId(type), $"{type.FullName} must not be experimental.");
    }

    [Test]
    public void CredentialResolverRemainsExperimental()
    {
        Assert.AreEqual(ConfigurationDiagnosticId, GetExperimentalDiagnosticId(typeof(CredentialResolver)));
    }

    [TestCase(typeof(ClientSettings), new[] { nameof(ClientSettings.CredentialProvider), nameof(ClientSettings.PostConfigure) })]
    [TestCase(typeof(CredentialSettings), new[] { nameof(CredentialSettings.AdditionalProperties), nameof(CredentialSettings.TokenProvider) })]
    [TestCase(typeof(IClientBuilder), new[] { nameof(IClientBuilder.ConfigureCredential) })]
    public void OnlyExpectedMembersAreExperimental(Type type, string[] experimentalMemberNames)
    {
        foreach (MemberInfo member in GetVisibleMembers(type))
        {
            string? expected = experimentalMemberNames.Contains(member.Name) ? ConfigurationDiagnosticId : null;
            Assert.AreEqual(expected, GetExperimentalDiagnosticId(member), Describe(member));
        }
    }

    [Test]
    public void OnlyCredentialResolutionConfigurationExtensionsAreExperimental()
    {
        MethodInfo[] methods = typeof(ConfigurationExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        int stableCount = 0;
        int experimentalCount = 0;

        foreach (MethodInfo method in methods)
        {
            bool isResolverSpecific = method.Name == nameof(ConfigurationExtensions.AddCredentialResolver)
                || method.Name == nameof(ConfigurationExtensions.GetCredentialSettings)
                || method.GetParameters().Any(p => IsCredentialResolverChain(p.ParameterType));

            if (isResolverSpecific)
            {
                experimentalCount++;
                Assert.AreEqual(ConfigurationDiagnosticId, GetExperimentalDiagnosticId(method), Describe(method));
            }
            else
            {
                stableCount++;
                Assert.IsNull(GetExperimentalDiagnosticId(method), Describe(method));
            }
        }

        // GetClientSettings, AddClient x2, and AddKeyedClient x2.
        Assert.AreEqual(5, stableCount);
        // GetClientSettings x2, GetCredentialSettings x3, and AddCredentialResolver x2.
        Assert.AreEqual(7, experimentalCount);
    }

    [Test]
    public void AuthenticationPolicyCreateIsNotExperimental()
    {
        MethodInfo? create = typeof(AuthenticationPolicy).GetMethod(
            nameof(AuthenticationPolicy.Create),
            BindingFlags.Public | BindingFlags.Static,
            binder: null,
            types: new[] { typeof(ClientSettings) },
            modifiers: null);

        Assert.IsNotNull(create);
        Assert.IsNull(GetExperimentalDiagnosticId(create!));
    }

    [Test]
    public void ClientPipelineOptionsConfigurationConstructorIsNotExperimental()
    {
        ConstructorInfo? constructor = typeof(ClientPipelineOptions).GetConstructor(
            BindingFlags.NonPublic | BindingFlags.Instance,
            binder: null,
            types: new[] { typeof(IConfigurationSection) },
            modifiers: null);

        Assert.IsNotNull(constructor);
        Assert.IsTrue(constructor!.IsFamily);
        Assert.IsNull(GetExperimentalDiagnosticId(constructor));
    }

    private static IEnumerable<MemberInfo> GetVisibleMembers(Type type)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        foreach (ConstructorInfo constructor in type.GetConstructors(flags))
        {
            if (IsVisible(constructor))
            {
                yield return constructor;
            }
        }

        foreach (MethodInfo method in type.GetMethods(flags))
        {
            if (IsVisible(method) && !method.IsSpecialName)
            {
                yield return method;
            }
        }

        foreach (PropertyInfo property in type.GetProperties(flags))
        {
            if (property.GetAccessors(nonPublic: true).Any(IsVisible))
            {
                yield return property;
            }
        }
    }

    private static bool IsVisible(MethodBase method)
        => method.IsPublic || method.IsFamily || method.IsFamilyOrAssembly;

    private static bool IsCredentialResolverChain(Type type)
        => type == typeof(CredentialResolver[]) || type == typeof(IEnumerable<CredentialResolver>);

    private static string? GetExperimentalDiagnosticId(MemberInfo member)
    {
        foreach (CustomAttributeData attribute in member.GetCustomAttributesData())
        {
            if (attribute.AttributeType.FullName == ExperimentalAttributeName)
            {
                return (string?)attribute.ConstructorArguments[0].Value;
            }
        }

        return null;
    }

    private static string Describe(MemberInfo member) => $"{member.DeclaringType?.FullName}.{member}";
}
