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
        Set-Content -Path (Join-Path $src.FullName "$package.csproj") '<Project />'
        Set-Content -Path (Join-Path $api.FullName "$package.net9.0.cs") 'public class Nine {}'
        Set-Content -Path (Join-Path $api.FullName "$package.net10.0.cs") 'public class Ten {}'
        Set-Content -Path (Join-Path $api.FullName "$package.netstandard2.0.cs") 'public class Standard {}'

        Mock dotnet {
            $global:LASTEXITCODE = 0
            if ($args[0] -eq 'msbuild') {
                @{ Properties = @{ ProjectAssetsFile = $assets; Version = '1.2.0-beta.1' } } |
                    ConvertTo-Json -Compress
            }
        }
        function Set-TestAssets([string]$version) {
            @{
                targets = @{
                    'net9.0' = @{ 'Azure.Core/0.0.1' = @{ type = 'package' } }
                    'net10.0' = @{
                        "Azure.Core/$version" = @{ type = 'package' }
                        'System.ClientModel/1.17.0' = @{ type = 'package' }
                        'Irrelevant.Dependency/2.0.0' = @{ type = 'package' }
                    }
                }
            } | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath $assets
        }
        Set-TestAssets '1.65.0'
    }

    It 'copies the highest modern API listing and reports only its resolved review dependencies' {
        & $scriptPath -RepositoryRoot $root -PackageName $package -OutputDirectory $output

        (Get-FileHash (Join-Path $output 'api.cs')).Hash |
            Should -Be (Get-FileHash (Join-Path $api.FullName "$package.net10.0.cs")).Hash
        (Get-Content (Join-Path $output 'api.dependencies.md') -Raw) |
            Should -BeExactly "Dependencies:`n`n- Azure.Core-1.65.0`n- System.ClientModel-1.17.0`n"
        $metadata = Get-Content (Join-Path $output 'api.metadata.yml')
        $metadata[0] | Should -Match '^apiHash: [a-f0-9]{64}$'
        $metadata[1] | Should -BeExactly "packageVersion: '1.2.0-beta.1'"
        $metadata[2] | Should -BeExactly "packageRelativePath: 'sdk/example/Azure.Example'"
        (Get-Item -LiteralPath (Join-Path $output 'api.md') -ErrorAction Stop).Length | Should -Be 0
    }

    It 'keeps the hash stable for the same bundle and changes it when either file changes' {
        $params = @{ RepositoryRoot = $root; PackageName = $package; OutputDirectory = $output }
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
        (Get-Content $metadata)[0] | Should -Not -BeExactly $updated
    }
}
