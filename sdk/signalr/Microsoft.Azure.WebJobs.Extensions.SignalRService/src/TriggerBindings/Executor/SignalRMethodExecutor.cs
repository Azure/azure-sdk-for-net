// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Azure.WebJobs.Host.Executors;

namespace Microsoft.Azure.WebJobs.Extensions.SignalRService
{
    internal abstract class SignalRMethodExecutor
    {
        protected IRequestResolver Resolver { get; }
        protected ExecutionContext ExecutionContext { get; }

        protected SignalRMethodExecutor(IRequestResolver resolver, ExecutionContext executionContext)
        {
            Resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
            ExecutionContext = executionContext ?? throw new ArgumentNullException(nameof(executionContext));
        }

        public Task<HttpResponseMessage> ExecuteAsync(HttpRequestMessage request)
        {
            if (!Resolver.ValidateSignature(request, ExecutionContext.SignatureValidationOptions))
            {
                return Task.FromException<HttpResponseMessage>(new SignalRTriggerAuthorizeFailedException());
            }

            return ExecuteCoreAsync(request);
        }

        protected abstract Task<HttpResponseMessage> ExecuteCoreAsync(HttpRequestMessage request);

        protected static async Task<FunctionResult> ExecuteFunctionAsync(ITriggeredFunctionExecutor executor, InvocationContext context, TaskCompletionSource<object> tcs = null)
        {
            var signalRTriggerEvent = new SignalRTriggerEvent
            {
                Context = context,
                TaskCompletionSource = tcs,
            };

            var result = await executor.TryExecuteAsync(
                new TriggeredFunctionData
                {
                    TriggerValue = signalRTriggerEvent
                }, CancellationToken.None).ConfigureAwait(false);

            // If there's exception in invocation, tcs may not be set.
            // And SetException seems not necessary. Exception can be get from FunctionResult.
            if (result.Succeeded == false)
            {
                tcs?.TrySetResult(null);
            }

            return result;
        }
    }
}