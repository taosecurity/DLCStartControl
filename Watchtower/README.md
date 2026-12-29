# DLC Start Control Watchtower

Version: 1.0.2
Category: Gameplay
Also fits: Utilities
Why: It lets the player decide when the Watchtower storyline begins, which changes the flow of a playthrough.

## Short description

Decide when Kinggath Creations' Watchtower Creation begins. By default, it waits. One gameplay setting lets it start the normal way.

## Introduction

Kinggath Creations' Watchtower can begin early, while you travel, whether or not your character is ready for it. DLC Start Control Watchtower lets you choose when that happens. While its setting is Disable, Watchtower is held back. When you want to play it, set it to Enable, and it starts the normal way.

I know Watchtower isn't strictly a DLC. Given the amount of content and the quality, it acts and feels like a DLC.

This mod is intended for new characters, and for players who want to control when they start this content.

I'm aware there are other mods which control when Watchtower starts. I wanted a simple mod to keep in my load order with one toggle: enable or disable. If you want more granular control or conditions which prompt the quest to start, please consider the existing alternatives.

## Features

The mod gives Watchtower one switch and changes nothing else about it.

- **Begin in Gameplay Options.** Open Settings > Gameplay Options > DLC Start Control - Watchtower. The Start Watchtower setting is Disable by default.
- **Disable holds Watchtower back.** Its first quest, "Reunited", can't begin.
- **Enable lets it start the normal way.** Watchtower's own start conditions still apply. It begins when you arrive in space aboard your home ship, in a system that Watchtower's own Start Level option allows: level 15 or higher by default, level 55 or higher, or only the Pyraas system. It needs no main quest progress.
- **Once Watchtower has begun, the switch no longer matters.** Setting Disable again doesn't stop or undo it.
- **It works with Fresh Start.** The two mods share no records, and their load order doesn't matter. Watchtower needs no main quest progress, so it can begin after any of Fresh Start's choices.
- **It warns you after an update.** At every load it checks that Watchtower still matches the version the mod was built for, and it tells you on screen if it looks updated. The check can't see every kind of update.

## Settings

Both options are in Settings > Gameplay Options > DLC Start Control - Watchtower. The menu shows each one as Disable or Enable.

- **Start Watchtower is Disable by default.** Disable holds Watchtower back until you are ready. Enable lets it begin the normal way.
- **Show Debug Messages (PC only) is Disable by default.** Enable shows the mod's log lines on screen.

## Fixes

None.

## Tested game version, potential issues, and help needed

DLC Start Control Watchtower was tested on Starfield 1.16.244 (Steam). It hasn't been tested on Xbox or PlayStation yet. Setting Disable after "Reunited" has begun hasn't been tested in the game either. It replaces no vanilla script.

- **The log is wrong after "Reunited" ends.** Watchtower's second quest stops "Reunited" without completing it, and this mod doesn't recognize that yet. From then on its log lines, and the messages on screen when Show Debug Messages is set to Enable, say that the first quest hasn't started. At Disable they also say that Watchtower is held back. The story isn't affected.
- **Another mod that changes the same record will conflict.** The mod changes one record of the Creation, the condition form `kgcShip_CNDF_MQ01_Startup`. It adds one condition in front of the record's own conditions and keeps those as they are. Don't use it with Paul Brock's Not Yet Watchtower, which changes the same record.

## Adding to or removing from a save

You can add or remove the mod at any time.

- **You can add it to a game in progress.** The switch only holds back a start that hasn't happened yet. If Watchtower has already begun, the mod changes nothing.
- **You can remove it at any time.** If the mod was holding Watchtower back, Watchtower then starts the normal way.

## License and permissions

The mod uses the MIT License (`LICENSE-DLCStartControl-Watchtower.txt` in the zip). You may use, change, and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

These people and tools helped make this mod possible.

- **Paul Brock's Not Yet mods inspired this one.** His mods, such as [Not Yet Watchtower](https://creations.bethesda.net/en/starfield/details/bcf080ce-b077-4935-960a-d0723c35b053/Not_Yet_Watchtower), inspired DLC Start Control Watchtower. This mod is a separate build with its own records and scripts, and none of his files are used.
- **Kinggath Creations made Watchtower.** This mod only controls when its [Watchtower](https://creations.bethesda.net/en/starfield/details/5d455df7-d99f-4619-a383-f2b39aa21e00/Watchtower) Creation begins.
- **Mutagen built the plugin.** The Mutagen team's [Mutagen](https://github.com/Mutagen-Modding/Mutagen) was used to build the plugin.
- **Bethesda Game Studios made the game.** Bethesda made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/), whose Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.6, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.

## Requirements

The mod needs Kinggath Creations' Watchtower Creation (`kinggathcreations_spaceship.esm`). It doesn't need SFSE.

## Installation

Install DLC Start Control Watchtower with Vortex or another mod manager, then enable `DLCStartControl-Watchtower.esm`. To install by hand, copy the contents of the download into `Starfield\Data` and enable the plugin. Load it after `kinggathcreations_spaceship.esm`. It is a light plugin, so it doesn't use a full load-order slot.

## Logging

Set **Show Debug Messages (PC only)** to Enable to see the mod's log lines on screen. For a full log, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini` and restart the game:

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. This mod's lines start with DLCSC in square brackets, followed by Watchtower. A line is written when the mod first starts, at every load, and whenever you change the switch. It gives the switch state and whether "Reunited" has started. A "form not found" style line next to the version check is expected.

The console can't find light-plugin quests or globals by name, so `cqf` and `set` commands won't work on this mod. Use the Gameplay Options switch.

For additional assistance on PC see [Help Richard Help You](https://taosecurity.github.io/starfield-help-richard-help-you/).

## Building from source

The source is on GitHub at [github.com/taosecurity/DLCStartControl](https://github.com/taosecurity/DLCStartControl), with the steps to build it.

## Built with Richard's Public Modding Tools

Richard built this mod using his Public Modding Tools. Learn more about them at [taosecurity.github.io/starfield-pmt-guide](https://taosecurity.github.io/starfield-pmt-guide/), and see his other Starfield modding resources at [taosecurity.github.io](https://taosecurity.github.io/).
