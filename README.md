# AstroCursorLock

**English** · [日本語](README.ja.md)

Keep your mouse cursor inside **ASTRONEER** on Steam, even when you play with multiple monitors. Switch to another app with **Alt + Tab** and the cursor moves freely again.

**[Download AstroCursorLock.exe](https://github.com/tanabe1478/AstroCursorLock/releases/latest/download/AstroCursorLock.exe)** · [User guide](https://tanabe1478.github.io/astro-cursor-lock/) · [Latest release](https://github.com/tanabe1478/AstroCursorLock/releases/latest)

The portable `.exe` runs on 64-bit Windows 10 (version 1703 or later) and Windows 11. No installation or administrator privileges required.

## Get started

1. Download `AstroCursorLock.exe` and double-click it.
2. No window opens. Click **∧** next to the clock and hover over the tray icon to confirm it says **AstroCursorLock**.
3. Switch to ASTRONEER. The cursor lock activates automatically while the game is in the foreground.

| To… | Do this |
|---|---|
| Pause or resume | Press **Ctrl + Alt + F10** (default) or double-click the tray icon. |
| Change the language or shortcut | Right-click the tray icon → **Settings**. Choose English or Japanese and Ctrl + Alt + F8 through F11. Changes last until you exit. |
| Quit | Right-click the tray icon → **Exit**. The × button only closes Settings. |
| Remove the portable version | Exit the app and delete the downloaded file. |

## What runs in the background?

After you close the game, AstroCursorLock stays in the tray in **Waiting** mode. It does not add itself to Windows startup.

- **While waiting**, it checks whether ASTRONEER is in the foreground. It does not read the contents of other windows.
- **While playing**, it stops the cursor at the edge of the game window. It stops monitoring mouse movement when you switch away.
- **No recording or network access.** The app does not log mouse activity or keystrokes. Windows handles the shortcut. The app does not modify game files or saves.

## Troubleshooting

- **Can't reach your other monitor?** Press **Ctrl + Alt + F10** or your chosen shortcut. If another app uses the same shortcut, press **Alt + Tab** and pause from the tray menu.
- **Download link not working?** Open the [latest release](https://github.com/tanabe1478/AstroCursorLock/releases/latest) and select `AstroCursorLock.exe` under **Assets**.
- **Windows shows a warning?** The portable executable is unsigned. Check the download source and [verify the file](DEVELOPMENT.md#verify-a-download). If you're unsure, don't run it.

[Privacy](PRIVACY.md) · [How it works and how to build it](DEVELOPMENT.md) · [Source code](AstroCursorLock.cs)
