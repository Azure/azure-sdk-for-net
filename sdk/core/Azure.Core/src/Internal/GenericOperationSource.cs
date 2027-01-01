// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.ClientModel.Primitives;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace Azure.Core
{
    [RequiresDynamicCode("This type uses reflection.")]
    [RequiresUnreferencedCode("This type uses reflection.")]
    internal class GenericOperationSource<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors | DynamicallyAccessedMemberTypes.NonPublicConstructors)] T> : IOperationSource<T> where T : IPersistableModel<T>
    {
        T IOperationSource<T>.CreateResult(Response response, CancellationToken cancellationToken)
            => CreateResult(response);

        ValueTask<T> IOperationSource<T>.CreateResultAsync(Response response, CancellationToken cancellationToken)
            => new ValueTask<T>(CreateResult(response));

        // Generated models define FromLroResponse when the result of a long-running
        // operation is nested inside the polling response.
        private static readonly MethodInfo? s_fromLroResponse = FindLroResponseMethod();

        private static MethodInfo? FindLroResponseMethod()
        {
            foreach (MethodInfo method in typeof(T).GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (method.Name == "FromLroResponse" && !method.IsGenericMethod && method.ReturnType == typeof(T))
                {
                    ParameterInfo[] parameters = method.GetParameters();
                    if (parameters.Length == 1 && parameters[0].ParameterType == typeof(Response))
                    {
                        return method;
                    }
                }
            }
            return null;
        }

        private T CreateResult(Response response)
        {
            if (s_fromLroResponse != null)
            {
                try
                {
                    return (T)s_fromLroResponse.Invoke(null, new object[] { response })!;
                }
                catch (TargetInvocationException ex) when (ex.InnerException != null)
                {
                    ExceptionDispatchInfo.Capture(ex.InnerException).Throw();
                    throw;
                }
            }

            // This call will never be invoked with a collection of models, so we can safely disable the warning
#pragma warning disable AZC0150 // Use ModelReaderWriter overloads with ModelReaderWriterContext
            return ModelReaderWriter.Read<T>(response.Content)!;
#pragma warning restore AZC0150 // Use ModelReaderWriter overloads with ModelReaderWriterContext
        }
    }
}
