// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.DevCenter.Models;

namespace Azure.ResourceManager.DevCenter.Mocking
{
    public partial class MockableDevCenterSubscriptionResource
    {
        private ClientDiagnostics _operationStatusesClientDiagnostics;
        private OperationStatuses _operationStatusesRestClient;

        private ClientDiagnostics OperationStatusesClientDiagnostics => _operationStatusesClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.DevCenter.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);
        private OperationStatuses OperationStatusesRestClient => _operationStatusesRestClient ??= new OperationStatuses(OperationStatusesClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2026-01-01-preview");

        /// <summary> Returns the current status of an operation. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual async Task<Response<DevCenterOperationStatus>> GetDevCenterOperationStatusAsync(AzureLocation location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationStatusesClientDiagnostics.CreateScope("MockableDevCenterSubscriptionResource.GetDevCenterOperationStatus");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationStatusesRestClient.CreateGetDevCenterOperationStatusRequest(Guid.Parse(Id.SubscriptionId), location, operationId, context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                Response<DevCenterOperationStatus> response = Response.FromValue(DevCenterOperationStatus.FromResponse(result), result);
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
        public virtual Response<DevCenterOperationStatus> GetDevCenterOperationStatus(AzureLocation location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationStatusesClientDiagnostics.CreateScope("MockableDevCenterSubscriptionResource.GetDevCenterOperationStatus");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationStatusesRestClient.CreateGetDevCenterOperationStatusRequest(Guid.Parse(Id.SubscriptionId), location, operationId, context);
                Response result = Pipeline.ProcessMessage(message, context);
                Response<DevCenterOperationStatus> response = Response.FromValue(DevCenterOperationStatus.FromResponse(result), result);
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
