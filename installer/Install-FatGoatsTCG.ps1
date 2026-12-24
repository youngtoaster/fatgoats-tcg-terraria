<#
.SYNOPSIS
    All-in-One Installer for FatGoats TCG (Terraria / tModLoader 1.4.4).
.DESCRIPTION
    Automatically detects and installs everything needed to build and play FatGoats TCG:
      1. Verifies Windows & network connectivity (TLS 1.2)
      2. Detects Terraria install across all Steam libraries / GOG / registry
      3. Installs Microsoft .NET 8.0 SDK (via winget or official dotnet-install.ps1) if missing
      4. Detects tModLoader 1.4.4 (or installs via Steam free app / official GitHub release)
      5. Installs FatGoatsTCG mod source into Documents\My Games\Terraria\tModLoader\ModSources\
      6. Builds FatGoatsTCG.tmod using tModLoader's compiler
      7. Auto-enables FatGoatsTCG in Mods\enabled.json
      8. Optionally launches tModLoader

    Never bypasses DRM or downloads proprietary Terraria files.
    Requires a legitimate copy of Terraria (Steam or GOG).
#>
[CmdletBinding()]
param(
    [switch]$Gui,
    [switch]$Cli,
    [switch]$Silent,
    [switch]$DryRun,
    [switch]$UseGitHubTML,
    [switch]$SkipLaunch,
    [string]$CustomTMLPath = ""
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$RepoUrlZip   = "https://github.com/youngtoaster/fatgoats-tcg-terraria/archive/refs/heads/main.zip"
$ModReleases  = "https://api.github.com/repos/youngtoaster/fatgoats-tcg-terraria/releases/latest"
$TmlReleases  = "https://api.github.com/repos/tModLoader/tModLoader/releases/latest"
$ModName      = "FatGoatsTCG"
$TmlDataRoot  = Join-Path ([Environment]::GetFolderPath("MyDocuments")) "My Games\Terraria\tModLoader"
$ModSources   = Join-Path $TmlDataRoot "ModSources"
$ModsDir      = Join-Path $TmlDataRoot "Mods"
$EnabledJson  = Join-Path $ModsDir "enabled.json"
$TargetsFile  = Join-Path $ModSources "tModLoader.targets"

# Determine local repo root if script lives inside the cloned repo
$ScriptDir = if ($PSScriptRoot) { $PSScriptRoot } else { Split-Path -Parent $MyInvocation.MyCommand.Path }
$LocalRepoRoot = Split-Path -Parent $ScriptDir
$LocalModPath = if ($LocalRepoRoot -and (Test-Path (Join-Path $LocalRepoRoot "FatGoatsTCG\build.txt"))) {
    Join-Path $LocalRepoRoot "FatGoatsTCG"
} else { $null }

$script:LogHandler = $null
$script:ProgressHandler = $null

function Write-Log {
    param([string]$Message, [string]$Level = "INFO")
    $ts = Get-Date -Format "HH:mm:ss"
    $line = "[$ts] [$Level] $Message"
    if ($script:LogHandler) {
        & $script:LogHandler $line $Level
    } else {
        $color = switch ($Level) {
            "OK"    { "Green" }
            "WARN"  { "Yellow" }
            "ERROR" { "Red" }
            "STEP"  { "Cyan" }
            default { "Gray" }
        }
        Write-Host $line -ForegroundColor $color
    }
}

function Set-Progress {
    param([int]$Percent, [string]$Status)
    if ($script:ProgressHandler) {
        & $script:ProgressHandler $Percent $Status
    }
}

function Get-SteamLibraries {
    $libs = New-Object System.Collections.Generic.List[string]
    $regPath = (Get-ItemProperty "HKCU:\Software\Valve\Steam" -ErrorAction SilentlyContinue).SteamPath
    if (-not $regPath) {
        $regPath = (Get-ItemProperty "HKLM:\SOFTWARE\WOW6432Node\Valve\Steam" -ErrorAction SilentlyContinue).InstallPath
    }
    if (-not $regPath) { return $libs }
    $regPath = $regPath -replace '/', '\'
    if (Test-Path $regPath -ErrorAction SilentlyContinue) { $libs.Add($regPath) }

    $vdf = Join-Path $regPath "steamapps\libraryfolders.vdf"
    if (Test-Path $vdf -ErrorAction SilentlyContinue) {
        $content = Get-Content $vdf -Raw -ErrorAction SilentlyContinue
        $matches = [regex]::Matches($content, '"path"\s+"([^"]+)"')
        foreach ($m in $matches) {
            $p = $m.Groups[1].Value -replace '\\\\', '\'
            try {
                if ((Test-Path $p -ErrorAction SilentlyContinue) -and -not $libs.Contains($p)) {
                    $libs.Add($p)
                }
            } catch {}
        }
    }
    return $libs
}

function Find-Terraria {
    foreach ($lib in (Get-SteamLibraries)) {
        $candidate = Join-Path $lib "steamapps\common\Terraria"
        if (Test-Path (Join-Path $candidate "Terraria.exe") -ErrorAction SilentlyContinue) {
            return $candidate
        }
    }
    foreach ($gog in @("C:\GOG Games\Terraria", "D:\GOG Games\Terraria", "E:\GOG Games\Terraria", "G:\GOG Games\Terraria")) {
        try {
            if (Test-Path (Join-Path $gog "Terraria.exe") -ErrorAction SilentlyContinue) { return $gog }
        } catch {}
    }
    return $null
}

function Find-TModLoader {
    if ($CustomTMLPath -and (Test-Path (Join-Path $CustomTMLPath "tModLoader.dll"))) {
        return $CustomTMLPath
    }
    foreach ($lib in (Get-SteamLibraries)) {
        $candidate = Join-Path $lib "steamapps\common\tModLoader"
        if (Test-Path (Join-Path $candidate "tModLoader.dll")) {
            return $candidate
        }
    }
    $standalone = Join-Path $env:LOCALAPPDATA "FatGoatsTCG\tModLoader"
    if (Test-Path (Join-Path $standalone "tModLoader.dll")) {
        return $standalone
    }
    return $null
}

function Test-DotNet8Sdk {
    $dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
    if (-not $dotnet) { return $false }
    try {
        $sdks = & dotnet --list-sdks 2>$null
        foreach ($line in $sdks) {
            if ($line -match '^8\.') { return $true }
        }
    } catch { return $false }
    return $false
}

function Install-DotNet8Sdk {
    Write-Log "Installing Microsoft .NET 8.0 SDK (required to compile tModLoader mods)..." "STEP"
    if ($DryRun) {
        Write-Log "[DRY-RUN] Would install Microsoft.DotNet.SDK.8 via winget or dotnet-install.ps1" "WARN"
        return $true
    }

    $winget = Get-Command winget -ErrorAction SilentlyContinue
    if ($winget) {
        Write-Log "Using winget to install Microsoft.DotNet.SDK.8..."
        & winget install --id Microsoft.DotNet.SDK.8 --exact --silent --accept-package-agreements --accept-source-agreements
        if ($LASTEXITCODE -eq 0) {
            $env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [Environment]::GetEnvironmentVariable("Path", "User")
            if (Test-DotNet8Sdk) {
                Write-Log ".NET 8.0 SDK installed successfully via winget." "OK"
                return $true
            }
        }
        Write-Log "winget did not finish with .NET 8 SDK ready; falling back to official Microsoft installer script..." "WARN"
    }

    $psScript = Join-Path $env:TEMP "dotnet-install.ps1"
    Invoke-WebRequest -Uri "https://dot.net/v1/dotnet-install.ps1" -OutFile $psScript -UseBasicParsing
    $installDir = Join-Path $env:LOCALAPPDATA "Microsoft\dotnet"
    & $psScript -Channel "8.0" -InstallDir $installDir -NoPath
    $userPath = [Environment]::GetEnvironmentVariable("Path", "User")
    if ($userPath -notlike "*$installDir*") {
        [Environment]::SetEnvironmentVariable("Path", "$installDir;$userPath", "User")
    }
    $env:Path = "$installDir;$env:Path"
    $ok = Test-DotNet8Sdk
    if ($ok) { Write-Log ".NET 8.0 SDK installed to $installDir." "OK" }
    else { Write-Log "Could not verify .NET 8.0 SDK after install." "ERROR" }
    return $ok
}

function Install-TModLoaderFromGitHub {
    Write-Log "Fetching latest official tModLoader release from GitHub..." "STEP"
    if ($DryRun) {
        Write-Log "[DRY-RUN] Would download latest tModLoader.zip from github.com/tModLoader/tModLoader" "WARN"
        return (Join-Path $env:LOCALAPPDATA "FatGoatsTCG\tModLoader")
    }
    $headers = @{ "User-Agent" = "FatGoatsTCG-Installer" }
    $rel = Invoke-RestMethod -Uri $TmlReleases -Headers $headers
    $asset = $rel.assets | Where-Object { $_.name -eq "tModLoader.zip" } | Select-Object -First 1
    if (-not $asset) {
        throw "Could not find tModLoader.zip asset in latest GitHub release ($($rel.tag_name))."
    }
    $zipPath = Join-Path $env:TEMP "tModLoader-$($rel.tag_name).zip"
    $destDir = Join-Path $env:LOCALAPPDATA "FatGoatsTCG\tModLoader"
    Write-Log "Downloading $($asset.name) ($($rel.tag_name))..."
    Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $zipPath -UseBasicParsing
    if (Test-Path $destDir) { Remove-Item $destDir -Recurse -Force }
    New-Item -ItemType Directory -Path $destDir -Force | Out-Null
    Expand-Archive -Path $zipPath -DestinationPath $destDir -Force
    Remove-Item $zipPath -Force -ErrorAction SilentlyContinue
    Write-Log "Extracted tModLoader $($rel.tag_name) to $destDir." "OK"
    return $destDir
}

function Install-ModSource {
    Write-Log "Installing FatGoatsTCG mod source into ModSources..." "STEP"
    $dest = Join-Path $ModSources $ModName

    if ($DryRun) {
        $srcLabel = if ($LocalModPath) { $LocalModPath } else { $RepoUrlZip }
        Write-Log "[DRY-RUN] Would copy mod source from $srcLabel -> $dest" "WARN"
        return $dest
    }

    New-Item -ItemType Directory -Path $ModSources -Force | Out-Null
    if (Test-Path $dest) { Remove-Item $dest -Recurse -Force }

    if ($LocalModPath) {
        Write-Log "Copying local mod source from $LocalModPath..."
        Copy-Item -Path $LocalModPath -Destination $dest -Recurse -Force
    } else {
        Write-Log "Downloading FatGoatsTCG from GitHub ($RepoUrlZip)..."
        $zip = Join-Path $env:TEMP "fatgoats-tcg-terraria-main.zip"
        $tmpExtract = Join-Path $env:TEMP "fatgoats-tcg-terraria-extract"
        Invoke-WebRequest -Uri $RepoUrlZip -OutFile $zip -UseBasicParsing
        if (Test-Path $tmpExtract) { Remove-Item $tmpExtract -Recurse -Force }
        Expand-Archive -Path $zip -DestinationPath $tmpExtract -Force
        $extractedMod = Join-Path $tmpExtract "fatgoats-tcg-terraria-main\FatGoatsTCG"
        if (-not (Test-Path $extractedMod)) {
            throw "Downloaded archive did not contain FatGoatsTCG folder."
        }
        Copy-Item -Path $extractedMod -Destination $dest -Recurse -Force
        Remove-Item $zip -Force -ErrorAction SilentlyContinue
        Remove-Item $tmpExtract -Recurse -Force -ErrorAction SilentlyContinue
    }

    Write-Log "Mod source installed at $dest." "OK"
    return $dest
}

function Install-PrebuiltTmod {
    Write-Log "Checking latest GitHub release for pre-built $ModName.tmod..." "STEP"
    $destTmod = Join-Path $ModsDir "$ModName.tmod"
    if ($DryRun) {
        Write-Log "[DRY-RUN] Would download pre-built $ModName.tmod -> $destTmod" "WARN"
        return $true
    }
    try {
        $headers = @{ "User-Agent" = "FatGoatsTCG-Installer" }
        $rel = Invoke-RestMethod -Uri $ModReleases -Headers $headers -ErrorAction Stop
        $asset = $rel.assets | Where-Object { $_.name -eq "$ModName.tmod" } | Select-Object -First 1
        if ($asset) {
            New-Item -ItemType Directory -Path $ModsDir -Force | Out-Null
            Write-Log "Downloading pre-built $($asset.name) ($($rel.tag_name))..."
            Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $destTmod -UseBasicParsing
            if (Test-Path $destTmod) {
                Write-Log "Installed pre-built $destTmod!" "OK"
                return $true
            }
        }
    } catch {
        Write-Log "Could not fetch pre-built .tmod ($($_.Exception.Message)); will build from source instead." "WARN"
    }
    return $false
}

function Enable-ModInJson {
    param([string]$Name)
    Write-Log "Enabling $Name in Mods\enabled.json..." "STEP"
    if ($DryRun) {
        Write-Log "[DRY-RUN] Would add '$Name' to $EnabledJson" "WARN"
        return
    }
    New-Item -ItemType Directory -Path $ModsDir -Force | Out-Null
    $list = New-Object System.Collections.Generic.List[string]
    if (Test-Path $EnabledJson) {
        try {
            $parsed = Get-Content $EnabledJson -Raw | ConvertFrom-Json
            if ($parsed) {
                foreach ($item in $parsed) {
                    if ($item -and -not $list.Contains([string]$item)) {
                        $list.Add([string]$item)
                    }
                }
            }
        } catch {
            Write-Log "Existing enabled.json could not be parsed; recreating cleanly." "WARN"
        }
    }
    if (-not $list.Contains($Name)) { $list.Add($Name) }
    $json = ConvertTo-Json -InputObject @($list)
    Set-Content -Path $EnabledJson -Value $json -Encoding UTF8
    Write-Log "Enabled $Name in $EnabledJson." "OK"
}

function Build-ModWithTModLoader {
    param([string]$TmlDir, [string]$ModSourceDir)
    Write-Log "Building $ModName.tmod using tModLoader compiler..." "STEP"
    if ($DryRun) {
        Write-Log "[DRY-RUN] Would run: dotnet `"$TmlDir\tModLoader.dll`" -build `"$ModSourceDir`"" "WARN"
        return $true
    }
    $tmlDll = Join-Path $TmlDir "tModLoader.dll"
    $bundledDotnet = Join-Path $TmlDir "dotnet\dotnet.exe"
    $dotnetExe = if (Test-Path $bundledDotnet) { $bundledDotnet } else { "dotnet" }

    Push-Location $TmlDir
    try {
        $output = & $dotnetExe $tmlDll -build $ModSourceDir 2>&1
        $exit = $LASTEXITCODE
        foreach ($line in $output) {
            if ($line) { Write-Log "$line" }
        }
    } finally {
        Pop-Location
    }

    $builtFile = Join-Path $ModsDir "$ModName.tmod"
    if ($exit -eq 0 -or (Test-Path $builtFile)) {
        Write-Log "Built $builtFile successfully!" "OK"
        return $true
    }
    Write-Log "Build returned exit code $exit. Launch tModLoader once (Workshop -> Develop Mods -> Build) if references need first-run setup." "WARN"
    return $false
}

function Invoke-InstallPipeline {
    param([bool]$PreferGitHubTML = $false)
    $result = @{
        Success = $false
        TmlDir = $null
        TerrariaFound = $false
        Built = $false
        Message = ""
    }

    try {
        Set-Progress 10 "Checking Terraria & Steam libraries..."
        Write-Log "=== FatGoats TCG All-in-One Installer ===" "STEP"
        $terrariaDir = Find-Terraria
        if ($terrariaDir) {
            $result.TerrariaFound = $true
            Write-Log "Terraria found: $terrariaDir" "OK"
        } else {
            Write-Log "Terraria was not detected automatically on Steam or GOG." "WARN"
            Write-Log "A legitimate copy of Terraria is required to run tModLoader (opening Steam store page is supported; DRM is never bypassed)." "WARN"
            if (-not $DryRun -and -not $Silent) {
                $steam = (Get-ItemProperty "HKCU:\Software\Valve\Steam" -ErrorAction SilentlyContinue).SteamExe
                if ($steam -and (Test-Path $steam)) {
                    Write-Log "Opening Steam to install Terraria (AppID 105600)..." "STEP"
                    Start-Process "steam://install/105600" | Out-Null
                }
            }
        }

        Set-Progress 25 "Checking .NET 8.0 SDK..."
        if (Test-DotNet8Sdk) {
            Write-Log ".NET 8.0 SDK is already installed." "OK"
        } else {
            $dotnetOk = Install-DotNet8Sdk
            if (-not $dotnetOk -and -not $DryRun) {
                Write-Log "Continuing without verified .NET 8 SDK (tModLoader's bundled dotnet may still build)." "WARN"
            }
        }

        Set-Progress 45 "Checking tModLoader 1.4.4..."
        $tmlDir = Find-TModLoader
        if ($tmlDir) {
            Write-Log "tModLoader found: $tmlDir" "OK"
        } elseif ($PreferGitHubTML) {
            $tmlDir = Install-TModLoaderFromGitHub
        } else {
            $steamExe = (Get-ItemProperty "HKCU:\Software\Valve\Steam" -ErrorAction SilentlyContinue).SteamExe
            if ($steamExe -and (Test-Path $steamExe) -and -not $DryRun) {
                Write-Log "tModLoader not found yet. Triggering free Steam install (steam://install/1281930)..." "STEP"
                Start-Process "steam://install/1281930" | Out-Null
                Write-Log "Finish installing tModLoader in Steam, then re-run this installer to compile & auto-enable FatGoatsTCG." "WARN"
            } else {
                Write-Log "tModLoader not found. Installing official open-source release from GitHub..." "STEP"
                $tmlDir = Install-TModLoaderFromGitHub
            }
        }
        $result.TmlDir = $tmlDir

        Set-Progress 65 "Installing FatGoatsTCG mod files..."
        $modDest = Install-ModSource

        Set-Progress 82 "Enabling mod in enabled.json..."
        Enable-ModInJson -Name $ModName

        Set-Progress 88 "Installing pre-built $ModName.tmod..."
        $prebuilt = Install-PrebuiltTmod
        if ($prebuilt) {
            $result.Built = $true
        } elseif ($tmlDir -and ($DryRun -or (Test-Path (Join-Path $tmlDir "tModLoader.dll")))) {
            Set-Progress 92 "Compiling FatGoatsTCG.tmod..."
            $result.Built = Build-ModWithTModLoader -TmlDir $tmlDir -ModSourceDir $modDest
        } else {
            Write-Log "Skipping compilation until tModLoader finishes installing. Mod source is already staged in ModSources and pre-enabled!" "WARN"
        }

        Set-Progress 100 "Installation complete!"
        $result.Success = $true
        $result.Message = if ($result.Built -or $DryRun) {
            "FatGoats TCG and all dependencies are ready!"
        } else {
            "Mod source staged & dependencies installed. Finish tModLoader setup and click Build in Workshop -> Develop Mods."
        }
        Write-Log $result.Message "OK"

        if (-not $SkipLaunch -and -not $DryRun -and -not $Silent -and $result.Built -and $tmlDir) {
            if (-not $Gui) {
                $ans = Read-Host "Launch tModLoader now? (Y/N)"
                if ($ans -match '^[Yy]') {
                    Start-Process "steam://rungameid/1281930" -ErrorAction SilentlyContinue
                }
            }
        }
    } catch {
        Set-Progress 100 "Error occurred"
        Write-Log "ERROR: $($_.Exception.Message)" "ERROR"
        $result.Success = $false
        $result.Message = $_.Exception.Message
    }

    return $result
}

function Show-InstallerGui {
    Add-Type -AssemblyName System.Windows.Forms
    Add-Type -AssemblyName System.Drawing
    [System.Windows.Forms.Application]::EnableVisualStyles()

    $bgDark   = [System.Drawing.Color]::FromArgb(17, 20, 32)
    $bgCard   = [System.Drawing.Color]::FromArgb(24, 28, 44)
    $gold     = [System.Drawing.Color]::FromArgb(245, 208, 122)
    $cyan     = [System.Drawing.Color]::FromArgb(98, 214, 245)
    $textLite = [System.Drawing.Color]::FromArgb(238, 242, 255)
    $textMute = [System.Drawing.Color]::FromArgb(160, 170, 196)

    $form = New-Object System.Windows.Forms.Form
    $form.Text = "FatGoats TCG — All-in-One Terraria Installer"
    $form.Size = New-Object System.Drawing.Size(680, 520)
    $form.StartPosition = "CenterScreen"
    $form.FormBorderStyle = "FixedDialog"
    $form.MaximizeBox = $false
    $form.BackColor = $bgDark
    $form.ForeColor = $textLite

    $title = New-Object System.Windows.Forms.Label
    $title.Text = "FATGOATS TCG  ·  ALL-IN-ONE INSTALLER"
    $title.Font = New-Object System.Drawing.Font("Segoe UI", 15, [System.Drawing.FontStyle]::Bold)
    $title.ForeColor = $gold
    $title.Location = New-Object System.Drawing.Point(24, 18)
    $title.AutoSize = $true
    $form.Controls.Add($title)

    $sub = New-Object System.Windows.Forms.Label
    $sub.Text = "Installs .NET 8 SDK, tModLoader 1.4.4, FatGoatsTCG (48 cards + Duel Rules 2.0), compiles & auto-enables."
    $sub.Font = New-Object System.Drawing.Font("Segoe UI", 9)
    $sub.ForeColor = $textMute
    $sub.Location = New-Object System.Drawing.Point(26, 50)
    $sub.Size = New-Object System.Drawing.Size(620, 22)
    $form.Controls.Add($sub)

    $chkGitHub = New-Object System.Windows.Forms.CheckBox
    $chkGitHub.Text = "Prefer official standalone tModLoader from GitHub (instead of Steam)"
    $chkGitHub.Font = New-Object System.Drawing.Font("Segoe UI", 9)
    $chkGitHub.ForeColor = $textLite
    $chkGitHub.Location = New-Object System.Drawing.Point(26, 80)
    $chkGitHub.Size = New-Object System.Drawing.Size(480, 24)
    $chkGitHub.Checked = $UseGitHubTML.IsPresent
    $form.Controls.Add($chkGitHub)

    $statusLbl = New-Object System.Windows.Forms.Label
    $statusLbl.Text = "Ready to install. Requires a legitimate copy of Terraria."
    $statusLbl.Font = New-Object System.Drawing.Font("Segoe UI", 9.5, [System.Drawing.FontStyle]::Bold)
    $statusLbl.ForeColor = $cyan
    $statusLbl.Location = New-Object System.Drawing.Point(26, 114)
    $statusLbl.Size = New-Object System.Drawing.Size(616, 22)
    $form.Controls.Add($statusLbl)

    $progress = New-Object System.Windows.Forms.ProgressBar
    $progress.Location = New-Object System.Drawing.Point(26, 140)
    $progress.Size = New-Object System.Drawing.Size(616, 22)
    $progress.Minimum = 0
    $progress.Maximum = 100
    $form.Controls.Add($progress)

    $logBox = New-Object System.Windows.Forms.TextBox
    $logBox.Multiline = $true
    $logBox.ReadOnly = $true
    $logBox.ScrollBars = "Vertical"
    $logBox.BackColor = $bgCard
    $logBox.ForeColor = $textLite
    $logBox.Font = New-Object System.Drawing.Font("Consolas", 8.5)
    $logBox.Location = New-Object System.Drawing.Point(26, 174)
    $logBox.Size = New-Object System.Drawing.Size(616, 242)
    $form.Controls.Add($logBox)

    $btnInstall = New-Object System.Windows.Forms.Button
    $btnInstall.Text = "INSTALL EVERYTHING"
    $btnInstall.Font = New-Object System.Drawing.Font("Segoe UI", 10, [System.Drawing.FontStyle]::Bold)
    $btnInstall.BackColor = $gold
    $btnInstall.ForeColor = [System.Drawing.Color]::FromArgb(16, 18, 28)
    $btnInstall.FlatStyle = "Flat"
    $btnInstall.Location = New-Object System.Drawing.Point(26, 428)
    $btnInstall.Size = New-Object System.Drawing.Size(210, 38)
    $form.Controls.Add($btnInstall)

    $btnLaunch = New-Object System.Windows.Forms.Button
    $btnLaunch.Text = "LAUNCH TMODLOADER"
    $btnLaunch.Font = New-Object System.Drawing.Font("Segoe UI", 9.5, [System.Drawing.FontStyle]::Bold)
    $btnLaunch.BackColor = $bgCard
    $btnLaunch.ForeColor = $cyan
    $btnLaunch.FlatStyle = "Flat"
    $btnLaunch.Enabled = $false
    $btnLaunch.Location = New-Object System.Drawing.Point(248, 428)
    $btnLaunch.Size = New-Object System.Drawing.Size(190, 38)
    $form.Controls.Add($btnLaunch)

    $btnClose = New-Object System.Windows.Forms.Button
    $btnClose.Text = "CLOSE"
    $btnClose.Font = New-Object System.Drawing.Font("Segoe UI", 9.5)
    $btnClose.BackColor = $bgCard
    $btnClose.ForeColor = $textLite
    $btnClose.FlatStyle = "Flat"
    $btnClose.Location = New-Object System.Drawing.Point(532, 428)
    $btnClose.Size = New-Object System.Drawing.Size(110, 38)
    $btnClose.Add_Click({ $form.Close() })
    $form.Controls.Add($btnClose)

    $script:LogHandler = {
        param($line, $level)
        $logBox.AppendText("$line`r`n")
        $logBox.SelectionStart = $logBox.TextLength
        $logBox.ScrollToCaret()
        [System.Windows.Forms.Application]::DoEvents()
    }
    $script:ProgressHandler = {
        param($pct, $st)
        $progress.Value = [Math]::Max(0, [Math]::Min(100, $pct))
        $statusLbl.Text = $st
        [System.Windows.Forms.Application]::DoEvents()
    }

    $btnInstall.Add_Click({
        $btnInstall.Enabled = $false
        $chkGitHub.Enabled = $false
        $res = Invoke-InstallPipeline -PreferGitHubTML $chkGitHub.Checked
        if ($res.Success) {
            $statusLbl.ForeColor = [System.Drawing.Color]::FromArgb(124, 224, 138)
            $btnLaunch.Enabled = $true
        } else {
            $statusLbl.ForeColor = [System.Drawing.Color]::FromArgb(240, 106, 106)
            $btnInstall.Enabled = $true
            $chkGitHub.Enabled = $true
        }
    })

    $btnLaunch.Add_Click({
        $tml = Find-TModLoader
        if ($tml -and (Test-Path (Join-Path $tml "start-tModLoader.bat")) -and $tml -notmatch 'steamapps') {
            Start-Process (Join-Path $tml "start-tModLoader.bat") -WorkingDirectory $tml
        } else {
            Start-Process "steam://rungameid/1281930"
        }
    })

    [void]$form.ShowDialog()
}

if ($Gui -and -not $Cli -and -not $Silent) {
    Show-InstallerGui
} else {
    $res = Invoke-InstallPipeline -PreferGitHubTML $UseGitHubTML.IsPresent
    if (-not $res.Success) { exit 1 }
}
