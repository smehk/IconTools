# Build with windows/build.ps1 first. Test against the release executable.
$ErrorActionPreference="Stop"
Set-Location (Split-Path $PSScriptRoot)
$work=New-Item -ItemType Directory -Path (Join-Path $env:TEMP ('IconTools-test-'+[guid]::NewGuid()))
$old=$env:WEBVIEW2_USER_DATA_FOLDER
try {
    Copy-Item dist/app/* -Destination $work
    Copy-Item assets/IconTools.ico "$work/original.ico"
    Copy-Item assets/samples/music.svg "$work/music.svg"
    Copy-Item assets/IconTools.png "$work/logo.png"
    $env:WEBVIEW2_USER_DATA_FOLDER="$work/Profile"
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /platform:x64 "/out:$work\Test.exe" /r:dist\app\Microsoft.Web.WebView2.Core.dll /r:dist\app\Microsoft.Web.WebView2.WinForms.dll tests\FolderRegression.cs
    if ($LASTEXITCODE) { throw "Test compilation failed" }
    $proc=Start-Process "$work/Test.exe" -WorkingDirectory $work -WindowStyle Hidden -PassThru -RedirectStandardOutput "$work/test.log" -RedirectStandardError "$work/err.log"
    if(!$proc.WaitForExit(45000)){$proc.Kill();throw "Test timed out"}
    Get-Content "$work/test.log","$work/err.log"
    if ($proc.ExitCode -ne 0 -or (Get-Content "$work/test.log" -Raw).Trim() -ne "PASS"){throw "Test failed in $work"}
} finally {
    $env:WEBVIEW2_USER_DATA_FOLDER=$old
    Write-Host "Test workspace: $work"
}