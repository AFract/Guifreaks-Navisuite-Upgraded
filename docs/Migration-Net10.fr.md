# Migration .Net 10

*English version: [Migration-Net10.md](Migration-Net10.md).*

Page de suivi de la migration de **Guifreaks Navisuite** de .NET Framework 4.0 vers **.NET 10** (`net10.0-windows`).

**Sommaire**
1. [Questions de départ](#1-questions-de-départ)
2. [Constats initiaux](#2-constats-initiaux)
3. [Arbitrages et décisions](#3-arbitrages-et-décisions)
4. [Plan de migration](#4-plan-de-migration)
5. [Avancement et constats en cours de migration](#5-avancement-et-constats-en-cours-de-migration)
6. [Version, préfixe et licence (D10 à D12)](#6-version-préfixe-et-licence-d10-à-d12)

> **Renommage (lot 8)** : depuis le lot 8, les projets, assemblies et espaces de noms s'appellent `AFract.*` (D11). Les chemins `Guifreaks.*` cités aux §2 et §5 sont ceux d'avant le renommage.
>
> Les constats reposent sur une **analyse statique** du code (commit `6bafe84`), sans compilation avec le SDK .NET 10. Les durées sont des **estimations**, pas des mesures.

---

## 1. Questions de départ

Demandes formulées par le propriétaire du dépôt au lancement de l'évaluation :

- **Évaluer le coût** de la conversion du projet en .NET 10.
- **Lister les détails techniques** : incompatibilités, sécurité, etc., en particulier l'usage de **BinaryFormatter**.
- **Règle de travail** : travailler sur une branche dédiée ; **jamais de merge ni de push vers `master`**.

---

## 2. Constats initiaux

Constats établis **avant** les arbitrages du §3. Ils sont conservés tels quels pour garder la trace du raisonnement. Les arbitrages en modifient certains (voir §3).

### 2.1 État actuel

| Projet | Type | Fichiers .cs | Lignes | Cible |
|---|---|---|---|---|
| Guifreaks.Common | Bibliothèque | 21 | ~2 230 | .NET Framework 4.0 |
| Guifreaks.Navisuite | Bibliothèque (contrôles) | 45 | ~9 700 | .NET Framework 4.0 |
| Guifreaks.Design | Designers Visual Studio | 5 | ~550 | .NET Framework 4.0 |
| Guifreaks.NavisuiteDemo | Application WinForms (x86) | 6 | ~1 040 | .NET Framework 4.0 |
| Guifreaks.Installer | MSI WiX 3 (`.wixproj`) | – | – | – |

- Projets au format MSBuild « ancien » (`ToolsVersion="4.0"`), avec des restes de ClickOnce et des bootstrappers .NET 3.5.
- Pas de NuGet, pas de dépendances tierces : seulement System, System.Drawing, System.Windows.Forms, System.Design et System.Xml.
- Le code se compose surtout de contrôles WinForms dessinés en GDI+ (`System.Drawing`, `ToolStrip`, `ProfessionalColorTable`). Ces API sont prises en charge par .NET 10 sous Windows (`net10.0-windows`).
- Aucune API WinForms retirée de .NET Core n'est utilisée (`ContextMenu`, `MainMenu`, `MenuItem`, `StatusBar`, `ToolBar`, `DataGrid` : 0 occurrence).

### 2.2 Points bloquants et incompatibilités

#### 2.2.1 BinaryFormatter et sérialisation héritée

| Emplacement | Constat | Impact sous .NET 10 | Action proposée |
|---|---|---|---|
| `NavisuiteDemo/FormMain.resx` : `imageListLarge.ImageStream` et `imageListSmall.ImageStream` | Données `application/x-microsoft.net.object.binary.base64`, c'est-à-dire un `ImageListStreamer` sérialisé par BinaryFormatter | L'implémentation de BinaryFormatter est retirée depuis .NET 9 : elle lève `PlatformNotSupportedException`. WinForms (.NET 9 et suivants) décode lui-même certains types connus des resx, dont `ImageListStreamer`, sans BinaryFormatter. **À confirmer par un build et un lancement réels.** À la compilation, le SDK peut demander `System.Resources.Extensions` ou `GenerateResourceUsePreserializedResources`. | Recommandé : supprimer les `ImageStream` et charger les images de l'ImageList depuis des PNG intégrés. Le resx ne contient alors plus aucune donnée BinaryFormatter. Ce problème ne touche que la démo. |
| `Guifreaks.Design/Design/NaviBarToolboxItem.cs` | `[Serializable]` et constructeur `(SerializationInfo, StreamingContext)` (sérialisation ISerializable) | Avertissement d'obsolescence SYSLIB0051. La sérialisation des ToolboxItem par formatter n'a plus de sens avec le designer hors processus. | **Code mort** : l'attribut `ToolboxItem(...NaviBarToolboxItem...)` est commenté dans `NaviBar.cs:48`. → Supprimer la classe. |
| Autres `.resx` (7 fichiers) | Les mentions `Bitmap1` et `Icon1` en `binary.base64` ne sont **que le commentaire d'exemple** de l'en-tête resx standard, pas des données | Aucun | Aucune |

**Sécurité** : BinaryFormatter est déconseillé parce qu'il permet l'exécution de code à la désérialisation de données non fiables. Ici, le seul usage réel est une ressource compilée dans l'assembly, donc une source de confiance. Le risque d'exploitation est faible. Il faut néanmoins supprimer ces données, car leur maintien bloque ou complique le build et le runtime sous .NET 9 et suivants.

#### 2.2.2 XmlSerializer et `sgen`

- `Guifreaks.Navisuite.csproj` contient une étape post-build qui appelle `sgen.exe` pour générer `Guifreaks.Navisuite.XmlSerializers.dll` (type `NaviBarSettings`). `sgen.exe` est un outil .NET Framework : il ne fonctionne pas avec un projet .NET 10.
- La démo référence cette DLL par un `HintPath` vers `..\Guifreaks.Navisuite\bin\Debug\...`, un chemin de **Debug** même en Release. C'est fragile, et la DLL est committée dans `Bin/`.
- **Action** : supprimer l'étape `sgen`. Dans la démo, remplacer `NaviBarSettingsSerializer` par `new XmlSerializer(typeof(NaviBarSettings))`. Le gain de performance de sgen est négligeable pour un fichier de réglages.
- **Sécurité** : XmlSerializer travaille sur un type fixe (`NaviBarSettings`), sans polymorphisme ni `XmlInclude`. Aucun risque de type BinaryFormatter. Pas de DTD utilisée. Rien à signaler au-delà d'une validation des valeurs chargées (par exemple `VisibleButtons` négatif).

#### 2.2.3 Code Access Security (CAS)

- `[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]` sur `NaviBarToolboxItem` : la CAS n'existe plus dans .NET Core et suivants (SYSLIB0003, sans effet). Elle disparaît avec la suppression de la classe.

#### 2.2.4 Designers Visual Studio (`Guifreaks.Design`) : principal risque

- `NaviBarDesigner`, `NaviBandDesigner` et `NaviGroupDesigner` dérivent de `ParentControlDesigner`. Ils utilisent `DesignerVerb`, `ISelectionService`, `IComponentChangeService` et `IDesignerHost`, et surchargent `WndProc`.
- `LargeImageIndexEditor` et `SmallImageIndexEditor` (`Guifreaks.Common`) sont des `UITypeEditor` avec une interface déroulante.
- Pour les projets .NET (Core, 5+), Visual Studio utilise le **designer WinForms hors processus**. Les designers et les éditeurs de type qui affichent une interface doivent en général être adaptés avec le **WinForms Designer SDK** (`Microsoft.WinForms.Designer.SDK`), en séparant client et serveur. Les `ControlDesigner` simples fonctionnent souvent côté serveur, mais **il faut le vérifier dans Visual Studio**. Ce n'est pas possible sous Linux ni en CI.
- Les attributs `Designer("Guifreaks.Design.NaviBarDesigner, Guifreaks.Design, Version=2.0.0.0, PublicKeyToken=86dab5aa2dd98116")` sont des chaînes. Elles doivent rester cohérentes avec la version et la clé de l'assembly, faute de quoi le designer est ignoré silencieusement.
- **Option** : livrer d'abord les contrôles sans support de conception avancé (les contrôles restent utilisables en code et dans le designer de base), puis porter les designers dans un second temps.

#### 2.2.5 P/Invoke (`Guifreaks.Common/NativeMethods.cs`) : problème 64 bits

La démo cible actuellement **x86**. Un projet `net10.0-windows` tourne par défaut en **x64**, ce qui révèle des signatures incorrectes :

| Signature actuelle | Problème | Correction |
|---|---|---|
| `int SendMessage(IntPtr, int msg, int wParam, IntPtr lParam)` | `WPARAM` et `LRESULT` ont la taille d'un pointeur : troncature en x64 | `IntPtr SendMessage(IntPtr, uint, IntPtr, IntPtr)` |
| `int PostMessage(IntPtr, int, int wParam, IntPtr)` | Même problème pour `wParam` ; le retour est un `BOOL` | `bool PostMessage(IntPtr, uint, IntPtr, IntPtr)` |
| `void keybd_event(byte, byte, int, int dwExtraInfo)` | `dwExtraInfo` est un `ULONG_PTR`. L'API est en outre remplacée par `SendInput` côté Win32. | `UIntPtr dwExtraInfo`, ou passer à `SendInput` |
| `CharSet.Auto` | Implicite | `CharSet.Unicode` explicite, ou `[LibraryImport]` (génération à la compilation) |

Avec les appels actuels (petites valeurs), la troncature n'a probablement pas d'effet visible. Les signatures restent incorrectes et doivent être corrigées.

**Sécurité / robustesse** : `PopupWindowHelper` simule des frappes Tab et Shift+Tab via `keybd_event` pour déplacer le focus. L'entrée synthétique est globale : elle part vers la fenêtre au premier plan, pas forcément la nôtre. Elle peut aussi être bloquée par UIPI. À remplacer par `SelectNextControl` ou `Form.ProcessTabKey`.

#### 2.2.6 Affichage : DPI et polices

- .NET Core 3.0 et suivants ont changé la police par défaut de WinForms (Microsoft Sans Serif 8,25 pt → Segoe UI 9 pt). Le mode High DPI est configurable (`ApplicationConfiguration.Initialize` / `Application.SetHighDpiMode`).
- Le moteur de mise en page (`NaviLayoutEngineOffice`, environ 800 lignes et plus) emploie des dimensions en pixels et des polices codées en dur (`new Font("Arial", 11F, ...)`).
- **Risque** : régressions visuelles (textes tronqués, décalages). On peut garder l'ancienne police avec `Application.SetDefaultFont(new Font("Microsoft Sans Serif", 8.25f))`. **Un test visuel manuel sous Windows à 100 %, 150 % et 200 % est nécessaire.**

#### 2.2.7 Ressources

- `ResourceManager("Guifreaks.NaviSuite.Resources.Text", ...)` (dans `NaviOptionsForm.cs` et `NaviLayoutEngineOffice.cs`) a un **S majuscule**, alors que le RootNamespace est `Guifreaks.Navisuite`. Cela fonctionne grâce à la recherche insensible à la casse de `ResourceManager`, mais c'est fragile. Utiliser plutôt la classe générée `Text.ResourceManager`.
- Les ressources satellites (`ar`, `nl-nl`) sont reprises automatiquement par le SDK.

#### 2.2.8 Signature, binaires et installeur

- **Les clés privées de signature (`Key.snk`) sont committées dans 4 projets** et le dépôt est public : n'importe qui peut produire une assembly portant la même identité forte. .NET Core et suivants ne **valident pas** les noms forts, qui ne servent plus que d'identité. Ce n'est pas une faille exploitable en soi, mais il ne faut jamais réutiliser cette clé ailleurs. Options : garder la clé pour la compatibilité binaire, ou supprimer la signature.
- `Bin/` contient des binaires compilés (`.dll`, `.exe`, `.msi`, `.cab`, `.wixpdb`) qui ne correspondent pas forcément aux sources. À supprimer du dépôt et à générer par CI.
- Installeur **WiX 3** : WiX 3 est en fin de vie. Il installait les DLL pour Visual Studio et .NET Framework. Pour une bibliothèque .NET 10, la distribution normale est un **package NuGet**, qui sait aussi transporter les designers hors processus. Recommandation : abandonner le MSI.

#### 2.2.9 Divers

- La classe `NaviControl` est dupliquée (`Guifreaks.Common.NaviControl` et `Guifreaks.Navisuite.NaviControl`). Ce n'est pas bloquant ; c'est une dette à clarifier.
- `Guifreaks.Navisuite` référence `System.Design, Version=2.0.0.0` sans l'utiliser dans le code d'exécution. La référence disparaît avec le passage au format SDK.
- `AnimationCache` utilise `System.Windows.Forms.Timer` : compatible.


### 2.3 Estimation initiale (avant arbitrages)

Hypothèses : une personne qui connaît WinForms, sous Windows avec Visual Studio 2026 (ou 2022 17.14+ si le SDK .NET 10 y est pris en charge, **à vérifier**). Cible `net10.0-windows`, C# moderne, `Nullable` désactivé au départ.

| # | Lot | Estimation | Incertitude |
|---|---|---|---|
| 1 | Conversion des 4 csproj au format SDK (`net10.0-windows`, `UseWindowsForms`), solution `.slnx` ou `.sln`, suppression de ClickOnce, des bootstrappers et de `sgen` | 0,5 – 1 j | faible |
| 2 | Suppression de la sérialisation héritée : resx `ImageStream`, `NaviBarToolboxItem`, CAS, XmlSerializers.dll | 0,5 j | faible |
| 3 | Correction des erreurs et avertissements de compilation (SYSLIB*, analyseurs) | 0,5 – 1 j | moyenne (pas de build réalisé) |
| 4 | Correction des P/Invoke (x64) et remplacement de `keybd_event` | 0,5 j | faible |
| 5 | Tests visuels et correction des régressions DPI/police (démo, 3 niveaux de DPI, RTL arabe) | 1 – 3 j | **élevée** |
| 6 | Portage des designers vers le designer hors processus (SDK) | 2 – 5 j | **élevée** |
| 7 | Package NuGet, CI GitHub Actions (build Windows), nettoyage de `Bin/` et de l'installeur | 1 – 2 j | moyenne |
| | **Total sans portage des designers (lot 6 exclu)** | **≈ 4 – 8 j** | |
| | **Total complet** | **≈ 6 – 13 j** | |

Ce sont des ordres de grandeur, établis à partir de la taille du code (~13 500 lignes) et des points ci-dessus. Seul un premier build réel sous .NET 10 permettra de resserrer la fourchette des lots 3, 5 et 6.


---

## 3. Arbitrages et décisions

| # | Remarque du propriétaire | Décision | Conséquence sur les constats |
|---|---|---|---|
| D1 | L'installeur présent dans l'application n'est pas nécessaire : il suffit de référencer les DLL dans les projets qui s'en servent. | **Décommissionner** `Guifreaks.Installer` (WiX 3), le MSI et les binaires de `Bin/`. | §2.2.8 : le portage de WiX 3 est abandonné. |
| D2 | La sérialisation (`sgen.exe`, BinaryFormatter…) peut être remplacée par ce qui est natif. Le composant sert à afficher des informations en temps réel, **sans persistance** : aucune ancienne donnée sérialisée à relire après la migration. | Supprimer BinaryFormatter, `sgen` et la sérialisation ISerializable **sans compatibilité ascendante**. Utiliser `XmlSerializer` natif (ou `System.Text.Json`) là où c'est utile. | §2.2.1 et §2.2.2 : coût réduit, aucun format à préserver. Remarque : le designer de Visual Studio (y compris pour .NET 10) enregistre toujours les `ImageList` sous forme d'`ImageStream` au format `binary.base64` (exemple : `FormImageListTest.resx`, §5.4). WinForms .NET 10 les relit sans BinaryFormatter, qui reste désactivé : ce n'est pas une réintroduction de BinaryFormatter. |
| D3 | Le composant sera utilisé sur **Windows x64**. | Bibliothèques en `AnyCPU` exécutées en x64 ; démo en `x64` / `win-x64`. | §2.2.5 : la correction des P/Invoke devient **obligatoire**. |
| D4 | Les projets consommateurs **ont besoin du designer Visual Studio**. | Le portage des designers vers le designer hors processus est **dans le périmètre**. | §2.2.4 : le lot « designers » n'est plus optionnel. Principal risque du projet. |
| D5 | Le propriétaire peut générer un `.nupkg` et le publier, au moins de façon privée. L'agent n'a **pas accès** à ce flux depuis sa session. | Distribution par **package NuGet privé**. Il est nécessaire pour que Visual Studio trouve les designers. La publication et les tests dans un projet consommateur réel sont faits **par le propriétaire**. | §2.2.4 et §2.2.8 : la simple référence de DLL ne suffit probablement pas pour les designers. |
| D6 | Remplacer le `.sln` par un **`.slnx`**. | Solution `Src/AFract.Navisuite.slnx` (nommée `Guifreaks.Navisuite.slnx` jusqu'au lot 8 ; format XML de Visual Studio 2022 17.13+ / VS 2026 et du SDK .NET 9+). L'ancien `.sln` est supprimé. | Lot 1. |
| D7 | Utiliser un **`Directory.Build.props`** et un **`Directory.Packages.props`**. | `Src/Directory.Build.props` regroupe les paramètres communs (cible `net10.0-windows`, WinForms, signature, métadonnées). `Src/Directory.Packages.props` active la gestion centralisée des versions NuGet (`ManagePackageVersionsCentrally`). | Lot 1. Aucun package externe à ce jour. |
| D8 | Remplacer les **`AssemblyInfo.cs`** par leur équivalent moderne. | Les 4 `Properties/AssemblyInfo.cs` sont supprimés. Titre, société, copyright et versions sont générés par le SDK depuis les propriétés MSBuild. `ComVisible(false)` passe en `<AssemblyAttribute>`. Les `Guid` d'assembly ne sont pas repris : ils ne servent qu'à l'exposition COM, non utilisée. `AssemblyVersion` est restée à 2.0.0.0 au lot 1, puis est passée à **3.0.0.0** au lot 8 (D10) ; elle est référencée par les attributs `[Designer("…")]`. | Lot 1. |
| D9 | Question 1 (issue #1) : remplacer la simulation de touches `keybd_event` ? → **solution 2 retenue**. La démo doit illustrer ce cas, et le test doit être décrit dans l'issue. | `PopupWindowHelper.ShowPopup` place le focus avec `popup.SelectNextControl(null, true, true, true, true)` : le focus est déplacé **dans le popup uniquement**. Le P/Invoke `keybd_event` est supprimé. La démo ajoute un cas de test dans la bande « Colors (B2) ». | Lot 4 terminé. Test manuel ajouté au lot 5 (§4.3 bis). |
| D10 | Prévoir un **incrément de version majeur**. | Version majeure suivante : **3.0.0**. À appliquer à `AssemblyVersion` (aujourd'hui figée à 2.0.0.0), `FileVersion` et au package NuGet (`3.0.0-preview.1` pendant la migration, puis `3.0.0`). **Les attributs `[Designer("…, Version=2.0.0.0, …")]` doivent être mis à jour en même temps**, sinon Visual Studio ne trouve plus les designers. | ✅ Fait (lot 8). |
| D11 | Envisager un **changement de préfixe** (`Guifreaks.*`). | **Préfixe retenu : `AFract`** (réponse à la question 2). `Guifreaks.*` devient `AFract.*` pour les dossiers, projets, assemblies, espaces de noms, la solution (`AFract.Navisuite.slnx`) et le package NuGet (`AFract.Navisuite`). Les **informations de copyright d'origine** sont reprises intégralement dans `Directory.Build.props` (commentaire et propriété `Copyright`). | ✅ Fait (lot 8). Changement cassant pour les projets consommateurs (§6.1). |
| D12 | **Examiner la licence** du projet original. | Premiers constats au §6.2. **Décision (réponse à la question 3)** : inclure **les deux licences** dans le package. Le `.nupkg` déclare `MIT AND BSD-3-Clause` et contient `licenses/MIT/LICENSE.txt` (copie de `LICENSE`) et `licenses/BSD-3-Clause/License.txt` (copie de `AFract.Navisuite/License.txt`), contenus vérifiés identiques aux originaux. | ✅ Fait. |
| D13 | Licence : **ne pas toucher les en-têtes**. | Les en-têtes de licence des fichiers sources (BSD 3 clauses), `LICENSE` (MIT) et les deux `License.txt` restent **inchangés**. Le renommage exclut le bloc `#region License and Copyright`. Vérifié : les 63 en-têtes sont identiques à l'original. | ✅ Appliqué au lot 8. |
| D14 | Générer un **nouveau `Key.snk`** (réponse à la question 2). | Une **clé unique** `Src/Key.snk` (RSA 2048) remplace les 4 clés d'origine. Elle est référencée par `Directory.Build.props` et partagée par toutes les assemblies. Nouveau jeton : **`6ab372b87c86c73c`**, reporté dans les attributs `[Designer]`. | ✅ Fait. La clé est **versionnée dans un dépôt public** : elle n'apporte pas de secret, ce qui est sans incidence sous .NET 10, qui ne valide pas les noms forts (identité d'assembly uniquement). |
| D15 | Visual Studio ignore les designers d'origine dans le designer hors processus (voir §5.2). Ajout d'une dépendance validé par le propriétaire. | Les trois designers de `AFract.Navisuite.Design` héritent de `Microsoft.DotNet.DesignTools.Designers.ParentControlDesigner`, du paquet **`Microsoft.WinForms.Designer.SDK` 1.6.0** (Microsoft). Référence de compilation seulement (`PrivateAssets="all"`), version dans `Directory.Packages.props`. Le paquet ne contient que des assemblies de référence : le designer de Visual Studio fournit l'implémentation. `Verbs`, `EnableDesignMode` et `GetService` existent tels quels dans la classe du SDK. Adaptations (voir §5.2) : clics sur les boutons de bande et l'en-tête de groupe par **glyphes** (`ClickGlyph`, `ClickBehavior`, `GetGlyphs`) au lieu de `WndProc` ; verbe « Add band.. » dans une transaction avec notification de modification de `Controls`. Les vignettes des éditeurs `Large/SmallImageIndex` dans la grille de propriétés sont **abandonnées** (une partie client .NET Framework serait nécessaire). | Lot 6. Compile sans avertissement ; rien du SDK dans la sortie de la démo ni dans le `.nupkg`. Validé par le propriétaire dans Visual Studio 2026 (§4.3). `AFract.Navisuite.Design` ne peut plus être chargé hors du designer de Visual Studio. |
| D16 | `AFract.Common` est ambigu avec les autres packages `AFract.*` du propriétaire. | Projet, dossier, assembly et espace de noms renommés **`AFract.Navisuite.Common`**. Le package garde son identifiant (`AFract.Navisuite`) et sa version (**3.0.0**, republiée par le propriétaire) ; son dossier `lib/` contient désormais `AFract.Navisuite.Common.dll`. | Changement cassant uniquement pour le code qui utilise directement l'espace de noms `AFract.Common` (`using AFract.Common;` → `using AFract.Navisuite.Common;`). Le numéro de version étant inchangé, l'ancienne copie 3.0.0 doit être supprimée des caches NuGet avant la restauration. |
| D17 | Même raison que D16 pour `AFract.Design`. | Projet, dossier, assembly et espace de noms renommés **`AFract.Navisuite.Design`** ; dans le package : `Design/WinForms/Server/AFract.Navisuite.Design.dll`. Les quatre chaînes `[Designer("…")]` (`NaviBar`, `NaviBand`, `NaviBandCollapsed`, `NaviGroup`) sont mises à jour : vérifié dans `AFract.Navisuite.dll` compilé, chacune désigne un type existant de `AFract.Navisuite.Design`, avec le bon nom d'assembly, la bonne version (3.0.0.0) et le bon jeton (`6ab372b87c86c73c`). Identifiant et version du package inchangés (3.0.0). | Aucun changement pour le code des projets consommateurs (les designers ne sont désignés que par ces chaînes). Les validations du §4.3 et de J4 ont été faites sous le nom `AFract.Design` : à refaire dans Visual Studio avec le package republié, après suppression de l'ancienne copie 3.0.0 des caches NuGet. |

**Structure du package NuGet** attendue d'après la documentation du WinForms Designer SDK, établie avant la migration. Structure finale, validée dans Visual Studio : §5.3 (pas de partie client, D15).

```
lib/net10.0-windows/                         → Guifreaks.Common.dll, Guifreaks.Navisuite.dll (runtime)
lib/net10.0-windows/Design/WinForms/Server/  → partie serveur des designers (Guifreaks.Design)
lib/net472/Design/WinForms/                  → partie client, seulement si un éditeur en a besoin
```

---

## 4. Plan de migration

### 4.1 Lots et estimation révisée

| # | Lot | Contenu | Estimation | Incertitude |
|---|---|---|---|---|
| 1 | Projets | Conversion des 4 csproj au format SDK (`net10.0-windows`, `UseWindowsForms`, x64) ; suppression de ClickOnce, des bootstrappers, de `sgen` et de la référence `System.Design` 2.0 | 0,5 – 1 j | faible |
| 2 | Sérialisation | Remplacement des `ImageStream` du resx de la démo par des PNG intégrés ; suppression de `NaviBarToolboxItem` (code mort), de la CAS et de `Guifreaks.Navisuite.XmlSerializers.dll` ; `new XmlSerializer(typeof(NaviBarSettings))` dans la démo | 0,25 – 0,5 j | faible |
| 3 | Compilation | Correction des erreurs et avertissements (SYSLIB*, analyseurs) ; ressources via `Text.ResourceManager` | 0,5 – 1 j | moyenne |
| 4 | Natif x64 | Signatures `SendMessage`, `PostMessage` et `keybd_event` corrigées pour le 64 bits ; remplacement de `keybd_event` par `SelectNextControl` / `ProcessTabKey` | 0,5 j | faible |
| 5 | Rendu | Tests visuels de la démo : 100 / 150 / 200 % de DPI, police par défaut, arabe (RTL) ; corrections de mise en page | 1 – 3 j | **élevée** |
| 6 | Designers | Portage de `NaviBarDesigner`, `NaviBandDesigner`, `NaviGroupDesigner` et des éditeurs `Large/SmallImageIndexEditor` vers le designer hors processus | 2 – 5 j | **élevée** |
| 7 | Livraison | Suppression de `Src/Guifreaks.Installer/` et de `Bin/` ; configuration du `.nupkg` (structure ci-dessus) ; test dans un projet consommateur | 0,75 – 1,5 j | moyenne |
| | | **Total** | **≈ 5,5 – 12,5 j** | |

### 4.2 Ordre et jalons

| Jalon | Lots | Critère de fin |
|---|---|---|
| J1 : ça compile | 1, 2, 3 | La solution compile en `net10.0-windows` sans BinaryFormatter, `sgen` ni WiX. |
| J2 : ça tourne | 4, 5 | La démo démarre en x64 et l'affichage est validé aux 3 niveaux de DPI et en RTL. |
| J3 : designer OK | 6 | Les contrôles fonctionnent dans le designer Visual Studio (voir 4.3). |
| J4 : livré | 7 | Le `.nupkg` privé est publié et utilisé par un projet consommateur réel. |

### 4.3 Validation du designer (J3)

Validé dans Visual Studio 2026, avec la démo (référence de projet) puis avec le package NuGet :
- [x] ajout de `NaviBar` depuis la boîte à outils ;
- [x] verbe « Add band.. » : la bande est créée, enregistrée dans `*.Designer.cs` et annulable. Avec `VisibleLargeButtons = 0` (valeur par défaut) et sans texte ni image, son bouton est un petit bouton vide en bas de la barre : comportement d'origine du contrôle ;
- [x] clic sur le bouton d'une bande : la bande est sélectionnée et activée ;
- [x] clic sur l'en-tête d'un groupe sélectionné : `Expanded` bascule ;
- [x] contrôle déposé dans une bande : placé dans sa `ClientArea` ;
- [x] liste déroulante de `LargeImageIndex` / `SmallImageIndex` (convertisseurs, côté serveur), avec `FormImageListTest` (§5.4) : index proposés, icône du bouton mise à jour. La vignette d'aperçu dans la grille est abandonnée (D15) ;
- [x] avec le package NuGet `AFract.Navisuite` 3.0.0, dans un projet consommateur réel qui utilisait la version d'origine (J4) : formulaire existant rechargé sans erreur, designer et exécution validés par le propriétaire. Journal du designer : `AFract.Design` chargé depuis le package (`Design/WinForms/Server`) alors que le projet ne le référence pas, `NaviBarDesigner` et `NaviBandDesigner` résolus sans repli, aucune erreur ni avertissement.

### 4.3 bis Test du focus dans le popup de bande (D9)

Dans la démo, sous Windows :
1. Décocher **« Block opening of band Colors (B2) »**, puis activer la bande **« Colors (B2) »** (active au démarrage). Case cochée, la démo annule toute activation de cette bande et l'explique par un message : démonstration d'origine de l'annulation par `ActiveBandChanging` (message d'origine : « Test succeeded »).
2. Réduire la barre (case *Collapsed* ou bouton de réduction).
3. Cliquer sur la zone réduite de la barre : la bande s'ouvre dans un **popup**.
- [ ] Le champ **« First field »** a le focus (curseur visible) ; l'indicateur affiche `Focus: textBoxPopupFirst`.
- [ ] **Tab** passe à « Second field » puis à « OK » ; **Maj+Tab** revient en arrière.
- [ ] La barre de titre de la fenêtre principale **reste active** pendant que le popup est ouvert.
- [ ] Clic en dehors du popup, ou bascule vers une autre application (Alt+Tab) : le popup se **ferme**.
- [ ] Aucune frappe n'est envoyée à une autre fenêtre (régression impossible avec l'ancien `keybd_event`, à confirmer).
- [ ] Même test avec la case **« Right to left »** cochée : le popup s'ouvre à gauche de la barre.

### 4.4 Répartition

| Qui | Quoi |
|---|---|
| Agent (sur une branche, jamais sur `master`) | Lots 1 à 4 et 7 (code et configuration du package) ; préparation du lot 6 |
| Propriétaire | Compilation et tests sous Windows / Visual Studio (J2, J3) ; génération et publication du `.nupkg` privé (J4) ; merge vers `master` |

### 4.5 Risques ouverts

- ~~**Designer hors processus**~~ : les designers d'origine étaient ignorés par Visual Studio (§5.2) ; portés sur le WinForms Designer SDK (D15), ils sont validés avec la démo et avec le package dans un projet consommateur (J4).
- ~~**Package NuGet**~~ : structure validée avec le package 3.0.0 : Visual Studio charge `AFract.Design` depuis `Design/WinForms/Server`.
- ~~**Build .NET 10 non réalisé**~~ : build réalisé (§5), en CLI comme avec le MSBuild de Visual Studio 2026.
- ~~**Clés `Key.snk` publiques**~~ : remplacées par une clé unique (D14), jeton `6ab372b87c86c73c`. Elle reste publique : ne jamais la réutiliser ailleurs.

---

## 5. Avancement et constats en cours de migration

Build réalisé d'abord avec le **SDK .NET 10.0.115** (Linux, `EnableWindowsTargeting`), puis sous Windows avec le SDK .NET 11.0.100 et le **MSBuild de Visual Studio 2026**. Ce dernier a révélé l'erreur AL1078 (§5.2), invisible en `dotnet build`. Le **designer** est validé dans Visual Studio 2026 (§4.3) ; reste la validation visuelle du lot 5.

### 5.1 État des lots

Ajout : **lot 8**, version majeure et préfixe (D10, D11), estimé à 0,5 – 1 j. ✅ **Fait** (voir §6.3).


| Lot | État | Commit(s) |
|---|---|---|
| 1 : projets SDK, `.slnx`, `Directory.*.props`, suppression des `AssemblyInfo.cs` | ✅ fait | `5a73604`, `81cea29` |
| 2 : sérialisation héritée | ✅ fait | `c8f3688` |
| 3 : compilation propre | ✅ fait : **0 avertissement, 0 erreur** (Release, build complet) | `dc35676` |
| 4 : P/Invoke x64 et `keybd_event` | ✅ fait (`keybd_event` remplacé par `SelectNextControl`, D9) | `dc35676`, voir l'historique |
| 5 : validation visuelle | ⏳ à faire **par le propriétaire**, sous Windows | – |
| 6 : designers | ✅ portés sur le WinForms Designer SDK (D15), validés avec la démo et avec le package (J4) | lot 7, D15 |
| 7 : installeur, `Bin/`, package NuGet | ✅ fait ; package 3.0.0 publié par le propriétaire et validé dans un projet consommateur réel (J4) | voir l'historique de la branche |
| 8 : version majeure et préfixe `AFract` (D10, D11) | ✅ fait (§6.3) | `dd9fa79` |

### 5.2 Constats nouveaux (non visibles à l'analyse statique)

| Constat | Traitement |
|---|---|
| **WFO1000** (analyseur WinForms .NET 9+, en **erreur**) : 12 propriétés publiques ou internes de contrôles n'indiquent pas leur sérialisation dans le designer. | `[DesignerSerializationVisibility]` explicite, **à comportement identique** : `Visible` pour les 10 publiques, `Hidden` pour `Order` et `OriginalOrder` (internes, jamais sérialisées). |
| **WFDEV004** : `Form.Closed` obsolète. | Remplacé par `Form.FormClosed` (`PopupWindowHelper`). |
| **CA5369** (sécurité) : `XmlSerializer.Deserialize(TextReader)` dans la démo. | Lecture via `XmlReader.Create(...)` : DTD interdites. |
| **NU1012** : le dossier `lib/` du package doit inclure la version de plateforme. | `lib/net10.0-windows7.0/` (valeur par défaut de `net10.0-windows`). |
| **NETSDK1187** : culture `nl-nl` non normalisée. | `Text.nl-nl.resx` renommé en `Text.nl-NL.resx`. |
| Jeton de clé publique de `Guifreaks.Design` après migration. | Vérifié : **v2.0.0.0, jeton `86dab5aa2dd98116`**, identique aux attributs `[Designer("…")]`. Depuis D10 et D14 : v3.0.0.0, jeton `6ab372b87c86c73c`. |
| **AL1078** sous le MSBuild de Visual Studio (« Erreur lors de la signature de l'assembly -- Accès refusé ») : les satellites `ar` et `nl-NL` de `AFract.Navisuite` y sont produits par `al.exe` (outil .NET Framework), qui échoue à signer avec `Key.snk`. `dotnet build` n'est pas touché : il les produit avec Roslyn. | `GenerateSatelliteAssembliesForCore=true` dans `Directory.Build.props` : Roslyn produit les satellites dans les deux cas. Vérifié : satellites en v3.0.0.0, jeton `6ab372b87c86c73c`. |
| **Satellites absents du package** sur un `dotnet pack` à partir d'un dépôt propre : le joker `*\AFract.Navisuite.resources.dll` était évalué au chargement du projet de packaging, avant le build. Un second pack les incluait. | Inclusion déplacée dans une cible exécutée avant `_GetPackageFiles` (`IncludeSatelliteAssemblies`). Vérifié : `ar/` et `nl-NL/` présents après un pack sur sortie vide. |
| **Designer de `FormMain` (démo)** : `FileNotFoundException` sur `AFract.Design` puis « Could not determine a valid designer type » pour `NaviBarDesigner`, `NaviBandDesigner`, `NaviGroupDesigner`. Les attributs `[Designer("…")]` ne désignent l'assembly que par une chaîne : rien ne copiait `AFract.Design.dll` dans la sortie de la démo, où le designer hors processus cherche les assemblies du projet. | `ProjectReference` vers `AFract.Design` dans la démo. Un projet consommateur du package n'en a pas besoin (`Design/WinForms/Server`). Vérifié : DLL présente en sortie et chargée par le designer de Visual Studio. |
| **Designers remplacés par un designer générique** dans Visual Studio : pas de verbe « Add band.. », contrôles déposés dans la bande au lieu de sa zone cliente, pas de bascule de bande au clic. Journal du designer (niveau Verbose) : `Falling back to 'Microsoft.DotNet.DesignTools.Designers.ParentControlDesigner' for 'AFract.Design.NaviBarDesigner'`, idem pour `NaviBandDesigner` et `NaviGroupDesigner`. Le designer hors processus ne reprend pas les designers dérivés de `System.Windows.Forms.Design.ParentControlDesigner`. Hors de Visual Studio, dans une `DesignSurface` .NET 10, ces mêmes designers fonctionnaient (verbe compris). | Classe de base du WinForms Designer SDK (D15). Journal : les designers sont résolus, plus de « Falling back ». |
| **Clics sans effet** sur les boutons de bande et l'en-tête des groupes, même avec les designers du SDK. Le designer hors processus traite la souris dans son `BehaviorService` et ne transmet pas les clics à la fenêtre du contrôle : le `WndProc` des designers (interception de `WM_LBUTTONUP`) ne les reçoit jamais, même en surchargeant `GetHitTest`. | Glyphes : `GetGlyphs` ajoute un `ClickGlyph` par bouton de bande visible (`NaviBarDesigner`) et sur l'en-tête du groupe quand il est la sélection principale (`NaviGroupDesigner`, règle d'origine : un premier clic sélectionne) ; `ClickBehavior` exécute l'action au clic gauche. Le code `WndProc` est supprimé. Validé dans Visual Studio. |
| **« Add band.. » non annulable** (`UndoUnitDiscarded` dans le journal) : la bande était créée hors transaction. | Transaction `DesignerTransaction` et `RaiseComponentChanging` / `RaiseComponentChanged` sur `Controls`. |
| **Plantage de Visual Studio** à la recompilation avec un formulaire ouvert : `NullReferenceException` dans `DesignerHost.BeginLoad` au redémarrage du processus du designer, barre invisible ensuite. Pile entièrement dans Visual Studio. | Fermer le formulaire avant de recompiler. |
| **Menu d'options en arabe** dans la démo : `FormMain` d'origine forçait `CurrentUICulture = new CultureInfo("ar")` au démarrage. Le composant a l'anglais pour langue neutre (`Text.resx`), plus `ar` et `nl-NL`. | Ligne supprimée : les textes suivent la langue d'affichage de Windows (anglais à défaut de traduction). Le RTL se teste par la case « Right to left » ; la traduction arabe, avec Windows en arabe. |
| Éditeurs `LargeImageIndexEditor` / `SmallImageIndexEditor` : ils dessinent la vignette de l'image à gauche de la valeur dans la grille de propriétés (`PaintValue`). Ce dessin est fait **par Visual Studio** (.NET Framework), qui ne peut pas charger `AFract.Navisuite.Common` (.NET 10) : `TypeResolution: type = AFract.Navisuite.Common.LargeImageIndexEditor not found`, sans le préfixe du processus serveur. | Vignette **abandonnée** : il faudrait une partie client .NET Framework (projet net472, `Microsoft.DotNet.DesignTools.Client`, dossier client du package), disproportionnée pour un aperçu. La valeur reste modifiable (liste déroulante des convertisseurs, côté serveur) et le bouton de la bande, dessiné par le contrôle, affiche l'image. |

### 5.3 Package NuGet

Projet `Src/AFract.Navisuite.Package` (packaging seul).
**Pourquoi un projet séparé plutôt que le packaging dans `AFract.Navisuite`** : le package regroupe les sorties de trois projets, dont `AFract.Navisuite.Design`. Or `AFract.Navisuite.Design` référence `AFract.Navisuite` (les designers manipulent `NaviBar` et `NaviBand`), tandis que `AFract.Navisuite` ne connaît ses designers que par les chaînes des attributs `[Designer("…")]`.
- Empaqueter depuis `AFract.Navisuite` obligerait à faire compiler `AFract.Navisuite.Design` avant le pack : une `ProjectReference` vers lui serait **circulaire**, et l'appel de la tâche `MSBuild` sur `AFract.Navisuite.Design` reviendrait à recompiler `AFract.Navisuite` depuis lui-même (déduit du fonctionnement de MSBuild, non testé).
- Le contournement, aller chercher `AFract.Navisuite.Design.dll` dans `bin` par son chemin, ne marche que si la solution a été compilée avant : sinon, le package sort **sans le designer, en silence**.
- `AFract.Navisuite.Common` demanderait aussi un montage (`PrivateAssets="all"` et une cible d'inclusion de la DLL) : sinon `pack` le déclare comme dépendance vers un package `AFract.Navisuite.Common` qui n'existe pas.

Placé au bout de la chaîne (`AFract.Navisuite.Common` → `AFract.Navisuite` → `AFract.Navisuite.Design` → `AFract.Navisuite.Package`), le projet de packaging compile tout dans le bon ordre avec un seul `dotnet pack`, même sur un dépôt propre. Ses `ProjectReference` portent `ReferenceOutputAssembly="false"` : elles ne servent qu'à l'ordre de build. Ce découpage serait à revoir si `AFract.Navisuite.Design` disparaissait (lot 6).

Production du package :
- **build Release** de la solution (Visual Studio ou `dotnet build -c Release`) : le projet de packaging porte `GeneratePackageOnBuild` en Release, le `.nupkg` sort dans `Src/AFract.Navisuite.Package/bin/Release/`. Un build Debug n'en produit pas ;
- ou explicitement, vers un dossier au choix :

```
dotnet pack Src/AFract.Navisuite.Package/AFract.Navisuite.Package.csproj -c Release -o <dossier>
```

Les sorties de build sont dans `bin/<Configuration>/`, sans sous-dossier `net10.0-windows` ni `win-x64` (`AppendTargetFrameworkToOutputPath` et `AppendRuntimeIdentifierToOutputPath` à `false` dans `Directory.Build.props`). Le projet de packaging lit les DLL selon ce réglage (`_PkgOut`). Vérifié avec le MSBuild de Visual Studio 2026 : build Release sur sortie vide, package complet (DLL, satellites `ar` et `nl-NL`, designer, licences, README).

Contenu produit (`AFract.Navisuite.3.0.0.nupkg`) :

```
lib/net10.0-windows7.0/AFract.Navisuite.Common.dll
lib/net10.0-windows7.0/AFract.Navisuite.dll
lib/net10.0-windows7.0/ar/AFract.Navisuite.resources.dll
lib/net10.0-windows7.0/nl-NL/AFract.Navisuite.resources.dll
lib/net10.0-windows7.0/Design/WinForms/Server/AFract.Navisuite.Design.dll
```

Vérifié : un projet WinForms `net10.0-windows` / `win-x64` qui référence ce package (source locale) **compile sans avertissement**. Il récupère `AFract.Navisuite.Common`, `AFract.Navisuite` et les ressources satellites, mais **pas** `AFract.Navisuite.Design`, qui reste réservé au designer.

Version du package : `3.0.0`, celle de `Version` dans `Directory.Build.props` (changement majeur de plateforme, D10). Le suffixe `-preview.1` a été retiré après la validation du designer dans Visual Studio (lot 6). `AssemblyVersion` : 3.0.0.0.


### 5.4 Démo

| Élément | Détail |
|---|---|
| **`FormImageListTest`** (nouveau), ouvert par le bouton « ImageList test » de `FormMain` | Formulaire de test du designer pour `LargeImageIndex` / `SmallImageIndex`. Les `ImageList` de `FormMain` sont remplies à l'exécution (`LoadImageLists`, depuis les PNG intégrés) : dans le designer, elles sont vides et la liste déroulante ne propose que « (none) ». Celles de `FormImageListTest` ont été remplies dans le designer avec les PNG de `ImgLarge/` et `ImgSmall/` : `ImageStream` dans `FormImageListTest.resx`, format standard d'un projet WinForms, lu sans erreur en .NET 10. Un premier essai avec des `Images.Add(resources.GetObject(...))` écrits à la main dans `InitializeComponent` a échoué : le designer les a ignorés puis supprimés à l'enregistrement. |
| Case **« Block opening of band Colors (B2) »** (cochée par défaut) | La démo d'origine annule toute activation de « Colors (B2) » dans `ActiveBandChanging` (démonstration de l'annulation), avec le message « Test succeeded ». L'annulation dépend désormais de la case, pour permettre le test du focus dans le popup (§4.3 bis), et le message explique ce qui a été annulé. |
| Culture forcée en arabe | Supprimée (voir §5.2). |
| Disposition | Le bouton « ImageList test » et la case de blocage forment une rangée de tests sous le journal, ancrée en bas ; `ClientSize` passe de 883×743 à 883×770. |
| **`FormMain` réenregistré par Visual Studio 2026** | `FormMain.Designer.cs` réécrit au style actuel (sans `this.`, tableaux sur une ligne). Comparaison des instructions de `InitializeComponent` avant et après, une fois neutralisées ces différences de forme : **rien de perdu** (39 champs, textes, éléments de listes, nœuds de l'arbre, événements, bandes, groupes, `ActiveBand`, `ImageList` identiques). Seule la géométrie change : `AutoScaleDimensions` passe de 6×13 à 8×20 (police par défaut de .NET), positions et tailles mises à l'échelle (≈ ×1,33 en largeur, ×1,54 en hauteur), `Margin` explicites, `ExpandedHeight` et `Height` explicites sur les `NaviGroup`. À l'exécution, l'ancien fichier subissait déjà cette mise à l'échelle (`AutoScaleMode.Font`). `FormMain.resx` : 16 entrées identiques, seules les fins de ligne changent. Le fichier `.Designer.cs` mélange désormais CRLF et LF (écrit par Visual Studio, non normalisé). |

---

## 6. Version, préfixe et licence (D10 à D12)

### 6.1 Impact d'un changement de préfixe (D11)

Renommer `Guifreaks.*` touche :

| Élément | Exemple actuel | Remarque |
|---|---|---|
| Noms d'assemblies, de projets et de dossiers | `Guifreaks.Navisuite.dll` | – |
| Espaces de noms C# | `namespace Guifreaks.Navisuite` | **Changement cassant** pour les projets consommateurs : leurs `*.Designer.cs` contiennent `Guifreaks.Navisuite.NaviBar`, etc. Il faudra un rechercher/remplacer chez eux. |
| Attributs `[Designer("…")]` (chaînes) | `"Guifreaks.Design.NaviBarDesigner, Guifreaks.Design, Version=2.0.0.0, PublicKeyToken=86dab5aa2dd98116"` | Nom de type, assembly, version et jeton à mettre à jour ensemble (avec D10). |
| Noms de ressources en dur | `ResourceManager("Guifreaks.NaviSuite.Resources.Text", …)` | À remplacer par la classe générée `Text.ResourceManager`. |
| Bitmaps de la boîte à outils | ressource `Guifreaks.Navisuite.NaviBar.bmp` | Le nom dépend de l'espace de noms : il suit automatiquement si le RootNamespace change. |
| Identifiant du package NuGet | `Guifreaks.Navisuite` | Nouvel identifiant. |
| Clés de signature `Key.snk` | publiques dans le dépôt | Occasion de générer de nouvelles clés (nouveaux jetons à reporter dans les attributs `[Designer]`). |

Estimation : 0,5 à 1 j, plus la mise à jour des projets consommateurs.

### 6.2 Licence : premiers constats (D12)

| Source | Licence | Titulaire |
|---|---|---|
| `LICENSE` (racine du dépôt), README, licence affichée par GitHub | **MIT** | « Copyright (c) 2017 Jacob Mesu » |
| En-tête de **chaque fichier source** `.cs` et `Src/Guifreaks.Navisuite/License.txt` | **BSD 3 clauses** | « Copyright (c) Guifreaks - Jacob Mesu » |
| Article CodeProject cité par le README | **non vérifié** | – |
| Anciens `Properties/AssemblyInfo.cs` (`AssemblyCompany` « Guifreaks ») | – | `Guifreaks.Common` : « Copyright © Guifreaks 2009-2011 » ; `Guifreaks.Navisuite` : « Copyright © Guifreaks bv 2009-2011 » ; `Guifreaks.Design` et `Guifreaks.NavisuiteDemo` : « Copyright © Guifreaks 2009-2010 » |

Dépôt d'origine : `jacobmesu/Guifreaks-Navisuite`. Ce dépôt en est un fork.

**Ce qui est établi :**
- Les deux licences (MIT et BSD 3 clauses) autorisent la modification et la redistribution, y compris sous forme binaire et dans un projet privé ou commercial.
- Toutes deux exigent de **conserver la notice de copyright et le texte de licence**. Pour la BSD, cela vaut aussi pour la distribution binaire : ils doivent figurer dans la documentation ou les fichiers livrés.

**Ce qui reste à trancher (interprétation, pas avis juridique) :**
- **Incohérence MIT / BSD-3** : on ignore laquelle prévaut. Le fichier `LICENSE` de 2017 est plus récent que les en-têtes (2009-2011), mais il ne les remplace pas explicitement. Prudence : respecter **les deux**, c'est-à-dire conserver les en-têtes et le fichier `LICENSE`, et inclure les deux textes dans le package.
- **Clause 3 de la BSD** : le nom « Guifreaks » ne peut pas servir à promouvoir un produit dérivé sans autorisation écrite. Cela plaide pour le **changement de préfixe** (D11), mais il faudra toujours **mentionner l'origine** (notice de copyright).
- ~~**Métadonnées du package**~~ : le `.nupkg` déclarait `PackageLicenseExpression = MIT`, probablement incomplet. Réglé par D12 : `MIT AND BSD-3-Clause`, avec les deux textes de licence.
- **Licence de l'article CodeProject** (souvent CPOL sur ce site) : je ne peux pas la vérifier pour l'instant. À vérifier si du code en provient.
- Un contact avec l'auteur original (Jacob Mesu) pourrait lever l'ambiguïté.

### 6.3 Lot 8 réalisé

| Élément | Avant | Après |
|---|---|---|
| Solution | `Src/Guifreaks.Navisuite.slnx` | `Src/AFract.Navisuite.slnx` |
| Projets / assemblies / espaces de noms | `Guifreaks.Common`, `Guifreaks.Navisuite`, `Guifreaks.Design`, `Guifreaks.NavisuiteDemo` | `AFract.Common` (renommé `AFract.Navisuite.Common`, D16), `AFract.Navisuite`, `AFract.Design` (renommé `AFract.Navisuite.Design`, D17), `AFract.NavisuiteDemo` |
| Package NuGet | `Guifreaks.Navisuite` 3.0.0-preview.1 | `AFract.Navisuite` **3.0.0-preview.1** (préversion jusqu'à validation des lots 5 et 6) |
| `AssemblyVersion` / `FileVersion` | 2.0.0.0 | **3.0.0.0** |
| Attributs `[Designer]` | `Guifreaks.Design.…, Version=2.0.0.0` | `AFract.Design.…, Version=3.0.0.0, PublicKeyToken=6ab372b87c86c73c` (`AFract.Navisuite.Design.…` depuis D17) (nouvelle clé, D14 ; vérifié dans la DLL compilée) |
| `Company` / `Authors` | Guifreaks | `AFract` / `Jacob Mesu (Guifreaks); AFract` |
| `Copyright` | variable selon le projet | Mentions d'origine conservées, puis « Modifications Copyright © 2026 AFract » ; détail complet en commentaire dans `Directory.Build.props` |
| Noms de ressources en dur | `"Guifreaks.NaviSuite.Resources.Text"` | classe générée `AFract.Navisuite.Resources.Text.ResourceManager` |
| `Guifreaks.Navisuite.v12.suo` | options utilisateur VS 2013 versionnées | supprimé |

**Non modifié :**
- les en-têtes de licence, `LICENSE` et les `License.txt` (D13) ;
- la chaîne `case "Office Guifreaks":` de la démo (branche vide, sans rapport avec l'identité technique) ;
- ~~les clés de signature `Key.snk`, réutilisées~~ → remplacées ensuite par une clé unique (D14), nouveau jeton `6ab372b87c86c73c`.

**Vérifié :** 0 avertissement et 0 erreur ; package `AFract.Navisuite.3.0.0-preview.1.nupkg` à la même structure qu'avant ; un projet consommateur qui le référence compile ; aucune chaîne `Guifreaks.` dans `AFract.Navisuite.dll`.

**Migration des projets consommateurs :** remplacer la référence de package `Guifreaks.Navisuite` par `AFract.Navisuite`, puis remplacer `Guifreaks.Navisuite` par `AFract.Navisuite` et `Guifreaks.Common` par `AFract.Navisuite.Common` dans leurs sources, y compris les `*.Designer.cs` et les `.resx`.
