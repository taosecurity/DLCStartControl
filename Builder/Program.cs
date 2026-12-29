// Builds the four DLC Start Control plugins with Mutagen (no Creation Kit), through BuildKit (https://github.com/taosecurity/BuildKit).
// Trackers Alliance (BejDLCSC_TRK_*) is different: no override; DLCSC:TrackersAllianceControlScript hides the tracker
// Inevitable while the switch is set to Disable. Its only master is SFBGS003.esm: Mutagen lists the masters
// the records point at, and nothing in it points at Starfield.esm (SFBGS003.esm masters Starfield.esm itself).
//   dotnet run -c Release --project Builder -- <Starfield Data folder> <output folder> <version>
//
// Each plugin is a light ESM that masters only its own add-on, with the same fixed FormIDs:
//   0x800 QUST BejDLCSC_<X>_Quest          start-game; DLCSC:StartControlScript copies the switch into the global and logs
//   0x801 GLOB BejDLCSC_<X>_Enabled        0 = Disable (default), 1 = Enable
//   0x802 GMOP BejDLCSC_<X>_Option_Start   Gameplay Options > DLC Start Control - <Add-on> > Start <Add-on> (default Disable)
//   0x803 GMOP BejDLCSC_<X>_Option_Debug   ... > Show Debug Messages (PC only) (default Disable)
//   0x804 GPOG BejDLCSC_<X>_Options        the group
//   0x805 MESG BejDLCSC_<X>_Msg_UpdateWarning  the version-check warning on screen (1.0.1: a Message, so consoles show it)
// The one override per plugin: the add-on's own start-condition record, copied from the current master, with
// "GetGlobalValue BejDLCSC_<X>_Enabled == 1" put FIRST. First, not last: Terran Armada's last vanilla condition has
// the OR flag, so an appended condition would join that OR group and gate nothing.
using BuildKit;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Starfield;

if (args.Length < 3)
{
    Console.Error.WriteLine("usage: DLCStartControl.Builder <Starfield Data folder> <output folder> <version> [<extra plugin folder>]");
    return 2;
}
var (dataDir, outDir, version) = (args[0], args[1], args[2]);
const ushort CkFormVersion = Plugin.CkFormVersion;

// BuildKit opens each master's own masters first, with their light/medium/full flags (the Watchtower Creation has
// 8 masters, several of them medium), so FormIDs map correctly.
// Optional 4th argument: a folder searched before Data, for a copy of an add-on that isn't in Data.
using var game = new GameData(dataDir, args.Length > 3 && args[3].Length > 0 ? [args[3]] : null);
IStarfieldModGetter Open(string fileName) => game.Open(fileName);
var sf = Open("Starfield.esm");
var globalTemplate = sf.Globals.Single(g => g.EditorID == "MQ101Debug"); // a vanilla short global (Fresh Start uses the same template)

Target[] targets =
[
    new("SS", "Shattered Space", "DLCStartControl-ShatteredSpaceAddon.esm", "ShatteredSpace.esm",
        "SFBGS001_MQ01_QuestNode", IsQuestNode: true, VanillaConditions: 7, FirstQuest: "SFBGS001_MQ01",
        StartsWhen: "the next time you arrive in space at a new location aboard your home ship, after One Small Step or a New Game Plus start"),
    new("TA", "Terran Armada", "DLCStartControl-TerranArmada.esm", "SFBGS050.esm",
        "SFTER_MQIntro_Start", IsQuestNode: true, VanillaConditions: 15, FirstQuest: "SFTER_MQIntro",
        StartsWhen: "the next time you travel to a new location, after One Small Step or a New Game Plus start"),
    new("WT", "Watchtower", "DLCStartControl-Watchtower.esm", "kinggathcreations_spaceship.esm",
        "kgcShip_CNDF_MQ01_Startup", IsQuestNode: false, VanillaConditions: 6, FirstQuest: "kgcShip_QUST_MQ01",
        StartsWhen: "the next time you arrive in space aboard your home ship, in a system that Watchtower's own Start Level option allows",
        OpeningQuest: "kgcShip_QUST_MQ01_ShipsTeleport"),
    // Trackers Alliance has nothing to gate (its first quest is start-game enabled): no override, the script hides
    // the tracker Inevitable instead. "TRK" because "TA" is Terran Armada's prefix.
    new("TRK", "Trackers Alliance", "DLCStartControl-TrackersAlliance.esm", "SFBGS003.esm",
        Record: null, IsQuestNode: false, VanillaConditions: 0, FirstQuest: "SFBGS003_MiscPointer", StartsWhen: null),
];
Directory.CreateDirectory(outDir);
foreach (var t in targets) Build(t);
return 0;

void Build(Target t)
{
    var source = Open(t.MasterFile);
    var modKey = ModKey.FromFileName(t.PluginFile);
    var mod = Plugin.New(t.PluginFile, PluginStyle.Light, "taosecurity",
        $"DLC Start Control {version}: a Gameplay Options switch that holds {t.Addon} back until you turn it on.");
    var p = "BejDLCSC_" + t.Short;
    FormKey FK(uint id) => new(modKey, id);
    T Put<T>(T rec, string editorId) where T : StarfieldMajorRecord
    {
        rec.EditorID = editorId;
        rec.FormVersion = CkFormVersion;
        return rec;
    }

    // ---- the switch's global ----
    var enabled = Put((Global)globalTemplate.Duplicate(FK(0x801)), p + "_Enabled");
    enabled.Data = 0;
    mod.Globals.Add(enabled);

    // ---- Gameplay Options (same shape as Fresh Start 0.1.1 / Clean Hit 0.1.11, which work in game) ----
    var startOption = GameplayOptions.Bool(mod, p + "_Option_Start", $"  Start {t.Addon}", t.StartText, false, FK(0x802));
    var debugOption = GameplayOptions.Debug(mod, p + "_Option_Debug",
        $"DLC Start Control's log lines for {t.Addon} on screen ({t.DebugShows})", FK(0x803));
    GameplayOptions.Group(mod, p + "_Options", $"DLC Start Control - {t.Addon}", [startOption, debugOption], FK(0x804));

    // ---- the version-check warning: a Message, not Debug.Notification, which does nothing on Xbox and PlayStation.
    // A Message can't fill in text, so the add-on's name and the version are written into it here. ----
    var updateWarning = Messages.Hud(mod, p + "_Msg_UpdateWarning",
        $"DLC Start Control {version}: {t.Addon} may have been updated. Check for a new version of DLC Start Control.",
        5, FK(0x805));

    // ---- the gate: vanilla record + our condition first ----
    var gate = new ConditionFloat { Data = GlobalValue(enabled.FormKey), CompareOperator = CompareOperator.EqualTo, ComparisonValue = 1 };
    if (t.Record == null) { }  // Trackers Alliance: nothing to gate, no override
    else if (t.IsQuestNode)
    {
        var node = source.StoryManagerQuestNodes.SingleOrDefault(n => n.EditorID == t.Record)
            ?? throw new Exception($"{t.MasterFile} has no SMQN {t.Record}");
        CheckVanilla(t, node.Conditions);
        var copy = node.DeepCopy();
        copy.Conditions.Insert(0, gate);
        mod.StoryManagerQuestNodes.Add(copy);
    }
    else
    {
        var cndf = source.ConditionRecords.SingleOrDefault(n => n.EditorID == t.Record)
            ?? throw new Exception($"{t.MasterFile} has no CNDF {t.Record}");
        CheckVanilla(t, cndf.Conditions);
        var copy = cndf.DeepCopy();
        copy.Conditions.Insert(0, gate);
        mod.ConditionRecords.Add(copy);
    }

    // ---- the quest and its script ----
    var firstQuest = source.Quests.SingleOrDefault(q => q.EditorID == t.FirstQuest)
        ?? throw new Exception($"{t.MasterFile} has no quest {t.FirstQuest}");
    // The in-game version check (StartControlScript.CheckAddonVersion) needs two numbers; `sf-patch-day
    // fingerprint` prints the same pair (PROBE_TYPES there = the groups below).
    // - probeId: the add-on's highest own record in the QUST, GLOB, KYWD, FLST, MISC or WEAP group (not deleted).
    //   Game.GetFormFromFile only finds forms the game keeps loaded. 0.1.2 probed a REFR / NAVM (in memory only
    //   while their cell is loaded) and 0.2.0, skipping CELL/WRLD, an RFGP (SS 176425) and a LAYR (WT 1364EB):
    //   editor-only records the game never loads, so both warned at every load (seen in game logs, 2026-11-07 and 2026-11-08).
    // - highestId: the highest own record over everything. The 4 IDs above it must not exist (an update adds new
    //   records above it).
    var probeGroups = new IEnumerable<IStarfieldMajorRecordGetter>[]
        { source.Quests, source.Globals, source.Keywords, source.FormLists, source.MiscItems, source.Weapons };
    var probeId = probeGroups.SelectMany(g => g)
        .Where(r => r.FormKey.ModKey == source.ModKey && !r.IsDeleted).Max(r => r.FormKey.ID);
    var highestId = source.EnumerateMajorRecords().Where(r => r.FormKey.ModKey == source.ModKey).Max(r => r.FormKey.ID);
    if (highestId < probeId) throw new Exception($"{t.MasterFile}: highest own record {highestId:X6} below the probe {probeId:X6}");
    var quest = Put(new Quest(FK(0x800), StarfieldRelease.Starfield), p + "_Quest");
    quest.Name = $"DLC Start Control - {t.Addon}";
    quest.UnusedConditions = new();
    quest.Aliases = new();
    quest.Data = new QuestData { Flags = Quest.Flag.StartGameEnabled | Quest.Flag.StartsEnabled };
    // Sorted by name, as the CK writes them. Must match the Mandatory properties in the .psc files.
    var props = new List<ScriptProperty>
    {
        new ScriptStringProperty { Name = "AddonFile", Data = t.MasterFile },
        new ScriptIntProperty { Name = "AddonHighestID", Data = (int)highestId },
        new ScriptStringProperty { Name = "AddonName", Data = t.Addon },
        new ScriptIntProperty { Name = "AddonProbeID", Data = (int)probeId },
        new ScriptObjectProperty { Name = "DebugOption", Object = debugOption.ToLink<IStarfieldMajorRecordGetter>() },
        new ScriptObjectProperty { Name = "EnabledGlobal", Object = enabled.ToLink<IStarfieldMajorRecordGetter>() },
        new ScriptObjectProperty { Name = "FirstQuest", Object = new FormLink<IStarfieldMajorRecordGetter>(firstQuest.FormKey) },
        new ScriptObjectProperty { Name = "StartOption", Object = startOption.ToLink<IStarfieldMajorRecordGetter>() },
        new ScriptObjectProperty { Name = "UpdateWarning", Object = updateWarning.ToLink<IStarfieldMajorRecordGetter>() },
    };
    if (t.OpeningQuest != null)
    {
        // Watchtower (1.0.2): the quest that brings the ships in and then starts the first quest. Optional in the script.
        var opening = source.Quests.SingleOrDefault(q => q.EditorID == t.OpeningQuest)
            ?? throw new Exception($"{t.MasterFile} has no quest {t.OpeningQuest}: the add-on changed, so check how it starts before you build");
        props.Add(new ScriptObjectProperty { Name = "OpeningQuest", Object = new FormLink<IStarfieldMajorRecordGetter>(opening.FormKey) });
        props.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
    }
    // Own script per plugin (0.2.3): build.sh generates StartControlScript_<Short> from the one source.
    var scriptName = "DLCSC:StartControlScript_" + t.Short;
    if (t.Record == null)
    {
        // DLCSC:TrackersAllianceControlScript: Inevitable's alias on the first quest, and SFTA00 (its stage 1000 starts it).
        scriptName = "DLCSC:TrackersAllianceControlScript";
        var inevitable = (firstQuest.Aliases ?? []).OfType<IQuestReferenceAliasGetter>().SingleOrDefault(a => a.Name == "Inevitable")
            ?? throw new Exception($"{t.FirstQuest} has no Inevitable alias: Trackers Alliance changed, so check how it starts before you build");
        if (inevitable.ID != 7) throw new Exception($"Inevitable is alias {inevitable.ID}, not 7: Trackers Alliance changed, so check how it starts before you build");
        var bounty = source.Quests.SingleOrDefault(q => q.EditorID == "SFTA00") ?? throw new Exception($"{t.MasterFile} has no quest SFTA00");
        props.Add(new ScriptObjectProperty { Name = "BountyQuest", Object = new FormLink<IStarfieldMajorRecordGetter>(bounty.FormKey) });
        props.Add(new ScriptObjectProperty { Name = "InevitableAlias", Object = new FormLink<IStarfieldMajorRecordGetter>(firstQuest.FormKey), Alias = (short)inevitable.ID });
        props.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
    }
    var entry = new ScriptEntry { Name = scriptName, Flags = ScriptEntry.Flag.Local };
    entry.Properties.AddRange(props);
    quest.VirtualMachineAdapter = new QuestAdapter { Version = 6, ObjectFormat = 2, Scripts = { entry } };
    mod.Quests.Add(quest);

    // ---- checks and write ----
    var overrides = mod.EnumerateMajorRecords().Where(r => r.FormKey.ModKey != modKey).ToList();
    var wantOverrides = t.Record == null ? 0 : 1;
    if (overrides.Count != wantOverrides) throw new Exception($"{t.PluginFile}: expected {wantOverrides} overrides, found {overrides.Count}");
    foreach (var r in mod.EnumerateMajorRecords().Where(r => r.FormKey.ModKey == modKey))
        if (r.FormKey.ID is < 0x800 or > 0x805) throw new Exception($"{r.EditorID}: FormID {r.FormKey.ID:X} outside 0x800-0x805");
    // Masters in load order (Starfield.esm first), ONAM like the CK, one thread, then the gap guard.
    var outPath = PluginWriter.Write(mod, outDir, game, new WriteOptions { GapCheckMastersDir = game.ExtraDirs.FirstOrDefault() });
    var masters = GameData.HeaderMasters(outPath);
    Console.WriteLine($"Wrote {t.PluginFile} ({new FileInfo(outPath).Length} bytes): {mod.EnumerateMajorRecords().Count()} records, " +
        $"masters [{string.Join(", ", masters)}], " +
        (t.Record == null ? "no override (script hides Inevitable), " : $"override {t.Record} ({t.VanillaConditions} vanilla conditions + gate first), ") +
        $"version check: {t.MasterFile} probe {probeId:X6}, highest own FormID {highestId:X6}");
    if (!masters.Contains(t.MasterFile, StringComparer.OrdinalIgnoreCase)) throw new Exception($"{t.PluginFile} does not master {t.MasterFile}");
}

static void CheckVanilla(Target t, IReadOnlyList<IConditionGetter> conditions)
{
    // If Bethesda or Kinggath Creations changes the record, stop before shipping a stale copy: look at the new conditions first.
    if (conditions.Count != t.VanillaConditions)
        throw new Exception($"{t.Record} now has {conditions.Count} conditions (expected {t.VanillaConditions}): the add-on changed, so check its new conditions before you build");
}

static GetGlobalValueConditionData GlobalValue(FormKey g) { var d = new GetGlobalValueConditionData(); d.FirstParameter.Link.SetTo(g); return d; }

record Target(string Short, string Addon, string PluginFile, string MasterFile, string? Record, bool IsQuestNode,
    int VanillaConditions, string FirstQuest, string? StartsWhen, string? OpeningQuest = null)
{
    public string StartText => Record == null
        // The menu shows a switch as DISABLE or ENABLE, so the text uses those words; no parentheses in game text.
        ? "While this is set to DISABLE, the tracker Inevitable stays hidden and doesn't wait for you at every city " +
          "spaceport. Set it to ENABLE when you're ready. She then turns up the normal way: straight away if you're in " +
          "one of her cities, otherwise at the next one you arrive at. If you find the Trackers Alliance on your own at " +
          "their HQ in Akila, it starts as normal. Once it has begun, this switch no longer does anything."
        : $"While this is set to DISABLE, {Addon} does not begin. Set it to ENABLE when you're ready. {Addon} then " +
          $"starts the normal way {StartsWhen}. " +
          $"Once {Addon} has started, this switch no longer does anything.";
    public string DebugShows => Record == null
        ? "switch state, whether Inevitable is hidden, and whether the Trackers Alliance has begun"
        : "switch state, and whether the first quest has started";
}
