<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a></p>

<p align="center"><img src="assets/IconTools.svg" width="88" alt="IconTools"></p>
<h1 align="center">IconTools</h1>
<p align="center">Personnalise tes dossiers Windows et exporte tes icônes.</p>

![Six dossiers personnalisés](assets/examples.png)

<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.2.1/IconTools-0.2.1-Setup-x64.exe"><img src="assets/setup-fr.svg" width="268" alt="Télécharger pour Windows"></a></p>
<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.2.1/IconTools-0.2.1-Windows-x64.zip">ZIP portable</a> · <a href="https://github.com/smehk/IconTools/releases/tag/v0.2.1">Notes de version</a> · Créé par <a href="https://github.com/smehk">@smehk</a></p>

## Fonctionnalités

[Les six illustrations en SVG](assets/samples) sont disponibles en téléchargement. Importe-les pour reproduire les exemples ci-dessus.

<table>
<tr>
<td width="36%" align="center"><img src="assets/modes.png" width="100%" alt="Dossier turquoise, appareil photo superposé et appareil seul"></td>
<td><strong>Dossier ou image seule</strong><p>Garde le dossier et ajoute ton logo, change simplement sa couleur ou choisis <b>Image seule</b> pour le remplacer. Importe un fichier, glisse-le dans l’éditeur ou colle-le avec <kbd>Ctrl</kbd> + <kbd>V</kbd>.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/colors-fr.png" width="100%" alt="Nuancier, code hexadécimal et pipette"></td>
<td><strong>Accorder les couleurs</strong><p>Choisis une teinte, saisis un code comme <code>#B384FF</code> ou utilise la pipette. <b>Depuis le logo</b> sélectionne une couleur de ton image.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/position.png" width="100%" alt="Petite manette en bas à droite puis grande manette centrée"></td>
<td><strong>Placer le logo</strong><p>Fais glisser la manette et tourne la molette pour l’agrandir sans changer la taille du dossier. Le bouton à droite du curseur recentre le logo. Tu peux mémoriser sa taille et sa position.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/variants.png" width="100%" alt="Clap de cinéma en quatre styles"></td>
<td><strong>Comparer les styles</strong><p>Passe de <b>Original</b> à <b>Vif</b>, <b>Duo</b> ou <b>Mono</b>. Les quatre miniatures montrent le résultat sur ta propre icône.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/sizes.png" width="100%" alt="Casque sur un dossier rose à plusieurs résolutions"></td>
<td><strong>Vérifier la lisibilité</strong><p>Les aperçus de 16, 32, 48 et 64 px se mettent à jour pendant les réglages. Si le casque se distingue mal à 16 px, agrandis-le avant d’exporter.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/export-fr.png" width="170" alt="Menu des formats d’export"></td>
<td><strong>Exporter en ICO, PNG, WebP ou JPEG</strong><p>Clique sur <b>ICO</b> pour réunir dix tailles de 16 à 256 px dans un fichier Windows. La flèche ouvre les autres formats. PNG et WebP conservent la transparence. JPEG ajoute un fond blanc.</p></td>
</tr>
<tr>
<td width="36%" align="center"><img src="assets/apply.png" width="100%" alt="Dossier jaune puis dossier bleu avec une fenêtre de code"></td>
<td><strong>Appliquer et restaurer sous Windows</strong><p>Clique sur <b>Appliquer au dossier</b> et vérifie le chemin avant de confirmer. <b>Restaurer l’original</b> retire la personnalisation créée par IconTools. Les icônes restent en place après désinstallation.</p></td>
</tr>
</table>

<details>
<summary>Voir les aperçus dans l’éditeur</summary>

<p align="center"><img src="assets/preview-fr.png" width="415" alt="Manette et aperçus dans l’éditeur"></p>
</details>

## Retoucher le logo

Pour garder le blanc de la manette, commence par **Retirer le fond blanc**. L’outil cible le fond relié aux bords. Si une partie du dessin disparaît, ouvre **Retoucher**.

![Manette sur fond transparent avec le réglage de tolérance de l’outil Effacer une zone](assets/retouch-fr.png)

- **Restaurer** récupère les zones effacées. **Gomme** enlève les résidus. Ajuste la brosse avec la molette.
- **Effacer une zone** supprime la couleur à l’endroit du clic et dans les pixels voisins similaires. Réduis la tolérance pour préserver les nuances proches.
- **Pixel** permet de corriger un point à la fois. Zoome pour afficher la grille.

## Démarrer sous Windows

Choisis le français, l’anglais ou l’espagnol dans l’installateur. Tu peux changer de langue dans l’éditeur. Ouvre IconTools depuis le menu Démarrer ou, si tu as activé le menu contextuel, fais un clic droit sur un dossier puis choisis **Afficher plus d’options → IconTools**.

### Compatibilité et limites

- Windows x64 avec .NET Framework 4.8 et Microsoft Edge WebView2 Runtime. L’installateur est non signé. Le ZIP fonctionne sans installation et sans ajouter de menu contextuel.
- L’édition et l’export fonctionnent aussi dans le navigateur. Ouvre `index.html` avec `languages.js` et `studio.css` dans le même répertoire.
- La vue **Avant et après** montre le dossier sélectionné avant toute écriture. **Retour** conserve ton travail sans modifier le dossier. En cas de refus, consulte l’historique de protection dans **Sécurité Windows**.
- L’application Windows modifie un dossier local à la fois. Les emplacements protégés, les racines de disque, les liens de dossier et les dossiers avec un autre `desktop.ini` peuvent être refusés. Si Windows bloque l’écriture, exporte un ICO et utilise les propriétés du dossier.

<details>
<summary><strong>Fonctionnement technique et compilation</strong></summary>


Le moteur Canvas compose le dossier et le logo localement. La fenêtre C# communique avec WebView2. Les fichiers cachés `desktop.ini` et `.icontools.ico` restent dans le dossier après désinstallation. Pour les retirer depuis l’application, restaure l’original avant de désinstaller.

Pour compiler, utilise PowerShell 7 sous Windows x64, le SDK .NET 8, le compilateur .NET Framework et Inno Setup 6 avec `ISCC.exe` dans le PATH. Le script restaure le SDK WebView2 via NuGet si nécessaire.

```powershell
./windows/build.ps1
```

</details>

[Source Windows](windows/IconTools.cs) · [Licence MIT](LICENSE)
