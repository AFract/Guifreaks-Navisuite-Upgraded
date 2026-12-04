# .NET 10 migration

*Version française : [Migration-Net10.fr.md](Migration-Net10.fr.md).*

Tracking page for the migration of **Guifreaks Navisuite** from .NET Framework 4.0 to **.NET 10** (`net10.0-windows`).

**Contents**
1. [Initial questions](#1-initial-questions)
2. [Initial findings](#2-initial-findings)
3. [Decisions](#3-decisions)
4. [Migration plan](#4-migration-plan)
5. [Progress and findings during the migration](#5-progress-and-findings-during-the-migration)
6. [Version, prefix and license (D10 to D12)](#6-version-prefix-and-license-d10-to-d12)

> **Renaming (lot 8)**: since lot 8, the projects, assemblies and namespaces are named `AFract.*` (D11). The `Guifreaks.*` paths quoted in §2 and §5 are the names before the renaming.
>
> The initial findings come from a **static analysis** of the code (commit `6bafe84`), before any build with the .NET 10 SDK. Durations are **estimates**, not measurements.

---

## 1. Initial questions

Requests made by the repository owner when the assessment started:

- **Estimate the cost** of converting the project to .NET 10.
- **List the technical details**: incompatibilities, security, etc., in particular the use of **BinaryFormatter**.
- **Working rule**: work on a dedicated branch; **never merge or push to `master`**.

---

## 2. Initial findings

Findings made **before** the decisions of §3. They are kept as they were, to preserve the reasoning. Some are changed by the decisions (see §3).

### 2.1 Initial state

| Project | Type | .cs files | Lines | Target |
|---|---|---|---|---|
| Guifreaks.Common | Library | 21 | ~2,230 | .NET Framework 4.0 |
| Guifreaks.Navisuite | Library (controls) | 45 | ~9,700 | .NET Framework 4.0 |
| Guifreaks.Design | Visual Studio designers | 5 | ~550 | .NET Framework 4.0 |
| Guifreaks.NavisuiteDemo | WinForms application (x86) | 6 | ~1,040 | .NET Framework 4.0 |
| Guifreaks.Installer | WiX 3 MSI (`.wixproj`) | – | – | – |

- Projects in the "old" MSBuild format (`ToolsVersion="4.0"`), with leftovers of ClickOnce and .NET 3.5 bootstrappers.
- No NuGet, no third-party dependency: only System, System.Drawing, System.Windows.Forms, System.Design and System.Xml.
- The code is mostly WinForms controls drawn with GDI+ (`System.Drawing`, `ToolStrip`, `ProfessionalColorTable`). These APIs are supported by .NET 10 on Windows (`net10.0-windows`).
- No WinForms API removed from .NET Core is used (`ContextMenu`, `MainMenu`, `MenuItem`, `StatusBar`, `ToolBar`, `DataGrid`: 0 occurrences).

### 2.2 Blocking points and incompatibilities

#### 2.2.1 BinaryFormatter and legacy serialization

| Location | Finding | Impact on .NET 10 | Proposed action |
|---|---|---|---|
| `NavisuiteDemo/FormMain.resx`: `imageListLarge.ImageStream` and `imageListSmall.ImageStream` | `application/x-microsoft.net.object.binary.base64` data, i.e. an `ImageListStreamer` serialized with BinaryFormatter | The BinaryFormatter implementation has been removed since .NET 9: it throws `PlatformNotSupportedException`. WinForms (.NET 9 and later) decodes some well-known resx types itself, including `ImageListStreamer`, without BinaryFormatter. **To be confirmed by an actual build and run.** At build time, the SDK may require `System.Resources.Extensions` or `GenerateResourceUsePreserializedResources`. | Recommended: remove the `ImageStream` entries and load the ImageList images from embedded PNG files. The resx then no longer contains any BinaryFormatter data. Only the demo is affected. |
| `Guifreaks.Design/Design/NaviBarToolboxItem.cs` | `[Serializable]` and `(SerializationInfo, StreamingContext)` constructor (ISerializable serialization) | SYSLIB0051 obsolescence warning. Formatter-based serialization of ToolboxItems no longer makes sense with the out-of-process designer. | **Dead code**: the `ToolboxItem(...NaviBarToolboxItem...)` attribute is commented out in `NaviBar.cs:48`. → Remove the class. |
| Other `.resx` files (7) | The `Bitmap1` and `Icon1` `binary.base64` mentions are **only the sample comment** of the standard resx header, not data | None | None |

**Security**: BinaryFormatter is discouraged because deserializing untrusted data can lead to code execution. Here the only real use is a resource compiled into the assembly, i.e. a trusted source. The exploitation risk is low. The data should still be removed, because keeping it blocks or complicates the build and the runtime on .NET 9 and later.

#### 2.2.2 XmlSerializer and `sgen`

- `Guifreaks.Navisuite.csproj` contains a post-build step that calls `sgen.exe` to generate `Guifreaks.Navisuite.XmlSerializers.dll` (type `NaviBarSettings`). `sgen.exe` is a .NET Framework tool: it does not work with a .NET 10 project.
- The demo references this DLL through a `HintPath` to `..\Guifreaks.Navisuite\bin\Debug\...`, a **Debug** path even in Release. This is fragile, and the DLL is committed in `Bin/`.
- **Action**: remove the `sgen` step. In the demo, replace `NaviBarSettingsSerializer` with `new XmlSerializer(typeof(NaviBarSettings))`. The performance gain of sgen is negligible for a settings file.
- **Security**: XmlSerializer works on a fixed type (`NaviBarSettings`), with no polymorphism and no `XmlInclude`. No BinaryFormatter-like risk. No DTD used. Nothing to report beyond validating the loaded values (for example a negative `VisibleButtons`).

#### 2.2.3 Code Access Security (CAS)

- `[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]` on `NaviBarToolboxItem`: CAS no longer exists in .NET Core and later (SYSLIB0003, no effect). It goes away with the removal of the class.

#### 2.2.4 Visual Studio designers (`Guifreaks.Design`): main risk

- `NaviBarDesigner`, `NaviBandDesigner` and `NaviGroupDesigner` derive from `ParentControlDesigner`. They use `DesignerVerb`, `ISelectionService`, `IComponentChangeService` and `IDesignerHost`, and override `WndProc`.
- `LargeImageIndexEditor` and `SmallImageIndexEditor` (`Guifreaks.Common`) are `UITypeEditor`s with a drop-down interface.
- For .NET (Core, 5+) projects, Visual Studio uses the **out-of-process WinForms designer**. Designers and type editors that show a user interface usually have to be adapted with the **WinForms Designer SDK** (`Microsoft.WinForms.Designer.SDK`), split into a client part and a server part. Simple `ControlDesigner`s often work on the server side, but **this must be checked in Visual Studio**. It cannot be done on Linux or in CI.
- The `Designer("Guifreaks.Design.NaviBarDesigner, Guifreaks.Design, Version=2.0.0.0, PublicKeyToken=86dab5aa2dd98116")` attributes are strings. They must stay consistent with the version and the key of the assembly, otherwise the designer is silently ignored.
- **Option**: first ship the controls without advanced design-time support (they remain usable in code and in the basic designer), then port the designers in a second step.

#### 2.2.5 P/Invoke (`Guifreaks.Common/NativeMethods.cs`): 64-bit issue

The demo currently targets **x86**. A `net10.0-windows` project runs as **x64** by default, which exposes incorrect signatures:

| Current signature | Problem | Fix |
|---|---|---|
| `int SendMessage(IntPtr, int msg, int wParam, IntPtr lParam)` | `WPARAM` and `LRESULT` are pointer-sized: truncation on x64 | `IntPtr SendMessage(IntPtr, uint, IntPtr, IntPtr)` |
| `int PostMessage(IntPtr, int, int wParam, IntPtr)` | Same issue for `wParam`; the return value is a `BOOL` | `bool PostMessage(IntPtr, uint, IntPtr, IntPtr)` |
| `void keybd_event(byte, byte, int, int dwExtraInfo)` | `dwExtraInfo` is a `ULONG_PTR`. The Win32 API is also superseded by `SendInput`. | `UIntPtr dwExtraInfo`, or switch to `SendInput` |
| `CharSet.Auto` | Implicit | Explicit `CharSet.Unicode`, or `[LibraryImport]` (source-generated) |

With the current calls (small values), the truncation probably has no visible effect. The signatures are still wrong and must be fixed.

**Security / robustness**: `PopupWindowHelper` simulates Tab and Shift+Tab keystrokes with `keybd_event` to move the focus. Synthetic input is global: it goes to the foreground window, which is not necessarily ours. It can also be blocked by UIPI. To be replaced by `SelectNextControl` or `Form.ProcessTabKey`.

#### 2.2.6 Display: DPI and fonts

- .NET Core 3.0 and later changed the default WinForms font (Microsoft Sans Serif 8.25 pt → Segoe UI 9 pt). The High DPI mode is configurable (`ApplicationConfiguration.Initialize` / `Application.SetHighDpiMode`).
- The layout engine (`NaviLayoutEngineOffice`, around 800 lines or more) uses pixel sizes and hard-coded fonts (`new Font("Arial", 11F, ...)`).
- **Risk**: visual regressions (truncated text, offsets). The old font can be kept with `Application.SetDefaultFont(new Font("Microsoft Sans Serif", 8.25f))`. **A manual visual test on Windows at 100%, 150% and 200% is required.**

#### 2.2.7 Resources

- `ResourceManager("Guifreaks.NaviSuite.Resources.Text", ...)` (in `NaviOptionsForm.cs` and `NaviLayoutEngineOffice.cs`) has an **upper-case S**, while the RootNamespace is `Guifreaks.Navisuite`. It works because the `ResourceManager` lookup is case-insensitive, but it is fragile. Use the generated `Text.ResourceManager` class instead.
- Satellite resources (`ar`, `nl-nl`) are picked up automatically by the SDK.

#### 2.2.8 Signing, binaries and installer

- **The private signing keys (`Key.snk`) are committed in 4 projects** and the repository is public: anyone can produce an assembly with the same strong-name identity. .NET Core and later do **not validate** strong names, which only serve as identity. This is not an exploitable flaw in itself, but this key must never be reused elsewhere. Options: keep the key for binary compatibility, or remove signing.
- `Bin/` contains compiled binaries (`.dll`, `.exe`, `.msi`, `.cab`, `.wixpdb`) that do not necessarily match the sources. To be removed from the repository and produced by CI.
- **WiX 3** installer: WiX 3 is end-of-life. It installed the DLLs for Visual Studio and .NET Framework. For a .NET 10 library, the normal distribution is a **NuGet package**, which can also carry out-of-process designers. Recommendation: drop the MSI.

#### 2.2.9 Miscellaneous

- The `NaviControl` class is duplicated (`Guifreaks.Common.NaviControl` and `Guifreaks.Navisuite.NaviControl`). Not blocking; technical debt to clarify.
- `Guifreaks.Navisuite` references `System.Design, Version=2.0.0.0` without using it in runtime code. The reference goes away with the SDK project format.
- `AnimationCache` uses `System.Windows.Forms.Timer`: compatible.


### 2.3 Initial estimate (before decisions)

Assumptions: one person who knows WinForms, on Windows with Visual Studio 2026 (or 2022 17.14+ if it supports the .NET 10 SDK, **to be checked**). Target `net10.0-windows`, modern C#, `Nullable` disabled at first.

| # | Lot | Estimate | Uncertainty |
|---|---|---|---|
| 1 | Conversion of the 4 csproj to the SDK format (`net10.0-windows`, `UseWindowsForms`), `.slnx` or `.sln` solution, removal of ClickOnce, bootstrappers and `sgen` | 0.5 – 1 d | low |
| 2 | Removal of legacy serialization: resx `ImageStream`, `NaviBarToolboxItem`, CAS, XmlSerializers.dll | 0.5 d | low |
| 3 | Fixing build errors and warnings (SYSLIB*, analyzers) | 0.5 – 1 d | medium (no build done) |
| 4 | Fixing P/Invoke (x64) and replacing `keybd_event` | 0.5 d | low |
| 5 | Visual tests and fixes for DPI/font regressions (demo, 3 DPI levels, Arabic RTL) | 1 – 3 d | **high** |
| 6 | Porting the designers to the out-of-process designer (SDK) | 2 – 5 d | **high** |
| 7 | NuGet package, GitHub Actions CI (Windows build), cleanup of `Bin/` and of the installer | 1 – 2 d | medium |
| | **Total without the designers (lot 6 excluded)** | **≈ 4 – 8 d** | |
| | **Full total** | **≈ 6 – 13 d** | |

These are orders of magnitude, based on the size of the code (~13,500 lines) and on the points above. Only a first real build with .NET 10 can narrow the range for lots 3, 5 and 6.


---

## 3. Decisions

| # | Owner's remark | Decision | Effect on the findings |
|---|---|---|---|
| D1 | The installer shipped with the application is not needed: referencing the DLLs in the projects that use them is enough. | **Decommission** `Guifreaks.Installer` (WiX 3), the MSI and the binaries in `Bin/`. | §2.2.8: porting WiX 3 is dropped. |
| D2 | Serialization (`sgen.exe`, BinaryFormatter…) can be replaced by built-in features. The component displays real-time information, **without persistence**: no old serialized data has to be read after the migration. | Remove BinaryFormatter, `sgen` and ISerializable serialization **without backward compatibility**. Use the built-in `XmlSerializer` (or `System.Text.Json`) where useful. | §2.2.1 and §2.2.2: lower cost, no format to preserve. Note: the Visual Studio designer (including for .NET 10) still saves `ImageList`s as `ImageStream` entries in `binary.base64` format (e.g. `FormImageListTest.resx`, §5.4). WinForms .NET 10 reads them without BinaryFormatter, which stays disabled: this is not a reintroduction of BinaryFormatter. |
| D3 | The component will be used on **Windows x64**. | `AnyCPU` libraries running as x64; demo built as `x64` / `win-x64`. | §2.2.5: fixing the P/Invoke signatures becomes **mandatory**. |
| D4 | Consumer projects **need the Visual Studio designer**. | Porting the designers to the out-of-process designer is **in scope**. | §2.2.4: the "designers" lot is no longer optional. Main risk of the project. |
| D5 | The owner can produce a `.nupkg` and publish it, at least privately. The agent has **no access** to that feed from its session. | Distribution as a **private NuGet package**. It is required for Visual Studio to find the designers. Publishing and testing in a real consumer project are done **by the owner**. | §2.2.4 and §2.2.8: a plain DLL reference is probably not enough for the designers. |
| D6 | Replace the `.sln` with an **`.slnx`**. | Solution `Src/AFract.Navisuite.slnx` (named `Guifreaks.Navisuite.slnx` until lot 8; XML format of Visual Studio 2022 17.13+ / VS 2026 and of the .NET 9+ SDK). The old `.sln` is removed. | Lot 1. |
| D7 | Use a **`Directory.Build.props`** and a **`Directory.Packages.props`**. | `Src/Directory.Build.props` holds the common settings (`net10.0-windows` target, WinForms, signing, metadata). `Src/Directory.Packages.props` enables central NuGet package management (`ManagePackageVersionsCentrally`). | Lot 1. |
| D8 | Replace the **`AssemblyInfo.cs`** files with their modern equivalent. | The 4 `Properties/AssemblyInfo.cs` files are removed. Title, company, copyright and versions are generated by the SDK from MSBuild properties. `ComVisible(false)` becomes an `<AssemblyAttribute>`. The assembly `Guid`s are not kept: they are only used for COM exposure, which is not used. `AssemblyVersion` stayed at 2.0.0.0 in lot 1, then became **3.0.0.0** in lot 8 (D10); it is referenced by the `[Designer("…")]` attributes. | Lot 1. |
| D9 | Question 1 (issue #1): replace the `keybd_event` keystroke simulation? → **option 2 chosen**. The demo must illustrate this case, and the test must be described in the issue. | `PopupWindowHelper.ShowPopup` sets the focus with `popup.SelectNextControl(null, true, true, true, true)`: the focus moves **inside the popup only**. The `keybd_event` P/Invoke is removed. The demo adds a test case in the "Colors (B2)" band. | Lot 4 done. Manual test added to lot 5 (§4.3 bis). |
| D10 | Plan a **major version increment**. | Next major version: **3.0.0**. Applied to `AssemblyVersion` (previously fixed at 2.0.0.0), `FileVersion` and the NuGet package (`3.0.0-preview.1` during the migration, then `3.0.0`). **The `[Designer("…, Version=2.0.0.0, …")]` attributes must be updated at the same time**, otherwise Visual Studio no longer finds the designers. | ✅ Done (lot 8). |
| D11 | Consider a **prefix change** (`Guifreaks.*`). | **Chosen prefix: `AFract`** (answer to question 2). `Guifreaks.*` becomes `AFract.*` for folders, projects, assemblies, namespaces, the solution (`AFract.Navisuite.slnx`) and the NuGet package (`AFract.Navisuite`). The **original copyright information** is kept in full in `Directory.Build.props` (comment and `Copyright` property). | ✅ Done (lot 8). Breaking change for consumer projects (§6.1). |
| D12 | **Review the license** of the original project. | First findings in §6.2. **Decision (answer to question 3)**: include **both licenses** in the package. The `.nupkg` declares `MIT AND BSD-3-Clause` and contains `licenses/MIT/LICENSE.txt` (copy of `LICENSE`) and `licenses/BSD-3-Clause/License.txt` (copy of `AFract.Navisuite/License.txt`), both checked identical to the originals. | ✅ Done. |
| D13 | License: **do not touch the headers**. | The license headers of the source files (BSD 3-Clause), `LICENSE` (MIT) and both `License.txt` files stay **unchanged**. The renaming skips the `#region License and Copyright` block. Checked: the 63 headers are identical to the original. | ✅ Applied in lot 8. |
| D14 | Generate a **new `Key.snk`** (answer to question 2). | A **single key** `Src/Key.snk` (RSA 2048) replaces the 4 original keys. It is referenced by `Directory.Build.props` and shared by all assemblies. New token: **`6ab372b87c86c73c`**, updated in the `[Designer]` attributes. | ✅ Done. The key is **committed in a public repository**: it holds no secret, which has no consequence on .NET 10, as it does not validate strong names (assembly identity only). |
| D15 | Visual Studio ignores the original designers in the out-of-process designer (see §5.2). Adding a dependency approved by the owner. | The three designers of `AFract.Navisuite.Design` derive from `Microsoft.DotNet.DesignTools.Designers.ParentControlDesigner`, from the **`Microsoft.WinForms.Designer.SDK` 1.6.0** package (Microsoft). Compile-time reference only (`PrivateAssets="all"`), version in `Directory.Packages.props`. The package only contains reference assemblies: the Visual Studio designer provides the implementation. `Verbs`, `EnableDesignMode` and `GetService` exist as such in the SDK class. Adaptations (see §5.2): clicks on band buttons and group headers handled by **glyphs** (`ClickGlyph`, `ClickBehavior`, `GetGlyphs`) instead of `WndProc`; "Add band.." verb run in a transaction with a change notification on `Controls`. The thumbnails drawn by the `Large/SmallImageIndex` editors in the property grid are **dropped** (they would require a .NET Framework client part). | Lot 6. Builds without warnings; nothing from the SDK in the demo output or in the `.nupkg`. Validated by the owner in Visual Studio 2026 (§4.3). `AFract.Navisuite.Design` can no longer be loaded outside the Visual Studio designer. |
| D16 | `AFract.Common` is ambiguous with the owner's other `AFract.*` packages. | Project, folder, assembly and namespace renamed **`AFract.Navisuite.Common`**. The package keeps its ID (`AFract.Navisuite`) and its version (**3.0.0**, republished by the owner); its `lib/` folder now contains `AFract.Navisuite.Common.dll`. | Breaking change only for code that uses the `AFract.Common` namespace directly (`using AFract.Common;` → `using AFract.Navisuite.Common;`). Since the version number is unchanged, the old 3.0.0 copy must be removed from the NuGet caches before restoring. |
| D17 | Same reason as D16 for `AFract.Design`. | Project, folder, assembly and namespace renamed **`AFract.Navisuite.Design`**; in the package: `Design/WinForms/Server/AFract.Navisuite.Design.dll`. The four `[Designer("…")]` strings (`NaviBar`, `NaviBand`, `NaviBandCollapsed`, `NaviGroup`) are updated: checked in the compiled `AFract.Navisuite.dll`, each one names an existing type of `AFract.Navisuite.Design` with the right assembly name, version (3.0.0.0) and token (`6ab372b87c86c73c`). Package ID and version unchanged (3.0.0). | No change for consumer code (designers are only named by these strings). The validations of §4.3 and J4 were done with the `AFract.Design` name: to be repeated in Visual Studio with the republished package, after removing the old 3.0.0 copy from the NuGet caches. |

**NuGet package structure** expected from the WinForms Designer SDK documentation, written before the migration. Final structure, validated in Visual Studio: §5.3 (no client part, D15).

```
lib/net10.0-windows/                         → Guifreaks.Common.dll, Guifreaks.Navisuite.dll (runtime)
lib/net10.0-windows/Design/WinForms/Server/  → server part of the designers (Guifreaks.Design)
lib/net472/Design/WinForms/                  → client part, only if an editor needs it
```

---

## 4. Migration plan

### 4.1 Lots and revised estimate

| # | Lot | Content | Estimate | Uncertainty |
|---|---|---|---|---|
| 1 | Projects | Conversion of the 4 csproj to the SDK format (`net10.0-windows`, `UseWindowsForms`, x64); removal of ClickOnce, bootstrappers, `sgen` and of the `System.Design` 2.0 reference | 0.5 – 1 d | low |
| 2 | Serialization | Replacing the `ImageStream` entries of the demo resx with embedded PNG files; removal of `NaviBarToolboxItem` (dead code), CAS and `Guifreaks.Navisuite.XmlSerializers.dll`; `new XmlSerializer(typeof(NaviBarSettings))` in the demo | 0.25 – 0.5 d | low |
| 3 | Build | Fixing errors and warnings (SYSLIB*, analyzers); resources through `Text.ResourceManager` | 0.5 – 1 d | medium |
| 4 | Native x64 | `SendMessage`, `PostMessage` and `keybd_event` signatures fixed for 64-bit; `keybd_event` replaced with `SelectNextControl` / `ProcessTabKey` | 0.5 d | low |
| 5 | Rendering | Visual tests of the demo: 100 / 150 / 200% DPI, default font, Arabic (RTL); layout fixes | 1 – 3 d | **high** |
| 6 | Designers | Porting `NaviBarDesigner`, `NaviBandDesigner`, `NaviGroupDesigner` and the `Large/SmallImageIndexEditor` editors to the out-of-process designer | 2 – 5 d | **high** |
| 7 | Delivery | Removal of `Src/Guifreaks.Installer/` and `Bin/`; `.nupkg` configuration (structure above); test in a consumer project | 0.75 – 1.5 d | medium |
| | | **Total** | **≈ 5.5 – 12.5 d** | |

### 4.2 Order and milestones

| Milestone | Lots | Exit criterion |
|---|---|---|
| J1: it builds | 1, 2, 3 | The solution builds for `net10.0-windows` without BinaryFormatter, `sgen` or WiX. |
| J2: it runs | 4, 5 | The demo starts as x64 and the display is validated at the 3 DPI levels and in RTL. |
| J3: designer OK | 6 | The controls work in the Visual Studio designer (see 4.3). |
| J4: delivered | 7 | The private `.nupkg` is published and used by a real consumer project. |

### 4.3 Designer validation (J3)

Validated in Visual Studio 2026, with the demo (project reference) and then with the NuGet package:
- [x] adding a `NaviBar` from the toolbox;
- [x] "Add band.." verb: the band is created, saved in `*.Designer.cs` and can be undone. With `VisibleLargeButtons = 0` (default value) and no text or image, its button is a small empty button at the bottom of the bar: original behavior of the control;
- [x] click on a band button: the band is selected and activated;
- [x] click on the header of a selected group: `Expanded` toggles;
- [x] control dropped in a band: placed in its `ClientArea`;
- [x] `LargeImageIndex` / `SmallImageIndex` drop-down lists (type converters, server side), with `FormImageListTest` (§5.4): indexes listed, button icon updated. The preview thumbnail in the property grid is dropped (D15);
- [x] with the `AFract.Navisuite` 3.0.0 NuGet package, in a real consumer project that used the original version (J4): existing form reloaded without error, designer and runtime validated by the owner. Designer log: `AFract.Design` loaded from the package (`Design/WinForms/Server`) although the project does not reference it, `NaviBarDesigner` and `NaviBandDesigner` resolved without fallback, no error or warning.

### 4.3 bis Focus test in the band popup (D9)

In the demo, on Windows:
1. Uncheck **"Block opening of band Colors (B2)"**, then activate the **"Colors (B2)"** band (active at startup). When the box is checked, the demo cancels any activation of this band and explains it in a message: original demonstration of cancellation through `ActiveBandChanging` (original message: "Test succeeded").
2. Collapse the bar (*Collapsed* box or collapse button).
3. Click the collapsed area of the bar: the band opens in a **popup**.
- [ ] The **"First field"** field has the focus (visible caret); the indicator shows `Focus: textBoxPopupFirst`.
- [ ] **Tab** moves to "Second field" then to "OK"; **Shift+Tab** moves back.
- [ ] The title bar of the main window **stays active** while the popup is open.
- [ ] Clicking outside the popup, or switching to another application (Alt+Tab): the popup **closes**.
- [ ] No keystroke is sent to another window (a possible regression with the old `keybd_event`, to be confirmed).
- [ ] Same test with the **"Right to left"** box checked: the popup opens on the left of the bar.

### 4.4 Split of the work

| Who | What |
|---|---|
| Agent (on a branch, never on `master`) | Lots 1 to 4 and 7 (code and package configuration); preparation of lot 6 |
| Owner | Builds and tests on Windows / Visual Studio (J2, J3); producing and publishing the private `.nupkg` (J4); merge to `master` |

### 4.5 Open risks

- ~~**Out-of-process designer**~~: the original designers were ignored by Visual Studio (§5.2); ported to the WinForms Designer SDK (D15), they are validated with the demo and with the package in a consumer project (J4).
- ~~**NuGet package**~~: structure validated with the 3.0.0 package: Visual Studio loads `AFract.Design` from `Design/WinForms/Server`.
- ~~**No .NET 10 build done**~~: build done (§5), from the command line as well as with the Visual Studio 2026 MSBuild.
- ~~**Public `Key.snk` keys**~~: replaced by a single key (D14), token `6ab372b87c86c73c`. It is still public: never reuse it elsewhere.

---

## 5. Progress and findings during the migration

Built first with the **.NET SDK 10.0.115** (Linux, `EnableWindowsTargeting`), then on Windows with the .NET SDK 11.0.100 and the **Visual Studio 2026 MSBuild**. The latter revealed the AL1078 error (§5.2), which does not show with `dotnet build`. The **designer** is validated in Visual Studio 2026 (§4.3); the visual validation of lot 5 remains.

### 5.1 Status of the lots

Added: **lot 8**, major version and prefix (D10, D11), estimated at 0.5 – 1 d. ✅ **Done** (see §6.3).


| Lot | Status | Commit(s) |
|---|---|---|
| 1: SDK projects, `.slnx`, `Directory.*.props`, removal of `AssemblyInfo.cs` | ✅ done | `5a73604`, `81cea29` |
| 2: legacy serialization | ✅ done | `c8f3688` |
| 3: clean build | ✅ done: **0 warnings, 0 errors** (Release, full build) | `dc35676` |
| 4: x64 P/Invoke and `keybd_event` | ✅ done (`keybd_event` replaced with `SelectNextControl`, D9) | `dc35676`, see the history |
| 5: visual validation | ⏳ to be done **by the owner**, on Windows | – |
| 6: designers | ✅ ported to the WinForms Designer SDK (D15), validated with the demo and with the package (J4) | lot 7, D15 |
| 7: installer, `Bin/`, NuGet package | ✅ done; 3.0.0 package published by the owner and validated in a real consumer project (J4) | see the branch history |
| 8: major version and `AFract` prefix (D10, D11) | ✅ done (§6.3) | `dd9fa79` |

### 5.2 New findings (not visible in the static analysis)

| Finding | Resolution |
|---|---|
| **WFO1000** (WinForms .NET 9+ analyzer, as an **error**): 12 public or internal control properties do not state their designer serialization. | Explicit `[DesignerSerializationVisibility]`, **with identical behavior**: `Visible` for the 10 public ones, `Hidden` for `Order` and `OriginalOrder` (internal, never serialized). |
| **WFDEV004**: `Form.Closed` is obsolete. | Replaced with `Form.FormClosed` (`PopupWindowHelper`). |
| **CA5369** (security): `XmlSerializer.Deserialize(TextReader)` in the demo. | Reading through `XmlReader.Create(...)`: DTDs forbidden. |
| **NU1012**: the package `lib/` folder must include the platform version. | `lib/net10.0-windows7.0/` (default value of `net10.0-windows`). |
| **NETSDK1187**: `nl-nl` culture not normalized. | `Text.nl-nl.resx` renamed to `Text.nl-NL.resx`. |
| Public key token of `Guifreaks.Design` after migration. | Checked: **v2.0.0.0, token `86dab5aa2dd98116`**, identical to the `[Designer("…")]` attributes. Since D10 and D14: v3.0.0.0, token `6ab372b87c86c73c`. |
| **AL1078** with the Visual Studio MSBuild ("Error signing assembly -- Access is denied"): the `ar` and `nl-NL` satellites of `AFract.Navisuite` are produced there by `al.exe` (.NET Framework tool), which fails to sign with `Key.snk`. `dotnet build` is not affected: it produces them with Roslyn. | `GenerateSatelliteAssembliesForCore=true` in `Directory.Build.props`: Roslyn produces the satellites in both cases. Checked: satellites in v3.0.0.0, token `6ab372b87c86c73c`. |
| **Satellites missing from the package** with a `dotnet pack` on a clean repository: the `*\AFract.Navisuite.resources.dll` wildcard was evaluated when the packaging project was loaded, before the build. A second pack included them. | Inclusion moved to a target run before `_GetPackageFiles` (`IncludeSatelliteAssemblies`). Checked: `ar/` and `nl-NL/` present after a pack on an empty output. |
| **Designer of `FormMain` (demo)**: `FileNotFoundException` on `AFract.Design`, then "Could not determine a valid designer type" for `NaviBarDesigner`, `NaviBandDesigner`, `NaviGroupDesigner`. The `[Designer("…")]` attributes only name the assembly as a string: nothing copied `AFract.Design.dll` to the demo output, where the out-of-process designer looks for the project assemblies. | `ProjectReference` to `AFract.Design` in the demo. A project consuming the package does not need it (`Design/WinForms/Server`). Checked: DLL present in the output and loaded by the Visual Studio designer. |
| **Designers replaced by a generic designer** in Visual Studio: no "Add band.." verb, controls dropped in the band instead of its client area, no band switch on click. Designer log (Verbose level): `Falling back to 'Microsoft.DotNet.DesignTools.Designers.ParentControlDesigner' for 'AFract.Design.NaviBarDesigner'`, same for `NaviBandDesigner` and `NaviGroupDesigner`. The out-of-process designer does not use designers derived from `System.Windows.Forms.Design.ParentControlDesigner`. Outside Visual Studio, in a .NET 10 `DesignSurface`, the same designers worked (verb included). | Base class from the WinForms Designer SDK (D15). Log: the designers are resolved, no more "Falling back". |
| **Clicks without effect** on band buttons and group headers, even with the SDK designers. The out-of-process designer handles the mouse in its `BehaviorService` and does not forward clicks to the control window: the `WndProc` of the designers (`WM_LBUTTONUP` interception) never receives them, even when overriding `GetHitTest`. | Glyphs: `GetGlyphs` adds a `ClickGlyph` for each visible band button (`NaviBarDesigner`) and on the group header when the group is the primary selection (`NaviGroupDesigner`, original rule: a first click selects); `ClickBehavior` runs the action on a left click. The `WndProc` code is removed. Validated in Visual Studio. |
| **"Add band.." could not be undone** (`UndoUnitDiscarded` in the log): the band was created outside a transaction. | `DesignerTransaction` and `RaiseComponentChanging` / `RaiseComponentChanged` on `Controls`. |
| **Visual Studio crash** when rebuilding with a form open: `NullReferenceException` in `DesignerHost.BeginLoad` when the designer process restarts, invisible bar afterwards. The stack is entirely inside Visual Studio. | Close the form before rebuilding. |
| **Options menu in Arabic** in the demo: the original `FormMain` forced `CurrentUICulture = new CultureInfo("ar")` at startup. The component has English as its neutral language (`Text.resx`), plus `ar` and `nl-NL`. | Line removed: the texts follow the Windows display language (English when there is no translation). RTL is tested with the "Right to left" box; the Arabic translation, with Windows in Arabic. |
| `LargeImageIndexEditor` / `SmallImageIndexEditor` editors: they draw the image thumbnail on the left of the value in the property grid (`PaintValue`). This drawing is done **by Visual Studio** (.NET Framework), which cannot load `AFract.Navisuite.Common` (.NET 10): `TypeResolution: type = AFract.Navisuite.Common.LargeImageIndexEditor not found`, without the server process prefix. | Thumbnail **dropped**: it would require a .NET Framework client part (net472 project, `Microsoft.DotNet.DesignTools.Client`, client folder in the package), out of proportion for a preview. The value can still be edited (drop-down list of the type converters, server side) and the band button, drawn by the control, shows the image. |

### 5.3 NuGet package

Project `Src/AFract.Navisuite.Package` (packaging only).
**Why a separate project rather than packaging in `AFract.Navisuite`**: the package gathers the outputs of three projects, including `AFract.Navisuite.Design`. But `AFract.Navisuite.Design` references `AFract.Navisuite` (the designers handle `NaviBar` and `NaviBand`), while `AFract.Navisuite` only knows its designers through the strings of the `[Designer("…")]` attributes.
- Packaging from `AFract.Navisuite` would require building `AFract.Navisuite.Design` before the pack: a `ProjectReference` to it would be **circular**, and calling the `MSBuild` task on `AFract.Navisuite.Design` would amount to rebuilding `AFract.Navisuite` from itself (inferred from how MSBuild works, not tested).
- The workaround, picking `AFract.Navisuite.Design.dll` from `bin` by its path, only works if the solution was built first: otherwise the package is produced **without the designer, silently**.
- `AFract.Navisuite.Common` would also need extra setup (`PrivateAssets="all"` and a target that includes the DLL): otherwise `pack` declares it as a dependency on an `AFract.Navisuite.Common` package that does not exist.

Placed at the end of the chain (`AFract.Navisuite.Common` → `AFract.Navisuite` → `AFract.Navisuite.Design` → `AFract.Navisuite.Package`), the packaging project builds everything in the right order with a single `dotnet pack`, even on a clean repository. Its `ProjectReference`s use `ReferenceOutputAssembly="false"`: they only drive the build order. This split would have to be reconsidered if `AFract.Navisuite.Design` were removed (lot 6).

Producing the package:
- **Release build** of the solution (Visual Studio or `dotnet build -c Release`): the packaging project has `GeneratePackageOnBuild` in Release, the `.nupkg` is written to `Src/AFract.Navisuite.Package/bin/Release/`. A Debug build does not produce it;
- or explicitly, to a folder of your choice:

```
dotnet pack Src/AFract.Navisuite.Package/AFract.Navisuite.Package.csproj -c Release -o <folder>
```

Build outputs are in `bin/<Configuration>/`, without `net10.0-windows` or `win-x64` subfolders (`AppendTargetFrameworkToOutputPath` and `AppendRuntimeIdentifierToOutputPath` set to `false` in `Directory.Build.props`). The packaging project reads the DLLs according to this setting (`_PkgOut`). Checked with the Visual Studio 2026 MSBuild: Release build on an empty output, complete package (DLLs, `ar` and `nl-NL` satellites, designer, licenses, README).

Package content (`AFract.Navisuite.3.0.0.nupkg`):

```
lib/net10.0-windows7.0/AFract.Navisuite.Common.dll
lib/net10.0-windows7.0/AFract.Navisuite.dll
lib/net10.0-windows7.0/ar/AFract.Navisuite.resources.dll
lib/net10.0-windows7.0/nl-NL/AFract.Navisuite.resources.dll
lib/net10.0-windows7.0/Design/WinForms/Server/AFract.Navisuite.Design.dll
```

Checked: a `net10.0-windows` / `win-x64` WinForms project that references this package (local source) **builds without warnings**. It gets `AFract.Navisuite.Common`, `AFract.Navisuite` and the satellite resources, but **not** `AFract.Navisuite.Design`, which is reserved for the designer.

Package version: `3.0.0`, the `Version` value from `Directory.Build.props` (major platform change, D10). The `-preview.1` suffix was removed after the designer was validated in Visual Studio (lot 6). `AssemblyVersion`: 3.0.0.0.


### 5.4 Demo

| Item | Details |
|---|---|
| **`FormImageListTest`** (new), opened by the "ImageList test" button of `FormMain` | Designer test form for `LargeImageIndex` / `SmallImageIndex`. The `ImageList`s of `FormMain` are filled at runtime (`LoadImageLists`, from the embedded PNG files): in the designer they are empty and the drop-down list only offers "(none)". Those of `FormImageListTest` were filled in the designer with the PNG files of `ImgLarge/` and `ImgSmall/`: `ImageStream` in `FormImageListTest.resx`, the standard format of a WinForms project, read without error on .NET 10. A first attempt with hand-written `Images.Add(resources.GetObject(...))` calls in `InitializeComponent` failed: the designer ignored them, then removed them on save. |
| **"Block opening of band Colors (B2)"** box (checked by default) | The original demo cancels any activation of "Colors (B2)" in `ActiveBandChanging` (cancellation demonstration), with the message "Test succeeded". The cancellation now depends on the box, to allow the popup focus test (§4.3 bis), and the message explains what was cancelled. |
| Culture forced to Arabic | Removed (see §5.2). |
| Layout | The "ImageList test" button and the blocking box form a test row below the log, anchored to the bottom; `ClientSize` goes from 883×743 to 883×770. |
| **`FormMain` saved again with Visual Studio 2026** | `FormMain.Designer.cs` rewritten in the current style (no `this.`, arrays on one line). Comparison of the `InitializeComponent` statements before and after, once these formatting differences are neutralized: **nothing lost** (39 fields, texts, list items, tree nodes, events, bands, groups, `ActiveBand`, `ImageList`s identical). Only the geometry changes: `AutoScaleDimensions` goes from 6×13 to 8×20 (.NET default font), positions and sizes scaled (≈ ×1.33 in width, ×1.54 in height), explicit `Margin`s, explicit `ExpandedHeight` and `Height` on the `NaviGroup`s. At runtime, the old file was already scaled this way (`AutoScaleMode.Font`). `FormMain.resx`: 16 identical entries, only the line endings change. The `.Designer.cs` file now mixes CRLF and LF (written by Visual Studio, not normalized). |

---

## 6. Version, prefix and license (D10 to D12)

### 6.1 Impact of a prefix change (D11)

Renaming `Guifreaks.*` affects:

| Item | Current example | Remark |
|---|---|---|
| Assembly, project and folder names | `Guifreaks.Navisuite.dll` | – |
| C# namespaces | `namespace Guifreaks.Navisuite` | **Breaking change** for consumer projects: their `*.Designer.cs` files contain `Guifreaks.Navisuite.NaviBar`, etc. They will need a search and replace. |
| `[Designer("…")]` attributes (strings) | `"Guifreaks.Design.NaviBarDesigner, Guifreaks.Design, Version=2.0.0.0, PublicKeyToken=86dab5aa2dd98116"` | Type name, assembly, version and token to be updated together (with D10). |
| Hard-coded resource names | `ResourceManager("Guifreaks.NaviSuite.Resources.Text", …)` | To be replaced with the generated `Text.ResourceManager` class. |
| Toolbox bitmaps | `Guifreaks.Navisuite.NaviBar.bmp` resource | The name depends on the namespace: it follows automatically if the RootNamespace changes. |
| NuGet package ID | `Guifreaks.Navisuite` | New ID. |
| `Key.snk` signing keys | public in the repository | Opportunity to generate new keys (new tokens to update in the `[Designer]` attributes). |

Estimate: 0.5 to 1 d, plus updating the consumer projects.

### 6.2 License: first findings (D12)

| Source | License | Holder |
|---|---|---|
| `LICENSE` (repository root), README, license shown by GitHub | **MIT** | "Copyright (c) 2017 Jacob Mesu" |
| Header of **each `.cs` source file** and `Src/Guifreaks.Navisuite/License.txt` | **BSD 3-Clause** | "Copyright (c) Guifreaks - Jacob Mesu" |
| CodeProject article quoted by the README | **not checked** | – |
| Former `Properties/AssemblyInfo.cs` (`AssemblyCompany` "Guifreaks") | – | `Guifreaks.Common`: "Copyright © Guifreaks 2009-2011"; `Guifreaks.Navisuite`: "Copyright © Guifreaks bv 2009-2011"; `Guifreaks.Design` and `Guifreaks.NavisuiteDemo`: "Copyright © Guifreaks 2009-2010" |

Original repository: `jacobmesu/Guifreaks-Navisuite`. This repository is a fork of it.

**What is established:**
- Both licenses (MIT and BSD 3-Clause) allow modification and redistribution, including in binary form and in a private or commercial project.
- Both require **keeping the copyright notice and the license text**. For the BSD license, this also applies to binary distribution: they must be included in the documentation or in the shipped files.

**What remains open (interpretation, not legal advice):**
- **MIT / BSD-3 inconsistency**: it is unclear which one prevails. The 2017 `LICENSE` file is more recent than the headers (2009-2011), but it does not explicitly replace them. Cautious approach: comply with **both**, i.e. keep the headers and the `LICENSE` file, and include both texts in the package.
- **Clause 3 of the BSD license**: the "Guifreaks" name may not be used to promote a derived product without written permission. This argues for the **prefix change** (D11), while always **stating the origin** (copyright notice).
- ~~**Package metadata**~~: the `.nupkg` declared `PackageLicenseExpression = MIT`, probably incomplete. Settled by D12: `MIT AND BSD-3-Clause`, with both license texts.
- **License of the CodeProject article** (often CPOL on that site): not checked yet. To be checked if any code comes from it.
- Contacting the original author (Jacob Mesu) could resolve the ambiguity.

### 6.3 Lot 8 done

| Item | Before | After |
|---|---|---|
| Solution | `Src/Guifreaks.Navisuite.slnx` | `Src/AFract.Navisuite.slnx` |
| Projects / assemblies / namespaces | `Guifreaks.Common`, `Guifreaks.Navisuite`, `Guifreaks.Design`, `Guifreaks.NavisuiteDemo` | `AFract.Common` (renamed `AFract.Navisuite.Common`, D16), `AFract.Navisuite`, `AFract.Design` (renamed `AFract.Navisuite.Design`, D17), `AFract.NavisuiteDemo` |
| NuGet package | `Guifreaks.Navisuite` 3.0.0-preview.1 | `AFract.Navisuite` **3.0.0-preview.1** (pre-release until lots 5 and 6 were validated; 3.0.0 since, §5.3) |
| `AssemblyVersion` / `FileVersion` | 2.0.0.0 | **3.0.0.0** |
| `[Designer]` attributes | `Guifreaks.Design.…, Version=2.0.0.0` | `AFract.Design.…, Version=3.0.0.0, PublicKeyToken=6ab372b87c86c73c` (`AFract.Navisuite.Design.…` since D17) (new key, D14; checked in the compiled DLL) |
| `Company` / `Authors` | Guifreaks | `AFract` / `Jacob Mesu (Guifreaks); AFract` |
| `Copyright` | varies by project | Original notices kept, followed by "Modifications Copyright © 2026 AFract"; full details in a comment in `Directory.Build.props` |
| Hard-coded resource names | `"Guifreaks.NaviSuite.Resources.Text"` | generated class `AFract.Navisuite.Resources.Text.ResourceManager` |
| `Guifreaks.Navisuite.v12.suo` | VS 2013 user options under version control | removed |

**Not changed:**
- the license headers, `LICENSE` and the `License.txt` files (D13);
- the `case "Office Guifreaks":` string in the demo (empty branch, unrelated to the technical identity);
- ~~the `Key.snk` signing keys, reused~~ → later replaced by a single key (D14), new token `6ab372b87c86c73c`.

**Checked:** 0 warnings and 0 errors; `AFract.Navisuite.3.0.0-preview.1.nupkg` package with the same structure as before; a consumer project that references it builds; no `Guifreaks.` string in `AFract.Navisuite.dll`.

**Migrating consumer projects:** replace the `Guifreaks.Navisuite` package reference with `AFract.Navisuite`, then replace `Guifreaks.Navisuite` with `AFract.Navisuite` and `Guifreaks.Common` with `AFract.Navisuite.Common` in their sources, including the `*.Designer.cs` and `.resx` files.
