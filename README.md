# Pounce · Cursor Cat

![Marmalade misses the cursor, rolls over, and pretends it was all part of the plan](docs/pounce.gif)

**You bought a mouse. Pounce thinks it's for the cat.**

Pounce is a little desktop cat for Windows. Move your pointer and the chase is on. Click and a paw swings out. Drag and Pounce hangs on. Even the Windows busy cursor gets a reaction.

## Choose your accomplice

![Midnight sitting, Marmalade reaching, Cloud napping, and Blueberry looking dizzy](docs/coats.png)

Same cat, four disguises. Right-click the tray icon and open **Coat** to pick one or mix your own color.

## Build and run

On 64-bit Windows, use the .NET Framework 4.x C# compiler. Open Command Prompt in the project folder and run:

```cmd
build.cmd && PounceJelly.exe
```

The build embeds the HLSL shader in the executable. Pounce also supports a compatibility mode when 3D rendering is unavailable.

## Tricks to try

| From the tray menu | What happens |
| --- | --- |
| **Do a roll** | Pounce curls into a ball and tumbles. |
| **Try dizzy** | See stars without moving your mouse. |
| **Try loading** | Make Pounce think Windows is busy for a few seconds. |

<details>
<summary><strong>How do I get my desk back?</strong></summary>

- Press `Ctrl+Alt+P` or double-click the system tray icon to pause or resume Pounce.
- Right-click the tray icon to change the coat, face, or size. Pick a preset coat or choose a custom color.
- Select **Quit Pounce** to close the app.

</details>
