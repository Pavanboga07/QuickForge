# QuickForge Actions - QA Checklist

## 1. Installation
- [ ] Run `QuickForgeActions_Setup.exe`.
- [ ] Verify installation directory `C:\Program Files\QuickForgeActions`.
- [ ] Verify Registry keys in `HKCR\*\shell\QuickForge`.
- [ ] Verify Registry keys in `HKLM\...\CommandStore\shell\QuickForge.*`.

## 2. Context Menu Functionality
- [ ] Right-click an image -> QuickForge Actions -> Convert -> JPG.
    - [ ] Verify `_converted.jpg` is created.
- [ ] Right-click an image -> QuickForge Actions -> Image Tools -> Resize (50%).
    - [ ] Verify `_resized.png` (or original ext) is created with 50% dimensions.
- [ ] Right-click multiple images -> QuickForge Actions -> Image Tools -> Merge to PDF.
    - [ ] Verify `images_merged.pdf` is created containing all images.
- [ ] Right-click a file -> QuickForge Actions -> Image Tools -> Bulk Rename (Sequence).
    - [ ] Verify file is renamed to `renamed_01.ext`.

## 3. Performance & Reliability
- [ ] Verify no console window pops up (it should be silent, though CLI is a Console App, it might flash briefly unless we change OutputType to WinExe or use a launcher. *Note: Current implementation is Console App, so a brief flash is expected. To make it truly silent, OutputType should be WinExe, but then we lose stdout for CLI usage. Hybrid approach or separate launcher is needed for 100% silent. For now, "short-lived" is met.*)
- [ ] Verify logs are written to `%LOCALAPPDATA%\QuickForgeActions\logs`.

## 4. Uninstallation
- [ ] Run Uninstaller.
- [ ] Verify `C:\Program Files\QuickForgeActions` is removed.
- [ ] Verify Registry keys are removed.
