<div align="center">

# GoPilot

**The control panel for the Lenovo Legion Go S, inside Xbox Game Bar.**

[**Download**](https://github.com/dlavia/GoPilot/releases/latest) · [Installation](#installation) · [Features](#features) · [Español](README.md)

<img src="docs/img/pestanas.gif" width="340" alt="GoPilot in Xbox Game Bar: switching between the Home, Power, Display, Controller and System tabs">

</div>

GoPilot replaces Legion Space with a Game Bar widget built for the controller: performance, display, controller,
lights, Legion buttons and per-game profiles, without leaving your game.

> The interface is currently in Spanish.

## Why GoPilot

- **Instant, on top of your game.** Legion R opens it over the game; LT and RT switch tabs.
- **Made for the controller.** Big rows, clear focus, ← → to change options and bars, and sub-pages you open with A
  and close with B.
- **Real numbers.** In Manual mode you see the console's **real power draw in watts** right away.
- **One profile per game, automatically.** Every new game gets its own profile and what you tweak while playing stays there.
- **Steam Deck-style Manual mode.** A single power limit; bursts and peaks adjust themselves.
- **Lights that react to sound.** The sticks light up with the game's gunshots and explosions.
- **Part of Windows and Xbox.** It uses the **Xbox app's sounds** and the manufacturer's slot in Game Bar.
- **Updates itself and uninstalls cleanly.** No telemetry, no leftovers.

## Screenshots

> These screenshots show older versions of the UI. The current design uses its own dark look with text tabs
> (Home · Power · Display · Controller · System).

<table>
  <tr>
    <td align="center"><img src="docs/img/inicio.png" width="240" alt="Home tab"><br><sub><b>Home</b> · quick tiles</sub></td>
    <td align="center"><img src="docs/img/potencia.png" width="240" alt="Power tab"><br><sub><b>Power</b> · modes with real watts</sub></td>
    <td align="center"><img src="docs/img/pantalla.png" width="240" alt="Display tab"><br><sub><b>Display</b> · resolution, Hz and AMD</sub></td>
  </tr>
  <tr>
    <td align="center"><img src="docs/img/equipo-avanzado.png" width="240" alt="Controller tab"><br><sub><b>Controller</b> · controller, lights and gyro</sub></td>
    <td align="center"><img src="docs/img/ajustes.png" width="240" alt="System tab"><br><sub><b>System</b> · profiles, settings and updates</sub></td>
    <td align="center"><img src="docs/img/editar-baldosas.gif" width="240" alt="Editing tiles"><br><sub><b>Edit tiles</b> · your way</sub></td>
  </tr>
</table>

---

## Installation

1. Download `GoPilot-<version>.zip` from [Releases](https://github.com/dlavia/GoPilot/releases/latest) and extract it.
2. Double-click **`Instalar GoPilot.cmd`** and accept the administrator prompt.
3. Press **Legion R**. Done!

> Windows warns because the installer comes from the internet: "Windows protected your PC" → **More info** →
> **Run anyway**. It can't be installed with Smart App Control turned on.

When installed, GoPilot **replaces Legion Space** (it disables it, it doesn't delete it). You can turn it back on in
System › Legion Space.

**Updating:** when a new version is out you get a notice on Home; install it from System › Updates in about
20 seconds, keeping your settings and profiles.

**Uninstalling:** System › Updates › Uninstall GoPilot (press twice). It leaves the console as it was, with Legion
Space back.

---

## How to use it

| Button | What it does |
|---|---|
| **Legion R** | Opens and closes GoPilot (hold: Task View) |
| **Legion L** | Opens the home app chosen in Windows settings, Xbox by default (hold: Game Bar) |
| **LT / RT** | Switch tabs |
| **↑ ↓** | Move between rows |
| **← →** | Change the row's option (mode, refresh rate, vibration…) or move its bar (brightness, volume, watts…) |
| **A** | Toggle a switch, open a sub-page or run an action (does nothing on option rows) |
| **B** | Go back from a sub-page |

The **footer** at the bottom is always visible: the applied profile (A to change it) and the controller hints.
It also works with the touch screen (tap the options directly).

---

## Features

### Home

The game in front and the applied profile, the new-version notice, **brightness**, **volume**, **mode** and **close
game** (press A twice).

### Power

Lenovo's modes with their **real watts**, which change depending on whether the console is plugged in or on battery:

| Mode | Plugged in | On battery |
|---|---|---|
| Quiet | 10 W | 10 W |
| Balanced | 16 W | 15 W |
| Performance | up to 30 W | up to 25 W |

- **Manual, Steam Deck style:** pick a limit (5–30 W) and see right away what it draws. In the "Advanced" sub-page
  you can set bursts (sPPT) and peaks (fPPT) by hand.
- **Auto (AutoTDP):** pick the FPS you want and GoPilot adjusts the sustained limit (SPL) itself, between the minimum
  and maximum you set. Bursts and peaks still go up to the firmware envelope (like in Manual), and it can cap FPS with
  Radeon Chill.
- **CPU Boost**, **max fan** and **fan curve** (sub-page with presets and the ten bars).
- **Game:** FPS limit (Radeon Chill, with minimum and maximum), **Lossless Scaling** and the **built-in overlay**
  (sub-page: in games or always, what it shows and in which corner).
- **Legion L + Y** switches modes and GoPilot shows it big with its watts.

### Display

- **Resolution**, **refresh rate** (up to 120 Hz) and **VRR (FreeSync)**, also for windowed games.
- **AMD Radeon without opening Adrenalin:** AFMF (more FPS), RSR (upscaling), Sharpening, Anti-Lag and Vari-Bright.

### Controller

- **Stick lights** (sub-page): colour, brightness and speed, with Solid, Breathing, Chroma, Rainbow and **Reactive**
  effects — Reactive pulses with the game's sound.
- **Vibration** (touchpad too), **touchpad**, **touch screen** and **gyro**.
- **Controller settings:** auto-off, polling rate and 8 or 4-way D-pad.
- **Advanced settings** (sub-pages): stick dead zones, trigger travel and **gyro** (as mouse or as a stick), with
  calibrate, live test and defaults.
- **Legion buttons** (sub-page), **desktop mode** (the controller as a mouse) and factory-reset the controller.

### System

**Charge to 80 %** with battery health, on-screen keyboard, animations, sounds, profiles,
updates and, at the very bottom, **Legion Space**.

### Per-game profiles

- A **Global** profile and one per game, applied automatically when each game opens and closes.
- **Every new game gets its profile automatically**, and what you change while playing is saved to it.
- Detects games from Steam, Epic, Xbox, GOG, EA… and games with anti-cheat too (like Call of Duty).
- Profiles store mode and TDP, CPU Boost, resolution, Hz, Lossless, AMD settings, lights and gyro.

### Legion buttons and overlay

- In Controller › Legion buttons: each press and long-press of **Legion L and R** can be changed, and "Advanced
  shortcuts" adds Legion + button combos.
- **Built-in overlay** on top of the game with FPS, temperature and battery, in the corner you want.

<details>
<summary>Actions available for the buttons</summary>

GoPilot · Game Bar · Home app · Task View · Desktop · Keyboard · Snipping · Screenshot · Record ·
Thermal mode · Ctrl+Alt+Del · Task Manager · Lossless · Overlay · Close game.
The firmware's own combos (Legion L + Y, X, A, B, LB) keep working.

</details>

---

## FAQ

**Can it damage the console?** No. It only uses values within the limits the Lenovo firmware itself allows, the same as
Legion Space.

**Does it send any data?** No. The only thing it does over the internet is check for a new version, and that can be
turned off.

**Does it work on other handhelds?** It's made for the Legion Go S. Many features won't be there on other devices.

**Do I lose Legion Space?** No: it's only disabled. Turning it back on, or uninstalling GoPilot, brings it back as it was.

> Personal project, not affiliated with Lenovo, AMD or Microsoft. Tested on a Legion Go S Z1 Extreme (83N6) running
> Windows 11.

---

<details>
<summary><b>For developers</b></summary>

### Architecture

```
Game Bar widget (UWP, sandbox)                   src/GoSPanel.Widget
      ↕  AppService "GoSPanel.Bridge"
User-session agent (.NET 8)                      src/GoSPanel.Bridge
      ↕  display, audio, controller (HID), AMD ADLX, profiles, Legion buttons, overlay, Lossless
      ↕  named pipe \\.\pipe\GoSPanel (JSON lines)
Windows service (.NET 8, SYSTEM)                 src/GoSPanel.Service
         Lenovo WMI (TDP, modes, fan, charge limit), FPS via ETW, RAPL power draw, touch, Legion Space,
         updates and uninstall
```

The widget can't touch hardware from the sandbox: everything goes through the agent and the service, which only expose
specific commands. Protocol: `{"cmd":"tdp.set","args":{"spl":15,"sppt":18,"fppt":20}}` → `{"ok":true,"data":{...}}`.

### Build and release

Requirements: Visual Studio 2022 with UWP, .NET 8 SDK and Windows SDK 10.0.26100.

```powershell
.\scripts\build.ps1                                   # service + widget into dist\
.\scripts\release.ps1 -Notes "- New thing 1`n- New thing 2"   # builds and publishes the Release with latest.json
```

The first build creates a dev certificate in `certs\` (not committed).

</details>

## Credits

Controller and BIOS protocol figured out from the Linux **hid-lenovo-go-s** driver (Derek J. Clark), the Linux
**lenovo-wmi** kernel driver, **HHD / Handheld Daemon** and Legion Space's controller config library (only the
protocol is reimplemented; no Lenovo code is included). **AMD ADLX**, **Xbox Game Bar Widget SDK**, **PresentMon** and
**Phosphor Icons**.

[MIT](LICENSE) license.
