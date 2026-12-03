// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Identity;
using Azure.Monitor.CloudHealth;

namespace Azure.Monitor.CloudHealth.Tests.Samples
{
    public class CloudHealthSamples
    {
        public void QueryHealthModelStatus()
        {
            #region Snippet:CloudHealthQueryHealthModelStatus
            var endpoint = new Uri("<cloud_health_data_plane_endpoint>");
            var credential = new DefaultAzureCredential();
            var client = new DataPlaneClient(endpoint, credential);

            var status = client.GetHealthModelClient().Status();
            Console.WriteLine($"Root entity: {status.Value.RootEntityName}");
            Console.WriteLine($"Health model exists: {status.Value.HealthModelExists}");
            #endregion
        }
    }
}
