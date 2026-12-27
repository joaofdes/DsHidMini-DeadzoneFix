# DsHidMini Deadzone Fix

A modified [DsHidMini](https://github.com/nefarius/DsHidMini) for worn PS3 controllers that press buttons on their own.

The buttons on a DualShock 3 are pressure sensitive. As the controller ages, those sensors can report pressure while nobody is touching them, and Windows sees buttons held down. This version adds an adjustable minimum pressure for every pressure-sensitive button. Anything below it is ignored.

![The button pressure thresholds section in ControlApp](assets/button-pressure-thresholds.png)

> **Status:** V1.0 is written and its automated tests pass. The installer is not published yet, and this version has not been tested on a real controller yet.

This is an unofficial fork. It is not made, reviewed or supported by Nefarius Software Solutions, so please don't report problems with it to the original project.

## What it changes

- One threshold for each of the 12 pressure-sensitive buttons: L1, L2, R1, R2, the four D-pad directions, Triangle, Circle, Cross and Square.
- A slider that sets every button except L2 and R2 at once.
- An on/off switch. The feature is off until you turn it on.
- Works over USB and Bluetooth, and in every HID mode.

Select, Start, PS, L3 and R3 have no pressure sensors, so they are not affected. The analog sticks keep the dead zone settings DsHidMini already had.

## Install

There is no installer to download yet. When it is ready, it will be on the [Releases](https://github.com/joaofdes/DsHidMini-DeadzoneFix/releases) page, and the steps will be added here.

## Set the thresholds

1. Open **ControlApp**, the DsHidMini app.
2. Go to **Devices** and select your controller.
3. Open the **Configure** tab. To change only this controller, set **Settings mode** to **Custom**. To use the same values on several controllers, edit a profile under **Profiles** instead.
4. Find **Button pressure thresholds** and turn on **Ignore light presses**.
5. Move the sliders, then select **Apply changes** (**Save changes** in a profile).

**Reset** puts the section back to its defaults, which also turns it off.

### Find the right values

1. Select your controller under **Devices** and open the **Input tester**.
2. Hold the controller the way you normally play, without pressing anything.
3. Note the highest number each button shows.
4. Set each threshold a little above that number.

The input tester always shows the raw readings, even with thresholds on. To check the result, use a game or another gamepad tester.

| Setting | Default | Range |
|---|---|---|
| Ignore light presses | Off | On / Off |
| L2 and R2 | 30 | 0–255 |
| All other buttons | 85 | 0–255 |

A threshold of 0 turns filtering off for that button. A higher threshold ignores more drift, but you have to press harder.

## How it works

The controller reports each of these buttons twice: as pressed or not pressed, and as a pressure from 0 to 255. A worn sensor raises both, so the driver filters both.

- **Below the threshold**, the button is reported as released with a pressure of 0.
- **Above the threshold**, the remaining range is stretched back to 1–255. With a threshold of 85, a reading of 85 becomes 1, 170 becomes 128, and 255 stays 255. Light presses stay light.
- **While held**, a button is released slightly lower than where it was pressed. The gap is one eighth of the threshold, so 85 releases below 75. This stops a wobbling reading from tapping the button repeatedly.

The filter runs before the driver checks button combos and the Bluetooth idle timer, so stuck buttons no longer keep the controller awake.

The filter is in [`driver/DsPressureFilter.h`](driver/DsPressureFilter.h).

### Config file

ControlApp writes the settings for you. They are stored in `C:\ProgramData\DsHidMini\DsHidMini.json`, inside the block for the active HID mode:

```json
"XInput": {
  "ButtonPressureThresholds": {
    "IsEnabled": true,
    "Up": 85, "Right": 85, "Down": 85, "Left": 85,
    "L2": 30, "R2": 30, "L1": 85, "R1": 85,
    "Triangle": 85, "Circle": 85, "Cross": 85, "Square": 85
  }
}
```

## Good to know

- **Official updates replace this version.** A newer official DsHidMini release does not contain this feature. Decline updates offered by ControlApp or the DsHidMini updater if you want to keep it.
- **A threshold hides the wear, it doesn't repair it.** On many DualShock 3 controllers the cause is a worn foam pad behind the button ribbon. [wikiHow](https://www.wikihow.com/Fix-a-PS3-Controller) shows how to fix that.

## Build it yourself

The [Personal build](.github/workflows/personal-build.yml) workflow builds the 64-bit driver and ControlApp on GitHub. Its output is unsigned. To build on your own PC, follow the [driver README](driver/README.md).

## Version history

### V1.0

Based on DsHidMini 3.28.0.

- Added a pressure threshold for each of the 12 pressure-sensitive buttons.
- Added the "Button pressure thresholds" section to ControlApp.
- Light presses above the threshold are scaled smoothly.
- Added a small release gap to stop buttons from flickering.
- Stuck buttons no longer block the Bluetooth idle disconnect.

## Credits and license

DsHidMini is made by Benjamin Höglinger-Stelzer (Nefarius) and its contributors. For everything else it does, see the [original project](https://github.com/nefarius/DsHidMini) and its [documentation](https://docs.nefarius.at/projects/DsHidMini/).

Released under the [BSD 3-Clause License](LICENSE), like the original.
