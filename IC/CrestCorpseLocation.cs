using IC = ItemChanger;
using ICSS = ItemChanger.Silksong;
using NJ = Newtonsoft.Json;
using PM = HutongGames.PlayMaker;
using FU = Silksong.FsmUtil;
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
            {new(SceneName!, "Crest Get Shrine", "Control"), HookCorpse},
            {new(SceneName!, "Music Control", "Control"), HookMusic},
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

    private void HookMusic(PlayMakerFSM fsm)
    {
        // Most chapels use Fade Up except for the Ruined Chapel, which uses State 1.
        var controlState = fsm.GetState("Fade Up") ?? fsm.GetState("State 1");
        // This is purely cosmetic so we can be graceful if it fails.
        if (controlState != null)
        {
            controlState.ReplaceFirstActionOfType<PM.Actions.GetIsCrestUnlocked>(new FU.Actions.LambdaAction { Method = () =>
            {
                if (Placement!.AllObtained())
                {
                    fsm.SendEvent("INACTIVE");
                }
            }});
        }
    }
}
