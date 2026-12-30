<#
.SYNOPSIS
    Switch the active ET-XEngine MainPackage between cn.etetet.statesync and cn.etetet.lockstep.
.EXAMPLE
    pwsh Scripts/Switch-MainPackage.ps1 -MainPackage cn.etetet.lockstep -CodeMode ClientServer -Build
    pwsh Scripts/Switch-MainPackage.ps1 -MainPackage cn.etetet.statesync -CodeMode ClientServer -Build
#>
param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("cn.etetet.statesync", "cn.etetet.lockstep")]
    [string]$MainPackage,

    [ValidateSet("ClientServer", "Server", "Client")]
    [string]$CodeMode = "ClientServer",

    [switch]$Build
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $repoRoot
try {
    $pkgJsonPath = Join-Path $repoRoot "Packages\$MainPackage\package.json"
    $pkgSlnPath = Join-Path $repoRoot "Packages\$MainPackage\ET.sln"
    if (-not (Test-Path $pkgJsonPath)) { throw "Missing $pkgJsonPath" }
    if (-not (Test-Path $pkgSlnPath)) { throw "Missing $pkgSlnPath" }

    # 1. Regenerate MainPackage.txt
    $pkg = Get-Content $pkgJsonPath -Raw -Encoding utf8 | ConvertFrom-Json
    $lines = [System.Collections.Generic.List[string]]::new()
    $lines.Add($MainPackage)
    foreach ($prop in $pkg.dependencies.PSObject.Properties) {
        if ($prop.Name -like "cn.etetet.*" -and $prop.Name -ne $MainPackage) {
            $lines.Add($prop.Name)
        }
    }
    [System.IO.File]::WriteAllLines((Join-Path $repoRoot "MainPackage.txt"), $lines, [System.Text.UTF8Encoding]::new($false))
    Write-Host "[Switch-MainPackage] MainPackage.txt -> $MainPackage ($($lines.Count) packages)"

    # 2. Replace root ET.sln safely (remove old hardlink first to never mutate the other package's ET.sln)
    $rootSlnPath = Join-Path $repoRoot "ET.sln"
    if (Test-Path $rootSlnPath) { Remove-Item $rootSlnPath -Force }
    New-Item -ItemType HardLink -Path $rootSlnPath -Target $pkgSlnPath | Out-Null
    Write-Host "[Switch-MainPackage] ET.sln -> Packages\$MainPackage\ET.sln"

    # 3. Update GlobalConfig.asset SceneName
    $sceneName = if ($MainPackage -eq "cn.etetet.lockstep") { "LockStep" } else { "StateSync" }
    $globalCfgPath = Join-Path $repoRoot "Packages\com.etetet.init\Resources\GlobalConfig.asset"
    if (Test-Path $globalCfgPath) {
        $cfgText = Get-Content $globalCfgPath -Raw -Encoding utf8
        $cfgUpdated = $cfgText -creplace '"SceneName"\s*:\s*"[^"]*"', "`"SceneName`": `"$sceneName`""
        [System.IO.File]::WriteAllText($globalCfgPath, $cfgUpdated, [System.Text.UTF8Encoding]::new($false))
        Write-Host "[Switch-MainPackage] GlobalConfig.asset SceneName -> $sceneName"
    }

    # 4. Regenerate proto & asmref CodeMode
    if (-not (Test-Path (Join-Path $repoRoot "Bin\ET.Proto2CS.dll"))) {
        dotnet build (Join-Path $repoRoot "Packages\cn.etetet.proto\DotNet~\ET.Proto2CS.csproj") -v minimal
    }
    if (-not (Test-Path (Join-Path $repoRoot "Bin\ET.CodeMode.dll"))) {
        dotnet build (Join-Path $repoRoot "Packages\com.etetet.init\DotNet~\ET.CodeMode.csproj") -v minimal
    }

    Write-Host "[Switch-MainPackage] Running ET.Proto2CS..."
    dotnet (Join-Path $repoRoot "Bin\ET.Proto2CS.dll")
    # ET.Proto2CS returns exit code 1 even on "proto2cs ok!"

    Write-Host "[Switch-MainPackage] Running ET.CodeMode (--CodeMode=$CodeMode)..."
    dotnet (Join-Path $repoRoot "Bin\ET.CodeMode.dll") "--CodeMode=$CodeMode"
    if ($LASTEXITCODE -ne 0) { throw "ET.CodeMode failed with exit code $LASTEXITCODE" }

    if ($Build) {
        Write-Host "[Switch-MainPackage] Building ET.sln..."
        dotnet build $rootSlnPath --no-incremental -v minimal
        if ($LASTEXITCODE -ne 0) { throw "dotnet build ET.sln failed with exit code $LASTEXITCODE" }
    }

    Write-Host "[Switch-MainPackage] Done! Active MainPackage=$MainPackage, SceneName=$sceneName, CodeMode=$CodeMode"
}
finally {
    Pop-Location
}
