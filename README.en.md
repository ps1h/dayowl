<p align="center"><img src="docs/dayowl.png" width="96" alt="DayOwl"></p>

<h1 align="center">DayOwl</h1>

<p align="center"><b>The owl that stays up all day so your PC does too — and goes to bed on time.</b></p>

<p align="center"><a href="README.md">Русский</a> · <b>English</b> · <a href="README.zh-CN.md">中文</a></p>

DayOwl keeps Windows from going idle (screen saver, sleep, "away" status) by gently jiggling the mouse pointer. Unlike a real owl, it works during the day and reliably switches itself off at night.

## Download

**[Latest release →](https://github.com/ps1h/dayowl/releases/latest)**

| File | Who it's for |
|---|---|
| `DayOwl-win-x64.zip` | **Almost everyone.** Nothing else to install |
| `DayOwl-win-x64-net10.zip` | Same app, about 8× smaller. Needs the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) |
| `DayOwl-win-arm64.zip`, `DayOwl-win-arm64-net10.zip` | Windows on ARM (Snapdragon laptops, Surface Pro X). Won't run on regular PCs |

Unzip anywhere and run `DayOwl.exe`. Keep `DayOwl.dll.config` next to it: settings can't be read without it.

## Features

- **State-coloured tray icon** — green while jiggling, red while not.
- **Scheduled auto-stop** — jiggling switches off at a set time (23:00 by default). It still happens if the computer was asleep at that moment: the stop is applied on wake-up. Switching back on stays manual.
- **Hotkey** `Ctrl+Shift+J` toggles jiggling from anywhere.
- **Pick your tray icon** — classic mouse, coffee, owl (default), ghost, robot, cat or rocket, all pixel art, all green/red by state.
- **Always show in tray** — keeps the icon next to the clock (not hidden in the `^` overflow on Windows 11), also while the window is open.
- **Four jiggle modes** — Normal, Zen (the system "sees" movement but the pointer stays put), Circle, Linear.
- **UI languages** — Russian, English, Chinese, switchable in settings without a restart.

## Usage

- Tick **Jiggling?** to start, untick to stop. The title-bar minimize button tucks the window into the tray; the close button exits.
- **⚙ Settings** shows the rest: mode, interval, distance, random variation, pause while locked, minimize on start, auto-stop time, language, tray icon and always-in-tray.
- Settings are remembered between runs. Jiggling itself always starts off unless you pass `-j`.

Command line:

```
DayOwl [options]
  -j, --jiggle                Start with jiggling enabled.
  -m, --minimized             Start minimized.
  -o, --mode <mode>           Normal, Zen, Circle or Linear.
  -r, --random                Random timer variation.
  -s, --seconds <seconds>     Jiggle interval in seconds. [default: 60]
  -d, --distance <distance>   Jiggle distance multiplier. [default: 1]
  -g, --settings              Show the settings panel.
  -l, --respect-locked-state  Pause while the workstation is locked.
  --stop-jiggling             Tell a running DayOwl to stop jiggling, then exit.
  -?, -h, --help              Help.
  --version                   Version.
```

## Building from source

Requires the .NET 10 SDK on Windows.

```
dotnet publish DayOwl/DayOwl.csproj -c Release -p:PublishProfile=standalone-x64
```

The result is `DayOwl/bin/Release/publish/standalone-x64/DayOwl.exe`.

## License and credits

Microsoft Public License, modified — see [LICENSE](LICENSE), including its usage limitation.

DayOwl is based on original code by Alistair J. R. Young and Dimitris Panokostas; their copyright is retained as the license requires.
