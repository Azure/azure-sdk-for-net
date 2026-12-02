// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using Azure.Core;
using Microsoft.TypeSpec.Generator.Customizations;

namespace Azure.Monitor.CloudHealth
{
    [CodeGenSuppress("GetNextResponse", typeof(int?), typeof(Uri))]
    internal partial class HealthEntityGetDiagnosisCollectionResultOfT
    {
        private Response GetNextResponse(int? pageSizeHint, Uri nextLink)
        {
            HttpMessage message = nextLink != null
                ? _client.CreateNextGetDiagnosisRequest(nextLink, _entityName, _maxDepth, _nextMarker, _timestamp, _context)
                : _client.CreateGetDiagnosisRequest(_entityName, _maxDepth, _nextMarker, _timestamp, _context);
            return CloudHealthPageableHelpers.Send(_client.Pipeline, _client.ClientDiagnostics, _diagnosticScope, message, _context);
        }
    }
}
