$ErrorActionPreference = "Stop"
$repo = Split-Path -Parent $PSScriptRoot
New-Item -ItemType Directory -Path "$repo\dist" -Force | Out-Null
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "Could not find .NET Framework 4.x csc.exe at $csc" }
& $csc /nologo /target:winexe /optimize+ /platform:anycpu `
    "/out:$repo\dist\FatGoatsTCG-Setup.exe" `
    "/win32icon:$repo\installer\FatGoatsTCG.ico" `
    "/resource:$repo\installer\Install-FatGoatsTCG.ps1,Install-FatGoatsTCG.ps1" `
    /reference:System.Windows.Forms.dll `
    "$repo\installer\Launcher.cs"
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Write-Host "Built $repo\dist\FatGoatsTCG-Setup.exe" -ForegroundColor Green
