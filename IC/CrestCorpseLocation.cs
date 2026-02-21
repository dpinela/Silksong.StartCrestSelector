using IC = ItemChanger;
using ICSS = ItemChanger.Silksong;
using NJ = Newtonsoft.Json;
using PM = HutongGames.PlayMaker;
using static Silksong.FsmUtil.FsmUtil;

namespace Silksong.StartCrestSelector;

public class CrestCorpseLocation : IC.Locations.AutoLocation
{
    [NJ.JsonIgnore]
    private ICSS.FsmEditGroup? fsmEdits;

    protected override void DoLoad()
    {
        fsmEdits = new()
        {
            {new(SceneName!, "Crest Get Shrine", "Control"), HookCorpse}
        };
    }

    protected override void DoUnload()
    {
        fsmEdits!.Dispose();
        fsmEdits = null;
    }

    private void HookCorpse(PlayMakerFSM fsm)
    {
        var checkState = fsm.MustGetState("Check Unlocked");
        checkState.RemoveActionsOfType<PM.Actions.GetIsCrestUnlocked>();
        checkState.InsertMethod(0, () =>
        {
            if (Placement!.AllObtained())
            {
                fsm.SendEvent("UNLOCKED");
            }
        });

        var crestChangeState = fsm.MustGetState("Crest Change");
        crestChangeState.RemoveActionsOfType<PM.Actions.UnlockCrest>();
        crestChangeState.RemoveActionsOfType<PM.Actions.AutoEquipCrestV2>();
        crestChangeState.RemoveActionsOfType<PM.Actions.ToolsActiveStateControlV2>();
        crestChangeState.InsertMethod(0, GiveAll);

        var crestMsgState = fsm.MustGetState("Crest Msg");
        crestMsgState.RemoveActionsOfType<PM.Actions.ShowToolCrestUIMsg>();

        var crestGetAnticState = fsm.MustGetState("Crest Get Antic");
        crestGetAnticState.RemoveLastActionOfType<PM.Actions.Wait>();
        crestGetAnticState.RemoveLastActionMatching(act => 
            act is PM.Actions.SendEventByName send
            && send.sendEvent.Value == "CREST CHANGE ANTIC");
    }
}
