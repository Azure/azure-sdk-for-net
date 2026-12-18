// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Samples.Models;

namespace Samples
{
    public static class DerivedEnumRuntime
    {
        public static void Run()
        {
            var model = new McasDataConnectorDataTypes(DataTypeState.Enabled);
            if (model.AlertsState != DataTypeState.Enabled || model.Alerts.State != DataTypeState.Enabled)
                throw new InvalidOperationException("Derived enum initializer must preserve the inherited flattened caller value.");
        }
    }
}