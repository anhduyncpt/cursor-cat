# Cursor Cat (Pounce)

![Marmalade chasing the mouse pointer](docs/pounce.gif)

Pounce is an animated desktop cat for Windows that chases your mouse pointer and reacts to clicks and drags. When Windows shows a busy cursor, Pounce has a loading animation of its own.

## Pick a coat

![Midnight sitting, Marmalade reaching, Cloud napping, and Blueberry looking dizzy](docs/coats.png)

Right-click the tray icon and open **Coat** to switch between these four presets or pick a custom color.

## Build and run

On 64-bit Windows, use the .NET Framework 4.x C# compiler. Open Command Prompt in the project folder and run:

```cmd
build.cmd && PounceJelly.exe
```

The build embeds the HLSL shader in the executable. Pounce also supports a compatibility mode when 3D rendering is unavailable.

## Controls

- Press `Ctrl+Alt+P` or double-click the system tray icon to pause or resume Pounce.
- Right-click the tray icon to change the coat, face, or size. Pick a preset coat or choose a custom color.
- Select **Do a roll**, **Try dizzy**, or **Try loading** to preview an animation.
- Select **Quit Pounce** to close the app.
