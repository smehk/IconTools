<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a></p>

<p align="center"><img src="assets/IconTools.svg" width="88" alt="IconTools"></p>
<h1 align="center">IconTools</h1>
<p align="center">Customize Windows folders and export your own icons.</p>

![Six custom folder designs](assets/examples.png)

<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.3.0/IconTools-0.3.0-Setup-x64.exe"><img src="assets/setup.svg" width="268" alt="Download for Windows"></a></p>
<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.3.0/IconTools-0.3.0-Windows-x64.zip">Portable ZIP</a> · <a href="https://github.com/smehk/IconTools/releases/tag/v0.3.0">Release notes</a> · Created by <a href="https://github.com/smehk">@smehk</a></p>

## Features

[Download the six SVG illustrations](assets/samples) and import them to recreate the examples above.

<table>
<tr>
<td width="36%" align="center"><img src="assets/modes.png" width="100%" alt="Teal folder, camera on the folder and standalone camera"></td>
<td><strong>Folder or image only</strong><p>Keep the folder and add a logo, change just its color or choose <b>Image only</b> to replace it. Import a file, drop it into the editor or paste with <kbd>Ctrl</kbd> + <kbd>V</kbd>.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/colors.png" width="100%" alt="Color swatches, hex input and eyedropper"></td>
<td><strong>Match your colors</strong><p>Pick a swatch, enter a hex code like <code>#B384FF</code> or use the eyedropper. <b>Match logo</b> picks a color from your image.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/position.png" width="100%" alt="Small controller in the corner and larger controller in the center"></td>
<td><strong>Position the logo</strong><p>Drag the controller and scroll to resize it while the folder stays the same size. The button beside the slider centers the logo. Save the size and position for next time.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/variants.png" width="100%" alt="Clapperboard in four styles"></td>
<td><strong>Compare styles</strong><p>Switch between <b>Original</b>, <b>Vivid</b>, <b>Duo</b> and <b>Mono</b>. Each thumbnail shows the effect on your current icon.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/sizes.png" width="100%" alt="Headphones on a pink folder at several resolutions"></td>
<td><strong>Check small sizes</strong><p>Live previews show 16, 32, 48 and 64 px as you edit. If the headphones are hard to recognize at 16 px, make them larger before exporting.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/export.png" width="170" alt="Export format menu"></td>
<td><strong>Export ICO, PNG, WebP or JPEG</strong><p>Click <b>ICO</b> to save ten sizes from 16 to 256 px in one Windows file. The arrow opens more formats. PNG and WebP preserve transparency. JPEG adds a white background.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/apply.png" width="100%" alt="Yellow folder changed to a blue folder with a code window"></td>
<td><strong>Apply and restore on Windows</strong><p>Choose <b>Apply to folder</b> and check the path before confirming. <b>Restore original</b> removes an IconTools customization. Your icons stay in place after uninstalling.</p></td>
</tr>
</table>

<details>
<summary>See the live preview panel</summary>

<p align="center"><img src="assets/preview.png" width="415" alt="Controller and live previews in the editor"></p>
</details>

## Retouch the logo

To keep the controller’s white shell, start with **Remove white background**. It targets white areas connected to the edges. If part of the design disappears, open **Retouch**.

![Controller on transparency with the Clear area tolerance control](assets/retouch.png)

- **Restore** recovers erased areas. **Eraser** cleans up stray pixels. Scroll to adjust the brush.
- **Clear area** removes the color you click and similar connected pixels. Lower the tolerance to protect nearby shades.
- **Pixel** lets you correct one point at a time. Zoom in to see the grid.

## Get started on Windows

Choose English, French or Spanish in the installer. Switch languages anytime in the editor. Launch IconTools from Start or, if you enabled the context menu, right-click a folder and select **Show more options → IconTools**.

### Find a logo or edit an icon again

Right-click the folder or use **Choose folder**. IconTools searches the folder and its subfolders for images and application icons without running the programs. Hover over a suggestion to see its path and click to use it. The button beside the folder name scans again.

Search shows up to 32 suggestions. It skips links, offline files and images larger than 8 MiB. Use **Import** if a large folder returns partial results.

Starting with version 0.3, the latest composition for each folder is stored locally in `%LOCALAPPDATA%\IconTools\Edits`, including the logo, retouches and settings. **Restore original** clears that composition. If the folder moves, the saved composition is missing or the icon predates this version, it opens as a single image. Choose **Folder** or select another logo to rebuild it.

### What changes in your folder

Check the path and preview in **Before and after**. **Back** keeps your edits without changing the folder. When you confirm with **Apply**, IconTools saves the image in `.icontools-….ico` and tells Windows where to find it through `desktop.ini`.

> [!NOTE]
> These two hidden files keep your icon in place after uninstalling. If you want the original icon back, use **Restore original** before uninstalling IconTools.

### Troubleshooting

| Problem | What to try |
| --- | --- |
| Write denied, especially in Documents | Check your write permissions, then open **Windows Security → Protection history**. If Windows blocked IconTools and you trust this copy, follow [Microsoft’s controlled folder access guide](https://support.microsoft.com/en-us/windows/security/threat-malware-protection/virus-and-threat-protection-in-the-windows-security-app) to allow only `IconTools.exe`. Keep protection enabled. |
| Existing configuration detected | Avoid deleting `desktop.ini`. IconTools preserves files it doesn’t recognize. You can export an **ICO** and select it under **Properties → Customize → Change Icon** if available. |
| Folder refused | Select one local folder at a time. Drive roots, UNC network paths and symbolic links are unsupported. |
| Old icon still visible | Refresh the parent folder with **F5**. If needed, close and reopen the Explorer window. |
| IconTools missing from the right-click menu | Check **Show more options**. If needed, run setup again and enable the context menu option. The portable ZIP doesn’t register this entry. |

### Compatibility and limits

- Windows x64 with .NET Framework 4.8 and Microsoft Edge WebView2 Runtime. The installer is unsigned. The portable ZIP runs without installation or context menu registration.
- For browser editing and export, open `index.html` with `languages.js` and `studio.css` alongside it.

<details>
<summary><strong>Technical notes and build instructions</strong></summary>


Canvas composites the folder and logo locally. A C# window hosts the editor in WebView2.

To build, use PowerShell 7 on Windows x64 with the .NET 8 SDK, .NET Framework compiler and Inno Setup 6 with `ISCC.exe` on PATH. The script restores the WebView2 SDK from NuGet if needed.

```powershell
./windows/build.ps1
```

</details>

[Windows source](windows/IconTools.cs) · [MIT license](LICENSE)
