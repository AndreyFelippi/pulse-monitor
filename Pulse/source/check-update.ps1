param([string]$Package)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$appFolder = Split-Path -Parent $PSScriptRoot
if (-not $Package) { $Package = Join-Path (Split-Path -Parent $appFolder) 'Pulse-backup.zip' }
$Package = (Resolve-Path -LiteralPath $Package).Path
$testFolder = Join-Path ([IO.Path]::GetTempPath()) ('Pulse-update-check-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $testFolder | Out-Null
$powershell = "$env:WINDIR\System32\WindowsPowerShell\v1.0\powershell.exe"
function Invoke-Check([string]$script,[string]$zip,[bool]$preflight) {
    $params = @('-NoProfile','-ExecutionPolicy','Bypass','-File',$script,'-ArchivePath',$zip,'-Quiet')
    if ($preflight) { $params += '-CheckOnly' }
    $result = & $powershell @params 2>&1
    return $LASTEXITCODE
}
try {
    $updater = Join-Path $appFolder 'Atualizar-Pulse.ps1'
    if ((Invoke-Check $updater $Package $true) -ne 0) { throw 'Valid package rejected.' }
    $badZip = Join-Path $testFolder 'invalid.zip'
    $zip = [IO.Compression.ZipFile]::Open($badZip,[IO.Compression.ZipArchiveMode]::Create)
    try { $zip.CreateEntry('Pulse/../../outside.txt') | Out-Null } finally { $zip.Dispose() }
    if ((Invoke-Check $updater $badZip $true) -eq 0) { throw 'Unsafe archive accepted.' }
    $missingZip = Join-Path $testFolder 'incomplete.zip'
    $zip = [IO.Compression.ZipFile]::Open($missingZip,[IO.Compression.ZipArchiveMode]::Create)
    try { $zip.CreateEntry('Pulse/readme.txt') | Out-Null } finally { $zip.Dispose() }
    if ((Invoke-Check $updater $missingZip $true) -eq 0) { throw 'Incomplete archive accepted.' }
    [IO.Compression.ZipFile]::ExtractToDirectory($Package,$testFolder)
    $fixture = Join-Path $testFolder 'Pulse'
    $preferences = Join-Path $fixture 'preferences.txt'
    [IO.File]::WriteAllText($preferences,"taskbar-v1`r`n-5`r`ntemperature`r`n")
    [IO.File]::WriteAllText((Join-Path $fixture 'README.md'),'Previous README')
    $before = @{}
    foreach ($file in (Get-ChildItem -LiteralPath $fixture -Recurse -File)) { $before[$file.FullName] = (Get-FileHash -LiteralPath $file.FullName).Hash }
    # Force a failure after some files were copied. No app is running in this fixture.
    $locked = [IO.File]::Open((Join-Path $fixture 'source\Pulse.cs'),[IO.FileMode]::Open,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
    try { $result = Invoke-Check (Join-Path $fixture 'Atualizar-Pulse.ps1') $Package $false }
    finally { $locked.Dispose() }
    if ($result -eq 0) { throw 'Expected locked-file failure did not occur.' }
    foreach ($path in $before.Keys) { if ((Get-FileHash -LiteralPath $path).Hash -ne $before[$path]) { throw ('Rollback did not preserve ' + $path) } }
    Write-Host '4 updater checks passed: valid ZIP, traversal rejection, incomplete ZIP rejection, rollback with preferences preserved.'
} finally {
    $resolvedTest = [IO.Path]::GetFullPath($testFolder)
    $tempRoot = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\') + '\'
    if ($resolvedTest.StartsWith($tempRoot,[StringComparison]::OrdinalIgnoreCase) -and [IO.Path]::GetFileName($resolvedTest) -match '^Pulse-update-check-[a-f0-9]{32}$') { Remove-Item -LiteralPath $resolvedTest -Recurse -Force }
}
