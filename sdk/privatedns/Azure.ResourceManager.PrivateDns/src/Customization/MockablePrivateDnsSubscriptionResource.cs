// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Core.Pipeline;
using Azure.ResourceManager.PrivateDns.Models;
using CodeGenSuppressAttribute = Microsoft.TypeSpec.Generator.Customizations.CodeGenSuppressAttribute;

namespace Azure.ResourceManager.PrivateDns.Mocking
{
    // The generated methods do not release their request content. Dispose requests and content without disposing the caller-owned response.
    [CodeGenSuppressAttribute("GetPrivateDnsResourceReferencesByTargetResourcesAsync", typeof(PrivateDnsResourceReferenceContent), typeof(CancellationToken))]
    [CodeGenSuppressAttribute("GetPrivateDnsResourceReferencesByTargetResources", typeof(PrivateDnsResourceReferenceContent), typeof(CancellationToken))]
    public partial class MockablePrivateDnsSubscriptionResource
    {
        /// <summary> Returns the private DNS zone records specified by the referencing target resource IDs. </summary>
        /// <param name="content"> The request body. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The private DNS resource references. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        public virtual async Task<Response<PrivateDnsResourceReferenceResult>> GetPrivateDnsResourceReferencesByTargetResourcesAsync(PrivateDnsResourceReferenceContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));

            using DiagnosticScope scope = PrivateDnsResourceReferenceClientDiagnostics.CreateScope("MockablePrivateDnsSubscriptionResource.GetPrivateDnsResourceReferencesByTargetResources");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                using RequestContent requestContent = PrivateDnsResourceReferenceContent.ToRequestContent(content);
                HttpMessage message = PrivateDnsResourceReferenceRestClient.CreateGetPrivateDnsResourceReferencesByTargetResourcesRequest(Id.SubscriptionId, requestContent, context);
                using Request request = message.Request;
                Response result = await Pipeline.ProcessMessageAsync(message, context).ConfigureAwait(false);
                Response<PrivateDnsResourceReferenceResult> response = Response.FromValue(PrivateDnsResourceReferenceResult.FromResponse(result), result);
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

        /// <summary> Returns the private DNS zone records specified by the referencing target resource IDs. </summary>
        /// <param name="content"> The request body. </param>
        /// <param name="cancellationToken"> The cancellation token to use. </param>
        /// <returns> The private DNS resource references. </returns>
        /// <exception cref="ArgumentNullException"> <paramref name="content"/> is null. </exception>
        public virtual Response<PrivateDnsResourceReferenceResult> GetPrivateDnsResourceReferencesByTargetResources(PrivateDnsResourceReferenceContent content, CancellationToken cancellationToken = default)
        {
            Argument.AssertNotNull(content, nameof(content));

            using DiagnosticScope scope = PrivateDnsResourceReferenceClientDiagnostics.CreateScope("MockablePrivateDnsSubscriptionResource.GetPrivateDnsResourceReferencesByTargetResources");
            scope.Start();
            try
            {
                RequestContext context = new RequestContext { CancellationToken = cancellationToken };
                using RequestContent requestContent = PrivateDnsResourceReferenceContent.ToRequestContent(content);
                HttpMessage message = PrivateDnsResourceReferenceRestClient.CreateGetPrivateDnsResourceReferencesByTargetResourcesRequest(Id.SubscriptionId, requestContent, context);
                using Request request = message.Request;
                Response result = Pipeline.ProcessMessage(message, context);
                Response<PrivateDnsResourceReferenceResult> response = Response.FromValue(PrivateDnsResourceReferenceResult.FromResponse(result), result);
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
