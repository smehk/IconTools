<p align="center"><a href="README.md">English</a> · <a href="README.fr.md">Français</a></p>

<p align="center"><img src="assets/IconTools.svg" width="88" alt="IconTools"></p>
<h1 align="center">IconTools</h1>
<p align="center">Personnalise tes dossiers Windows et exporte tes icônes.</p>

![Six dossiers personnalisés](assets/examples.png)

<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.3.0/IconTools-0.3.0-Setup-x64.exe"><img src="assets/setup-fr.svg" width="268" alt="Télécharger pour Windows"></a></p>
<p align="center"><a href="https://github.com/smehk/IconTools/releases/download/v0.3.0/IconTools-0.3.0-Windows-x64.zip">ZIP portable</a> · <a href="https://github.com/smehk/IconTools/releases/tag/v0.3.0">Notes de version</a> · Créé par <a href="https://github.com/smehk">@smehk</a></p>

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

### Retrouver un logo ou modifier une icône

Ouvre le dossier par clic droit ou utilise **Choisir un dossier**. IconTools recherche les images et les icônes des applications dans le dossier et ses sous-dossiers, sans lancer les programmes. Survole une proposition pour voir son chemin, puis clique dessus pour la réutiliser. Le bouton à côté du nom du dossier relance la recherche.

La recherche affiche jusqu’à 32 propositions. Elle ignore les liens, les fichiers hors connexion et les images de plus de 8 Mio. Sur un dossier volumineux, utilise **Importer** si un fichier manque.

Depuis la version 0.3, le dernier montage de chaque dossier est conservé localement dans `%LOCALAPPDATA%\IconTools\Edits` avec le logo, les retouches et les réglages. **Restaurer l’original** efface ce montage. Si le dossier a changé de chemin, si le montage manque ou si l’icône vient d’une ancienne version, elle s’ouvre comme une image unique. Choisis **Dossier** ou un autre logo pour la recomposer.

### Ce qui change dans ton dossier

Dans **Avant et après**, vérifie le chemin et l’aperçu. **Retour** conserve tes réglages sans toucher au dossier. Quand tu confirmes avec **Appliquer**, IconTools enregistre l’image dans `.icontools-….ico` et indique à Windows où la trouver dans `desktop.ini`.

> [!NOTE]
> Ces deux fichiers cachés permettent de garder l’icône après désinstallation. Si tu préfères retrouver l’icône d’origine, utilise **Restaurer l’original** avant de désinstaller IconTools.

### Dépannage

| Problème | Que faire ? |
| --- | --- |
| Écriture refusée, notamment dans Documents | Vérifie tes droits d’écriture, puis consulte **Sécurité Windows → Historique de protection**. Si Windows a bloqué IconTools et que tu fais confiance à cette copie, suis le [guide Microsoft sur l’accès contrôlé aux dossiers](https://support.microsoft.com/fr-fr/windows/security/threat-malware-protection/virus-and-threat-protection-in-the-windows-security-app) pour autoriser uniquement `IconTools.exe`. Garde la protection activée. |
| Configuration existante détectée | Évite de supprimer `desktop.ini`. IconTools préserve les fichiers qu’il ne reconnaît pas. Tu peux exporter un **ICO** et le choisir dans **Propriétés → Personnaliser → Changer d’icône** si cette option est disponible. |
| Dossier refusé | Choisis un dossier local à la fois. Les racines de disque, les chemins réseau UNC et les liens symboliques ne sont pas pris en charge. |
| Ancienne icône toujours visible | Actualise le dossier parent avec **F5**. Si nécessaire, ferme puis rouvre la fenêtre de l’Explorateur. |
| IconTools absent du clic droit | Vérifie **Afficher plus d’options**. Si nécessaire, relance l’installateur et coche l’option du menu contextuel. Le ZIP portable ne crée pas cette entrée. |

### Compatibilité et limites

- Windows x64 avec .NET Framework 4.8 et Microsoft Edge WebView2 Runtime. L’installateur est non signé. Le ZIP fonctionne sans installation et sans ajouter de menu contextuel.
- L’édition et l’export fonctionnent aussi dans le navigateur. Ouvre `index.html` avec `languages.js` et `studio.css` dans le même répertoire.

<details>
<summary><strong>Fonctionnement technique et compilation</strong></summary>


Le moteur Canvas compose le dossier et le logo localement. La fenêtre C# communique avec WebView2.

Pour compiler, utilise PowerShell 7 sous Windows x64, le SDK .NET 8, le compilateur .NET Framework et Inno Setup 6 avec `ISCC.exe` dans le PATH. Le script restaure le SDK WebView2 via NuGet si nécessaire.

```powershell
./windows/build.ps1
```

</details>

[Source Windows](windows/IconTools.cs) · [Licence MIT](LICENSE)
