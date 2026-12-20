<h1 align="center">
  <img src="./docs/images/icon.png" alt="" width="38" align="absmiddle">
  Shiguang
</h1>

<p align="center"><a href="./README.md">简体中文</a> · <strong>English</strong></p>

<p align="center">
  <strong>Double-click the scenery to put your tasks away. At six, the cabin lights come on.</strong>
</p>

<p align="center">Windows desktop planner · Mini clock · Priority matrix · Focus timer · Weekly review</p>

<p align="center">
  <a href="https://github.com/ICE-Lico/Shiguang/releases/download/v1.5.0/Shiguang-Setup-1.5.0.msi"><strong>Install v1.5.0 (140 KiB)</strong></a>
  &nbsp; · &nbsp;
  <a href="https://github.com/ICE-Lico/Shiguang/releases/download/v1.5.0/Shiguang.exe"><strong>Portable EXE (207.5 KiB)</strong></a>
  &nbsp; · &nbsp;
  <a href="#weekly-review">Weekly review</a>
  &nbsp; · &nbsp;
  <a href="#previous-versions">Previous versions</a>
</p>

<p align="center">
  <img src="./docs/images/mini-en.gif" width="376" alt="As the clock crosses 18:00, the moon rises and the cabin windows light up">
</p>

**[New in v1.5.0](https://github.com/ICE-Lico/Shiguang/releases/tag/v1.5.0)** · Fold the planner into a clock, save your week as a PNG, and switch between English and Simplified Chinese. Shiguang works offline without an account.

Double-click the scene or use the arrow beside the pin. The default window shrinks from 376 × 550 to 376 × 148. Move your pointer away and the controls fade out. Double-click again to return to the tab you left open.

<p align="center">
  <img src="./docs/images/calendar-en.png" width="376" alt="A beach calendar with three tasks scheduled for Friday">
  <img src="./docs/images/matrix-en.png" width="376" alt="A priority matrix with tasks placed at different heights and distances from the center">
</p>

## Keep the view, click through the clock

Drag the scenery to move the window. Pin it above your work, then click the padlock. You can select text, click buttons and scroll in the app underneath. The **lock stays visible** so you can always unlock the clock.

Open `···` to choose a size or switch between **Seaside**, **Woodland** and **First Snow**. The sea moves, snow falls, and the cabin follows local time. The lights come on at 18:00 and daylight returns at 06:00.

## Weekly review

<p align="center">
  <img src="./docs/images/weekly-en.png" width="376" alt="Weekly review with a pixel tree, daily focus chart and totals by quadrant">
  <img src="./docs/images/weekly-export-en.png" width="376" alt="A sample exported review with a Thursday peak of 90 minutes and 375 minutes for the week">
</p>

Open **Calendar → Week** to see when you focused most, how many tasks you finished in each quadrant and what changed since last week. Browse older weeks with the arrows. A fresh seedling grows into a tree at 90 minutes, blooms at 180 and bears fruit at 300.

- Weeks run Monday through Sunday. Checking off a task records its completion time. Reopening it removes that completion. Each finished occurrence of a recurring task counts separately.
- Existing focus history is included. Versions up to 1.4 did not record task completion times, so older completions stay out of the totals.
- **Save as PNG** creates a 704 × 1024 image with the dates, totals and pixel scenery. Your task names and desktop stay private.

## Give each task a place

Select **Tasks** and click `+` in a quadrant. Drag up for importance and right for urgency. Two guides help you line tasks up. Drop a card onto another one and its neighbor moves aside.

| Friday afternoon | How to plan it |
| --- | --- |
| Charge the camera | Pick **No time** for a white card. |
| Book train tickets at 18:15 | Pick **Remind me**. The card turns from mint to yellow to soft red as the deadline approaches. |
| Go for a ride every Saturday | Choose Saturday and **Weekly**. Check it off to schedule the next ride. |

Hover for the full title and time. Click the title to edit, the circle to finish, or a fraction like `2/4` to open subtasks. Paste one step per line. Recurring tasks start each occurrence with fresh checkboxes.

**Calendar** shows scheduled tasks for the selected date. Use **Tasks → List** or `Ctrl+F` to search tasks and subtasks, including completed ones.

## Grow a tomato while you work

<p align="center">
  <img src="./docs/images/focus-en.png" width="376" alt="A 25-minute focus session with a seedling in a flowerpot">
  <img src="./docs/images/basket-en.png" width="376" alt="Tomato basket showing the time and duration of a completed focus session">
</p>

Pick 15, 25 or 45 minutes. The plant grows as you work. Switch tabs to see the countdown in the bottom bar, or fold the planner to follow the thin progress bar below the scenery. After a full session, take a five-minute break.

Open **Focus → Basket** to see completion times, daily totals and monthly history. Pauses, breaks and abandoned sessions contribute no minutes. A session that crosses midnight belongs to the day it finished. After sleep, the app uses the original end time. Totals carried over from v1.3 are labeled separately.

## Reminders in either view

The window turns a soft red when a reminder is due. The mini clock stays folded. Unlock it to finish a task or snooze for five minutes. Open the reminder strip for 5, 15, 30 or 60 minutes. Snoozing a recurring reminder leaves its regular schedule intact.

Choose a one-time, daily, weekday, weekly or monthly reminder. A monthly task on the 31st falls on the last day of shorter months. If your computer sleeps through several occurrences, only the latest one appears when it wakes.

## Getting started

Choose the [Windows installer](https://github.com/ICE-Lico/Shiguang/releases/download/v1.5.0/Shiguang-Setup-1.5.0.msi) for desktop and Start menu shortcuts, or run the [portable EXE](https://github.com/ICE-Lico/Shiguang/releases/download/v1.5.0/Shiguang.exe) directly. Both use .NET Framework 4.7.1 and have been tested on Windows 10. Before upgrading, quit Shiguang from the system tray.

**Language** · The installer shows English and Chinese together. New profiles start in Simplified Chinese on Chinese Windows and English elsewhere. Upgrading from v1.4? Open **··· → 语言 → English**. Your tasks stay in the language you wrote them in.

**Keep Shiguang running for reminders.** You can hide it in the tray and enable **Start with Windows** in Settings.

<details>
<summary><strong>Where is my data? How do I move it?</strong></summary>

Shiguang works offline without an account. The installer and portable app share the current Windows user's data in `%LOCALAPPDATA%\ShiguangPlanner`. Uninstalling leaves that folder intact.

Quit the app on both computers. Back up any existing data on the destination, then copy `plans.json` and its previous backup `plans.bak` to the same folder on the new computer.

</details>

<details>
<summary><strong>Build the app or explore the pixel art</strong></summary>

Shiguang uses C# and WPF. The [pixel renderer](./art/PixelArt.cs) draws the [beach](./art/Sea.cs), [forest](./art/Forest.cs), [snow](./art/Winter.cs), [tomato plant](./art/FocusPlant.cs), [basket](./art/Harvest.cs) and [weekly tree](./art/Weekly.cs) in code.

On Windows, install the .NET Framework 4.7.1 Targeting Pack and a Roslyn compiler supporting C# 7.3. The script checks Visual Studio 2022 Community first and then looks for `csc.exe` on `PATH`. From the project root, run the following in PowerShell to build, test and package the app.

```powershell
.\build.ps1 -Test -Package
```

For the EXE alone, run `.\build.ps1`. Binaries go to [dist](./dist/). Test images and intermediate files go to `build/`.

</details>

## Previous versions

| Version | Installer | Portable |
| --- | --- | --- |
| [v1.4.0](https://github.com/ICE-Lico/Shiguang/releases/tag/v1.4.0) | [MSI](https://github.com/ICE-Lico/Shiguang/releases/download/v1.4.0/Shiguang-Setup-1.4.0.msi) | [EXE](https://github.com/ICE-Lico/Shiguang/releases/download/v1.4.0/Shiguang.exe) |
| [v1.3.0](https://github.com/ICE-Lico/Shiguang/releases/tag/v1.3.0) | [MSI](https://github.com/ICE-Lico/Shiguang/releases/download/v1.3.0/Shiguang-Setup-1.3.0.msi) | [EXE](https://github.com/ICE-Lico/Shiguang/releases/download/v1.3.0/Shiguang.exe) |
| [v1.2.0](https://github.com/ICE-Lico/Shiguang/tree/b4f0786fc7d652fb6f0c840aeaf42c663ebb0935) | [MSI](https://github.com/ICE-Lico/Shiguang/raw/v1.3.0/dist/Shiguang-Setup-1.2.0.msi) | [EXE](https://github.com/ICE-Lico/Shiguang/raw/b4f0786fc7d652fb6f0c840aeaf42c663ebb0935/dist/Shiguang.exe) |
| v1.1.0 | [MSI](https://github.com/ICE-Lico/Shiguang/raw/v1.3.0/dist/Shiguang-Setup-1.1.0.msi) | — |
| v1.0.0 | [MSI](https://github.com/ICE-Lico/Shiguang/raw/v1.3.0/dist/Shiguang-Setup-1.0.0.msi) | — |

Back up `%LOCALAPPDATA%\ShiguangPlanner` before going back. Older versions may drop newer fields such as completion times, language preferences or focus history when saving.

---

**If Shiguang has earned a corner of your desktop, give it a ⭐ on GitHub.**

What would you like to see outside the window next? A rainy street, a train through rice fields, or something else? Tell us in [Issues](https://github.com/ICE-Lico/Shiguang/issues).
