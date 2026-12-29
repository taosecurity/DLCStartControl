# DLC Start Control Trackers Alliance

Version: 1.0.1
Category: Gameplay
Also fits: Utilities
Why: It lets the player decide when the Trackers Alliance storyline begins, instead of meeting its tracker at every spaceport from the first hour.

## Short description

Control when the Trackers Alliance mission starts. By default, the Tracker will not bother you. One gameplay setting brings her back.

## Introduction

From the first hour of every new game, the tracker Inevitable waits for you. DLC Start Control Trackers Alliance lets you choose when that happens. While its setting is Disable, she stays out of sight and the quest stays out of your mission log. When you want to start the Trackers Alliance quest, set it to Enable. She will appear at a spaceport.

I know Trackers Alliance isn't strictly a DLC, but when combined with the Trackers Alliance Complete Bounty Series Creation, it acts and feels like a DLC.

## Features

The mod gives the Trackers Alliance one switch and changes nothing else.

- **Begin in Gameplay Options.** Open Settings > Gameplay Options > DLC Start Control - Trackers Alliance. The Start Trackers Alliance setting is Disable by default.
- **Disable hides Inevitable.** She doesn't wait for you at any spaceport, nobody calls out to you, and "The Trackers Alliance" stays out of your mission log.
- **Enable brings her back.** If you are standing in one of her cities, she appears at its spaceport right away. Otherwise she waits at the next city spaceport at which you land. From there the Trackers Alliance runs exactly as in the base game.
- **Once the Alliance has begun, the switch no longer matters.** Setting Disable again doesn't hide her or stop the quest.
- **You can still find the Alliance on your own.** If you walk into the Trackers Alliance HQ in Akila City and talk to Agent No. 1, the quest starts, even if the switch is set to Disable.
- **It changes no game records.** The mod is one light plugin with its own quest and script, so it doesn't conflict with mods that edit the Trackers Alliance's records.
- **It warns you after a game update.** At every load it checks that the Trackers Alliance still matches the version the mod was built for, and it tells you on screen if it looks updated.

## Settings

Both options are in Settings > Gameplay Options > DLC Start Control - Trackers Alliance. The menu shows each one as Disable or Enable.

- **Start Trackers Alliance is Disable by default.** Disable hides Inevitable until you are ready. Enable shows her and lets the Trackers Alliance begin the normal way.
- **Show Debug Messages (PC only) is Disable by default.** Enable shows the mod's log lines on screen.

## Fixes

None.

## Tested game version, potential issues, and help needed

DLC Start Control Trackers Alliance was tested on Starfield 1.16.244 (Steam). It hasn't been tested on Xbox or PlayStation yet. It replaces no vanilla script.

## Adding to or removing from a save

You can add the mod at any time. Turn its switch to Enable before you remove it.

- **You can add it to a game in progress.** If you haven't met Inevitable yet, she is hidden from your next load until you Enable the setting. If the Trackers Alliance has already begun, the mod changes nothing.
- **Set it to Enable before you remove it.** Set Start Trackers Alliance to Enable so that Inevitable is shown again. Then save and remove the mod.

## License and permissions

The mod uses the MIT License (`LICENSE-DLCStartControl-TrackersAlliance.txt` in the zip). You may use, change, and share it, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

These people and tools helped make this mod possible.

- **Paul Brock's Not Yet mods inspired this one.** His mods, such as [Not Yet Shattered Space](https://www.nexusmods.com/starfield/mods/14112), inspired DLC Start Control Trackers Alliance. This mod is a separate build with its own records and scripts, and none of his files are used.
- **Mutagen built the plugin.** The Mutagen team's [Mutagen](https://github.com/Mutagen-Modding/Mutagen) was used to build the plugin.
- **Bethesda Game Studios made the game.** Bethesda made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/), whose Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.5, in [Claude Code](https://claude.com/claude-code)) helped program and test the mod.

## Requirements

The mod needs only the base game (`Starfield.esm` and `SFBGS003.esm`, which every copy of Starfield has had since 2024). It doesn't need SFSE.

## Installation

Install DLC Start Control Trackers Alliance with Vortex or another mod manager, then enable `DLCStartControl-TrackersAlliance.esm`. To install by hand, copy the contents of the download into `Starfield\Data` and enable the plugin. It is a light plugin, so it doesn't use a full load-order slot.

## Logging

Set **Show Debug Messages (PC only)** to Enable to see the mod's log lines on screen. For a full log, add these lines to `Documents\My Games\Starfield\StarfieldCustom.ini` and restart the game:

```ini
[Papyrus]
bEnableLogging=1
bEnableTrace=1
bLoadDebugInformation=1
```

The log is `Documents\My Games\Starfield\Logs\Script\Papyrus.0.log`. This mod's lines start with DLCSC in square brackets, followed by Trackers Alliance. A line is written at a new game, at every load, and whenever you change the switch. It gives the switch state, the Trackers Alliance quest's stage, and when the mod hides, shows, or moves Inevitable. A "form not found" style line next to the update check is expected. A "Cannot call SnapIntoInteraction on actors without 3D" error from `SFBGS003MiscPointerQuestScript` comes from the game's own script and also happens without this mod.

The console can't find light-plugin quests or globals by name, so `cqf` and `set` commands won't work on this mod. Use the Gameplay Options switch.

For additional assistance on PC see [Help Richard Help You](https://taosecurity.github.io/starfield-help-richard-help-you/).

## Building from source

The source is on GitHub at [github.com/taosecurity/DLCStartControl](https://github.com/taosecurity/DLCStartControl), with the steps to build it.

## Built with Richard's Public Modding Tools

Richard built this mod using his Public Modding Tools. Learn more about them at [taosecurity.github.io/starfield-pmt-guide](https://taosecurity.github.io/starfield-pmt-guide/), and see his other Starfield modding resources at [taosecurity.github.io](https://taosecurity.github.io/).
