# Guifreaks-Navisuite
Outlook style navigation pane control for Windows Forms.

Documentation and more details available on [Codeproject](http://www.codeproject.com/Articles/43181/A-Serious-Outlook-Style-Navigation-Pane-Control) 

# Getting started
To get started check out the source, open `Src/Guifreaks.Navisuite.slnx` and run the Guifreaks.NavisuiteDemo project.

Requirements: .NET 10 SDK, Windows x64 (the libraries target `net10.0-windows`).

```
dotnet build Src/Guifreaks.Navisuite.slnx -c Release
dotnet pack Src/Guifreaks.Navisuite.Package/Guifreaks.Navisuite.Package.csproj -c Release -o artifacts
```

The NuGet package contains the runtime libraries and the Visual Studio designer assembly (`Design/WinForms/Server`). See [docs/Migration-Net10.md](docs/Migration-Net10.md) for the .NET 10 migration notes.

# Development
This project is no longer under active development. 

## License

The control is available under [MIT license](https://opensource.org/licenses/MIT)
