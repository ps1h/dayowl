# DayOwl

**The owl that stays up all day so your PC does too — and goes to bed on time.**

[Русский](README.ru.md)

DayOwl keeps Windows from going idle (screen saver, sleep, "away" status) by gently jiggling the mouse pointer. Unlike a real owl, it works during the day and reliably switches itself off at night.

DayOwl is a fork of [Mouse Jiggler](https://github.com/arkane-systems/mousejiggler) by Arkane Systems (Alistair J. R. Young, Dimitris Panokostas). All credit for the original application goes to them.

## What's different from Mouse Jiggler

- **State-coloured tray icon** — green while jiggling, red while not.
- **Scheduled auto-stop** — jiggling switches off at a set time (23:00 by default). It still happens if the computer was asleep at that moment: the stop is applied on wake-up. Switching back on stays manual (`Ctrl+Shift+J`, the checkbox or the tray menu).
- **Pick your tray icon** — classic mouse, coffee, owl (default), ghost, robot, cat or rocket, all pixel art, all green/red by state.
- **Always show in tray** — keeps the icon visible next to the clock (not hidden in the `^` overflow on Windows 11), also while the window is open.
- **Russian translation** and a **language selector** in settings (system / English / Русский / 中文), applied instantly.

## Usage

- `Ctrl+Shift+J` toggles jiggling from anywhere.
- Tick **Jiggling?** to start, untick to stop. **Settings...** shows the rest: mode (Normal, Zen, Circle, Linear), interval, distance, random variation, pause while locked, minimize on start, auto-stop time, language, tray icon and always-in-tray.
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

## Building

Requires the .NET 10 SDK on Windows.

```
dotnet publish MouseJiggler/MouseJiggler.csproj -c Release -p:PublishProfile=standalone-x64
```

The result is `MouseJiggler/bin/Release/publish/standalone-x64/DayOwl.exe`. Keep `DayOwl.dll.config` next to it: settings can't be read without it.

## License

Same as the original: Microsoft Public License, modified — see [LICENSE](LICENSE), including its usage limitation. "Mouse Jiggler" and "Arkane Systems" are names of the original authors; DayOwl is an independent fork and is not endorsed by them.
