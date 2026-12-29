# DLC Start Control: notes for AI assistants

1. **Purpose.** DLC Start Control is four separate Starfield mods. Each holds back one add-on's storyline (Shattered Space, Terran Armada, Kinggath Creations' Watchtower, or Trackers Alliance) until the player sets a switch in Gameplay Options to Enable. The README is the overview, and each mod's folder has its full README. This repo is the source of all four. Players install a built zip from Nexus Mods or this repo's Releases page, or get the mod on Bethesda Creations, and don't need to build anything.

2. **Layout.**
   - `Scripts/Source/DLCSC/StartControlScript.psc` is the one script that all four mods share. `build.sh` makes a copy of it for each mod in `.build/gen` with its own name (`StartControlScript_SS`, `_TA`, `_WT` and `_TRK`). Edit the source, never the copies.
   - `Scripts/Source/DLCSC/TrackersAllianceControlScript.psc` is the extra script of the Trackers Alliance mod, which hides the tracker Inevitable.
   - `Builder/` holds a C# program (.NET 10, with Mutagen 0.55.0 and BuildKit 0.13.0 from nuget.org) that writes the four plugins. It is the only source of the plugins. It reads the add-ons in the game's Data folder and copies the one record that each of three plugins changes.
   - `sfmod.json` is the sf-mod-build project file: plugin names, version, scripts, builder and zip layout. Its `publicCopy` section is used by the author only.
   - `ShatteredSpace/`, `TerranArmada/`, `Watchtower/` and `TrackersAlliance/` hold each mod's README, which goes into its zip.
   - `store-pages/` holds the texts posted on Nexus Mods and Bethesda Creations.

3. **Prerequisites.** The build needs all of these:
   - Windows with Git Bash
   - Starfield on Steam with all four add-ons in its Data folder: `ShatteredSpace.esm`, `SFBGS050.esm`, `kinggathcreations_spaceship.esm` and `SFBGS003.esm`. The builder stops when one is missing.
   - the Starfield Creation Kit, which provides the Papyrus compiler, Archive2 and the game's script sources
   - the .NET 10 SDK
   - sf-mod-build 0.12.2 or later (https://github.com/taosecurity/sf-mod-build/releases) on PATH

   sf-mod-check 0.42.0 or later (https://github.com/taosecurity/sf-mod-check/releases) on PATH is optional. With it, the build also checks each plugin and each zip.

4. **Prove the tools are there.** `sf-mod-build doctor` lists the game, the Creation Kit's tools and .NET, and says how to get anything missing. `dotnet --list-sdks` lists a 10.0.x SDK.

5. **Build.** In Git Bash in the repo folder: `./build.sh`. It writes four plugins, four archives and four zips (`<plugin>-<version>.zip`) in `dist`. The log is `.build/sf-mod-build.log`.

6. **Settings.** These environment variables are optional: `SF_MOD_BUILD` (path of sf-mod-build.exe), `SF_MOD_CHECK` (path of sf-mod-check.exe) and `GAME_DIR` (the Starfield folder, when it isn't in the default Steam folder).

7. **Exit codes.** `build.sh` exits 0 and ends with `RESULT: OK` when the build passes. It exits non-zero at the first step that fails, with the reason on screen or in the log.

8. **Compare with the released zips.** The plugins of the Shattered Space, Terran Armada and Watchtower mods come out byte for byte the same as in the 1.0.2 zips, as long as the add-ons are the versions they were built for. The archives differ, because the Papyrus compiler writes the time and folder names into each script, and a few description comments in the scripts were reworded after the release. The code is the same. The released Trackers Alliance mod is 1.0.1, made before the 1.0.2 changes for the other three, so its plugin and scripts differ from this source.

9. **Changing the mods.** Change the scripts or the builder. For a new version, change `version` in `sfmod.json`, `ModVersion` in `StartControlScript.psc` and the `Version:` line of each README, then add a `CHANGELOG.md` section and rebuild. `build.sh` doesn't compare the READMEs' versions, so check them yourself. Keep the FormIDs (0x800 to 0x805 in each plugin). Keep our condition first in the changed records: Terran Armada's last condition is part of an OR group, so a condition added at the end would hold back nothing. The builder stops when an add-on's start record has a different number of conditions than expected, which means the add-on was updated: look at the new conditions first. Never compile the scripts with `-release`, which strips the `Debug.Trace` log lines.

10. **Limits.** The build only reads the game's files. It writes inside this folder (`dist/`, `.build/`, `Builder/bin` and `Builder/obj`). Outside it, `dotnet` downloads its packages from nuget.org into the usual NuGet cache, and sf-mod-build and sf-mod-check keep their own caches. It uploads nothing. Don't commit built files (`.esm`, `.ba2`, `.pex`, zips) or any game files, and don't share anything sf-mod-build unpacks from the Creation Kit's `ContentResources.zip`: those are Bethesda's scripts.
