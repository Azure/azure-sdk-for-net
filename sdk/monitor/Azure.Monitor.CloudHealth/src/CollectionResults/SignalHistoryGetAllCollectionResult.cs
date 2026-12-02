// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("AsPages", typeof(string), typeof(int?))]
    [CodeGenSuppress("GetNextResponse", typeof(int?), typeof(Uri))]
    internal partial class SignalHistoryGetAllCollectionResult
    {
        public override IEnumerable<Page<BinaryData>> AsPages(string continuationToken, int? pageSizeHint)
            => CloudHealthPageableHelpers.AsRawPages(GetNextResponse, continuationToken, pageSizeHint);

        private Response GetNextResponse(int? pageSizeHint, Uri nextLink)
        {
            HttpMessage message = nextLink != null
                ? _client.CreateNextGetAllRequest(nextLink, _entityName, _signalName, _startsOn, _endsOn, _maxPageSize, _nextMarker, _context)
                : _client.CreateGetAllRequest(_entityName, _signalName, _startsOn, _endsOn, _maxPageSize, _nextMarker, _context);
            return CloudHealthPageableHelpers.Send(_client.Pipeline, _client.ClientDiagnostics, _diagnosticScope, message, _context);
        }
    }
}
