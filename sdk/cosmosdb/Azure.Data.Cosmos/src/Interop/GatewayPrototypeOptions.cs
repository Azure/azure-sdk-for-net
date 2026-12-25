// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace Azure.Data.Cosmos.Interop
{
    internal sealed class GatewayPrototypeOptions
    {
        public int? MaxThrottleRetries { get; set; }

        public TimeSpan? MaxThrottleRetryWaitTime { get; set; }

        public TimeSpan? OperationTimeout { get; set; }

        internal static GatewayPrototypeOptions FromConfiguration(IConfigurationSection section)
        {
            var options = new GatewayPrototypeOptions
            {
                MaxThrottleRetries = ReadNullableInt32(section, nameof(MaxThrottleRetries)),
                MaxThrottleRetryWaitTime = ReadNullableTimeSpan(section, nameof(MaxThrottleRetryWaitTime)),
                OperationTimeout = ReadNullableTimeSpan(section, nameof(OperationTimeout)),
            };

            return options;
        }

        private static int? ReadNullableInt32(IConfigurationSection section, string name)
        {
            string value = section[name];
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
            {
                return parsed;
            }

            throw new InvalidOperationException($"Configuration value '{section.Path}:{name}' must be a 32-bit integer.");
        }

        private static TimeSpan? ReadNullableTimeSpan(IConfigurationSection section, string name)
        {
            string value = section[name];
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }

            if (TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out TimeSpan parsed))
            {
                return parsed;
            }

            throw new InvalidOperationException($"Configuration value '{section.Path}:{name}' must be a TimeSpan.");
        }
    }

    internal readonly struct GatewaySettings
    {
        public GatewaySettings(
            int? maxThrottleRetries,
            long? maxThrottleRetryWaitTimeMilliseconds,
            long? operationTimeoutMilliseconds)
        {
            MaxThrottleRetries = maxThrottleRetries;
            MaxThrottleRetryWaitTimeMilliseconds = maxThrottleRetryWaitTimeMilliseconds;
            OperationTimeoutMilliseconds = operationTimeoutMilliseconds;
        }

        public int? MaxThrottleRetries { get; }

        public long? MaxThrottleRetryWaitTimeMilliseconds { get; }

        public long? OperationTimeoutMilliseconds { get; }

        public bool IsEmpty =>
            MaxThrottleRetries == null &&
            MaxThrottleRetryWaitTimeMilliseconds == null &&
            OperationTimeoutMilliseconds == null;

        internal static GatewaySettings Capture(GatewayPrototypeOptions options)
        {
            if (options == null)
            {
                return default;
            }

            if (options.MaxThrottleRetries < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(options.MaxThrottleRetries),
                    options.MaxThrottleRetries,
                    "Throttle retries cannot be negative.");
            }

            return new GatewaySettings(
                options.MaxThrottleRetries,
                ReadMilliseconds(
                    options.MaxThrottleRetryWaitTime,
                    minimumMilliseconds: 0,
                    nameof(options.MaxThrottleRetryWaitTime)),
                ReadMilliseconds(
                    options.OperationTimeout,
                    minimumMilliseconds: 1000,
                    nameof(options.OperationTimeout)));
        }

        internal void ApplyTo(ref NativeMethods.OperationOptions nativeOptions)
        {
            if (MaxThrottleRetries is int retries)
            {
                nativeOptions.MaxThrottleRetryCount = retries;
            }

            if (MaxThrottleRetryWaitTimeMilliseconds is long waitMilliseconds)
            {
                nativeOptions.MaxThrottleRetryWaitTimeMilliseconds = waitMilliseconds;
            }

            if (OperationTimeoutMilliseconds is long timeoutMilliseconds)
            {
                nativeOptions.EndToEndTimeoutMilliseconds = timeoutMilliseconds;
            }
        }

        private static long? ReadMilliseconds(TimeSpan? value, long minimumMilliseconds, string name)
        {
            return value is TimeSpan duration
                ? CosmosOperationOptions.Milliseconds(duration, name, minimumMilliseconds)
                : null;
        }
    }
}
