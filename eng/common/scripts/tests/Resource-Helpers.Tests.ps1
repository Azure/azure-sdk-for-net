Describe "Remove-WormStorageAccounts" {
    BeforeAll {
        $helperPath = Join-Path $PSScriptRoot "..\Helpers\Resource-Helpers.ps1"
        $tokens = $null
        $parseErrors = $null
        $ast = [System.Management.Automation.Language.Parser]::ParseFile(
            $helperPath,
            [ref]$tokens,
            [ref]$parseErrors
        )
        $functionAst = $ast.Find({
            param($node)
            $node -is [System.Management.Automation.Language.FunctionDefinitionAst] -and
                $node.Name -eq "Remove-WormStorageAccounts"
        }, $true)
        Invoke-Expression $functionAst.Extent.Text

        function Get-AzResourceGroup {}
        function Get-AzStorageAccount([string]$ResourceGroupName) {}
        function RemoveStorageAccount([object]$Account) {}
    }

    BeforeEach {
        Mock Get-AzResourceGroup {
            @(
                [pscustomobject]@{ ResourceGroupName = "rg-test"; ProvisioningState = "Succeeded" }
                [pscustomobject]@{ ResourceGroupName = "rg-test-extra"; ProvisioningState = "Succeeded" }
            )
        }
        Mock Get-AzStorageAccount {
            [pscustomobject]@{ Name = "storage" }
        }
        Mock RemoveStorageAccount {}
    }

    It "matches only the named resource group when exact matching is requested" {
        Remove-WormStorageAccounts -GroupPrefix "rg-test" -ExactMatch

        Should -Invoke Get-AzStorageAccount -Times 1 -Exactly -ParameterFilter {
            $ResourceGroupName -eq "rg-test"
        }
        Should -Invoke Get-AzStorageAccount -Times 0 -Exactly -ParameterFilter {
            $ResourceGroupName -eq "rg-test-extra"
        }
        Should -Invoke RemoveStorageAccount -Times 1 -Exactly
    }

    It "retains prefix matching by default" {
        Remove-WormStorageAccounts -GroupPrefix "rg-test"

        Should -Invoke Get-AzStorageAccount -Times 1 -Exactly -ParameterFilter {
            $ResourceGroupName -eq "rg-test"
        }
        Should -Invoke Get-AzStorageAccount -Times 1 -Exactly -ParameterFilter {
            $ResourceGroupName -eq "rg-test-extra"
        }
        Should -Invoke RemoveStorageAccount -Times 2 -Exactly
    }

    It "continues to later matching groups when an earlier group is empty" {
        Mock Get-AzResourceGroup {
            @(
                [pscustomobject]@{ ResourceGroupName = "rg-test-empty"; ProvisioningState = "Succeeded" }
                [pscustomobject]@{ ResourceGroupName = "rg-test-later"; ProvisioningState = "Succeeded" }
            )
        }
        Mock Get-AzStorageAccount {
            if ($ResourceGroupName -ne "rg-test-empty") {
                [pscustomobject]@{ Name = "storage" }
            }
        }

        Remove-WormStorageAccounts -GroupPrefix "rg-test"

        Should -Invoke Get-AzStorageAccount -Times 1 -Exactly -ParameterFilter {
            $ResourceGroupName -eq "rg-test-later"
        }
        Should -Invoke RemoveStorageAccount -Times 1 -Exactly
    }
}
