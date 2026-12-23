Describe "Update-PullRequestInReleasePlan" {
    BeforeAll {
        . (Join-Path $PSScriptRoot ".." "Helpers" "DevOps-WorkItem-Helpers.ps1")
        $originalEmitter = [Environment]::GetEnvironmentVariable("TYPESPECEMITTER")
    }

    BeforeEach {
        [Environment]::SetEnvironmentVariable("TYPESPECEMITTER", $null)
        [Environment]::SetEnvironmentVariable("TypeSpecEmitter", $null)
        $script:CapturedFields = @()
        Mock UpdateWorkItem { $script:CapturedFields = @($fields); return @{ id = $id } }
        Mock Write-Host { }
    }

    AfterAll {
        [Environment]::SetEnvironmentVariable("TypeSpecEmitter", $null)
        [Environment]::SetEnvironmentVariable("TYPESPECEMITTER", $originalEmitter)
    }

    It "uses regular SDK fields when TypeSpecEmitter is not set" {
        Update-PullRequestInReleasePlan 123 "https://github.com/Azure/azure-sdk-for-net/pull/1" "open" "net"

        $script:CapturedFields | Should -Be @(
            '"SDKPullRequestForDotnet=https://github.com/Azure/azure-sdk-for-net/pull/1"',
            '"SDKPullRequestStatusForDotnet=open"',
            '"GenerationStatusForDotnet=Completed"'
        )
    }

    It "uses regular SDK fields for a non-provisioning emitter" {
        [Environment]::SetEnvironmentVariable("TYPESPECEMITTER", "@azure-typespec/http-client-csharp")

        Update-PullRequestInReleasePlan 123 "https://github.com/Azure/azure-sdk-for-net/pull/1" "open" "net"

        $script:CapturedFields | Should -Contain '"SDKPullRequestStatusForDotnet=open"'
    }

    It "uses provisioning fields for <Emitter>" -TestCases @(
        @{ Emitter = "@azure-typespec/http-client-csharp-provisioning"; Language = "net"; Suffix = "DotnetProvisioning" },
        @{ Emitter = "@azure-tools/typespec-ts-provisioning"; Language = "js"; Suffix = "JavaScriptProvisioning" }
    ) {
        param($Emitter, $Language, $Suffix)
        [Environment]::SetEnvironmentVariable("TYPESPECEMITTER", $Emitter)

        Update-PullRequestInReleasePlan 123 "https://github.com/Azure/sdk/pull/1" "open" $Language

        $script:CapturedFields | Should -Be @(
            "`"SDKPullRequestFor$Suffix=https://github.com/Azure/sdk/pull/1`"",
            "`"SDKPullRequestStatusFor$Suffix=open`"",
            "`"GenerationStatusFor$Suffix=Completed`""
        )
    }
}
