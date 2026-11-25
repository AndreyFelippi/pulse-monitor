param([string]$OutputPath)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$appFolder = Split-Path -Parent $PSScriptRoot
if (-not $OutputPath) { $OutputPath = Join-Path (Split-Path -Parent $appFolder) 'Pulse-backup.zip' }
$OutputPath = [IO.Path]::GetFullPath($OutputPath)
$temporaryZip = $OutputPath + '.tmp'
$files = @(Get-ChildItem -LiteralPath $appFolder -Recurse -File | Where-Object {
    $relative = $_.FullName.Substring($appFolder.Length + 1)
    $relative -notmatch '(^|\\)(\.pulse-rollback|\.git)(\\|$)' -and
    $_.Name -notmatch '^(preferences\.txt(\.tmp)?|pulse-error\.log|VERIFICACAO\.txt|INICIO-AUTOMATICO\.txt|PreviewCheck\.exe)$' -and $_.Extension -ne '.pdb'
})
$zipStream = [IO.File]::Open($temporaryZip,[IO.FileMode]::Create)
$zip = New-Object IO.Compression.ZipArchive($zipStream,[IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in $files) {
        $entry = 'Pulse/' + $file.FullName.Substring($appFolder.Length + 1).Replace('\','/')
        [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,$file.FullName,$entry,[IO.Compression.CompressionLevel]::Optimal) | Out-Null
    }
} finally { $zip.Dispose() }
if (Test-Path -LiteralPath $OutputPath) { [IO.File]::Replace($temporaryZip,$OutputPath,[NullString]::Value) } else { [IO.File]::Move($temporaryZip,$OutputPath) }
Write-Host ('Pacote pronto: ' + $OutputPath + ' (' + $files.Count + ' arquivos)')
