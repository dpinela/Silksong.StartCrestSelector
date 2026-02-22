using IC = ItemChanger;
using ICSS = ItemChanger.Silksong;
using static Silksong.FsmUtil.FsmUtil;
using PM = HutongGames.PlayMaker;
using NJ = Newtonsoft.Json;

namespace Silksong.StartCrestSelector;

public class YarnabyLocation : IC.Locations.AutoLocation
{
    [NJ.JsonIgnore]
    private ICSS.FsmEditGroup? fsmEdits;    

    protected override void DoLoad()
    {
        fsmEdits = new()
        {
            {new(SceneName!, "Doctor Fly", "Dialogue"), HookYarnaby},
        };
    }

    protected override void DoUnload()
    {
        fsmEdits!.Dispose();
        fsmEdits = null;
    }

    private void HookYarnaby(PlayMakerFSM fsm)
    {
        void GotoConvoIfObtained()
        {
            if (Placement!.AllObtained())
            {
                fsm.SendEvent("FINISHED");
            }
        }

        void ModifyCursedCheckState(string stateName)
        {
            var state = fsm.MustGetState(stateName);
            var i = state.IndexFirstActionOfType<PM.Actions.PlayerDataVariableTest>();
            if (i == -1)
            {
                i = state.actions.Length;
            }
            state.InsertMethod(i, GotoConvoIfObtained);
        }

        ModifyCursedCheckState("Cursed? 3");
        ModifyCursedCheckState("Cursed? 2");

        var comboBarState = fsm.MustGetState("Combo Bar Prompt");
        comboBarState.RemoveLastActionOfType<PM.Actions.SetFsmString>();
        comboBarState.RemoveLastActionOfType<PM.Actions.CreateObject>();
        comboBarState.RemoveTransition("GET ITEM MSG END");
        comboBarState.AddTransition("FINISHED", "Crest Get Antic");

        var crestGetAnticState = fsm.MustGetState("Crest Get Antic");
        crestGetAnticState.RemoveLastActionOfType<PM.Actions.Wait>();
        crestGetAnticState.RemoveLastActionOfType<PM.Actions.HeroControllerMethods>();
        crestGetAnticState.RemoveLastActionMatching(act => 
            act is PM.Actions.SendEventByName send
            && send.sendEvent.Value == "CREST CHANGE ANTIC");

        var crestChangeState = fsm.MustGetState("Crest Change");
        crestChangeState.RemoveFirstActionOfType<PM.Actions.UnlockCrest>();
        crestChangeState.RemoveFirstActionOfType<PM.Actions.AutoEquipCrestV2>();
        crestChangeState.RemoveActionsOfType<PM.Actions.CallMethodProper>();
        crestChangeState.InsertMethod(0, GiveAll);
    }
}