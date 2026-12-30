param([string]$Compiler="ISCC.exe")
$ErrorActionPreference="Stop"
Set-Location (Split-Path $PSScriptRoot)
$version="1.0.2903.40"
$package=Join-Path $HOME ".nuget\packages\microsoft.web.webview2\$version"
if (!(Test-Path "$package\lib\net462\Microsoft.Web.WebView2.Core.dll")) {
    dotnet restore windows/WebView.csproj --packages (Join-Path $HOME ".nuget\packages")
    if ($LASTEXITCODE) { throw "NuGet restore failed" }
}
New-Item -ItemType Directory dist/app -Force | Out-Null
$allowed=@("index.html","languages.js","studio.css","LICENSE","IconTools.exe","WebView2Loader.dll",
    "Microsoft.Web.WebView2.Core.dll","Microsoft.Web.WebView2.WinForms.dll","WebView2-LICENSE.txt","WebView2-NOTICE.txt")
if (Get-ChildItem dist/app -Force | Where-Object { $_.Name -notin $allowed -or $_.PSIsContainer }) {
    throw "Unexpected file in dist/app. Use a clean build directory."
}
Copy-Item index.html,languages.js,studio.css,LICENSE dist/app
Copy-Item "$package\LICENSE.txt" dist\app\WebView2-LICENSE.txt
Copy-Item "$package\NOTICE.txt" dist\app\WebView2-NOTICE.txt
Copy-Item "$package\runtimes\win-x64\native\WebView2Loader.dll" dist/app
foreach ($name in "Core","WinForms"){
    Copy-Item "$package\lib\net462\Microsoft.Web.WebView2.$name.dll" dist/app
}
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe /platform:x64 /win32icon:assets\IconTools.ico /out:dist\app\IconTools.exe /r:dist\app\Microsoft.Web.WebView2.Core.dll /r:dist\app\Microsoft.Web.WebView2.WinForms.dll windows\IconTools.cs windows\FolderIcon.cs windows\FolderSearch.cs
if ($LASTEXITCODE) { throw "Compile failed" }
& $Compiler /Qp windows/setup.iss
if ($LASTEXITCODE) { throw "Setup failed" }
Compress-Archive -Path dist\app\* -DestinationPath dist/IconTools-0.3.0-Windows-x64.zip -Force
