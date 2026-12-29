# Pounce · Cursor Cat

![Pounce following the pointer across an illustrated Windows desktop](docs/pounce.gif)

**You bought a mouse. Pounce thinks it's for the cat.**

Pounce is a little desktop cat for Windows. Move your pointer and the chase is on. Click and a paw swings out. Drag and Pounce hangs on. Even the Windows busy cursor gets a reaction.

## A day on your desktop

Move the pointer, then stop. Pounce follows, settles in nearby, and takes a swipe when you click.

![Sitting, walking and swatting](docs/moves0.gif)

Drag the mouse to see Pounce hang on, scroll to start a roll, or watch the little paw prints appear when Windows is busy.

![Dragging, rolling and loading](docs/moves1.gif)

Change direction quickly a few times and Pounce gets dizzy, then shakes it off. Leave the mouse still for about seven seconds and it's nap time.

![Getting dizzy, recovering and sleeping](docs/moves2.gif)

## Pick a coat

![Midnight, Marmalade, Cloud, Blueberry and a rainbow cat illustrating custom color selection](docs/coats-custom.png)

Right-click the tray icon and open **Coat** to pick a preset. Want a different shade? Choose **Custom color...** to mix your own. The rainbow cat represents the color picker: Pounce wears one color at a time.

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
