using Bep = BepInEx;
using HL = HarmonyLib;
using static HarmonyLib.CodeInstructionExtensions;
using RefEmit = System.Reflection.Emit;
using CG = System.Collections.Generic;
using SDM = Silksong.DataManager;

namespace Silksong.StartCrestSelector;

[Bep.BepInAutoPlugin(id: "silk.song.startcrestselector", "StartCrestSelector", "1.0.0")]
[Bep.BepInDependency("org.silksong-modding.datamanager")]
public partial class StartCrestSelectorPlugin : Bep.BaseUnityPlugin, SDM.IOnceSaveDataMod<SaveData>
{
    internal Settings? ModSettings;

    static internal StartCrestSelectorPlugin? Instance;

    private void Awake()
    {
        ModSettings = new(Config);
        Instance = this;
        new HL.Harmony("silk.song.startcrestselector").PatchAll();
    }

    private static readonly string[] trueCrestNames = new[]
    {
        "Hunter",
        "Reaper",
        "Wanderer",
        "Warrior",
        "Witch",
        "Toolmaster",
        "Spell",
        "Cursed",
        "Cloakless"
    };

    public SaveData? OnceSaveData { get; set; }

    private static readonly System.Func<ToolCrest>[] crestGetters = new[]
    {
        () => GlobalSettings.Gameplay.HunterCrest,
        () => GlobalSettings.Gameplay.ReaperCrest,
        () => GlobalSettings.Gameplay.WandererCrest,
        () => GlobalSettings.Gameplay.WarriorCrest,
        () => GlobalSettings.Gameplay.WitchCrest,
        () => GlobalSettings.Gameplay.ToolmasterCrest,
        () => GlobalSettings.Gameplay.SpellCrest,
        () => GlobalSettings.Gameplay.CursedCrest,
        () => GlobalSettings.Gameplay.CloaklessCrest,
    };

    private static string StartCrestName() =>
        trueCrestNames[(int)Instance!.ModSettings!.StartCrest];

    private static ToolCrest StartCrestObject() =>
        Instance!.OnceSaveData == null ? GlobalSettings.Gameplay.HunterCrest : crestGetters[(int)Instance!.OnceSaveData.StartCrest]();

    [HL.HarmonyPatch(typeof(PlayerData), nameof(PlayerData.SetupNewPlayerData))]
    private static class StartCrestPatch
    {
        private static CG.IEnumerable<HL.CodeInstruction> Transpiler(CG.IEnumerable<HL.CodeInstruction> orig)
        {
            foreach (var insn in orig)
            {
                if (insn.Is(RefEmit.OpCodes.Ldstr, "Hunter"))
                {
                    yield return HL.CodeInstruction.Call(typeof(StartCrestSelectorPlugin), nameof(StartCrestSelectorPlugin.StartCrestName));
                }
                else
                {
                    yield return insn;
                }
            }
        }

        private static void Postfix(PlayerData __instance)
        {
            var crest = Instance!.ModSettings!.StartCrest;
            __instance.CurrentCrestID = trueCrestNames[(int)crest];
            if (crest == Crest.Hunter)
            {
                Instance!.OnceSaveData = null;
            }
            else
            {
                Instance!.OnceSaveData = new() { StartCrest = crest };
            }
        }
    }

    [HL.HarmonyPatch(typeof(GameManager), nameof(GameManager.StartAct3))]
    private static class Act3CrestPatch
    {
        private static CG.IEnumerable<HL.CodeInstruction> Transpiler(CG.IEnumerable<HL.CodeInstruction> orig)
        {
            var hunterCrestGetter = typeof(GlobalSettings.Gameplay).GetMethod("get_HunterCrest");
            foreach (var insn in orig)
            {
                if (insn.Calls(hunterCrestGetter))
                {
                    var newCall = HL.CodeInstruction.Call(typeof(StartCrestSelectorPlugin), nameof(StartCrestSelectorPlugin.StartCrestObject));
                    newCall.labels = insn.labels;
                    yield return newCall;
                }
                else
                {
                    yield return insn;
                }
            }
        }
    }
}