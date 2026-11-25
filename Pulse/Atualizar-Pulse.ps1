param([string]$ArchivePath, [switch]$CheckOnly, [switch]$Quiet)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
Add-Type -AssemblyName System.Windows.Forms
$targetFolder = [IO.Path]::GetFullPath($PSScriptRoot)
$targetExe = Join-Path $targetFolder 'Pulse.exe'
$stageFolder = Join-Path ([IO.Path]::GetTempPath()) ('Pulse-update-' + [Guid]::NewGuid().ToString('N'))
$rollbackFolder = Join-Path $targetFolder ('.pulse-rollback\' + (Get-Date -Format 'yyyyMMdd-HHmmss-fff'))
$changed = New-Object 'System.Collections.Generic.List[string]'
$created = New-Object 'System.Collections.Generic.List[string]'
$closedApp = $false

function Start-PulseAgain {
    # Preserve the existing task, including its elevated sensor permissions.
    try {
        $scheduler = New-Object -ComObject 'Schedule.Service'
        $scheduler.Connect()
        $task = $scheduler.GetFolder('\Pulse').GetTask('Monitor da barra')
        if ([IO.Path]::GetFullPath($task.Definition.Actions.Item(1).Path) -eq $targetExe) {
            $task.Run($null) | Out-Null
            return
        }
    } catch { }
    Start-Process -FilePath $targetExe -WorkingDirectory $targetFolder -WindowStyle Hidden
}

try {
    if (-not $ArchivePath) {
        $picker = New-Object System.Windows.Forms.OpenFileDialog
        $picker.Title = 'Escolha o Pulse-backup.zip da nova versao'
        $picker.Filter = 'Backup do Pulse (*.zip)|*.zip'
        try {
            if ($picker.ShowDialog() -ne [Windows.Forms.DialogResult]::OK) { exit 0 }
            $ArchivePath = $picker.FileName
        } finally { $picker.Dispose() }
    }
    $ArchivePath = (Resolve-Path -LiteralPath $ArchivePath).Path
    $archive = [IO.Compression.ZipFile]::OpenRead($ArchivePath)
    try {
        $names = New-Object 'System.Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)
        [long]$expandedSize = 0
        foreach ($entry in $archive.Entries) {
            $name = $entry.FullName.Replace('\','/')
            if ($name -notmatch '^Pulse/' -or $name -match '(^|/)\.\.?(/|$)|:|//' -or $name -match '[<>"|?*]' -or $name.Contains([char]0)) {
                throw 'ZIP invalido: caminho fora da pasta Pulse ou nome inseguro.'
            }
            if (($entry.ExternalAttributes -band 0x400) -ne 0 -or (($entry.ExternalAttributes -shr 16) -band 0xF000) -eq 0xA000) {
                throw 'ZIP invalido: links nao sao permitidos.'
            }
            if ($name -match '(^|/)(preferences\.txt(\.tmp)?|pulse-error\.log|\.git|\.pulse-rollback)(/|$)') {
                throw 'O pacote nao pode conter preferencias, logs ou backups internos.'
            }
            $destination = [IO.Path]::GetFullPath((Join-Path $stageFolder $name))
            if (-not $destination.StartsWith($stageFolder + '\', [StringComparison]::OrdinalIgnoreCase)) { throw 'ZIP invalido: caminho fora da pasta temporaria.' }
            if (-not $names.Add($name.TrimEnd('/'))) { throw 'ZIP invalido: arquivo duplicado.' }
            $expandedSize += $entry.Length
            if ($expandedSize -gt 150MB -or $archive.Entries.Count -gt 500) { throw 'O pacote excede o tamanho esperado para o Pulse.' }
        }
        foreach ($required in @('Pulse.exe','Pulse.exe.config','LibreHardwareMonitorLib.dll','HidSharp.dll','source/Pulse.cs','Instalar-Pulse.ps1','Atualizar-Pulse.ps1','version.txt')) {
            if (-not $names.Contains('Pulse/' + $required)) { throw ('Pacote incompleto: ' + $required) }
        }
    } finally { $archive.Dispose() }

    [IO.Compression.ZipFile]::ExtractToDirectory($ArchivePath,$stageFolder)
    $newFolder = Join-Path $stageFolder 'Pulse'
    $version = (Get-Content -LiteralPath (Join-Path $newFolder 'version.txt') -Raw).Trim()
    if ($version -notmatch '^\d+\.\d+\.\d+$') { throw 'Versao invalida no pacote.' }
    # Refuse a corrupt/non-executable payload before touching the running app.
    $binaryVersion = [Reflection.AssemblyName]::GetAssemblyName((Join-Path $newFolder 'Pulse.exe')).Version
    if ($binaryVersion.Major -ne ([version]$version).Major -or $binaryVersion.Minor -ne ([version]$version).Minor -or $binaryVersion.Build -ne ([version]$version).Build) { throw 'A versao do executavel nao corresponde ao pacote.' }
    $packageFiles = @(Get-ChildItem -LiteralPath $newFolder -Recurse -File)
    if ($CheckOnly) {
        [pscustomobject]@{Version=$version;Files=$packageFiles.Count;Target=$targetFolder;PackageValid=$true}
        exit 0
    }
    if (-not $Quiet) {
        $answer = [Windows.Forms.MessageBox]::Show("Instalar o Pulse $version nesta pasta?`n`nSuas preferencias e o inicio automatico serao preservados.",'Atualizar Pulse',[Windows.Forms.MessageBoxButtons]::OKCancel,[Windows.Forms.MessageBoxIcon]::Information)
        if ($answer -ne [Windows.Forms.DialogResult]::OK) { exit 0 }
    }
    # An elevated Pulse may hide its path. Only use that fallback when this
    # exact installation is the one registered in the user's startup task.
    $loginSession = [Diagnostics.Process]::GetCurrentProcess().SessionId
    $registeredTarget = $false
    try {
        $scheduler = New-Object -ComObject 'Schedule.Service'
        $scheduler.Connect()
        $taskPath = $scheduler.GetFolder('\Pulse').GetTask('Monitor da barra').Definition.Actions.Item(1).Path
        $registeredTarget = [IO.Path]::GetFullPath($taskPath) -eq $targetExe
    } catch { }
    $running = @(Get-Process -Name Pulse -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $targetExe -or ($registeredTarget -and -not $_.Path -and $_.SessionId -eq $loginSession) })
    if ($running.Count -gt 0) {
        $exitSignal = [Threading.EventWaitHandle]::OpenExisting('Local\PulseMonitor_Exit_v1')
        try { $exitSignal.Set() | Out-Null } finally { $exitSignal.Dispose() }
        foreach ($process in $running) { if (-not $process.WaitForExit(10000)) { throw 'O Pulse nao fechou. Feche-o e tente novamente.' } }
        $closedApp = $true
    }
    New-Item -ItemType Directory -Path $rollbackFolder -Force | Out-Null
    foreach ($file in $packageFiles) {
        $relative = $file.FullName.Substring($newFolder.Length + 1)
        $destination = Join-Path $targetFolder $relative
        if (Test-Path -LiteralPath $destination) {
            $backup = Join-Path $rollbackFolder $relative
            New-Item -ItemType Directory -Path (Split-Path -Parent $backup) -Force | Out-Null
            Copy-Item -LiteralPath $destination -Destination $backup -Force
            $changed.Add($relative)
        } else { $created.Add($relative) }
        New-Item -ItemType Directory -Path (Split-Path -Parent $destination) -Force | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $destination -Force
    }
    Start-PulseAgain
    if (-not $Quiet) { [Windows.Forms.MessageBox]::Show("Pulse $version atualizado. Preferencias preservadas.",'Pulse') | Out-Null }
} catch {
    $failure = $_.Exception.Message
    try {
        foreach ($relative in $changed) { Copy-Item -LiteralPath (Join-Path $rollbackFolder $relative) -Destination (Join-Path $targetFolder $relative) -Force }
        foreach ($relative in $created) {
            $createdPath = [IO.Path]::GetFullPath((Join-Path $targetFolder $relative))
            if ($createdPath.StartsWith($targetFolder + '\',[StringComparison]::OrdinalIgnoreCase) -and (Test-Path -LiteralPath $createdPath -PathType Leaf)) { Remove-Item -LiteralPath $createdPath -Force }
        }
        if ($closedApp) { Start-PulseAgain }
    } catch { $failure += "`nFalha ao restaurar: " + $_.Exception.Message + "`nBackup: " + $rollbackFolder }
    if ($Quiet -or $CheckOnly) { Write-Error $failure } else { [Windows.Forms.MessageBox]::Show($failure,'Atualizacao nao concluida') | Out-Null }
    exit 1
} finally {
    # Delete only the unique temporary directory created by this invocation.
    $resolvedStage = [IO.Path]::GetFullPath($stageFolder)
    $tempRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\') + '\'
    if ($resolvedStage.StartsWith($tempRoot,[StringComparison]::OrdinalIgnoreCase) -and [IO.Path]::GetFileName($resolvedStage) -match '^Pulse-update-[a-f0-9]{32}$' -and (Test-Path -LiteralPath $resolvedStage)) {
        Remove-Item -LiteralPath $resolvedStage -Recurse -Force -ErrorAction SilentlyContinue
    }
}
