@echo off
title FatGoats TCG - Mod-Only Installer
setlocal
set "SCRIPT_DIR=%~dp0"
if exist "%SCRIPT_DIR%installer\Install-FatGoatsTCG-ModOnly.ps1" (
    powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%installer\Install-FatGoatsTCG-ModOnly.ps1" -Gui %*
) else (
    echo Downloading FatGoats TCG Mod-Only installer from GitHub...
    powershell -NoProfile -ExecutionPolicy Bypass -Command "[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12; $t = Join-Path $env:TEMP 'Install-FatGoatsTCG-ModOnly.ps1'; Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/youngtoaster/fatgoats-tcg-terraria/main/installer/Install-FatGoatsTCG-ModOnly.ps1' -OutFile $t -UseBasicParsing; & $t -Gui"
)
if errorlevel 1 (
    echo.
    echo Mod installer exited with an error. Press any key to close.
    pause >nul
)
