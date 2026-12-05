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
    internal partial class SignalHistoryGetAllAsyncCollectionResult
    {
        private IAsyncEnumerable<Page<BinaryData>> AsPagesAsync(string continuationToken, int? pageSizeHint, CancellationToken cancellationToken)
            => CloudHealthPageableHelpers.AsRawPagesAsync(GetNextResponseAsync, continuationToken, pageSizeHint, cancellationToken);

        private ValueTask<Response> GetNextResponseAsync(int? pageSizeHint, Uri nextLink, CancellationToken cancellationToken)
        {
            HttpMessage message = nextLink != null
                ? _client.CreateNextGetAllRequest(nextLink, _entityName, _signalName, _startsOn, _endsOn, _maxPageSize, _nextMarker, _context)
                : _client.CreateGetAllRequest(_entityName, _signalName, _startsOn, _endsOn, _maxPageSize, _nextMarker, _context);
            return CloudHealthPageableHelpers.SendAsync(
                _client.Pipeline, _client.ClientDiagnostics, _diagnosticScope, message, _context, cancellationToken);
        }
    }
}
