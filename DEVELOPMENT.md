# AstroCursorLock development guide

**English** · [日本語](DEVELOPMENT.ja.md) · [User guide](README.md)

## Build and test on Windows

Exit any running copy of AstroCursorLock and run `build.cmd`. It uses the .NET Framework 4.x C# compiler and writes `dist/AstroCursorLock.exe`. Python is only needed for the tests.

- `python ui_test.py` — Close the game and any running copy of the app first. Tests Settings, English and Japanese, pause, resume and exit.
- `python status.py` — Start the game but exit the tray app first. Checks state transitions and exit.
- `python verify.py` — **Moves your actual mouse.** This coordinate test assumes a 2560 × 1440 primary display and a secondary display on the left. Do not run it during gameplay. Open the game menu, run `timeout /t 5 & python verify.py` in Command Prompt, return to the game within five seconds and leave the mouse alone.

## How it works

The app checks roughly every 15 ms whether the main window of `Astro-Win64-Shipping.exe` is in the foreground. Because `ClipCursor` alone did not reliably keep the pointer inside the game, the app installs a low-level Windows mouse hook (`WH_MOUSE_LL`) while the game is active. It clamps out-of-bounds movement to the edge of the game's client area and passes clicks and wheel events through unchanged. A periodic position check also corrects any drift. In-game overlays may not count as a separate foreground app.

## Verify a download

Open `SHA256SUMS.txt` on the [release page](https://github.com/tanabe1478/AstroCursorLock/releases/latest) for the version you downloaded. In PowerShell, run this command in the download folder:

```powershell
Get-FileHash .\AstroCursorLock.exe -Algorithm SHA256
```

Compare the hash with the published value, ignoring letter case. A match confirms the files are identical, not the publisher's identity.

## Releases

GitHub Actions builds the app, tests the UI and creates a preview MSIX on pushes to `main` and pull requests. Only a push of a release tag starting with `v` publishes the portable executable and SHA-256 checksum from that job. The portable executable is unsigned.

## Microsoft Store submission

The MSIX targets Windows 10 version 1809 (build 17763) or later. This minimum differs from the portable executable's.

1. Register, verify your identity and reserve the product name in [Partner Center](https://partner.microsoft.com/dashboard/windows/overview). Check fees and terms for your account and registration method.
2. Run `pwsh -File store/pack.ps1` to use MakeAppx from the Windows SDK to build `dist/preview.msix` with a placeholder identity. **This unsigned preview is not for distribution or submission.**
3. Copy the exact identity values from Partner Center and run `./store/pack.ps1 -Name '...' -Publisher '...' -PublisherDisplayName '...'`. The output is `dist/AstroCursorLock.msix`. The last version component is zero. No private key is required.
4. Test startup, gameplay, Alt + Tab, tray controls, exit and uninstall through private Store distribution. Prepare screenshots, descriptions, age ratings, privacy and support URLs. Review the certification result before making the app public.

Privacy URL: https://github.com/tanabe1478/AstroCursorLock/blob/main/PRIVACY.md

Suggested certification note: The runFullTrust capability is required for a standard Win32 desktop tray utility that checks the foreground window and constrains mouse movement via WH_MOUSE_LL while the Steam game is active. No elevation, injection, input recording or network access. Exit via tray menu. This is an independent utility, not an official game product.
