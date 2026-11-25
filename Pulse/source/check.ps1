param([string]$SettingsPreview,[switch]$Menu)
$ErrorActionPreference = 'Stop'
$appFolder = Split-Path -Parent $PSScriptRoot
$checkExe = Join-Path $appFolder 'PreviewCheck.exe'
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /main:PulseApp.Checks /platform:x64 /optimize+ "/out:$checkExe" "/win32manifest:$PSScriptRoot\app.manifest" /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$appFolder\LibreHardwareMonitorLib.dll" "$PSScriptRoot\Pulse.cs" "$PSScriptRoot\Checks.cs"
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar verificacoes.' }
try {
    if ($Menu) { & $checkExe --menu } elseif ($SettingsPreview) { & $checkExe $SettingsPreview } else { & $checkExe }
    if ($LASTEXITCODE -ne 0) { throw 'As verificacoes falharam.' }
} finally { Remove-Item -LiteralPath $checkExe -Force -ErrorAction SilentlyContinue }
