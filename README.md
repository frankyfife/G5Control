# G5Control

Small Windows tray app that controls an LG G5 OLED TV used as a PC monitor: four one-click picture presets and a black screen mode that keeps the HDMI signal running.

> The user interface is in German. This README gives the original labels with an English translation.

## Features

- **Four picture presets** from the window or the tray menu
- **Black screen** that turns off only the panel, while the PC keeps seeing the display
- **Global hotkey** Ctrl+Alt+B to toggle the black screen from anywhere
- **SDR and HDR**: presets use the matching picture mode for the current signal
- **Read-back check**: after each preset the app reads picture mode, brightness and energy saving, and repeats steps the TV dropped during an HDMI resync
- **Live status** showing the TV's current values, with a notice when they no longer match the last preset, for example after switching between SDR and HDR
- **Automatic TV discovery** on the local network, with manual IP entry as an alternative
- **Start with Windows**, minimized to the tray
- Follows the Windows light or dark theme

## Presets

| Preset | What it sets |
| --- | --- |
| **Gaming** | VRR on, Game Optimizer on (HDMI1), input lag boost, game picture mode, brightness 100 |
| **Desktop Tag** (day) | VRR on, game picture mode, brightness 90 |
| **Desktop Nacht** (night) | VRR on, game picture mode, brightness 45 |
| **Minimal** | VRR off, peak brightness off, maximum energy saving, Dark Room level 2, brightness 0 |

Gaming, Desktop Tag and Desktop Nacht also turn energy saving and Dark Room off again.

## Requirements

- Windows 10 or 11 with the [.NET 9 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/9.0)
- LG G5 on the same network as the PC. Other LG models are untested.
- webOS 26 (firmware 43.x). On webOS 25 (firmware 33.x) the TV ignored the VRR command.
- PC connected to HDMI1 for the Game Optimizer step. See [Customizing presets](#customizing-presets) for other inputs.

## Installation

1. Download the ZIP from the [latest release](https://github.com/frankyfife/G5Control/releases/latest) and extract it.
2. Start `G5Control.exe`.
3. Accept the pairing request on the TV. This is needed once per TV.

## Usage

- **Tray icon:** left-click opens the window, right-click shows the presets and the black screen toggle.
- **Schwarzer Bildschirm** (black screen): turns the panel off while the TV and the HDMI link stay on. Resolution and refresh rate don't change, so programs on the PC keep running undisturbed. Ctrl+Alt+B brings the picture back. If Windows turns the display off itself (see its power settings), the HDMI signal ends too.
- **Verbindung** (connection): enter the TV's IP address by hand, or search the network again with **Suchen**.
- **Mit Windows starten** (start with Windows): creates a shortcut in the Startup folder. It can also be switched on and off in Task Manager under "Startup apps".

The app stores its data in `%APPDATA%\G5Control`:

| File | Content |
| --- | --- |
| `tv.txt` | Last known IP address of the TV. If it stops answering, the app searches again. |
| `clientkey_<IP>.txt` | Pairing key for the TV at that address |
| `active.txt` | Last applied preset |

## Customizing presets

Presets are defined in code, in the list `Presets.All` in `Presets.cs`. There is no settings file, so rebuild the app after a change.

A preset has a name, a description, an icon (a character from the *Segoe Fluent Icons* font) and a list of steps. Each step writes one TV setting:

```csharp
new("Desktop Evening", "Brightness 70, VRR on", "\uE708",
[
    Vrr("on"),
    .. Restore,              // game picture mode, energy saving and Dark Room off
    new("backlight", "70"),  // brightness 0-100
]),
```

Useful settings:

| Key | Category | Values |
| --- | --- | --- |
| `backlight` | picture | `0` to `100` |
| `pictureMode` | picture | `game`, `eco`, … |
| `energySaving` | picture | `off`, `auto`, `min`, `med`, `max` |
| `peakBrightness` | picture | `off` (used by Minimal) |
| `darkMode` (Dark Room) | other | `off`, `level1`, `level2` |
| `gameOptimization` (VRR) | other | `on`, `off`; use the `Vrr(...)` helper |
| `gameMode_hdmi1` (Game Optimizer) | other | `on`, `off` |
| `inputOptimization` | other | `auto`, `on`, `standard`, `boost` |

Things to know:

- Put steps that trigger an HDMI resync (VRR, Game Optimizer, input optimization) first, and give them `Resyncs: true` and a pause (`DelayMs`). Otherwise the following values end up in the wrong picture mode.
- For another HDMI input, change `gameMode_hdmi1` accordingly, for example to `gameMode_hdmi2`.
- Write `game` even for HDR. The app switches to `hdrGame` when the PC sends an HDR signal.
- Avoid setting the `eco` picture mode, because the input remembers it.

## Building

Requires the .NET 9 SDK.

```bash
dotnet publish -c Release -o publish
```

`make-icon.ps1` generates the app icon. Add `-Preview path.png` to render a preview.

## How it works

The app talks to the TV over LG's SSAP protocol at `wss://<tv>:3001`. It finds the TV by probing the local network for that port. Settings are written through `luna://com.webos.settingsservice/setSystemSettings`, wrapped in a system alert that is opened and closed right away. The black screen uses `com.webos.service.tvpower`.

The TV doesn't report VRR or Dark Room, so the app can set them but can't verify them.

The registration manifest in `register.json` comes from [ColorControl](https://github.com/Maassoft/ColorControl), because webOS 26 rejects older manifests.

## License

Copyright (C) 2026 frankyfife

G5Control is licensed under the [GNU General Public License v3.0](LICENSE), like ColorControl, the source of `register.json`.
