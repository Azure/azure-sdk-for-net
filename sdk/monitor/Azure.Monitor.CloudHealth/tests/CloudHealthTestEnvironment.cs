// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core.TestFramework;

namespace Azure.Monitor.CloudHealth.Tests
{
    public class CloudHealthTestEnvironment : TestEnvironment
    {
        public Uri Endpoint => new Uri(GetVariable("CLOUDHEALTH_ENDPOINT"));
    }
}
