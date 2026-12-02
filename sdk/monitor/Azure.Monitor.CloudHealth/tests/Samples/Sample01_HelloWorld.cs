// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#region Snippet:CloudHealth_Imports
using System;
using Azure;
using Azure.Identity;
using Azure.Monitor.CloudHealth;
#endregion
using System.Threading.Tasks;
using NUnit.Framework;

namespace Azure.Monitor.CloudHealth.Tests.Samples
{
    public class Sample01_HelloWorld
    {
        [Test]
        [Explicit("Requires an existing health model and Microsoft Entra credentials.")]
        public async Task ReadModelHealthAndAnnotations()
        {
            #region Snippet:CloudHealth_CreateClient
            var endpoint = new Uri(Environment.GetEnvironmentVariable("CLOUDHEALTH_ENDPOINT"));
            var client = new CloudHealthClient(endpoint, new DefaultAzureCredential());
            #endregion

            #region Snippet:CloudHealth_ReadModelHealth
            Response<QueryEchoResult> response = await client.GetHealthModelClient().StatusAsync();

            Console.WriteLine($"Model exists: {response.Value.HealthModelExists}");
            Console.WriteLine($"Root entity: {response.Value.RootEntityName}");
            Console.WriteLine($"Health state: {response.Value.HealthModelState}");
            #endregion

            #region Snippet:CloudHealth_ReadAnnotations
            string entityName = response.Value.RootEntityName;

            await foreach (DataAnnotation annotation in client.GetDataAnnotationsClient().GetAllAsync(entityName))
            {
                Console.WriteLine($"{annotation.CreatedOn:u}: {annotation.Description}");
            }
            #endregion
        }
    }
}
