# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    $scriptPath = Join-Path $PSScriptRoot '..' 'Generate-ApiReviewArtifact.ps1'
    $metadataScript = Join-Path $PSScriptRoot '..' 'Write-ApiReviewMetadata.ps1'

    function New-TestProject([string]$PackagePath, [string]$PackageName) {
        $src = New-Item -ItemType Directory -Path (Join-Path $PackagePath 'src')
        Set-Content -LiteralPath (Join-Path $src.FullName "$PackageName.csproj") @'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Version>1.2.0</Version>
    <NuGetAudit>false</NuGetAudit>
  </PropertyGroup>
</Project>
'@
    }
}

Describe 'Generate-ApiReviewArtifact' -Tag 'UnitTest' {
    BeforeEach {
        $root = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $package = 'Azure.Example'
        $api = New-Item -ItemType Directory -Path (Join-Path $root 'sdk' 'example' $package 'api') -Force
        $output = Join-Path $root 'review'
        $params = @{ RepositoryRoot = $root; PackageName = $package; OutputDirectory = $output }
        Set-Content -Path (Join-Path $api.FullName "$package.net9.0.cs") 'public class Nine {}'
        Set-Content -Path (Join-Path $api.FullName "$package.net10.0.cs") 'public class Ten {}'
        Set-Content -Path (Join-Path $api.FullName "$package.netstandard2.0.cs") 'public class Standard {}'
    }

    It 'fills a legacy bundle from the highest listing and preserves checked-in metadata' {
        $listing = Join-Path $api.FullName "$package.net10.0.cs"
        New-TestProject $api.Parent.FullName $package
        [IO.File]::WriteAllText((Join-Path $api.FullName 'metadata.md'), 'existing metadata')
        Set-Content -LiteralPath (Join-Path $api.FullName 'api.metadata.yml') 'apiHash: stale'
        & $scriptPath @params

        (Get-ChildItem -LiteralPath $output -Name | Sort-Object) -join ',' |
            Should -BeExactly 'api.cs,api.metadata.yml,metadata.md,version.md'
        (Get-FileHash (Join-Path $output 'api.cs')).Hash | Should -BeExactly (Get-FileHash $listing).Hash
        Get-Content -LiteralPath (Join-Path $output 'metadata.md') -Raw | Should -BeExactly 'existing metadata'
        Get-Content -LiteralPath (Join-Path $output 'version.md') -Raw |
            Should -BeExactly "name: `"$package`"`nversion: `"1.2.0`"`n"
        $manifest = foreach ($name in 'api.cs', 'metadata.md', 'version.md') {
            $digest = (Get-FileHash (Join-Path $output $name)).Hash.ToLowerInvariant()
            "${name}: $digest"
        }
        $bytes = [Text.Encoding]::UTF8.GetBytes(($manifest -join "`n") + "`n")
        $expectedHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData($bytes)).ToLowerInvariant()
        (Get-Content -LiteralPath (Join-Path $output 'api.metadata.yml'))[0] | Should -BeExactly "apiHash: $expectedHash"
        Get-Content -LiteralPath (Join-Path $api.FullName 'api.metadata.yml') | Should -BeExactly 'apiHash: stale'
    }

    It 'restores missing dependency metadata without rewriting a canonical listing or version' {
        New-TestProject $api.Parent.FullName $package
        $content = @{ 'api.cs' = "public class Canonical {}`r`n"; 'version.md' = "name: `"$package`"`r`nversion: `"1.2.0`"`r`n" }
        foreach ($name in $content.Keys) {
            [IO.File]::WriteAllText((Join-Path $api.FullName $name), $content[$name])
        }

        & $scriptPath @params

        foreach ($name in $content.Keys) {
            Get-Content -LiteralPath (Join-Path $output $name) -Raw | Should -BeExactly $content[$name]
        }
        Get-Content -LiteralPath (Join-Path $output 'metadata.md') -Raw | Should -BeExactly "dependencies: []`n"
        Test-Path -LiteralPath (Join-Path $api.FullName 'metadata.md') | Should -BeFalse
    }

    It 'copies a complete bundle unchanged into an existing empty directory without requiring a project' {
        New-Item -ItemType Directory -Path $output | Out-Null
        foreach ($name in 'api.cs', 'metadata.md', 'version.md', 'api.metadata.yml') {
            [IO.File]::WriteAllText((Join-Path $api.FullName $name), $name)
        }
        & $scriptPath @params
        foreach ($name in 'api.cs', 'metadata.md', 'version.md', 'api.metadata.yml') {
            Get-Content -LiteralPath (Join-Path $output $name) -Raw | Should -BeExactly $name
        }
    }

    It 'rejects a nonempty output directory without modifying it' {
        New-Item -ItemType Directory -Path $output | Out-Null
        $staleMetadata = Join-Path $output 'metadata.md'
        [IO.File]::WriteAllText($staleMetadata, 'previous revision')
        [IO.File]::WriteAllText((Join-Path $api.FullName 'metadata.md'), 'current revision')

        { & $scriptPath @params } | Should -Throw '*must be an empty directory*'

        Get-ChildItem -LiteralPath $output -Name -Force | Should -BeExactly 'metadata.md'
        Get-Content -LiteralPath $staleMetadata -Raw | Should -BeExactly 'previous revision'
    }

    It 'fails clearly when there is no checked-in API listing' {
        Get-ChildItem -LiteralPath $api.FullName -File | Remove-Item
        { & $scriptPath @params } | Should -Throw '*No checked-in API listing*'
    }
}

Describe 'Write-ApiReviewMetadata' -Tag 'UnitTest' {
    BeforeEach {
        $root = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $packagePath = Join-Path $root 'sdk' 'example' 'Azure.Example'
        $output = (New-Item -ItemType Directory -Path (Join-Path $packagePath 'api') -Force).FullName
        $assets = Join-Path $root 'project.assets.json'
        Set-Content -LiteralPath (Join-Path $output 'api.cs') 'public class Example {}'
        $params = @{
            RepositoryRoot = $root; PackagePath = $packagePath; PackageName = 'Azure.Example'
            PackageVersion = '1.2.0-beta.1'; TargetFramework = 'net10.0'; AssetsFile = $assets; OutputDirectory = $output
        }
        function Set-TestAssets([string]$version, [switch]$AddDirectDependency) {
            $directDependencies = @{
                'Azure.Core' = @{}
                'Azure.Storage.Blobs' = @{}
                'Build.Tool' = @{ suppressParent = 'All' }
            }
            if ($AddDirectDependency) {
                $directDependencies['System.ClientModel'] = @{}
            }
            @{
                project = @{
                    frameworks = @{ 'net10.0' = @{ dependencies = $directDependencies } }
                    restore = @{ frameworks = @{ 'net10.0' = @{ projectReferences = @{} } } }
                }
                targets = @{
                    'net9.0' = @{ 'Azure.Core/0.0.1' = @{ type = 'package' } }
                    'net10.0' = @{
                        "Azure.Core/$version" = @{ type = 'package' }
                        'Azure.Storage.Blobs/12.26.0' = @{ type = 'package' }
                        'System.ClientModel/1.17.0' = @{ type = 'package' }
                        'Build.Tool/2.0.0' = @{ type = 'package' }
                    }
                }
            } | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $assets
        }
        Set-TestAssets '1.65.0'
    }

    It 'lists only direct dependency names and hashes only version.md for beta' {
        & $metadataScript @params
        (Get-Content (Join-Path $output 'metadata.md') -Raw) |
            Should -BeExactly "dependencies:`n- Azure.Core`n- Azure.Storage.Blobs`n"
        $versionFile = Join-Path $output 'version.md'
        Get-Content -LiteralPath $versionFile -Raw | Should -BeExactly "name: `"Azure.Example`"`nversion: `"beta`"`n"
        $metadata = Get-Content (Join-Path $output 'api.metadata.yml')
        $metadata[0] | Should -BeExactly "apiHash: $((Get-FileHash $versionFile).Hash.ToLowerInvariant())"
        $metadata[1] | Should -BeExactly "packageVersion: '1.2.0-beta.1'"
        $metadata[2] | Should -BeExactly "packageRelativePath: 'sdk/example/Azure.Example'"
        Test-Path (Join-Path $output 'api.md') | Should -BeFalse
    }

    It 'includes all three content files but not dependency versions in the stable hash' {
        $params.PackageVersion = '1.2.0'
        $metadata = Join-Path $output 'api.metadata.yml'
        $dependencies = Join-Path $output 'metadata.md'
        & $metadataScript @params
        $initial = (Get-Content $metadata)[0]

        Set-TestAssets '1.66.0'
        Remove-Item -LiteralPath $dependencies
        & $metadataScript @params
        (Get-Content $metadata)[0] | Should -BeExactly $initial

        Set-TestAssets '1.66.0' -AddDirectDependency
        Remove-Item -LiteralPath $dependencies
        & $metadataScript @params
        $updated = (Get-Content $metadata)[0]
        $updated | Should -Not -BeExactly $initial

        Set-Content -LiteralPath (Join-Path $output 'api.cs') 'public class Changed {}'
        & $metadataScript @params -ApiListingCopied
        $changed = (Get-Content $metadata)[0]
        $changed | Should -Not -BeExactly $updated

        $params.PackageVersion = '1.2.1'
        Remove-Item -LiteralPath (Join-Path $output 'version.md')
        & $metadataScript @params
        (Get-Content $metadata)[0] | Should -Not -BeExactly $changed
    }

    It 'excludes private project references without dropping public ones' {
        $data = Get-Content -LiteralPath $assets -Raw | ConvertFrom-Json -AsHashtable
        $restore = $data.project.restore
        $restore['projectPath'] = Join-Path $root 'Example.csproj'
        $references = $restore.frameworks['net10.0'].projectReferences
        $library = 'Azure.Public/1.0.0'
        $publicPath = Join-Path $root 'Public.csproj'
        $references[$publicPath] = @{ projectPath = $publicPath }
        $data['libraries'] = @{ $library = @{ msbuildProject = 'Public.csproj' } }
        $data.targets['net10.0'][$library] = @{ type = 'project' }
        $data | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $assets

        $params.PackageVersion = '1.2.0'
        & $metadataScript @params
        $yamlPath = Join-Path $output 'api.metadata.yml'
        $initialHash = (Get-Content -LiteralPath $yamlPath)[0]

        $privatePath = Join-Path $root 'Private.csproj'
        $references[$privatePath] = @{ projectPath = $privatePath; privateAssets = 'all' }
        $data.libraries['Azure.Private/1.0.0'] = @{ msbuildProject = 'Private.csproj' }
        $data.targets['net10.0']['Azure.Private/1.0.0'] = @{ type = 'project' }
        $data | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath $assets

        Remove-Item -LiteralPath (Join-Path $output 'metadata.md')
        & $metadataScript @params
        Get-Content -LiteralPath (Join-Path $output 'metadata.md') -Raw |
            Should -BeExactly "dependencies:`n- Azure.Core`n- Azure.Public`n- Azure.Storage.Blobs`n"
        (Get-Content -LiteralPath $yamlPath)[0] | Should -BeExactly $initialHash
    }
}
