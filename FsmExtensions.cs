using PM = HutongGames.PlayMaker;
using static Silksong.FsmUtil.FsmUtil;

namespace Silksong.StartCrestSelector;

internal static class FsmExtensions
{
    public static PM.FsmState MustGetState(this PlayMakerFSM fsm, string name)
    {
        var state = fsm.GetState(name);
        if (state == null)
        {
            throw new System.InvalidOperationException($"FSM {fsm.FsmName} does not have a state {name}");
        }
        return state;
    }
}