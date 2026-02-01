using IC = ItemChanger;
using MM = MonoMod;
using Cecil = Mono.Cecil;
using Cil = Mono.Cecil.Cil;
using RD = MonoMod.RuntimeDetour;
using SR = System.Reflection;
using Newtonsoft.Json;

namespace Silksong.StartCrestSelector;

[IC.Modules.SingletonModule]
public class StartCrestReplacementModule : IC.Modules.Module
{
    public readonly Crest ReplacementCrest;

    public StartCrestReplacementModule(Crest c)
    {
        ReplacementCrest = c;
    }

    [JsonIgnore]
    private RD.ILHook? act3Hook;

    protected override void DoLoad()
    {
        IC.ItemChangerHost.Singleton.LifecycleEvents.AfterStartNewGame += ReplaceStartingCrest;
        act3Hook = new(typeof(GameManager).GetMethod(
            nameof(GameManager.StartAct3),
            SR.BindingFlags.NonPublic | SR.BindingFlags.Instance
        ), EquipReplacementCrestInAct3);
    }

    protected override void DoUnload()
    {
        IC.ItemChangerHost.Singleton.LifecycleEvents.AfterStartNewGame -= ReplaceStartingCrest;
        act3Hook!.Dispose();
        act3Hook = null;
    }

    private void ReplaceStartingCrest()
    {
        var crest = trueCrestNames[(int)ReplacementCrest];
        // PlayerData.SetupNewPlayerData gives and equips the Hunter Crest before we can do
        // anything about it; best we can do is override it here.
        PlayerData.instance.ToolEquips = new();
        PlayerData.instance.ToolEquips.SetData(crest, new ToolCrestsData.Data { IsUnlocked = true });
        PlayerData.instance.CurrentCrestID = crest;
    }

    private void EquipReplacementCrestInAct3(MM.Cil.ILContext il)
    {
        bool IsTargetInstruction(Cil.Instruction i)
        {
            return i.OpCode == Cil.OpCodes.Call
                && i.Operand is Cecil.MethodReference mr
                && mr.Name == "get_HunterCrest3";
        }
        var replacementCrestGetter = typeof(GlobalSettings.Gameplay).GetMethod(crestGetterNames[(int)ReplacementCrest]);

        var cursor =
        new MM.Cil.ILCursor(il)
            .GotoNext(IsTargetInstruction)
            .Remove()
            .Emit(Cil.OpCodes.Call, replacementCrestGetter)
            .GotoNext(IsTargetInstruction)
            .Remove()
            .Emit(Cil.OpCodes.Call, replacementCrestGetter);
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

    private static readonly string[] crestGetterNames = new[]
    {
        "get_HunterCrest",
        "get_ReaperCrest",
        "get_WandererCrest",
        "get_WarriorCrest",
        "get_WitchCrest",
        "get_ToolmasterCrest",
        "get_SpellCrest",
        "get_CursedCrest",
        "get_CloaklessCrest"
    };
}