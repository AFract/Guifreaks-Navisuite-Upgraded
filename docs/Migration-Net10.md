# Migration .Net 10

Page de suivi de la migration de **Guifreaks Navisuite** de .NET Framework 4.0 vers **.NET 10** (`net10.0-windows`).

**Sommaire**
1. [Questions de départ](#1-questions-de-départ)
2. [Constats initiaux](#2-constats-initiaux)
3. [Arbitrages et décisions](#3-arbitrages-et-décisions)
4. [Plan de migration](#4-plan-de-migration)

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
| D2 | La sérialisation (`sgen.exe`, BinaryFormatter…) peut être remplacée par ce qui est natif. Le composant sert à afficher des informations en temps réel, **sans persistance** : aucune ancienne donnée sérialisée à relire après la migration. | Supprimer BinaryFormatter, `sgen` et la sérialisation ISerializable **sans compatibilité ascendante**. Utiliser `XmlSerializer` natif (ou `System.Text.Json`) là où c'est utile. | §2.2.1 et §2.2.2 : coût réduit, aucun format à préserver. |
| D3 | Le composant sera utilisé sur **Windows x64**. | Bibliothèques en `AnyCPU` exécutées en x64 ; démo en `x64` / `win-x64`. | §2.2.5 : la correction des P/Invoke devient **obligatoire**. |
| D4 | Les projets consommateurs **ont besoin du designer Visual Studio**. | Le portage des designers vers le designer hors processus est **dans le périmètre**. | §2.2.4 : le lot « designers » n'est plus optionnel. Principal risque du projet. |
| D5 | Le propriétaire peut générer un `.nupkg` et le publier, au moins de façon privée. L'agent n'a **pas accès** à ce flux depuis sa session. | Distribution par **package NuGet privé**. Il est nécessaire pour que Visual Studio trouve les designers. La publication et les tests dans un projet consommateur réel sont faits **par le propriétaire**. | §2.2.4 et §2.2.8 : la simple référence de DLL ne suffit probablement pas pour les designers. |
| D6 | Remplacer le `.sln` par un **`.slnx`**. | Solution `Src/Guifreaks.Navisuite.slnx` (format XML de Visual Studio 2022 17.13+ / VS 2026 et du SDK .NET 9+). L'ancien `.sln` est supprimé. | Lot 1. |
| D7 | Utiliser un **`Directory.Build.props`** et un **`Directory.Packages.props`**. | `Src/Directory.Build.props` regroupe les paramètres communs (cible `net10.0-windows`, WinForms, signature, métadonnées). `Src/Directory.Packages.props` active la gestion centralisée des versions NuGet (`ManagePackageVersionsCentrally`). | Lot 1. Aucun package externe à ce jour. |
| D8 | Remplacer les **`AssemblyInfo.cs`** par leur équivalent moderne. | Les 4 `Properties/AssemblyInfo.cs` sont supprimés. Titre, société, copyright et versions sont générés par le SDK depuis les propriétés MSBuild. `ComVisible(false)` passe en `<AssemblyAttribute>`. Les `Guid` d'assembly ne sont pas repris : ils ne servent qu'à l'exposition COM, non utilisée. `AssemblyVersion` reste à **2.0.0.0**, valeur référencée par les attributs `[Designer("…")]`. | Lot 1. |
| D9 | Question 1 (issue #1) : remplacer la simulation de touches `keybd_event` ? → **solution 2 retenue**. La démo doit illustrer ce cas, et le test doit être décrit dans l'issue. | `PopupWindowHelper.ShowPopup` place le focus avec `popup.SelectNextControl(null, true, true, true, true)` : le focus est déplacé **dans le popup uniquement**. Le P/Invoke `keybd_event` est supprimé. La démo ajoute un cas de test dans la bande « Colors (B2) ». | Lot 4 terminé. Test manuel ajouté au lot 5 (§4.3 bis). |
| D10 | Prévoir un **incrément de version majeur**. | Version majeure suivante : **3.0.0**. À appliquer à `AssemblyVersion` (aujourd'hui figée à 2.0.0.0), `FileVersion` et au package NuGet (aujourd'hui `3.0.0-preview.1`). **Les attributs `[Designer("…, Version=2.0.0.0, …")]` doivent être mis à jour en même temps**, sinon Visual Studio ne trouve plus les designers. | ✅ Fait (lot 8). |
| D11 | Envisager un **changement de préfixe** (`Guifreaks.*`). | **Préfixe retenu : `AFract`** (réponse à la question 2). `Guifreaks.*` devient `AFract.*` pour les dossiers, projets, assemblies, espaces de noms, la solution (`AFract.Navisuite.slnx`) et le package NuGet (`AFract.Navisuite`). Les **informations de copyright d'origine** sont reprises intégralement dans `Directory.Build.props` (commentaire et propriété `Copyright`). | ✅ Fait (lot 8). Changement cassant pour les projets consommateurs (§6.1). |
| D12 | **Examiner la licence** du projet original. | Premiers constats au §6.2. **Décision (réponse à la question 3)** : inclure **les deux licences** dans le package. Le `.nupkg` déclare `MIT AND BSD-3-Clause` et contient `licenses/MIT/LICENSE.txt` (copie de `LICENSE`) et `licenses/BSD-3-Clause/License.txt` (copie de `AFract.Navisuite/License.txt`), contenus vérifiés identiques aux originaux. | ✅ Fait. |
| D13 | Licence : **ne pas toucher les en-têtes**. | Les en-têtes de licence des fichiers sources (BSD 3 clauses), `LICENSE` (MIT) et les deux `License.txt` restent **inchangés**. Le renommage exclut le bloc `#region License and Copyright`. Vérifié : les 63 en-têtes sont identiques à l'original. | ✅ Appliqué au lot 8. |
| D14 | Générer un **nouveau `Key.snk`** (réponse à la question 2). | Une **clé unique** `Src/Key.snk` (RSA 2048) remplace les 4 clés d'origine. Elle est référencée par `Directory.Build.props` et partagée par toutes les assemblies. Nouveau jeton : **`6ab372b87c86c73c`**, reporté dans les attributs `[Designer]`. | ✅ Fait. La clé est **versionnée dans un dépôt public** : elle n'apporte pas de secret, ce qui est sans incidence sous .NET 10, qui ne valide pas les noms forts (identité d'assembly uniquement). |

**Structure du package NuGet** attendue d'après la documentation du WinForms Designer SDK (**à valider avec le vrai package dans Visual Studio**) :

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

Dans Visual Studio sous Windows, avec le package NuGet :
- [ ] ajout de `NaviBar` depuis la boîte à outils ;
- [ ] verbe « Add band.. » ;
- [ ] sélection et déplacement des bandes et des groupes ;
- [ ] éditeurs `LargeImageIndex` / `SmallImageIndex` ;
- [ ] code généré correct dans `*.Designer.cs`, et rechargement du formulaire sans erreur.

### 4.3 bis Test du focus dans le popup de bande (D9)

Dans la démo, sous Windows :
1. Activer la bande **« Colors (B2) »**.
2. Réduire la barre (case *Collapsed* ou bouton de réduction).
3. Cliquer sur la zone réduite de la barre : la bande s'ouvre dans un **popup**.
- [ ] Le champ **« First field »** a le focus (curseur visible) ; l'indicateur affiche `Focus: textBoxPopupFirst`.
- [ ] **Tab** passe à « Second field » puis à « OK » ; **Maj+Tab** revient en arrière.
- [ ] La barre de titre de la fenêtre principale **reste active** pendant que le popup est ouvert.
- [ ] Clic en dehors du popup, ou bascule vers une autre application (Alt+Tab) : le popup se **ferme**.
- [ ] Aucune frappe n'est envoyée à une autre fenêtre (régression impossible avec l'ancien `keybd_event`, à confirmer).
- [ ] Même test avec le mode arabe (RTL) : le popup s'ouvre à gauche de la barre.

### 4.4 Répartition

| Qui | Quoi |
|---|---|
| Agent (sur une branche, jamais sur `master`) | Lots 1 à 4 et 7 (code et configuration du package) ; préparation du lot 6 |
| Propriétaire | Compilation et tests sous Windows / Visual Studio (J2, J3) ; génération et publication du `.nupkg` privé (J4) ; merge vers `master` |

### 4.5 Risques ouverts

- **Designer hors processus** : le comportement des designers existants et des éditeurs avec interface reste à vérifier dans Visual Studio. C'est la plus grosse incertitude du chiffrage.
- **Package NuGet** : la structure des dossiers des designers est à valider avec le vrai package.
- **Build .NET 10 non réalisé** : les lots 3 et 5 ne pourront être resserrés qu'après un premier build réel.
- **Clés `Key.snk` publiques** : à garder pour l'identité des assemblies (et la cohérence des attributs `Designer("…PublicKeyToken=86dab5aa2dd98116")`) ou à remplacer. Elles ne doivent jamais être réutilisées ailleurs.

---

## 5. Avancement et constats en cours de migration

Build réalisé avec le **SDK .NET 10.0.115** (Linux, `EnableWindowsTargeting`). Le build est vérifié ; l'**exécution** et le **designer** doivent l'être sous Windows.

### 5.1 État des lots

Ajout : **lot 8**, version majeure et préfixe (D10, D11), estimé à 0,5 – 1 j. ✅ **Fait** (voir §6.3).


| Lot | État | Commit(s) |
|---|---|---|
| 1 : projets SDK, `.slnx`, `Directory.*.props`, suppression des `AssemblyInfo.cs` | ✅ fait | `5a73604`, `81cea29` |
| 2 : sérialisation héritée | ✅ fait | `c8f3688` |
| 3 : compilation propre | ✅ fait : **0 avertissement, 0 erreur** (Release, build complet) | `dc35676` |
| 4 : P/Invoke x64 et `keybd_event` | ✅ fait (`keybd_event` remplacé par `SelectNextControl`, D9) | `dc35676`, voir l'historique |
| 5 : validation visuelle | ⏳ à faire **par le propriétaire**, sous Windows | – |
| 6 : designers | 🔶 préparé (package), validation **par le propriétaire** dans Visual Studio | lot 7 |
| 7 : installeur, `Bin/`, package NuGet | ✅ fait ; publication **par le propriétaire** | voir l'historique de la branche |

### 5.2 Constats nouveaux (non visibles à l'analyse statique)

| Constat | Traitement |
|---|---|
| **WFO1000** (analyseur WinForms .NET 9+, en **erreur**) : 12 propriétés publiques ou internes de contrôles n'indiquent pas leur sérialisation dans le designer. | `[DesignerSerializationVisibility]` explicite, **à comportement identique** : `Visible` pour les 10 publiques, `Hidden` pour `Order` et `OriginalOrder` (internes, jamais sérialisées). |
| **WFDEV004** : `Form.Closed` obsolète. | Remplacé par `Form.FormClosed` (`PopupWindowHelper`). |
| **CA5369** (sécurité) : `XmlSerializer.Deserialize(TextReader)` dans la démo. | Lecture via `XmlReader.Create(...)` : DTD interdites. |
| **NU1012** : le dossier `lib/` du package doit inclure la version de plateforme. | `lib/net10.0-windows7.0/` (valeur par défaut de `net10.0-windows`). |
| **NETSDK1187** : culture `nl-nl` non normalisée. | `Text.nl-nl.resx` renommé en `Text.nl-NL.resx`. |
| Jeton de clé publique de `Guifreaks.Design` après migration. | Vérifié : **v2.0.0.0, jeton `86dab5aa2dd98116`**, identique aux attributs `[Designer("…")]`. |
| Éditeurs `LargeImageIndexEditor` / `SmallImageIndexEditor`. | Ils ne font que `PaintValue` (aperçu) et n'ouvrent **aucune interface**. Une partie « client » avec le WinForms Designer SDK n'est donc **probablement pas nécessaire**. À confirmer dans Visual Studio. |

### 5.3 Package NuGet

Projet `Src/Guifreaks.Navisuite.Package` (packaging seul). Commande :

```
dotnet pack Src/Guifreaks.Navisuite.Package/Guifreaks.Navisuite.Package.csproj -c Release -o <dossier>
```

Contenu produit (`Guifreaks.Navisuite.3.0.0-preview.1.nupkg`) :

```
lib/net10.0-windows7.0/Guifreaks.Common.dll
lib/net10.0-windows7.0/Guifreaks.Navisuite.dll
lib/net10.0-windows7.0/ar/Guifreaks.Navisuite.resources.dll
lib/net10.0-windows7.0/nl-NL/Guifreaks.Navisuite.resources.dll
lib/net10.0-windows7.0/Design/WinForms/Server/Guifreaks.Design.dll
```

Vérifié : un projet WinForms `net10.0-windows` / `win-x64` qui référence ce package (source locale) **compile sans avertissement**. Il récupère `Guifreaks.Common`, `Guifreaks.Navisuite` et les ressources satellites, mais **pas** `Guifreaks.Design`, qui reste réservé au designer.

Version du package : `3.0.0-preview.1` (changement majeur de plateforme). `AssemblyVersion` reste 2.0.0.0 (voir D8). La version est modifiable dans le `.csproj` de packaging.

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
- **Métadonnées du package** : le `.nupkg` déclare aujourd'hui `PackageLicenseExpression = MIT`, ce qui est **probablement incomplet**. À remplacer par le fichier de licence (ou `MIT AND BSD-3-Clause`) une fois la question tranchée.
- **Licence de l'article CodeProject** (souvent CPOL sur ce site) : je ne peux pas la vérifier pour l'instant. À vérifier si du code en provient.
- Un contact avec l'auteur original (Jacob Mesu) pourrait lever l'ambiguïté.

### 6.3 Lot 8 réalisé

| Élément | Avant | Après |
|---|---|---|
| Solution | `Src/Guifreaks.Navisuite.slnx` | `Src/AFract.Navisuite.slnx` |
| Projets / assemblies / espaces de noms | `Guifreaks.Common`, `Guifreaks.Navisuite`, `Guifreaks.Design`, `Guifreaks.NavisuiteDemo` | `AFract.Common`, `AFract.Navisuite`, `AFract.Design`, `AFract.NavisuiteDemo` |
| Package NuGet | `Guifreaks.Navisuite` 3.0.0-preview.1 | `AFract.Navisuite` **3.0.0-preview.1** (préversion jusqu'à validation des lots 5 et 6) |
| `AssemblyVersion` / `FileVersion` | 2.0.0.0 | **3.0.0.0** |
| Attributs `[Designer]` | `Guifreaks.Design.…, Version=2.0.0.0` | `AFract.Design.…, Version=3.0.0.0, PublicKeyToken=6ab372b87c86c73c` (nouvelle clé, D14 ; vérifié dans la DLL compilée) |
| `Company` / `Authors` | Guifreaks | `AFract` / `Jacob Mesu (Guifreaks); AFract` |
| `Copyright` | variable selon le projet | Mentions d'origine conservées, puis « Modifications Copyright © 2026 AFract » ; détail complet en commentaire dans `Directory.Build.props` |
| Noms de ressources en dur | `"Guifreaks.NaviSuite.Resources.Text"` | classe générée `AFract.Navisuite.Resources.Text.ResourceManager` |
| `Guifreaks.Navisuite.v12.suo` | options utilisateur VS 2013 versionnées | supprimé |

**Non modifié :**
- les en-têtes de licence, `LICENSE` et les `License.txt` (D13) ;
- la chaîne `case "Office Guifreaks":` de la démo (branche vide, sans rapport avec l'identité technique) ;
- ~~les clés de signature `Key.snk`, réutilisées~~ → remplacées ensuite par une clé unique (D14), nouveau jeton `6ab372b87c86c73c`.

**Vérifié :** 0 avertissement et 0 erreur ; package `AFract.Navisuite.3.0.0-preview.1.nupkg` à la même structure qu'avant ; un projet consommateur qui le référence compile ; aucune chaîne `Guifreaks.` dans `AFract.Navisuite.dll`.

**Migration des projets consommateurs :** remplacer la référence de package `Guifreaks.Navisuite` par `AFract.Navisuite`, puis remplacer `Guifreaks.Navisuite` par `AFract.Navisuite` et `Guifreaks.Common` par `AFract.Common` dans leurs sources, y compris les `*.Designer.cs` et les `.resx`.
