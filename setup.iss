; QuickForge Actions Inno Setup Script

#define MyAppName "QuickForge Actions"
#define MyAppVersion "1.0"
#define MyAppPublisher "QuickForge"
#define MyAppExeName "QuickForge.Cli.exe"

[Setup]
; NOTE: The value of AppId uniquely identifies this application.
; Do not use the same AppId value in installers for other applications.
; (To generate a new GUID, click Tools | Generate GUID inside the IDE.)
AppId={{A1B2C3D4-E5F6-7890-1234-567890ABCDEF}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={commonpf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=.
OutputBaseFilename=QuickForgeActions_Setup
Compression=lzma
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; NOTE: Don't use "Flags: ignoreversion" on any shared system files
Source: "QuickForge.Cli\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "QuickForge.Cli\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Registry]
; Cleanup Old Keys (Generic * association)
Root: HKCR; Subkey: "*\shell\QuickForge"; Flags: deletekey

; Top Level Menu: "QuickForge Actions" (Type-Based)

; Images (.jpg, .jpeg, .png, .webp)
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.jpg\shell\QuickForge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "QuickForge Actions"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.jpg\shell\QuickForge"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.jpg\shell\QuickForge"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.Merge;QuickForge.Convert;QuickForge.Tools"; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.jpeg\shell\QuickForge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "QuickForge Actions"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.jpeg\shell\QuickForge"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.jpeg\shell\QuickForge"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.Merge;QuickForge.Convert;QuickForge.Tools"; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.png\shell\QuickForge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "QuickForge Actions"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.png\shell\QuickForge"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.png\shell\QuickForge"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.Merge;QuickForge.Convert;QuickForge.Tools"; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.webp\shell\QuickForge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "QuickForge Actions"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.webp\shell\QuickForge"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.webp\shell\QuickForge"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.Merge;QuickForge.Convert;QuickForge.Tools"; Flags: uninsdeletekey

; PDF (.pdf)
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.pdf\shell\QuickForge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "QuickForge Actions"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.pdf\shell\QuickForge"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Classes\SystemFileAssociations\.pdf\shell\QuickForge"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.Merge;QuickForge.PdfTools"; Flags: uninsdeletekey

; Directory (Folders)
Root: HKCR; Subkey: "Directory\shell\QuickForge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "QuickForge Actions"; Flags: uninsdeletekey
Root: HKCR; Subkey: "Directory\shell\QuickForge"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\{#MyAppExeName}"""; Flags: uninsdeletekey
Root: HKCR; Subkey: "Directory\shell\QuickForge"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.Merge;QuickForge.Tools"; Flags: uninsdeletekey

; Submenu 1: Convert
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Convert"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Convert"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Convert"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.ToJPG;QuickForge.ToPNG;QuickForge.ToWEBP;QuickForge.ToPDF"; Flags: uninsdeletekey

; Convert Items
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToJPG"; ValueType: string; ValueName: "MUIVerb"; ValueData: "JPG"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToJPG\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action convert --format jpg --source ""%1"""; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToPNG"; ValueType: string; ValueName: "MUIVerb"; ValueData: "PNG"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToPNG\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action convert --format png --source ""%1"""; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToWEBP"; ValueType: string; ValueName: "MUIVerb"; ValueData: "WEBP"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToWEBP\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action convert --format webp --source ""%1"""; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToPDF"; ValueType: string; ValueName: "MUIVerb"; ValueData: "PDF"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ToPDF\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action convert --format pdf --source ""%1"""; Flags: uninsdeletekey

; Submenu 2: Image Tools
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Tools"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Image Tools"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Tools"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.ResizeSmall;QuickForge.ResizeMedium;QuickForge.ResizeLarge;QuickForge.Compress;QuickForge.Rename"; Flags: uninsdeletekey

; Resize Items
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ResizeSmall"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Resize (25%)"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ResizeSmall\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action resize --resize 25 --source ""%1"""; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ResizeMedium"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Resize (50%)"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ResizeMedium\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action resize --resize 50 --source ""%1"""; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ResizeLarge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Resize (75%)"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.ResizeLarge\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action resize --resize 75 --source ""%1"""; Flags: uninsdeletekey

; Compress
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Compress"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Compress (Medium)"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Compress\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action compress --quality medium --source ""%1"""; Flags: uninsdeletekey

; Merge
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Merge"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Merge to PDF"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Merge\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action merge --source ""%1"""; Flags: uninsdeletekey

; Rename
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Rename"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Bulk Rename (Sequence)"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.Rename\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action rename --bulk-pattern A --base ""renamed"" --source ""%1"""; Flags: uninsdeletekey

; Submenu 3: PDF Tools
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.PdfTools"; ValueType: string; ValueName: "MUIVerb"; ValueData: "PDF Tools"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.PdfTools"; ValueType: string; ValueName: "SubCommands"; ValueData: "QuickForge.PdfToImage;QuickForge.CompressPdf"; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.PdfToImage"; ValueType: string; ValueName: "MUIVerb"; ValueData: "PDF to Image"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.PdfToImage\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action pdf-to-image --source ""%1"""; Flags: uninsdeletekey

Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.CompressPdf"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Compress PDF"; Flags: uninsdeletekey
Root: HKLM; Subkey: "SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\CommandStore\shell\QuickForge.CompressPdf\command"; ValueType: string; ValueData: """{app}\{#MyAppExeName}"" --action compress-pdf --source ""%1"""; Flags: uninsdeletekey

[Dirs]
Name: "{userappdata}\QuickForgeActions\logs"
Name: "{userappdata}\QuickForgeActions\config"
