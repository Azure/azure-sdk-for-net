// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;

namespace Azure.ResourceManager.ApiManagement.Mocking
{
    public partial class MockableApiManagementSubscriptionResource
    {
        private ClientDiagnostics _operationsResultsClientDiagnostics;
        private OperationsResults _operationsResultsRestClient;

        private ClientDiagnostics OperationsResultsClientDiagnostics => _operationsResultsClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.ApiManagement.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);
        private OperationsResults OperationsResultsRestClient => _operationsResultsRestClient ??= new OperationsResults(OperationsResultsClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2025-09-01-preview");

        /// <summary> Returns the result of a long-running operation. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual async Task<Response> GetOperationsResultAsync(AzureLocation location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationsResultsClientDiagnostics.CreateScope("MockableApiManagementSubscriptionResource.GetOperationsResult");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationsResultsRestClient.CreateGetOperationsResultRequest(Guid.Parse(Id.SubscriptionId), location, operationId, context);
                return await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }

        /// <summary> Returns the result of a long-running operation. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual Response GetOperationsResult(AzureLocation location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationsResultsClientDiagnostics.CreateScope("MockableApiManagementSubscriptionResource.GetOperationsResult");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationsResultsRestClient.CreateGetOperationsResultRequest(Guid.Parse(Id.SubscriptionId), location, operationId, context);
                return Pipeline.ProcessMessage(message, context);
            }
            catch (Exception e)
            {
                scope.Failed(e);
                throw;
            }
        }
    }
}
