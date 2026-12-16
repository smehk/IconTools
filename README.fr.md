<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a></p>

<p align="center"><img src="assets/IconTools.svg" width="88" alt="IconTools"></p>
<h1 align="center">IconTools</h1>
<p align="center">Personnalise tes dossiers Windows et exporte tes icônes.</p>

![Six dossiers personnalisés](assets/examples.png)

<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.2.0/IconTools-0.2.0-Setup-x64.exe"><img src="assets/setup-fr.svg" width="268" alt="Télécharger pour Windows"></a></p>
<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.2.0/IconTools-0.2.0-Windows-x64.zip">ZIP portable</a> · <a href="https://github.com/smehk/IconTools/releases/tag/v0.2.0">Notes de version</a> · Créé par <a href="https://github.com/smehk">@smehk</a></p>

![Éditeur Windows avec aperçu en quatre tailles](assets/editor-fr.png)

## Créer ta première icône

1. Choisis le français, l’anglais ou l’espagnol au démarrage de l’installateur. Tu peux changer de langue dans l’éditeur à tout moment.
2. Ouvre IconTools ou fais un clic droit sur un dossier puis choisis **Afficher plus d’options → IconTools** si tu as activé le menu.
3. Colle une image avec **Ctrl + V**, importe un fichier ou sélectionne un logo. Déplace-le à la souris et ajuste sa taille avec la molette.
4. Choisis **Appliquer au dossier** et vérifie le chemin avant de confirmer. **Restaurer l’original** retire la personnalisation créée par IconTools.

Le bouton **ICO** exporte dix tailles dans un fichier. La flèche propose PNG, WebP et JPEG.

## Affiner la découpe

**Retoucher** permet de récupérer une manche blanche effacée, de supprimer une zone de couleur contiguë ou de modifier un seul pixel. Utilise la molette pour régler la brosse.

![Outils de retouche et aperçu de la transparence](assets/retouch-fr.png)

## Installation et limites

- Windows x64 avec .NET Framework 4.8 et Microsoft Edge WebView2 Runtime. L’installateur est non signé. Le ZIP fonctionne sans installation et sans ajouter de menu contextuel.
- L’édition et l’export fonctionnent aussi dans le navigateur. Ouvre `index.html` avec `languages.js` et `studio.css` dans le même répertoire.
- **Essais** utilise des données fictives. Les changements par lots, les raccourcis et les icônes par défaut y restent simulés.
- L’application Windows modifie un dossier local à la fois. Les emplacements protégés, les racines de disque, les liens de dossier et les dossiers avec un autre `desktop.ini` peuvent être refusés. Si Windows bloque l’écriture, exporte un ICO et utilise les propriétés du dossier.

## Fonctionnement technique

Le moteur Canvas compose le dossier et le logo localement. La fenêtre C# communique avec WebView2. Les fichiers cachés `desktop.ini` et `.icontools.ico` restent dans le dossier après désinstallation. Pour les retirer depuis l’application, restaure l’original avant de désinstaller.

Pour compiler, utilise PowerShell 7 sous Windows x64, le SDK .NET 8, le compilateur .NET Framework et Inno Setup 6 avec `ISCC.exe` dans le PATH. Le script restaure le SDK WebView2 via NuGet si nécessaire.

```powershell
./windows/build.ps1
```

[Source Windows](windows/IconTools.cs) · [Licence MIT](LICENSE)
