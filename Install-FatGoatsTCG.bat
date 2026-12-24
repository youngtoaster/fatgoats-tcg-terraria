@echo off
title FatGoats TCG - All-in-One Terraria Installer
setlocal
set "SCRIPT_DIR=%~dp0"
if exist "%SCRIPT_DIR%installer\Install-FatGoatsTCG.ps1" (
    powershell -NoProfile -ExecutionPolicy Bypass -File "%SCRIPT_DIR%installer\Install-FatGoatsTCG.ps1" -Gui %*
) else (
    echo Downloading FatGoats TCG installer from GitHub...
    powershell -NoProfile -ExecutionPolicy Bypass -Command "[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12; $t = Join-Path $env:TEMP 'Install-FatGoatsTCG.ps1'; Invoke-WebRequest -Uri 'https://raw.githubusercontent.com/youngtoaster/fatgoats-tcg-terraria/main/installer/Install-FatGoatsTCG.ps1' -OutFile $t -UseBasicParsing; & $t -Gui"
)
if errorlevel 1 (
    echo.
    echo Installer exited with an error. Press any key to close.
    pause >nul
)
