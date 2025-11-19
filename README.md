# QuickForge Actions

A lightweight native Windows context-menu utility for instant image/PDF conversions and file operations.

## Features
- **Convert**: JPG, PNG, WEBP, PDF
- **Image Tools**: Resize, Compress, Merge to PDF
- **File Operations**: Bulk Rename
- **Zero Overhead**: No background services. Runs on-demand.

## Installation
1.  Download the installer `QuickForgeActions_Setup.exe`.
2.  Run as Administrator.
3.  Right-click any file to see "QuickForge Actions".

## Developer Instructions

### Prerequisites
-   .NET 8 SDK
-   Inno Setup (for building installer)

### Build
```powershell
cd d:\QuickForge
dotnet build -c Release
```

### Publish (Single File)
```powershell
dotnet publish -c Release -r win-x64 --self-contained false /p:PublishSingleFile=true /p:PublishTrimmed=true
```

### Build Installer
1.  Install Inno Setup.
2.  Open `setup.iss`.
3.  Compile.

### Project Structure
-   `QuickForge.Core`: Business logic (ImageSharp, PdfSharpCore).
-   `QuickForge.Cli`: Command-line interface and entry point.
-   `QuickForge.Tests`: xUnit tests.

### Registry Integration
The installer handles registry keys. See `setup.iss` or `registry_integration.reg` for details.
