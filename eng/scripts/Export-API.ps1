[CmdletBinding()]
param (
    [Parameter(Position=0, Mandatory=$true, ParameterSetName='ServiceDirectory')]
    [string] $ServiceDirectory,

    [string] $SDKType = "all",
    [switch] $SpellCheckPublicApiSurface,
    [switch] $AllTargetFrameworks,

    [Parameter(Mandatory=$true, ParameterSetName='PackagePath')]
    [string] $PackagePath,
    [Parameter(Mandatory=$true, ParameterSetName='PackagePath')]
    [string] $SdkRepoPath,

    [string] $ProjectListOverrideFile = ""
)

if ($SpellCheckPublicApiSurface -and -not (Get-Command 'npx')) {
    Write-Error "Could not locate npx. Install NodeJS (includes npm and npx) https://nodejs.org/en/download/"
    exit 1
}

. $PSScriptRoot/../common/scripts/Helpers/CommandInvocation-Helpers.ps1

$relativePackagePath = $ServiceDirectory
$apiListingFilesFilter = "$PSScriptRoot/../../sdk/$ServiceDirectory/*/api/*.cs"

if ($PSCmdlet.ParameterSetName -eq 'PackagePath') {
    $relativePackagePath = Resolve-Path -Relative -RelativeBasePath (Join-Path $SdkRepoPath "sdk") -Path $PackagePath
    $apiListingFilesFilter = "$PSScriptRoot/../../sdk/$relativePackagePath/api/*.cs"
}

$servicesProj = Resolve-Path "$PSScriptRoot/../service.proj"

$debugLogging = $env:SYSTEM_DEBUG -eq "true"
$logsFolder = $env:BUILD_ARTIFACTSTAGINGDIRECTORY
$diagnosticArguments = ($debugLogging -and $logsFolder) ? "/binarylogger:$logsFolder/exportapi.binlog" : ""

# When a project list override file is supplied, scope the API export build to only those projects
# instead of every package in the service directory ($(Scope) is then ignored for project selection).
$projectListOverrideArgument = ""
if ($ProjectListOverrideFile) {
    $projectListOverrideArgument = "/p:ProjectListOverrideFile=`"$ProjectListOverrideFile`""
}

$exportArguments = if (!$AllTargetFrameworks) { '/p:ExportCanonicalApi=true /p:SkipDevBuildNumber=true' } else { '' }
Invoke-LoggedMsbuildCommand "dotnet build /t:ExportApi /p:RunApiCompat=false /p:InheritDocEnabled=false /p:GeneratePackageOnBuild=false /p:Configuration=Release /p:IncludeSamples=false /p:IncludePerf=false /p:IncludeStress=false /p:IncludeTests=false /p:Scope=`"$relativePackagePath`" /p:SDKType=$SDKType $projectListOverrideArgument $exportArguments /restore $servicesProj $diagnosticArguments"

# Normalize line endings to LF in generated API listing files
Write-Host "Normalizing line endings in API listing files"
$apiListingFiles = Get-ChildItem -Path $apiListingFilesFilter -Exclude 'api.cs' -ErrorAction SilentlyContinue
foreach ($file in $apiListingFiles) {
    $content = Get-Content -Path $file.FullName -Raw
    if ($content) {
        # Replace CRLF with LF
        $content = $content -replace "`r`n", "`n"
        # Replace any remaining CR with LF
        $content = $content -replace "`r", "`n"
        # Remove CCI dummy type reference artifacts emitted by GenAPI --follow-type-forwards.
        # These appear in dependent listings (e.g. Azure.Identity) even when exporting other
        # service directories, because GenAPI rebuilds the full dependency graph.
        $beforeCount = ([regex]::Matches($content, 'Microsoft\.Cci\.DummyTypeReference')).Count
        if ($beforeCount -gt 0) {
            $content = ($content -split "`n" | Where-Object { $_ -notmatch '\[Microsoft\.Cci\.DummyTypeReference\]' }) -join "`n"
            Write-Host "Stripped $beforeCount CCI DummyTypeReference artifacts from $($file.Name)"
        }
        # Write back without adding extra newline
        Set-Content -Path $file.FullName -Value $content -NoNewline
    }
}

# Also strip CCI artifacts from Azure.Identity API listings that may have been regenerated
# as transitive dependencies during other service directory exports. GenAPI's --follow-type-forwards
# flag (used only by Azure.Identity) emits [Microsoft.Cci.DummyTypeReference] on netstandard2.0
# async methods when resolving forwarded types.
$identityApiFiles = Get-ChildItem -Path "$PSScriptRoot/../../sdk/identity/Azure.Identity/api/*.cs" -Exclude 'api.cs' -ErrorAction SilentlyContinue
foreach ($file in $identityApiFiles) {
    $content = Get-Content -Path $file.FullName -Raw
    if ($content -and $content -match 'Microsoft\.Cci\.DummyTypeReference') {
        $content = $content -replace "`r`n", "`n"
        $content = $content -replace "`r", "`n"
        $beforeCount = ([regex]::Matches($content, 'Microsoft\.Cci\.DummyTypeReference')).Count
        $content = ($content -split "`n" | Where-Object { $_ -notmatch '\[Microsoft\.Cci\.DummyTypeReference\]' }) -join "`n"
        Set-Content -Path $file.FullName -Value $content -NoNewline
        Write-Host "Stripped $beforeCount CCI DummyTypeReference artifacts from $($file.Name) (transitive dependency)"
    }
}

if ($SpellCheckPublicApiSurface) {
    Write-Host "Spell check public API surface"

    if ($PSCmdlet.ParameterSetName -eq 'PackagePath') {
        &"$PSScriptRoot/spell-check-public-api.ps1" `
            -RelativePackagePath $relativePackagePath
    } else {
        &"$PSScriptRoot/spell-check-public-api.ps1" `
            -ServiceDirectory $relativePackagePath
    }

    if ($LASTEXITCODE) {
        Write-Host "##vso[task.LogIssue type=error;]Spelling errors detected. To correct false positives or learn about spell checking see: https://aka.ms/azsdk/engsys/spellcheck"
        exit $LASTEXITCODE
    }
}
