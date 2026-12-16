<p align="center"><img src="assets/IconTools.svg" width="96" alt="Blue folder with a screwdriver"></p>
<h1 align="center">IconTools</h1>
<p align="center">Design folder icons in your browser. Export them as Windows ICO files.</p>

![Six folder designs with different colors and symbols](assets/examples.png)

<p align="center"><strong>Browser prototype · French interface · Works offline</strong></p>

<p align="center"><img src="assets/editor.png" width="744" alt="IconTools editor showing a purple folder with a lightning bolt and four preview sizes"></p>

## Make your first icon

1. Download the ZIP from **Code → Download ZIP**, extract it and open `index.html` in Chrome or Edge.
2. Choose **Explorateur**, right-click the **Volt** folder and select **IconTools**.
3. Pick a color and select **Volt** or paste your own image. Drag the logo to move it and scroll to resize it.
4. Click **ICO** to save your icon. The arrow beside it offers PNG, WebP and JPEG.

The Explorer window is a simulation. You can try batch changes and default icons without changing any Windows settings. Exports are real files.

## Keep the details

**Retoucher** opens the pixel editor. Restore part of a logo with **Restaurer** or use **Effacer une zone** to clear a connected area of one color. Scroll to adjust the brush size.

![Pixel editor with the restore brush, eraser and connected area tool](assets/retouch.png)

## Technical notes

- **Runtime** — A standalone HTML file with inline CSS, JavaScript and SVG. No build step or server required.
- **Rendering** — Canvas 2D composites the folder and logo. The ICO container holds ten PNG images from 16 to 256 pixels.
- **Storage** — Images are processed locally. The browser can keep preferences in local storage. Reloading clears the simulated folder changes and default rules.
- **Scope** — The sample folders are illustrations. This prototype includes no Windows shell extension or installer.

[SVG logo](assets/IconTools.svg) · [Windows icon](assets/IconTools.ico) · [MIT license](LICENSE)
