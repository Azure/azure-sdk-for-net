// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.OperationalInsights.Models;

namespace Azure.ResourceManager.OperationalInsights.Mocking
{
    // Backward-compat justification: the GA SDK exposed deleted-workspace list operations as GetDeletedWorkspaces on the mockable subscription type.
    public partial class MockableOperationalInsightsSubscriptionResource
    {
        private ClientDiagnostics _operationStatusesClientDiagnostics;
        private OperationStatuses _operationStatusesRestClient;

        private ClientDiagnostics OperationStatusesClientDiagnostics => _operationStatusesClientDiagnostics ??= new ClientDiagnostics("Azure.ResourceManager.OperationalInsights.Mocking", ProviderConstants.DefaultProviderNamespace, Diagnostics);
        private OperationStatuses OperationStatusesRestClient => _operationStatusesRestClient ??= new OperationStatuses(OperationStatusesClientDiagnostics, Pipeline, Diagnostics.ApplicationId, Endpoint, "2026-03-01");

        /// <summary> Gets recently deleted workspaces in a subscription, available for recovery. </summary>
        public virtual AsyncPageable<OperationalInsightsWorkspaceResource> GetDeletedWorkspacesAsync(CancellationToken cancellationToken = default)
            => GetAllAsync(cancellationToken);

        /// <summary> Gets recently deleted workspaces in a subscription, available for recovery. </summary>
        public virtual Pageable<OperationalInsightsWorkspaceResource> GetDeletedWorkspaces(CancellationToken cancellationToken = default)
            => GetAll(cancellationToken);

        /// <summary> Returns the current status of an operation. </summary>
        /// <param name="location"> The Azure region. </param>
        /// <param name="asyncOperationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual async Task<Response<OperationalInsightsOperationStatus>> GetAsync(AzureLocation location, string asyncOperationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(asyncOperationId, nameof(asyncOperationId));
            using DiagnosticScope scope = OperationStatusesClientDiagnostics.CreateScope("MockableOperationalInsightsSubscriptionResource.Get");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationStatusesRestClient.CreateGetRequest(location, asyncOperationId, Guid.Parse(Id.SubscriptionId), context);
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                Response<OperationalInsightsOperationStatus> response = Response.FromValue(OperationalInsightsOperationStatus.FromResponse(result), result);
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
        /// <param name="asyncOperationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public virtual Response<OperationalInsightsOperationStatus> Get(AzureLocation location, string asyncOperationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNullOrEmpty(asyncOperationId, nameof(asyncOperationId));
            using DiagnosticScope scope = OperationStatusesClientDiagnostics.CreateScope("MockableOperationalInsightsSubscriptionResource.Get");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                HttpMessage message = OperationStatusesRestClient.CreateGetRequest(location, asyncOperationId, Guid.Parse(Id.SubscriptionId), context);
                Response result = Pipeline.ProcessMessage(message, context);
                Response<OperationalInsightsOperationStatus> response = Response.FromValue(OperationalInsightsOperationStatus.FromResponse(result), result);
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
