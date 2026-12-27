#Requires -Version 7.0
<#
Run with PowerShell 7, Git, and Node.js:
Invoke-Pester eng/scripts/tests/TypeSpec-Emitter-PullRequest.Tests.ps1
#>

. (Join-Path $PSScriptRoot ".." ".." "common" "scripts" "Helpers" PSModule-Helpers.ps1)
Install-ModuleIfNotInstalled "Pester" "5.3.3" | Import-Module
# Match the other eng/scripts suites to avoid conflicting YAML module versions in one session.
Install-ModuleIfNotInstalled "powershell-yaml" "0.4.1" | Import-Module

Set-StrictMode -Version 3

BeforeDiscovery {
    $titleCases = foreach ($emitter in @(
        "azure-typespec/http-client-csharp",
        "azure-typespec/http-client-csharp-mgmt",
        "azure-typespec/http-client-csharp-provisioning"
    )) {
        foreach ($prerelease in @($true, $false)) {
            foreach ($result in @("Succeeded", "SucceededWithIssues", "Failed", "Canceled", "Skipped")) {
                foreach ($reason in @("Manual", "IndividualCI", "Schedule")) {
                    $version = if ($prerelease) { "1.0.0-alpha.20260911.1" } else { "1.0.0" }
                    $versionDescription = if ($prerelease) { "prerelease $version" } else { $version }
                    $title = "Update $emitter version to $versionDescription"
                    if ($result -ne "Succeeded") { $title = "Failed: $title" }
                    if ($reason -eq "Schedule") { $title = "Scheduled code regeneration test" }
                    if ($reason -eq "Manual") { $title = "[Preview] $title" }
                    @{
                        Emitter = $emitter
                        Prerelease = $prerelease
                        Version = $version
                        Result = $result
                        Reason = $reason
                        ExpectedTitle = $title
                        ExpectedDraft = $reason -ne "IndividualCI" -or $result -ne "Succeeded"
                    }
                }
            }
        }
    }

    $otherReasonCases = foreach ($reason in @(
        "BatchedCI", "PullRequest", "BuildCompletion", "ResourceTrigger", "ValidateShelveset", "CheckInShelveset"
    )) {
        foreach ($result in @("Succeeded", "Failed")) {
            @{
                Reason = $reason
                Result = $result
                ExpectedPrefix = if ($result -eq "Succeeded") { "" } else { "Failed: " }
            }
        }
    }

    $sourceCases = foreach ($source in @(
        @{ Ref = "refs/heads/main"; Trigger = "branch: [main](https://github.com/Azure/azure-sdk-for-net/tree/refs/heads/main)" },
        @{ Ref = "refs/heads/feature/test"; Trigger = "branch: [feature/test](https://github.com/Azure/azure-sdk-for-net/tree/refs/heads/feature/test)" },
        @{ Ref = "refs/tags/v1.0.0"; Trigger = "tag: [v1.0.0](https://github.com/Azure/azure-sdk-for-net/tree/refs/tags/v1.0.0)" },
        @{ Ref = "refs/pull/123/head"; Trigger = "pull request: https://github.com/Azure/azure-sdk-for-net/pull/123" },
        @{ Ref = "refs/pull/123/merge"; Trigger = "pull request: https://github.com/Azure/azure-sdk-for-net/pull/123" },
        @{ Ref = "custom-ref"; Trigger = "[custom-ref](https://github.com/Azure/azure-sdk-for-net/tree/custom-ref)" }
    )) {
        foreach ($reason in @("Manual", "IndividualCI")) {
            foreach ($result in @("Succeeded", "Failed")) {
                @{
                    SourceBranch = $source.Ref
                    ExpectedTrigger = $source.Trigger
                    Reason = $reason
                    Result = $result
                    ExpectedDraft = $reason -ne "IndividualCI" -or $result -ne "Succeeded" -or $source.Ref -ne "refs/heads/main"
                    ExpectedPrefix = "$(if ($reason -eq 'Manual') { '[Preview] ' })$(if ($result -ne 'Succeeded') { 'Failed: ' })"
                }
            }
        }
    }
}

BeforeAll {
    $repoRoot = Join-Path $PSScriptRoot ".." ".." ".."

    function Find-PipelineNode($Node, [string]$PropertyName, [string]$PropertyValue) {
        if ($Node -is [System.Collections.IDictionary]) {
            if ($Node[$PropertyName] -eq $PropertyValue) {
                $Node
            }
            foreach ($child in $Node.Values) {
                Find-PipelineNode $child $PropertyName $PropertyValue
            }
        } elseif ($Node -is [System.Collections.IEnumerable] -and $Node -isnot [string]) {
            foreach ($child in $Node) {
                Find-PipelineNode $child $PropertyName $PropertyValue
            }
        }
    }

    $pipeline = Get-Content (Join-Path $repoRoot "eng" "pipelines" "templates" "archetype-typespec-emitter.yml") -Raw | ConvertFrom-Yaml
    $titleSteps = @(Find-PipelineNode $pipeline "displayName" "Get PR title and body")
    $titleSteps.Count | Should -Be 1
    $titleScript = $titleSteps[0].pwsh

    function Invoke-TitleStep(
        [string]$Reason = "Manual",
        [string]$Result = "Succeeded",
        [string]$SourceBranch = "refs/heads/main",
        [string]$EmitterIdentifier = "-azure-typespec/http-client-csharp-mgmt",
        [bool]$Prerelease = $true,
        [string]$Version = "1.0.0-alpha.20260911.1"
    ) {
        $macros = @{
            '$(generateJobResult)' = $Result
            '$(emitterVersion)' = $Version
            '$(emitterIdentifier)' = $EmitterIdentifier
            '$(System.CollectionUri)' = "https://dev.azure.com/azure-sdk"
            '$(System.TeamProject)' = "internal"
            '$(Build.DefinitionName)' = "branded emitter"
            '$(Build.Repository.Uri)' = "https://github.com/Azure/azure-sdk-for-net"
            '$(Build.Repository.Name)' = "Azure/azure-sdk-for-net"
            '$(Build.SourceBranch)' = $SourceBranch
            '$(Build.Reason)' = $Reason
            '$(Build.BuildId)' = "12345"
            '$(Build.BuildNumber)' = "20260911.1"
            '${{ parameters.BuildPrereleaseVersion }}' = $Prerelease.ToString()
        }
        $script = $titleScript
        foreach ($macro in $macros.GetEnumerator()) {
            $script = $script.Replace($macro.Key, $macro.Value)
        }

        $variables = @{}
        & ([scriptblock]::Create($script)) 6>&1 | ForEach-Object {
            if ("$_" -match '^##vso\[task\.setvariable variable=([^\]]+)\](.*)$') {
                $variables.Add($Matches[1], $Matches[2])
            }
        }
        $variables.Count | Should -Be 6
        $variables.RepoOwner | Should -BeExactly "Azure"
        $variables.RepoName | Should -BeExactly "azure-sdk-for-net"
        return $variables
    }
}

Describe "TypeSpec emitter regeneration checkout" -Tag "UnitTest" {
    It "preserves the full TypeSpec matrix without checking out unrelated SDK sources" {
        $initialize = @(Find-PipelineNode $pipeline "job" "Initialize")
        $initialize.Count | Should -Be 1
        $checkout = $initialize[0].steps | Where-Object { $_ -is [System.Collections.IDictionary] -and $_["checkout"] -eq "self" }
        $patterns = $checkout['${{ if eq(parameters.OnlyGenerateTypespec, true) }}'].sparseCheckoutPatterns
        $mgmtCi = Get-Content (Join-Path $repoRoot "eng" "packages" "http-client-csharp-mgmt" "ci.yml") -Raw | ConvertFrom-Yaml
        $callerPaths = $mgmtCi.extends.parameters.SparseCheckoutPaths
        $patterns = $patterns.Replace('${{ join('' '', parameters.SparseCheckoutPaths) }}', ($callerPaths -join ' '))

        $fixture = Join-Path $TestDrive "regeneration"
        $requiredFiles = @(
            "global.json"
            ".config/guardian/.gdnbaselines"
            "sdk/first/Azure.First/tsp-location.yaml"
            "sdk/second/Azure.Second/tsp-location.yaml"
            "sdk/core/Azure.Core/src/Shared/ClientDiagnostics.cs"
        )
        $excludedFiles = @(
            "sdk/first/Azure.First/src/Client.cs"
            "sdk/legacy/Azure.Legacy/src/autorest.md"
            "sdk/core/Azure.Core/src/Azure.Core.csproj"
            "doc/dev/Building.md"
        )
        foreach ($file in $requiredFiles + $excludedFiles) {
            $path = Join-Path $fixture $file
            New-Item -ItemType Directory -Force (Split-Path $path) | Out-Null
            Set-Content -LiteralPath $path -Value "fixture"
        }
        $commonDir = Join-Path $fixture "eng" "common"
        $scriptsDir = Join-Path $fixture "eng" "scripts"
        New-Item -ItemType Directory -Force $commonDir, (Join-Path $scriptsDir "docs") | Out-Null
        Copy-Item (Join-Path $repoRoot "eng" "common" "scripts") $commonDir -Recurse
        Copy-Item (Join-Path $repoRoot "eng" "scripts" "Language-Settings.ps1"), (Join-Path $repoRoot "eng" "scripts" "ProjectScopedEngFiles.ps1") $scriptsDir
        Copy-Item (Join-Path $repoRoot "eng" "scripts" "docs" "Docs-ToC.ps1") (Join-Path $scriptsDir "docs")

        function Invoke-FixtureGit([string[]]$Arguments) {
            $output = git -C $fixture @Arguments 2>&1
            if ($LASTEXITCODE -ne 0) { throw "git $($Arguments -join ' ') failed: $output" }
        }

        function Get-FixturePackages([string]$OutputName) {
            $ErrorActionPreference = "Stop"
            $outputDir = Join-Path $TestDrive $OutputName
            & (Join-Path $commonDir "scripts" "New-RegenerateMatrix.ps1") -OutputDirectory $outputDir `
                -OutputVariableName matrix -OnlyTypespec true -JobCount 2 -MinimumPerJob 1 | Out-Null
            Get-ChildItem $outputDir -Filter "*.json" | ForEach-Object {
                Get-Content $_.FullName -Raw | ConvertFrom-Json
            } | Sort-Object
        }

        Invoke-FixtureGit @("init", "--quiet")
        Invoke-FixtureGit @("add", "--all")
        Invoke-FixtureGit @("-c", "user.name=Test", "-c", "user.email=test@example.com", "-c", "commit.gpgsign=false", "commit", "--quiet", "-m", "Fixture")
        $full = @(Get-FixturePackages "full-matrix")
        ($full -join ",") | Should -BeExactly "first/Azure.First,second/Azure.Second"

        $patterns.Trim() -split '\s+' | git -C $fixture sparse-checkout set --no-cone --stdin
        if ($LASTEXITCODE -ne 0) { throw "git sparse-checkout set failed with exit code $LASTEXITCODE" }
        foreach ($file in $requiredFiles) {
            Test-Path -LiteralPath (Join-Path $fixture $file) | Should -BeTrue -Because "$file is needed by regeneration"
        }
        foreach ($file in $excludedFiles) {
            Test-Path -LiteralPath (Join-Path $fixture $file) | Should -BeFalse -Because "$file is not needed to create the matrix"
        }
        $sparse = @(Get-FixturePackages "sparse-matrix")
        ($sparse -join ",") | Should -BeExactly ($full -join ",")
    }
}

Describe "TypeSpec emitter regeneration commits" -Tag "UnitTest" {
    It "uses the expected commit message for <Job>" -ForEach @(
        @{ Job = "Initialize"; ExpectedMessage = 'Regenerate repository SDK with TypeSpec build $(Build.BuildNumber) [skip ci]' },
        @{ Job = "Generate"; ExpectedMessage = 'Update SDK code $(JobKey)' }
    ) {
        $jobs = @(Find-PipelineNode $pipeline "job" $Job)
        $jobs.Count | Should -Be 1
        $pushSteps = @(Find-PipelineNode $jobs[0] "template" "/eng/common/pipelines/templates/steps/git-push-changes.yml")
        $pushSteps.Count | Should -Be 1

        if ($Job -eq 'Initialize') {
            $pushSteps[0].parameters['${{ else }}'].CommitMsg | Should -BeExactly $ExpectedMessage
            $pushSteps[0].parameters['${{ if eq(parameters.EmitterPackagePath, ''eng/packages/http-client-csharp'') }}'].CommitMsg | Should -BeExactly 'Regenerate repository SDK with TypeSpec build $(Build.BuildNumber)'
        } else {
            $pushSteps[0].parameters.CommitMsg | Should -BeExactly $ExpectedMessage
        }
        $pushSteps[0].parameters.BaseRepoBranch | Should -BeExactly '$(branchName)'
    }

    It "runs <Job> after <Dependency>" -ForEach @(
        @{ Job = "Generate"; Dependency = "Initialize" },
        @{ Job = "Create_PR"; Dependency = "Generate" }
    ) {
        $jobs = @(Find-PipelineNode $pipeline "job" $Job)
        $jobs.Count | Should -Be 1

        @($jobs[0].dependsOn) | Should -Contain $Dependency
    }
}

Describe "TypeSpec emitter regeneration PR metadata" -Tag "UnitTest" {
    It "preserves metadata for <Reason>, <Emitter>, <Version>, <Result>" -ForEach $titleCases {
        $actual = Invoke-TitleStep -Reason $Reason -Result $Result -EmitterIdentifier "-$Emitter" -Prerelease $Prerelease -Version $Version

        $actual.PullRequestTitle | Should -BeExactly $ExpectedTitle
        $actual.OpenAsDraft | Should -BeExactly $ExpectedDraft.ToString()
        $actual.PRLabels | Should -BeExactly $(if ($ExpectedDraft) { "Do Not Merge" } else { "" })
    }

    It "does not mark other automatic reasons as previews: <Reason>, <Result>" -ForEach $otherReasonCases {
        $actual = Invoke-TitleStep -Reason $Reason -Result $Result

        $actual.PullRequestTitle | Should -BeExactly "${ExpectedPrefix}Update azure-typespec/http-client-csharp-mgmt version to prerelease 1.0.0-alpha.20260911.1"
        $actual.OpenAsDraft | Should -BeExactly "True"
        $actual.PRLabels | Should -BeExactly "Do Not Merge"
    }

    It "preserves title, body and draft policy for <Reason>, <SourceBranch>, <Result>" -ForEach $sourceCases {
        $actual = Invoke-TitleStep -Reason $Reason -Result $Result -SourceBranch $SourceBranch

        $actual.PullRequestTitle | Should -BeExactly "${ExpectedPrefix}Update azure-typespec/http-client-csharp-mgmt version to prerelease 1.0.0-alpha.20260911.1"
        $actual.PullRequestBody | Should -BeExactly "Generated by branded emitter build [20260911.1](https://dev.azure.com/azure-sdk/internal/_build/results?buildId=12345)<br/>Triggered from $ExpectedTrigger"
        $actual.OpenAsDraft | Should -BeExactly $ExpectedDraft.ToString()
        $actual.PRLabels | Should -BeExactly $(if ($ExpectedDraft) { "Do Not Merge" } else { "" })
    }

    It "preserves emitter-name normalization for '<Identifier>'" -ForEach @(
        @{ Identifier = ""; ExpectedName = "TypeSpec emitter" },
        @{ Identifier = " "; ExpectedName = "TypeSpec emitter" },
        @{ Identifier = "azure-typespec/http-client-csharp"; ExpectedName = "azure-typespec/http-client-csharp" },
        @{ Identifier = "--azure-typespec/http-client-csharp"; ExpectedName = "azure-typespec/http-client-csharp" }
    ) {
        $actual = Invoke-TitleStep -EmitterIdentifier $Identifier

        $actual.PullRequestTitle | Should -BeExactly "[Preview] Update $ExpectedName version to prerelease 1.0.0-alpha.20260911.1"
    }
}

Describe "Stale generator upgrade workflow compatibility" -Tag "UnitTest" {
    It "cleans up automatic titles while excluding previews and legacy skip-ci titles" {
        $workflow = Get-Content (Join-Path $repoRoot ".github" "workflows" "close-stale-generator-upgrade-prs.yml") -Raw | ConvertFrom-Yaml
        $steps = @($workflow.jobs.'close-stale-prs'.steps | Where-Object name -eq "Find and close stale generator upgrade PRs")
        $steps.Count | Should -Be 1
        $pulls = @()
        $expectedStaleNumbers = @()
        foreach ($emitter in @("http-client-csharp", "http-client-csharp-mgmt", "http-client-csharp-provisioning")) {
            foreach ($result in @("Succeeded", "SucceededWithIssues", "Failed", "Canceled", "Skipped")) {
                foreach ($reason in @("Manual", "IndividualCI", "Schedule")) {
                    $metadata = Invoke-TitleStep -Reason $reason -Result $result -EmitterIdentifier "-azure-typespec/$emitter"
                    $number = $pulls.Count + 1
                    $pulls += @{ number = $number; title = $metadata.PullRequestTitle; user = @{ login = "azure-sdk-automation[bot]" } }
                    if ($reason -eq "IndividualCI") {
                        $expectedStaleNumbers += $number
                        # Older [skip ci] titles remain outside the workflow's existing matching rules.
                        $number = $pulls.Count + 1
                        $legacyTitle = "[skip ci] $($metadata.PullRequestTitle)"
                        $pulls += @{ number = $number; title = $legacyTitle; user = @{ login = "azure-sdk-automation[bot]" } }
                    }
                }
            }
        }

        foreach ($title in @(
            'Update management generator branded dependency to 1.0.0-alpha.20260911.1',
            'Failed: Update management generator branded dependency to 1.0.0-alpha.20260911.1',
            'Update management generator branded dependency to 1.0.0-alpha.20260912.1',
            'Update management generator branded dependency to 1.0.0-alpha.20260914.1',
            '[Preview] Update management generator branded dependency to 1.0.0-alpha.20260911.1'
        )) {
            $number = $pulls.Count + 1
            # Management dependency PRs are excluded: the close API cannot
            # atomically guard against a maintainer changing the PR head.
            $pulls += @{ number = $number; title = $title; user = @{ login = 'azure-sdk-automation[bot]' }; head = @{ sha = 'normal' } }
        }
        # A maintainer can repair an older failed draft without changing its title.
        $pulls += @{ number = $pulls.Count + 1; title = 'Failed: Update management generator branded dependency to 1.0.0-alpha.20260911.1'; user = @{ login = 'azure-sdk-automation[bot]' }; head = @{ sha = 'repaired' } }
        $pulls += @{ number = $pulls.Count + 1; title = 'Update management generator branded dependency to 1.0.0-alpha.20260911.1'; user = @{ login = 'azure-sdk-automation[bot]' } }

        # Execute the complete checked-in github-script, with only local API fixtures and dry-run enabled.
        $harness = @'
const { readFileSync } = require("node:fs");
const { runInNewContext } = require("node:vm");
const input = JSON.parse(readFileSync(0, "utf8"));
const staleNumbers = [];
const listPulls = () => {};
const github = {
  rest: {
    pulls: { list: listPulls },
    repos: {
      getContent: async ({ path, ref }) => {
        const headVersion = ref === "repaired" ? "1.0.0-alpha.20260915.1" : "1.0.0-alpha.20260911.1";
        const isMain = ref === "main";
        const content = path.endsWith(".props")
          ? `<Project><UnbrandedGeneratorVersion>${input.currentVersion}</UnbrandedGeneratorVersion><AzureGeneratorVersion>${isMain ? input.azureGeneratorVersion : headVersion}</AzureGeneratorVersion></Project>`
          : path === "eng/packages/http-client-csharp-mgmt/package.json"
            ? JSON.stringify({ dependencies: { "@azure-typespec/http-client-csharp": isMain ? input.managementDependencyVersion : headVersion } })
          : JSON.stringify({
              dependencies: Object.fromEntries(
                ["http-client-csharp", "http-client-csharp-mgmt", "http-client-csharp-provisioning"]
                  .map((name) => [`@azure-typespec/${name}`, input.currentVersion]),
              ),
            });
        return { data: { type: "file", content: Buffer.from(content).toString("base64") } };
      },
    },
  },
  paginate: async (method) => {
    if (method !== listPulls) throw new Error("Unexpected API request");
    return input.pulls;
  },
};
const core = {
  warning: () => {},
  info: (message) => {
    const match = message.match(/^\[dry run\] Would close #(\d+):/);
    if (match) staleNumbers.push(Number(match[1]));
  },
  summary: { addHeading: () => {}, addRaw: () => {}, write: async () => {} },
};
runInNewContext(`(async () => {${input.script}})()`, {
  github, core, Buffer,
  context: { repo: { owner: "Azure", repo: "azure-sdk-for-net" }, payload: { repository: { default_branch: "main" } } },
  process: { env: { DRY_RUN: "true" } },
}).then(() => console.log(JSON.stringify(staleNumbers)))
  .catch((error) => { console.error(error); process.exitCode = 1; });
'@
        $inputJson = @{
            script = $steps[0].with.script
            pulls = $pulls
            currentVersion = "1.0.0-alpha.20260912.1"
            managementDependencyVersion = "1.0.0-alpha.20260910.1"
            azureGeneratorVersion = "1.0.0-alpha.20260913.1"
        } | ConvertTo-Json -Depth 10 -Compress

        $output = $inputJson | & node -e $harness
        $LASTEXITCODE | Should -Be 0
        $staleNumbers = @($output | ConvertFrom-Json)
        $staleNumbers.Count | Should -Be 15
        $staleNumbers | Should -Be $expectedStaleNumbers

        # The management npm pin can also be ahead of the central NuGet pin.
        $fixture = $inputJson | ConvertFrom-Json
        $fixture.managementDependencyVersion = '1.0.0-alpha.20260913.1'
        $fixture.azureGeneratorVersion = '1.0.0-alpha.20260910.1'
        $output = ($fixture | ConvertTo-Json -Depth 10 -Compress) | & node -e $harness
        $LASTEXITCODE | Should -Be 0
        @($output | ConvertFrom-Json) | Should -Be $expectedStaleNumbers
    }
}
