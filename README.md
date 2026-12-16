<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a></p>

<p align="center"><img src="assets/IconTools.svg" width="88" alt="IconTools"></p>
<h1 align="center">IconTools</h1>
<p align="center">Customize Windows folders and export your own icons.</p>

![Six custom folder designs](assets/examples.png)

<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.2.0/IconTools-0.2.0-Setup-x64.exe"><img src="assets/setup.svg" width="268" alt="Download for Windows"></a></p>
<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.2.0/IconTools-0.2.0-Windows-x64.zip">Portable ZIP</a> · <a href="https://github.com/smehk/IconTools/releases/tag/v0.2.0">Release notes</a> · Created by <a href="https://github.com/smehk">@smehk</a></p>

![Windows editor with four preview sizes](assets/editor.png)

## Make your first icon

1. Choose English, French or Spanish on the first setup screen. Switch languages anytime in the editor.
2. Launch IconTools or right-click a folder and select **Show more options → IconTools** if you enabled the context menu.
3. Paste with **Ctrl + V**, import an image or pick a built-in logo. Drag to position it and scroll to resize.
4. Select **Apply to folder** and check the path before confirming. **Restore original** removes an IconTools customization.

**ICO** saves ten sizes in one file. Open the arrow beside it for PNG, WebP and JPEG.

## Refine the edges

Use **Retouch** to recover a white sleeve, erase a connected region of color or paint a single pixel. Scroll to adjust the brush.

![Retouch tools and transparency preview](assets/retouch.png)

## Installation and limits

- Windows x64 with .NET Framework 4.8 and Microsoft Edge WebView2 Runtime. The installer is unsigned. The portable ZIP runs without installation or context menu registration.
- For browser editing and export, open `index.html` with `languages.js` and `studio.css` alongside it.
- **Sandbox** uses sample data. Batch changes, shortcuts and default icon rules are simulations.
- The Windows app updates one local folder at a time. Protected locations, drive roots, folder links and folders with an unrelated `desktop.ini` may be refused. If Windows blocks writes, export an ICO and select it in the folder properties.

## Technical notes

Canvas composites the folder and logo locally. A C# window hosts the editor in WebView2. Hidden `desktop.ini` and `.icontools.ico` files stay in the folder after uninstall. Use **Restore original** before uninstalling to remove them through the app.

To build, use PowerShell 7 on Windows x64 with the .NET 8 SDK, .NET Framework compiler and Inno Setup 6 with `ISCC.exe` on PATH. The script restores the WebView2 SDK from NuGet if needed.

```powershell
./windows/build.ps1
```

[Windows source](windows/IconTools.cs) · [MIT license](LICENSE)
