#Requires -Version 7.0
# Run with: Invoke-Pester eng/scripts/tests/Update-ProvisioningGeneratorDependency.Tests.ps1

. (Join-Path $PSScriptRoot '..' '..' 'common' 'scripts' 'Helpers' 'PSModule-Helpers.ps1')
Install-ModuleIfNotInstalled 'Pester' '5.3.3' | Import-Module

BeforeAll {
    $scriptPath = Join-Path $PSScriptRoot '..' 'provisioning-dependency' 'Update-ProvisioningGeneratorDependency.ps1'
    $pushScript = Join-Path $PSScriptRoot '..' 'provisioning-dependency' 'Push-ProvisioningDependencyBranch.ps1'
    # Windows resolves npm to npm.ps1; Pester otherwise mocks that script under
    # its suffixed name and the updater's extensionless npm call bypasses it.
    function npm { throw 'Unexpected real npm call in a mocked test.' }
}

Describe 'Provisioning generator dependency update' -Tag 'UnitTest' {
    BeforeEach {
        $caseRoot = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $repo = Join-Path $caseRoot 'repo'
        $prov = Join-Path $repo 'eng' 'packages' 'http-client-csharp-provisioning'
        $props = Join-Path $repo 'eng' 'centralpackagemanagement' 'Directory.Generation.Packages.props'
        New-Item -ItemType Directory -Force $prov, (Split-Path $props) | Out-Null
        Set-Content -Path $props -Value '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.20261117.1</AzureGeneratorVersion></PropertyGroup></Project>' -NoNewline
        Set-Content -Path (Join-Path $prov 'package.json') -Value '{"dependencies":{"@azure-typespec/http-client-csharp":"1.0.0-alpha.20261023.4","@azure-typespec/http-client-csharp-mgmt":"1.0.0-alpha.20261024.1","@typespec/http-client-csharp":"1.0.0-alpha.20261023.3"}}' -NoNewline
        $published = Join-Path $caseRoot 'published-package.json'
        Set-Content -Path $published -Value '{"name":"@azure-typespec/http-client-csharp","version":"1.0.0-alpha.20261117.1","dependencies":{"@typespec/http-client-csharp":"1.0.0-alpha.20261116.2"}}' -NoNewline
        Mock npm { $global:LASTEXITCODE = 0 }
    }

    It 'updates branded and matching unbranded npm pins without modifying shared generation props' {
        $propsBefore = Get-Content $props -Raw
        & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261117.1'
        (Get-Content $props -Raw) | Should -BeExactly $propsBefore
        Should -Invoke npm -Times 1 -Exactly -ParameterFilter {
            $args -contains 'dependencies.@azure-typespec/http-client-csharp=1.0.0-alpha.20261117.1' -and
            $args -contains 'dependencies.@typespec/http-client-csharp=1.0.0-alpha.20261116.2'
        }
        Should -Invoke npm -Times 1 -Exactly -ParameterFilter { $args -contains 'install' }
    }

    It 'updates the actual package manifest using npm pkg set and preserves management dependency' {
        $npmExecutable = (Get-Command npm -CommandType Application | Select-Object -First 1).Source
        Mock npm {
            if ($args -contains 'install') { $global:LASTEXITCODE = 0 }
            else { & $npmExecutable @args; $global:LASTEXITCODE = $LASTEXITCODE }
        }
        & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261117.1'
        $manifest = Get-Content (Join-Path $prov 'package.json') -Raw | ConvertFrom-Json -AsHashtable
        $manifest.dependencies['@azure-typespec/http-client-csharp'] | Should -BeExactly '1.0.0-alpha.20261117.1'
        $manifest.dependencies['@typespec/http-client-csharp'] | Should -BeExactly '1.0.0-alpha.20261116.2'
        $manifest.dependencies['@azure-typespec/http-client-csharp-mgmt'] | Should -BeExactly '1.0.0-alpha.20261024.1'
    }

    It 'fails when the shared AzureGeneratorVersion pin does not match the requested version' {
        Set-Content -Path $props -Value '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.20261023.4</AzureGeneratorVersion></PropertyGroup></Project>' -NoNewline
        { & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261117.1' } | Should -Throw '*shared AzureGeneratorVersion*'
        Should -Invoke npm -Times 0 -Exactly
    }

    It 'does not downgrade when main already references a newer branded generator' {
        Set-Content -Path $props -Value '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.20261001.1</AzureGeneratorVersion></PropertyGroup></Project>' -NoNewline
        (Get-Content $published -Raw).Replace('20261117.1', '20261001.1') | Set-Content -Path $published -NoNewline
        & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261001.1'
        Should -Invoke npm -Times 0 -Exactly
    }

    It 'skips a release that is already installed' {
        Set-Content -Path $props -Value '<Project><PropertyGroup><AzureGeneratorVersion>1.0.0-alpha.20261023.4</AzureGeneratorVersion></PropertyGroup></Project>' -NoNewline
        $current = (Get-Content $published -Raw).Replace('20261117.1', '20261023.4').Replace('20261116.2', '20261023.3')
        Set-Content -Path $published -Value $current -NoNewline
        & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261023.4'
        Should -Invoke npm -Times 0 -Exactly
    }

    It 'rejects an unbranded dependency range instead of an exact version' {
        (Get-Content $published -Raw).Replace('20261116.2', '20261116.2 || ^2.0.0') | Set-Content -Path $published -NoNewline
        { & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261117.1' } | Should -Throw '*exact*'
        Should -Invoke npm -Times 0 -Exactly
    }

    It 'rejects a package artifact whose version does not match the published build' {
        { & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261117.2' } | Should -Throw '*does not match*'
        Should -Invoke npm -Times 0 -Exactly
    }

    It 'does not forward npm logging commands to the build agent' {
        Mock npm {
            if ($args -contains 'install') { Write-Host '##vso[task.setvariable variable=ProvisioningDependencyUpdateNeeded]false' }
            $global:LASTEXITCODE = 0
        }
        $output = & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261117.1' 6>&1 | Out-String
        $output | Should -Match 'variable=ProvisioningDependencyUpdateNeeded\]true'
        $output | Should -Not -Match '##vso\[task\.setvariable variable=ProvisioningDependencyUpdateNeeded\]false'
    }

    It 'fails if npm install fails' {
        Mock npm { if ($args -contains 'install') { $global:LASTEXITCODE = 1 } else { $global:LASTEXITCODE = 0 } }
        { & $scriptPath -RepoRoot $repo -PublishedPackageJson $published -Version '1.0.0-alpha.20261117.1' } | Should -Throw '*npm install*'
    }
}

Describe 'Provisioning dependency branch creation via GitHub API' -Tag 'UnitTest' {
    BeforeEach {
        $fixture = Join-Path $TestDrive ([guid]::NewGuid().ToString())
        $work = Join-Path $fixture 'work'
        New-Item -ItemType Directory -Force $work | Out-Null
        git init -b main $work 2>&1 | Out-Null
        Push-Location $work
        git config user.name test
        git config user.email test@example.com
        Set-Content -Path 'file.txt' -Value 'base' -NoNewline
        Set-Content -Path 'remove.txt' -Value 'old' -NoNewline
        git add file.txt remove.txt
        git commit -m 'base' 2>&1 | Out-Null
        $baseCommit = git rev-parse HEAD
    }
    AfterEach { Pop-Location }

    It 'does nothing when no staged changes exist' {
        Mock Invoke-RestMethod { throw 'Unexpected API call.' }
        $output = & $pushScript -RepoRoot $work -Branch 'typespec/update-provisioning-branded-123' -Version '1.0.0-alpha.20261117.1' -Failed:$false -AuthToken 'token' *>&1 | Out-String
        $output | Should -Match 'No staged update to push'
        $output | Should -Not -Match 'variable=HasChanges\]true'
        Should -Invoke Invoke-RestMethod -Times 0 -Exactly
    }

    It 'creates a new branch via GitHub Git Data API with modified, added, and deleted files' {
        Set-Content -Path 'file.txt' -Value 'update' -NoNewline
        Set-Content -Path 'generated.txt' -Value 'generated' -NoNewline
        Remove-Item -Path 'remove.txt'
        git add -A
        $expectedTree = git write-tree
        $fileSha = git rev-parse ':file.txt'
        $generatedSha = git rev-parse ':generated.txt'
        $publishedSha = '1111111111111111111111111111111111111111'
        $captured = @{}

        Mock Invoke-RestMethod {
            if ($Uri -like '*/git/blobs') {
                $payload = $Body | ConvertFrom-Json
                $decoded = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($payload.content))
                if ($decoded -eq 'update') { return [pscustomobject]@{ sha = $fileSha } }
                if ($decoded -eq 'generated') { return [pscustomobject]@{ sha = $generatedSha } }
                throw "Unexpected blob content: $decoded"
            }
            if ($Uri -like '*/git/trees') {
                $captured['treeBody'] = $Body
                return [pscustomobject]@{ sha = $expectedTree }
            }
            if ($Uri -like '*/git/commits') {
                $captured['commitBody'] = $Body | ConvertFrom-Json
                return [pscustomobject]@{ sha = $publishedSha }
            }
            if ($Uri -like '*/git/refs') {
                $captured['refBody'] = $Body | ConvertFrom-Json
                return [pscustomobject]@{ ref = $captured['refBody'].ref; object = [pscustomobject]@{ sha = $publishedSha } }
            }
            throw "Unexpected URI: $Uri"
        }

        $output = & $pushScript -RepoRoot $work -Branch 'typespec/update-provisioning-branded-123' -Version '1.0.0-alpha.20261117.1' -Failed:$false -AuthToken 'token' *>&1 | Out-String
        $output | Should -Match 'variable=HasChanges\]true'
        $output | Should -Match "variable=publishedCommit\]$publishedSha"
        $treePayload = $captured['treeBody'] | ConvertFrom-Json
        $treePayload.tree.Count | Should -Be 3
        ($treePayload.tree | Where-Object path -eq 'remove.txt').sha | Should -BeNullOrEmpty
        $captured['treeBody'] | Should -Match '"path":"remove\.txt"[^}]*"sha":null'
        $captured['commitBody'].message | Should -BeExactly 'Update provisioning generator branded dependency to 1.0.0-alpha.20261117.1'
        $captured['commitBody'].parents | Should -Be @($baseCommit)
        $captured['refBody'].ref | Should -BeExactly 'refs/heads/typespec/update-provisioning-branded-123'
        $captured['refBody'].sha | Should -BeExactly $publishedSha
    }

    It 'serializes a single staged file as a JSON array in tree creation' {
        Set-Content -Path 'file.txt' -Value 'single' -NoNewline
        git add file.txt
        $expectedTree = git write-tree
        $fileSha = git rev-parse ':file.txt'
        $publishedSha = '2222222222222222222222222222222222222222'
        $captured = @{}

        Mock Invoke-RestMethod {
            if ($Uri -like '*/git/blobs') { return [pscustomobject]@{ sha = $fileSha } }
            if ($Uri -like '*/git/trees') {
                $captured['treeBody'] = $Body
                return [pscustomobject]@{ sha = $expectedTree }
            }
            if ($Uri -like '*/git/commits') { return [pscustomobject]@{ sha = $publishedSha } }
            if ($Uri -like '*/git/refs') { return [pscustomobject]@{ ref = 'refs/heads/typespec/update-provisioning-branded-123'; object = [pscustomobject]@{ sha = $publishedSha } } }
            throw "Unexpected URI: $Uri"
        }

        $output = & $pushScript -RepoRoot $work -Branch 'typespec/update-provisioning-branded-123' -Version '1.0.0-alpha.20261117.1' -Failed:$false -AuthToken 'token' *>&1 | Out-String
        $output | Should -Match 'variable=HasChanges\]true'
        $captured['treeBody'] | Should -Match '"tree":\[\{'
    }

    It 'atomically preserves and reuses a competing branch with <Kind> status' -ForEach @(
        @{ Kind = 'successful'; Subject = 'Update provisioning generator branded dependency to 1.0.0-alpha.20261117.1'; ExpectedFailed = 'false' },
        @{ Kind = 'failed'; Subject = 'Failed: Update provisioning generator branded dependency to 1.0.0-alpha.20261117.1'; ExpectedFailed = 'true' },
        @{ Kind = 'maintainer-repaired'; Subject = 'Manual work'; ExpectedFailed = 'false' }
    ) {
        Set-Content -Path 'file.txt' -Value 'competing' -NoNewline
        git add file.txt
        $expectedTree = git write-tree
        $fileSha = git rev-parse ':file.txt'
        $localSha = '3333333333333333333333333333333333333333'
        $competingSha = '4444444444444444444444444444444444444444'

        Mock Invoke-RestMethod {
            if ($Uri -like '*/git/blobs') { return [pscustomobject]@{ sha = $fileSha } }
            if ($Uri -like '*/git/trees') { return [pscustomobject]@{ sha = $expectedTree } }
            if ($Uri -like '*/git/commits' -and $Method -eq 'Post') { return [pscustomobject]@{ sha = $localSha } }
            if ($Uri -like '*/git/refs' -and $Method -eq 'Post') { throw 'Reference already exists' }
            if ($Uri -like '*/git/ref/heads/typespec/update-provisioning-branded-123' -and $Method -eq 'Get') {
                return [pscustomobject]@{ ref = 'refs/heads/typespec/update-provisioning-branded-123'; object = [pscustomobject]@{ sha = $competingSha } }
            }
            if ($Uri -like "*/git/commits/$competingSha" -and $Method -eq 'Get') {
                return [pscustomobject]@{ sha = $competingSha; message = "$Subject`n`nBody" }
            }
            throw "Unexpected call: $Method $Uri"
        }

        $output = & $pushScript -RepoRoot $work -Branch 'typespec/update-provisioning-branded-123' -Version '1.0.0-alpha.20261117.1' -Failed:$false -AuthToken 'token' *>&1 | Out-String
        $output | Should -Match 'variable=HasChanges\]false'
        $output | Should -Match 'variable=ReuseExistingDependencyPR\]true'
        $output | Should -Match "variable=reusedCommit\]$competingSha"
        $output | Should -Match "variable=ProvisioningDependencyFailed\]$ExpectedFailed"
        (git status --porcelain) | Should -BeNullOrEmpty
    }

    It 'does not match a prefix-colliding branch when create-ref fails' {
        Set-Content -Path 'file.txt' -Value 'competing' -NoNewline
        git add file.txt
        $expectedTree = git write-tree
        $fileSha = git rev-parse ':file.txt'
        $localSha = '5555555555555555555555555555555555555555'

        Mock Invoke-RestMethod {
            if ($Uri -like '*/git/blobs') { return [pscustomobject]@{ sha = $fileSha } }
            if ($Uri -like '*/git/trees') { return [pscustomobject]@{ sha = $expectedTree } }
            if ($Uri -like '*/git/commits' -and $Method -eq 'Post') { return [pscustomobject]@{ sha = $localSha } }
            if ($Uri -like '*/git/refs' -and $Method -eq 'Post') { throw 'Validation failed' }
            if ($Uri -like '*/git/ref/heads/typespec/update-provisioning-branded-1.0.0-alpha.1' -and $Method -eq 'Get') {
                return @(
                    [pscustomobject]@{ ref = 'refs/heads/typespec/update-provisioning-branded-1.0.0-alpha.10'; object = [pscustomobject]@{ sha = '6666666666666666666666666666666666666666' } }
                )
            }
            throw "Unexpected call: $Method $Uri"
        }

        { & $pushScript -RepoRoot $work -Branch 'typespec/update-provisioning-branded-1.0.0-alpha.1' -Version '1.0.0-alpha.1' -Failed:$false -AuthToken 'token' } | Should -Throw '*Validation failed*'
    }

    It 'fails closed when the API returns a mismatched tree SHA' {
        Set-Content -Path 'file.txt' -Value 'update' -NoNewline
        git add file.txt
        $fileSha = git rev-parse ':file.txt'

        Mock Invoke-RestMethod {
            if ($Uri -like '*/git/blobs') { return [pscustomobject]@{ sha = $fileSha } }
            if ($Uri -like '*/git/trees') { return [pscustomobject]@{ sha = '0000000000000000000000000000000000000000' } }
            throw "Unexpected URI: $Uri"
        }

        { & $pushScript -RepoRoot $work -Branch 'typespec/update-provisioning-branded-123' -Version '1.0.0-alpha.20261117.1' -Failed:$false -AuthToken 'token' } | Should -Throw '*tree SHA*'
    }
}
