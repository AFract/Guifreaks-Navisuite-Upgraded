# AFract.Navisuite

> Fork of [Guifreaks Navisuite](https://github.com/jacobmesu/Guifreaks-Navisuite) by Jacob Mesu, migrated to .NET 10. The original copyright and license notices are kept (see `LICENSE`, `Src/License.txt` and the source file headers).

Outlook style navigation pane control for Windows Forms.

Documentation and more details available on [Codeproject](http://www.codeproject.com/Articles/43181/A-Serious-Outlook-Style-Navigation-Pane-Control) 

# Getting started
To get started check out the source, open `Src/AFract.Navisuite.slnx` and run the AFract.NavisuiteDemo project.

Requirements: .NET 10 SDK, Windows x64 (the libraries target `net10.0-windows`).

```
dotnet build Src/AFract.Navisuite.slnx -c Release
```

A Release build also produces the NuGet package in `Src/AFract.Navisuite.Package/bin/Release/`. To write it to another folder:

```
dotnet pack Src/AFract.Navisuite.Package/AFract.Navisuite.Package.csproj -c Release -o artifacts
```

The NuGet package contains the runtime libraries and the Visual Studio designer assembly (`Design/WinForms/Server`). See [docs/Migration-Net10.md](docs/Migration-Net10.md) for the .NET 10 migration notes.

# Development
This project is no longer under active development. 

## License

The control is available under [MIT license](https://opensource.org/licenses/MIT)
