# Installs the published setup and the WinGet manifest, then removes them. Only for a disposable machine.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
$dir = "$env:LOCALAPPDATA\Programs\IconTools"
if (Test-Path $dir) { throw 'IconTools is already installed here.' }
function Remove-App {
    $u = Start-Process "$dir\unins000.exe" -ArgumentList '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART' -PassThru -Wait
    Start-Sleep 5
    if ($u.ExitCode -or (Test-Path "$dir\IconTools.exe")) { throw 'Uninstall failed' }
}
# Disposable runner: nobody can answer the Windows "downloaded program" prompt.
$key = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Policies\Associations'
New-Item $key -Force | Out-Null
Set-ItemProperty $key LowRiskFileTypes '.exe'
winget settings --enable LocalManifestFiles
winget install --manifest docs/winget/0.3.0 --silent --disable-interactivity
if ($LASTEXITCODE) { throw "winget install exited $LASTEXITCODE" }
if (-not (Test-Path "$dir\IconTools.exe")) { throw 'IconTools.exe missing' }
$app = Start-Process "$dir\IconTools.exe" -PassThru
Start-Sleep 10
if ($app.HasExited) { throw "IconTools closed with code $($app.ExitCode)" }
Stop-Process -Id $app.Id -Force
Start-Sleep 3
Remove-App
'Install, launch and uninstall OK'
