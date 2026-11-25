$ErrorActionPreference = 'Stop'
$appFolder = Split-Path -Parent $PSScriptRoot
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ "/out:$appFolder\Pulse.exe" "/win32manifest:$PSScriptRoot\app.manifest" /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$appFolder\LibreHardwareMonitorLib.dll" "$PSScriptRoot\Pulse.cs"
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar. Feche o Pulse antes de compilar novamente.' }
