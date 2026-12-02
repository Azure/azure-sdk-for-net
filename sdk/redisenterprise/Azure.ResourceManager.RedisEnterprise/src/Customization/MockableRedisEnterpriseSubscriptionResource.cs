// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.RedisEnterprise.Models;

namespace Azure.ResourceManager.RedisEnterprise.Mocking
{
    public partial class MockableRedisEnterpriseSubscriptionResource
    {
        private ClientDiagnostics _operationsStatusClientDiagnostics;
        private OperationsStatus _operationsStatusRestClient;

        private ClientDiagnostics OperationsStatusClientDiagnostics => _operationsStatusClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.RedisEnterprise.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);
        private OperationsStatus OperationsStatusRestClient => _operationsStatusRestClient ??= new OperationsStatus(OperationsStatusClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2026-10-01-preview");

        /// <summary> Returns the current status of an operation. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual async Task<Response<RedisEnterpriseOperationStatus>> GetRedisEnterpriseOperationsStatusAsync(AzureLocation location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationsStatusClientDiagnostics.CreateScope("MockableRedisEnterpriseSubscriptionResource.GetRedisEnterpriseOperationsStatus");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationsStatusRestClient.CreateGetRedisEnterpriseOperationsStatusRequest(location, Guid.Parse(Id.SubscriptionId), operationId, context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                Response<RedisEnterpriseOperationStatus> response = Response.FromValue(RedisEnterpriseOperationStatus.FromResponse(result), result);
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
        public virtual Response<RedisEnterpriseOperationStatus> GetRedisEnterpriseOperationsStatus(AzureLocation location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(operationId, nameof(operationId));
            using DiagnosticScope scope = OperationsStatusClientDiagnostics.CreateScope("MockableRedisEnterpriseSubscriptionResource.GetRedisEnterpriseOperationsStatus");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationsStatusRestClient.CreateGetRedisEnterpriseOperationsStatusRequest(location, Guid.Parse(Id.SubscriptionId), operationId, context);
                Response result = Pipeline.ProcessMessage(message, context);
                Response<RedisEnterpriseOperationStatus> response = Response.FromValue(RedisEnterpriseOperationStatus.FromResponse(result), result);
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
