<div align="center">

# Xingwu · 星坞

**A small Windows toolbox that lives at the top of your screen.**

Status capsule · Music controls · File drop zone · Quick notes · Clipboard history · Screenshot pinning

[![Download: Windows x64 ZIP](https://img.shields.io/badge/download-Windows%20x64%20ZIP-2ea44f?style=flat-square)](https://github.com/2537688785-crypto/Xingwu/releases/download/v7.4.0-preview.1/Xingwu-7.4.0-preview.1-win-x64.zip)
[![Windows build](https://github.com/2537688785-crypto/Xingwu/actions/workflows/windows.yml/badge.svg?branch=main)](https://github.com/2537688785-crypto/Xingwu/actions/workflows/windows.yml)
[![Version: 7.4.0-preview.1](https://img.shields.io/badge/version-7.4.0--preview.1-7c6cff?style=flat-square)](CHANGELOG.md)
[![Platform: Windows 11 x64](https://img.shields.io/badge/platform-Windows%2011%20x64-0078D4?style=flat-square)](#compatibility-and-known-limitations)
[![C# / WinForms](https://img.shields.io/badge/stack-C%23%20%2F%20WinForms-512BD4?style=flat-square)](#get-started)
[![License: MIT](https://img.shields.io/badge/license-MIT-3fb950?style=flat-square)](LICENSE)

[简体中文](README.md) · English · [Usage guide (Chinese)](docs/USAGE.md) · [Privacy (Chinese)](PRIVACY.md) · [Changelog](CHANGELOG.md) · [Contributing](CONTRIBUTING.md)

<img src="docs/Flow.gif" width="720" alt="Flowing gradient text on the Xingwu status capsule; network and CPU readings are sample data">

<sub>Status capsule · flowing gradient effect (network and CPU readings are sample data)</sub>

</div>

> [!NOTE]
> **7.4.0-preview.1 is a pre-release.** Download the Windows x64 ZIP from [Releases](https://github.com/2537688785-crypto/Xingwu/releases/tag/v7.4.0-preview.1) and run it after extracting — no build needed. The interface is Simplified Chinese only, and pre-release builds do not check for updates.

## Features

- **Status capsule** — Sits at the top of your screen and shows the current track, CPU and network activity, and headphone battery. Hover over it to expand the music controls, and choose flowing gradient, static glow or no text effect.
- **File drop zone** — Drag files or folders into the list and copy the selected items in one click, then paste them wherever you need. Xingwu only keeps their paths and never moves the originals.
- **Quick notes** — A note that saves automatically, with copy-all and insert-time actions.
- **Clipboard history** — Off by default and opt-in when needed. Supports text and image history, sensitive-content filtering, app exclusions and optional encrypted local retention.
- **Screenshot pinning** — Press `Ctrl + Alt + S`, select part of the screen and pin it to the desktop. Drag it around, copy or save it, or double-click to close it.
- **Quick launchers** — Open Desktop, Documents, Calculator, Notepad, Paint and Task Manager from the main window.

<p align="center">
  <img src="docs/Dark.png" width="820" alt="Xingwu main window in dark theme: Status capsule, Clipboard and Pin screenshot shortcuts at the top, with File drop zone and Quick notes below">
  <br>
  <sub>Xingwu main window · dark theme</sub>
</p>

<p align="center">
  <img src="docs/Blue62.png" width="420" alt="Expanded status capsule with music controls; track title is sample data">
  <br>
  <sub>Expanded status capsule · music controls (sample track)</sub>
</p>

## Get started

### Download and run

Get **Xingwu-7.4.0-preview.1-win-x64.zip** from the [Releases page](https://github.com/2537688785-crypto/Xingwu/releases/tag/v7.4.0-preview.1), extract it, and double-click **星坞.exe**. No installer or build is required.

This preview is unsigned; verify the ZIP's SHA-256 against [SHA256SUMS.txt](https://github.com/2537688785-crypto/Xingwu/releases/download/v7.4.0-preview.1/SHA256SUMS.txt). Close any older running copy before launching. If the older copy enabled launch at login, turn it off there first and re-enable it after the new version starts.

After launch, click the capsule at the top of the screen to open the main window. Right-click the capsule for the headphone check and local LRC lyrics menu.

### Run from source

**Requirements**: 64-bit Windows 11 with the built-in .NET Framework 4.x compiler and Windows Runtime components. No third-party packages are required.

Run the following in PowerShell:

```powershell
git clone https://github.com/2537688785-crypto/Xingwu.git
cd Xingwu
.\build.ps1
.\build\星坞.exe
```

Alternatively, download and extract the source archive and run the last two commands from the repository root.

### Default shortcuts

| Shortcut | Action |
| --- | --- |
| `Ctrl + Alt + J` | Show or hide the main window |
| `Ctrl + Alt + V` | Open clipboard history |
| `Ctrl + Alt + S` | Select and pin a screen region |
| `Esc` | Dismiss the panel or cancel selection |

If a global shortcut is unavailable, use the tray menu instead. You can also change the letter after `Ctrl + Alt` in Settings. For settings and usage details, see the [usage guide](docs/USAGE.md) (in Chinese).

## Privacy and data

- **Clipboard history is off by default.** Nothing is recorded until you opt in; without cross-restart retention, history stays in memory only.
- With retention enabled, history is encrypted with Windows DPAPI for the current user and can be kept for 1, 7 or 30 days. Other programs running under the same Windows account may still access it. Do not use it as a password manager.
- Filters skip some passwords, verification codes and other sensitive content, but cannot catch every secret. Pause recording before copying sensitive data. Notes are stored locally in plain text and are not suitable for credentials.
- The current source has no built-in telemetry or auto-updates, and no logic that uploads Bluetooth broadcasts. When opening an issue or sharing screenshots, mask notes, file paths, device details and clipboard contents.

See [PRIVACY.md](PRIVACY.md) (Chinese) for all switches, data locations and cleanup steps.

## Compatibility and known limitations

- **System**: 64-bit Windows 11. The interface is Simplified Chinese only. Mixed-DPI multi-monitor setups, sleep/resume and other Windows versions have not been fully tested.
- **Playback**: Recognizes common players such as Kugou, QQ Music, NetEase Cloud Music, Spotify and Apple Music by default, ignoring browsers and unrecognized players. Settings can limit detection to Kugou only or use the legacy “All system sounds” mode. The playback-source filter only affects what the capsule displays and never changes system volume; per-app volume comes from the default output device. A player must expose media information for title, cover and progress to appear, and missing permissions for media sessions or app volume can also prevent music from showing. Only local LRC files that you choose are read for lyrics.
- **Headphone battery (experimental)**: Tries to support devices whose default name contains AirPods Max; the broadcast parser targets product ID 202D. Values marked with `≈` are estimates. Nearby headphones of the same model may be reported instead, and the charging flag still needs verification. Permissions, Bluetooth adapters and media apps can all affect results.
- Xingwu is an independent project and is not affiliated with Apple.

## Contributing

Issues and pull requests are welcome. When reporting a problem, include the Xingwu version, Windows version, display scaling, steps to reproduce, expected and actual results. For music issues, also mention the player name and the “Playback source” setting in use. Replace private content with fictional examples, and mask paths, device names, notes and clipboard contents in screenshots.

See [CONTRIBUTING.md](CONTRIBUTING.md) for the development and local verification workflow (in Chinese). Smoke tests try to read local media and Bluetooth state, briefly register global shortcuts and generate UI previews from sample data. Close any other Xingwu instance first. Some hardware probes only emit diagnostics, so a successful exit code does not mean every hardware feature passed.

## License

[MIT](LICENSE) © 2026 Xingwu contributors

Retain the copyright and license notice when redistributing copies.
