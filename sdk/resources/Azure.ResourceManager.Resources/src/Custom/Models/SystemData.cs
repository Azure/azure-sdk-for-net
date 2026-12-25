// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using Azure.Core;

// AutoRest sees the common Swagger metadata schemas, but the SDK uses the types from Azure.ResourceManager.
[assembly: CodeGenSuppressType("SystemData")]
[assembly: CodeGenSuppressType("CreatedByType")]
