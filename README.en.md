# Klavye RGB Stüdyo

[![Release](https://img.shields.io/github/v/release/cyle16/KlavyeRGB)](https://github.com/cyle16/KlavyeRGB/releases/latest)
[![Release date](https://img.shields.io/github/release-date/cyle16/KlavyeRGB)](https://github.com/cyle16/KlavyeRGB/releases/latest)
[![Platform: Windows 10 | 11 (x64)](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011%20(x64)-0078D6)](#installation)
[![Language: English | Türkçe](https://img.shields.io/badge/language-English%20%7C%20T%C3%BCrk%C3%A7e-2EA44F)](README.md)
[![License: MIT](https://img.shields.io/github/license/cyle16/KlavyeRGB)](LICENSE)
[![Downloads](https://img.shields.io/github/downloads/cyle16/KlavyeRGB/total)](https://github.com/cyle16/KlavyeRGB/releases)

[![Stars](https://img.shields.io/github/stars/cyle16/KlavyeRGB?style=flat)](https://github.com/cyle16/KlavyeRGB/stargazers)
[![Open issues](https://img.shields.io/github/issues/cyle16/KlavyeRGB)](https://github.com/cyle16/KlavyeRGB/issues)
[![Open pull requests](https://img.shields.io/github/issues-pr/cyle16/KlavyeRGB)](https://github.com/cyle16/KlavyeRGB/pulls)
[![Contributors](https://img.shields.io/github/contributors/cyle16/KlavyeRGB)](https://github.com/cyle16/KlavyeRGB/graphs/contributors)
[![Last commit](https://img.shields.io/github/last-commit/cyle16/KlavyeRGB)](https://github.com/cyle16/KlavyeRGB/commits/main)
[![Code: C# (.NET Framework 4)](https://img.shields.io/badge/code-C%23%20(.NET%20Framework%204)-178600)](CONTRIBUTING.md#development-setup)
[![Code size](https://img.shields.io/github/languages/code-size/cyle16/KlavyeRGB)](https://github.com/cyle16/KlavyeRGB/tree/main/src)

[🇹🇷 Türkçe](README.md) | 🇬🇧 English

A **keyboard RGB effects app** for Clevo-based laptops (Monster Abra, some Monster Tulpar models, and other brands built on the same Clevo platform).

If your laptop's own software only offers a static color, this app gives your keyboard 18 effects.

**[⬇ Download (installer)](https://github.com/cyle16/KlavyeRGB/releases/latest)**

![Klavye RGB Stüdyo screenshot](docs/screenshot-en.png)

> ⚠️ This app is **not an official Monster or Clevo product** and is not affiliated with either company. Use at your own risk.
>
> 🌐 The app and the installer are available in **English and Turkish**. The language follows your Windows language on first launch; switch any time with the 🌐 button in the top corner.

## Effects

| Group | Effects |
|---|---|
| Color flow | Rainbow, Stepped Rainbow, Color Fade (uses your own 4-color palette), Random |
| Uses your chosen color | Static, Breathing, Blink, Heartbeat, Tempo |
| Animated | Dance (disco), Flash, Fire, Police |
| Reacts to typing | Typing Glow, Key Rainbow, Key Rainbow Glow |
| Reacts to the system | CPU Load (green → red), Screen Color (mirrors the dominant color on your screen) |

Also included: English / Turkish interface, brightness and speed controls, a system tray menu, start with Windows, settings re-applied after waking from sleep, and **3-zone keyboard** support (on models with left/center/right zones, the rainbow flows across the zones).

## Installation

1. Download `KlavyeRGB-Kurulum-x.y.z.exe` from the [Releases](../../releases) page.
2. Run it and click **Install**. No administrator rights are needed. Desktop and Start menu shortcuts are created automatically.
3. If Windows shows an "unknown publisher" (SmartScreen) warning, click **More info → Run anyway**. This is expected because the app is not code-signed.

To uninstall: **Settings → Apps → Installed apps → Klavye RGB Stüdyo → Uninstall**.

If you'd rather not install anything, download `KlavyeRGB-x.y.z.zip` and run the `KlavyeRGB.exe` inside it directly (portable version).

Silent install: `KlavyeRGB-Kurulum-x.y.z.exe /silent`

**Requirements:** Windows 10/11 (64-bit). The laptop's **Clevo Control Center** and keyboard drivers must be installed; on Monster laptops they come preinstalled. The app finds the `InsydeDCHU.dll` driver library that is already on the laptop. That file belongs to Clevo and is **not distributed** with this app.

## Supported laptops

| Status | Models |
|---|---|
| ✅ Tested | Monster Abra A5 V17.2 (single zone) |
| 🟡 Very likely to work | Other Abra / Tulpar models that use Clevo Control Center |
| 🟡 Experimental | 3-zone Clevo keyboards (with the "3-zone keyboard" option) |
| ❌ Not supported (yet) | Per-key RGB keyboards (ITE controller), Tongfang/Uniwill-based models |

If it doesn't work on your laptop, click the **Diagnostic report** button in the app. If the app won't open, answer "Yes" to the question shown at startup. Share the `KlavyeRGB-tanilama.txt` file saved to your desktop by opening an *issue*. The report contains no personal information, only the laptop model and hardware IDs.

## FAQ

**Can I light each key in a different color?**
Only if your keyboard supports per-key RGB. On most Abra models the keyboard is single-zone, meaning all keys share one color. This is a hardware limitation.

**Do the effects keep running when the app is closed?**
No. The effects are generated by the app. When it exits, the keyboard keeps its last color. Use the "Keep running in tray when closed" and "Start with Windows" options to keep it running in the background.

**My antivirus flagged it.**
The typing effects use a keyboard hook to detect key presses. The app only learns *that a key was pressed*; it never reads which key and records nothing. The hook is active only while one of those effects is selected. The full source code is in `src/KlavyeRGB.cs`.

**Can I use it together with Clevo's own "LED Keyboard Setting" app?**
If both run at the same time, they will overwrite each other's settings. Keep the other one closed while using this app.

**Where are settings stored?**
`%APPDATA%\KlavyeRGB\ayarlar.ini`

## Building

No extra tools are needed; it uses the .NET Framework compiler that ships with Windows:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

Output: `build\KlavyeRGB.exe`, plus `dist\KlavyeRGB-Kurulum-x.y.z.exe` (installer) and `dist\KlavyeRGB-x.y.z.zip` (portable) for distribution.

## Technical note

The keyboard is controlled through command 103 of the Clevo DCHU interface. The command takes 4 bytes: `[G, R, B, 0xF0]` for color (on 3-zone keyboards, 0xF1/0xF2 select the center/right zone) and `[brightness 0-255, 0, 0, 0xF4]` for brightness. The keyboard's built-in hardware effects did not work on the tested model, so all effects are generated in software at about 30 frames per second.

## Contributing

To test on your laptop, report a bug, or send code, see [CONTRIBUTING.md](CONTRIBUTING.md#english).

## Changelog

See [CHANGELOG.md](CHANGELOG.md#english) for what changed in each release.

## License

MIT. See the `LICENSE` file for details.
