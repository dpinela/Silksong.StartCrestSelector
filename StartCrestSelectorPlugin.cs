using BIE = BepInEx;
using HL = HarmonyLib;
using static HarmonyLib.CodeInstructionExtensions;
using RefEmit = System.Reflection.Emit;
using CG = System.Collections.Generic;

namespace Silksong.StartCrestSelector;

// TODO - adjust the plugin guid as needed
[BIE.BepInAutoPlugin(id: "silk.song.start.crest.selector", "StartCrestSelector", "1.0.0")]
public partial class StartCrestSelectorPlugin : BIE.BaseUnityPlugin
{
    internal Settings? ModSettings;

    static internal StartCrestSelectorPlugin? Instance;

    private void Awake()
    {
        ModSettings = new(Config);
        Instance = this;
        new HL.Harmony("silk.song.start.crest.selector").PatchAll();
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

    [HL.HarmonyPatch(typeof(PlayerData), nameof(PlayerData.SetupNewPlayerData))]
    private static class StartCrestPatch
    {
        private static CG.IEnumerable<HL.CodeInstruction> Transpiler(CG.IEnumerable<HL.CodeInstruction> orig)
        {
            foreach (var insn in orig)
            {
                if (insn.Is(RefEmit.OpCodes.Ldstr, "Hunter"))
                {
                    yield return new HL.CodeInstruction(RefEmit.OpCodes.Ldstr, trueCrestNames[(int)Instance!.ModSettings!.StartCrest]);
                }
                else
                {
                    yield return insn;
                }
            }
        }

        private static void Postfix(PlayerData __instance)
        {
            __instance.CurrentCrestID = trueCrestNames[(int)Instance!.ModSettings!.StartCrest];
        }
    }
}