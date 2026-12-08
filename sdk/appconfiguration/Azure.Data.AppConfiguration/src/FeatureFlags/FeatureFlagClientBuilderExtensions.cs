// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Diagnostics.CodeAnalysis;
using Azure.Core.Extensions;
using Azure.Data.AppConfiguration;

namespace Microsoft.Extensions.Azure
{
    // FeatureFlagClient has hand-authored public constructors, so its registrations are not generated.
    /// <summary>
    /// Extension methods to add <see cref="FeatureFlagClient"/> clients to the clients builder.
    /// </summary>
    public static class FeatureFlagClientBuilderExtensions
    {
        /// <summary>
        /// Registers a <see cref="FeatureFlagClient"/> instance with the provided <paramref name="connectionString"/>.
        /// </summary>
        public static IAzureClientBuilder<FeatureFlagClient, FeatureFlagClientOptions> AddFeatureFlagClient<TBuilder>(this TBuilder builder, string connectionString)
            where TBuilder : IAzureClientFactoryBuilder
        {
            return builder.RegisterClientFactory<FeatureFlagClient, FeatureFlagClientOptions>(options => new FeatureFlagClient(connectionString, options));
        }

        /// <summary>
        /// Registers a <see cref="FeatureFlagClient"/> instance with the provided <paramref name="endpoint"/>.
        /// </summary>
        public static IAzureClientBuilder<FeatureFlagClient, FeatureFlagClientOptions> AddFeatureFlagClient<TBuilder>(this TBuilder builder, Uri endpoint)
            where TBuilder : IAzureClientFactoryBuilderWithCredential
        {
            return builder.RegisterClientFactory<FeatureFlagClient, FeatureFlagClientOptions>((options, credential) => new FeatureFlagClient(endpoint, credential, options));
        }

        /// <summary>
        /// Registers a <see cref="FeatureFlagClient"/> instance with connection options loaded from the provided <paramref name="configuration"/> instance.
        /// </summary>
        [RequiresUnreferencedCode("Binding strongly typed objects to configuration values is not supported with trimming. Use the Configuration Binder Source Generator (EnableConfigurationBindingGenerator=true) instead.")]
        [RequiresDynamicCode("Binding strongly typed objects to configuration values requires generating dynamic code at runtime, for example instantiating generic types. Use the Configuration Binder Source Generator (EnableConfigurationBindingGenerator=true) instead.")]
        public static IAzureClientBuilder<FeatureFlagClient, FeatureFlagClientOptions> AddFeatureFlagClient<TBuilder, TConfiguration>(this TBuilder builder, TConfiguration configuration)
            where TBuilder : IAzureClientFactoryBuilderWithConfiguration<TConfiguration>
        {
            return builder.RegisterClientFactory<FeatureFlagClient, FeatureFlagClientOptions>(configuration);
        }
    }
}
