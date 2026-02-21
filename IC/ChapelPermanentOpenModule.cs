using IC = ItemChanger;
using ICSS = ItemChanger.Silksong;
using NJ = Newtonsoft.Json;
using PM = HutongGames.PlayMaker;
using static Silksong.FsmUtil.FsmUtil;

namespace Silksong.StartCrestSelector;

public class ChapelPermanentOpenModule : IC.Modules.Module
{
    public required Chapel Chapel;

    // Returns a module that permanently opens the chapel door for the given crest,
    // if the crest corresponds to a chapel.
    public static ChapelPermanentOpenModule? ForCrest(Crest c)
    {
        return c switch
        {
            Crest.Reaper => new() { Chapel = Chapel.Reaper },
            Crest.Beast => new() { Chapel = Chapel.Beast },
            Crest.Wanderer => new() { Chapel = Chapel.Wanderer },
            Crest.Architect => new() { Chapel = Chapel.Architect },
            _ => null
        };
    }

    [NJ.JsonIgnore]
    private ICSS.FsmEditGroup? fsmEdits;

    protected override void DoLoad()
    {
        fsmEdits = new();
        switch (Chapel)
        {
            case Chapel.Reaper:
                fsmEdits.Add(new("Greymoor_20b", "Chapel Door Control", "chapel_door_control"), ForceDoorOpen("REAPER"));
                break;
            case Chapel.Beast:
                fsmEdits.Add(new("Ant_20", "Chapel Door Control", "chapel_door_control"), ForceDoorOpen("WARRIOR"));
                break;
            case Chapel.Wanderer:
                fsmEdits.Add(new("Bonegrave", "Chapel Door Control", "chapel_door_control"), ForceDoorOpen("WANDERER"));
                break;
            case Chapel.Architect:
                fsmEdits.Add(new("Under_17", "Architect Shrine Door", "FSM"), ForceArchitectDoorOpen);
                break;
        }
    }

    protected override void DoUnload()
    {
        fsmEdits!.Dispose();
        fsmEdits = null;
    }

    private static System.Action<PlayMakerFSM> ForceDoorOpen(string transName)
    {
        return fsm =>
        {
            var state = MustGetState(fsm, "Crest Check");
            if (state == null)
            {
                throw new System.InvalidOperationException("Crest Check state does not exist");
            }
            state.RemoveTransition(transName);
            state.AddTransition(transName, "Open");
        };
    }

    private static void ForceArchitectDoorOpen(PlayMakerFSM fsm)
    {
        var unlockedState = MustGetState(fsm, "Unlocked");
        var finishEntryTrans = "FINISH ENTRY";
        unlockedState.RemoveTransition(finishEntryTrans);
        unlockedState.AddTransition(finishEntryTrans, "Stay");

        var entryState = MustGetState(fsm, "Entry from this gate?");
        var falseTrans = "FALSE";
        entryState.RemoveTransition(falseTrans);
        entryState.AddTransition(falseTrans, "Unlocked");
    }

    private static PM.FsmState MustGetState(PlayMakerFSM fsm, string name)
    {
        var state = fsm.GetState(name);
        if (state == null)
        {
            throw new System.InvalidOperationException($"FSM {fsm.FsmName} does not have a state {name}");
        }
        return state;
    }
}

public enum Chapel
{
    Reaper,
    Beast,
    Wanderer,
    Architect
}
