$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
New-Item -ItemType Directory -Path "$repo\dist" -Force | Out-Null
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "Could not find .NET Framework 4.x csc.exe at $csc" }

# 1. Full Setup (Everything Installer: Terraria check + .NET 8 + tModLoader + Mod + Enable)
& $csc /nologo /target:winexe /optimize+ /platform:anycpu `
    "/out:$repo\dist\FatGoatsTCG-FullSetup.exe" `
    "/win32icon:$repo\installer\FatGoatsTCG.ico" `
    "/resource:$repo\installer\Install-FatGoatsTCG.ps1,Install-FatGoatsTCG.ps1" `
    /reference:System.Windows.Forms.dll `
    "$repo\installer\Launcher.cs"
if ($LASTEXITCODE -ne 0) { throw "FullSetup compilation failed with exit code $LASTEXITCODE" }
Write-Host "Built $repo\dist\FatGoatsTCG-FullSetup.exe" -ForegroundColor Green

# 2. Mod-Only Installer (for players who already have Terraria & tModLoader 1.4.4)
& $csc /nologo /target:winexe /optimize+ /platform:anycpu `
    "/out:$repo\dist\FatGoatsTCG-ModInstaller.exe" `
    "/win32icon:$repo\installer\FatGoatsTCG.ico" `
    "/resource:$repo\installer\Install-FatGoatsTCG-ModOnly.ps1,Install-FatGoatsTCG-ModOnly.ps1" `
    /reference:System.Windows.Forms.dll `
    "$repo\installer\ModInstallerLauncher.cs"
if ($LASTEXITCODE -ne 0) { throw "ModInstaller compilation failed with exit code $LASTEXITCODE" }
Write-Host "Built $repo\dist\FatGoatsTCG-ModInstaller.exe" -ForegroundColor Green
