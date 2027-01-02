# DLC Start Control Terran Armada

Version: 1.0.2
Category: Gameplay
Also fits: Utilities
Why: It lets the player decide when the Terran Armada storyline begins, which changes the flow of a playthrough.

## Short description

Decide when Terran Armada begins. By default, the invasion waits. One gameplay setting lets it start the normal way.

## Introduction

Finish One Small Step, change location, and Terran Armada begins, whether or not your character is ready for it. DLC Start Control Terran Armada lets you choose when that happens. While its setting is Disable, Terran Armada is held back. When you want to play it, set it to Enable, and it starts the normal way.

This mod is intended for new characters, and for players who want to control when they start this content.

I'm aware there are other mods which control when Terran Armada starts. I wanted a simple mod to keep in my load order with one toggle: enable or disable. If you want more granular control or conditions which prompt the quest to start, please consider the existing alternatives.

## Features

The mod gives Terran Armada one switch and changes nothing else about it.

- **Begin in Gameplay Options.** Open Settings > Gameplay Options > DLC Start Control - Terran Armada. The Start Terran Armada setting is Disable by default.
- **Disable holds Terran Armada back.** Its first quest, "Attack of the Terran Armada", can't begin.
- **Enable lets it start the normal way.** Terran Armada's own start conditions still apply. You must have finished One Small Step, or be on a New Game Plus start, and then travel to a new location.
- **Once Terran Armada has begun, the switch no longer matters.** Setting Disable again doesn't stop or undo it.
- **It works with Fresh Start.** The two mods share no records, and their load order doesn't matter. Fresh Start's choices that skip the main quest finish One Small Step for you. With its first choice, you finish that quest at the Lodge.
- **It warns you after an update.** At every load it checks that Terran Armada still matches the version the mod was built for, and it tells you on screen if it looks updated. The check can't see every kind of update.

## Settings

Both options are in Settings > Gameplay Options > DLC Start Control - Terran Armada. The menu shows each one as Disable or Enable.

- **Start Terran Armada is Disable by default.** Disable holds Terran Armada back until you are ready. Enable lets it begin the normal way.
- **Show Debug Messages (PC only) is Disable by default.** Enable shows the mod's log lines on screen.

## Fixes

None.

## Tested game version, potential issues, and help needed

DLC Start Control Terran Armada was tested on Starfield 1.16.244 (Steam). It hasn't been tested on Xbox or PlayStation yet. Setting Disable after "Attack of the Terran Armada" has begun hasn't been tested in the game either. It replaces no vanilla script.

- **Another mod that changes the same record will conflict.** The mod changes one record of the add-on, the Story Manager quest node `SFTER_MQIntro_Start`. It adds one condition in front of the record's own conditions and keeps those as they are. Don't use it with Paul Brock's Not Yet Terran Armada, which changes the same record.
- **Roleplayers' Alternate Start starts Terran Armada anyway.** [That mod](https://www.nexusmods.com/starfield/mods/15094) starts the first Terran Armada quest itself, so Disable can't hold it back. I have asked its author to add support for this mod. Until then, use one of the Terran Armada delay mods that its page lists as compatible in place of this one.

## Adding to or removing from a save

You can add or remove the mod at any time.

- **You can add it to a game in progress.** The switch only holds back a start that hasn't happened yet. If Terran Armada has already begun, the mod changes nothing.
- **You can remove it at any time.** If the mod was holding Terran Armada back, Terran Armada then starts the normal way.

## License and permissions

The mod uses the MIT License (`LICENSE-DLCStartControl-TerranArmada.txt` in the zip). You may use, change, and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

These people and tools helped make this mod possible.

- **Paul Brock's Not Yet mods inspired this one.** His mods, such as [Not Yet Terran Armada](https://www.nexusmods.com/starfield/mods/17143), inspired DLC Start Control Terran Armada. This mod is a separate build with its own records and scripts, and none of his files are used.
- **Mutagen built the plugin.** The Mutagen team's [Mutagen](https://github.com/Mutagen-Modding/Mutagen) was used to build the plugin.
- **Bethesda Game Studios made the game.** Bethesda made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/), whose Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.6, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.

## Requirements

The mod needs the Terran Armada add-on (`SFBGS050.esm`). It doesn't need SFSE.

## Installation

Install DLC Start Control Terran Armada with Vortex or another mod manager, then enable `DLCStartControl-TerranArmada.esm`. To install by hand, copy the contents of the download into `Starfield\Data` and enable the plugin. Load it after `SFBGS050.esm`. It is a light plugin, so it doesn't use a full load-order slot.

## Logging

Set **Show Debug Messages (PC only)** to Enable to see the mod's log lines on screen. For a full log, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini` and restart the game:

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. This mod's lines start with DLCSC in square brackets, followed by Terran Armada. A line is written when the mod first starts, at every load, and whenever you change the switch. It gives the switch state and whether "Attack of the Terran Armada" has started. A "form not found" style line next to the version check is expected.

The console can't find light-plugin quests or globals by name, so `cqf` and `set` commands won't work on this mod. Use the Gameplay Options switch.

For additional assistance on PC see [Help Richard Help You](https://taosecurity.github.io/starfield-help-richard-help-you/).

## Building from source

The source is on GitHub at [github.com/taosecurity/DLCStartControl](https://github.com/taosecurity/DLCStartControl), with the steps to build it.

## Built with Richard's Public Modding Tools

Richard built this mod using his Public Modding Tools. Learn more about them at [taosecurity.github.io/starfield-pmt-guide](https://taosecurity.github.io/starfield-pmt-guide/), and see his other Starfield modding resources at [taosecurity.github.io](https://taosecurity.github.io/).
