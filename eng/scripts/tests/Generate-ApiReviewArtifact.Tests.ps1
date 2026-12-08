# Copyright (c) Microsoft Corporation. All rights reserved.
# Licensed under the MIT License.

BeforeAll {
    $scriptPath = Join-Path $PSScriptRoot '..' 'Generate-ApiReviewArtifact.ps1'
}

Describe 'Generate-ApiReviewArtifact' -Tag 'UnitTest' {
    BeforeEach {
        $root = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $package = 'Azure.Example'
        $api = New-Item -ItemType Directory -Path (Join-Path $root 'sdk' 'example' $package 'api') -Force
        $src = New-Item -ItemType Directory -Path (Join-Path $root 'sdk' 'example' $package 'src') -Force
        $assets = Join-Path $src.FullName 'project.assets.json'
        $output = Join-Path $root 'review'
        $packageVersion = '1.2.0-beta.1'
        $params = @{ RepositoryRoot = $root; PackageName = $package; OutputDirectory = $output; Kind = 'base' }
        Set-Content -Path (Join-Path $src.FullName "$package.csproj") '<Project />'
        Set-Content -Path (Join-Path $api.FullName "$package.net9.0.cs") 'public class Nine {}'
        Set-Content -Path (Join-Path $api.FullName "$package.net10.0.cs") 'public class Ten {}'
        Set-Content -Path (Join-Path $api.FullName "$package.netstandard2.0.cs") 'public class Standard {}'

        Mock dotnet {
            $global:LASTEXITCODE = 0
            if ($args[0] -eq 'msbuild') {
                @{ Properties = @{ ProjectAssetsFile = $assets; Version = $packageVersion } } |
                    ConvertTo-Json -Compress
            }
        }
        function Set-TestAssets([string]$version) {
            @{
                project = @{
                    frameworks = @{
                        'net10.0' = @{ dependencies = @{
                            'Azure.Core' = @{}
                            'Azure.Storage.Blobs' = @{}
                            'Build.Tool' = @{ suppressParent = 'All' }
                        } }
                    }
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

    It 'reconstructs a legacy beta bundle with its highest listing and direct dependencies' {
        & $scriptPath @params

        Get-Content -LiteralPath (Join-Path $output 'api.cs') -Raw |
            Should -BeExactly "public class Ten {}`n"
        (Get-Content (Join-Path $output 'metadata.md') -Raw) |
            Should -BeExactly "dependencies:`n- Azure.Core: `"1.65.0`"`n- Azure.Storage.Blobs: `"12.26.0`"`n"
        $versionFile = Join-Path $output 'version.md'
        Get-Content -LiteralPath $versionFile -Raw | Should -BeExactly "name: `"Azure.Example`"`nversion: `"beta`"`n"
        $metadata = Get-Content (Join-Path $output 'api.metadata.yml')
        $metadata[0] | Should -BeExactly "apiHash: $((Get-FileHash $versionFile).Hash.ToLowerInvariant())"
        $metadata[1] | Should -BeExactly "packageVersion: '1.2.0-beta.1'"
        $metadata[2] | Should -BeExactly "packageRelativePath: 'sdk/example/Azure.Example'"
        Test-Path (Join-Path $output 'api.md') | Should -BeFalse
    }

    It 'includes all three content files in the stable hash' {
        $packageVersion = '1.2.0'
        $metadata = Join-Path $output 'api.metadata.yml'
        & $scriptPath @params
        $initial = (Get-Content $metadata)[0]
        & $scriptPath @params
        (Get-Content $metadata)[0] | Should -BeExactly $initial

        Set-TestAssets '1.66.0'
        & $scriptPath @params
        $updated = (Get-Content $metadata)[0]
        $updated | Should -Not -BeExactly $initial

        Set-Content -Path (Join-Path $api.FullName "$package.net10.0.cs") 'public class Changed {}'
        & $scriptPath @params
        $changed = (Get-Content $metadata)[0]
        $changed | Should -Not -BeExactly $updated

        $packageVersion = '1.2.1'
        & $scriptPath @params
        (Get-Content $metadata)[0] | Should -Not -BeExactly $changed
    }

    It 'rejects an incomplete target and copies a complete target without invoking dotnet' {
        $params.Kind = 'target'
        { & $scriptPath @params } | Should -Throw '*Run Export-API.ps1*'
        foreach ($name in 'api.cs', 'metadata.md', 'version.md', 'api.metadata.yml') {
            [IO.File]::WriteAllText((Join-Path $api.FullName $name), $name)
        }
        & $scriptPath @params
        foreach ($name in 'api.cs', 'metadata.md', 'version.md', 'api.metadata.yml') {
            Get-Content -LiteralPath (Join-Path $output $name) -Raw | Should -BeExactly $name
        }
        Should -Invoke dotnet -Exactly -Times 0
    }
}
