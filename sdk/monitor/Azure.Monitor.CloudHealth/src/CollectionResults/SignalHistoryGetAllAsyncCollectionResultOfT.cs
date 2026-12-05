// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("GetNextResponseAsync", typeof(int?), typeof(Uri), typeof(CancellationToken))]
    internal partial class SignalHistoryGetAllAsyncCollectionResultOfT
    {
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
