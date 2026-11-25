param([switch]$Elevated, [switch]$CheckOnly, [string]$UserId)
$ErrorActionPreference = 'Stop'
$pulseFolderPath = $PSScriptRoot
$pulseExePath = Join-Path $pulseFolderPath 'Pulse.exe'
if (-not $UserId) { $UserId = [Security.Principal.WindowsIdentity]::GetCurrent().Name }
try {
    foreach ($requiredFile in @('Pulse.exe','LibreHardwareMonitorLib.dll','HidSharp.dll','Pulse.exe.config')) {
        if (-not (Test-Path -LiteralPath (Join-Path $pulseFolderPath $requiredFile))) {
            throw "Arquivo ausente: $requiredFile. Extraia a pasta completa antes de instalar."
        }
    }
    if ($CheckOnly) {
        [pscustomobject]@{Folder=$pulseFolderPath;Executable=$pulseExePath;User=$UserId;Task='\Pulse\Monitor da barra';FilesPresent=$true}
        exit 0
    }
    $isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    if (-not $isAdmin) {
        if ($Elevated) { throw 'Esta configuracao precisa de permissao de administrador.' }
        $setupArguments = @('-NoProfile','-ExecutionPolicy','Bypass','-File',('"' + $PSCommandPath + '"'),'-Elevated','-UserId',('"' + $UserId + '"'))
        $setupProcess = Start-Process -FilePath "$env:WINDIR\System32\WindowsPowerShell\v1.0\powershell.exe" -ArgumentList $setupArguments -Verb RunAs -PassThru -Wait
        exit $setupProcess.ExitCode
    }
    Write-Host 'Configurando o Pulse nesta pasta:' $pulseFolderPath
    if (-not (Test-Path -LiteralPath 'HKLM:\SYSTEM\CurrentControlSet\Services\PawnIO')) {
        Write-Host 'Baixando o driver oficial assinado PawnIO 2.2.0 para liberar o sensor da CPU...'
        [Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
        $driverPath = Join-Path ([IO.Path]::GetTempPath()) 'Pulse-PawnIO-2.2.0.exe'
        Invoke-WebRequest -UseBasicParsing -Uri 'https://github.com/namazso/PawnIO.Setup/releases/download/2.2.0/PawnIO_setup.exe' -OutFile $driverPath
        $expectedHash = '1F519A22E47187F70A1379A48CA604981C4FCF694F4E65B734AAA74A9FBA3032'
        if ((Get-FileHash -LiteralPath $driverPath -Algorithm SHA256).Hash -ne $expectedHash) { throw 'O instalador do driver nao corresponde ao hash oficial esperado.' }
        if ((Get-AuthenticodeSignature -LiteralPath $driverPath).Status -ne 'Valid') { throw 'Nao foi possivel validar a assinatura do instalador. Consulte https://pawnio.eu/.' }
        $driverInstall = Start-Process -FilePath $driverPath -ArgumentList '-install','-silent' -WindowStyle Hidden -PassThru -Wait
        if ($driverInstall.ExitCode -notin @(0,3010)) { throw ('Falha ao instalar o driver. Codigo: ' + $driverInstall.ExitCode) }
        if ($driverInstall.ExitCode -eq 3010) { Write-Host 'O driver solicitou uma reinicializacao. Reinicie quando terminar.' }
    }
    $scheduler = New-Object -ComObject 'Schedule.Service'
    $scheduler.Connect()
    try { $taskFolder = $scheduler.GetFolder('\Pulse') }
    catch { $taskFolder = $scheduler.GetFolder('\').CreateFolder('Pulse') }
    $definition = $scheduler.NewTask(0)
    $definition.RegistrationInfo.Description = 'Inicia os indicadores Pulse ao entrar no Windows, com acesso aos sensores de temperatura.'
    $definition.Principal.UserId = $UserId
    $definition.Principal.LogonType = 3
    $definition.Principal.RunLevel = 1
    $definition.Settings.Enabled = $true
    $definition.Settings.StartWhenAvailable = $true
    $definition.Settings.DisallowStartIfOnBatteries = $false
    $definition.Settings.StopIfGoingOnBatteries = $false
    $definition.Settings.ExecutionTimeLimit = 'PT0S'
    $definition.Settings.MultipleInstances = 2
    $definition.Settings.RestartCount = 3
    $definition.Settings.RestartInterval = 'PT1M'
    $trigger = $definition.Triggers.Create(9)
    $trigger.UserId = $UserId
    $trigger.Enabled = $true
    $trigger.Delay = 'PT5S'
    $action = $definition.Actions.Create(0)
    $action.Path = $pulseExePath
    $action.WorkingDirectory = $pulseFolderPath
    $task = $taskFolder.RegisterTaskDefinition('Monitor da barra',$definition,6,$UserId,$null,3,$null)
    $task.Run($null) | Out-Null
    Write-Host 'Pronto! O Pulse foi iniciado e abrira automaticamente 5 segundos apos o login.'
    Write-Host 'Mantenha esta pasta neste local. Se mover, execute este instalador novamente.'
    Read-Host 'Pressione Enter para fechar'
} catch {
    Write-Host ('Erro: ' + $_.Exception.Message) -ForegroundColor Red
    if ($Elevated) { Read-Host 'Pressione Enter para fechar' }
    exit 1
}
