# AFract.Navisuite

Outlook style navigation pane control for Windows Forms, migrated to **.NET 10**.

## Credits

AFract.Navisuite is a fork of **[Guifreaks Navisuite](https://github.com/jacobmesu/Guifreaks-Navisuite)**, created by **Jacob Mesu** (Guifreaks). All the design and the original code of the controls are his work:

- Copyright © Guifreaks - Jacob Mesu 2009-2011 (Guifreaks bv), BSD 3-Clause license (source file headers, `Src/AFract.Navisuite/License.txt`);
- Copyright © 2017 Jacob Mesu, MIT license (`LICENSE`).

The original documentation is still the reference for using the controls: [A Serious Outlook Style Navigation Pane Control](http://www.codeproject.com/Articles/43181/A-Serious-Outlook-Style-Navigation-Pane-Control) on CodeProject.

The original copyright notices and license texts are kept unchanged. As required by clause 3 of the BSD license, the "Guifreaks" name is not used for this derived work: the projects, assemblies and package are named `AFract.*`.

## What this fork changes

The goal is to keep the controls usable in modern applications, without changing their behavior:

- **.NET 10**: the libraries target `net10.0-windows` (Windows x64) instead of .NET Framework 4.0. SDK-style projects, `.slnx` solution, central package management.
- **No legacy serialization**: BinaryFormatter, `sgen` and Code Access Security are removed.
- **x64 fixes**: P/Invoke signatures corrected for 64-bit. The popup no longer simulates Tab keystrokes with `keybd_event` (global synthetic input): the focus is set with `SelectNextControl`, inside the popup only.
- **Visual Studio designer**: the designers are ported to the out-of-process WinForms designer of Visual Studio (WinForms Designer SDK), including the "Add band.." verb, band switching and group expand/collapse on the design surface.
- **NuGet package**: the `AFract.Navisuite` package contains the runtime libraries and the designer (`Design/WinForms/Server`). The WiX installer is removed.
- **Version 3.0.0**, with a new signing key.

The full migration notes (findings, decisions, validation, known limitations) are in [docs/Migration-Net10.md](docs/Migration-Net10.md) ([version française](docs/Migration-Net10.fr.md)).

### Known limitations

- In the Visual Studio property grid, `LargeImageIndex` / `SmallImageIndex` no longer show an image thumbnail next to the value. The value can still be chosen from the drop-down list, and the band button shows the image.
- The visual validation at 150% / 200% scaling and in right-to-left mode is not completed yet.

## Migrating from Guifreaks Navisuite

This is a **breaking change** for existing projects:

1. Replace the `Guifreaks.Navisuite` reference with the `AFract.Navisuite` package.
2. Replace `Guifreaks.Navisuite` with `AFract.Navisuite` and `Guifreaks.Common` with `AFract.Navisuite.Common` in your sources, including `*.Designer.cs` and `.resx` files.

## Getting started

Requirements: .NET 10 SDK, Windows x64. Open `Src/AFract.Navisuite.slnx` and run the `AFract.NavisuiteDemo` project.

```
dotnet build Src/AFract.Navisuite.slnx -c Release
```

The package is not published on nuget.org. A Release build produces it in `Src/AFract.Navisuite.Package/bin/Release/`. To write it to another folder:

```
dotnet pack Src/AFract.Navisuite.Package/AFract.Navisuite.Package.csproj -c Release -o artifacts
```

## License

The original project carries two licenses, and both apply to this fork:

- [MIT](LICENSE) (2017, Jacob Mesu);
- [BSD 3-Clause](Src/AFract.Navisuite/License.txt) (Guifreaks - Jacob Mesu, in the header of each source file).

The NuGet package declares `MIT AND BSD-3-Clause` and includes both license texts.
