// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.ClientModel.Primitives;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.Models;

namespace Azure.ResourceManager.ResilienceManagement.Mocking
{
    /// <summary> A class to add extension methods to a tenant resource. </summary>
    public partial class MockableResilienceManagementTenantResource : ArmResource
    {
        private ClientDiagnostics _operationStatusClientDiagnostics;
        private OperationStatus _operationStatusRestClient;

        /// <summary> Initializes a new instance for mocking. </summary>
        protected MockableResilienceManagementTenantResource()
        {
        }

        internal MockableResilienceManagementTenantResource(ArmClient client, ResourceIdentifier id) : base(client, id)
        {
        }

        private ClientDiagnostics OperationStatusClientDiagnostics => _operationStatusClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.ResilienceManagement.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);
        private OperationStatus OperationStatusRestClient => _operationStatusRestClient ??= new OperationStatus(OperationStatusClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2026-10-01");

        /// <summary> Returns the current status of an operation. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual async Task<Response<OperationStatusResult>> GetAsync(string location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(location, nameof(location));
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationStatusClientDiagnostics.CreateScope("MockableResilienceManagementTenantResource.Get");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationStatusRestClient.CreateGetRequest(location, operationId, context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                Response<OperationStatusResult> response = Response.FromValue(ModelReaderWriter.Read<OperationStatusResult>(result.Content, ModelSerializationExtensions.WireOptions, AzureResourceManagerResilienceManagementContext.Default), result);
                if (response.Value == null)
                {
                    throw new RequestFailedException(response.GetRawResponse());
                }
                return response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Returns the current status of an operation. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual Response<OperationStatusResult> Get(string location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(location, nameof(location));
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationStatusClientDiagnostics.CreateScope("MockableResilienceManagementTenantResource.Get");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationStatusRestClient.CreateGetRequest(location, operationId, context);
                Response result = Pipeline.ProcessMessage(message, context);
                Response<OperationStatusResult> response = Response.FromValue(ModelReaderWriter.Read<OperationStatusResult>(result.Content, ModelSerializationExtensions.WireOptions, AzureResourceManagerResilienceManagementContext.Default), result);
                if (response.Value == null)
                {
                    throw new RequestFailedException(response.GetRawResponse());
                }
                return response;
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
