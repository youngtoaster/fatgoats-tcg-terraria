<#
.SYNOPSIS
    Mod-Only Installer for FatGoats TCG (for players who already have Terraria & tModLoader 1.4.4).
.DESCRIPTION
    Downloads the latest pre-built FatGoatsTCG.tmod from GitHub Releases directly into
    Documents\My Games\Terraria\tModLoader\Mods\FatGoatsTCG.tmod and enables it in enabled.json.
    Does NOT touch .NET SDK, Steam, Terraria, or tModLoader installation.
#>
[CmdletBinding()]
param(
    [switch]$Gui,
    [switch]$Cli,
    [switch]$Silent,
    [switch]$DryRun,
    [switch]$IncludeSource,
    [switch]$SkipLaunch
)

$ErrorActionPreference = "Stop"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

$ModName     = "FatGoatsTCG"
$ModReleases = "https://api.github.com/repos/youngtoaster/fatgoats-tcg-terraria/releases/latest"
$RepoUrlZip  = "https://github.com/youngtoaster/fatgoats-tcg-terraria/archive/refs/heads/main.zip"
$TmlDataRoot = Join-Path ([Environment]::GetFolderPath("MyDocuments")) "My Games\Terraria\tModLoader"
$ModsDir     = Join-Path $TmlDataRoot "Mods"
$ModSources  = Join-Path $TmlDataRoot "ModSources"
$EnabledJson = Join-Path $ModsDir "enabled.json"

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
    if ($script:ProgressHandler) { & $script:ProgressHandler $Percent $Status }
}

function Enable-ModInJson {
    param([string]$Name)
    if ($DryRun) {
        Write-Log "[DRY-RUN] Would enable '$Name' in $EnabledJson" "WARN"
        return
    }
    New-Item -ItemType Directory -Path $ModsDir -Force | Out-Null
    $list = New-Object System.Collections.Generic.List[string]
    if (Test-Path $EnabledJson -ErrorAction SilentlyContinue) {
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
    Set-Content -Path $EnabledJson -Value (ConvertTo-Json -InputObject @($list)) -Encoding UTF8
    Write-Log "Enabled $Name in $EnabledJson." "OK"
}

function Invoke-ModInstall {
    param([bool]$CopySource = $false)
    $result = @{ Success = $false; Version = ""; Message = "" }
    try {
        Set-Progress 15 "Checking tModLoader Mods folder..."
        Write-Log "=== FatGoats TCG Mod-Only Installer ===" "STEP"
        Write-Log "Target Mods folder: $ModsDir"

        Set-Progress 35 "Finding latest FatGoatsTCG.tmod release..."
        $destTmod = Join-Path $ModsDir "$ModName.tmod"
        if ($DryRun) {
            Write-Log "[DRY-RUN] Would fetch latest FatGoatsTCG.tmod from $ModReleases -> $destTmod" "WARN"
            $result.Version = "latest (dry-run)"
        } else {
            New-Item -ItemType Directory -Path $ModsDir -Force | Out-Null
            $headers = @{ "User-Agent" = "FatGoatsTCG-ModInstaller" }
            $rel = Invoke-RestMethod -Uri $ModReleases -Headers $headers
            $asset = $rel.assets | Where-Object { $_.name -eq "$ModName.tmod" } | Select-Object -First 1
            if (-not $asset) {
                throw "No pre-built $ModName.tmod found in latest release ($($rel.tag_name))."
            }
            $result.Version = $rel.tag_name
            Set-Progress 55 "Downloading $ModName.tmod ($($rel.tag_name))..."
            Write-Log "Downloading $($asset.name) ($($rel.tag_name))..."
            Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $destTmod -UseBasicParsing
            Write-Log "Installed $destTmod!" "OK"
        }

        if ($CopySource) {
            Set-Progress 75 "Downloading optional mod source to ModSources..."
            if ($DryRun) {
                Write-Log "[DRY-RUN] Would copy mod source to $(Join-Path $ModSources $ModName)" "WARN"
            } else {
                $zip = Join-Path $env:TEMP "fatgoats-tcg-terraria-main.zip"
                $tmp = Join-Path $env:TEMP "fatgoats-tcg-src-extract"
                Invoke-WebRequest -Uri $RepoUrlZip -OutFile $zip -UseBasicParsing
                if (Test-Path $tmp) { Remove-Item $tmp -Recurse -Force }
                Expand-Archive -Path $zip -DestinationPath $tmp -Force
                $src = Join-Path $tmp "fatgoats-tcg-terraria-main\FatGoatsTCG"
                $dst = Join-Path $ModSources $ModName
                New-Item -ItemType Directory -Path $ModSources -Force | Out-Null
                if (Test-Path $dst) { Remove-Item $dst -Recurse -Force }
                Copy-Item -Path $src -Destination $dst -Recurse -Force
                Remove-Item $zip -Force -ErrorAction SilentlyContinue
                Remove-Item $tmp -Recurse -Force -ErrorAction SilentlyContinue
                Write-Log "Installed optional mod source at $dst." "OK"
            }
        }

        Set-Progress 90 "Enabling $ModName in enabled.json..."
        Enable-ModInJson -Name $ModName

        Set-Progress 100 "Mod installed and enabled!"
        $result.Success = $true
        $result.Message = "FatGoats TCG $($result.Version) is installed and enabled! Launch tModLoader to play."
        Write-Log $result.Message "OK"

        if (-not $SkipLaunch -and -not $DryRun -and -not $Silent -and -not $Gui) {
            $ans = Read-Host "Launch tModLoader now? (Y/N)"
            if ($ans -match '^[Yy]') {
                Start-Process "steam://rungameid/1281930" -ErrorAction SilentlyContinue
            }
        }
    } catch {
        Set-Progress 100 "Install failed"
        Write-Log "ERROR: $($_.Exception.Message)" "ERROR"
        $result.Success = $false
        $result.Message = $_.Exception.Message
    }
    return $result
}

function Show-ModInstallerGui {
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
    $form.Text = "FatGoats TCG — Mod Installer"
    $form.Size = New-Object System.Drawing.Size(640, 440)
    $form.StartPosition = "CenterScreen"
    $form.FormBorderStyle = "FixedDialog"
    $form.MaximizeBox = $false
    $form.BackColor = $bgDark
    $form.ForeColor = $textLite

    $title = New-Object System.Windows.Forms.Label
    $title.Text = "FATGOATS TCG  ·  MOD INSTALLER"
    $title.Font = New-Object System.Drawing.Font("Segoe UI", 14.5, [System.Drawing.FontStyle]::Bold)
    $title.ForeColor = $gold
    $title.Location = New-Object System.Drawing.Point(24, 18)
    $title.AutoSize = $true
    $form.Controls.Add($title)

    $sub = New-Object System.Windows.Forms.Label
    $sub.Text = "Installs & enables FatGoatsTCG.tmod only (for players who already have tModLoader 1.4.4)."
    $sub.Font = New-Object System.Drawing.Font("Segoe UI", 9)
    $sub.ForeColor = $textMute
    $sub.Location = New-Object System.Drawing.Point(26, 48)
    $sub.Size = New-Object System.Drawing.Size(580, 22)
    $form.Controls.Add($sub)

    $chkSrc = New-Object System.Windows.Forms.CheckBox
    $chkSrc.Text = "Also copy mod source code into ModSources (optional, for developers)"
    $chkSrc.Font = New-Object System.Drawing.Font("Segoe UI", 9)
    $chkSrc.ForeColor = $textLite
    $chkSrc.Location = New-Object System.Drawing.Point(26, 76)
    $chkSrc.Size = New-Object System.Drawing.Size(500, 24)
    $chkSrc.Checked = $IncludeSource.IsPresent
    $form.Controls.Add($chkSrc)

    $statusLbl = New-Object System.Windows.Forms.Label
    $statusLbl.Text = "Ready to download & enable FatGoatsTCG.tmod."
    $statusLbl.Font = New-Object System.Drawing.Font("Segoe UI", 9.5, [System.Drawing.FontStyle]::Bold)
    $statusLbl.ForeColor = $cyan
    $statusLbl.Location = New-Object System.Drawing.Point(26, 108)
    $statusLbl.Size = New-Object System.Drawing.Size(576, 22)
    $form.Controls.Add($statusLbl)

    $progress = New-Object System.Windows.Forms.ProgressBar
    $progress.Location = New-Object System.Drawing.Point(26, 134)
    $progress.Size = New-Object System.Drawing.Size(576, 22)
    $form.Controls.Add($progress)

    $logBox = New-Object System.Windows.Forms.TextBox
    $logBox.Multiline = $true
    $logBox.ReadOnly = $true
    $logBox.ScrollBars = "Vertical"
    $logBox.BackColor = $bgCard
    $logBox.ForeColor = $textLite
    $logBox.Font = New-Object System.Drawing.Font("Consolas", 8.5)
    $logBox.Location = New-Object System.Drawing.Point(26, 168)
    $logBox.Size = New-Object System.Drawing.Size(576, 174)
    $form.Controls.Add($logBox)

    $btnInstall = New-Object System.Windows.Forms.Button
    $btnInstall.Text = "INSTALL / UPDATE MOD"
    $btnInstall.Font = New-Object System.Drawing.Font("Segoe UI", 10, [System.Drawing.FontStyle]::Bold)
    $btnInstall.BackColor = $gold
    $btnInstall.ForeColor = [System.Drawing.Color]::FromArgb(16, 18, 28)
    $btnInstall.FlatStyle = "Flat"
    $btnInstall.Location = New-Object System.Drawing.Point(26, 354)
    $btnInstall.Size = New-Object System.Drawing.Size(210, 38)
    $form.Controls.Add($btnInstall)

    $btnLaunch = New-Object System.Windows.Forms.Button
    $btnLaunch.Text = "LAUNCH TMODLOADER"
    $btnLaunch.Font = New-Object System.Drawing.Font("Segoe UI", 9.5, [System.Drawing.FontStyle]::Bold)
    $btnLaunch.BackColor = $bgCard
    $btnLaunch.ForeColor = $cyan
    $btnLaunch.FlatStyle = "Flat"
    $btnLaunch.Enabled = $false
    $btnLaunch.Location = New-Object System.Drawing.Point(248, 354)
    $btnLaunch.Size = New-Object System.Drawing.Size(190, 38)
    $btnLaunch.Add_Click({ Start-Process "steam://rungameid/1281930" -ErrorAction SilentlyContinue })
    $form.Controls.Add($btnLaunch)

    $btnClose = New-Object System.Windows.Forms.Button
    $btnClose.Text = "CLOSE"
    $btnClose.Font = New-Object System.Drawing.Font("Segoe UI", 9.5)
    $btnClose.BackColor = $bgCard
    $btnClose.ForeColor = $textLite
    $btnClose.FlatStyle = "Flat"
    $btnClose.Location = New-Object System.Drawing.Point(492, 354)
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
        $chkSrc.Enabled = $false
        $res = Invoke-ModInstall -CopySource $chkSrc.Checked
        if ($res.Success) {
            $statusLbl.ForeColor = [System.Drawing.Color]::FromArgb(124, 224, 138)
            $btnLaunch.Enabled = $true
        } else {
            $statusLbl.ForeColor = [System.Drawing.Color]::FromArgb(240, 106, 106)
            $btnInstall.Enabled = $true
            $chkSrc.Enabled = $true
        }
    })

    [void]$form.ShowDialog()
}

if ($Gui -and -not $Cli -and -not $Silent) {
    Show-ModInstallerGui
} else {
    $res = Invoke-ModInstall -CopySource $IncludeSource.IsPresent
    if (-not $res.Success) { exit 1 }
}
