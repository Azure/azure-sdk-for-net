// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.ClientModel.Primitives;
using System.Text.Json;
using Samples.Models;

namespace Samples
{
    public static class DerivedOwnEnumRuntime
    {
        public static void Run()
        {
            var model = new McasDataConnectorDataTypes(DataTypeState.Enabled);
            if (model.AlertsState != DataTypeState.Enabled || model.Alerts.State != DataTypeState.Enabled)
                throw new InvalidOperationException("Derived enum initializer must preserve the inherited flattened caller value.");
            if (model.DiscoveryLogsState != null || model.DiscoveryLogs != null)
                throw new InvalidOperationException("An omitted optional own wrapper must remain absent before assignment.");
            model.DiscoveryLogsState = DataTypeState.Disabled;
            if (model.DiscoveryLogsState != DataTypeState.Disabled || model.AlertsState != DataTypeState.Enabled || model.DiscoveryLogs.State != DataTypeState.Disabled)
                throw new InvalidOperationException("Own optional flattened setter must recover storage without changing the base value.");
            var options = new ModelReaderWriterOptions("J");
            Check(model, options);
            foreach (var wire in new[]
            {
                "{\"alerts\":{\"state\":\"Enabled\"}}",
                "{\"alerts\":{\"state\":\"Enabled\"},\"discoveryLogs\":null}"
            })
            {
                var deserialized = ModelReaderWriter.Read<McasDataConnectorDataTypes>(BinaryData.FromString(wire), options)!;
                if (deserialized.DiscoveryLogsState != null)
                    throw new InvalidOperationException("Missing/null optional own storage must expose a nullable default.");
                deserialized.DiscoveryLogsState = DataTypeState.Disabled;
                Check(deserialized, options);
            }
        }

        private static void Check(McasDataConnectorDataTypes model, ModelReaderWriterOptions options)
        {
            using var json = JsonDocument.Parse(ModelReaderWriter.Write(model, options));
            if (json.RootElement.GetProperty("alerts").GetProperty("state").GetString() != "Enabled" ||
                json.RootElement.GetProperty("discoveryLogs").GetProperty("state").GetString() != "Disabled")
                throw new InvalidOperationException("Own enum assignment must preserve exact inherited and own nested wire values.");
            var roundTrip = ModelReaderWriter.Read<McasDataConnectorDataTypes>(ModelReaderWriter.Write(model, options), options)!;
            if (roundTrip.AlertsState != DataTypeState.Enabled || roundTrip.DiscoveryLogsState != DataTypeState.Disabled)
                throw new InvalidOperationException("Inherited and optional own enum projections must round-trip independently.");
        }
    }
}