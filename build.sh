#!/usr/bin/env bash
# Builds the four DLC Start Control mods with sf-mod-build (https://github.com/taosecurity/sf-mod-build; the project
# file is sfmod.json). It compiles the Papyrus scripts with the Creation Kit's compiler (never -release), writes the
# four plugins with the Mutagen builder in Builder/ (it reads the game's Data folder), packs one "<plugin> - Main.ba2"
# per plugin, writes dist/<plugin>-<version>.zip for each and runs sf-mod-check's release check on each zip when
# sf-mod-check is found.
#
# Needs the Starfield Creation Kit (Steam), all four add-ons, the .NET 10 SDK and sf-mod-build. Don't commit or share
# anything sf-mod-build unpacks from the Creation Kit's ContentResources.zip: those are Bethesda's scripts.
#
# Usage (Git Bash):  ./build.sh
#   SF_MOD_BUILD=<sf-mod-build.exe>   use this sf-mod-build (otherwise the one on PATH)
#   SF_MOD_CHECK=<sf-mod-check.exe>   use this checker (otherwise the one on PATH, or none)
#   GAME_DIR=<Starfield folder>       when Starfield isn't in the default Steam folder
set -euo pipefail
cd "$(dirname "$0")"
SOURCE=Scripts/Source/DLCSC
GEN=.build/gen/DLCSC

VERSION=$(sed -n 's/^ *"version": *"\([0-9.]*\)".*/\1/p' sfmod.json | head -1)
[ -n "$VERSION" ] || { echo "ERROR: sfmod.json has no version"; exit 1; }
grep -q "ModVersion = \"$VERSION\"" "$SOURCE/StartControlScript.psc" \
  || { echo "ERROR: ModVersion in $SOURCE/StartControlScript.psc is not $VERSION, the version in sfmod.json"; exit 1; }

# With .exe: Git Bash finds the program without it too, but then the builder can't use the path.
SMB="${SF_MOD_BUILD:-$(command -v sf-mod-build.exe || true)}"
[ -n "$SMB" ] || { echo "ERROR: sf-mod-build not found: put it on PATH (see its README) or set SF_MOD_BUILD"; exit 1; }
SFMC="${SF_MOD_CHECK:-$(command -v sf-mod-check.exe || true)}"
OPTIONS=()
[ -z "${GAME_DIR:-}" ] || OPTIONS+=(--game "$GAME_DIR")
if [ -n "$SFMC" ]; then
  OPTIONS+=(--checker "$SFMC")
  export BUILDKIT_SFMODCHECK="$SFMC"   # the builder's own check of each plugin uses it too
fi

# Each mod gets its own copy of the one script, so no two mods ship a script with the same name. Only the first line
# changes: the script's name, and for Trackers Alliance the script that its own script extends.
rm -rf "$GEN"
mkdir -p "$GEN"
for s in SS TA WT TRK; do
  sed "1s/^ScriptName DLCSC:StartControlScript /ScriptName DLCSC:StartControlScript_$s /" \
    "$SOURCE/StartControlScript.psc" > "$GEN/StartControlScript_$s.psc"
done
sed "1s/ Extends DLCSC:StartControlScript/ Extends DLCSC:StartControlScript_TRK/" \
  "$SOURCE/TrackersAllianceControlScript.psc" > "$GEN/TrackersAllianceControlScript.psc"

"$SMB" build ${OPTIONS[@]+"${OPTIONS[@]}"} --log .build/sf-mod-build.log
echo "RESULT: OK, the four zips for $VERSION are in dist"
