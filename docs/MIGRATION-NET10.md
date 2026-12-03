# Évaluation : migration de Guifreaks Navisuite vers .NET 10

> Analyse **statique** du code (dépôt au commit `6bafe84`). Aucune compilation n'a été faite avec le SDK .NET 10 :
> les estimations ci-dessous sont des **estimations**, pas des mesures.

## 0. Contraintes du projet (précisées par le propriétaire du dépôt)

- **Pas d'installeur** : le projet `Guifreaks.Installer` (WiX 3) et son MSI sont **décommissionnés**. La distribution se fera par un **package NuGet privé**, nécessaire pour que Visual Studio trouve les designers (§2.4).
- **Aucune donnée persistée à relire** : le composant sert à afficher des informations en temps réel. La sérialisation héritée (BinaryFormatter, `sgen.exe`) peut donc être remplacée par les mécanismes natifs de .NET 10, **sans contrainte de compatibilité** avec d'anciens fichiers.
- **Plateforme cible : Windows x64** uniquement.
- **Support du designer Visual Studio requis** : les projets consommateurs utilisent les contrôles dans le designer WinForms. Le portage des designers (§2.4, lot 6) est donc **obligatoire**.

## 1. État actuel

| Projet | Type | Fichiers .cs | Lignes | Cible |
|---|---|---|---|---|
| Guifreaks.Common | Bibliothèque | 21 | ~2 230 | .NET Framework 4.0 |
| Guifreaks.Navisuite | Bibliothèque (contrôles) | 45 | ~9 700 | .NET Framework 4.0 |
| Guifreaks.Design | Designers Visual Studio | 5 | ~550 | .NET Framework 4.0 |
| Guifreaks.NavisuiteDemo | Application WinForms (x86) | 6 | ~1 040 | .NET Framework 4.0 |
| Guifreaks.Installer | MSI WiX 3 (`.wixproj`) | – | – | **à supprimer** |

- Projets au format MSBuild « ancien » (`ToolsVersion="4.0"`), avec des restes de ClickOnce et des bootstrappers .NET 3.5.
- Pas de NuGet, pas de dépendances tierces : seulement System, System.Drawing, System.Windows.Forms, System.Design et System.Xml.
- Le code se compose surtout de contrôles WinForms dessinés en GDI+ (`System.Drawing`, `ToolStrip`, `ProfessionalColorTable`). Ces API sont prises en charge par .NET 10 sous Windows (`net10.0-windows`).
- Aucune API WinForms retirée de .NET Core n'est utilisée (`ContextMenu`, `MainMenu`, `MenuItem`, `StatusBar`, `ToolBar`, `DataGrid` : 0 occurrence).

## 2. Points bloquants et incompatibilités

### 2.1 BinaryFormatter et sérialisation héritée

| Emplacement | Constat | Impact sous .NET 10 | Action proposée |
|---|---|---|---|
| `NavisuiteDemo/FormMain.resx` : `imageListLarge.ImageStream` et `imageListSmall.ImageStream` | Données `application/x-microsoft.net.object.binary.base64`, c'est-à-dire un `ImageListStreamer` sérialisé par BinaryFormatter | L'implémentation de BinaryFormatter est retirée depuis .NET 9 : elle lève `PlatformNotSupportedException`. WinForms (.NET 9 et suivants) décode lui-même certains types connus des resx, dont `ImageListStreamer`, sans BinaryFormatter. **À confirmer par un build et un lancement réels.** À la compilation, le SDK peut demander `System.Resources.Extensions` ou `GenerateResourceUsePreserializedResources`. | Recommandé : supprimer les `ImageStream` et charger les images de l'ImageList depuis des PNG intégrés. Le resx ne contient alors plus aucune donnée BinaryFormatter. Ce problème ne touche que la démo. |
| `Guifreaks.Design/Design/NaviBarToolboxItem.cs` | `[Serializable]` et constructeur `(SerializationInfo, StreamingContext)` (sérialisation ISerializable) | Avertissement d'obsolescence SYSLIB0051. La sérialisation des ToolboxItem par formatter n'a plus de sens avec le designer hors processus. | **Code mort** : l'attribut `ToolboxItem(...NaviBarToolboxItem...)` est commenté dans `NaviBar.cs:48`. → Supprimer la classe. |
| Autres `.resx` (7 fichiers) | Les mentions `Bitmap1` et `Icon1` en `binary.base64` ne sont **que le commentaire d'exemple** de l'en-tête resx standard, pas des données | Aucun | Aucune |

**Sécurité** : BinaryFormatter est déconseillé parce qu'il permet l'exécution de code à la désérialisation de données non fiables. Ici, le seul usage réel est une ressource compilée dans l'assembly, donc une source de confiance. Le risque d'exploitation est faible. Il faut néanmoins supprimer ces données, car leur maintien bloque ou complique le build et le runtime sous .NET 9 et suivants.

### 2.2 XmlSerializer et `sgen`

- `Guifreaks.Navisuite.csproj` contient une étape post-build qui appelle `sgen.exe` pour générer `Guifreaks.Navisuite.XmlSerializers.dll` (type `NaviBarSettings`). `sgen.exe` est un outil .NET Framework : il ne fonctionne pas avec un projet .NET 10.
- La démo référence cette DLL par un `HintPath` vers `..\Guifreaks.Navisuite\bin\Debug\...`, un chemin de **Debug** même en Release. C'est fragile, et la DLL est committée dans `Bin/`.
- **Action** : supprimer l'étape `sgen`. Pas de compatibilité de format à préserver (voir §0) : on peut garder `XmlSerializer` natif ou passer à `System.Text.Json`. Dans la démo, remplacer `NaviBarSettingsSerializer` par `new XmlSerializer(typeof(NaviBarSettings))`. Le gain de performance de sgen est négligeable pour un fichier de réglages.
- **Sécurité** : XmlSerializer travaille sur un type fixe (`NaviBarSettings`), sans polymorphisme ni `XmlInclude`. Aucun risque de type BinaryFormatter. Pas de DTD utilisée. Rien à signaler au-delà d'une validation des valeurs chargées (par exemple `VisibleButtons` négatif).

### 2.3 Code Access Security (CAS)

- `[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]` sur `NaviBarToolboxItem` : la CAS n'existe plus dans .NET Core et suivants (SYSLIB0003, sans effet). Elle disparaît avec la suppression de la classe.

### 2.4 Designers Visual Studio (`Guifreaks.Design`) : principal risque

- `NaviBarDesigner`, `NaviBandDesigner` et `NaviGroupDesigner` dérivent de `ParentControlDesigner`. Ils utilisent `DesignerVerb`, `ISelectionService`, `IComponentChangeService` et `IDesignerHost`, et surchargent `WndProc`.
- `LargeImageIndexEditor` et `SmallImageIndexEditor` (`Guifreaks.Common`) sont des `UITypeEditor` avec une interface déroulante.
- Pour les projets .NET (Core, 5+), Visual Studio utilise le **designer WinForms hors processus**. Les designers et les éditeurs de type qui affichent une interface doivent en général être adaptés avec le **WinForms Designer SDK** (`Microsoft.WinForms.Designer.SDK`), en séparant client et serveur. Les `ControlDesigner` simples fonctionnent souvent côté serveur, mais **il faut le vérifier dans Visual Studio**. Ce n'est pas possible sous Linux ni en CI.
- Les attributs `Designer("Guifreaks.Design.NaviBarDesigner, Guifreaks.Design, Version=2.0.0.0, PublicKeyToken=86dab5aa2dd98116")` sont des chaînes. Elles doivent rester cohérentes avec la version et la clé de l'assembly, faute de quoi le designer est ignoré silencieusement.
- **Requis** (§0) : le portage des designers fait partie du périmètre. Il faut prévoir de tester dans Visual Studio sous Windows : ajout depuis la boîte à outils, verbe « Add band.. », sélection et déplacement des bandes et groupes, éditeurs `LargeImageIndex` / `SmallImageIndex`, et sérialisation du code dans `*.Designer.cs`.
- Le designer hors processus charge les assemblies de conception depuis un emplacement précis. **Distribution retenue : un package NuGet privé** (généré et publié par le propriétaire du dépôt). D'après la documentation du WinForms Designer SDK, le package doit suivre cette structure : runtime dans `lib/net10.0-windows/`, partie serveur du designer dans `lib/net10.0-windows/Design/WinForms/Server/`, et partie client (si un éditeur nécessite un client) dans `lib/net472/Design/WinForms/`. **Cette structure est à valider** dans Visual Studio avec le package réel. Une simple référence de DLL a peu de chances de suffire pour les designers.

### 2.5 P/Invoke (`Guifreaks.Common/NativeMethods.cs`) : problème 64 bits (correction obligatoire)

La démo cible actuellement **x86**. La cible est désormais **Windows x64** (§0), ce qui révèle des signatures incorrectes. **Leur correction n'est plus optionnelle.**

| Signature actuelle | Problème | Correction |
|---|---|---|
| `int SendMessage(IntPtr, int msg, int wParam, IntPtr lParam)` | `WPARAM` et `LRESULT` ont la taille d'un pointeur : troncature en x64 | `IntPtr SendMessage(IntPtr, uint, IntPtr, IntPtr)` |
| `int PostMessage(IntPtr, int, int wParam, IntPtr)` | Même problème pour `wParam` ; le retour est un `BOOL` | `bool PostMessage(IntPtr, uint, IntPtr, IntPtr)` |
| `void keybd_event(byte, byte, int, int dwExtraInfo)` | `dwExtraInfo` est un `ULONG_PTR`. L'API est en outre remplacée par `SendInput` côté Win32. | `UIntPtr dwExtraInfo`, ou passer à `SendInput` |
| `CharSet.Auto` | Implicite | `CharSet.Unicode` explicite, ou `[LibraryImport]` (génération à la compilation) |

Avec les appels actuels (petites valeurs), la troncature n'a probablement pas d'effet visible. Les signatures restent incorrectes et doivent être corrigées.

**Sécurité / robustesse** : `PopupWindowHelper` simule des frappes Tab et Shift+Tab via `keybd_event` pour déplacer le focus. L'entrée synthétique est globale : elle part vers la fenêtre au premier plan, pas forcément la nôtre. Elle peut aussi être bloquée par UIPI. À remplacer par `SelectNextControl` ou `Form.ProcessTabKey`.

### 2.6 Affichage : DPI et polices

- .NET Core 3.0 et suivants ont changé la police par défaut de WinForms (Microsoft Sans Serif 8,25 pt → Segoe UI 9 pt). Le mode High DPI est configurable (`ApplicationConfiguration.Initialize` / `Application.SetHighDpiMode`).
- Le moteur de mise en page (`NaviLayoutEngineOffice`, environ 800 lignes et plus) emploie des dimensions en pixels et des polices codées en dur (`new Font("Arial", 11F, ...)`).
- **Risque** : régressions visuelles (textes tronqués, décalages). On peut garder l'ancienne police avec `Application.SetDefaultFont(new Font("Microsoft Sans Serif", 8.25f))`. **Un test visuel manuel sous Windows à 100 %, 150 % et 200 % est nécessaire.**

### 2.7 Ressources

- `ResourceManager("Guifreaks.NaviSuite.Resources.Text", ...)` (dans `NaviOptionsForm.cs` et `NaviLayoutEngineOffice.cs`) a un **S majuscule**, alors que le RootNamespace est `Guifreaks.Navisuite`. Cela fonctionne grâce à la recherche insensible à la casse de `ResourceManager`, mais c'est fragile. Utiliser plutôt la classe générée `Text.ResourceManager`.
- Les ressources satellites (`ar`, `nl-nl`) sont reprises automatiquement par le SDK.

### 2.8 Signature, binaires et installeur

- **Les clés privées de signature (`Key.snk`) sont committées dans 4 projets** et le dépôt est public : n'importe qui peut produire une assembly portant la même identité forte. .NET Core et suivants ne **valident pas** les noms forts, qui ne servent plus que d'identité. Ce n'est pas une faille exploitable en soi, mais il ne faut jamais réutiliser cette clé ailleurs. Options : garder la clé pour la compatibilité binaire, ou supprimer la signature.
- `Bin/` contient des binaires compilés (`.dll`, `.exe`, `.msi`, `.cab`, `.wixpdb`) qui ne correspondent pas forcément aux sources. À supprimer du dépôt et à générer par CI.
- Installeur **WiX 3** : **décommissionné** (§0). On supprime `Src/Guifreaks.Installer/`, son entrée dans la solution, ainsi que `Guifreaks.Installer.msi`, `.wixpdb` et `cab1.cab` dans `Bin/`. Les projets consommateurs utilisent le package NuGet privé (§2.4).
- Plateforme : bibliothèques en `AnyCPU` (elles s'exécutent en x64), démo en `<PlatformTarget>x64</PlatformTarget>` / `<RuntimeIdentifier>win-x64</RuntimeIdentifier>`.

### 2.9 Divers

- La classe `NaviControl` est dupliquée (`Guifreaks.Common.NaviControl` et `Guifreaks.Navisuite.NaviControl`). Ce n'est pas bloquant ; c'est une dette à clarifier.
- `Guifreaks.Navisuite` référence `System.Design, Version=2.0.0.0` sans l'utiliser dans le code d'exécution. La référence disparaît avec le passage au format SDK.
- `AnimationCache` utilise `System.Windows.Forms.Timer` : compatible.

## 3. Estimation du coût

Hypothèses : une personne qui connaît WinForms, sous Windows avec Visual Studio 2026 (ou 2022 17.14+ si le SDK .NET 10 y est pris en charge, **à vérifier**). Cible `net10.0-windows`, C# moderne, `Nullable` désactivé au départ.

| # | Lot | Estimation | Incertitude |
|---|---|---|---|
| 1 | Conversion des 4 csproj au format SDK (`net10.0-windows`, `UseWindowsForms`, x64), suppression de ClickOnce, des bootstrappers et de `sgen` | 0,5 – 1 j | faible |
| 2 | Suppression de la sérialisation héritée sans compatibilité ascendante : resx `ImageStream`, `NaviBarToolboxItem`, CAS, XmlSerializers.dll | 0,25 – 0,5 j | faible |
| 3 | Correction des erreurs et avertissements de compilation (SYSLIB*, analyseurs) | 0,5 – 1 j | moyenne (pas de build réalisé) |
| 4 | Correction des P/Invoke pour x64 (obligatoire) et remplacement de `keybd_event` | 0,5 j | faible |
| 5 | Tests visuels et correction des régressions DPI/police (démo, 3 niveaux de DPI, RTL arabe) | 1 – 3 j | **élevée** |
| 6 | Portage des designers vers le designer hors processus (SDK) — **requis** | 2 – 5 j | **élevée** |
| 7 | Décommissionnement de l'installeur WiX, nettoyage de `Bin/`, configuration du `.nupkg` (structure des designers) et test dans un projet consommateur | 0,75 – 1,5 j | moyenne |
| | **Total (designers inclus, périmètre requis)** | **≈ 5,5 – 12,5 j** | |

Ce sont des ordres de grandeur, établis à partir de la taille du code (~13 500 lignes) et des points ci-dessus. Seul un premier build réel sous .NET 10 permettra de resserrer la fourchette des lots 3, 5 et 6.

## 4. Ordre de travail proposé

1. Branche de migration (jamais de push ni de merge direct sur `master`).
2. Lots 1 → 2 → 3 → 4 : obtenir une démo qui compile et se lance sous .NET 10.
3. Lot 5 : validation visuelle.
4. Décision sur les designers (lot 6) : portage requis, à valider dans Visual Studio.
5. Lot 7 : suppression de l'installeur et de `Bin/`, package NuGet privé. La publication et le test dans un projet consommateur réel sont faits par le propriétaire.
