# Xingwu · 星坞

[简体中文](README.md) · [MIT license](LICENSE) · **7.4.0-preview.1**

Xingwu is a Windows desktop toolbox with a compact panel at the top of your screen. Hover to see playback controls. Open the main window to collect file paths, take a note or browse clipboard history. The interface is currently in Simplified Chinese.

![Animated status panel with sample CPU and network readings](docs/Flow.gif)

## Build on Windows

Use 64-bit Windows 11 with the .NET Framework 4.x C# compiler and Windows Runtime components. No package restore is required. Extract the source, close any running copy of Xingwu, and run these commands from the repository root in PowerShell.

~~~powershell
.\build.ps1
.\build\星坞.exe
~~~

| Shortcut | Action |
| --- | --- |
| Ctrl + Alt + J | Toggle the main window |
| Ctrl + Alt + S | Pin a screen region to the desktop |
| Ctrl + Alt + V | Open clipboard history or its privacy settings |
| Esc | Dismiss the panel or cancel selection |

Drag a pinned image to move it, right-click to copy or save, and double-click to close. Use the tray menu if a shortcut conflicts with another app.

![Main window in dark mode](docs/Dark.png)

## Privacy and limitations

Clipboard history is off by default. Once enabled, it stays in memory unless you select 1, 7 or 30 days of retention. Saved entries use Windows DPAPI for the current user. Other software running under the same account may access them. Filtering can miss secrets. Pause recording before copying sensitive data.

Notes are plain text under `%LOCALAPPDATA%\PocketBox`. Screen selection temporarily captures the entire virtual desktop in memory. Music detection reads local media and audio sessions. Bluetooth battery estimates are experimental and target AirPods Max. Player permissions, audio devices and display scaling can affect results. See the [privacy notes in Chinese](PRIVACY.md).

## Tests

With Xingwu closed, run `.\build.ps1 -Test` on a Windows desktop. Tests use sample data, briefly register hotkeys and probe local audio and Bluetooth APIs. A successful exit does not certify hardware support. Keep the generated build directory private.

## License

[MIT](LICENSE). Retain the copyright and license notice when redistributing copies.
