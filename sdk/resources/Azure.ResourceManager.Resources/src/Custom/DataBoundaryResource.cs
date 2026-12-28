// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.Resources.Models;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.ResourceManager.Resources
{
    // Preserve the explicit name parameter of the existing scoped-resource getters.
    [CodeGenSuppress("Get", typeof(CancellationToken))]
    [CodeGenSuppress("GetAsync", typeof(CancellationToken))]
    public partial class DataBoundaryResource
    {
        /// <summary> Gets the data boundary at this scope. </summary>
        /// <param name="name"> The data boundary name. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual Response<DataBoundaryResource> Get(DataBoundaryName name, CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _dataBoundariesClientDiagnostics.CreateScope("DataBoundaryResource.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                using HttpMessage message = _dataBoundariesRestClient.CreateGetScopeRequest(Id.Parent.ToString(), name.ToString(), context);
                Response response = Pipeline.ProcessMessage(message, context);
                return Response.FromValue(new DataBoundaryResource(Client, DataBoundaryData.FromResponse(response)), response);
            }
            catch (Exception exception)
            {
                scope.Failed(exception);
                throw;
            }
        }

        /// <summary> Gets the data boundary at this scope. </summary>
        /// <param name="name"> The data boundary name. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        public virtual async Task<Response<DataBoundaryResource>> GetAsync(DataBoundaryName name, CancellationToken cancellationToken = default)
        {
            using DiagnosticScope scope = _dataBoundariesClientDiagnostics.CreateScope("DataBoundaryResource.Get");
            scope.Start();
            try
            {
                var context = new RequestContext { CancellationToken = cancellationToken };
                using HttpMessage message = _dataBoundariesRestClient.CreateGetScopeRequest(Id.Parent.ToString(), name.ToString(), context);
                Response response = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                return Response.FromValue(new DataBoundaryResource(Client, DataBoundaryData.FromResponse(response)), response);
            }
            catch (Exception exception)
            {
                scope.Failed(exception);
                throw;
            }
        }
    }
}
