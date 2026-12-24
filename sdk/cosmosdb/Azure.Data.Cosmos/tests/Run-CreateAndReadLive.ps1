# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

<#
.SYNOPSIS
Runs the explicit Cosmos V4 item round trip against a writable test account.
.DESCRIPTION
Creates or reuses cosmos-v4-live-tests/items (/tenantId). Each run retains a new
document. The resources and stored documents can incur ongoing charges. Supply the
account connection string at the masked prompt or via COSMOS_CONNECTION_STRING.
Set COSMOS_NATIVE_DRIVER_DIR if the native driver is not in the local build output.
#>
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'Azure.Data.Cosmos.Tests/Azure.Data.Cosmos.Tests.csproj'
$repo = (Resolve-Path "$PSScriptRoot/../../../..").Path
$driver = if ($IsLinux) { 'libazurecosmosdriver.so' } elseif ($IsMacOS) { 'libazurecosmosdriver.dylib' } else { 'azurecosmosdriver.dll' }
$driverDir = $env:COSMOS_NATIVE_DRIVER_DIR
if (!$driverDir) {
    foreach ($configuration in 'Release', 'Debug') {
        $candidate = Join-Path $repo "artifacts/bin/Azure.Data.Cosmos.NativePoc/$configuration/net10.0"
        if (Test-Path -LiteralPath (Join-Path $candidate $driver)) {
            $driverDir = $candidate
            break
        }
    }
}
if (!$driverDir -or !(Test-Path -LiteralPath (Join-Path $driverDir $driver))) {
    throw "Set COSMOS_NATIVE_DRIVER_DIR to the directory containing $driver version 0.4.0."
}
$driverDir = (Resolve-Path -LiteralPath $driverDir).Path
$searchPath = if ($IsLinux) { 'LD_LIBRARY_PATH' } elseif ($IsMacOS) { 'DYLD_LIBRARY_PATH' } else { 'PATH' }
$oldPath = [Environment]::GetEnvironmentVariable($searchPath)
$oldConnection = $env:COSMOS_CONNECTION_STRING

# Allow an installed .NET 10 feature band when the repo SDK pin is unavailable.
Push-Location ([IO.Path]::GetTempPath())
try {
    $env:COSMOS_CONNECTION_STRING = $null
    dotnet build $project -c Release -f net10.0 --nologo
    if ($LASTEXITCODE) { throw 'Cosmos test build failed.' }

    Write-Host 'This test can provision billable resources. Use a dedicated writable test account.'
    if ([string]::IsNullOrWhiteSpace($oldConnection)) {
        $secret = Read-Host 'Cosmos DB connection string' -AsSecureString
        if (!$secret.Length) { throw 'A connection string is required.' }
        $env:COSMOS_CONNECTION_STRING = [Net.NetworkCredential]::new('', $secret).Password
    } else {
        $env:COSMOS_CONNECTION_STRING = $oldConnection
    }
    [Environment]::SetEnvironmentVariable($searchPath, $driverDir + [IO.Path]::PathSeparator + $oldPath)
    dotnet test $project -c Release -f net10.0 --no-build --nologo --logger 'console;verbosity=detailed' `
        --filter 'FullyQualifiedName=Azure.Data.Cosmos.Tests.CosmosItemLiveTests.CreateAndReadItem_LiveAsync'
    if ($LASTEXITCODE) { throw 'Cosmos live test failed.' }
} finally {
    $env:COSMOS_CONNECTION_STRING = $oldConnection
    [Environment]::SetEnvironmentVariable($searchPath, $oldPath)
    Pop-Location
}