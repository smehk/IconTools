# Packs dist/app into an unsigned MSIX prototype. Run windows/build.ps1 first.
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot)
Add-Type -AssemblyName System.Drawing
$stage = 'dist/msix'
New-Item -ItemType Directory $stage -Force | Out-Null
Copy-Item dist/app/* $stage -Force
Copy-Item msix/AppxManifest.xml $stage -Force
$source = [Drawing.Image]::FromFile((Resolve-Path assets/IconTools.png))
foreach ($size in 44, 50, 150) {
    $image = New-Object Drawing.Bitmap $source, $size, $size
    $image.Save("$PWD/$stage/logo$size.png", [Drawing.Imaging.ImageFormat]::Png)
    $image.Dispose()
}
$source.Dispose()
$makeappx = Get-ChildItem "${env:ProgramFiles(x86)}/Windows Kits/10/bin/*/x64/makeappx.exe" | Sort-Object FullName | Select-Object -Last 1
& $makeappx.FullName pack /o /d $stage /p dist/IconTools-prototype.msix
if ($LASTEXITCODE) { throw 'makeappx failed' }
