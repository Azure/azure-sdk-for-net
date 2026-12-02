// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

#nullable disable

using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.ResourceManager.Models;
using Azure.ResourceManager.ResilienceManagement.Mocking;
using Azure.ResourceManager.Resources;

namespace Azure.ResourceManager.ResilienceManagement
{
    public static partial class ResilienceManagementExtensions
    {
        private static MockableResilienceManagementTenantResource GetMockableResilienceManagementTenantResource(TenantResource tenantResource)
        {
            return tenantResource.GetCachedClient(client => new MockableResilienceManagementTenantResource(client, tenantResource.Id));
        }

        /// <summary> Returns the current status of an operation. </summary>
        /// <param name="tenantResource"> The tenant resource. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static async Task<Response<OperationStatusResult>> GetAsync(this TenantResource tenantResource, string location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(tenantResource, nameof(tenantResource));
            return await GetMockableResilienceManagementTenantResource(tenantResource).GetAsync(location, operationId, cancellationToken).ConfigureAwait(false);
        }

        /// <summary> Returns the current status of an operation. </summary>
        /// <param name="tenantResource"> The tenant resource. </param>
        /// <param name="location"> The Azure region. </param>
        /// <param name="operationId"> The operation ID. </param>
        /// <param name="cancellationToken"> The cancellation token. </param>
        public static Response<OperationStatusResult> Get(this TenantResource tenantResource, string location, string operationId, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(tenantResource, nameof(tenantResource));
            return GetMockableResilienceManagementTenantResource(tenantResource).Get(location, operationId, cancellationToken);
        }
    }
}
