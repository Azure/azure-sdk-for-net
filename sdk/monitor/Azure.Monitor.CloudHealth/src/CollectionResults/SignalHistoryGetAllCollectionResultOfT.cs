// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("GetNextResponse", typeof(int?), typeof(Uri))]
    internal partial class SignalHistoryGetAllCollectionResultOfT
    {
        private Response GetNextResponse(int? pageSizeHint, Uri nextLink)
        {
            HttpMessage message = nextLink != null
                ? _client.CreateNextGetAllRequest(nextLink, _entityName, _signalName, _startsOn, _endsOn, _maxPageSize, _nextMarker, _context)
                : _client.CreateGetAllRequest(_entityName, _signalName, _startsOn, _endsOn, _maxPageSize, _nextMarker, _context);
            return CloudHealthPageableHelpers.Send(_client.Pipeline, _client.ClientDiagnostics, _diagnosticScope, message, _context);
        }
    }
}
