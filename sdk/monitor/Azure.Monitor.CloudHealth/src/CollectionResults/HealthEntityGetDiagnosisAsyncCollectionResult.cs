// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("AsPagesAsync", typeof(string), typeof(int?), typeof(CancellationToken))]
    [CodeGenSuppress("GetNextResponseAsync", typeof(int?), typeof(Uri), typeof(CancellationToken))]
    internal partial class HealthEntityGetDiagnosisAsyncCollectionResult
    {
        private IAsyncEnumerable<Page<BinaryData>> AsPagesAsync(string continuationToken, int? pageSizeHint, CancellationToken cancellationToken)
            => CloudHealthPageableHelpers.AsRawPagesAsync(GetNextResponseAsync, continuationToken, pageSizeHint, cancellationToken);

        private ValueTask<Response> GetNextResponseAsync(int? pageSizeHint, Uri nextLink, CancellationToken cancellationToken)
        {
            HttpMessage message = nextLink != null
                ? _client.CreateNextGetDiagnosisRequest(nextLink, _entityName, _maxDepth, _nextMarker, _timestamp, _context)
                : _client.CreateGetDiagnosisRequest(_entityName, _maxDepth, _nextMarker, _timestamp, _context);
            return CloudHealthPageableHelpers.SendAsync(
                _client.Pipeline, _client.ClientDiagnostics, _diagnosticScope, message, _context, cancellationToken);
        }
    }
}
