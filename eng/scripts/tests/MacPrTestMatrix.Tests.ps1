#Requires -Version 7.0
. (Join-Path $PSScriptRoot '..' '..' 'common' 'scripts' 'Helpers' 'PSModule-Helpers.ps1')
Install-ModuleIfNotInstalled 'Pester' '5.3.3' | Import-Module

Describe 'Mac PR test matrix' -Tag UnitTest {
  BeforeEach {
    $repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..' '..' '..')).Path
    $fixtureFolder = Join-Path $PSScriptRoot ('.mac-matrix-' + [guid]::NewGuid().ToString('N'))
    New-Item $fixtureFolder -ItemType Directory -Force | Out-Null
    Push-Location $repoRoot
    $inputFolder = Join-Path $TestDrive 'packages'
    $weights = Join-Path $TestDrive 'weights.json'
    $matrixFile = Join-Path $TestDrive 'matrix.json'
    Remove-Item $inputFolder, $weights -Recurse -Force -ErrorAction SilentlyContinue
    New-Item $inputFolder -ItemType Directory -Force | Out-Null
    $config = @{ Name = 'Default'; Path = 'eng/pipelines/templates/stages/platform-matrix.json'; Selection = 'sparse' }
    ConvertTo-Json -InputObject @($config) -Depth 10 | Set-Content $matrixFile
    $selector = Join-Path $PSScriptRoot '..' 'Select-MacTestPackages.ps1'
    $generator = Join-Path $PSScriptRoot '..' 'New-MacPrTestMatrix.ps1'
    $savedEnvironment = @{}
    foreach ($name in @('LINUXPOOL', 'WINDOWSPOOL', 'MACPOOL', 'LINUXVMIMAGE', 'WINDOWSVMIMAGE', 'MACVMIMAGE')) {
      $savedEnvironment[$name] = [Environment]::GetEnvironmentVariable($name)
    }
    $env:LINUXPOOL = 'azsdk-pool'; $env:WINDOWSPOOL = 'azsdk-pool'; $env:MACPOOL = 'Azure Pipelines'
    $env:LINUXVMIMAGE = 'ubuntu-24.04'; $env:WINDOWSVMIMAGE = 'windows-2022'; $env:MACVMIMAGE = 'macos-latest'
    function New-Package([string]$name, $configs = $null, [bool]$indirect = $false) {
      @{ ArtifactName = $name; IncludedForValidation = $indirect; CIParameters = @{ CIMatrixConfigs = $configs } } |
        ConvertTo-Json -Depth 20 | Set-Content (Join-Path $inputFolder "$name.json")
    }
    function Get-MacMatrix([string]$folder, [long]$seed = 0, [array]$filters = @(), [array]$replace = @()) {
      & $selector -PackageInfoFolder $inputFolder -OutputFolder $folder -WeightsFile $weights -DefaultMatrixFile $matrixFile `
        -SelectionSeed $seed -MatrixFilters $filters -MatrixReplace $replace
      & $generator -ManifestFile "$folder.manifest" -PRMatrixFile $matrixFile `
        -Filters ($filters + @('container=^$', 'SupportedClouds=^$|public', 'Pool=.*MacPool$')) `
        -Replace $replace -PackagesPerPRJob 1 -CI:$false | ConvertFrom-Json -AsHashtable
    }
    function Get-Assignments($matrix) {
      $assignments = @{}
      foreach ($job in $matrix.Values) {
        if (-not $job.ContainsKey('ProjectNames') -or -not $job.ContainsKey('TestTargetFramework')) { continue }
        foreach ($name in $job.ProjectNames -split ',') {
          if (-not $assignments.ContainsKey($name)) { $assignments[$name] = @() }
          $assignments[$name] += $job.TestTargetFramework
        }
      }
      return $assignments
    }
  }
  AfterEach {
    Pop-Location
    Remove-Item $fixtureFolder -Recurse -Force -ErrorAction SilentlyContinue
    foreach ($name in $savedEnvironment.Keys) { [Environment]::SetEnvironmentVariable($name, $savedEnvironment[$name]) }
  }

  It 'runs every direct package on exactly one applicable macOS framework, independent of weights and other packages' {
    foreach ($name in @('A', 'B', 'C', 'D', 'E', 'F')) { New-Package $name }
    New-Package 'Indirect' $null $true
    @{ A=100; B=99; C=98; D=97; E=70; F=40 } | ConvertTo-Json | Set-Content $weights
    $first = Get-Assignments (Get-MacMatrix (Join-Path $TestDrive 'first') 17)
    New-Package 'Another'
    @{ A=99; B=100; C=98; D=97; E=1; F=500; Another=300 } | ConvertTo-Json | Set-Content $weights
    $second = Get-Assignments (Get-MacMatrix (Join-Path $TestDrive 'second') 17)
    foreach ($name in @('A', 'B', 'C', 'D', 'E', 'F')) {
      $first[$name].Count | Should -Be 1
      $second[$name].Count | Should -Be 1
      $second[$name][0] | Should -Be $first[$name][0]
      $first[$name][0] | Should -BeIn @('net8.0', 'net9.0', 'net10.0')
    }
    $first.ContainsKey('Indirect') | Should -BeFalse
    $second['Another'].Count | Should -Be 1
  }

  It 'rotates a stable assignment between PR numbers and respects framework filters and replacements' {
    New-Package 'A'
    $assignments = @(foreach ($seed in 0..2) {
      (Get-Assignments (Get-MacMatrix (Join-Path $TestDrive "rotation-$seed") $seed))['A'][0]
    })
    @($assignments | Select-Object -Unique).Count | Should -Be 3
    $filtered = Get-Assignments (Get-MacMatrix (Join-Path $TestDrive 'filtered') 0 @('TestTargetFramework=^net9.0$'))
    $filtered['A'] | Should -Be @('net9.0')
    $replaced = Get-Assignments (Get-MacMatrix (Join-Path $TestDrive 'replaced') 0 @('TestTargetFramework=^net9.0$') @('TestTargetFramework=net9.0/net11.0'))
    $replaced['A'] | Should -Be @('net11.0')
  }

  It 'preserves all combinations for the assigned framework in a full matrix' {
    $config.Selection = 'all'
    ConvertTo-Json -InputObject @($config) -Depth 10 | Set-Content $matrixFile
    New-Package 'A'
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'full')
    $assignments = Get-Assignments $matrix
    $assignments['A'].Count | Should -Be 4
    @($assignments['A'] | Select-Object -Unique).Count | Should -Be 1
  }

  It 'preserves configs with disjoint framework sets rather than dropping a config' {
    $configs = @()
    foreach ($tfm in @('net8.0', 'net9.0')) {
      $data = Get-Content $config.Path -Raw | ConvertFrom-Json -AsHashtable
      foreach ($agent in @($data.matrix.Agent.Keys)) {
        if ($agent -like 'MacOS_*' -and $data.matrix.Agent[$agent].TestTargetFramework -ne $tfm) { $data.matrix.Agent.Remove($agent) }
      }
      $path = Join-Path $fixtureFolder "$tfm.json"
      ConvertTo-Json -InputObject $data -Depth 50 | Set-Content $path
      $configs += @{ Name = $tfm.Replace('.', ''); Path = [IO.Path]::GetRelativePath((Get-Location).Path, $path); Selection = 'sparse' }
    }
    New-Package 'A' $configs
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'disjoint')
    $assignments = Get-Assignments $matrix
    @($assignments['A'] | Sort-Object) | Should -Be @('net8.0', 'net9.0')
  }

  It 'preserves custom jobs without a framework' {
    $data = Get-Content $config.Path -Raw | ConvertFrom-Json -AsHashtable
    foreach ($agent in @($data.matrix.Agent.Keys)) {
      if ($agent -like 'MacOS_*') { $data.matrix.Agent[$agent].Remove('TestTargetFramework') }
    }
    $path = Join-Path $fixtureFolder 'without-tfm.json'
    ConvertTo-Json -InputObject $data -Depth 50 | Set-Content $path
    New-Package 'A' @(@{ Name = 'WithoutTfm'; Path = [IO.Path]::GetRelativePath((Get-Location).Path, $path); Selection = 'sparse' })
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'without-tfm')
    @($matrix.Values | Where-Object { $_.ProjectNames -eq 'A' -and -not $_.ContainsKey('TestTargetFramework') }).Count | Should -Be 3
  }

  It 'preserves non-batched jobs that explicitly supply ProjectNames' {
    $data = Get-Content $config.Path -Raw | ConvertFrom-Json -AsHashtable
    foreach ($agent in @($data.matrix.Agent.Keys)) {
      if ($agent -like 'MacOS_*') { $data.matrix.Agent[$agent]['ProjectNames'] = 'Explicit' }
    }
    $path = Join-Path $fixtureFolder 'explicit-projects.json'
    ConvertTo-Json -InputObject $data -Depth 50 | Set-Content $path
    $unbatched = @{ Name = 'Explicit'; Path = [IO.Path]::GetRelativePath((Get-Location).Path, $path); Selection = 'sparse'; PRBatching = $false }
    ConvertTo-Json -InputObject @($config, $unbatched) -Depth 10 | Set-Content $matrixFile
    New-Package 'A'
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'explicit-projects')
    @($matrix.Values | Where-Object { $_.ProjectNames -eq 'Explicit' }).Count | Should -Be 3
  }

  It 'honors case-variant non-batched config keys' {
    $data = Get-Content $config.Path -Raw | ConvertFrom-Json -AsHashtable
    foreach ($agent in @($data.matrix.Agent.Keys)) {
      if ($agent -like 'MacOS_*') { $data.matrix.Agent[$agent]['ProjectNames'] = 'Explicit' }
    }
    $path = Join-Path $fixtureFolder 'lowercase-config.json'
    ConvertTo-Json -InputObject $data -Depth 50 | Set-Content $path
    $unbatched = @{ Name = 'Explicit'; Path = [IO.Path]::GetRelativePath((Get-Location).Path, $path); Selection = 'sparse'; prbatching = $false }
    ConvertTo-Json -InputObject @($config, $unbatched) -Depth 10 | Set-Content $matrixFile
    New-Package 'A'
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'lowercase-config')
    @($matrix.Values | Where-Object { $_.ProjectNames -eq 'Explicit' }).Count | Should -Be 3
  }

  It 'honors case-variant package metadata and matrix config keys' {
    $custom = @{ name = 'CaseConfig'; path = $config.Path; selection = 'sparse' }
    @{ artifactname = 'A'; includedforvalidation = $false; ciparameters = @{ cimatrixconfigs = @($custom) } } |
      ConvertTo-Json -Depth 20 | Set-Content (Join-Path $inputFolder 'A.json')
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'lowercase-metadata')
    @($matrix.Values | Where-Object { $_.ProjectNames -eq 'A' }).Count | Should -Be 1
  }

  It 'filters a framework parameter regardless of its casing' {
    $data = Get-Content $config.Path -Raw | ConvertFrom-Json -AsHashtable
    foreach ($agent in @($data.matrix.Agent.Keys)) {
      if ($agent -like 'MacOS_*') {
        $value = $data.matrix.Agent[$agent]['TestTargetFramework']
        $data.matrix.Agent[$agent].Remove('TestTargetFramework')
        $data.matrix.Agent[$agent]['testtargetframework'] = $value
      }
    }
    $path = Join-Path $fixtureFolder 'framework-case.json'
    ConvertTo-Json -InputObject $data -Depth 50 | Set-Content $path
    New-Package 'A' @(@{ Name = 'Case'; Path = [IO.Path]::GetRelativePath((Get-Location).Path, $path); Selection = 'sparse' })
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'framework-case')
    @($matrix.Values | Where-Object { $_.ProjectNames -eq 'A' }).Count | Should -Be 1
  }

  It 'keeps distinct long job names within the Azure matrix name limit' {
    $data = Get-Content $config.Path -Raw | ConvertFrom-Json -AsHashtable
    foreach ($agent in @($data.matrix.Agent.Keys)) { if ($agent -like 'MacOS_*') { $data.matrix.Agent.Remove($agent) } }
    $prefix = 'Mac' + ('A' * 95)
    foreach ($ending in @('One', 'Two')) {
      $data.matrix.Agent["$prefix$ending"] = @{ OSVmImage = 'env:MACVMIMAGE'; Pool = 'env:MACPOOL'; TestTargetFramework = 'net10.0' }
    }
    $path = Join-Path $fixtureFolder 'long-names.json'
    ConvertTo-Json -InputObject $data -Depth 50 | Set-Content $path
    New-Package 'A' @(@{ Name = 'LongNames'; Path = [IO.Path]::GetRelativePath((Get-Location).Path, $path); Selection = 'all' })
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'long-names')
    # The common generator truncates before serialization and collapses the four
    # parameter combinations per agent; both distinct agent names must survive here.
    $matrix.Count | Should -Be 2
    foreach ($name in $matrix.Keys) { $name.Length | Should -BeLessOrEqual 100 }
  }

  It 'assigns only a framework that survives common matrix name deduplication' {
    $data = Get-Content $config.Path -Raw | ConvertFrom-Json -AsHashtable
    foreach ($agent in @($data.matrix.Agent.Keys)) { if ($agent -like 'MacOS_*') { $data.matrix.Agent.Remove($agent) } }
    $prefix = 'Mac' + ('A' * 100)
    foreach ($tfm in @('net8.0', 'net9.0')) {
      $data.matrix.Agent["$prefix$tfm"] = @{ OSVmImage = 'env:MACVMIMAGE'; Pool = 'env:MACPOOL'; TestTargetFramework = $tfm }
    }
    $path = Join-Path $fixtureFolder 'colliding-frameworks.json'
    ConvertTo-Json -InputObject $data -Depth 50 | Set-Content $path
    New-Package 'A' @(@{ Name = 'Collision'; Path = [IO.Path]::GetRelativePath((Get-Location).Path, $path); Selection = 'sparse' })
    foreach ($seed in 0..1) {
      $matrix = Get-MacMatrix (Join-Path $TestDrive "collision-$seed") $seed
      @($matrix.Values | Where-Object { $_.ProjectNames -eq 'A' }).Count | Should -Be 1
    }
  }

  It 'fails instead of silently omitting a package if its assigned framework has no surviving job' {
    New-Package 'A'
    $folder = Join-Path $TestDrive 'missing-job'
    & $selector -PackageInfoFolder $inputFolder -OutputFolder $folder -WeightsFile $weights -DefaultMatrixFile $matrixFile
    $manifestPath = "$folder.manifest"
    $manifest = @(Get-Content $manifestPath -Raw | ConvertFrom-Json -AsHashtable)
    $manifest[0].Framework = 'net99.0'
    ConvertTo-Json -InputObject $manifest -Depth 10 | Set-Content $manifestPath
    { & $generator -ManifestFile $manifestPath -PRMatrixFile $matrixFile -Filters @('Pool=.*MacPool$') -CI:$false } |
      Should -Throw '*No macOS job survived for package A*'
  }

  It 'produces an empty matrix when no direct package is eligible' {
    New-Package 'Indirect' $null $true
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'empty')
    $matrix.Count | Should -Be 0
  }

  It 'retains inherited unscoped non-batched jobs without multiplying them across groups' {
    $unbatched = @{ Name = 'Unbatched'; Path = $config.Path; Selection = 'sparse'; PRBatching = $false }
    ConvertTo-Json -InputObject @($config, $unbatched) -Depth 10 | Set-Content $matrixFile
    foreach ($name in @('A', 'B', 'C', 'D', 'E', 'F')) { New-Package $name }
    $matrix = Get-MacMatrix (Join-Path $TestDrive 'unbatched')
    @($matrix.Values | Where-Object { -not $_.ContainsKey('ProjectNames') }).Count | Should -Be 3
    $assignments = Get-Assignments $matrix
    foreach ($name in @('A', 'B', 'C', 'D', 'E', 'F')) { $assignments[$name].Count | Should -Be 1 }
  }
}
