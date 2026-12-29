# DLC Start Control

Version: 1.0.2
Category: Gameplay
Also fits: Utilities
Why: It controls when the add-on storylines begin, which changes the flow of a playthrough.

## Short description

Decide when Shattered Space, Terran Armada, Watchtower and Trackers Alliance begin. Each one has its own mod, with one Disable/Enable switch in Gameplay Options.

## The four mods

DLC Start Control is four separate Starfield mods, one per storyline. Install only the ones for content you own. This repository holds the source of all four, and the [Releases page](https://github.com/taosecurity/DLCStartControl/releases) has their zips.

| Mod | Released | Needs | Get it |
|---|---|---|---|
| [Shattered Space](ShatteredSpace/README.md) | 1.0.2 | Shattered Space (`ShatteredSpace.esm`) | [Nexus Mods](https://www.nexusmods.com/starfield/mods/19276), [Creations](https://creations.bethesda.net/en/starfield/details/1f8fe0e8-1399-4895-a237-2928c3b84c35/DLC_Start_Control_Shattered_Space) |
| [Terran Armada](TerranArmada/README.md) | 1.0.2 | Terran Armada (`SFBGS050.esm`) | [Nexus Mods](https://www.nexusmods.com/starfield/mods/19345), [Creations](https://creations.bethesda.net/en/starfield/details/411603e3-ec2f-468c-8054-0c294ffc9c3e/DLC_Start_Control_Terran_Armada) |
| [Watchtower](Watchtower/README.md) | 1.0.2 | Kinggath Creations' Watchtower Creation (`kinggathcreations_spaceship.esm`) | [Creations](https://creations.bethesda.net/en/starfield/details/3a8d9a96-a64b-4d63-9507-92657abb9933/DLC_Start_Control_Watchtower) |
| [Trackers Alliance](TrackersAlliance/README.md) | 1.0.1 | Trackers Alliance (`SFBGS003.esm`, part of the base game since 2024) | [Nexus Mods](https://www.nexusmods.com/starfield/mods/19107), [Creations](https://creations.bethesda.net/en/starfield/details/f8805c32-5bef-43ef-8c39-816afbada375/DLC_Start_Control_Trackers_Alliance) |

Each mod's own README, linked in the first column, describes it in full.

For AI assistants: [AGENTS.md](AGENTS.md) describes the layout, the build and the limits.

## Example

You own Shattered Space and want a new character to finish other stories first.

1. Install DLC Start Control Shattered Space and enable `DLCStartControl-ShatteredSpaceAddon.esm`. Nothing else is needed, because the switch is Disable by default.
2. Play. The Oracle doesn't appear, wherever you jump.
3. When you're ready, open Settings > Gameplay Options > DLC Start Control - Shattered Space, and set Start Shattered Space to Enable.
4. Jump to another system. Shattered Space begins the normal way.

## How it works

- **Each mod has its own group in Gameplay Options.** It is named DLC Start Control and the add-on. It holds the Start switch and Show Debug Messages (PC only), and both are Disable by default.
- **Disable holds the add-on back.** With Enable, the add-on's own start rules apply, unchanged.
- **Once an add-on has begun, its switch no longer does anything.**
- **Three of the mods change exactly one record each.** It is the record that decides when the add-on starts. The mod adds one condition in front of the add-on's own conditions and keeps those as they are:
  - Shattered Space: Story Manager quest node `SFBGS001_MQ01_QuestNode`
  - Terran Armada: Story Manager quest node `SFTER_MQIntro_Start`
  - Watchtower: condition form `kgcShip_CNDF_MQ01_Startup`
- **The Trackers Alliance mod changes no game records.** That storyline has no start condition to switch, so the mod hides the tracker Inevitable instead.

## Compatibility

- **Another mod that changes the same start record will conflict.** Don't use these with Paul Brock's Not Yet mods, which change the same records.
- **They work with [Fresh Start](https://www.nexusmods.com/starfield/mods/19097).** They share no records with it, and load order between them doesn't matter.

## Adding to or removing from a save

- **You can add any of them to a game in progress.** A switch only holds back an add-on that hasn't started yet.
- **You can remove the Shattered Space, Terran Armada and Watchtower mods at any time.** An add-on that was held back then starts the normal way.
- **For Trackers Alliance, set the switch to Enable before you remove the mod,** so Inevitable is shown again.

## Requirements

Each mod needs only its own add-on, as the table shows. None of them needs SFSE.

## Tested game version

All four were tested on Starfield 1.16.244 (Steam). They haven't been tested on Xbox or PlayStation yet. Each mod's README lists its known issues and what else wasn't tested.

## Building from source

In Git Bash, `./build.sh` compiles the scripts, makes the four plugins and writes the four zips in `dist`. You need Windows, Starfield on Steam with all four add-ons, the Creation Kit, the .NET 10 SDK and [sf-mod-build](https://github.com/taosecurity/sf-mod-build). [AGENTS.md](AGENTS.md) lists the versions and steps.

The source is at 1.0.2 for all four mods. The released Trackers Alliance mod is 1.0.1, because the 1.0.2 changes were for the other three. A Trackers Alliance zip that you build here is named 1.0.2 but still holds the README of 1.0.1, and some of its log lines are worded differently.

## Found a mistake?

[Open an issue](https://github.com/taosecurity/DLCStartControl/issues) and say which mod and version you have. For help with a mod on PC, see [Help Richard Help You](https://taosecurity.github.io/starfield-help-richard-help-you/).

## License

The mods and this source use the [MIT License](LICENSE). You may use, change, and share them, including in your own mods, as long as you keep the copyright notice.

## Credits and thank yous

- **Paul Brock's Not Yet mods inspired these.** They are [Not Yet Shattered Space](https://www.nexusmods.com/starfield/mods/14112), [Not Yet Terran Armada](https://www.nexusmods.com/starfield/mods/17143) and [Not Yet Watchtower](https://creations.bethesda.net/en/starfield/details/bcf080ce-b077-4935-960a-d0723c35b053/Not_Yet_Watchtower). DLC Start Control is a separate build with its own records and scripts, and none of his files are used.
- **Kinggath Creations made [Watchtower](https://creations.bethesda.net/en/starfield/details/5d455df7-d99f-4619-a383-f2b39aa21e00/Watchtower).** The Watchtower mod only controls when it begins.
- **Mutagen built the plugins.** The Mutagen team's [Mutagen](https://github.com/Mutagen-Modding/Mutagen) was used to build them.
- **Bethesda Game Studios made the game.** Bethesda made [Starfield](https://bethesda.net/en/game/starfield) and the [Creation Kit](https://store.steampowered.com/app/2722710/Starfield_Creation_Kit/), whose Papyrus compiler built the scripts.
- **[Claude](https://www.anthropic.com/claude)** (Anthropic's AI model, Claude Opus 5.6, in [Claude Code](https://claude.com/claude-code)) helped program and test the mods.

## Built with Richard's Public Modding Tools

Richard built these mods using his Public Modding Tools. Learn more about them at [taosecurity.github.io/starfield-pmt-guide](https://taosecurity.github.io/starfield-pmt-guide/), and see his other Starfield modding resources at [taosecurity.github.io](https://taosecurity.github.io/).
