// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Core;

namespace Azure.Messaging.WebPubSub.Clients
{
    internal static class Utils
    {
        internal static RetryOptions GetRetryOptions()
        {
            return (RetryOptions)typeof(RetryOptions).GetConstructor(
                  BindingFlags.NonPublic | BindingFlags.Instance,
                  null, Type.EmptyTypes, null).Invoke(null);
        }

        internal static void FireAndForget(this Task task)
        {
            if (task == null)
            {
                return;
            }
            _ = Task.Run(() => task);
        }

        internal static void AssertNotNegtive(long? number)
        {
            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Value must be non-negative");
            }
        }

        internal static void AssertValidJsonContent(BinaryData content, WebPubSubDataType dataType, string paramName)
        {
            if (dataType != WebPubSubDataType.Json || content == null)
            {
                return;
            }

            try
            {
                var reader = new Utf8JsonReader(content.ToMemory().Span);
                while (reader.Read())
                {
                }
            }
            catch (JsonException ex)
            {
                throw new ArgumentException("The content must be a single valid JSON value when the data type is Json.", paramName, ex);
            }
        }
    }
}
